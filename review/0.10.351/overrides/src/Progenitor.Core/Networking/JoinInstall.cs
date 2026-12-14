using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Progenitor.Networking;
/// <summary>JOINFLOW2: what one Thunderstore install from the join screens does.</summary>
internal enum JoinInstallKind
{
    /// <summary>A required mod this client lacks.</summary>
    Install = 0,
    /// <summary>A required mod this client has at an older version.</summary>
    Update = 1,
    /// <summary>This client is ahead: the server's exact older version is installed and the newer copy is kept (JOINFLOW4).</summary>
    UseVersion = 2,
    /// <summary>A checked recommended mod.</summary>
    Recommended = 3,
}

/// <summary>JOINFLOW2: where one row's install is.</summary>
internal enum JoinInstallPhase
{
    Queued = 0,
    Resolving = 1,
    Downloading = 2,
    Installing = 3,
    /// <summary>Written to <c>progenitor-reload</c> and loaded in this session.</summary>
    Loaded = 4,
    /// <summary>Written to <c>progenitor-pending</c>: loads at the next start of the game.</summary>
    AfterRestart = 5,
    /// <summary>Something went wrong on the way (a download, a write).</summary>
    Failed = 6,
    /// <summary>An install rule refused it (size, side, mod manager, version gone, …).</summary>
    Refused = 7,
}

/// <summary>JOINFLOW2: one row of a batch, as the screens asked for it.</summary>
internal sealed class JoinInstallRequest
{
    public JoinInstallRequest(string key, string name, string package, string version, JoinInstallKind kind, bool required, string? replaces = null, string? modId = null, Plugins.NetworkVersionRule versionRule = Plugins.NetworkVersionRule.Exact)
    {
    }

    /// <summary>The row's key: a required row's mod id, or a recommended row's key.</summary>
    public string Key { get; }
    public string Name { get; }
    /// <summary>Thunderstore <c>Owner-Name</c>.</summary>
    public string Package { get; }
    /// <summary>The exact version the server named.</summary>
    public string Version { get; }
    public JoinInstallKind Kind { get; }
    public bool Required { get; }
    /// <summary>For <see cref = "JoinInstallKind.UseVersion"/>: the newer version this replaces.</summary>
    public string Replaces { get; }
    /// <summary>The server's version rule for the mod: the lookup honors it as the handshake does.</summary>
    public Plugins.NetworkVersionRule VersionRule { get; }
    /// <summary>The plugin id the server named (empty for a recommended row without one).</summary>
    public string ModId { get; }
    /// <summary>
    /// JOINFLOW4: for <see cref = "JoinInstallKind.UseVersion"/>, the newer copy is kept (parked) for other servers rather
    /// than replaced. False with <see cref = "KeepReason"/> when it cannot be kept (another tool's copy, a plugins copy).
    /// </summary>
    public bool Keeps { get; init; }
    /// <summary>JOINFLOW4: the kept copy leaves now (the reloader can unload it); false: it stays loaded until the next start.</summary>
    public bool KeepsNow { get; init; }
    /// <summary>JOINFLOW4: why the newer copy cannot be kept, or empty.</summary>
    public string KeepReason { get; init; }
    /// <summary>
    /// LOCALJOIN1 (debug): the package is the configured local test index's (<c>[Install] LocalIndexPath</c>), not one the
    /// server named: no Thunderstore trust is asked or recorded for it, and its words name the local test source.
    /// </summary>
    public bool LocalTest { get; init; }
    /// <summary><c>Owner-Name@1.2.0</c>, the form the trust store records.</summary>
    public string PackageVersion => default !;
}

/// <summary>JOINFLOW2: how one row ended (or where it is).</summary>
internal sealed class JoinInstallOutcome
{
    public JoinInstallOutcome(JoinInstallPhase phase, string reason = "", string pluginId = "", string path = "")
    {
    }

    public JoinInstallPhase Phase { get; }
    public string Reason { get; }
    public string PluginId { get; }
    public string Path { get; }
}

/// <summary>JOINFLOW2: one row's state while a batch runs and after, for the screens and the readback.</summary>
internal sealed class JoinInstallRowState
{
    internal JoinInstallRowState(JoinInstallRequest request)
    {
    }

    public JoinInstallRequest Request { get; }
    public JoinInstallPhase Phase { get; internal set; }
    /// <summary>Download progress 0–100, or -1 when the size is not known.</summary>
    public int Percent { get; internal set; }
    public string Reason { get; internal set; }
    public string PluginId { get; internal set; }
    public string Path { get; internal set; }
    public bool Terminal => default !;
    public bool Succeeded => default !;

