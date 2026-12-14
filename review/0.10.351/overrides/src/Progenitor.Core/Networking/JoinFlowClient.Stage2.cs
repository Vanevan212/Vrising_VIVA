using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Install;

namespace Progenitor.Networking;
/// <summary>JOINFLOW2: how "Restart and rejoin" brings the game back (built by the live side).</summary>
internal sealed class RelaunchPlan
{
    public RelaunchMode Mode { get; set; }
    /// <summary>Why the relaunch is manual (no Steam, no PowerShell), or empty.</summary>
    public string Why { get; set; }
    public string FileName { get; set; }
    public string Arguments { get; set; }
    public string Script { get; set; }
}

/// <summary>JOINFLOW2: the live side of "Restart and rejoin" (tests supply a fake).</summary>
internal interface IJoinRelauncher
{
    /// <summary>The relauncher for this process (probes Steam and PowerShell; starts nothing).</summary>
    RelaunchPlan Plan();
    /// <summary>
    /// Start the relauncher, detached, without blocking the caller. <paramref name = "done"/> runs once, on the main
    /// thread (live: a later frame; fakes may call it at once), with whether it started and, if not, why.
    /// </summary>
    void Start(RelaunchPlan plan, Action<bool, string> done);
    /// <summary>Quit the game the safe way (<c>Application.Quit</c>) after <paramref name = "delaySeconds"/>.</summary>
    void Quit(double delaySeconds);
}

/// <summary>
/// JOINFLOW2: Thunderstore installs from the join screens, Join now, and restart-and-rejoin. The batch and the
/// reconnect belong to the client, not to the screens: closing the screens never stops them.
/// </summary>
internal static partial class JoinFlowClient
{
    private static JoinInstallBatch? _batch;
    private static JoinTarget? _batchTarget;
    private static JoinMode _batchMode;
    private static bool _batchFinishedHandled;
    private static int _batchDirty;
    private static double _lastBatchRefresh;
    private static IReadOnlyDictionary<string, PackageVersions>? _tsVersions;
    private static string _tsVersionsKey;
    private static int _versionsDirty;
    /// <summary>Mod compatibility C4: rebuild the open screens' model at the next tick (Progenitor's releases were read).</summary>
    internal static void MarkVersionsDirty()
    {
    }

    private static JoinReconnect? _reconnect;
    /// <summary>
    /// LOCALREJOIN1: what this PC knows about the reconnect target and its own server (the configured folder, its port, whether
    /// it runs here). Null (tests, an older wiring): every reconnect uses the original address.
    /// </summary>
    internal static Func<JoinTarget, JoinLocalFacts?>? LocalRejoinFactsProbe { get; set; }

    private static double _reconnectCanceledAt;
    private static RejoinRecord? _rejoinRecord;
    private static bool _rejoinChecked;
    private static Dictionary<string, object?>? _lastRelaunch;
    private static string _lastPickup;
    /// <summary>Builds the installer of one batch (live: the Install tab's catalog machinery). Null: not available.</summary>
    internal static Func<IReadOnlyList<JoinInstallRequest>, IJoinPackageInstaller?>? InstallerFactory { get; set; }
    /// <summary>The package index the version lists come from (live: Thunderstore plus the local index).</summary>
    internal static JoinPackageIndex? PackageIndex { get; set; }
    /// <summary>The joined server's address, port, transport, password use and hosting (live: Bootstrap's connect record).</summary>
    internal static Func<JoinTarget>? TargetProbe { get; set; }
    internal static IJoinRelauncher? Relauncher { get; set; }
    internal static IJoinConnectHost? ConnectHost { get; set; }
    /// <summary><c>BepInEx/config/progenitor-rejoin.json</c>.</summary>
    internal static string RejoinPath => default !;
    /// <summary>Whether this join's connection used a password (live: <c>ModManifest.ReadLiveConnectUsedPassword</c>).</summary>
    internal static Func<bool>? PasswordProbe { get; set; }

    private static bool _passwordUsed;
    // Called with Gate held at each point the join is seen (the request, the catalog, the refusal): the client
    // world still exists then, and a refusal ends it. Sticky for the join; never the password itself.
    private static void CapturePasswordLocked()
    {
    }

    // ---- Thunderstore batch -------------------------------------------------------------------
    private static List<string> PackagesOf(IReadOnlyList<JoinInstallRequest> requests)
    {
        return default !;
    }

