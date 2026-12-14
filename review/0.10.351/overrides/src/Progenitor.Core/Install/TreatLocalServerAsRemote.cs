using System;
using System.IO;

namespace Progenitor.Install;
/// <summary>
/// REMOTETEST1 (requested 2026-10-03): <c>[Install] TreatLocalServerAsRemote</c>. When on, a
/// connected server that is the configured local folder's server is still handled through the
/// remote-install route (<see cref = "ServerRouteSelector.Decide"/> sets
/// <see cref = "ServerRoute.ForcedRemote"/>), so the remote wire, the admin list and the server's own
/// Thunderstore fetch can be exercised against a server on this PC. While disconnected, server
/// management stays disabled rather than falling back to its local folder.
///
/// <para><b>Live edits (REMOTEUNREACH1).</b> BepInEx reads a <c>.cfg</c> once; an edit made while
/// the game runs never reaches the bound entry, so live the switch only took effect after a Core hot
/// swap. Reloading the shared <c>ConfigFile</c> would fire every other subscriber's SettingChanged,
/// and a file watcher is a process-lifetime resource Bootstrap owns. So the value is read straight
/// off the file instead: at most once a second, only when the file's write time moved, a plain text
/// read of this one key — no event, no write-back, nothing that outlives this Core generation. The
/// bound entry is the fallback when the file has no such line.</para>
/// </summary>
internal static class TreatLocalServerAsRemote
{
    public const string Key = Config.ConfigHelper.TreatLocalServerAsRemoteKey;
    /// <summary>Test seam: overrides the config entry and the file.</summary>
    internal static bool? TestValue { get; set; }
    /// <summary>How often the file's write time is looked at (the route is decided many times a frame).</summary>
    internal static TimeSpan RecheckInterval { get; set; }

    private static readonly object Gate;
    private static string? _path;
    private static DateTime _stamp;
    private static long _length;
    private static bool? _fileValue;
    private static DateTime _checkedUtc;
    public static bool Resolve()
    {
        return default !;
    }

    /// <summary>
    /// The key's value as the file says it now, or null when the file has no such line (or cannot be
    /// read). Re-reads only when <see cref = "RecheckInterval"/> passed and the write time or length moved.
    /// </summary>
    internal static bool? FromFile(string path, DateTime nowUtc)
    {
        return default !;
    }

    /// <summary>The <c>[Install]</c> section's <c>TreatLocalServerAsRemote = true|false</c>, or null when absent or unreadable.</summary>
    internal static bool? ParseKey(string? text)
    {
        return default !;
    }

    /// <summary>Test seam: forget the cached file read.</summary>
    internal static void ResetForTests()
    {
    }
}