    internal JoinInstallRowState Copy()
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: the seam that installs one package (live: the Install tab's catalog service).</summary>
internal interface IJoinPackageInstaller
{
    /// <summary>
    /// Install <paramref name = "request"/>; report each phase (and the download percent, -1 when unknown)
    /// through <paramref name = "progress"/>. Never throws for an ordinary failure: the outcome names it.
    /// </summary>
    Task<JoinInstallOutcome> InstallAsync(JoinInstallRequest request, Action<JoinInstallPhase, int> progress, CancellationToken cancellationToken);
}

/// <summary>
/// JOINFLOW2: one "Install N mods" press — every row at once, at most <see cref = "Concurrency"/> at a time. A
/// failed row never stops the others. The batch belongs to the join, not to the screens: closing them does
/// not stop it. Thread-safe; <see cref = "Changed"/> is raised on worker threads.
/// </summary>
internal sealed class JoinInstallBatch
{
    /// <summary>How many packages download and install at once.</summary>
    public const int DefaultConcurrency = 2;
    private readonly object _gate;
    private readonly List<JoinInstallRowState> _rows;
    private readonly IJoinPackageInstaller _installer;
    private readonly CancellationTokenSource _cancel;
    private int _running;
    private int _maxRunning;
    private Task? _all;
    public JoinInstallBatch(IReadOnlyList<JoinInstallRequest> requests, IJoinPackageInstaller installer, int concurrency = DefaultConcurrency)
    {
    }

    public int Concurrency { get; }

    /// <summary>The most rows that ran at the same time (tests).</summary>
    public int MaxRunning
    {
        get
        {
            return default !;
        }
    }

    /// <summary>A row changed phase or progress, or the batch finished (raised on a worker thread).</summary>
    public event Action? Changed;
    /// <summary>A copy of every row's state.</summary>
    public IReadOnlyList<JoinInstallRowState> Rows
    {
        get
        {
            return default !;
        }
    }

    public JoinInstallRowState? Row(string key)
    {
        return default !;
    }

    public bool Done
    {
        get
        {
            return default !;
        }
    }

    public bool Started => default !;

    /// <summary>Start every row (idempotent). The returned task ends when every row ended.</summary>
    public Task Start()
    {
        return default !;
    }

    /// <summary>Stop rows that have not started writing (Core going down). A row mid-write still ends.</summary>
    public void Cancel()
    {
    }

    private Task RunOne(JoinInstallRowState row, SemaphoreSlim gate)
    {
        return default !;
    }

    private void Update(JoinInstallRowState row, JoinInstallPhase phase, int percent)
    {
    }

    private void Finish(JoinInstallRowState row, JoinInstallOutcome outcome)
    {
    }

    private void Raise()
    {
    }
}

/// <summary>JOINFLOW2: what the screens offer once a batch ended.</summary>
internal enum JoinAfterInstall
{
    /// <summary>Nothing was installed by this batch.</summary>
    Nothing = 0,
    /// <summary>A required mod is still not satisfied (a row failed or was refused, or another row still needs the admins).</summary>
    Incomplete = 1,
    /// <summary>Every required mod is satisfied with mods loaded now: reconnect at once.</summary>
    JoinNow = 2,
    /// <summary>A required or checked mod loads only at the next start: restart and rejoin.</summary>
    RestartNeeded = 3,
}

/// <summary>JOINFLOW2: the Join now / restart decision, game-free.</summary>
internal static class JoinAfterInstallPolicy
{
    /// <summary>
    /// After a batch: <see cref = "JoinAfterInstall.RestartNeeded"/> when any required row or checked
    /// recommended row was written for the next start; <see cref = "JoinAfterInstall.Incomplete"/> when a
    /// required row that needs attention is neither loaded nor waiting for the restart; else
    /// <see cref = "JoinAfterInstall.JoinNow"/>. A required row this batch loaded counts even before the page
    /// model sees the new plugin.
    /// </summary>
    public static JoinAfterInstall Decide(JoinPageModel model, IReadOnlyList<JoinInstallRowState>? rows)
    {
        return default !;
    }
}

/// <summary>
/// JOINFLOW2: the trust step for Thunderstore installs a server named. The packages are public, but the server
/// chose them, so one confirmation per server per batch: asked unless this host and key already confirmed every
/// package of the batch (a retry, or the rest after a restart). Recorded with the trust store
/// (<see cref = "TrustedOperatorsFile.ThunderstoreAcks"/>), separate from the server-copy acknowledgement.
/// </summary>
internal static class JoinThunderstoreTrust
{
    public const int MaxPackagesPerAck = 64;
    public const int MaxAcks = 200;
    /// <summary>True unless this host and key confirmed every <c>Owner-Name@version</c> in <paramref name = "packages"/>.</summary>
    public static bool NeedsPrompt(TrustedOperatorsFile? file, string host, string spki, IReadOnlyCollection<string> packages)
    {
        return default !;
    }

    /// <summary>When this host and key last confirmed a batch (<c>Oct 4, 2026</c>), or empty.</summary>
    public static string LastConfirmed(TrustedOperatorsFile? file, string host, string spki)
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: what the Thunderstore confirmation shows.</summary>
internal sealed class JoinThunderstoreFacts
{
    public string ServerName { get; set; }
    public string Host { get; set; }
    public string Fingerprint { get; set; }
    /// <summary>The operator key the prompt was shown for; Install records the confirmation only for this key.</summary>
    public string Spki { get; set; }
    public string FirstSeen { get; set; }
    /// <summary>The fingerprint pinned for this address under another key (the key changed), or empty.</summary>
    public string PreviousFingerprint { get; set; }
    /// <summary>When that previous key was first seen (<c>Oct 4, 2026</c>), or empty.</summary>
    public string PreviousSeen { get; set; }
    public IReadOnlyList<JoinInstallRequest> Requests { get; set; }
    /// <summary>
    /// JOINTURNON: the installed-but-off mods the same press turns on (checked recommended rows). Listed on the one
    /// confirmation; they need none of their own and are turned on only when Install is pressed.
    /// </summary>
    public IReadOnlyList<JoinTurnOnTarget> TurnOns { get; set; }
}
