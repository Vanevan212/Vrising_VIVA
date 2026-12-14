using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Progenitor.Install;
/// <summary>REMOTEINST1: the server's cached answer to "can this process reach Thunderstore?".</summary>
internal readonly struct RemoteReachabilityResult
{
    public RemoteReachabilityResult(RemoteReachability state, string detail, DateTime checkedUtc)
    {
    }

    public RemoteReachability State { get; }
    /// <summary>The sub-cause word of an unreachable result (<c>dns</c>, <c>timeout</c>, …).</summary>
    public string Detail { get; }
    public DateTime CheckedUtc { get; }
}

/// <summary>
/// REMOTEINST1: the install core a Progenitor server runs for an in-game admin. Game-free: the
/// BepInEx root, the transport, the catalog, the clock and the main-thread marshaler are all
/// supplied, so every refusal, every network failure, the hot lane, the pending lane, the ledger
/// and uninstall are driven by tests with a fake HTTP layer and a temp BepInEx tree.
///
/// <para><b>The same code as a local install.</b> The server builds an
/// <see cref = "InstallCatalogService"/> over its own BepInEx root with the local-server target
/// pointing at that same root and <c>thisProcessIsServer</c> set, so it downloads, inspects,
/// admits, plans (dependencies included), stages and ledgers through exactly the path the Install
/// tab uses for a local dedicated server — and, because the plan's target is the process that is
/// running, a hot-loadable Progenitor plugin that admission clears goes to
/// <c>progenitor-reload/</c> and everything else to <c>progenitor-pending/</c>.</para>
///
/// <para><b>Nothing partial survives.</b> Downloads land in the fetcher's <c>.part</c> staging file
/// and are deleted at the end of every operation (<see cref = "InstallCatalogService.DiscardDownloads"/>);
/// the ledger is written only by the staging step, which runs only after every check passed.</para>
/// </summary>
internal sealed class RemoteInstallService
{
    /// <summary>
    /// TSTRAFFIC1: how long an uninstall reuses the loaded index (was 10 minutes). An install or update always
    /// checks (conditionally: a 304 while Thunderstore's index is unchanged).
    /// </summary>
    public static readonly TimeSpan DefaultIndexMaxAge;
    public static readonly TimeSpan DefaultHotLoadConfirmWindow;
    public static readonly TimeSpan ProbeMinInterval;
    public const long ProbeMaxBytes = 64 * 1024;
    private readonly string _bepInExRoot;
    private readonly Func<RemoteInstallSettings> _settings;
    private readonly RecordingCatalogTransport _transport;
    private readonly Func<ICatalogTransport, RemoteInstallSettings, InstallCatalogService> _catalogFactory;
    private readonly ICatalogClock _clock;
    private readonly object _gate;
    private InstallCatalogService? _catalog;
    private string _catalogIndexUrl;
    private DateTime _indexLoadedUtc;
    private bool _busy;
    private CancellationTokenSource? _running;
    private RemoteInstallStage _runningStage;
    private string _runningPackage;
    private bool _adminCancelled;
    private RemoteReachabilityResult _probe;
    private Task<RemoteReachabilityResult>? _probeTask;
    public RemoteInstallService(string bepInExRoot, Func<RemoteInstallSettings> settings, ICatalogTransport transport, Func<ICatalogTransport, RemoteInstallSettings, InstallCatalogService> catalogFactory, ICatalogClock? clock = null)
    {
    }

