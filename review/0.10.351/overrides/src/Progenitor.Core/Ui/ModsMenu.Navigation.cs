using System;
using System.Collections.Generic;
using BepInEx.Configuration;

namespace Progenitor.Ui;
/// <summary>
/// KEYS4 (requested 2026-09-30, docs/mods-menu.md#back-and-forward): back and forward inside the Mods
/// workspace, like a web browser, on the mouse's back and forward buttons by default. The keys are Core
/// keybinds in the <see cref = "KeybindScope.Window"/> scope (<see cref = "RegisterNavigationKeys"/>), so they
/// are remappable in the Keybinds tab, act in menus and (HUB2) on a window with tabs that holds the input,
/// and never clash with a gameplay key such as Auto Run on the forward button.
///
/// <para>The history (<see cref = "WorkspaceNavHistory"/>) records every place the player arrives at: a tab,
/// a mod, its settings, a custom or all-settings page, a Configuration section, and the jumps between the
/// Mods page's Keys section and the Keybinds tab. It is cleared when the workspace closes or opens anew.
/// Back and forward are ignored while a dialog is open or a key capture waits (the capture takes the mouse
/// button as the new key instead; the pump reads it before any bind fires).</para>
/// </summary>
public static partial class ModsMenu
{
    internal const string NavigateBackId = "NavigateBack";
    internal const string NavigateForwardId = "NavigateForward";
    internal static readonly KeyChord DefaultNavigateBack;
    internal static readonly KeyChord DefaultNavigateForward;
    internal const string ReasonNavigate = "navigate";
    private static readonly WorkspaceNavHistory Nav;
    private static bool _navRestoring;
    /// <summary>The Keybinds tab's section a link jumped to (the step's section), or empty for the default.</summary>
    private static string _navKeybindsSection;
    /// <summary>
    /// KEYS5: the mod whose page was reached through a Keybinds → Mods link (its Keys section), until the
    /// Mods page changes. View state, not a one-shot flag, so every read of the current place agrees.
    /// </summary>
    private static string _navModsKeysPlugin;
    /// <summary>The last back/forward: what it did, for the readback.</summary>
    private static string _navLast;
    internal const string NavClearedCoreReload = "core-reload";
    internal const string NavClearedWorldChange = "world-change";
    /// <summary>
    /// KEYS6: why the history last started empty: <see cref = "NavClearedCoreReload"/> (a new Core generation,
    /// which is also every game start; the history is never written to disk) or
    /// <see cref = "NavClearedWorldChange"/> (a world joined or left, or a server change).
    /// </summary>
    private static string _navClearedReason;
    private static int _navClearedCount;
    /// <summary>KEYS6: the client world the history belongs to (<c>ClientWorldEpoch.ObservedSequence</c>, 0 at the title).</summary>
    private static ulong _navWorld;
    private static ulong SafeWorldSequence()
    {
        return default !;
    }

    /// <summary>
    /// KEYS6: the history belongs to one world. A join, a leave to the title, or a server change (the client
    /// world's identity moved) clears it, whether the workspace is open or not.
    /// </summary>
    private static void CheckNavWorld()
    {
    }

    /// <summary>KEYS7: a game menu place was recorded while the world read 0 (a Core generation's first frames in a world).</summary>
    private static bool _navGameSeenAtZero;
    /// <summary>KEYS6: empty the history (a world change, or a lifecycle close for a server change).</summary>
    internal static void ClearNavigationHistory(string reason)
    {
    }

    /// <summary>
    /// Register the navigation keys in Core's cfg (<c>progenitor.ui.cfg</c>, <c>[Keybinds]</c>): Navigate back and
    /// forward on the mouse's back and forward buttons, and the Alt+Left / Alt+Right tab-history keys. HUB2: all four are
    /// <see cref = "KeybindScope.Window"/> keys, one action each everywhere: in a menu the history covers (the Mods workspace,
    /// the game's full-screen menu) a window with tabs under the pointer steps first, then the workspace; outside menus
    /// they step the window with tabs that holds the input, and only then (the game's input is blocked, so they never meet
    /// a game action). Allowed while our panels hold the input and at the title screen, where no chat window exists.
    /// Mouse buttons are never printable, so the title-screen exemption cannot eat a typed character.
    /// </summary>
    internal static IKeybindHandle[] RegisterNavigationKeys(object owner, ConfigFile file)
    {
        return default !;
    }

