using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.WorldRestore;

namespace Progenitor.Install;
/// <summary>AUTOUPDATE3: one read of the package index for a server pass.</summary>
internal sealed class ServerIndexRead
{
    public bool Ok { get; init; }
    public string Error { get; init; }
    public IReadOnlyList<CatalogEntry> Entries { get; init; }
    /// <summary>A network request was made (else the cached body answered).</summary>
    public bool Requested { get; init; }
    /// <summary>A 304: the body on disk was confirmed current.</summary>
    public bool NotModified { get; init; }
    public string Stamp { get; init; }
    /// <summary>Is a key one of the operator's local index (<c>[Install] LocalIndexPath</c>).</summary>
    public Func<string, bool>? IsLocal { get; init; }
}

/// <summary>AUTOUPDATE3: the verified image of one update, ready for the version store.</summary>
internal sealed class ServerApprovedImage
{
    public byte[] Bytes { get; init; }
    public string Sha256 { get; init; }
    public string Version { get; init; }
    public string PluginId { get; init; }
    public bool Hot { get; init; }
    public string NotHotReason { get; init; }
    public ParkedLedgerRow? Ledger { get; init; }
    /// <summary>Why no image could be approved (the update cannot go through the version store), or empty.</summary>
    public string Error { get; init; }
}

/// <summary>AUTOUPDATE3: the install pipeline as the server's passes use it (live: a catalog like the remote installer's).</summary>
internal sealed class ServerUpdatePipeline
{
    /// <summary>Read the index: <c>true</c> makes one conditional request, <c>false</c> serves the cached body only.</summary>
    public Func<bool, CancellationToken, Task<ServerIndexRead>> ReadIndex { get; set; }
    public Func<string, CancellationToken, Task<InspectCallResult>> Inspect { get; set; }
    public Func<string, CancellationToken, Task<InstallPlanSet>> Plan { get; set; }
    /// <summary>The approved image of a planned update (main thread), or one with <see cref = "ServerApprovedImage.Error"/>.</summary>
    public Func<InstallPlanSet, string, ServerApprovedImage> Approve { get; set; }
    public Action<string> Release { get; set; }
    /// <summary>Is a package installed (a dependency of an update that is not new).</summary>
    public Func<string, bool> Installed { get; set; }
}

