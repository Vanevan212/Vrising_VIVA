using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Configuration;
using Progenitor.Config;
using Progenitor.Dev;
using Progenitor.Networking;
using Progenitor.WorldRestore;

namespace Progenitor.Install;
/// <summary>
/// AUTOUPDATE3, server: the live seams of <see cref = "ServerAutoUpdate"/>: the <c>[AutoUpdate]</c> section of the server's
/// <c>progenitor.cfg</c>, its own install catalog (built like the remote installer's, owner <c>auto-update</c> in the
/// Thunderstore traffic lines), the version store over the server's folder, the players online, the world-loaded and
/// player-connected events, the pre-update backup (<see cref = "ServerBackupsJob"/>), the save-and-quit stop path
/// (<see cref = "ServerStopCommand"/>), the admin notices (<see cref = "JoinAdminServer.SendUpdateNotice"/>) and the Server tab's
/// actions. A tick once a second runs the cadence, the held updates and Restart when empty. Server only; context-owned: every
/// seam is dropped at uninstall.
/// </summary>
internal static class ServerAutoUpdateLive
{
    private static readonly object Owner;
    private static bool _installed;
    private static int _generation;
    private static IDisposable? _worldLoaded;
    private static IDisposable? _connected;
    private static ModVersionService? _store;
    private static InstallCatalogService? _catalog;
    private static string _catalogUrl;
    private static readonly object CatalogGate;
    private static ConfigEntry<string>? _mods;
    private static ConfigEntry<string>? _majors;
    private static ConfigEntry<int>? _checkHours;
    private static ConfigEntry<bool>? _restartWhenEmpty;
    private static ConfigEntry<int>? _emptyMinutes;
    private static ConfigEntry<bool>? _backup;
    private static ConfigEntry<int>? _backupKeep;
    private static ConfigEntry<int>? _skipHours;
    private static ConfigEntry<int>? _warnMinutes;
    private static ConfigEntry<string>? _exclude;
    private static ConfigEntry<string>? _pins;
    private static ConfigEntry<string>? _hostRestarts;
    internal static void Install()
    {
    }

    internal static void Uninstall()
    {
    }

    // ---- settings --------------------------------------------------------------------------------------------
    private static void Bind(ConfigFile file)
    {
    }

    /// <summary>
    /// Bridge: write one <c>[AutoUpdate]</c> entry as the operator would in the cfg (no lock, no admin check: the bridge is
    /// the developer's own). Null when stored, else why not.
    /// </summary>
    internal static string? SetForBridge(string key, string value)
    {
        return default !;
    }

    /// <summary>The settings now (Off until bound: fail closed).</summary>
    internal static ServerUpdateSettings ReadSettings()
    {
        return default !;
    }

    // ---- the store, the catalog and the pipeline ---------------------------------------------------------------
    private static ModVersionService? Store()
    {
        return default !;
    }

    /// <summary>The auto-updater's own catalog (rebuilt when the remote installer's Thunderstore base URL changes).</summary>
    private static InstallCatalogService? Catalog(string root, out RemoteInstallSettings settings)
    {
        settings = default !;
        return default !;
    }

    private static ServerUpdatePipeline Pipeline(string root)
    {
        return default !;
    }

    private static ServerApprovedImage Approve(string root, InstallPlanSet set, string version)
    {
        return default !;
    }

    /// <summary>A dependency is installed when the ledger names it or the server's installed state finds a copy of it.</summary>
    private static bool DependencyInstalled(string root, string key)
    {
        return default !;
    }

    /// <summary>Do clients need any of these plugins: the server asks for it at the handshake (any level but client-only), or the policy requires it.</summary>
    private static bool ClientsNeed(IReadOnlyList<string> pluginIds)
    {
        return default !;
    }

    private static LoadFacts LoadFactsOf(string pluginId, string stem)
    {
        return default !;
    }

    // ---- backups -------------------------------------------------------------------------------------------
    private static string? StartBackup(string label, int keep, Action<BackupOutcome> done)
    {
        return default !;
    }

    private static IReadOnlyList<WorldBackupEntry> BackupEntries()
    {
        return default !;
    }

    // ---- the Server tab -----------------------------------------------------------------------------------
    private static (bool Ok, string Error, string Note) Action(string op, RemoteInstallActor actor)
    {
        return default !;
    }

    private static JoinAdminUpdates State()
    {
        return default !;
    }
}
