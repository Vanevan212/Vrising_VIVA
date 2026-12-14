using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.SelfUpdate;

namespace Progenitor.Install;
/// <summary>
/// AUTOUPDATE5 (M6.5): Progenitor updates itself. Detection reads Progenitor's own versions from the index body this process
/// already cached (<see cref = "SelfIndex"/>; no request of its own). A release is applied through the version store for
/// Progenitor (<see cref = "SelfStore"/>): the running copy and the new release are kept, then
/// <list type="bullet">
/// <item>a Core-only release whose protocol matches the running Bootstrap is staged as <c>progenitor-core/Progenitor.dll.next</c>
/// and swapped in place in the apply window (client: the title screen, <see cref = "ApplyWindow"/>; server: no player online),
/// and confirmed from Bootstrap's reload status and the loaded image; a swap that does not load it is a failed version;</item>
/// <item>a release with a new Bootstrap stages <c>Progenitor.Bootstrap.dll.next</c>; Bootstrap puts the release's Core in place
/// at the next launch and counts its starts (<see cref = "BootHealth"/>), restoring the previous copy when it does not start.</item>
/// </list>
/// Core marks a release healthy (a client running 30 s, a server with a loaded world), which ends its trial and writes the
/// self-install record. Game-free: the live probes are set by <c>SelfUpdatesLive</c>.
/// </summary>
internal static partial class SelfUpdates
{
    public const string LogPrefix = "AutoUpdate: progenitor ";
    private const string DownloadError = "download: ";
    /// <summary>A client is healthy after running this long; a server also needs a loaded world.</summary>
    public const double HealthySeconds = 30;
    /// <summary>A requested swap that Bootstrap never reported is given up after this long.</summary>
    public const double SwapGiveUpSeconds = 90;
    private static readonly object Gate;
    private static readonly HashSet<string> Attempted;
    /// <summary>
    /// Releases whose images were read this session and change a protocol (version → what changed): breaking, so notify only
    /// (decided 2026-10-09). Also kept in <see cref = "SelfHeldFile"/> (requested 2026-10-09), so a later session shows
    /// the release as held without downloading it again.
    /// </summary>
    private static readonly Dictionary<string, string> ProtocolChanges;
    private static readonly List<string> History;
    private static SelfOffer _offer;
    private static List<SelfRelease> _releases;
    private static string _indexStamp;
    private static bool _detecting;
    private static bool _running;
    private static string _runState;
    private static string _lastResult;
    private static double _nextDetect;
    private static bool _journalBusy;
    private static CancellationTokenSource _cancel;
    private static double _nextRecompute;
    private static double _nextStagedCheck;
    /// <summary>
    /// A click (the Install tab's Update, the bridge's <c>self_apply</c>) that the apply window deferred: that version is
    /// installed as a click once the window opens (live 2026-10-10: a server's click deferred by its empty wait was dropped,
    /// because a server's Notify offer is never applied by a pass). Empty when none waits. This session only.
    /// </summary>
    private static string _deferredClick;
    /// <summary>The placement hold the current offer was computed with (C4), so a change recomputes it.</summary>
    private static string _offerHold;
    /// <summary>The offer is recomputed this often without an index change (a setting or a file changed).</summary>
    public const double RecomputeSeconds = 15;
    private static double _started;
    private static int _version;
    internal static Func<string?>? RootProbe { get; set; }
    internal static Func<bool> IsServerProbe { get; set; }
    /// <summary>The running copy's facts (versions, image shas, record, ledger, flags, mode); the state file is read here.</summary>
    internal static Func<SelfFacts>? FactsProbe { get; set; }
    /// <summary>The cached index body's path (the index URL this process reads), or null.</summary>
    internal static Func<string?>? IndexPathProbe { get; set; }
    /// <summary>
    /// <b>Check now</b> (the bridge's <c>self_check</c> with <c>fetch</c>): one conditional index request of this process's own
    /// (owner <c>auto-update</c>, its failure backoff respected), then detection. Returns what happened.
    /// </summary>
    internal static Func<CancellationToken, Task<string>>? CheckIndex { get; set; }

    /// <summary>Check now: one conditional request, then detection on the body it leaves in the cache.</summary>
    public static Task<string> CheckNow()
    {
        return default !;
    }