/// <summary>
/// AUTOUPDATE3 (M6.3, auto-update phase 3): the server's update detection, Notify and Automatic modes, applying, rollback,
/// Restart when empty, Restart now, the pre-update world backup and the admin notices (docs/auto-update.md, Server). Every
/// decision is in the pure types of <c>ServerUpdateModel.cs</c>; this holds the state and runs the steps through seams the
/// live wiring sets (<c>ServerAutoUpdateLive</c>), so the suite drives it with fakes.
/// <list type="bullet">
/// <item><b>Checks</b> (<see cref = "ServerUpdateCadence"/>): once the world has loaded, then every <c>CheckHours</c>; a read of
/// the index by another owner within the interval counts, and the pass runs on that cached body with no request.</item>
/// <item><b>Notify</b> (the default) reports; <b>Automatic</b> applies: a server-only hot update now, a hot update clients
/// need once the server has been empty for the quiet period, a restart update staged for the next start
/// (<see cref = "ServerApplyPlan"/>). Old copies are kept in the version store; a hot update that does not load is rolled
/// back (a load that threw goes on the server's failed list); restart updates are judged after the next start
/// (<see cref = "UpdateStartChecks"/>).</item>
/// <item><b>Restart when empty</b> (<see cref = "RestartWhenEmptyRule"/>) and <b>Restart now</b> save and quit through the stop
/// request's path; the host must start the server again.</item>
/// </list>
/// </summary>
internal static class ServerAutoUpdate
{
    public const string LogPrefix = "AutoUpdate: ";
    /// <summary>The start check runs this long after the world loaded (the reloader has loaded the promoted copies).</summary>
    public const double StartCheckDelaySeconds = 20;
    /// <summary>The first pass waits this long after the world loaded.</summary>
    public const double FirstPassDelaySeconds = 30;
    private const int MaxHistory = 40;
    private const int MaxRecent = 5;
    // ---- seams ------------------------------------------------------------------------------------------------
    internal static Func<ServerUpdateSettings> SettingsProbe { get; set; }
    internal static Func<string?> BepInExRootProbe { get; set; }
    internal static Func<string?> GameRootProbe { get; set; }
    internal static Func<DateTime> UtcNow { get; set; }
    internal static Func<int> OnlineProbe { get; set; }
    /// <summary>When the cached index body was last fetched or confirmed current by any owner (TSTRAFFIC1's stamp), or null.</summary>
    internal static Func<DateTime?> CacheStampProbe { get; set; }
    internal static ServerUpdatePipeline Pipeline { get; set; }
    internal static Func<ModVersionService?> StoreProbe { get; set; }
    internal static Func<string, string, LoadFacts>? LoadFactsProbe { get; set; }
    /// <summary>Do clients need any of these plugins (the server's handshake asks for it, or the client mod policy requires it)? Fails safe: true.</summary>
    internal static Func<IReadOnlyList<string>, bool> ClientsNeedProbe { get; set; }
    internal static Func<Func<object?>, Task<object?>> RunOnMain { get; set; }
    /// <summary>Run an action on the main thread after a delay (seconds).</summary>
    internal static Action<double, Action> Schedule { get; set; }
    /// <summary>Run work off the main thread.</summary>
    internal static Func<Func<Task>, Task> RunOff { get; set; }
    internal static Action<string>? Log { get; set; }
    /// <summary>The audit file (<see cref = "ServerUpdateAudit.FileName"/>); the line also goes to <see cref = "Log"/>.</summary>
    internal static Action<string>? AuditSink { get; set; }
    /// <summary>Start a pre-update backup (label of the updates; the outcome comes later on the main thread). Null when it started, else why not.</summary>
    internal static Func<string, int, Action<BackupOutcome>, string?>? StartBackup { get; set; }
    internal static Func<IReadOnlyList<WorldBackupEntry>>? BackupEntriesProbe { get; set; }
    internal static Action<AdminUpdateNotice>? NotifyAdmins { get; set; }
    internal static Action<string>? Broadcast { get; set; }
    /// <summary>Save the world and quit (the stop request's server path). Calls back with each reply and once on a refusal.</summary>
    internal static Action<Action<string>, Action<string>>? StopServer { get; set; }
    /// <summary>Another job that must not overlap a restart (a world backup, a world restore countdown).</summary>
    internal static Func<bool> OtherBusyProbe { get; set; }

    // ---- state ------------------------------------------------------------------------------------------------
    private static readonly object Gate;
    private static EmptyGate Empty;
    private static UpdateReport _report;
    private static DateTime? _lastPassUtc;
    private static DateTime? _worldLoadedUtc;
    private static bool _startChecked;
    private static string _lastCheckLine;
    private static string _lastCheckError;
    private static bool _running;
    private static string _runState;
    private static readonly Dictionary<string, string> Held;
    private static readonly HashSet<string> Attempted;
    private static readonly List<ServerUpdateOutcome> Outcomes;
    private static readonly List<string> History;
    private static AdminUpdateNotice? _notice;
    private static AdminUpdateNotice? _joinNotice;
    private static string _lastNoticeSent;
    private static readonly Dictionary<ulong, string> AdminSeen;
    private static DateTime? _lastRestartFailureUtc;
    private static string _lastRestart;
    private static int _countdownGen;
    private static DateTime? _countdownEndsUtc;
    private static string _countdownBy;
    private static bool _restarting;
    private static int _generation;
    internal static UpdateReport Report
    {
        get
        {
            return default !;
        }
    }

    internal static EmptyGate EmptyState => default !;

    internal static bool Running
    {
        get
        {
            return default !;
        }
    }

    internal static string RunState
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The countdown's seconds left, or -1 when none runs.</summary>
    internal static int CountdownSeconds
    {
        get
        {
            return default !;
        }
    }

    internal static AdminUpdateNotice? CurrentNotice
    {
        get
        {
            return default !;
        }
    }

    internal static IReadOnlyList<ServerUpdateOutcome> RecentOutcomes
    {
        get
        {
            return default !;
        }
    }

    private static ServerUpdateSettings SafeSettings()
    {
        return default !;
    }

    private static string? Safe(Func<string?> probe)
    {
        return default !;
    }

    // ---- logging ----------------------------------------------------------------------------------------------
    private static void Remember(string line)
    {
    }

    /// <summary>One audit line: the BepInEx log and <c>progenitor-auto-update.log</c>.</summary>
    internal static void Audit(string op, string package = "", string from = "", string to = "", string route = "", string result = "ok", string detail = "", IReadOnlyList<string>? files = null)
    {
    }

