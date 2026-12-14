using System;
using System.Collections.Generic;
using Progenitor.Networking;
using Progenitor.PluginActions;
using Progenitor.Plugins;

namespace Progenitor.Ui;
/// <summary>What the switch can do for one mod.</summary>
internal enum ModSwitchMode
{
    /// <summary>No switch: nothing on this client to switch (a server-only row).</summary>
    Hidden = 0,
    /// <summary>A hot-loadable Progenitor mod: off unloads it now (reason Suspend), on loads it again.</summary>
    Live = 1,
    /// <summary>The change is recorded now and takes effect at the next start.</summary>
    Restart = 2,
    /// <summary>A switch is drawn but cannot act; <see cref = "ModSwitchView.Reason"/> says why.</summary>
    Unavailable = 3,
    /// <summary>Progenitor itself or the loader: turning it off is refused.</summary>
    Refused = 4,
}

/// <summary>Who owns the mod's files, as the switch needs to know it.</summary>
internal enum ModOwner
{
    /// <summary>A Progenitor plugin (<c>ProgenitorPlugin&lt;T&gt;</c>): its load can be skipped.</summary>
    Progenitor = 0,
    /// <summary>An ordinary BepInEx plugin: only the preloader can keep it off (by renaming its DLLs).</summary>
    Plain = 1,
    /// <summary>A part of Progenitor itself (<see cref = "ModEnableState.RequiredIds"/>).</summary>
    Required = 2,
    /// <summary>BepInEx, the loader.</summary>
    Loader = 3,
    /// <summary>Only the joined server listed it.</summary>
    ServerOnly = 4,
    /// <summary>Nothing says what it is.</summary>
    Unknown = 5,
}

/// <summary>A change asked for that happens at the next start.</summary>
internal enum ModSwitchPending
{
    None = 0,
    TurnsOff = 1,
    TurnsOn = 2,
    Removed = 3,
}

/// <summary>Everything the switch decision reads. Plain data, so every case has a test.</summary>
internal sealed class ModSwitchFacts
{
    internal string Id { get; init; }
    internal string Name { get; init; }
    internal ModOwner Owner { get; init; }
    /// <summary>Bootstrap's reloader can pause plugins in this process.</summary>
    internal bool BackendSupported { get; init; }
    /// <summary>Loaded from <c>progenitor-reload/</c> and not <c>ctx.UnsafeHarmony</c>: it can be unloaded now.</summary>
    internal bool Hot { get; init; }
    /// <summary>Unloaded and held by Bootstrap's pause table (by the switch or a server pause).</summary>
    internal bool Suspended { get; init; }
    /// <summary>The player turned it off (<see cref = "ModEnableState"/>).</summary>
    internal bool DisabledIntent { get; init; }
    /// <summary>This Core generation saw its <c>Load</c> (<see cref = "ModRegistry"/>).</summary>
    internal bool Known { get; init; }
    /// <summary>Its features run now (<see cref = "ModRegistryEntry.Running"/>: loaded; a failed <c>OnLoad</c> is not running).</summary>
    internal bool RunningNow { get; init; }
    /// <summary>What this start's load did (null when this generation never saw it).</summary>
    internal ModLoadOutcome? Outcome { get; init; }
    /// <summary>Skipped because this hard dependency is off (its display name); empty otherwise.</summary>
    internal string OffBecause { get; init; }
    /// <summary>A plain plugin: why its files cannot be named with certainty; empty when they can.</summary>
    internal string PlainWhy { get; init; }
    /// <summary>A plain plugin: the next-start request waiting for it, if any.</summary>
    internal PluginFileAction? PlainRequest { get; init; }
    /// <summary>A plain plugin: its DLLs are renamed off on disk (the preloader did it at an earlier start).</summary>
    internal bool PlainDisabledOnDisk { get; init; }
}

/// <summary>What the switch shows and whether it can be pressed.</summary>
internal sealed class ModSwitchView
{
    internal ModSwitchMode Mode { get; init; }
    /// <summary>Why the switch cannot act (Unavailable / Refused / Hidden); empty otherwise.</summary>
    internal string Reason { get; init; }
    /// <summary>The player's choice: the switch's position.</summary>
    internal bool On { get; init; }
    internal ModSwitchPending Pending { get; init; }
    /// <summary>Off by the player's choice and not running now: the status is <c>Disabled</c>.</summary>
    internal bool Disabled { get; init; }
    /// <summary>Off because this dependency (its name) is off; the status says so instead of <c>Disabled</c>.</summary>
    internal string OffBecause { get; init; }
    internal bool Interactive => default !;
    /// <summary>The status word of a next-start change, or empty.</summary>
    internal string PendingWord => default !;