    /// <summary>Download a release (https on Thunderstore's hosts, or the dev stand-in), at most the given bytes.</summary>
    internal static Func<string, long, CancellationToken, Task<(byte[]? Bytes, string Error)>>? Download { get; set; }
    /// <summary>Ask Bootstrap for a Core swap (reason); returns its answer (<c>scheduled …</c> or a refusal).</summary>
    internal static Func<string, string>? RequestSwap { get; set; }
    /// <summary>Bootstrap's reload status: in flight, the last outcome and its reason.</summary>
    internal static Func<(bool InFlight, string Outcome, string Reason)>? ReloadStatus { get; set; }
    /// <summary>Why applying now is not allowed (empty: the window is open). Client: the apply window; server: empty for <c>[AutoUpdate] EmptyMinutes</c>.</summary>
    internal static Func<string>? WindowClosed { get; set; }
    /// <summary>The health condition beyond the running time (a server: a loaded world).</summary>
    internal static Func<bool> WorldReady { get; set; }
    /// <summary>The hash allowlist's verdict for a file (true: no list, or listed).</summary>
    internal static Func<string, string, bool> Allowed { get; set; }
    /// <summary>The running Bootstrap's file (for its <c>.next</c>).</summary>
    internal static Func<string?>? BootstrapPathProbe { get; set; }
    /// <summary>The running Core image (to keep it in the store before an update).</summary>
    internal static Func<byte[]?>? RunningCoreBytes { get; set; }
    internal static Action<Action> PostMain { get; set; }
    internal static Func<Func<List<SelfRelease>>, Task<List<SelfRelease>>> RunOff { get; set; }
    internal static Action<string>? Log { get; set; }
    /// <summary>The title screen's notice: updated, failed, detail (live: <see cref = "ClientAutoUpdate.SetNotice"/>).</summary>
    internal static Action<int, int, string>? Notice { get; set; }
    internal static Func<double> Clock { get; set; }
    /// <summary>Wall-clock time for the held notes' age.</summary>
    internal static Func<DateTime> UtcNow { get; set; }

    public static SelfOffer Offer
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Moves when the offer or a run changes (the Install tab rebuilds on it).</summary>
    public static int Version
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

    public static string RunState
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// The title screen line's share: 1 while a Progenitor update waits for the player (Notify, a protocol change, a hand or
    /// mod-manager install); 0 for an automatic one (it applies itself) and for a development build (it only reports).
    /// </summary>
    public static int WaitingCount
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Progenitor first, then mods: an automatic mod pass waits while Progenitor's own update is due or running.</summary>
    public static bool HoldsModPasses
    {
        get
        {
            return default !;
        }
    }

    private static string? Root()
    {
        return default !;
    }

    private static void Remember(string line)
    {
    }

    private static void Write(string line)
    {
    }

    private static void Bump()
    {
    }

    private static SelfFacts? _factsCache;
    private static double _factsAt;
    /// <summary>The probe's facts are read at most every <see cref = "FactsSeconds"/> (it hashes and reads files); the state file always fresh.</summary>
    public const double FactsSeconds = 3;
    public static SelfFacts Facts()
    {
        return default !;
    }

    private static SelfFacts Copy(SelfFacts f)
    {
        return default !;
    }

    /// <summary>Drop the cached facts (after a write that changes them).</summary>
    public static void Invalidate()
    {
    }

    // ---- the tick -------------------------------------------------------------------------------------------
    /// <summary>Main thread, about once a second (both sides): confirm a swap, mark health, detect, apply.</summary>
    public static string Tick()
    {
        return default !;
    }

    private static string AutoApply(string holds)
    {
        return default !;
    }

    /// <summary>
    /// A click the window deferred: installed as a click once the window opens, while the offer still names that version and
    /// a click may install it; dropped (and logged) when the offer moved on.
    /// </summary>
    private static string ApplyDeferredClick(SelfOffer offer, string version)
    {
        return default !;
    }

    private static string SafeWindow()
    {
        return default !;
    }

    // ---- detection ------------------------------------------------------------------------------------------
    private static void DetectIfChanged(double now)
    {
    }

    /// <summary>Re-read the cached index (off the main thread) and recompute the offer.</summary>
    public static void Detect(string why, string? path = null, string? stamp = null)
    {
    }

    private static string _lastOfferLine;
    /// <summary>Recompute the offer from the releases already read (settings or files changed).</summary>
    public static void Recompute(string why)
    {
    }

