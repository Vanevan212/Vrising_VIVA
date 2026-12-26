using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace VivaLauncher;

public sealed record ProfileManifest(int Format, string Id, string Version, string WolfDashVersion,
    Dictionary<string, string> Files);

public sealed record LauncherSettings(string? SteamFolder = null, string? RuntimeParent = null,
    string? Active = null, string? Previous = null, string[]? RuntimeParents = null);

public sealed record ProfileRevision(string Id, string Folder, ProfileManifest Manifest);

public sealed class ProfileStore
{
    private const long ArchiveLimit = 512L * 1024 * 1024;
    private const long ExpandedLimit = 1024L * 1024 * 1024;
    private static readonly string[] Required =
    [
        ".doorstop_version", "winhttp.dll", "doorstop_config.ini", "dotnet/coreclr.dll",
        "BepInEx/core/BepInEx.Unity.IL2CPP.dll", "BepInEx/patchers/Progenitor.Preloader.dll",
        "BepInEx/patchers/progenitor-files.zip", "BepInEx/plugins/Progenitor.Bootstrap.dll",
        "BepInEx/plugins/WolfDashMechanic.dll", "BepInEx/plugins/zfolmt-RetroCamera/RetroCamera.dll"
    ];

    private readonly string settingsPath;
    private readonly string profiles;
    public LauncherSettings Settings { get; private set; }

    public ProfileStore(string home)
    {
        LocalFiles.RejectLinkedPath(home);
        settingsPath = Path.Combine(home, "settings.json");
        profiles = Path.Combine(home, "profiles");
        LocalFiles.RejectLinkedPath(profiles);
        Settings = LocalFiles.Read<LauncherSettings>(settingsPath) ?? new();
    }

    public ProfileRevision? Active => ReadRevision(Settings.Active);
    public ProfileRevision? Previous => ReadRevision(Settings.Previous);

