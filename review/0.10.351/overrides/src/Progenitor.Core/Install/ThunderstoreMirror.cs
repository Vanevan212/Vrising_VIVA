using System;

namespace Progenitor.Install;
/// <summary>
/// LOCALTS1 (dev only, user instruction 2026-10-09): a local stand-in for Thunderstore that new versions can be published
/// to (<c>tools/local-thunderstore</c>). <c>[Install] DevThunderstoreUrl</c> (cfg only, empty by default) names its base
/// URL; while it is set <b>and</b> this is a developer tree (<c>[Reload] WatchCore = true</c>, written by
/// <c>tools/deploy.ps1</c>) or <c>[Install] AllowDevThunderstore = true</c>, the client's index, package downloads, icons
/// and README requests go to it instead of thunderstore.io. The URL must be a loopback address (<c>127.0.0.1</c>,
/// <c>localhost</c>, <c>[::1]</c>); it is the only place plain http is accepted, so the https-only rule for real use is
/// unchanged. Anything else (a non-loopback host, no dev signal) leaves the mirror off and is logged once.
/// The server's remote installs follow <c>[RemoteInstall] ThunderstoreBaseUrl</c>, which accepts the same loopback http
/// URL under the same dev rule (<see cref = "AllowsHttpBase"/>).
/// </summary>
internal static class ThunderstoreMirror
{
    public const string Section = "Install";
    public const string UrlKey = "DevThunderstoreUrl";
    public const string AllowKey = "AllowDevThunderstore";
    public const string CommunityIndexPath = "/c/v-rising/api/v1/package/";
    public const string UrlDescription = "Developer testing only. The base URL of a local Thunderstore stand-in (tools/local-thunderstore), for example " + "http://127.0.0.1:27450. Used only on a loopback address and only in a developer tree ([Reload] WatchCore = true) " + "or with AllowDevThunderstore = true. Empty (the default) uses thunderstore.io.";
    public const string AllowDescription = "Developer testing only. Lets DevThunderstoreUrl take effect outside a developer tree. Off by default.";
    /// <summary>The configured URL (live: the shared cfg). Null: nothing configured.</summary>
    internal static Func<string?>? UrlProbe { get; set; }
    /// <summary>The dev signal (live: WatchCore or AllowDevThunderstore).</summary>
    internal static Func<bool>? DevProbe { get; set; }

    private static readonly object Gate;
    private static BepInEx.Configuration.ConfigEntry<string>? _url;
    private static BepInEx.Configuration.ConfigEntry<bool>? _allow;
    private static bool _bindTried;
    private static bool? _watchCore;
    private static void BindOnce()
    {
    }

    private static string? LiveUrl()
    {
        return default !;
    }

    private static bool LiveDev()
    {
        return default !;
    }

    private static string _lastNote;
    /// <summary>Tests: the configured URL and dev signal for this test flow only (null: the probes).</summary>
    internal static (string? Url, bool Dev)? TestOverride
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    private static readonly System.Threading.AsyncLocal<(string? Url, bool Dev)?> TestOverrideLocal;
    /// <summary>Why the mirror is on or off (readback and the log).</summary>
    public static string Note
    {
        get
        {
            return default !;
        }
    }

    public static bool Active => default !;
    /// <summary>The mirror's base (no trailing slash), or null when it is off.</summary>
    public static Uri? Base => default !;
    public static string IndexUrl => default !;
    public static string IconRoot => default !;
    public static string ExperimentalPackageRoot => default !;

    /// <summary>A URL on the active mirror (same scheme, host and port).</summary>
    public static bool IsMirrorUrl(string? url)
    {
        return default !;
    }

    public static bool IsMirrorUri(Uri? u)
    {
        return default !;
    }

    /// <summary>The fetcher's https rule lets this http URL through: it is on the active loopback mirror.</summary>
    public static bool AllowsHttp(Uri? u)
    {
        return default !;
    }

    /// <summary>
    /// The server's <c>ThunderstoreBaseUrl</c> may be plain http when it is a loopback address and the dev signal is on.
    /// </summary>
    public static bool AllowsHttpBase(Uri? u)
    {
        return default !;
    }

    /// <summary>A loopback http(s) base URL, or null with the reason.</summary>
    public static Uri? ParseLoopback(string? text, out string why)
    {
        why = default !;
        return default !;
    }

    private static Uri? Resolve(out string note)
    {
        note = default !;
        return default !;
    }

    // ---- INSTALLERR1: the session fallback ---------------------------------------------------------------------------
    private static string? _fallbackFor;
    private static readonly System.Threading.AsyncLocal<string?> TestFallbackLocal;
    private static string? FallbackFor
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    private static bool IsFallenBack(Uri u)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLERR1 (user decision 2026-10-14): the active stand-in refused the connection, so this process uses
    /// thunderstore.io until it ends or <c>DevThunderstoreUrl</c> names another address. The cfg is never edited. True when
    /// the fallback started now (false: no stand-in active, or already fallen back).
    /// </summary>
    public static bool FallBackForSession()
    {
        return default !;
    }

    /// <summary>The configured stand-in is set and allowed, but this session fell back to thunderstore.io from it.</summary>
    public static bool SessionFallbackActive
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Tests: forget the fallback of this test flow.</summary>
    internal static void ResetFallbackForTests()
    {
    }

    private static void Log(string note)
    {
    }

    private static string Trim(Uri b)
    {
        return default !;
    }
}
