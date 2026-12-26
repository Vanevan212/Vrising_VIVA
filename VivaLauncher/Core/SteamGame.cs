using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace VivaLauncher;

public sealed record SteamGame(string Folder, string Build)
{
    public const string AppId = "1604030";
    private static readonly string[] GameFiles = ["VRising.exe", "GameAssembly.dll", "UnityPlayer.dll", "baselib.dll"];

    public static SteamGame? Discover()
    {
        if (!OperatingSystem.IsWindows())
            return null;
        using var steam = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam");
        var root = steam?.GetValue("SteamPath") as string;
        if (string.IsNullOrWhiteSpace(root) || !Directory.Exists(root))
            return null;
        var roots = new List<string> { root };
        string libraries = Path.Combine(root, "steamapps", "libraryfolders.vdf");
        if (File.Exists(libraries))
        {
            foreach (Match match in Regex.Matches(File.ReadAllText(libraries), "\"path\"\\s+\"([^\"]+)\""))
                roots.Add(match.Groups[1].Value.Replace(@"\\", @"\"));
        }
        foreach (string library in roots.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            string apps = Path.Combine(library, "steamapps");
            string manifest = Path.Combine(apps, $"appmanifest_{AppId}.acf");
            if (!File.Exists(manifest))
                continue;
            string folder = Field(File.ReadAllText(manifest), "installdir");
            if (folder.Length > 0 && Path.GetFileName(folder) == folder &&
                Inspect(Path.Combine(apps, "common", folder)) is { } game)
                return game;
        }
        return null;
    }

    public static SteamGame? Inspect(string folder)
    {
        folder = Path.GetFullPath(folder);
        if (GameFiles.Any(name => !File.Exists(Path.Combine(folder, name))) ||
            !Directory.Exists(Path.Combine(folder, "VRising_Data")) ||
            !File.Exists(Path.Combine(folder, "VRising_Data", "globalgamemanagers")))
            return null;
        string? apps = Directory.GetParent(folder)?.Parent?.FullName;
        string manifest = Path.Combine(apps ?? folder, $"appmanifest_{AppId}.acf");
        if (File.Exists(manifest))
        {
            string id = Field(File.ReadAllText(manifest), "buildid");
            if (id.Length > 0 && id.All(char.IsAsciiDigit))
                return new(folder, id);
        }
        return null;
    }

    private static string Field(string contents, string name) =>
        Regex.Match(contents, $"\"{Regex.Escape(name)}\"\\s+\"([^\"]*)\"").Groups[1].Value;
}
