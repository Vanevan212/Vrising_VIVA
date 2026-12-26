using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace VivaLauncher;

public sealed class GameRuntime(Func<string, long>? freeSpace = null, Func<bool>? gameRunning = null)
{
    private static readonly string[] ManagedFiles = ["BepInEx", "dotnet", "winhttp.dll", "doorstop_config.ini", ".doorstop_version"];
    private const long WorkingSpace = 512L * 1024 * 1024;
    private const string Stamp = ".viva-profile.json";
    private const string ActiveRuntimeFile = "active-runtime.json";

    public bool IsGameRunning()
    {
        if (gameRunning is not null)
            return gameRunning();
        var games = Process.GetProcessesByName("VRising");
        try { return games.Any(game => !game.HasExited); }
        finally { foreach (var game in games) game.Dispose(); }
    }

    public void RequireClosed()
    {
        if (IsGameRunning())
            throw new InvalidOperationException("Feche o V Rising para continuar.");
    }

    public void RemoveWorkspace(string parent, string? steamFolder)
    {
        RequireClosed();
        parent = Path.GetFullPath(parent);
        string workspace = Path.Combine(parent, "VRISING-VIVA-runtime");
        if (!Directory.Exists(workspace))
            return;
        if (steamFolder is not null &&
            (LocalFiles.Inside(steamFolder, workspace) || LocalFiles.Inside(workspace, steamFolder)))
            throw new IOException("A pasta de execução coincide com a instalação da Steam.");
        LocalFiles.RejectLinkedPath(workspace);
        string marker = Path.Combine(workspace, ".viva-workspace");
        if (!File.Exists(marker) || (File.GetAttributes(marker) & FileAttributes.ReparsePoint) != 0 ||
            File.ReadAllText(marker) != "VRISING VIVA")
            return;
        DoorstopBootstrap.Recover(workspace);
        LocalFiles.DeleteDirectory(parent, workspace);
    }

    public async Task RecoverLaunchAsync(string parent)
    {
        string workspace = Path.Combine(Path.GetFullPath(parent), "VRISING-VIVA-runtime");
        for (int attempt = 0; !IsGameRunning(); attempt++)
        {
            try
            {
                DoorstopBootstrap.Recover(workspace);
                return;
            }
            catch (Exception error) when (attempt < 12 && (error is IOException or UnauthorizedAccessException))
            {
                // Windows may still hold the native DLL briefly after the game exits.
                await Task.Delay(250);
            }
        }
    }

    public string? LogPath(SteamGame game, string parent)
    {
        string workspace = Workspace(game, parent);
        string active = LocalFiles.Read<string>(Path.Combine(workspace, ActiveRuntimeFile)) ?? "";
        string bep = Path.Combine(IsCurrentBuildRuntime(game, workspace, active) ?
            active : ProfileFolder(game, workspace), "BepInEx");
        return new[] { "LogOutput.log", "LogOutput.txt" }.Select(name => Path.Combine(bep, name)).FirstOrDefault(File.Exists);
    }

    public async Task<string> PrepareAsync(SteamGame game, string parent, ProfileRevision profile,
        IProgress<LauncherProgress>? progress, CancellationToken token)
    {
        RequireClosed();
        string workspace = Workspace(game, parent);
        Directory.CreateDirectory(workspace);
        string owned = Path.Combine(workspace, ".viva-workspace");
        if (!File.Exists(owned))
        {
            if (Directory.EnumerateFileSystemEntries(workspace).Any())
                throw new IOException("A pasta de execução já contém outros arquivos. Selecione outra pasta.");
            File.WriteAllText(owned, "VRISING VIVA");
        }

        string configs = Path.Combine(workspace, "config");
        DoorstopBootstrap.Recover(workspace);
        if (!Guid.TryParseExact(profile.Id, "N", out _))
            throw new IOException("Identificador de perfil inválido.");
        string runtime = ProfileFolder(game, workspace) + "-" + profile.Id;
        string current = Path.Combine(workspace, ActiveRuntimeFile);
        var oldRuntime = LocalFiles.Read<string>(current);
        if (oldRuntime is not null && LocalFiles.Inside(workspace, oldRuntime) &&
            string.Equals(Path.GetDirectoryName(oldRuntime), workspace, StringComparison.OrdinalIgnoreCase) &&
            (Path.GetFileName(oldRuntime).StartsWith("jogo-", StringComparison.Ordinal) ||
             Path.GetFileName(oldRuntime).StartsWith("perfil-", StringComparison.Ordinal)))
        {
            LocalFiles.RejectLinkedPath(oldRuntime);
            Recover(oldRuntime);
            await LocalFiles.CopyTreeAsync(Path.Combine(oldRuntime, "BepInEx", "config"), configs, token);
        }
        else
            oldRuntime = null;

        LocalFiles.RejectLinkedPath(runtime);
        Directory.CreateDirectory(runtime);
        Recover(runtime);
        if (LocalFiles.Read<InstalledProfile>(Path.Combine(runtime, Stamp))?.Id != profile.Id)
        {
            await ApplyProfileAsync(runtime, configs, oldRuntime, profile, progress, token);
        }
        else if (!string.Equals(runtime, oldRuntime, StringComparison.OrdinalIgnoreCase))
            await LocalFiles.CopyTreeAsync(configs, Path.Combine(runtime, "BepInEx", "config"), token);

        RequireClosed();
        LocalFiles.Write(current, runtime);
        return runtime;
    }