    private static bool ThunderstoreTrustNeeded(IReadOnlyList<JoinInstallRequest> requests)
    {
        return default !;
    }

    private static JoinThunderstoreFacts ThunderstoreFactsFor(IReadOnlyList<JoinInstallRequest> requests)
    {
        return default !;
    }

    /// <summary>The server (address and key) is still the one the confirmation was shown for.</summary>
    private static bool ThunderstoreKeyUnchanged(JoinThunderstoreFacts shown)
    {
        return default !;
    }

    /// <summary>A row's state in the current batch, by required id or recommended key.</summary>
    internal static JoinInstallRowState? InstallStateOf(string? key)
    {
        return default !;
    }

    /// <summary>Rows refused by an earlier batch of this join (by key); cleared on the next join attempt.</summary>
    private static readonly Dictionary<string, JoinInstallRowState> RefusedThisJoin;
    // Which join a batch belongs to: OnJoinAttempt advances it, so a batch still running from the last join
    // never carries its refusals into this one.
    private static int _joinGeneration;
    private static int _batchJoinGeneration;
    // Called with Gate held: keep the refusals of the batch about to be replaced (this join's only).
    private static void KeepRefusalsLocked()
    {
    }

    private static string StartBatch(IReadOnlyList<JoinInstallRequest> requests, bool acknowledge)
    {
        return default !;
    }

    // The address this process dialed for this join (Bootstrap's connect record at the join's attempt), or null.
    private static JoinTarget? _joinDialed;
    // Called with Gate held from OnJoinAttempt: capture what this join dialed (never a guess from the catalog).
    private static void CaptureDialedLocked()
    {
    }

    // Called with Gate held: the server this join went to.
    private static JoinTarget CurrentTargetLocked()
    {
        return default !;
    }

    private static void TickBatch(double now)
    {
    }

    /// <summary>
    /// 2026-10-05: a Thunderstore batch that finished inside an install window with everything loaded answers the
    /// handshake again, as Turn on and Use kept do, once the installed handshake mods are declared (or after
    /// <see cref = "TurnOnWaitSeconds"/>). Without it the window only said "the join continues by itself" and lapsed.
    /// </summary>
    private sealed class WindowReAnswerWait
    {
        public List<string> Ids { get; init; }
        public double Deadline { get; init; }
        public int Generation { get; init; }
        public string Names { get; init; }
        /// <summary>A6: where the batch installed from, for the log (Thunderstore, the local test source).</summary>
        public string Source { get; init; }
    }

    private static WindowReAnswerWait? _windowReAnswer;
    /// <summary>The ids an in-window batch is waiting to see declared before it re-answers (readback; empty when none).</summary>
    internal static IReadOnlyList<string> WindowReAnswerPending
    {
        get
        {
            return default !;
        }
    }

    // Called with Gate held from FinishBatch: arm the re-answer for a batch whose required rows all loaded in the window.
    private static void ArmWindowReAnswerLocked(JoinPageModel model, IReadOnlyList<JoinInstallRowState> rows)
    {
    }

    private static void TickWindowReAnswer(double now)
    {
    }

    /// <summary>A6: the window's page after its re-answer: the join continues (sent), or the truth and Join again.</summary>
    private static void WindowAnswerOutcome(string names, bool sent)
    {
    }

    /// <summary>Every id is in this client's handshake answer with a version (the reloader loaded it and it declared itself).</summary>
    private static bool AllIdsDeclared(IReadOnlyList<string> ids)
    {
        return default !;
    }

    /// <summary>A batch ended: the Result page (Join now, or Restart and rejoin) or a line on the mods page.</summary>
    private static void FinishBatch(JoinInstallBatch batch)
    {
    }

    // Called with Gate held.
    private static JoinResultOffer BuildOfferLocked(JoinAfterInstall kind, IReadOnlyList<JoinInstallRowState> rows, bool inPlace = false)
    {
        return default !;
    }

    /// <summary>
    /// INPLACE1: answer the handshake again on this connection (the mod report follows the answer), so the server's
    /// re-check sees the fix; when no answer can go out, the report alone when this server asks for one. The offer says
    /// honestly when nothing reached the server.
    /// </summary>
    private static void FinishInPlace(JoinResultOffer offer, string what)
    {
    }

