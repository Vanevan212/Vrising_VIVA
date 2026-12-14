using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Install.Admission;

namespace Progenitor.Install;
/// <summary>
/// Concrete <see cref = "IInstallCatalog"/> for the Install-mods UI. Game-free: every path is a
/// parameter, transport is injected, and nothing here touches Unity. Same-session writes into
/// <c>progenitor-reload/</c> are not implemented.
/// </summary>
internal sealed class InstallCatalogService : IInstallCatalog
{
    /// <summary>
    /// Review 2026-10-07 (LOW): the transport and the fetch options as one immutable pair, replaced whole when
    /// <c>[Install] LocalIndexPath</c> changes, so a fetcher built on another thread never pairs one route's transport with
    /// the other's options. Read it once per fetcher.
    /// </summary>
    private sealed record FetchRoute(ICatalogTransport Transport, CatalogFetchOptions Options);
    private volatile FetchRoute _route;
    /// <summary>LOCALRELOAD1: the HTTPS transport the local index's file route is put in front of.</summary>
    private readonly ICatalogTransport _baseTransport;
    /// <summary>LOCALRELOAD1: the caller named the local folder; otherwise it follows <c>[Install] LocalIndexPath</c>.</summary>
    private readonly bool _localIndexExplicit;
    private readonly ICatalogClock _clock;
    private readonly IHotLoadEligibility _eligibility;
    private readonly IAdmissionEvaluator? _admission;
    private readonly string _bepInExRoot;
    private readonly string? _configuredServerRoot;
    /// <summary>
    /// REMOTETEST1: the local server root this catalog may read and write right now. Null while
    /// ServerRootSuppressed says the connected server is being handled through the remote route
    /// (TreatLocalServerAsRemote), so no plan, write, removal, reconcile or scan touches that folder.
    /// </summary>
    private string? _serverBepInExRoot => default !;
    /// <summary>
    /// F23: a server root that replaces the configured one while it answers (live: the hosted private game's server
    /// folder while this client hosts it). Null or an empty answer: the configured root.
    /// </summary>
    internal Func<string?>? ServerRootOverride { get; set; }
    /// <summary>
    /// LOCALDETECT1: the override is the hosted private game's folder (named as such in the log), not an auto-detected local
    /// server's. Null probe: an override is the hosted one (the F23 behavior).
    /// </summary>
    internal Func<bool>? ServerRootOverrideIsHosted { get; set; }

    private bool ServerRootOverrideIsHostedNow()
    {
        return default !;
    }

    private string? ServerRootOverrideNow()
    {
        return default !;
    }

    /// <summary>REMOTETEST1: true while the local server folder is off limits (wired by the Mods menu to the forced-remote route).</summary>
    internal Func<bool>? ServerRootSuppressed { get; set; }

    private bool ServerRootSuppressedNow()
    {
        return default !;
    }

    private readonly bool _localServerConfigured;
    private readonly OrdinaryIdentityCache _identityCache;
    private readonly VerifiedManifestCache _verifiedCache;
    private LocalIndexSource _localIndex;
    private readonly bool _thisProcessIsServer;
    private IReadOnlyList<CatalogEntry> _fetchedEntries;
    private readonly HashSet<string> _localKeys;
    private string? _localIndexError;
    private int _localShadowed;
    /// <summary>INSTORD1 test seam: the <c>[BepInPlugin]</c> GUIDs the target has loaded. Production fills it from the inventory.</summary>
    internal Func<InstallTarget, IReadOnlyList<string>>? LoadedPluginGuids { get; set; }

