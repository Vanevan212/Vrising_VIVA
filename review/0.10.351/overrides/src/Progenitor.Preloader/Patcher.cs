using System;
using System.Diagnostics;
using System.IO;
using BepInEx;
using BepInEx.Preloader.Core.Patching;
using Progenitor.PluginActions;

namespace Progenitor.Preloader;

/// <summary>Extracts the bundled item runtime and starts the session log.</summary>
[PatcherPluginInfo(Guid, "Progenitor Preloader", "1.0.0")]
public sealed class Patcher : BasePatcher
{
    /// <summary>The patcher's GUID. Never a chainloader plugin GUID.</summary>
    public const string Guid = "progenitor.preloader";

    private static readonly string[] GameExecutables = { "VRising", "VRisingServer" };

    /// <inheritdoc />
    public override void Initialize()
    {
        // SUPPORT1: this session's copy of the log first, so a crashed session survives the next start.
        try { Log.LogInfo(SessionLogListener.Attach()); }
        catch { /* the game must start */ }

        // A mod-manager install carries Core's folder as BepInEx/patchers/.../progenitor-files.zip (PackagePayload.cs);
        // it is unpacked here, before Bootstrap looks for BepInEx/progenitor-core/Progenitor.dll.
        try
        {
            string root = Paths.BepInExRootPath;
            string? here = null;
            try { here = Path.GetDirectoryName(typeof(Patcher).Assembly.Location); }
            catch { /* no location: search BepInEx/patchers */ }
            PackagePayload.Apply(
                root,
                PackagePayload.Find(root, here, line => Log.LogWarning(line)),
                line => Log.LogInfo(line),
                line => Log.LogWarning(line),
                OtherGameProcessRunning);
        }
        catch (Exception e)
        {
            try { Log.LogWarning("Progenitor preloader: " + e.Message); }
            catch { /* the game must start */ }
        }

    }

    /// <summary>
    /// True when another game process of this install runs; the rule is
    /// the executable path (a VRising/VRisingServer process whose
    /// path cannot be read counts as running).
    /// </summary>
    private static bool OtherGameProcessRunning()
    {
        string gameRoot = Paths.GameRootPath ?? "";
        int self = Environment.ProcessId;
        foreach (var name in GameExecutables)
        {
            Process[] processes;
            try { processes = Process.GetProcessesByName(name); }
            catch { continue; }

            foreach (var process in processes)
            {
                try
                {
                    int pid;
                    try { pid = process.Id; }
                    catch { continue; }

                    string? file;
                    try { file = process.MainModule?.FileName; }
                    catch { file = null; } // access denied, or it is exiting

                    if (IsSameGameInstallation(file, gameRoot, self, pid)) return true;
                }
                finally
                {
                    process.Dispose();
                }
            }
        }

        return false;
    }

    private static bool IsSameGameInstallation(string? executable, string root, int self, int pid)
    {
        if (pid == self || string.IsNullOrWhiteSpace(root)) return false;
        if (string.IsNullOrWhiteSpace(executable)) return true;
        var rootPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        var exePath = Path.GetFullPath(executable);
        return exePath.StartsWith(rootPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }
}