    private static DateTime SafeUtcNow()
    {
        return default !;
    }

    /// <summary>
    /// Drop the held notes that no longer apply: the running protocols changed (the release is read again), the release left
    /// the index (judged only on a read index), or the note is older than <see cref = "SelfHeldFile.MaxAgeDays"/>. Writes only
    /// when something is dropped.
    /// </summary>
    private static void PruneHeld(IReadOnlyList<SelfRelease> releases)
    {
    }

    /// <summary>Note a release that changes a protocol, so a later session holds it without downloading it again.</summary>
    private static void RememberHeld(SelfRelease release, SelfImage image, string change, int runningBootstrap, int runningHandshake)
    {
    }

    // ---- applying -------------------------------------------------------------------------------------------
    /// <summary>
    /// Apply the offered release: automatic (<paramref name = "byClick"/> false: only when the policy allows) or the Install
    /// tab's <b>Update</b> / the bridge (a managed or hand install). The download and inspection run off the main thread; the
    /// writes run on it, after the window is checked again.
    /// </summary>
    public static bool Begin(SelfOffer offer, string origin, bool byClick, out string message)
    {
        message = default !;
        return default !;
    }

    /// <summary>Main thread: keep, route and write. Always ends the run.</summary>
    internal static void Commit(SelfRelease release, SelfImage image, string origin, bool byClick)
    {
    }

    private static string CommitCore(SelfRelease release, SelfImage image, string origin, bool byClick)
    {
        return default !;
    }

    private static string Short(string sha)
    {
        return default !;
    }

    private static int BootstrapLinkProtocol()
    {
        return default !;
    }

    /// <summary>The running Bootstrap/Core protocol (live: Core's own <c>BootstrapLink.ProtocolVersion</c>, which Bootstrap accepted).</summary>
    internal static Func<int>? ProtocolProbe { get; set; }

    /// <summary>The running Core's handshake protocol (<c>Networking.Handshake.ProtocolVersion</c>).</summary>
    internal static int HandshakeProtocol()
    {
        return default !;
    }

    private static string SafeBootstrapPath(string root)
    {
        return default !;
    }

    /// <summary>Keep the running copy in the store (its Core image, its Bootstrap file when it is the running one, its tables).</summary>
    private static string KeepRunning(string root, SelfFacts facts, SelfRouteKind route, out string error)
    {
        error = default !;
        return default !;
    }

    private static bool SaveJournal(string root, SelfJournal journal, out string error)
    {
        error = default !;
        return default !;
    }

    private static void ClearJournal(string root, string note)
    {
    }

    private static void UndoStagedCore(string root, string sha)
    {
    }

    private static string Fail(string root, string version, string why, bool listFailed)
    {
        return default !;
    }

    private static void WriteRecord(string root, SelfRelease release, SelfImage image)
    {
    }

    // ---- after the swap, after a start ----------------------------------------------------------------------
    /// <summary>A requested Core swap: once Bootstrap reports it done, judge it on the loaded image.</summary>
    internal static void ConfirmSwap(string root, SelfJournal j)
    {
    }

    /// <summary>A failed swap left the new image on disk (Bootstrap promoted it): put the previous Core back for the next start.</summary>
    private static void RestoreDiskCore(string root, SelfJournal j)
    {
    }

    /// <summary>The release on trial runs and the process is healthy: end the trial and record the release.</summary>
    internal static void MarkHealth(string root, SelfJournal j, double now)
    {
    }

    /// <summary>A staged release whose Bootstrap <c>.next</c> went away (quarantined, or another deploy) is dropped.</summary>
    internal static void CheckStaged(string root, SelfJournal j)
    {
    }

    /// <summary>
    /// The pending-restart bar's Progenitor row: a release is staged and this process still runs the previous Bootstrap.
    /// Null when nothing waits.
    /// </summary>
    public static (string Version, string Name)? PendingRestart()
    {
        return default !;
    }

    // ---- bridge and readback --------------------------------------------------------------------------------
    public static int ClearFailed()
    {
        return default !;
    }

    public static Dictionary<string, object?> Describe()
    {
        return default !;
    }

    /// <summary>Bridge: forget this session's attempts (a pass may retry the same version).</summary>
    public static int ForgetAttempts()
    {
        return default !;
    }

    internal static void Reset()
    {
    }
}
