using System;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using BepInEx;
using BepInEx.Configuration;
using Progenitor.SelfUpdate;

namespace Progenitor.Install;
/// <summary>
/// AUTOUPDATE5: the live half of <see cref = "SelfUpdates"/>: the probes (Bootstrap by reflection, the cached index, the
/// settings, the apply window) and a once-a-second tick on <see cref = "Plugin.Frame"/>. Installed and removed with Core.
/// </summary>
internal static class SelfUpdatesLive
{
    private static readonly object Owner;
    private static Action? _frame;
    private static double _next;
    private static ConfigEntry<string>? _mode;
    private static ConfigEntry<bool>? _devOverride;
    private static bool _bindTried;
    private static byte[]? _shaBytes;
    private static string _coreSha;
    public static void Install()
    {
    }

    public static void Uninstall()
    {
    }

    private static double Now()
    {
        return default !;
    }

    private static void OnFrame()
    {
    }

    private static void Wire()
    {
    }

    // ---- settings -------------------------------------------------------------------------------------------
    private static void Bind()
    {
    }

    // ---- facts ----------------------------------------------------------------------------------------------
    private static SelfFacts ReadFacts()
    {
        return default !;
    }

    private static Assembly? BootstrapAssembly => default !;

    private static string BootIdentityText(string property)
    {
        return default !;
    }

    private static string? BootstrapPath()
    {
        return default !;
    }

    private static string BootstrapVersion()
    {
        return default !;
    }

    private static byte[]? CoreBytes()
    {
        return default !;
    }

    /// <summary>The loaded Core image's sha256 (the feature table's <c>coreSha</c>), or empty when Bootstrap is absent.</summary>
    internal static string RunningCoreSha()
    {
        return default !;
    }

    /// <summary>The loaded Core image's sha256 (the bytes Bootstrap loaded this generation from), cached per byte array.</summary>
    private static string CoreSha()
    {
        return default !;
    }

    /// <summary>A mod manager's profile: a <c>manifest.json</c> beside Bootstrap (one folder per package) or a known profile path.</summary>
    internal static bool LooksLikeModManager(string bootstrapPath)
    {
        return default !;
    }

    private static bool DevBridgeLoaded()
    {
        return default !;
    }

    /// <summary>A ledger <c>framework</c> pair names exactly these Bootstrap and Core images (a server folder this client installed).</summary>
    private static bool LedgerNames(string coreSha, string bootSha)
    {
        return default !;
    }

    // ---- download, swap, status -----------------------------------------------------------------------------
    /// <summary>The index URL this process's index reads cache (client: the Install tab's; server: the remote installer's base).</summary>
    private static string IndexUrl()
    {
        return default !;
    }

    /// <summary>
    /// A server's Check now is phase 3's: one conditional request by the server's auto-updater (owner <c>auto-update</c>, its
    /// backoff), which leaves the body in the cache detection reads.
    /// </summary>
    private static Task<string> ServerCheckIndex(CancellationToken ct)
    {
        return default !;
    }

    private static ConditionalIndexFetch? _check;
    private static string _checkUrl;
    /// <summary>One conditional request (owner <c>auto-update</c>) over this process's cached copy of the index it reads.</summary>
    private static Task<string> CheckIndexAsync(CancellationToken ct)
    {
        return default !;
    }

    private static Task<(byte[]? Bytes, string Error)> DownloadAsync(string url, long max, CancellationToken ct)
    {
        return default !;
    }

    private static string RequestSwap(string reason)
    {
        return default !;
    }

    private static (bool, string, string) ReadReloadStatus()
    {
        return default !;
    }

    // ---- the apply window -----------------------------------------------------------------------------------
    private static string ClientWindow()
    {
        return default !;
    }

    /// <summary>
    /// A server applies when it is empty for phase 3's quiet period: <c>[AutoUpdate] EmptyMinutes</c> (default 5) on the
    /// server auto-updater's own empty gate (the time since the last player left, reset by a connect).
    /// </summary>
    private static string ServerWindow()
    {
        return default !;
    }
}