    internal static string NameOf(ModSwitchMode mode)
    {
        return default !;
    }

    internal static string NameOf(ModSwitchPending pending)
    {
        return default !;
    }
}

/// <summary>The result of pressing the switch (or Retry, Uninstall, Cancel).</summary>
internal sealed class ModSwitchOutcome
{
    internal bool Ok { get; init; }
    /// <summary>One plain sentence for the page.</summary>
    internal string Message { get; init; }
    /// <summary>Every plugin id the action took with it (a live switch-off: siblings and dependants).</summary>
    internal IReadOnlyList<string> Taken { get; init; }

    internal static ModSwitchOutcome Fail(string message)
    {
        return default !;
    }

    internal static ModSwitchOutcome Done(string message, IReadOnlyList<string>? taken = null)
    {
        return default !;
    }
}

/// <summary>
/// SETTINGS1 stage 3: the mod page's on/off switch (docs/mod-settings.md, "Stage 3").
///
/// <list type="bullet">
/// <item><b>Hot-loadable Progenitor mods</b> switch live, through the machinery per-server mod pause
/// uses: off is Bootstrap's <c>SuspendPlugins</c> (unload reason <c>Suspend</c>; DLL siblings and
/// dependants go with it), on is <c>ResumePlugins</c>.</item>
/// <item><b>Restart-only Progenitor mods</b> (<c>BepInEx/plugins</c>, <c>ctx.UnsafeHarmony</c>)
/// record the choice; at the next start <c>ProgenitorPlugin.Load</c> skips their <c>OnLoad</c> (and
/// the <c>OnLoad</c> of every plugin that hard-depends on one), so they stay off.</item>
/// <item><b>Ordinary BepInEx plugins</b> whose files can be named with certainty get a next-start
/// request the preloader patcher carries out (<see cref = "PluginFileActions"/>): their DLLs are
/// renamed to <c>*.dll.old</c>.</item>
/// <item><b>Progenitor itself and the loader</b> are refused.</item>
/// </list>
///
/// <para>The choice is remembered in <c>progenitor-mod-state.json</c> (<see cref = "ModEnableState"/>).
/// A mod the player turned off is <i>held</i>: a server resume never brings it back
/// (<see cref = "IsHeld"/>, read by <see cref = "ServerModPause"/>), and should anything load it anyway
/// its <c>Load</c> skips <c>OnLoad</c>.</para>
/// </summary>
internal static class ModSwitch
{
    /// <summary>Tests only: the pause backend instead of Bootstrap's.</summary>
    internal static Func<IServerModPauseBackend>? BackendOverride { get; set; }
    /// <summary>The BepInEx root the plain-plugin requests are written under. Production: <c>Paths.BepInExRootPath</c>.</summary>
    internal static Func<string>? BepInExRoot { get; set; }
    /// <summary>Tests only: the clock.</summary>
    internal static Func<DateTime>? ClockUtc { get; set; }
    /// <summary>
    /// Review of 5a6e40f8, finding 6: the ordinary BepInEx plugins (not Progenitor's) that hard-depend
    /// on a plugin id, as (id, name). Production asks the chainloader; null answers none.
    /// </summary>
    internal static Func<string, IReadOnlyList<(string Id, string Name)>>? PlainDependantsProbe { get; set; }

    internal static IReadOnlyList<(string Id, string Name)> PlainDependantsOf(string id)
    {
        return default !;
    }

    /// <summary>Raised after the switch changed something (the menu rebuilds the list and the page).</summary>
    internal static event Action<string>? Changed;
    private static readonly HashSet<string> SessionHeld;
    // CLIENTPOLICY3: plugins this Core generation's switch unloaded itself (not a server pause it found).
    private static readonly HashSet<string> SwitchTook;
    private static readonly object Gate;
    // ---- words -------------------------------------------------------------------------------
    internal const string TurnedOff = "Turned off.";
    internal const string TurnedOn = "Turned on.";
    internal const string TurnedOnLoading = "Turned on. It loads as soon as its previous copy is cleaned up.";
    internal const string TurnedOnPaused = "Turned on. It stays paused for this server until you leave.";
    internal const string TurnedOnNotAllowed = "Turned on, but this server doesn't allow it, so it stays paused for this server until you leave.";
    internal const string NothingChangesAtStart = "Nothing changes at the next start.";
    internal const string RequestCanceled = "The request for the next start is canceled.";
    internal const string RetryStarted = "Loading it again.";
    internal const string RetryRestartOnly = "It was loaded when the game started. Restart the game to try again.";
    internal const string UnknownOwnerReason = "Progenitor cannot tell what installed this mod, so it cannot switch it.";
    /// <summary>A few words for the Install tab's "Managed elsewhere" row: why the preloader cannot act.</summary>
    internal static string ShortWhy(string? why)
    {
        return default !;
    }