    private static void Record(ServerUpdateOutcome o)
    {
    }

    // ---- lifetime ---------------------------------------------------------------------------------------------
    /// <summary>The world loaded (or Core installed into a loaded world): the cadence and the start check count from now.</summary>
    internal static void OnWorldLoaded()
    {
    }

    /// <summary>A player connected: the quiet period starts again when the server is empty next.</summary>
    internal static void OnPlayerConnected()
    {
    }

    /// <summary>
    /// The server's tick (about once a second, main thread): the empty gate, the start check, the cadence, held updates once the
    /// server is quiet, and Restart when empty.
    /// </summary>
    internal static string Tick()
    {
        return default !;
    }

    private static bool SafeBusy()
    {
        return default !;
    }

    // ---- the start check (restart updates staged before this start) -------------------------------------------
    private static UpdatePins ReadFile()
    {
        return default !;
    }

    internal static bool EditFile(Func<UpdatePins, bool> change, out string error)
    {
        error = default !;
        return default !;
    }

    /// <summary>After a start: judge each restart update staged before it (the apply journal: the file's <c>verify</c> entries).</summary>
    internal static List<string> RunStartCheck()
    {
        return default !;
    }

    /// <summary>The restart updates staged and waiting for the next start (package@version), from the apply journal.</summary>
    internal static List<string> RestartPending()
    {
        return default !;
    }

    // ---- checks and passes ------------------------------------------------------------------------------------
    /// <summary>Start a check: read the index (one conditional request when <paramref name = "request"/>, else the cached body), detect, then Notify or apply.</summary>
    internal static string BeginCheck(bool request, string origin)
    {
        return default !;
    }

    private static Task CheckAsync(bool request, string origin, int gen)
    {
        return default !;
    }

    private static string Short(string? s)
    {
        return default !;
    }

    /// <summary>Detection on the server: the ledger's managed packages against the index (pure apart from file reads).</summary>
    internal static UpdateReport Compute(IReadOnlyList<CatalogEntry> entries, Func<string, bool>? isLocal, string gameRoot, string bepRoot, ServerUpdateSettings s, Func<string, bool>? dependencyInstalled, DateTime nowUtc, string stamp)
    {
        return default !;
    }

    /// <summary>One prepared update of a pass.</summary>
    private sealed class Prepared
    {
        public UpdateItem Item;
        public bool ClientsNeed;
        public InstallPlanSet? Set;
        public string Error;
        public ServerApprovedImage? Image;
        public ServerApplyRoute Route;
        public string HoldWhy;
        public PackageSide NewSide;
    }

    /// <summary>Prepare, decide and write one batch; returns the batch's admin notice (sent by the caller), or null.</summary>
    private static Task<AdminUpdateNotice?> PassAsync(List<UpdateItem> due, ServerUpdateSettings s, string origin, int gen)
    {
        return default !;
    }

    private static void SafeRelease(string package)
    {
    }

    /// <summary>Write one update through the version store and judge its load (hot), or stage it (restart).</summary>
    private static Task<ServerUpdateOutcome> ApplyOneAsync(Prepared p, ServerUpdateSettings s)
    {
        return default !;
    }

    private static void DropJournal(string package, string sha)
    {
    }

    /// <summary>Wait until the image is loaded, failed, or the deadline passed (<see cref = "LoadCheck"/>).</summary>
    private static Task<(LoadVerdict, string)> WaitLoadedAsync(string pluginId, string sha)
    {
        return default !;
    }

    // ---- the pre-update backup --------------------------------------------------------------------------------
    /// <summary>Null when the batch may write (a backup was made, skipped or is off), else why the backup failed.</summary>
    private static Task<string?> PreUpdateBackupAsync(ServerUpdateSettings s, string label, string batch)
    {
        return default !;
    }

    /// <summary>
    /// Bridge: one pre-update backup now under the batch rules (the setting, the skip window, the retention), as a batch would
    /// take it. Null when it was made, skipped or is off (the audit line says which), else why it failed.
    /// </summary>
    internal static Task<string?> PreUpdateBackupForBridge(string label)
    {
        return default !;
    }

    private static Task<string?> RunOffValue(Func<Task<string?>> work)
    {
        return default !;
    }

    // ---- restarts ---------------------------------------------------------------------------------------------
    /// <summary>
    /// Restart to apply the staged updates: <paramref name = "warn"/> (Restart now with players online) announces the restart at
    /// <c>WarnMinutes</c> and one minute, then (also without a warning) takes the pre-update backup when it is on, and saves and
    /// quits. Null when it started, else why not.
    /// </summary>
    internal static string? BeginRestart(string origin, string by, bool warn)
    {
        return default !;
    }

