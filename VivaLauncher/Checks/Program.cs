using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using VivaLauncher;

const string BaseVersion = "0.10.350";
const string NextVersion = "0.10.351";
const string CorvoPayload = "BepInEx/patchers/Viva.ProfilePayload.dll";
string profileZip = Path.GetFullPath(args[0]);
string root = Path.GetFullPath(args[1]);
Directory.CreateDirectory(root);
if (args.Length == 4 && args[2] == "--upgrade-profile")
{
    var upgradeStore = new ProfileStore(Path.Combine(root, "launcher"));
    var previous = await upgradeStore.ImportAsync(profileZip, null, default);
    var updated = await upgradeStore.ImportAsync(Path.GetFullPath(args[3]), null, default);
    Check(Version.Parse(updated.Manifest.Version) > Version.Parse(previous.Manifest.Version),
        "The update advances the profile version.");
    Check(upgradeStore.Active?.Id == updated.Id && upgradeStore.Previous?.Id == previous.Id,
        "The new profile is active and the previous profile is available.");
    Check(updated.Manifest.Files.ContainsKey(CorvoPayload) && File.Exists(Path.Combine(updated.Folder, CorvoPayload)) &&
        !updated.Manifest.Files.ContainsKey("BepInEx/progenitor-reload/Viva.ChefeCorvoPreview.dll"),
        "The Raven King payload passes hash validation using directories accepted by the original launcher.");
    upgradeStore.Rollback();
    Check(upgradeStore.Active?.Id == previous.Id, "Rollback restores the previous profile.");
    return;
}
if (args.Length == 3 && args[2] == "--github")
{
    using var github = new HttpClient { Timeout = TimeSpan.FromSeconds(40) };
    var liveUpdates = new Updates(github);
    using var limit = new CancellationTokenSource(TimeSpan.FromMinutes(3));
    var release = await liveUpdates.CheckAsync(installed: null, limit.Token);
    Check(release is not null, "The newest stable GitHub release is offered to a fresh installation.");
    Check(await liveUpdates.CheckAsync(release!.Version, limit.Token) is null,
        "The current version is not offered to itself.");
    string downloaded = await liveUpdates.DownloadAsync(release, Path.Combine(root, "downloads"), null, limit.Token);
    var liveStore = new ProfileStore(Path.Combine(root, "launcher"));
    var liveRevision = await liveStore.ImportAsync(downloaded, null, limit.Token, release.Version);
    Check(liveRevision.Manifest.Version == release.Version.ToString(), "The real GitHub ZIP passed both SHA-256 checks and installed.");
    File.Delete(downloaded);
    return;
}
if (args.Length >= 3)
{
    var actualSteam = SteamGame.Inspect(args[2]) ?? throw new InvalidOperationException("V Rising not detected.");
    var realStore = new ProfileStore(Path.Combine(root, "launcher"));
    var profile = realStore.Active ?? await realStore.ImportAsync(profileZip, null, default);
    var actualRuntime = new GameRuntime();
    string prepared = await actualRuntime.PrepareAsync(actualSteam, root, profile, null, default);
    Console.WriteLine($"PROFILE_FOLDER={prepared}");
    if (args.Length == 4 && args[3] == "--launch")
    {
        string log = Path.Combine(prepared, "BepInEx", "LogOutput.log");
        var previousWrite = File.GetLastWriteTimeUtc(log);
        Environment.SetEnvironmentVariable("PROGENITOR_HEADLESS", "1");
        Environment.SetEnvironmentVariable("PROGENITOR_HEADLESS_CAMERAS", "1");
        Environment.SetEnvironmentVariable("PROGENITOR_INSTANCE", "viva-steam-profile-validation");
        var process = actualRuntime.Launch(actualSteam, prepared, ["-batchmode", "-noVideo",
            "-logFile", Path.Combine(root, "unity.log")]);
        try
        {
            Check(string.Equals(process.MainModule?.FileName, Path.Combine(actualSteam.Folder, "VRising.exe"),
                StringComparison.OrdinalIgnoreCase), "The running executable is the installed Steam game.");
            using var deadline = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            while (!process.HasExited)
            {
                if (File.GetLastWriteTimeUtc(log) > previousWrite)
                {
                    using var input = new StreamReader(File.Open(log, FileMode.Open, FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete));
                    string output = input.ReadToEnd();
                    string itemRuntime = Path.Combine(prepared, "BepInEx", "progenitor-core");
                    if (output.Contains($"Loading [WolfDashMechanic {profile.Manifest.WolfDashVersion}]") &&
                        output.Contains("Chainloader startup complete") &&
                        (!profile.Manifest.Files.ContainsKey(CorvoPayload) ||
                            (File.Exists(Path.Combine(prepared, "BepInEx", "progenitor-reload", "Viva.ChefeCorvoPreview.dll")) &&
                             output.Contains("loaded VIVA Chefe-Corvo Preview 1.2.16 from Viva.ChefeCorvoPreview.dll."))) &&
                        Directory.Exists(itemRuntime) &&
                        Directory.EnumerateFiles(itemRuntime, "build-client-*.json", SearchOption.AllDirectories).Any())
                    {
                        Console.WriteLine("WolfDashMechanic loaded and Progenitor stored its diagnostics in the profile.");
                        return;
                    }
                }
                await Task.Delay(1000, deadline.Token);
            }
            throw new InvalidOperationException($"The game exited before loading the profile ({process.ExitCode}).");
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill();
                await process.WaitForExitAsync();
            }
            process.Dispose();
            await actualRuntime.RecoverLaunchAsync(root);
        }
    }
    return;
}