    public Process Launch(SteamGame game, string runtime, IReadOnlyList<string>? gameArguments = null)
    {
        RequireClosed();
        var steam = Process.GetProcessesByName("steam");
        try
        {
            if (steam.Length == 0)
                throw new InvalidOperationException("Abra a Steam e entre na sua conta antes de jogar.");
        }
        finally { foreach (var process in steam) process.Dispose(); }

        string workspace = Directory.GetParent(runtime)?.FullName ?? throw new IOException("Pasta de perfil inválida.");
        if (!IsCurrentBuildRuntime(game, workspace, runtime) ||
            !string.Equals(runtime, LocalFiles.Read<string>(Path.Combine(workspace, ActiveRuntimeFile)),
                StringComparison.OrdinalIgnoreCase) ||
            LocalFiles.Read<InstalledProfile>(Path.Combine(runtime, Stamp)) is null ||
            LocalFiles.Inside(game.Folder, runtime))
            throw new IOException("Pasta de perfil inválida.");
        if (SteamGame.Inspect(game.Folder)?.Build != game.Build)
            throw new IOException("A Steam atualizou o jogo durante a preparação. Clique em Jogar com mods novamente.");

        string playerData = Path.Combine(workspace, "dados-do-jogador");
        LocalFiles.RejectLinkedPath(playerData);
        Directory.CreateDirectory(playerData);
        var start = new ProcessStartInfo(Path.Combine(game.Folder, "VRising.exe"))
        {
            WorkingDirectory = runtime,
            UseShellExecute = false
        };
        // Doorstop uses these process-local markers to disable or skip initialization.
        start.Environment.Remove("DOORSTOP_DISABLE");
        start.Environment.Remove("DOORSTOP_INITIALIZED");
        start.Environment["SteamAppId"] = SteamGame.AppId;
        start.Environment["SteamGameId"] = SteamGame.AppId;
        start.Environment["BEPINEX_PRELOADER_LOG"] = Path.Combine(runtime, "preloader.log");
        start.ArgumentList.Add("--doorstop-enabled");
        start.ArgumentList.Add("true");
        start.ArgumentList.Add("--doorstop-target-assembly");
        start.ArgumentList.Add(Path.Combine(runtime, "BepInEx", "core", "BepInEx.Unity.IL2CPP.dll"));
        start.ArgumentList.Add("--doorstop-clr-runtime-coreclr-path");
        start.ArgumentList.Add(Path.Combine(runtime, "dotnet", "coreclr.dll"));
        start.ArgumentList.Add("--doorstop-clr-corlib-dir");
        start.ArgumentList.Add(Path.Combine(runtime, "dotnet"));
        start.ArgumentList.Add("--doorstop-redirect-output-log");
        start.ArgumentList.Add("false");
        start.ArgumentList.Add("-persistentDataPath");
        start.ArgumentList.Add(playerData);
        if (gameArguments is not null)
            foreach (string argument in gameArguments)
                start.ArgumentList.Add(argument);

        DoorstopBootstrap.Prepare(game, runtime, workspace);
        try
        {
            return Process.Start(start) ?? throw new IOException("O V Rising não iniciou.");
        }
        catch
        {
            DoorstopBootstrap.Recover(workspace);
            throw;
        }
    }

