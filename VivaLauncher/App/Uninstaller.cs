using System.Diagnostics;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace VivaLauncher;

internal static class Uninstaller
{
    private const string RegistryPath = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\VRISING VIVA";

    internal static void Register()
    {
        using var entry = Registry.CurrentUser.CreateSubKey(RegistryPath);
        entry.SetValue("DisplayName", "VRISING VIVA");
        entry.SetValue("DisplayVersion", typeof(App).Assembly.GetName().Version!.ToString(3));
        entry.SetValue("DisplayIcon", App.InstalledExe + ",0");
        entry.SetValue("InstallLocation", App.Home);
        entry.SetValue("UninstallString", $"\"{App.InstalledExe}\" --uninstall");
        entry.SetValue("NoModify", 1, RegistryValueKind.DWord);
        entry.SetValue("NoRepair", 1, RegistryValueKind.DWord);
    }

    internal static void Remove()
    {
        var runtime = new GameRuntime();
        runtime.RequireClosed();
        var settings = new ProfileStore(App.Home).Settings;
        var parents = (settings.RuntimeParents ?? []).ToHashSet(StringComparer.OrdinalIgnoreCase);
        parents.Add(App.DefaultRuntimeParent);
        if (settings.RuntimeParent is { } selected)
            parents.Add(selected);
        string? steamFolder = settings.SteamFolder ?? SteamGame.Discover()?.Folder;
        foreach (string parent in parents)
            runtime.RemoveWorkspace(parent, steamFolder);

        RemoveShortcuts();
        foreach (var entry in new DirectoryInfo(App.Home).EnumerateFileSystemInfos())
        {
            if (string.Equals(entry.FullName, App.InstalledExe, StringComparison.OrdinalIgnoreCase))
                continue;
            if (entry is DirectoryInfo directory)
                directory.Delete(recursive: (entry.Attributes & FileAttributes.ReparsePoint) == 0);
            else
                entry.Delete();
        }
        DeleteExecutableAfterExit();
    }

    private static void RemoveShortcuts()
    {
        Type shellType = Type.GetTypeFromProgID("WScript.Shell") ?? throw new IOException("Atalhos indisponíveis.");
        dynamic shell = Activator.CreateInstance(shellType)!;
        foreach (var folder in new[] { Environment.SpecialFolder.Programs, Environment.SpecialFolder.DesktopDirectory })
        {
            string directory = Environment.GetFolderPath(folder);
            if (string.IsNullOrEmpty(directory))
                continue;
            string link = Path.Combine(directory, "VRISING VIVA.lnk");
            if (File.Exists(link) && string.Equals((string)shell.CreateShortcut(link).TargetPath, App.InstalledExe,
                    StringComparison.OrdinalIgnoreCase))
                File.Delete(link);
        }
    }

    private static void DeleteExecutableAfterExit()
    {
        static string Literal(string value) => "'" + value.Replace("'", "''") + "'";

        // The launcher executable stays locked until this process exits.
        string script = $$"""
            $ErrorActionPreference = 'Stop'
            try {
                Wait-Process -Id {{Environment.ProcessId}} -ErrorAction SilentlyContinue
                [IO.File]::Delete({{Literal(App.InstalledExe)}})
                [IO.Directory]::Delete({{Literal(App.Home)}})
                $parent = {{Literal(App.DefaultRuntimeParent)}}
                if ([IO.Directory]::Exists($parent) -and -not [IO.Directory]::EnumerateFileSystemEntries($parent).GetEnumerator().MoveNext()) {
                    [IO.Directory]::Delete($parent)
                }
                [Microsoft.Win32.Registry]::CurrentUser.DeleteSubKeyTree({{Literal(RegistryPath)}}, $false)
            } catch {
                Add-Type -AssemblyName PresentationFramework
                [void][System.Windows.MessageBox]::Show($_.Exception.Message, 'Desinstalar VRISING VIVA')
            }
            """;
        using var process = Process.Start(new ProcessStartInfo(
            Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = Environment.SystemDirectory,
            ArgumentList =
            {
                "-NoProfile", "-EncodedCommand", Convert.ToBase64String(Encoding.Unicode.GetBytes(script))
            }
        }) ?? throw new IOException("Não foi possível finalizar a desinstalação.");
    }
}