    /// <summary>Restart now's warning: announcements at <c>WarnMinutes</c> and one minute, then the restart (warned).</summary>
    private static void StartCountdown(string origin, string by)
    {
    }

    /// <summary>An admin cancelled Restart now during its warning. Null when cancelled, else why not.</summary>
    internal static string? CancelRestart(string by)
    {
        return default !;
    }

    /// <summary>
    /// Core is unloading (a hot swap, a shutdown): a running countdown or restart of this generation ends here. The sentence
    /// to tell the players and admins (the caller says it before the seams go), or null when nothing was running. The next
    /// generation does not resume it: the updates keep waiting for a restart and the admin can press Restart now again.
    /// </summary>
    internal static string? OnUnloading()
    {
        return default !;
    }

    private static void SafeBroadcast(string text)
    {
    }

    /// <summary>A pass that started before the restart claimed the state finishes first (at most this long).</summary>
    internal static TimeSpan PassWait { get; set; }

    private static Task RestartAsync(string origin, string by, bool warned, DateTime decidedUtc)
    {
        return default !;
    }

    /// <summary>The players now against <see cref = "RestartStopGate"/> (main thread).</summary>
    private static string StopGateNow(string origin, bool warned, DateTime since)
    {
        return default !;
    }

    /// <summary>A restart that did not stop: audit it; true when Restart now falls back to its warned countdown.</summary>
    private static bool Refused(string gate, string origin)
    {
        return default !;
    }

    // ---- notices ------------------------------------------------------------------------------------------------
    /// <summary>Keep <paramref name = "notice"/> as the current one and send it to the admins online, once per signature.</summary>
    internal static void SetNotice(AdminUpdateNotice? notice)
    {
    }

    /// <summary>
    /// An admin joined (after the handshake): the current waiting notice when updates wait and this admin has not had it, else
    /// null. Only a waiting notice is repeated (what was applied before they joined is in the Server tab's status).
    /// </summary>
    internal static AdminUpdateNotice? NoticeForJoiningAdmin(ulong steamId)
    {
        return default !;
    }

    /// <summary>An admin got <paramref name = "notice"/> (the live sender notes it, so a join does not repeat it).</summary>
    internal static void NoteSent(ulong steamId, AdminUpdateNotice notice)
    {
    }

    // ---- admin actions (the Server tab's Updates group) --------------------------------------------------------
    /// <summary>Check now: one conditional request now (refused while a pass runs). Null when started, else why not.</summary>
    internal static string? CheckNow(string by)
    {
        return default !;
    }

    /// <summary>Restart now: with players online, the warning first. Null when started, else why not.</summary>
    internal static string? RestartNow(string by)
    {
        return default !;
    }

    /// <summary>Roll a plugin back to its previous kept version and keep it there (pinned). The sentence.</summary>
    internal static string RollBack(string pluginId, string package)
    {
        return default !;
    }

    internal static int ClearFailed(string package)
    {
        return default !;
    }

    /// <summary>Forget this session's attempts (the bridge), so the next pass retries the same versions.</summary>
    internal static int ForgetAttempts()
    {
        return default !;
    }

    // ---- status -------------------------------------------------------------------------------------------------
    /// <summary>The Server tab's status line: <c>Checked 05:00 · 1 applied live · 2 waiting for a restart</c>.</summary>
    internal static string StatusLine()
    {
        return default !;
    }

    /// <summary>The last results (newest last), one short sentence each.</summary>
    internal static List<string> RecentLines()
    {
        return default !;
    }

    internal static Dictionary<string, object?> Describe()
    {
        return default !;
    }

    private static List<string> RestartPendingUnlocked(UpdatePins file)
    {
        return default !;
    }

    // StatusLine takes the lock itself; Describe calls it with the lock held (Monitor is reentrant).
    private static string StatusLineUnlocked()
    {
        return default !;
    }

    // ---- tests and teardown ------------------------------------------------------------------------------------
    /// <summary>Tests: the world is loaded and the start check is done (the next tick checks).</summary>
    internal static void SkipStartForTests()
    {
    }

    /// <summary>Forget everything (Core unloading, tests). A running pass's continuation is dropped by the generation.</summary>
    internal static void Reset()
    {
    }
}