    /// <summary>
    /// Re-review of 9a27bf01, finding 4: the main thread waits at most this long for the next-start
    /// file's lock (another process, or the preloader, may hold it); on a timeout the press says
    /// "busy, try again" instead of freezing the frame.
    /// </summary>
    internal static readonly TimeSpan LockWait;
    internal const string BusyTryAgain = "Busy: another game process is changing the Mods menu's requests. Try again in a moment.";
    internal static string BusyOr(string error)
    {
        return default !;
    }

    internal static string ManagedElsewhereReason(string why)
    {
        return default !;
    }

    internal static string WordOf(ModSwitchPending pending)
    {
        return default !;
    }

    // ---- the decision (pure) -----------------------------------------------------------------
    internal static ModSwitchView Decide(ModSwitchFacts f)
    {
        return default !;
    }

    private static ModSwitchView DecidePlain(ModSwitchFacts f)
    {
        return default !;
    }

    // ---- facts from the process --------------------------------------------------------------
    internal static IServerModPauseBackend Backend()
    {
        return default !;
    }

    private static DateTime Now()
    {
        return default !;
    }

    private static string Root()
    {
        return default !;
    }

    /// <summary>
    /// An ordinary plugin the preloader turned off is not loaded, so nothing reports its version:
    /// read it from the renamed DLL's own <c>[BepInPlugin]</c> metadata (<c>Foo.dll.old</c>). Empty
    /// when the mod is not off on disk or no DLL declares it.
    /// </summary>
    internal static string DisabledVersionOf(string id)
    {
        return default !;
    }

    /// <summary>True while the preloader holds this ordinary plugin off on disk.</summary>
    internal static bool PlainOffOnDisk(string id)
    {
        return default !;
    }

    /// <summary>The next-start state file, or an empty one when it cannot be read.</summary>
    internal static PluginFileState PlainState()
    {
        return default !;
    }

    // HOSTS1 round 9: a Mods list build reads each row's switch facts. Per row, those read the preloader's
    // state file (JSON), stat the disabled DLLs and asked the pause backend twice. Inside a build scope
    // (main thread only) each is read once.
    private static int _scope;
    private static PluginFileState? _scopedPlainState;
    private static List<PluginFileResult>? _scopedDisabledOnDisk;
    private static IReadOnlyList<string>? _scopedSuspendable;
    private static IReadOnlyList<PausedPlugin>? _scopedSuspended;
    private static bool? _scopedSupported;
    internal static void EnterScope()
    {
    }

    internal static void LeaveScope()
    {
    }

    private static List<PluginFileResult> DisabledOnDiskNow(string root)
    {
        return default !;
    }

    private static void ReadBackend(out bool supported, out IReadOnlyList<string> suspendable, out IReadOnlyList<PausedPlugin> suspended)
    {
        supported = default !;
        suspendable = default !;
        suspended = default !;
    }

    /// <summary>
    /// The facts for <paramref name = "id"/>, read now. <paramref name = "plain"/> is the identification
    /// of an ordinary plugin's files (null for everything else).
    /// </summary>
    internal static ModSwitchFacts FactsFor(string id, string name, ModOwner owner, PluginIdentification? plain = null)
    {
        return default !;
    }

    internal static ModSwitchView Describe(string id, string name, ModOwner owner, PluginIdentification? plain = null)
    {
        return default !;
    }

    /// <summary>
    /// A plugin the switch holds off: the player turned it off, or it went with one the player turned
    /// off. A server resume must never bring it back. Read from the state file, so it survives a Core swap.
    /// </summary>
    internal static bool IsHeld(string? id)
    {
        return default !;
    }

    private static HashSet<string> SuspendedIds()
    {
        return default !;
    }

