using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace VivaLauncher;

public sealed record ProfileUpdate(Version Version, string Notes, Uri Download, long Bytes, string Sha256);

public sealed class Updates
{
    private const string Repository = "Vanevan212/Vrising_VIVA";
    private const string TagPrefix = "viva-profile-";
    private const long Limit = 512L * 1024 * 1024;
    private readonly HttpClient http;

    public Updates(HttpClient client)
    {
        http = client;
        http.DefaultRequestHeaders.UserAgent.ParseAdd("VRISING-VIVA-Launcher/1.0");
    }

    public async Task<ProfileUpdate?> CheckAsync(Version? installed, CancellationToken token)
    {
        var releases = await http.GetFromJsonAsync<Release[]>(
            $"https://api.github.com/repos/{Repository}/releases?per_page=100", token) ?? [];
        return releases.Where(release => !release.Draft && !release.Prerelease)
            .Select(ReadRelease)
            .OfType<ProfileUpdate>()
            .Where(update => installed is null || update.Version > installed)
            .OrderByDescending(update => update.Version)
            .FirstOrDefault();
    }

    public async Task<string> DownloadAsync(ProfileUpdate update, string temporaryDirectory,
        IProgress<LauncherProgress>? progress, CancellationToken token)
    {
        LocalFiles.RejectLinkedPath(temporaryDirectory);
        LocalFiles.EnsureSpace(temporaryDirectory, update.Bytes);
        Directory.CreateDirectory(temporaryDirectory);
        string target = Path.Combine(temporaryDirectory, Guid.NewGuid().ToString("N") + ".zip");
        try
        {
            using var response = await http.GetAsync(update.Download, HttpCompletionOption.ResponseHeadersRead, token);
            response.EnsureSuccessStatusCode();
            using var digest = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            await using (var source = await response.Content.ReadAsStreamAsync(token))
            await using (var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, true))
            {
                byte[] buffer = new byte[65536];
                long total = 0;
                int read;
                while ((read = await source.ReadAsync(buffer, token)) > 0)
                {
                    total += read;
                    if (total > update.Bytes)
                        throw new InvalidDataException("A atualização contém mais dados do que o esperado.");
                    digest.AppendData(buffer.AsSpan(0, read));
                    await output.WriteAsync(buffer.AsMemory(0, read), token);
                    progress?.Report(new($"Baixando o perfil {update.Version}…", (double)total / update.Bytes));
                }
                if (total != update.Bytes || !Convert.ToHexString(digest.GetHashAndReset())
                    .Equals(update.Sha256, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("O download não corresponde ao SHA-256 publicado.");
            }
            return target;
        }
        catch
        {
            File.Delete(target);
            throw;
        }
    }

    private static ProfileUpdate? ReadRelease(Release release)
    {
        if (release.Tag is null || !release.Tag.StartsWith(TagPrefix, StringComparison.Ordinal))
            return null;
        string versionText = release.Tag[TagPrefix.Length..];
        var version = ProfileStore.ParseVersion(versionText);
        if (version is null)
            return null;

        string name = $"VRISING-VIVA-Perfil-{versionText}.zip";
        string expected = $"https://github.com/{Repository}/releases/download/{release.Tag}/{name}";
        var matches = release.Assets?.Where(item => item.Name == name).Take(2).ToArray();
        if (matches is not { Length: 1 })
            return null;
        var asset = matches[0];
        if (asset is not { State: "uploaded", Bytes: > 0 and <= Limit, Digest: not null } ||
            asset.Url != expected || !Regex.IsMatch(asset.Digest, @"\Asha256:[0-9a-fA-F]{64}\z"))
            return null;
        return new(version, release.Body ?? "", new Uri(expected), asset.Bytes, asset.Digest["sha256:".Length..]);
    }

    private sealed record Release([property: JsonPropertyName("tag_name")] string? Tag,
        bool Draft, bool Prerelease, string? Body, Asset[]? Assets);

    private sealed record Asset(string? Name, string? State, [property: JsonPropertyName("size")] long Bytes,
        string? Digest, [property: JsonPropertyName("browser_download_url")] string? Url);
}