    /// <summary>
    /// INPLACE1 review: the server's own check run on the answer this client would send now (live:
    /// <see cref = "Handshake.PreflightReAnswer"/>): whether the request is known in full, and the problems it finds.
    /// </summary>
    internal static Func<(bool Checkable, IReadOnlyList<string> Problems)> ReAnswerPreflight { get; set; }

    private static (bool Checkable, IReadOnlyList<string> Problems) LivePreflight()
    {
        return default !;
    }

    /// <summary>
    /// INPLACE1: the Result offer for a fix that finished in this server's world (Gate held): <paramref name = "done"/> for the
    /// sentence (<c>installed</c>, <c>turned on</c>), <paramref name = "notSentDone"/> for the one used when nothing reached the
    /// server. The caller sends it with <see cref = "FinishInPlace"/> once the fix is in this client's answer.
    /// </summary>
    private static JoinResultOffer InPlaceOfferLocked(string names, string done, string notSentDone)
    {
        return default !;
    }

    /// <summary>
    /// INPLACE1: show an in-place result: the Result page (Done) while the join screens are open, else (the player closed
    /// them while it ran) a notice in the world with the same sentence, so the outcome is never only in the log.
    /// </summary>
    private static void ShowInPlace(JoinResultOffer offer)
    {
    }

    /// <summary>INPLACE1: a notice in the world (live: the mod pause notice's popup). Null: none.</summary>
    internal static Action<string, string>? InPlaceNotice { get; set; }

    /// <summary>The source words a finished batch logs: Thunderstore, the local test source, or both.</summary>
    internal static string BatchSourceWords(IReadOnlyList<JoinInstallRowState> rows)
    {
        return default !;
    }

    /// <summary>INPLACE1: the Result page's finish mode for the bridge.</summary>
    internal static string FinishModeName(JoinResultOffer o)
    {
        return default !;
    }

    internal static string KindName(JoinAfterInstall kind)
    {
        return default !;
    }

    // ---- version lists -------------------------------------------------------------------------
    /// <summary>Read the version lists of the packages this join names, in the background, once per set.</summary>
    private static void EnsureVersions()
    {
    }

    // ---- Restart and rejoin --------------------------------------------------------------------
    private static string Relaunch(bool dryRun)
    {
        return default !;
    }

    /// <summary>
    /// Starts the relauncher without blocking this frame and runs <paramref name = "after"/> once with its answer.
    /// Returns <paramref name = "after"/>'s result when the answer came at once, else <c>quitting</c> (the game quits as
    /// soon as the relauncher answers, at once or, when it failed, the manual way).
    /// </summary>
    private static string BeginRelaunch(IJoinRelauncher relauncher, RelaunchPlan plan, Func<bool, string, string> after)
    {
        return default !;
    }

    private static string AfterRestartStart(IJoinRelauncher relauncher, bool started, string error)
    {
        return default !;
    }

    private static int _relaunching;
    // Called with Gate held: what the record remembers for the after-relaunch summary.
    private static List<RejoinRow> RecordRowsLocked()
    {
        return default !;
    }

    // ---- Join now and the reconnect -------------------------------------------------------------
    private static string StartJoinNow()
    {
        return default !;
    }

    /// <summary>Open the Rejoin page and start connecting (unless the server needs its password).</summary>
    private static void OpenReconnect(JoinTarget target, bool afterRestart, RejoinRecord? record)
    {
    }

    // ---- F22: rejoin a server that restarts for Progenitor (Stop server to apply, a pending server restart) --------
    /// <summary>F22: how long after the connection ended a rejoin keeps waiting for the server to come back.</summary>
    internal const double WaitForServerSeconds = 300;
    /// <summary>F22: the pause between connect attempts while waiting.</summary>
    internal const double WaitRetrySeconds = 10;
    private static double _rejoinArmedUntil;
    private static string _rejoinArmedWhy;
    private static bool _rejoinArmedAuto;
    private static JoinTarget? _rejoinArmedTarget;
    private static double _waitUntil;
    private static double _waitRetryAt;
    private static int _waitAttempts;
    private static JoinTarget? _waitTarget;
    private static JoinReconnect? _waitReconnect;
    /// <summary>F22: the connected server reports installs waiting for its restart (live: the remote status). Null: never.</summary>
    internal static Func<bool>? ServerRestartPendingProbe { get; set; }