    private readonly object _gate;
    private IReadOnlyList<CatalogEntry> _entries;
    private readonly Dictionary<string, CatalogEntry> _byKey;
    private readonly Dictionary<string, PackageInspection> _inspections;
    /// <summary>
    /// AUTOUPDATE1 (live 2026-10-09): the listing version each inspection was made of. A re-merge re-applies an
    /// inspection only while the index still lists that version; a newer listing replaces it (before this, the inspected
    /// older manifest was laid over the newer listing for the rest of the session, so a published update never showed).
    /// </summary>
    private readonly Dictionary<string, string> _inspectedListing;
    private readonly Dictionary<string, string> _zipPaths;
    private readonly Dictionary<string, InstallPlan> _plans;
    private readonly HashSet<string> _approved;
    /// <summary>
    /// DEPS1: for each listing that was planned together with its dependencies, the packages that
    /// same install writes before it. Every later <see cref = "ComputePlan"/> of that listing — the
    /// recompute inside Approve and ExecuteToPending included — reads it, so the approval a
    /// with-dependencies plan carries stays bound to the same plan hash. Cleared when the set
    /// finishes (either way) or through <see cref = "ForgetClosure"/>.
    /// </summary>
    private readonly Dictionary<string, IReadOnlyList<string>> _closures;
    private readonly ThunderstoreListingDocuments _documents;
    private InstallProgress _status;
    private string? _indexStamp;
    public InstallCatalogService(string bepInExRoot, ICatalogTransport transport, CatalogFetchOptions? fetchOptions = null, ICatalogClock? clock = null, IHotLoadEligibility? eligibility = null, bool localServerConfigured = false, IAdmissionEvaluator? admission = null, string? serverBepInExRoot = null, string? localIndexPath = null, bool thisProcessIsServer = false, bool registerForBridge = true)
    {
    }

    /// <summary>
    /// INSTALLFAIL1: forget one listing's downloaded zip and delete it when it is a <c>.part</c>
    /// this catalog fetched. A local zip it was pointed at is never deleted. The inspection stays:
    /// the row keeps what it learned (side, manifest), and a later install downloads again.
    /// </summary>
    internal void ReleaseDownload(string? key)
    {
    }

    private static void DeletePart(string? path)
    {
    }

    /// <summary>
    /// INSTORD2: at catalog open, and after every install and remove, each root's install ledger is
    /// brought back in step with the files — a <c>pending</c> row Bootstrap promoted now names its
    /// <c>progenitor-reload/</c> path as <c>mod</c>, and a row whose file vanished with no promoted
    /// copy is dropped. Without this the Install tab stops recognizing its own installs at the first
    /// restart after a promote.
    /// </summary>
    internal LedgerReconcileResult ReconcileLedgers()
    {
        return default !;
    }

    /// <summary>
    /// POLISH1 defect C: the Install tab's own re-check, run on every menu open and tab select.
    /// <see cref = "ReconcileLedgers"/> runs at construction and after this session's own installs and
    /// removals, which is blind to the one thing that changes a ledger from outside: the local server
    /// restarting and its Bootstrap promoting the pending files. Live (deploy #70) the server had
    /// promoted two installs and the client's rows still read <c>pending</c> for the rest of the
    /// session, because nothing re-read that root.
    ///
    /// <para>The cost is one <see cref = "FileInfo"/> per root: a root whose
    /// <c>progenitor-install.json</c> has the same write time and length as at the last pass is
    /// skipped, and only a moved stamp pays for a reconcile. An unreadable stamp reconciles (the
    /// cheap check failing must not be what hides a promote). Returns what changed, so the caller
    /// knows to re-take its scan.</para>
    /// </summary>
    internal LedgerReconcileResult ReconcileChangedLedgers()
    {
        return default !;
    }

    private readonly object _ledgerStampGate;
    private readonly Dictionary<string, string> _ledgerStamps;
    /// <summary>
    /// The install ledger's write time and length under one BepInEx root. Empty when it cannot be
    /// read at all, which the caller treats as "reconcile anyway".
    /// </summary>
    private static string LedgerStamp(string bepInExRoot)
    {
        return default !;
    }

    /// <summary>POLISH1: the client BepInEx root this service writes to and reads its policy from.</summary>
    internal string ClientBepInExRoot => default !;

    /// <summary>
    /// INSTORD2: the plugin identity a prior inspection of this listing recorded, read from
    /// <c>progenitor-cache/identity</c> without a download. The exact version first, then any
    /// inspected version of the same package. Null when nothing was ever inspected.
    /// </summary>
    internal OrdinaryIdentityRecord? TryRestingIdentity(CatalogEntry? entry)
    {
        return default !;
    }