    /// <summary>
    /// HUB2: bind ids an earlier Core registered and this one does not: PR #42's separate window-tab mouse keys, now part
    /// of Navigate back and forward. Their saved rows (live or parked as orphans) are dropped so no stale row is written
    /// back and no conflict is ever raised for them.
    /// </summary>
    internal static readonly string[] RetiredNavigationKeyIds;
    /// <summary>HUB2: drop the retired keys' rows from <paramref name = "file"/> and save once when any was there. Never throws.</summary>
    internal static int DropRetiredNavigationKeys(ConfigFile file)
    {
        return default !;
    }

    internal const string NavigateBackKeysId = "NavigateBackKeys";
    internal const string NavigateForwardKeysId = "NavigateForwardKeys";
    internal static readonly KeyChord DefaultNavigateBackKeys;
    internal static readonly KeyChord DefaultNavigateForwardKeys;
    /// <summary>Back one place. False (nothing happens) at the start, while a dialog is open or a key capture waits, or when closed.</summary>
    internal static bool NavigateBack(string? reason = null)
    {
        return default !;
    }

    /// <summary>Forward one place. False at the end of the history and in the same cases as <see cref = "NavigateBack"/>.</summary>
    internal static bool NavigateForward(string? reason = null)
    {
        return default !;
    }

    /// <summary>
    /// KEYS7: a menu the history covers is open: the Mods workspace (either host), or the game's full-screen
    /// menu on any tab. The navigation keys fire only then (<see cref = "Keybinds.MenuScopeOpen"/>).
    /// </summary>
    internal static bool MenuContextOpen => default !;

    /// <summary>
    /// KEYS7 (live 2026-09-30: a Back from the in-game Mods view to Spellbook appended Spellbook, because the
    /// observer saw the workspace close and the tab change on later frames as the player's own navigation):
    /// a back or forward in progress. It holds the target and the place it left, is issued (the tab click, the
    /// menu or workspace open) as soon as it can be, and settles only when the observer sees the target: then
    /// the history's entry becomes the place reached and nothing is added. While it is in progress the observer
    /// records nothing. A place that is neither the start nor the target, seen after
    /// <see cref = "NavSettleGraceFrames"/>, is the player navigating elsewhere: the restore is dropped and that
    /// place is recorded as usual. After <see cref = "NavPendingTimeoutFrames"/> it is dropped.
    /// </summary>
    private sealed class NavRestore
    {
        internal NavRestore(NavStep target, NavStep? from)
        {
        }

        internal NavStep Target { get; }
        internal NavStep? From { get; }
        internal int Frames { get; set; }
        internal bool Issued { get; set; }
        internal bool OpenRequested { get; set; }
    }

    private static NavRestore? _navRestore;
    /// <summary>KEYS7: an inner tab to select once its page is shown, after a game step's top tab.</summary>
    private static (string Tab, int Inner)? _navPendingInner;
    /// <summary>Frames a restore waits for its target before it is dropped.</summary>
    internal const int NavPendingTimeoutFrames = 300;
    /// <summary>Frames in which the in-between views of a restore (the workspace closing, the tab the menu returns to) are not the player's navigation.</summary>
    internal const int NavSettleGraceFrames = 30;
    private static bool Navigate(bool back, string? reason)
    {
        return default !;
    }

    private static bool NavDone(string why)
    {
        return default !;
    }

    /// <summary>
    /// Record where the workspace is now, when it is a new place. KEYS5 (live 2026-09-30: Configuration's
    /// <b>Progenitor settings</b> page was not a step, so Back skipped to the tab before): the one place a
    /// step is taken is <see cref = "TickNavigation"/>, which the keybind pump runs once a frame, after every
    /// click, link, bridge op or dialog answer of that frame has settled; it reads the whole view
    /// (<see cref = "CurrentNavStep"/>), so no entry point can be missed and a half-built view is never
    /// recorded. The few calls at the ends of builds only record the same settled view a frame earlier. Not
    /// while a back or forward is arriving, and not while suspended.
    /// </summary>
    private static void NoteNavigation()
    {
    }