    private async Task ApplyProfileAsync(string runtime, string configs, string? previous, ProfileRevision profile,
        IProgress<LauncherProgress>? progress, CancellationToken token)
    {
        RequireClosed();
        string loader = LoaderFingerprint(profile.Manifest);
        bool compatibleCache = previous is not null &&
            LocalFiles.Read<InstalledProfile>(Path.Combine(previous, Stamp))?.Loader == loader;
        string[] caches = ["interop", "unity-libs"];
        long cacheBytes = compatibleCache ? caches.Sum(name =>
        {
            string cache = Path.Combine(previous!, "BepInEx", name);
            LocalFiles.RejectLinkedPath(cache);
            return Directory.Exists(cache) ? LocalFiles.Files(cache).Sum(file => file.Length) : 0;
        }) : 0;
        LocalFiles.EnsureSpace(runtime, ProfileBytes(profile) + cacheBytes + WorkingSpace, freeSpace);
        progress?.Report(new("Preparando o perfil de mods…"));
        foreach (string name in ManagedFiles)
        {
            string source = Path.Combine(profile.Folder, name);
            string target = Path.Combine(runtime, name);
            if (Directory.Exists(source))
                await LocalFiles.CopyTreeAsync(source, target, token);
            else
                await LocalFiles.CopyAsync(source, target, token);
        }
        await LocalFiles.CopyTreeAsync(configs, Path.Combine(runtime, "BepInEx", "config"), token);
        if (compatibleCache)
            foreach (string cache in caches)
                await LocalFiles.CopyTreeAsync(Path.Combine(previous!, "BepInEx", cache),
                    Path.Combine(runtime, "BepInEx", cache), token);
        token.ThrowIfCancellationRequested();
        RequireClosed();
        LocalFiles.Write(Path.Combine(runtime, Stamp), new InstalledProfile(profile.Id, loader));
    }

    // Recover transactions left behind by launchers that updated the same folder.
    private static void Recover(string runtime)
    {
        string transaction = Path.Combine(runtime, ".viva-overlay");
        if (!Directory.Exists(transaction))
            return;
        LocalFiles.RejectLinkedPath(transaction);
        var journal = LocalFiles.Read<OverlayJournal>(Path.Combine(transaction, "journal.json"));
        if (journal is not null && LocalFiles.Read<InstalledProfile>(Path.Combine(runtime, Stamp))?.Id != journal.Id)
        {
            foreach (string name in ManagedFiles)
            {
                string file = Path.Combine(runtime, name);
                string saved = Path.Combine(transaction, "old", name);
                if (!Exists(saved) && journal.OldNames.Contains(name))
                    continue;
                if (Directory.Exists(file))
                    LocalFiles.DeleteDirectory(runtime, file);
                else
                    File.Delete(file);
                if (Exists(saved))
                    Move(saved, file);
            }
        }
        LocalFiles.DeleteDirectory(runtime, transaction);
    }

    private static string Workspace(SteamGame game, string parent)
    {
        string workspace = Path.Combine(Path.GetFullPath(parent), "VRISING-VIVA-runtime");
        if (LocalFiles.Inside(game.Folder, workspace) || LocalFiles.Inside(workspace, game.Folder))
            throw new IOException("Escolha uma pasta de execução fora da instalação da Steam.");
        LocalFiles.RejectLinkedPath(workspace);
        return workspace;
    }

    private static string ProfileFolder(SteamGame game, string workspace, string prefix = "perfil")
    {
        if (game.Build.Length == 0 || !game.Build.All(char.IsAsciiDigit))
            throw new IOException("Build da Steam inválida.");
        string source = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(game.Folder.ToUpperInvariant())))[..12];
        return Path.Combine(workspace, $"{prefix}-{game.Build}-{source}");
    }

    private static bool IsCurrentBuildRuntime(SteamGame game, string workspace, string runtime)
    {
        string basePath = ProfileFolder(game, workspace);
        if (string.Equals(runtime, basePath, StringComparison.OrdinalIgnoreCase))
            return true;
        string prefix = basePath + "-";
        return runtime.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
            Guid.TryParseExact(runtime[prefix.Length..], "N", out _);
    }

    private static string LoaderFingerprint(ProfileManifest manifest) => string.Join("|", manifest.Files
        .Where(file => file.Key.StartsWith("BepInEx/core/", StringComparison.Ordinal) ||
            file.Key.StartsWith("dotnet/", StringComparison.Ordinal) ||
            file.Key is "winhttp.dll" or "doorstop_config.ini" or ".doorstop_version")
        .OrderBy(file => file.Key, StringComparer.Ordinal).Select(file => file.Value));

    private static bool Exists(string path) => File.Exists(path) || Directory.Exists(path);

    private static long ProfileBytes(ProfileRevision profile) =>
        LocalFiles.Files(profile.Folder).Sum(file => file.Length);

    private static void Move(string source, string destination)
    {
        if (Directory.Exists(source))
            Directory.Move(source, destination);
        else
            File.Move(source, destination);
    }

    private sealed record InstalledProfile(string Id, string Loader);
    private sealed record OverlayJournal(string Id, string[] OldNames);
}