var store = new ProfileStore(Path.Combine(root, "launcher"));
var original = await store.ImportAsync(profileZip, null, default);
Check(original.Manifest.Version == BaseVersion && original.Manifest.WolfDashVersion == BaseVersion, "Initial profile imports.");

string apps = Path.Combine(root, "steam", "steamapps");
string steam = Path.Combine(apps, "common", "VRising");
Directory.CreateDirectory(Path.Combine(steam, "VRising_Data"));
Directory.CreateDirectory(Path.Combine(steam, "BepInEx"));
foreach (var name in new[] { "VRising.exe", "GameAssembly.dll", "UnityPlayer.dll", "baselib.dll",
    "VRising_Data/globalgamemanagers", "BepInEx/old.dll" })
    File.WriteAllText(Path.Combine(steam, name), name);
File.WriteAllText(Path.Combine(apps, "appmanifest_1604030.acf"), "\"buildid\" \"23521359\"");
var game = SteamGame.Inspect(steam) ?? throw new InvalidOperationException("V Rising fixture was not detected.");
var before = Fingerprints(steam);

bool running = true;
var runtime = new GameRuntime(gameRunning: () => running);
await Expect<InvalidOperationException>(() => runtime.PrepareAsync(game, root, original, null, default), "Game open blocks changes.");
running = false;
await Expect<IOException>(() => new GameRuntime(_ => 0, () => false)
    .PrepareAsync(game, root, original, null, default), "Insufficient disk space blocks profile preparation.");
string runtimeFolder = await runtime.PrepareAsync(game, root, original, null, default);
Check(File.Exists(Path.Combine(runtimeFolder, "winhttp.dll")) &&
    !File.Exists(Path.Combine(runtimeFolder, "BepInEx", "old.dll")) &&
    !File.Exists(Path.Combine(runtimeFolder, "VRising.exe")) &&
    !Directory.Exists(Path.Combine(runtimeFolder, "VRising_Data")), "The profile does not duplicate Steam files or inherit its mods.");
string workspace = Path.GetDirectoryName(runtimeFolder)!;
string loader = Path.Combine(steam, "winhttp.dll");
DoorstopBootstrap.Prepare(game, runtimeFolder, workspace);
Check(File.Exists(loader), "A clean installation receives the temporary loader.");
await runtime.RecoverLaunchAsync(root);
Check(!File.Exists(loader) && before.SequenceEqual(Fingerprints(steam)), "Recovery removes the temporary loader and restores the Steam folder.");
File.Copy(Path.Combine(runtimeFolder, "winhttp.dll"), loader);
DoorstopBootstrap.Prepare(game, runtimeFolder, workspace);
await runtime.RecoverLaunchAsync(root);
Check(File.Exists(loader), "An identical pre-existing loader is preserved.");
File.WriteAllText(loader, "other loader");
await Expect<IOException>(() => Task.Run(() => DoorstopBootstrap.Prepare(game, runtimeFolder, workspace)),
    "A conflicting loader stops the launch instead of being overwritten.");
Check(File.ReadAllText(loader) == "other loader", "The conflicting loader keeps its original contents.");
File.Delete(loader);