    /// <summary>
    /// KEYS5: the frame observer (from <see cref = "Keybinds.Pump"/>): the settled view is a step when it is new.
    /// KEYS6: also clears the history on a world change while the workspace is closed. KEYS7: first carries a
    /// back or forward in progress.
    /// </summary>
    internal static void TickNavigation()
    {
    }

    /// <summary>
    /// KEYS7: where the player is now for the history: the workspace's view while it is open (in game that is
    /// the MODS top tab), else the game's full-screen menu tab (and its inner tab when known), else nowhere.
    /// </summary>
    private static NavStep? CurrentPlace()
    {
        return default !;
    }

    /// <summary>
    /// KEYS7: act for <paramref name = "r"/> when it can. A workspace target with the workspace open is restored
    /// now; with it closed (a game tab is shown) the workspace is opened once the way the Open Mods menu key
    /// opens it (in a world through the MODS tab) and restored when it is up. A game target is selected by the
    /// tab click once the game's menu is up and the workspace is not its own window (else the workspace closes
    /// and the menu is asked to open, once).
    /// </summary>
    private static void IssueRestore(NavRestore r)
    {
    }

    /// <summary>KEYS7: true when the observer sees <paramref name = "r"/>'s target; the history's entry becomes the place reached.</summary>
    private static bool TrySettleRestore(NavRestore r)
    {
        return default !;
    }

    /// <summary>KEYS7: once a frame: issue, settle, or drop the restore in progress, then any inner tab owed.</summary>
    private static void ContinueRestore()
    {
    }

    private static void ContinueInnerTab()
    {
    }

    /// <summary>KEYS5: a Configuration settings page's <b>Back to Configuration</b>.</summary>
    internal static void BackToConfiguration()
    {
    }

    private static NavStep CurrentNavStep()
    {
        return default !;
    }

    /// <summary>Bring the workspace back to <paramref name = "step"/> through the ordinary paths.</summary>
    private static void RestoreNavStep(NavStep step)
    {
    }

    /// <summary>
    /// <c>mods_ui nav_back</c> / <c>nav_forward</c>: press the navigation keybind through
    /// <see cref = "Keybinds.SimulatePress(string? , string)"/>, the gates and winner rule a real mouse button
    /// meets, and return the dispatch with the history. Works with the workspace closed (the dispatch then
    /// says the bind works only while the Mods menu is open).
    /// </summary>
    public static object NavigateOp(bool back)
    {
        return default !;
    }

    /// <summary>
    /// KEYS7: <c>mods_ui menu_tab_state</c>: the game's full-screen menu as the history reads it (open, the
    /// current top tab, the inner tab when known, which tabs are shown) and the step it would record.
    /// </summary>
    public static Dictionary<string, object?> MenuTabState()
    {
        return default !;
    }

    /// <summary>The history for <c>mods_ui nav_state</c>: <c>{index, count, canBack, canForward, steps, last, open}</c>.</summary>
    public static Dictionary<string, object?> NavState()
    {
        return default !;
    }

    private static NavStep CurrentNavStepPeek()
    {
        return default !;
    }

    /// <summary>
    /// KEYS6: the view state the history reads (not the history itself), reset when the workspace closes or
    /// opens anew. The history survives a close: reopening records the opened view as a new place.
    /// </summary>
    private static void ResetNavViewState()
    {
    }

    /// <summary>
    /// KEYS6: whether <paramref name = "step"/> is a place that still exists. Mods and settings steps need
    /// their plugin listed and not unloaded or turned off; a custom page or settings group must still be
    /// registered; a Keybinds mod section needs a key of that mod; a Configuration section must be one of
    /// the tab's sections. An Install listing is always kept (the list shows what it can).
    /// </summary>
    internal static bool IsNavStepValid(NavStep step)
    {
        return default !;
    }

    private static bool ContainsIgnoreCase(IEnumerable<string> list, string value)
    {
        return default !;
    }

    /// <summary>KEYS6: the plugin still has a page: listed, and not unloaded or turned off.</summary>
    private static bool PluginPageExists(string pluginId)
    {
        return default !;
    }

    private static bool KeybindsSectionExists(string section)
    {
        return default !;
    }
}