    /// <summary>The plugin-loaded probe the hot lane confirms against (plugin GUID → loaded now). Null skips confirmation.</summary>
    internal Func<string, bool>? PluginLoaded { get; set; }
    /// <summary>
    /// Runs the one step that writes into the BepInEx tree (staging, the reload folder, the ledger) on
    /// the game's main thread, where the reloader runs. Null runs it inline (tests).
    /// </summary>
    internal Func<Func<object?>, Task<object?>>? RunOnMain { get; set; }
    /// <summary>One line per finished operation (the audit log).</summary>
    internal Action<string>? Audit { get; set; }
    /// <summary>
    /// SRVUNINST1: the plugins this server process loaded (the chainloader's report, each with its
    /// ordinary-plugin identification). Main thread. Null reports none; the reload folder is still read.
    /// </summary>
    internal Func<IReadOnlyList<ServerPluginFact>>? PluginFacts { get; set; }
    /// <summary>
    /// SRVUNINST1 review: the same report read fresh (no identification cache), for the uninstall itself.
    /// Null uses <see cref = "PluginFacts"/>.
    /// </summary>
    internal Func<IReadOnlyList<ServerPluginFact>>? PluginFactsFresh { get; set; }
    /// <summary>SRVUNINST1: the GUIDs a reload-folder DLL declares. Null reads the DLL's metadata (tests replace it).</summary>
    internal Func<string, IReadOnlyList<string>>? ReloadGuids { get; set; }
    /// <summary>Seconds clock for the rate limiter. Defaults to a monotonic stopwatch.</summary>
    internal Func<double> Now { get; set; }
    internal TimeSpan IndexMaxAge { get; set; }
    internal TimeSpan HotLoadConfirmWindow { get; set; }
    public RemoteInstallRateLimiter Limiter { get; }
    public string BepInExRoot => default !;

    public bool Busy
    {
        get
        {
            return default !;
        }
    }

    public RemoteReachabilityResult LastProbe
    {
        get
        {
            return default !;
        }
    }

    private RemoteInstallSettings SafeSettings()
    {
        return default !;
    }

    // ---- status and list -------------------------------------------------------------------
    /// <summary>
    /// What this server offers <paramref name = "actor"/>: enabled, admin, allowed, the reachability
    /// probe, and — only for an allowed admin — the ledger rows.
    /// </summary>
    public RemoteInstallStatus StatusFor(int nonce, in RemoteInstallActor actor)
    {
        return default !;
    }

    /// <summary>
    /// F16: the (key, version) pairs this server's own <c>[Install] LocalIndexPath</c> lists (live: that index read now; empty
    /// when the key is empty). Tests set it.
    /// </summary>
    internal Func<IReadOnlyList<(string Key, string Version)>>? LocalOffersProbe { get; set; }

    private readonly object _offersGate;
    private IReadOnlyList<(string Key, string Version)> _offers;
    private string _offersStamp;
    private int _offersReads;
    /// <summary>Review (L5): the configured local index folder (live: <c>[Install] LocalIndexPath</c>). Tests set it.</summary>
    internal Func<string?>? LocalIndexFolderProbe { get; set; }
    /// <summary>How many times the local index file was read for status offers (tests).</summary>
    internal int OffersReads => default !;

    private IReadOnlyList<(string Key, string Version)> LocalOffers()
    {
        return default !;
    }

    /// <summary>One row per ledgered package on this server, read after promotes are folded in.</summary>
    public IReadOnlyList<RemoteServerRow> ListRows()
    {
        return default !;
    }

    private ServerInstallLedger? ReadLedger()
    {
        return default !;
    }

    /// <summary>
    /// REMOTETEST1: may every loaded row of this listing be unloaded by deleting it? The rule is
    /// <see cref = "HotLoadTrust.CanUnloadHot"/>: a verified hotLoadable declaration for this listing
    /// version (this server's inspection this session, else its <c>progenitor-cache/verified</c>),
    /// those exact bytes, and a clean ProgenitorPlugin image. When nothing on this server ever
    /// inspected the version, the package is downloaded and inspected once here — the same fetch an
    /// install does — so the declaration comes from the package, never from the file name.
    /// </summary>
    private Task<(bool Trusted, string Reason)> TrustedHotCopyAsync(InstallCatalogService catalog, CatalogEntry entry, List<ServerInstallLedgerEntry> rows)
    {
        return default !;
    }

    private static bool IsPendingPath(string relative)
    {
        return default !;
    }