    /// <summary>
    /// Once per Core generation: drop the <c>heldWith</c> lists of turned-off mods Bootstrap no longer
    /// holds (a process start empties its table; a Core swap keeps it).
    /// </summary>
    internal static int PruneStaleHolds()
    {
        return default !;
    }

    /// <summary>
    /// Review finding 2: the plugins paused for the joined server right now — in Bootstrap's table
    /// and not held by the switch. Bootstrap's resume also brings back what a released plugin depends
    /// on and what depends on it, so no switch action may resume while this is not empty.
    /// </summary>
    internal static List<string> ServerPausedNow()
    {
        return default !;
    }

    /// <summary>Resume <paramref name = "release"/> without the server-paused plugins, and keep those paused.</summary>
    private static IReadOnlyList<string> ResumeKeepingServerPauses(IServerModPauseBackend backend, List<string> release, List<string> serverPaused)
    {
        return default !;
    }

    /// <summary>
    /// What else turning <paramref name = "id"/> off takes with it, by name: a live switch, Bootstrap's
    /// closure (DLL siblings and dependants); a restart switch, the running plugins that hard-depend
    /// on it (their loads are skipped at the next start). Empty when nothing else goes.
    /// </summary>
    internal static List<string> AlsoTurnsOff(string id, ModSwitchView view)
    {
        return default !;
    }

    private static string NameOf(string id)
    {
        return default !;
    }

    // ---- actions -----------------------------------------------------------------------------
    /// <summary>Press the switch. <paramref name = "plain"/>: an ordinary plugin's identified files.</summary>
    internal static ModSwitchOutcome Set(string id, string name, ModOwner owner, bool on, PluginIdentification? plain = null)
    {
        return default !;
    }

    /// <summary>
    /// After a restart-only Progenitor mod is turned off: turn off at the next start the ordinary
    /// plugins that hard-depend on it, where the preloader can name their files, and record that this
    /// mod caused it (<see cref = "ModEnableEntry.PlainOff"/>). Returns their names.
    /// </summary>
    internal static List<string> TurnOffPlainDependants(string id, Func<string, PluginIdentification?> identify)
    {
        return default !;
    }

    /// <summary>
    /// Re-review of 9a27bf01, finding 1: the mod that caused them is on again, so each ordinary plugin
    /// it turned off comes back: a request still waiting is canceled, one already carried out gets a
    /// turn-on request. A plugin the player turned off separately was never recorded here.
    /// </summary>
    internal static List<string> RestorePlainDependants(IReadOnlyList<string> plainIds)
    {
        return default !;
    }

    private static ModSwitchOutcome LiveOff(string id, string name)
    {
        return default !;
    }

    private static ModSwitchOutcome LiveOn(string id)
    {
        return default !;
    }

    private static ModSwitchOutcome RestartSet(string id, string name, bool on)
    {
        return default !;
    }

    private static ModSwitchOutcome SetPlain(string id, string name, bool on, PluginIdentification? plain)
    {
        return default !;
    }

    /// <summary>Uninstall an ordinary plugin at the next start: its folder is moved to <c>BepInEx/progenitor-removed</c>.</summary>
    internal static ModSwitchOutcome RequestRemove(string id, string name, PluginIdentification? plain)
    {
        return default !;
    }

    /// <summary>Cancel an ordinary plugin's waiting next-start request.</summary>
    internal static ModSwitchOutcome CancelRequest(string id)
    {
        return default !;
    }

    /// <summary>True when a failed hot-loadable mod can be loaded again now.</summary>
    internal static bool CanRetry(string id)
    {
        return default !;
    }

    /// <summary>Load a mod whose <c>OnLoad</c> threw again: unload it (reason Suspend) and load it.</summary>
    internal static ModSwitchOutcome Retry(string id)
    {
        return default !;
    }

    // ---- next-start results -------------------------------------------------------------------
    /// <summary>
    /// Turn the preloader's failed results into problems (a warning on the mod, saying plainly what
    /// could not be done), so the row and the page say so instead of pretending. Called when the menu
    /// opens. A later request for the same plugin replaces the result, and clears the problem.
    /// </summary>
    internal static int ReconcileStartResults()
    {
        return default !;
    }

    // ---- helpers -----------------------------------------------------------------------------
    private static void Invalidate()
    {
    }

    private static void Raise(string id)
    {
    }

    private static void Log(string id, string line)
    {
    }

    private static bool Contains(IReadOnlyList<string>? list, string id)
    {
        return default !;
    }

    internal static void ResetForTests()
    {
    }
}