    /// <summary>INSTORD1: the validated local-server BepInEx root, when Configuration supplied one.</summary>
    public string? ServerBepInExRoot => default !;
    /// <summary>
    /// REMOTETEST1: the folder this catalog was built for, suppressed or not. Whoever asks "was this
    /// catalog built for the configured folder?" must ask this, never <see cref = "ServerBepInExRoot"/>:
    /// live, the Mods menu compared the suppressed (null) root with the configured one on every
    /// Install-tab build, rebuilt the catalog each time, and the tab looped between "Loading the
    /// package index" and "The package index is not loaded" about ten times a second.
    /// </summary>
    internal string? ConfiguredServerBepInExRoot => default !;

    /// <summary>Was this catalog built for <paramref name = "serverBepInExRoot"/> (the configured folder's root, or null)? Independent of the forced route.</summary>
    internal bool BuiltFor(string? serverBepInExRoot)
    {
        return default !;
    }

    /// <summary>The inspected-identity cache (<c>progenitor-cache/identity</c>) this service reads and writes.</summary>
    internal OrdinaryIdentityCache IdentityCache => default !;
    /// <summary>
    /// POLISH4 item 2: this service's identity route as a probe — "which plugin GUID did a prior
    /// inspection read out of this listing's package". Handed to <see cref = "InstalledState.Scan"/>
    /// and to <see cref = "LedgerSpelling"/> so a ledger row an older build wrote under the plugin id
    /// resolves to its listing with no re-inspection and no download.
    /// </summary>
    internal LedgerIdentityProbe IdentityProbe => default !;