    // ---- reachability ----------------------------------------------------------------------
    /// <summary>
    /// The cheap reachability probe: one bounded GET of the base URL. Any HTTP answer at all means
    /// reachable (the body is not read past <see cref = "ProbeMaxBytes"/>); DNS, refusal, timeout and
    /// TLS failures mean unreachable, with the cause. Cached; a new probe runs at most once a minute
    /// unless the cache is empty.
    /// </summary>
    public Task<RemoteReachabilityResult> ProbeAsync(bool force = false)
    {
        return default !;
    }

    private Task<RemoteReachabilityResult> RunProbeAsync()
    {
        return default !;
    }

    private void NoteReachability(RemoteReachability state, string detail)
    {
    }

    /// <summary>Cancel whatever is running, whatever its stage (the Core is unloading).</summary>
    public void CancelRunning()
    {
    }

    // ---- requests --------------------------------------------------------------------------
    /// <summary>
    /// Handle one decoded request. A refusal is answered synchronously and returns null; an accepted
    /// operation returns the task running it. <paramref name = "send"/> may be called from a worker
    /// thread; the caller marshals it to the sender.
    /// </summary>
    public Task? Handle(RemoteInstallRequest request, RemoteInstallActor actor, Action<RemoteInstallProgress> send)
    {
        return default !;
    }

    private void HandleCancel(RemoteInstallRequest request, in RemoteInstallActor actor, RemoteInstallSettings settings, Action<RemoteInstallProgress> send)
    {
    }

    private void Progress(RemoteInstallRequest request, Action<RemoteInstallProgress> send, RemoteInstallStage stage, string detail = "")
    {
    }

    /// <summary>F16: where the running install's listing comes from, for its audit line (empty for other operations).</summary>
    private string _source;
    internal const string SourceLocalIndex = "local-index";
    private void Finish(RemoteInstallRequest request, in RemoteInstallActor actor, Action<RemoteInstallProgress> send, RemoteInstallStage stage, RemoteInstallReason reason, string detail, IReadOnlyList<string> files)
    {
    }

    /// <summary>One audit line: who, what, which package, which version, the result and the files touched.</summary>
    internal static string AuditLine(in RemoteInstallActor actor, RemoteInstallRequest request, RemoteInstallStage stage, RemoteInstallReason reason, string detail, IReadOnlyList<string> files, DateTime utc, string source = "")
    {
        return default !;
    }

    internal static string AuthorizedByName(RemoteAuthorizedBy by)
    {
        return default !;
    }

    private static string Detail(RemoteInstallReason reason, RemoteInstallRequest request)
    {
        return default !;
    }

    // ---- install / update ------------------------------------------------------------------
    private Task RunInstallAsync(RemoteInstallRequest request, RemoteInstallActor actor, RemoteInstallSettings settings, Action<RemoteInstallProgress> send, CancellationToken ct)
    {
        return default !;
    }

    private bool AdminCancelled
    {
        get
        {
            return default !;
        }
    }

    private void ReportFetchFailure(RemoteInstallRequest request, in RemoteInstallActor actor, Action<RemoteInstallProgress> send, string? error)
    {
    }

    private Task<bool> ConfirmLoadedAsync(string pluginId)
    {
        return default !;
    }

    private Task<object?> OnMain(Func<object?> work)
    {
        return default !;
    }

    /// <summary>
    /// The server's catalog with a fresh enough index, or null when the index could not be loaded
    /// (the transport recorded why). Rebuilt when the base URL changed.
    /// </summary>
    private Task<InstallCatalogService?> EnsureIndexAsync(RemoteInstallSettings settings, CancellationToken ct, bool force = false)
    {
        return default !;
    }

    /// <summary>Test seam: drop the cached index so the next operation fetches it again.</summary>
    internal void ForgetIndex()
    {
    }

    /// <summary>The versions of one listing this server's ledger carries, in any spelling.</summary>
    private HashSet<string> LedgeredVersions(InstallCatalogService catalog, CatalogEntry entry)
    {
        return default !;
    }