string local = Path.Combine(runtimeFolder, "BepInEx", "config", "player.cfg");
File.WriteAllText(local, "player-specific configuration");
string interop = Path.Combine(runtimeFolder, "BepInEx", "interop", "existing-cache");
Directory.CreateDirectory(Path.GetDirectoryName(interop)!);
File.WriteAllText(interop, "compatible generated data");
string oldName = "jogo-" + Path.GetFileName(runtimeFolder)["perfil-".Length..];
string legacy = Path.Combine(workspace, oldName);
Directory.Move(runtimeFolder, legacy);
File.WriteAllText(Path.Combine(legacy, "VRising.exe"), "previous version's game copy");
File.WriteAllText(Path.Combine(workspace, "active-runtime.json"), JsonSerializer.Serialize(legacy));
Check(await runtime.PrepareAsync(game, root, original, null, default) == runtimeFolder &&
    File.ReadAllText(local) == "player-specific configuration" && File.Exists(interop) &&
    !File.Exists(Path.Combine(runtimeFolder, "VRising.exe")) && File.Exists(Path.Combine(legacy, "VRising.exe")),
    "The old installation migrates config and compatible caches into the profile without copying or removing the game.");

string testZip = Path.Combine(root, "update.zip");
const string NewFile = "BepInEx/plugins/review-test.txt";
using (var baseZip = ZipFile.OpenRead(profileZip))
using (var transformed = ZipFile.Open(testZip, ZipArchiveMode.Create))
{
    var manifest = JsonSerializer.Deserialize<ProfileManifest>(baseZip.GetEntry("profile.json")!.Open(),
        new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    foreach (var entry in baseZip.Entries.Where(entry => entry.FullName != "profile.json"))
    {
        using var input = entry.Open();
        using var output = transformed.CreateEntry(entry.FullName, CompressionLevel.Fastest).Open();
        input.CopyTo(output);
    }
    var sample = Encoding.UTF8.GetBytes("update fixture");
    using (var added = transformed.CreateEntry(NewFile).Open()) added.Write(sample);
    manifest.Files.Add(NewFile, Convert.ToHexString(SHA256.HashData(sample)));
    using var target = transformed.CreateEntry("profile.json").Open();
    JsonSerializer.Serialize(target, manifest with { Version = NextVersion }, new JsonSerializerOptions(JsonSerializerDefaults.Web));
}
string invalid = Path.Combine(root, "bad.zip");
using (var malicious = ZipFile.Open(invalid, ZipArchiveMode.Create)) malicious.CreateEntry("../bad.dll");
await Expect<InvalidDataException>(() => store.ImportAsync(invalid, null, default), "Path traversal in the ZIP is rejected.");
using (var cancelled = new CancellationTokenSource())
    await Expect<OperationCanceledException>(() => store.ImportAsync(testZip, new CancelAfterFirstEntry(cancelled), cancelled.Token),
        "Canceled import keeps the active version.");
Check(store.Active!.Id == original.Id, "The initial profile is still active after a rejected import.");

byte[] newBytes = File.ReadAllBytes(testZip);
string tag = $"viva-profile-{NextVersion}";
string download = $"https://github.com/Vanevan212/Vrising_VIVA/releases/download/{tag}/VRISING-VIVA-Perfil-{NextVersion}.zip";
var asset = new { name = $"VRISING-VIVA-Perfil-{NextVersion}.zip", state = "uploaded", size = newBytes.Length,
    digest = "sha256:" + Convert.ToHexString(SHA256.HashData(newBytes)), browser_download_url = download };
string feed = JsonSerializer.Serialize(new[]
{
    new { tag_name = "viva-profile-0.10.353", draft = true, prerelease = false, body = "Draft", assets = new[]
        { asset with { name = "VRISING-VIVA-Perfil-0.10.353.zip", browser_download_url = download.Replace(NextVersion, "0.10.353") } } },
    new { tag_name = "viva-profile-0.10.352", draft = false, prerelease = true, body = "Preview", assets = new[]
        { asset with { name = "VRISING-VIVA-Perfil-0.10.352.zip", browser_download_url = download.Replace(NextVersion, "0.10.352") } } },
    new { tag_name = tag, draft = false, prerelease = false, body = "Novidades de teste", assets = new[] { asset } }
});
using var goodHttp = new HttpClient(new TestFeed(feed, newBytes));
using var brokenHttp = new HttpClient(new TestFeed(feed, newBytes[..128]));
var releases = new Updates(goodHttp);
var initial = await releases.CheckAsync(installed: null, default);
Check(initial?.Version == Version.Parse(NextVersion), "A fresh launcher selects the latest stable published profile.");
var update = await releases.CheckAsync(Version.Parse(BaseVersion), default);
Check(update?.Version == Version.Parse(NextVersion) && update.Notes.Contains("Novidades"), "Stable update and its notes are shown.");
string downloads = Path.Combine(root, "downloads");
await Expect<InvalidDataException>(() => new Updates(brokenHttp).DownloadAsync(update!, downloads, null, default),
    "An interrupted download is rejected before activation.");
Check(!Directory.EnumerateFiles(downloads).Any() && store.Active?.Id == original.Id, "Failed download leaves no active change.");
string verified = await releases.DownloadAsync(update!, downloads, null, default);
var upgraded = await store.ImportAsync(verified, null, default, update!.Version);
File.Delete(verified);
string playerData = Path.Combine(workspace, "dados-do-jogador");
Directory.CreateDirectory(playerData);
string save = Path.Combine(playerData, "player-save.txt");
File.WriteAllText(save, "existing save");
string lockedLog = Path.Combine(runtimeFolder, "BepInEx", "LogOutput.log");
File.WriteAllText(lockedLog, "existing log");
string upgradedRuntime;
using (File.Open(lockedLog, FileMode.Open, FileAccess.Read, FileShare.Read))
{
    upgradedRuntime = await runtime.PrepareAsync(game, root, upgraded, null, default);
    Check(upgradedRuntime != runtimeFolder &&
        File.Exists(Path.Combine(upgradedRuntime, NewFile)) &&
        File.Exists(Path.Combine(upgradedRuntime, Path.GetRelativePath(runtimeFolder, interop))) &&
        File.ReadAllText(Path.Combine(upgradedRuntime, Path.GetRelativePath(runtimeFolder, local))) == "player-specific configuration" &&
        File.ReadAllText(lockedLog) == "existing log" && File.ReadAllText(save) == "existing save",
        "Updating with an open BepInEx log preserves player data and starts a separate runtime.");
}
File.WriteAllText(Path.Combine(upgradedRuntime, Path.GetRelativePath(runtimeFolder, local)), "changed after updating");
store.Rollback();
Check(store.Active!.Id == original.Id, "Rollback selects the previous profile.");
Check(await runtime.PrepareAsync(game, root, store.Active!, null, default) == runtimeFolder &&
    !File.Exists(Path.Combine(runtimeFolder, NewFile)) && File.ReadAllText(local) == "changed after updating",
    "Rollback restores old mods and keeps player options.");
Check(before.SequenceEqual(Fingerprints(steam)), "Every original Steam fixture file remains byte-identical.");

string otherRuntimeParent = Path.Combine(root, "outro-disco");
store.SaveLocations(steam, otherRuntimeParent);
store.SaveLocations(steam, root);
Check(new ProfileStore(Path.Combine(root, "launcher")).Settings.RuntimeParents!.Contains(otherRuntimeParent),
    "Changing the runtime location keeps the previous location available for uninstall.");
string unrelatedWorkspace = Path.Combine(otherRuntimeParent, "VRISING-VIVA-runtime");
Directory.CreateDirectory(unrelatedWorkspace);
string unrelatedFile = Path.Combine(unrelatedWorkspace, "keep.txt");
File.WriteAllText(unrelatedFile, "not created by the launcher");
runtime.RemoveWorkspace(otherRuntimeParent, steam);
Check(File.Exists(unrelatedFile), "Uninstall preserves a directory without the launcher ownership marker.");
running = true;
await Expect<InvalidOperationException>(() => Task.Run(() => runtime.RemoveWorkspace(root, steam)),
    "An open game blocks uninstall.");
running = false;
DoorstopBootstrap.Prepare(game, runtimeFolder, workspace);
runtime.RemoveWorkspace(root, steam);
runtime.RemoveWorkspace(root, steam);
Check(!Directory.Exists(workspace) && before.SequenceEqual(Fingerprints(steam)),
    "Uninstall removes the owned workspace and temporary loader while preserving the Steam installation.");
Console.WriteLine("All launcher checks passed.");

static string[] Fingerprints(string folder) => Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
    .Order(StringComparer.Ordinal).Select(path => Path.GetRelativePath(folder, path) + "=" +
        Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)))).ToArray();

static void Check(bool value, string text)
{
    if (!value) throw new InvalidOperationException(text);
    Console.WriteLine(text);
}

static async Task Expect<T>(Func<Task> action, string text) where T : Exception
{
    try { await action(); }
    catch (T) { Console.WriteLine(text); return; }
    throw new InvalidOperationException(text);
}

sealed class TestFeed(string feed, byte[] zip) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpContent content = request.RequestUri!.Host == "api.github.com"
            ? new StringContent(feed, Encoding.UTF8, "application/json") : new ByteArrayContent(zip);
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
    }
}

sealed class CancelAfterFirstEntry(CancellationTokenSource cancellation) : IProgress<LauncherProgress>
{
    public void Report(LauncherProgress value) => cancellation.Cancel();
}