    /// <summary>The BepInEx roots one target writes to, in order. Empty when the target has no root.</summary>
    internal IReadOnlyList<string> RootsFor(InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1: what the dependency check may consult on <paramref name = "target"/> — the ledger
    /// rows of every root the target writes to, the GUIDs it has loaded, and the identity cache.
    /// </summary>
    internal OrdinaryDependencyView DependencyView(InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// The same view, plus (DEPS1) the packages this same ordered install writes before the one being
    /// planned, so the root of a closure stops refusing for a dependency it is installing itself.
    /// </summary>
    internal OrdinaryDependencyView DependencyView(InstallTarget target, IReadOnlyList<string>? closurePackages)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1: remember the plugin GUID an inspection read from the bytes, so a later package
    /// that depends on this one can be satisfied by a loaded plugin without guessing a GUID from
    /// the package name.
    /// </summary>
    private void CacheIdentity(CatalogEntry entry, PackageInspection inspection)
    {
    }

    /// <summary>
    /// INSTORD1 Remove: delete the ledgered pending and promoted files of one listing on every root
    /// that names it, and drop those rows. Nothing outside the ledger is touched.
    /// </summary>
    public ServerInstallResult RemovePackage(string key)
    {
        return default !;
    }

    /// <summary>
    /// DEPS1: the same removal, aware of what else is installed. When another ledgered install on any
    /// root lists this package among its Thunderstore dependencies, the removal is refused and the
    /// result carries those packages in <see cref = "ServerInstallResult.Dependents"/> — the player is
    /// told what it would break and can ask again with <paramref name = "force"/>. Nothing is deleted
    /// on the refused call.
    /// </summary>
    public ServerInstallResult RemovePackage(string key, bool force)
    {
        return default !;
    }

    /// <summary>
    /// <inheritdoc cref = "RemovePackage(string, bool)"/>
    /// <para>POLISH3 item A: <paramref name = "scope"/> narrows the removal to one side's roots, so an
    /// uninstall can delete the local server's pending copy while the client's loaded half takes the
    /// route its own state asks for (a hot unload, or the marker). <see cref = "InstallTarget.Both"/>
    /// is every root this catalog writes — the behavior every earlier caller had.</para>
    /// </summary>
    public ServerInstallResult RemovePackage(string key, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>
    /// REMOTETEST1 (live: a confirmed "Cancel installing QStacks?" left no Install: line): one log
    /// line per removal, mark or unmark, with the files it touched or the reason it did nothing.
    /// </summary>
    private void LogRemoval(string verb, string key, InstallTarget scope, ServerInstallResult result)
    {
    }

    private ServerInstallResult RemovePackageCore(string key, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>
    /// DEPS1: the ledgered packages that name <paramref name = "package"/> among their Thunderstore
    /// dependencies, across every root this catalog writes. A ledger row is a
    /// <c>package:Namespace-Name@version</c> source; its dependency list comes from that package's own
    /// index listing, so a package the index no longer carries contributes nothing rather than a
    /// guess. The package being removed never counts as its own dependent.
    /// </summary>
    internal IReadOnlyList<string> DependentsOf(string package)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 item 4: ask for one listing's loaded copies to be removed at the next start. Nothing
    /// is deleted — a marker goes beside each ledgered file and the row is flagged
    /// (<see cref = "UninstallMarkers"/>) — so the mod stays loaded and the request can be canceled.
    /// Refused, like <see cref = "RemovePackage(string, bool)"/>, while another ledgered install depends
    /// on this package, unless <paramref name = "force"/> says to break it on purpose.
    /// </summary>
    internal ServerInstallResult MarkUninstall(string key, bool force = false)
    {
        return default !;
    }

    /// <summary>
    /// <inheritdoc cref = "MarkUninstall(string, bool)"/>
    /// <para>POLISH3 item A: <paramref name = "scope"/> narrows the mark to one side's roots.</para>
    /// </summary>
    internal ServerInstallResult MarkUninstall(string key, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 4: Reactivate — drop the pending removal of one listing.</summary>
    internal ServerInstallResult CancelUninstall(string key)
    {
        return default !;
    }

    /// <inheritdoc cref = "CancelUninstall(string)"/>
    internal ServerInstallResult CancelUninstall(string key, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 item 4: the packages with a pending removal on any root this catalog writes, as
    /// <c>&lt;owner&gt;-&lt;name&gt;</c> keys (and the plugin-id spelling, when the ledger used it).
    /// One ledger read per root: the Install pane asks this once per build rather than asking
    /// <see cref = "IsUninstallPending"/> for every listing.
    /// </summary>
    /// <summary>
    /// INSTALL2 defect A: the packages whose files <em>this process</em> hot loaded, as
    /// <c>&lt;owner&gt;-&lt;name&gt;</c> keys — the <c>hot</c> ledger flag the executor writes, with every
    /// stale flag cleared first. One ledger read per root; the pane asks once per build.
    /// </summary>
    internal IReadOnlyCollection<string> HotLoadedPackages()
    {
        return default !;
    }

    internal IReadOnlyCollection<string> UninstallPendingPackages()
    {
        return default !;
    }

    /// <summary>INSTALLSIDES1: the packages marked for removal on one side's roots (the client's, the local server's, or both).</summary>
    internal IReadOnlyCollection<string> UninstallPendingPackages(InstallTarget scope)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 4: is one listing's removal already pending on any root this catalog writes?</summary>
    internal bool IsUninstallPending(string key)
    {
        return default !;
    }

    private ServerInstallResult MarkOrCancel(string key, bool mark, bool force, InstallTarget scope)
    {
        return default !;
    }

    private ServerInstallResult MarkOrCancelCore(string key, bool mark, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>
    /// Both ledger spellings of one listing: the package key and, when it differs, the plugin id the
    /// first-class restart route ledgers under (the HOT4 defect <see cref = "RemovePackage(string, bool)"/>
    /// documents).
    /// </summary>
    private IEnumerable<string> SourcesOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// POLISH3 item A: every spelling a ledger on <paramref name = "roots"/> has actually used for this
    /// listing, not only the two <see cref = "SourcesOf"/> can construct.
    ///
    /// <para>Live (deploy #74) HotDemo was installed to Both: the client half went through the hot
    /// route, which ledgers under the package key, and the local server's half through the
    /// first-class restart route, which ledgers under <c>plan.PluginId</c>
    /// (<c>InstallStaging.AppendServerLedger</c>). <see cref = "SourcesOf"/> can only spell the plugin
    /// id when the <em>listing's manifest</em> carries it, so the server row was never asked for and
    /// the Uninstall took the client half alone — the row read <c>Install · restart</c> while the
    /// server's <c>progenitor-pending/</c> copy and its ledger row stayed and the Mods tab still
    /// listed the mod as <c>pendload</c>. Reading the spellings back off the ledgers and keeping the
    /// ones <see cref = "InstalledState.PackageMatches"/> accepts closes that class of gap for good:
    /// what the pane can see is exactly what the uninstall can reach.</para>
    /// </summary>
    private IReadOnlyList<string> LedgerSpellingsOf(CatalogEntry entry, IReadOnlyList<string> roots)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2: the listing one loaded plugin came from — its manifest id, then the plugin GUID a
    /// prior inspection cached. Null when the index does not carry it, which is what the mod page's
    /// seam answers "not ours" to.
    /// </summary>
    internal CatalogEntry? FindEntryForPlugin(string? pluginId)
    {
        return default !;
    }

    /// <summary>Does this listing's dependency list name <paramref name = "package"/>, at any version?</summary>
    private static bool ListsDependency(CatalogEntry listing, string package)
    {
        return default !;
    }

    /// <summary>
    /// One planner call for Plan, Approve and ExecuteToPending. With an admission evaluator the
    /// plan is built from a fresh <see cref = "AdmissionResult"/> over the zip on disk every time,
    /// so changed bytes, a changed snapshot or a changed policy produce a different plan hash and
    /// invalidate the approval. Without one, the legacy eligibility stub decides.
    /// </summary>
    private InstallPlan ComputePlan(CatalogEntry entry, PackageInspection inspection, InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// HOTDEMO1: does <paramref name = "target"/> include a local server this client process can
    /// hot-manage — the configured folder's <c>VRisingServer.exe</c> running with Progenitor and no
    /// reload allowlist? Never true in the server process itself (its own snapshot answers there).
    /// </summary>
    internal bool LocalServerHot(InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// HOTDEMO1: what an inspection proved about this listing version's <c>progenitor.json</c> — this
    /// session's own inspection first, else <c>progenitor-cache/verified</c>. Null when nothing did.
    /// </summary>
    internal VerifiedManifestCache.Record? VerifiedFor(CatalogEntry? entry)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1 (live 2026-10-07): this client's ledgered copies of <paramref name = "entry"/> in its own
    /// <c>progenitor-reload</c> (installed, not pending), by absolute path; empty when there are none.
    /// </summary>
    internal List<string> ClientReloadFilesOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>HOTDEMO1: may this installed copy be unloaded by deleting it (the trusted hotLoadable flag)?</summary>
    internal bool TrustsHotUnload(CatalogEntry entry, string? filePath, out string reason)
    {
        reason = default !;
        return default !;
    }

    /// <summary>
    /// HOTDEMO1: does the local server's loaded copy of this listing go now? Its reload folder must be
    /// watched from here (<see cref = "LocalServerHot"/>) and the copy must be a trusted hotLoadable
    /// image; then deleting it makes that server's reloader unload it. Otherwise the marker route.
    /// </summary>
    internal bool ServerUnloadsNow(CatalogEntry entry, out string reason)
    {
        reason = default !;
        return default !;
    }

    /// <summary>
    /// HOTDEMO1: a removal request (<c>.uninstall</c> marker) beside a file this removal deleted is
    /// spent; a later install of the same plugin must not inherit it.
    /// </summary>
    private static void DeleteSpentMarkers(string bepInExRoot, IReadOnlyList<string> removedRelative)
    {
    }

    /// <summary>HOTDEMO1: this plan's local-server half was admitted for the hot route from here, and the server still qualifies.</summary>
    private bool ServerHalfHot(InstallPlan plan)
    {
        return default !;
    }

    /// <summary>
    /// HOTDEMO1: the server-side facts the client can stand behind. The loader is taken as quiet
    /// (its state is not observable from here), and a copy of this plugin already in the server's
    /// <c>progenitor-reload/</c> stands in the way exactly as a loaded plugin does: that install is a
    /// replacement, which stays on the restart route.
    /// </summary>
    private RuntimeGenerationSnapshot LocalServerSnapshot(PackageInspection inspection)
    {
        return default !;
    }

    /// <summary>DEPS1: drop the remembered closure for one listing (the player closed the confirmation).</summary>
    internal void ForgetClosure(string? key)
    {
    }

    /// <summary>DEPS1: the packages a with-dependencies plan of this listing is writing before it.</summary>
    internal IReadOnlyList<string> RememberedClosure(string? key)
    {
        return default !;
    }

    /// <summary>
    /// DEPS1: the dependency closure of one listing, from the loaded index and this target's view.
    /// Reads nothing off the network and plans nothing.
    /// </summary>
    internal DependencyClosureResult Closure(string key, InstallTarget target)
    {
        return default !;
    }

    private CatalogEntry? LookupPackage(string package)
    {
        return default !;
    }

    /// <summary>
    /// DEPS1: the half one dependency is installed on. A dependency whose own <c>[BepInProcess]</c>
    /// does not run on the chosen target is planned for the half it <em>does</em> run on — a
    /// server-only library needed by a client mod goes to the local server — and
    /// <paramref name = "reason"/> says so. A dependency that declares no process, or one the chosen
    /// target already runs, keeps the root's target unchanged.
    /// </summary>
    internal static InstallTarget MemberTarget(PackageInspection inspection, InstallTarget requested, out string reason)
    {
        reason = default !;
        return default !;
    }

    /// <summary>
    /// DEPS1: plan one listing together with every package it needs. The closure is resolved from the
    /// loaded index (dependencies first), each <em>missing</em> member is downloaded, inspected and
    /// planned with the same target as the root — narrowed to the half its own
    /// <c>[BepInProcess]</c> runs, see <see cref = "MemberTarget"/> — and the root is planned last with
    /// its closure members counted as satisfied, so its INSTORD1 dependency rule no longer refuses
    /// for a package this same install writes.
    ///
    /// <para>Refused as a whole. A member whose download, inspection or plan is refused refuses the
    /// set with <c>Cannot install — &lt;dep&gt; refused: &lt;reason&gt;</c> and nothing is written;
    /// the closure is remembered only when every member planned.</para>
    /// </summary>
    internal Task<InstallPlanSet> PlanWithDependenciesAsync(string key, InstallTarget target, CancellationToken cancellationToken)
    {
        return default !;
    }

    private Task<InstallPlanSet> PlanSetCoreAsync(string key, InstallTarget target, CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>A refused set leaves no closure behind, on the root or on any member it had planned.</summary>
    private void ForgetClosureOf(List<InstallPlanMember> members, string rootKey)
    {
    }

    /// <summary>
    /// DEPS1: write one ordered install — the dependencies first, each by its own decision (pending or
    /// hot, HOT4 halves included), then the root. The first member that fails stops the set and the
    /// result names it; the members already written are real installs and stay on disk and in their
    /// root's ledger, so <see cref = "ExecuteSetResult.Members"/> is what was written.
    /// </summary>
    internal ExecuteSetResult ExecuteWithDependencies(InstallPlanSet set)
    {
        return default !;
    }

    private ExecuteSetResult WriteMembers(InstallPlanSet set, List<ExecuteMemberResult> written, ref string current)
    {
        return default !;
    }

    /// <summary>INSTALLFAIL1: one log line per member written and one per failure, with its reason.</summary>
    private static void LogSetResult(InstallPlanSet set, ExecuteSetResult result)
    {
    }

    public InstallProgress Status
    {
        get
        {
            return default !;
        }
    }

    public Task<CatalogLoadResult> LoadIndexAsync(CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>TSTRAFFIC1: who checks the index through this catalog, for the request log line.</summary>
    internal string IndexCheckOwner { get; set; }

    /// <summary>
    /// TSTRAFFIC1: this catalog's conditional index check over <c>&lt;root&gt;/progenitor-cache</c>, built on first
    /// use. Each check reads the route then current (a local-index change swaps the transport).
    /// </summary>
    internal ConditionalIndexFetch IndexCheck
    {
        get
        {
            return default !;
        }
    }

    private ConditionalIndexFetch? _indexCheck;
    /// <summary>
    /// Load the index from Thunderstore. TSTRAFFIC1: a conditional, compressed check through
    /// <see cref = "IndexCheck"/>: a 304 reuses this root's cached copy. <paramref name = "force"/> (an admin's
    /// install) goes out even while automatic checks are paused after repeated failures.
    /// </summary>
    public Task<CatalogLoadResult> LoadIndexAsync(CancellationToken cancellationToken, bool force)
    {
        return default !;
    }

    /// <summary>Load from a JSON string (pre-fetched export or test fixture). No network.</summary>
    public CatalogLoadResult LoadIndexFromJson(string json, string? indexStamp)
    {
        return default !;
    }

    /// <summary>
    /// HOT1: adopt one loaded index. The configured local index (if any) is read and its entries
    /// are merged in front of the fetched ones, so a dummy listing is present however the index
    /// arrived — cache, fetch or fixture JSON. The merge never fails the load: a missing or
    /// malformed local index is recorded in <see cref = "LocalIndexError"/> and the fetched entries
    /// stand on their own.
    /// </summary>
    private int AdoptEntries(IReadOnlyList<CatalogEntry> fetched, string? indexStamp)
    {
        return default !;
    }

    /// <summary>
    /// F1 (live 2026-10-07: a fresh Core's Mods page called a join-installed HotDemo "not installed by Progenitor"):
    /// a plugin-to-listing lookup must not wait for the Install tab. The configured local index is merged now when it has
    /// not been (it is a local file); the fetched index is served from its on-disk cache by the caller.
    /// </summary>
    internal void EnsureLookupReady()
    {
    }

    /// <summary>
    /// F27 (live 2026-10-07: a mod whose listing left the index could not be cancelled or uninstalled; Yes did nothing and
    /// logged nothing): act on install-ledger rows alone, by their <c>package:</c> source and root. A pending row (written,
    /// never loaded) is deleted now; a loaded copy is marked for removal at its next start (or unmarked). Every row logs
    /// what it did.
    /// </summary>
    internal ServerInstallResult ActOnLedgerRows(IReadOnlyList<InstalledLedgerRow> rows, LedgerAct act)
    {
        return default !;
    }

    /// <summary>F27: does any of these ledger rows carry a pending removal on its root?</summary>
    internal bool LedgerRowsPending(IReadOnlyList<InstalledLedgerRow> rows)
    {
        return default !;
    }

    /// <summary>Re-read the local index and merge it into the entries on show. Returns the merged count.</summary>
    internal int ReloadLocalIndex()
    {
        return default !;
    }

    /// <summary>LOCALRELOAD1: follow the configured <c>[Install] LocalIndexPath</c> (a caller-named folder stays).</summary>
    private void FollowConfiguredLocalIndexLocked()
    {
    }

    /// <summary>
    /// LOCALRELOAD1: merge from <paramref name = "folder"/> from now on (null or empty: none), with the file route and the
    /// file-URL rule that a configured folder needs, exactly as the constructor sets them. Unchanged: nothing happens.
    /// </summary>
    private void UseLocalIndexLocked(string? folder)
    {
    }

    private int MergeLocked()
    {
        return default !;
    }

    /// <summary>The local index folder this catalog merges from; null when the key is empty.</summary>
    internal string? LocalIndexPath => default !;

    /// <summary>Why the configured local index contributed nothing, or null when it loaded (or is not configured).</summary>
    internal string? LocalIndexError
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The keys the local index contributed, in merge order.</summary>
    internal IReadOnlyList<string> LocalIndexKeys
    {
        get
        {
            return default !;
        }
    }

    /// <summary>How many fetched listings a local entry shadowed on the last merge.</summary>
    internal int LocalIndexShadowed
    {
        get
        {
            return default !;
        }
    }

    /// <summary>True when this key came from the local index rather than the fetched one.</summary>
    internal bool IsLocalKey(string? key)
    {
        return default !;
    }

    public IReadOnlyList<CatalogEntry> Search(string? query)
    {
        return default !;
    }

    public bool TryGetEntry(string key, out CatalogEntry? entry)
    {
        entry = default !;
        return default !;
    }

    /// <summary>
    /// JOINFLOW2: put the entry of one exact version of a listing in place of the one the index load chose (the
    /// newest), so the download, inspection, plan and write that follow are of that version. Forgets what this
    /// catalog inspected of the listing before. Meant for a catalog built for one join batch: the Install tab's
    /// own catalog never calls it. A later index merge restores the newest version.
    /// </summary>
    internal bool UseVersionEntry(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the index URL this catalog fetches (the join screens read the same index).</summary>
    internal string IndexUrl => default !;

    public Task<InspectCallResult> DownloadAndInspectAsync(string key, CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>REMOTEINST1: the downloaded (or local) zip one listing was inspected from, or null.</summary>
    internal string? ZipPathOf(string? key)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1: end of one remote operation. Every downloaded package this catalog staged as a
    /// <c>.part</c> file is deleted, and the inspections, plans and approvals built from them are
    /// forgotten, so a failed attempt leaves nothing behind and the next one starts clean. A zip this
    /// catalog did not download (a local file it was pointed at) is never deleted.
    /// </summary>
    internal void DiscardDownloads()
    {
    }

    /// <summary>
    /// INSTALLSIDES2 item 7: delete the abandoned downloads in this root's staging <c>tmp</c> folder —
    /// <c>.part</c> files older than <paramref name = "maxAge"/> that this catalog does not hold (see
    /// <see cref = "StagingTempSweep"/>). Called once when the Mods menu builds its catalog, off the main
    /// thread. Never throws.
    /// </summary>
    internal StagingTempSweep.Result SweepAbandonedDownloads(DateTime nowUtc, TimeSpan? maxAge = null)
    {
        return default !;
    }

    /// <summary>The staging folder <see cref = "SweepAbandonedDownloads"/> cleans, for its log line.</summary>
    internal string StagingTempDirectory => default !;

    /// <summary>Inspect a zip already on disk (local file / test fixture). No network.</summary>
    public InspectCallResult InspectLocalZip(string key, string zipPath)
    {
        return default !;
    }

    public PlanCallResult Plan(string key, InstallTarget target)
    {
        return default !;
    }

    public ApproveCallResult Approve(string planHash)
    {
        return default !;
    }

    public ExecuteCallResult ExecuteToPending(string planHash)
    {
        return default !;
    }

    /// <summary>
    /// AUTOUPDATE2: the approved plugin image of a planned update, for the version store to place. The set must be the
    /// root alone (no new package to write) with one DLL (no companions); the approval is recomputed exactly as a write
    /// recomputes it, the zip is re-hashed against its inspection and the extracted image against the installable hash,
    /// so nothing changed since the plan is accepted. <paramref name = "hotImage"/>: admission found the image hot-loadable
    /// and refused the plain install only because the old copy is loaded (the store's swap then decides the route).
    /// Null bytes with <paramref name = "error"/> empty: this update is not the store's (it takes the install route).
    /// </summary>
    internal byte[]? ApprovedImage(InstallPlanSet set, out string sha256, out bool hotImage, out string notHotReason, out string error)
    {
        sha256 = default !;
        hotImage = default !;
        notHotReason = default !;
        error = default !;
        return default !;
    }

    /// <summary>
    /// HOT2: the loader state one plan's admission was decided against, or null when it carried none.
    /// </summary>
    private static string? LoaderStateOf(InstallPlan? plan)
    {
        return default !;
    }

    public Task<ListingDocumentSet> LoadListingDocumentsAsync(string key, CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>
    /// A fetcher over this catalog's transport with the body cap <paramref name = "maxBytes"/>
    /// (LIST2: the listing-icon cache reads through it, the same retry/timeout rules as the index).
    /// </summary>
    public CatalogFetcher CreateFetcher(long maxBytes)
    {
        return default !;
    }

    /// <summary>The BepInEx root this catalog stages under; the LIST2 disk caches live beside it.</summary>
    public string BepInExRoot => default !;

    public bool TryGetCachedListingDocuments(string key, out ListingDocumentSet? documents)
    {
        documents = default !;
        return default !;
    }

    internal static CatalogEntry ApplyInspection(CatalogEntry entry, PackageInspection inspection)
    {
        return default !;
    }

    /// <summary>A verified <c>progenitor.json</c> over the listing's own manifest (the listing fills what it left out).</summary>
    private static Progenitor.Networking.ManifestMod MergeManifest(CatalogEntry entry, Progenitor.Networking.ManifestMod m)
    {
        return default !;
    }

    private void ReplaceEntry(CatalogEntry updated)
    {
    }

    private void SetStatus(InstallProgress progress)
    {
    }

    private static CatalogEntry[] ToArray(IReadOnlyList<CatalogEntry> list)
    {
        return default !;
    }

    private static bool Contains(string? value, string query)
    {
        return default !;
    }
}

/// <summary>F27: what <see cref = "InstallCatalogService.ActOnLedgerRows"/> does with each row.</summary>
internal enum LedgerAct
{
    /// <summary>Uninstall: a pending row is deleted; a loaded copy is marked for its next start.</summary>
    Uninstall = 0,
    /// <summary>Reactivate: drop the pending removal.</summary>
    Unmark = 1,
    /// <summary>Cancel install: delete the written-but-not-loaded rows only.</summary>
    CancelInstall = 2,
}