    private void EnsureLedger()
    {
    }

    private static string HashOrEmpty(string gameRoot, string relative)
    {
        return default !;
    }

    private HashSet<string> LedgerKeys()
    {
        return default !;
    }

    /// <summary>
    /// Mark every row this operation wrote with <see cref = "ServerInstallLedger.RouteRemote"/>, and
    /// spell its source with the Thunderstore key (the first-class restart route ledgers under the
    /// plugin id; the row's <c>pluginId</c> field keeps that), so a later remote update or uninstall
    /// finds it by the key the admin's client sends.
    /// </summary>
    private void TagRemoteRows(HashSet<string> before, InstallPlanSet set)
    {
    }

    // ---- uninstall -------------------------------------------------------------------------
    private Task RunUninstallAsync(RemoteInstallRequest request, RemoteInstallActor actor, Action<RemoteInstallProgress> send)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1: the refusal of an uninstall whose dependency check could not run, with the cause.
    /// <see cref = "RemoteUninstallForce.Offers"/> recognizes it, and the client offers "Uninstall anyway".
    /// </summary>
    internal string IndexUnreadableDetail(RemoteInstallSettings settings)
    {
        return default !;
    }

    // ---- SRVUNINST1: uninstall by plugin -----------------------------------------------------
    /// <summary>
    /// The plugins this server knows of: the loaded ones (<see cref = "PluginFacts"/>) and every plugin a
    /// top-level DLL in <c>progenitor-reload</c> declares, each with its reload file, whether it is
    /// Progenitor's own and whether a preloader removal is already waiting. Main thread.
    /// </summary>
    internal IReadOnlyList<ServerPluginFact> CurrentPluginFacts(bool fresh = false)
    {
        return default !;
    }

    private static bool RemovalWaiting(PluginActions.PluginFileState? state, string id)
    {
        return default !;
    }

    /// <summary>
    /// Every ledgered file on this server by absolute path, with its package's row state.
    /// <paramref name = "rows"/> are this pass's <see cref = "ListRows"/> (read again when null).
    /// </summary>
    internal List<ServerLedgerFile> LedgerFiles(IReadOnlyList<RemoteServerRow>? rows = null)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1: an Uninstall addressed by plugin GUID (<see cref = "RemotePluginRef"/>). The server
    /// identifies its own copy now (ledger, reload-folder file, ordinary plugin) and does exactly
    /// what the status row it reported promised: the package uninstall, a delete the reloader turns
    /// into an unload, or a preloader request for the next start. Anything else is refused with the
    /// identification's reason, and nothing is touched.
    /// </summary>
    private Task RunPluginUninstallAsync(RemoteInstallRequest request, RemoteInstallActor actor, Action<RemoteInstallProgress> send)
    {
        return default !;
    }

    private sealed class PluginLookup
    {
        public PluginLookup(ServerPluginFact? fact, ServerPluginVerdict verdict)
        {
        }

        public ServerPluginFact? Fact { get; }
        public ServerPluginVerdict Verdict { get; }
    }

    private List<ServerInstallLedgerEntry> MatchingRows(string key, CatalogEntry? entry, InstallCatalogService? catalog)
    {
        return default !;
    }

    private ServerInstallResult RemoveBySource(List<ServerInstallLedgerEntry> rows, bool removeNow)
    {
        return default !;
    }
}

/// <summary>
/// REMOTEINST1: the audit file, <c>BepInEx/progenitor-remote-install.log</c>. One line per finished
/// operation, appended; the file rolls to <c>.1</c> past <see cref = "MaxBytes"/> so a busy server
/// cannot grow it without bound.
/// </summary>
internal static class RemoteInstallAuditLog
{
    public const string FileName = "progenitor-remote-install.log";
    public const long MaxBytes = AuditLogFile.MaxBytes;
    public static string PathFor(string bepInExRoot)
    {
        return default !;
    }

    public static void Append(string bepInExRoot, string line)
    {
    }
}
