using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Progenitor.Install;
/// <summary>One update the runner prepared (downloaded, inspected and planned) and will apply on a Yes.</summary>
internal sealed class PreparedUpdate
{
    public string Package { get; set; }
    public string Name { get; set; }
    public string From { get; set; }
    public string To { get; set; }
    public bool Major { get; set; }
    public IReadOnlyList<string> PluginIds { get; set; }
    /// <summary>Hot writes of this update's plugins, for the caller to wait on.</summary>
    public List<HotWrite> HotWrites { get; }
    /// <summary>The members of the plan that are not installed yet (new dependencies), by package key.</summary>
    public List<string> NewPackages { get; }
    /// <summary>The first lines of the new version's changelog (from the downloaded package), or empty.</summary>
    public string Changelog { get; set; }
    /// <summary>Why it cannot update (inspection or plan refused), or empty.</summary>
    public string Error { get; set; }
    /// <summary>After applying: <c>loaded</c>, <c>restart</c> (loads at the next start) or <c>failed</c>.</summary>
    public string Outcome { get; set; }
    public string OutcomeDetail { get; set; }
    /// <summary>AUTOUPDATE2: <c>store</c> (through the version store) or <c>install</c> (the install pipeline's own write).</summary>
    public string Route { get; set; }
    /// <summary>AUTOUPDATE2: the version the update replaced, kept in the version store (store route), or empty.</summary>
    public string Previous { get; set; }
    /// <summary>AUTOUPDATE2: the update failed to load and the previous version was put back.</summary>
    public bool RolledBack { get; set; }
    /// <summary>Review M1: the load threw (a real failure, entered in the failed list); a timeout leaves this false.</summary>
    public bool LoadFailed { get; set; }
    /// <summary>Review M2: written, but nothing could tell whether it loaded.</summary>
    public bool Unverified { get; set; }
    /// <summary>Review H1: written only while the apply window is open (an automatic pass); the store and the install route check it.</summary>
    public bool RequireWindow { get; set; }
    /// <summary>AUTOUPDATE2: what the write superseded (a copy waiting for the next start), or empty.</summary>
    public string Superseded { get; set; }
    public bool Ok => default !;

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>The install pipeline as the runner uses it (live: the Install tab's <see cref = "InstallCatalogService"/>).</summary>
internal sealed class UpdatePipeline
{
    public Func<string, CancellationToken, Task<InspectCallResult>> Inspect { get; set; }
    public Func<string, CancellationToken, Task<InstallPlanSet>> Plan { get; set; }
    /// <summary>Writes one planned set. Runs on the game's main thread (<see cref = "RunOnMain"/>).</summary>
    public Func<InstallPlanSet, ExecuteSetResult> Execute { get; set; }
    public Action<string> Release { get; set; }
    public Func<string, string?> ZipPath { get; set; }
    public Func<Func<ExecuteSetResult>, Task<ExecuteSetResult>> RunOnMain { get; set; }
    /// <summary>Post work to the main thread (results, dialogs).</summary>
    public Action<Action> Post { get; set; }
    /// <summary>Is this package already installed (a plan member that is not new).</summary>
    public Func<string, bool> Installed { get; set; }
    /// <summary>
    /// AUTOUPDATE2: apply one planned update through the version store (main thread). Null, or a result with
    /// <see cref = "StoreUpdateResult.NotApplicable"/>: this update takes the install pipeline (<see cref = "Execute"/>).
    /// </summary>
    public Func<PreparedUpdate, InstallPlanSet, Task<StoreUpdateResult?>> ApplyStore { get; set; }
    /// <summary>
    /// AUTOUPDATE2: wait until the image (sha256) is loaded for the plugin, it failed, or the deadline passed
    /// (<see cref = "LoadCheck"/>: 15 s, longer while the loader is busy). <see cref = "LoadVerdict.Waiting"/> at the end is a
    /// timeout; <see cref = "LoadVerdict.Unknown"/> means nothing can tell (unverified, not success).
    /// </summary>
    public Func<string, string, Task<(LoadVerdict Verdict, string Detail)>> WaitLoaded { get; set; }
    /// <summary>
    /// AUTOUPDATE2 review H1: why the apply window is closed right now (main thread), or empty. Read immediately before
    /// each write of an automatic pass; a closed window defers the update to the next window.
    /// </summary>
    public Func<string> WindowClosed { get; set; }
    /// <summary>AUTOUPDATE2: put the previous version back after a failed load (main thread). Returns the sentence.</summary>
    public Func<PreparedUpdate, string, Task<string>> RollBackFailed { get; set; }
    /// <summary>AUTOUPDATE2: a restart update to check after the next start (the update, the image's sha256, the queued file).</summary>
    public Action<PreparedUpdate, string, string> NoteRestart { get; set; }
}

/// <summary>
/// AUTOUPDATE1 (M6.1): the client's update state. Detection runs on every index body the client already reads (the Install
/// tab's cache serve and checks, the join screens' reads) and after installs, pins and setting changes; it never makes a
/// request. The badge, the Install tab's update list and the pre-join prompt read <see cref = "Report"/>. <b>Update</b> and
/// <b>Update all</b> run the existing install pipeline (download, inspection, dependency plan, ledgered write) after a
/// confirmation; nothing is applied without a click in this phase. Game-free: the live probes are set by <c>ModsMenu</c>.
/// </summary>
internal static class ClientUpdates
{
    public const string LogPrefix = "AutoUpdate: ";
    public const int MaxChangelogChars = 240;
    private static readonly object Gate;
    private static UpdateReport _report;
    private static int _version;
    private static bool _computing;
    private static string? _again;
    private static string _lastWhy;
    private static string _lastLogged;
    private static string _signature;
    // Live probes (ModsMenu wires them; tests set their own).
    internal static Func<IReadOnlyList<CatalogEntry>>? EntriesProbe { get; set; }
    internal static Func<string, bool>? LocalKeyProbe { get; set; }
    internal static Func<string?>? GameRootProbe { get; set; }
    internal static Func<string?>? BepInExRootProbe { get; set; }
    internal static Func<UpdateMode> ModeProbe { get; set; }
    internal static Func<bool> PromptProbe { get; set; }
    /// <summary>AUTOUPDATE2: <c>[AutoUpdate] MajorVersions</c> is Automatic.</summary>
    internal static Func<bool> MajorProbe { get; set; }
    internal static Func<bool> NsfwProbe { get; set; }
    internal static Func<string, bool>? DependencyInstalledProbe { get; set; }
    internal static Action<Action> PostMain { get; set; }
    internal static Func<Func<UpdateReport>, Task<UpdateReport>> RunOff { get; set; }
    internal static Action<string>? Log { get; set; }
    internal static UpdatePipeline Pipeline { get; set; }
    /// <summary>The handshake's request on this client (live: the pre-join prompt remembers it per server).</summary>
    internal static Action<IReadOnlyList<ServerRequirement>>? ServerAsked { get; set; }

    /// <summary>
    /// Called by the handshake with the rows a server asked about. Never throws. Mod compatibility C3: the server's
    /// Version matching comes from its request bits (noted by the handshake just before), so the rows are remembered with
    /// it; a new request also forgets the previous server's catalog facts.
    /// </summary>
    internal static void NoteServerAsked(IEnumerable<Networking.Handshake.ModRecord> rows)
    {
    }

    /// <summary>C3: the joined server's Version matching, from its request bits (declared ranges when unreadable).</summary>
    internal static Networking.VersionMatchingMode ServerMatchingMode()
    {
        return default !;
    }

    /// <summary>
    /// C3: the catalog's per-mod facts on this client, and the server-wide Version matching the catalog was signed with
    /// (<see cref = "ServerRequirements.CatalogMatching"/>: null when the catalog did not say). Live: the pre-join prompt
    /// merges them into the remembered requirements.
    /// </summary>
    internal static Action<IReadOnlyList<ServerRequirement>, string?>? ServerCatalog { get; set; }

    private static List<ServerRequirement> _connectedCatalog;
    // C3: the Version matching of the last verified catalog this session (exact, minor, "" for ranges), or null when no
    // catalog said. A re-signed catalog carries the server's mode now; the request bits only the mode at the join.
    private static string? _connectedMatching;
    /// <summary>
    /// C3: called with a verified catalog body from the joined server: its per-mod <c>peers</c> and <c>match</c> and its
    /// <c>matching</c> (extended form; absent from an older server) are remembered for the next pre-join prompt and used
    /// while connected. A catalog re-signed mid-session (an admin changed Version matching or a per-mod rule) replaces
    /// what the join's request bits said. Never throws.
    /// </summary>
    internal static void NoteServerCatalog(Networking.ManifestBody? body)
    {
    }

    /// <summary><see cref = "NoteServerCatalog(Networking.ManifestBody? )"/> from the rows and the body's <c>matching</c> word.</summary>
    internal static void NoteServerCatalog(IEnumerable<Networking.ManifestMod>? mods, string? matchingWord = null)
    {
    }

    /// <summary>
    /// C3: the connected server's requirements: its live request rows with the Version matching from its bits and the
    /// catalog facts seen this session. The latest catalog's Version matching, when it carried one, wins over the bits.
    /// </summary>
    internal static List<ServerRequirement> ConnectedRequirements(IEnumerable<Networking.Handshake.ModRecord>? rows)
    {
        return default !;
    }

    /// <summary>Tests replace it: the effective peer range of a package version, or null. Default: the verified-inspection cache.</summary>
    internal static Func<string, string, string?>? CandidateRangeProbe { get; set; }

    /// <summary>
    /// C3: the effective peer range of <paramref name = "item"/>'s package at <paramref name = "version"/>, read from its
    /// verified inspection (<c>progenitor-cache/verified/…</c>); null when that version was never inspected.
    /// </summary>
    internal static string? CandidateRange(UpdateItem item, string version)
    {
        return default !;
    }

    /// <summary>
    /// Opens the Update all confirmation (live: a <c>UiDialog</c>). Arguments: title, body, the per-mod facts
    /// (label, value), Yes caption, then what Yes and No do. Returns false when no dialog could open.
    /// </summary>
    internal static Func<string, string, IReadOnlyList<(string Label, string Value)>, string, Action, Action, bool>? OpenConfirm { get; set; }
    /// <summary>Shows the outcome of a batch (live: the same dialog kit). Title, body.</summary>
    internal static Action<string, string>? ShowResult { get; set; }
    /// <summary>
    /// Review item 5: the live handshake rows of the server this client is connected to (null when not in a world or
    /// no request was received). Live: <c>Handshake.CopyServerAsked</c>.
    /// </summary>
    internal static Func<IReadOnlyList<ServerRequirement>?>? ConnectedProbe { get; set; }

    /// <summary>Why <paramref name = "item"/> is not updated now (the connected server checks another version), or empty.</summary>
    public static string BlockedReason(UpdateItem item)
    {
        return default !;
    }

    /// <summary>The Install tab's result dialog for a batch (nothing after a Cancel: the player chose it).</summary>
    public static void ShowOutcome(IReadOnlyList<PreparedUpdate> prepared, UpdateRunEnd end)
    {
    }

    /// <summary>A batch wrote at least one update.</summary>
    public static bool AnyApplied(IReadOnlyList<PreparedUpdate> prepared)
    {
        return default !;
    }

    /// <summary>The last detection result.</summary>
    public static UpdateReport Report
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Moves on every new report and pin change (the badge and the Install list compare it).</summary>
    public static int Version
    {
        get
        {
            return default !;
        }
    }

    public static UpdateMode Mode
    {
        get
        {
            return default !;
        }
    }

    public static bool PromptOn
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The badge's N (0 while <b>Update mods</b> is Off).</summary>
    public static int BadgeCount => default !;
    public static string BadgeText => default !;

    public static string BadgeTextFor(int n)
    {
        return default !;
    }

    /// <summary>The update list's header: <c>Updates · Checked 14:05 · 2 updates available</c>.</summary>
    public static string HeaderText(DateTime? localNow = null)
    {
        return default !;
    }

    /// <summary>
    /// Run detection now (off the main thread) on the index the client already holds. Coalesced: a call while a pass runs
    /// runs one more pass after it. Never makes a request.
    /// </summary>
    public static void Recheck(string why)
    {
    }

    internal static UpdateReport Compute(IReadOnlyList<CatalogEntry> entries, Func<string, bool>? isLocal, string? gameRoot, string? bepRoot, bool nsfw, string stamp, UpdateMode mode = UpdateMode.Automatic, bool majorsAutomatic = false)
    {
        return default !;
    }

    private static void Adopt(UpdateReport report, string? error)
    {
    }

    internal static string SignatureOf(UpdateReport report)
    {
        return default !;
    }

    // ---- Keep this version (decision 9) ----
    /// <summary>Pin <paramref name = "package"/> at its installed version, or unpin it. The file write is off the main thread.</summary>
    public static bool SetPinned(string package, bool pinned, out string message)
    {
        message = default !;
        return default !;
    }

    // ---- Update and Update all (decision 7) ----
    private static readonly object RunGate;
    private static string _runState;
    private static string _runOrigin;
    private static List<PreparedUpdate> _prepared;
    private static int _runToken;
    /// <summary><c>idle</c>, <c>preparing</c>, <c>confirming</c>, <c>applying</c>, <c>done</c> or <c>cancelled</c>.</summary>
    public static string RunState
    {
        get
        {
            return default !;
        }
    }

    public static bool Busy
    {
        get
        {
            return default !;
        }
    }

    public static IReadOnlyList<PreparedUpdate> Prepared
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// Update the listed packages through the install pipeline: download, inspect and plan each (off the main thread),
    /// then — when <paramref name = "confirm"/> — one confirmation listing every update (versions, changelog lines, new
    /// mods it installs, refusals); Yes writes each, dependencies first. <paramref name = "done"/> runs on the main thread
    /// with the prepared list (each carries its outcome) and whether anything was applied.
    /// </summary>
    public static bool BeginUpdate(IReadOnlyList<string> packages, string origin, bool confirm, Action<IReadOnlyList<PreparedUpdate>, UpdateRunEnd>? done, out string message)
    {
        message = default !;
        return default !;
    }

    private static string Join(List<UpdateItem> list)
    {
        return default !;
    }

    private static Task PrepareAsync(List<UpdateItem> items, bool confirm, Action<IReadOnlyList<PreparedUpdate>, UpdateRunEnd>? done, int token)
    {
        return default !;
    }

    /// <summary>An automatic pass (origin <c>auto</c>, <c>auto-…</c>): its writes need the apply window open at the moment of the write.</summary>
    internal static bool AutomaticOrigin(string? origin)
    {
        return default !;
    }

    /// <summary>The first lines of the newest entry of a package's changelog, plain text, or empty.</summary>
    internal static string ChangelogOf(string? zip)
    {
        return default !;
    }

    private static void AfterPrepare(List<PreparedUpdate> prepared, bool confirm, Action<IReadOnlyList<PreparedUpdate>, UpdateRunEnd>? done, int token)
    {
    }

    private static Task ApplyAsync(List<PreparedUpdate> prepared, Action<IReadOnlyList<PreparedUpdate>, UpdateRunEnd>? done, int token)
    {
        return default !;
    }

    internal const string DeferredPrefix = "deferred: ";
    /// <summary>Review H1: the apply window closed before this write: nothing written, tried at the next window.</summary>
    private static void Defer(PreparedUpdate p, string why)
    {
    }

    /// <summary>The window as the pipeline reads it (main thread); a probe that throws reads as closed.</summary>
    internal static string SafeClosed(UpdatePipeline pipe)
    {
        return default !;
    }

    /// <summary>
    /// Review H1: an update is being downloaded or written (not waiting for a confirmation). The pre-join gate holds a
    /// join until it ends.
    /// </summary>
    public static bool Writing
    {
        get
        {
            return default !;
        }
    }

    private static void LogApply(PreparedUpdate p)
    {
    }

    private static void SafeRelease(string package)
    {
    }

    private static void Finish(List<PreparedUpdate> prepared, UpdateRunEnd end, Action<IReadOnlyList<PreparedUpdate>, UpdateRunEnd>? done, int token, string state)
    {
    }

    /// <summary>The result line: <c>ChatSkin 1.3.0 loaded now. BroaderMap 2.0.2 loads at the next start.</c></summary>
    public static string ResultBody(IReadOnlyList<PreparedUpdate> prepared)
    {
        return default !;
    }

    public static Dictionary<string, object?> DescribeRun()
    {
        return default !;
    }

    public static Dictionary<string, object?> Describe()
    {
        return default !;
    }

    /// <summary>Core unload: forget this generation's state and probes (nothing is persisted here but the pin file).</summary>
    internal static void Reset()
    {
    }

    private static bool SafeMajor()
    {
        return default !;
    }

    private static string? Safe(Func<string?>? probe)
    {
        return default !;
    }
}