    public void SaveLocations(string? steam, string? runtimeParent)
    {
        var parents = (Settings.RuntimeParents ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (Settings.RuntimeParent is { } previous)
            parents.Add(previous);
        if (runtimeParent is not null)
            parents.Add(runtimeParent);
        Save(Settings with { SteamFolder = steam, RuntimeParent = runtimeParent, RuntimeParents = [.. parents] });
    }

    public void Rollback()
    {
        if (Previous is null)
            throw new InvalidOperationException("Nenhuma versão anterior disponível.");
        Save(Settings with { Active = Settings.Previous, Previous = Settings.Active });
    }

    public async Task<ProfileRevision> ImportAsync(string zipPath, IProgress<LauncherProgress>? progress,
        CancellationToken token, Version? expectedVersion = null)
    {
        if (new FileInfo(zipPath).Length > ArchiveLimit)
            throw new InvalidDataException("O ZIP excede o tamanho máximo do perfil.");
        string id = Guid.NewGuid().ToString("N");
        string stage = Path.Combine(profiles, id);
        string? expired = Settings.Previous;
        bool activated = false;
        try
        {
            using var archive = ZipFile.OpenRead(zipPath);
            var entries = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
            long total = 0;
            foreach (var entry in archive.Entries)
            {
                if (entry.FullName.EndsWith('/') && entry.Length == 0)
                {
                    CheckName(entry.FullName.TrimEnd('/'));
                    continue;
                }
                CheckName(entry.FullName);
                int unixMode = (entry.ExternalAttributes >> 16) & 0xF000;
                if (unixMode == 0xA000 || (entry.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0 ||
                    !entries.TryAdd(entry.FullName, entry))
                    throw new InvalidDataException("O ZIP contém um link ou arquivo duplicado.");
                total = checked(total + entry.Length);
                if (total > ExpandedLimit || entries.Count > 4096)
                    throw new InvalidDataException("O conteúdo do ZIP excede o limite do perfil.");
            }

            if (!entries.Remove("profile.json", out var description) || description.Length > 1024 * 1024)
                throw new InvalidDataException("Use um ZIP de perfil VRISING VIVA com profile.json.");
            await using var manifestStream = description.Open();
            var manifest = await JsonSerializer.DeserializeAsync<ProfileManifest>(manifestStream, LocalFiles.Json, token);
            ValidateManifest(manifest, entries, expectedVersion);
            LocalFiles.EnsureSpace(profiles, total);
            Directory.CreateDirectory(stage);

            long copied = 0;
            foreach (var (name, hash) in manifest!.Files)
            {
                token.ThrowIfCancellationRequested();
                string target = Path.Combine(stage, name.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
                await using var input = entries[name].Open();
                await using var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, true);
                byte[] buffer = new byte[65536];
                long written = 0;
                int read;
                while ((read = await input.ReadAsync(buffer, token)) > 0)
                {
                    written += read;
                    if (written > entries[name].Length)
                        throw new InvalidDataException($"Tamanho incorreto no ZIP: {name}");
                    digest.AppendData(buffer.AsSpan(0, read));
                    await output.WriteAsync(buffer.AsMemory(0, read), token);
                }
                if (written != entries[name].Length ||
                    !Convert.ToHexString(digest.GetHashAndReset()).Equals(hash, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Verificação SHA-256 falhou: {name}");
                copied += written;
                progress?.Report(new("Validando e importando o perfil…", (double)copied / total));
            }
            LocalFiles.Write(Path.Combine(stage, "profile.json"), manifest);
            token.ThrowIfCancellationRequested();
            Save(Settings with { Active = id, Previous = Settings.Active });
            activated = true;
            return new(id, stage, manifest);
        }
        finally
        {
            if (!activated)
                LocalFiles.DeleteDirectory(profiles, stage);
            else if (expired is not null && ValidId(expired) && expired != Settings.Previous)
            {
                try { LocalFiles.DeleteDirectory(profiles, Path.Combine(profiles, expired)); }
                catch (IOException) { /* Keep a locked backup rather than failing the completed import. */ }
                catch (UnauthorizedAccessException) { }
            }
        }
    }

    public static Version? ParseVersion(string? text) =>
        text is not null && Regex.IsMatch(text, @"\A(?:0|[1-9][0-9]*)\.(?:0|[1-9][0-9]*)\.(?:0|[1-9][0-9]*)\z")
        && Version.TryParse(text, out var version) ? version : null;

    private static void ValidateManifest(ProfileManifest? manifest, Dictionary<string, ZipArchiveEntry> entries, Version? expected)
    {
        var version = ParseVersion(manifest?.Version);
        if (manifest is not { Format: 1, Id: "vrising-viva" } || version is null ||
            ParseVersion(manifest.WolfDashVersion) is null || manifest.Files is null ||
            (expected is not null && version != expected))
            throw new InvalidDataException("Identidade ou versão do perfil inválida.");
        var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, hash) in manifest.Files)
        {
            CheckName(name);
            if (!Allowed(name) || !files.Add(name) || !entries.ContainsKey(name) ||
                hash is null || !Regex.IsMatch(hash, @"\A[0-9a-fA-F]{64}\z"))
                throw new InvalidDataException($"Arquivo não reconhecido no perfil: {name}");
        }
        if (files.Count != entries.Count || Required.Any(name => !files.Contains(name) || entries[name].Length == 0))
            throw new InvalidDataException("O pacote está incompleto ou contém arquivos fora do manifesto.");
    }

    private static bool Allowed(string name) =>
        name is "winhttp.dll" or "doorstop_config.ini" or ".doorstop_version" or "LEIA-ME.txt" or "changelog.txt" ||
        new[] { "dotnet/", "BepInEx/core/", "BepInEx/config/", "BepInEx/patchers/", "BepInEx/plugins/", "Fontes-e-creditos/" }
            .Any(prefix => name.StartsWith(prefix, StringComparison.Ordinal));

    private static void CheckName(string name)
    {
        foreach (string part in name.Split('/'))
            if (part.Length is 0 or > 160 || part.EndsWith('.') || part.EndsWith(' ') ||
                part.Any(c => c < ' ' || "\\:<>|\"?*".Contains(c)) ||
                Regex.IsMatch(part.Split('.')[0], @"\A(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])\z", RegexOptions.IgnoreCase))
                throw new InvalidDataException("O ZIP contém um caminho de arquivo inválido.");
    }

    private static bool ValidId(string id) => Guid.TryParseExact(id, "N", out _);

    private ProfileRevision? ReadRevision(string? id)
    {
        if (id is null || !ValidId(id))
            return null;
        string folder = Path.Combine(profiles, id);
        LocalFiles.RejectLinkedPath(folder);
        var manifest = LocalFiles.Read<ProfileManifest>(Path.Combine(folder, "profile.json"));
        return manifest is null ? null : new(id, folder, manifest);
    }

    private void Save(LauncherSettings settings)
    {
        LocalFiles.Write(settingsPath, settings);
        Settings = settings;
    }
}