    /// <summary>
    /// F22 (live 2026-10-07): Progenitor asked the connected server to stop (its stop request was accepted), or knows a
    /// restart is due: when this connection ends within ten minutes, the screens offer to rejoin it when it is back.
    /// F37 (live 2026-10-08): <paramref name = "autoRejoin"/> is the player's own restart (Save, stop and start again): the
    /// rejoin starts by itself when the connection ends, on the Rejoin page with its Cancel, instead of asking.
    /// </summary>
    internal static void ArmRejoinWhenBack(string why, bool autoRejoin = false)
    {
    }

    // Called with Gate held: Core going down (and tests) drops the armed and waiting rejoin.
    private static void ResetRejoinWaitLocked()
    {
    }

    // Called with Gate held: no reconnect waits for a restarting server any more.
    private static void StopWaitingLocked()
    {
    }

    /// <summary>F22 review (M3): the stop did not happen: no rejoin is offered for it.</summary>
    internal static void DisarmRejoinWhenBack()
    {
    }

    // Called with Gate held.
    private static bool WaitingForServerLocked(double now)
    {
        return default !;
    }

    /// <summary>F22: the connection ended: offer the rejoin when the server is restarting for Progenitor. True when offered.</summary>
    private static bool OfferRejoinWhenBack()
    {
        return default !;
    }

    /// <summary>F22: the next connect attempt while waiting for the server to come back.</summary>
    private static void TickWaitForServer(double now)
    {
    }

    private sealed class PromptWatch
    {
        public JoinTarget Target { get; init; }
        public string Name { get; init; }
        public double Deadline { get; set; }
    }

    private static PromptWatch? _promptWatch;
    /// <summary>F19: how long after the game's password prompt opened a rejoin with no join counts as failed.</summary>
    internal const double PromptWatchSeconds = 60;
    /// <summary>
    /// F19 (live 2026-10-07): after the rejoin handed over to the game's password prompt, a join ends the watch; the title
    /// screen with no world past <see cref = "PromptWatchSeconds"/> (the prompt closed, or nothing connected) shows
    /// <c>Couldn't rejoin &lt;server&gt;: …</c> with Join, unless other join screens took over.
    /// </summary>
    private static void TickPromptWatch(double now)
    {
    }

    private static void TickReconnect(double now)
    {
    }

    // Called with Gate held from OpenOrRefresh: the join a reconnect started is answered by its own screens.
    private static string EndReconnectLocked(string why, JoinPageModel model)
    {
        return default !;
    }

    private static string CancelReconnect()
    {
        return default !;
    }

    /// <summary>The Rejoin page closed (Cancel, Escape, Continue): a connect still in progress is canceled.</summary>
    private static void ClosedRejoin()
    {
    }

    // ---- after-relaunch pickup -------------------------------------------------------------------
    /// <summary>
    /// REJOINSELF1: this process wrote the restart records and is quitting: the start pickup must not run here (it would
    /// spend the records the relaunched game needs).
    /// </summary>
    internal static void MarkRejoinPickupDone()
    {
    }

    /// <summary>The start pickup already ran (or was ruled out) in this Core generation.</summary>
    internal static bool RejoinPickupChecked => default !;

    /// <summary>Once per Core generation, when the main menu is ready: pick up a rejoin record a relaunch left.</summary>
    private static void TickRejoinPickup()
    {
    }

    /// <summary>Take the record and rejoin (or say why not). <paramref name = "source"/> is <c>start</c> or <c>bridge</c>.</summary>
    internal static string PickUp(string source)
    {
        return default !;
    }

    // ---- readback --------------------------------------------------------------------------------
    internal static string AvailabilityName(PackageVersionAvailability a)
    {
        return default !;
    }

    internal static Dictionary<string, object?>? DescribeInstall(JoinInstallRowState? state)
    {
        return default !;
    }

    internal static Dictionary<string, object?>? DescribeRecord(RejoinRecord? r)
    {
        return default !;
    }

    private static void DescribeStage2(Dictionary<string, object?> d)
    {
    }

    private static List<object?> TurnOnsOf(JoinThunderstoreFacts t)
    {
        return default !;
    }

    private static void DescribeStage2Session(Dictionary<string, object?> d, JoinFlowSession s)
    {
    }
}
