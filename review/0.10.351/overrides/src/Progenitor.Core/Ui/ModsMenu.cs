using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BepInEx.Configuration;
using Progenitor.Config;
using Progenitor.Dev;
using Progenitor.Install;
using Progenitor.Networking;
using Progenitor.PluginActions;
using Progenitor.Plugins;
using System.Net.Http;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Progenitor.Ui;
/// <summary>Shared mod directory and owned custom pages. Use ctx.Menu from reloadable mods.</summary>
public static partial class ModsMenu
{
    private static readonly Dictionary<string, ModMenuRegistration> Mods;
    private static readonly OwnedPanel Owned;
    private static readonly OwnedPanel Sidebar;
    private static readonly OwnedPanel Strip;
    private static readonly object Owner;
    private static ModsTabState? _tabState;
    private static LocalServerFolder? _folder;
    private static ModsConfigBindings? _bindings;
    private static IInstallCatalog? _catalog;
    /// <summary>AUTOUPDATE2 (phase 1 open issue 3): the index URL the catalog and its refresher were built for.</summary>
    private static string _catalogIndexUrl;
    private static InstallModsPane? _installPane;
    private static ConfigurationPane? _configPane;
    // LIST3 item 10: the automatic index refresh (null in tests and without a BepInEx root) and its once-per-open latch.
    private static InstallIndexRefresher? _indexRefresher;
    /// <summary>TSTRAFFIC1: the Mods menu's one lease on the shared HTTP client (kept across catalog rebuilds).</summary>
    private static SharedCatalogHttp.Lease? _httpLease;
    private static bool _indexOpenHandled;
    // LIST2: per-process listing caches; they outlive one pane so a tab switch keeps the icons and READMEs.
    private static ListingDiskCache? _diskCache;
    private static IconCache? _iconCache;
    private static CancellationTokenSource? _installLoadCts;
    private static CancellationTokenSource? _installDocsCts;
    private static bool _installFrameArmed;
    private static string? _installSeenKey;
    private static string _installSeenSearch;
    private static int _closeCalls;
    private static (string Caption, MenuRowTone Tone)[] _lastStripRows;
    private static readonly FieldInfo? PanelChildren;
    private static readonly FieldInfo? SettingsOwned;
    private static string? _selected;
    private static string _search;
    // MODS1/MODS2: Mods-tab sidebar shape. Both are mirrored into _tabState.Mods so a tab switch keeps them.
    private static bool _serverExpanded;
    private static bool _requiredExpanded;
    // MODS1: the last Remove / Update sentence the Mods plugin page showed, and whose page it belongs to.
    private static string _modsActionNote;
    private static string _modsActionPlugin;
    // MODSPAGE1: the mod page built last (its rows answer the widget_read extras), the y/n prompt it
    // has open and whose page that prompt belongs to, and the per-client Like store.
    private static ModPagePane? _modPage;
    // SETTINGS1 stage 3: the identification of the page's ordinary plugin (null for every other page).
    private static PluginIdentification? _pagePlain;
    private static bool _pagePlainKnown;
    private static ModPromptKind _modPrompt;
    private static string _modPromptPlugin;
    /// <summary>SETTINGS1: the settings search text of the mod page on show, and whose page it is.</summary>
    private static string _settingsQuery;
    private static string _settingsQueryPlugin;
    /// <summary>The dialog tag of <b>Reset all to defaults</b>.</summary>
    internal const string ResetAllDialogTag = "modSettingsResetAll";
    // LINK1: the remembered listing each loaded plugin's name resolved to, with its confidence.
    private static LoadedListingIdentityCache? _loadedListings;
    /// <summary>
    /// How many times the live search filter actually changed. Overview / refresh
    /// must increment this exactly once when it clears a typed filter, and no
    /// other rebuild path may.
    /// </summary>
    internal static int SearchFilterChanges { get; private set; }

    /// <summary>SEARCHCLEAR1: the Mods list's search box (kept with the list), emptied when the workspace closes.</summary>
    private static IUiInput? _sidebarSearchInput;
    /// <summary>The Mods search the list is filtered by (tests).</summary>
    internal static string ModsSearchForTests => default !;

    private static string _pageKind;
    private static string _pageId;
    private static bool _hideLogged;
    private static string _lastTransitionLine;
    private static float _listScroll;
    private static float _contentScroll;
    private static float _listOffsetY;
    private static float _contentOffsetY;
    private static bool _searchRebuildQueued;
    private static bool _directoryRefreshQueued;
    // MODLIST1: a list entry is a cell row now; the tuple keeps its field name for the refilter.
    private static readonly List<(IUiHandle Button, string Id, string Name)> _catalogRows;
    private static IUiLabel? _emptyModsLabel;
    /// <summary>
    /// Remaining <see cref = "UiPanelHandle.Hide"/> calls in the current Escape sweep
    /// that must no-op after the search box consumed the key. Sequential, not nested:
    /// OnBootstrapKey hides every shown panel one after another. Released on Escape
    /// key-up, close and uninstall — not in <see cref = "NotifyHiddenByEscape"/>, which
    /// runs between the paired 27 and 17 dispatches of one physical press.
    /// </summary>
    private static int _escapeSkipRemaining;
    private static readonly UiEscapeSweep EscapeSweep;
    // One-shot: Overview / refresh must land at the top even when the workspace is already open.
    // Selection and RebuildSidebar still capture/restore. Not keyed off ReasonUserButton — that
    // reason is shared with OpenMod row clicks, which must preserve.
    private static bool _resetListOnBegin;
    private static bool _awaitingNativeFrame;
    public static bool IsOpen => default !;
    /// <summary>A framework dialog is on screen (over the workspace or over the HUD); the bridge's label-only <c>widget_click</c> reaches it.</summary>
    public static bool DialogOpen => default !;
    /// <summary>True while in-game open is waiting for a native frame before drawing panes.</summary>
    internal static bool AwaitingNativeFrame => default !;

    /// <summary>Word drawn inside the empty sidebar search field. Also the widget identity <c>mods_ui rects</c> matches.</summary>
    public const string SearchPlaceholder = "Search mods and settings";
    public const string SearchRowName = MenuRowStyle.SearchRowName;
    public const string SearchHintWordName = MenuRowStyle.SearchHintWordName;
    public const string SearchHintGlyphName = MenuRowStyle.SearchHintGlyphName;
    public const string SearchHintName = MenuRowStyle.SearchHintName;
    /// <summary>Unity root name of the tab-strip panel. <c>mods_ui rects</c> finds buttons under this.</summary>
    public const string StripRootName = "tab-strip";
    public const string StripKind = "tab-strip";
    public const string StripPanelTitle = "Mods workspace tabs";
    public const float SearchHintMinAlpha = MenuRowStyle.SearchHintMinAlpha;
    public const string OwnedCaretName = UiOwnedCaret.Name;
    public const string WorkspaceRootName = ModsWorkspaceFrame.RootName;
    public const string WorkspaceHolderName = ModsWorkspaceFrame.HolderName;
    public const string WorkspaceBackdropName = ModsWorkspaceFrame.ImageName;
    public const string WorkspaceScrimName = ModsWorkspaceFrame.ScrimName;
    public static bool WorkspaceBackdropIsDrawable(bool assigned, bool active, bool graphicEnabled, float alpha, float rectW, float rectH, int backdropSorting, int panelsSorting, int meshCount)
    {
        return default !;
    }

    // Public facade for Dev/Ops over Ui internals (Dev is a separate assembly with no
    // InternalsVisibleTo; ModsMenu is the documented public shape). Pure pass-throughs.
    // Value tuples, not a new public type: ApiSurfaceTests would then require a
    // coordinator-owned docs/api.md row.
    /// <summary>Captions and selected flags for the three workspace tabs, or empty when closed.</summary>
    public static (string Name, bool Selected)[] WorkspaceStripButtons()
    {
        return default !;
    }

    /// <summary>True while the strip pane is shown.</summary>
    public static bool WorkspaceStripIsShown => default !;

    /// <summary>
    /// <c>mods</c> / <c>install</c> / <c>configuration</c> while the workspace is
    /// open, otherwise null. Used by <c>mods_ui hit</c> to tag an armed field's owner tab.
    /// </summary>
    public static string? CurrentTabStatusName()
    {
        return default !;
    }

    /// <summary>
    /// Native hosted-page background rect the in-game frame matches, plus
    /// <c>nativeBackgroundWhy</c> (<c>live</c> / <c>cached</c> / a miss).
    /// </summary>
    public static (bool Found, string Why, float X, float Y, float Width, float Height) WorkspaceNativeBackground()
    {
        return default !;
    }

    /// <summary>
    /// Names of the native objects that set the in-game frame bottom
    /// (<c>ViewParent</c> plus qualifying footer chrome). Empty offline.
    /// </summary>
    public static string WorkspaceFrameExtentWhy()
    {
        return default !;
    }

    /// <summary>The backdrop's clipped visible rect: the image rect intersected with its RectMask2D holder.</summary>
    public static void WorkspaceClippedVisibleRect(float imageX, float imageY, float imageW, float imageH, float holderX, float holderY, float holderW, float holderH, out float visX, out float visY, out float visW, out float visH)
    {
        visX = default !;
        visY = default !;
        visW = default !;
        visH = default !;
    }

    /// <summary>True while the title view (<c>MainMenuNewView</c>) is held inactive by the Mods workspace.</summary>
    public static bool TitleViewIsHidden => default !;
    /// <summary>Title castle video <c>StunVideoPlayer.isPlaying</c>, or null when unread.</summary>
    public static bool? TitleVideoPlaying => default !;

    /// <summary>
    /// Play-view <c>MenuBackgroundImage</c> clone behind the title-site workspace.
    /// <c>present</c>, <c>source</c> (<c>prefab</c> / <c>live-clone</c> / <c>none</c>),
    /// <c>sprite</c>, <c>material</c>, <c>shader</c>.
    /// </summary>
    public static object DescribePlayBackdrop()
    {
        return default !;
    }

    /// <summary>
    /// Owned click-blocker for <c>mods_ui status.curtain</c>:
    /// <c>{present, raycastTarget}</c>.
    /// </summary>
    public static object DescribeCurtainStatus()
    {
        return default !;
    }

    /// <summary>
    /// Job KEY2. <c>mods_ui status.focus</c>:
    /// <c>{field: mods-search|install-search|none, hotkeysBlocked, blockedActions[]}</c>.
    ///
    /// <para>
    /// <paramref name = "fieldId"/> is the runtime's own answer and <paramref name = "blocked"/> is
    /// the flag <c>GameInputBlocker.Mask</c> actually reads, deliberately taken from two places:
    /// the pair disagreeing is precisely the bug this readback exists to show - a field focused
    /// with the hotkeys still live (the reported defect), or the hotkeys still taken after focus
    /// went away (a menu the player cannot navigate). <c>blockedActions</c> is empty unless the
    /// block is on, so the row says what is being taken rather than what would be.
    /// </para>
    /// </summary>
    internal static Dictionary<string, object?> FocusStatus(string? fieldId, bool blocked)
    {
        return default !;
    }

    /// <summary>
    /// Job KEY3. <c>mods_ui status.focus.guard</c>:
    /// <c>{registered, order, masked}</c> — the second input context, at
    /// <see cref = "UiInputCapture.HotkeyGuardOrder"/> (498), which is the one walked <i>before</i>
    /// <c>FullscreenMenuMapper</c> at 502 and therefore the one that can actually take the in-menu
    /// letter hotkeys.
    ///
    /// <para>
    /// <b>This row exists to settle a question the dump cannot.</b> The mapper reads the outer-tab
    /// letters from <c>InputsUp</c> and <c>BlockInputState</c> has no <c>BlockKeyUp</c>, so whether
    /// <c>BlockKey</c> subtracts from a later context's release list is unknown offline. The three
    /// keys separate the three live outcomes that would otherwise look identical from the player's
    /// seat: <c>registered: false</c> is an ordering or add failure (see
    /// <see cref = "UiInputCapture.GuardRefusedLog"/>); <c>registered: true</c> with
    /// <c>masked: 0</c> while a field is focused means the mask is not being reached at all; and
    /// <c>masked</c> incrementing while the tab still moves is the <c>InputsUp</c> answer, which is
    /// what <c>MenuHotkeyGuard.UseSetStatePrefix</c> is pre-built for.
    /// </para>
    ///
    /// <para>
    /// <c>masked</c> is applications in the last second, not a total: this is a per-frame callback,
    /// so a total would only ever say "the guard has run since the client started". Zero is
    /// therefore the correct reading a second after the last press, and <c>order</c> is reported
    /// rather than assumed so a reader never has to trust that the constant in the docs is the
    /// constant in the build.
    /// </para>
    /// </summary>
    internal static Dictionary<string, object?> GuardStatus(long nowMs)
    {
        return default !;
    }

    /// <summary>
    /// The two <c>status.focus.field</c> ids, re-exported for Dev: <see cref = "MenuHotkeyGuard"/> is
    /// Core-internal and there is no <c>InternalsVisibleTo</c> for Dev (the same seam
    /// <c>ModsUiOps.ReadRoute</c> is on), and a Dev op comparing against its own string literal is
    /// how the readback and the guard would come to disagree about a name.
    /// </summary>
    public const string MenuHotkeyModsSearch = MenuHotkeyGuard.ModsSearch;
    /// <summary>The Install toolbar input cell's id. See <see cref = "MenuHotkeyModsSearch"/>.</summary>
    public const string MenuHotkeyInstallSearch = MenuHotkeyGuard.InstallSearch;
    /// <summary>
    /// Job KEY3. <see cref = "UiInputCapture.HotkeyGuardOrder"/> re-exported for Dev, on the same
    /// seam and for the same reason as <see cref = "MenuHotkeyModsSearch"/>:
    /// <c>UiInputCapture</c> is Core-internal, and the alternative is <c>ModsUiOps</c> spelling
    /// <c>498</c> in its own throw-path literal — which is precisely how the readback and the
    /// registration would come to disagree about the order the readback is reporting.
    /// </summary>
    public const int MenuHotkeyGuardOrder = UiInputCapture.HotkeyGuardOrder;
    /// <summary>SEARCHCLEAR1: <c>mods_ui widget_click {label: "search-clear"}</c> presses the shown search box's clear button.</summary>
    public const string SearchClearLabel = MenuRowStyle.SearchClearName;
    /// <summary>
    /// SEARCHCLEAR1 readback (<c>status.focus.searchClear</c>, <c>widget_read.searchClear</c>): the shown
    /// search box and its clear button. <c>{field: none}</c> off the client.
    /// </summary>
    public static Dictionary<string, object?> DescribeSearchClear()
    {
        return default !;
    }

    private static Dictionary<string, object?> PressSearchClear()
    {
        return default !;
    }

    /// <summary>The live <see cref = "FocusStatus"/>; <c>none</c> and unblocked off the client.</summary>
    public static Dictionary<string, object?> DescribeFocusStatus()
    {
        return default !;
    }

    /// <summary>
    /// Owned click-blocker row for <c>mods_ui rects</c>:
    /// <c>{present, active, raycastTarget, alpha, sortingOrder, x,y,width,height}</c>.
    /// </summary>
    public static Dictionary<string, object?> DescribeCurtainRect()
    {
        return default !;
    }

    /// <summary>
    /// True while the native FullscreenMenu hosted view (Spellbook, Vampire Powers, …)
    /// is held inactive because Mods is open from the top tab.
    /// </summary>
    public static bool HostedViewIsHidden => default !;
    /// <summary>
    /// Previously selected native outer tab and whether its selected visual is
    /// cleared. Empty when none is held; otherwise <c>SpellBook:cleared</c> or
    /// <c>SpellBook:lit</c>. The <c>mods_ui rects</c> detail key of the same name.
    /// </summary>
    public static string OuterTabVisual => default !;
    /// <summary>
    /// Alive owned top-tab GameObjects named <c>progenitor-ui-core-mods-tab</c> in the
    /// native tab group. <c>mods_ui rects</c> reports this as <c>ownedTopTabCount</c>.
    /// </summary>
    public static int OwnedTopTabCount => default !;

    /// <summary>Highest native (non-owned) canvas sorting order strictly below the consent prompt.</summary>
    public static int NativeCanvasMaxBelowConsent()
    {
        return default !;
    }

    /// <summary>The Mods overlay canvas band, lowest first. See <c>ModsCanvasBand</c>.</summary>
    public static int BlockerSorting => default !;
    public static int BackdropSorting => default !;
    public static int PanelsSorting => default !;

    /// <summary>
    /// Drawability of a search-field hint Graphic. <c>mods_ui rects</c> uses this so
    /// <c>placeholderDrawable</c> is not the same as <c>renderedPlaceholder</c> being assigned.
    /// </summary>
    public static bool SearchHintIsDrawable(bool assigned, bool active, bool graphicEnabled, float alpha, float rectW, float rectH, int hintSiblingIndex, int fillSiblingIndex, int meshCount)
    {
        return default !;
    }

    public static bool SearchHintIsNotBehindFill(int hintSiblingIndex, int fillSiblingIndex)
    {
        return default !;
    }

    /// <summary>
    /// Drawability of the owned caret Graphic. Same recipe as the placeholder,
    /// plus focused. <c>caretDrawable</c> true means the bar is assigned, active,
    /// enabled, alpha ≥ the hint floor, a non-zero rect, in front of the fill,
    /// a non-zero mesh, and the field is focused.
    /// </summary>
    public static bool OwnedCaretIsDrawable(bool focused, bool assigned, bool active, bool graphicEnabled, float alpha, float rectW, float rectH, int siblingIndex, int fillSiblingIndex, int meshCount)
    {
        return default !;
    }

    /// <summary>
    /// Client-pixel / y-down: caret top ≥ field top and caret bottom ≤ field bottom.
    /// Drawable-only checks pass the UIC5 bar that hung off the field's bottom edge.
    /// </summary>
    public static bool OwnedCaretContainedVertically(float caretTop, float caretHeight, float fieldTop, float fieldHeight)
    {
        return default !;
    }

    /// <summary>
    /// Client-pixel / y-down: caret vertical center within
    /// <see cref = "UiOwnedCaret.LineCenterTolerancePx"/> of the text line center.
    /// </summary>
    public static bool OwnedCaretOnTextLine(float caretTop, float caretHeight, float lineCenter, float tolerance = UiOwnedCaret.LineCenterTolerancePx)
    {
        return default !;
    }

    /// <summary>Shown workspace ScrollRect: sidebar list when <paramref name = "sidebar"/>, else the detail pane.</summary>
    public static ScrollRect? ShownWorkspaceScroll(bool sidebar)
    {
        return default !;
    }

    /// <summary>Owned caret index, focus and blink phase for <c>mods_ui rects</c>.</summary>
    public static bool TryDescribeOwnedCaret(TMP_InputField field, out int caret, out bool focused, out bool blinkOn)
    {
        caret = default !;
        focused = default !;
        blinkOn = default !;
        return default !;
    }

    /// <summary>On-demand TMP snapshot for <c>mods_ui rects</c>. Not a per-frame walk.</summary>
    public static object? ReadGameObjectTmp(GameObject? go)
    {
        return default !;
    }

    /// <summary>
    /// On-demand loaded font-asset readback for <c>mods_ui status.fontAssets</c>
    /// (<c>args.fonts=true</c> only). Not a per-frame walk.
    /// </summary>
    public static object DescribeLoadedFontAssets()
    {
        return default !;
    }

    /// <summary>Dev <c>mods_ui</c> refusal when <see cref = "Select"/> / search / widgets run while closed.</summary>
    internal const string WorkspaceClosedMessage = "workspace closed";
    /// <summary>Logged once when a lifecycle edge closes an open workspace.</summary>
    internal const string WorkspaceClosedLogPrefix = "Mods workspace: closed reason=";
    internal const string WorkspaceTransitionPrefix = "Mods workspace: ";
    internal const string ReasonUserButton = "user-button";
    internal const string ReasonShortcut = "shortcut";
    internal const string ReasonNativeTab = "native-tab";
    internal const string ReasonModsUi = "mods_ui";
    internal const string ReasonInventoryRefresh = "inventory-refresh";
    internal const string ReasonUnknown = "unknown";
    internal static string ReasonLifecycle(string reason)
    {
        return default !;
    }

    internal static string ReasonShortcutFor(KeyChord chord)
    {
        return default !;
    }

    private static bool _lifecycleWatch;
    internal static int LifecycleCloseCount { get; private set; }

    public static ModMenuRegistration Register(object owner, string pluginId, string name, string description = "")
    {
        return default !;
    }

    /// <summary>
    /// The shortcut. At the title (or with no HUD) this opens or closes at once. In a world, when
    /// closed, it starts a routed open through the game's FullscreenMenu on the MODS tab
    /// (<see cref = "ModsShortcutRoute"/>): <see cref = "IsOpen"/> is still false straight after the call
    /// and turns true a few frames later (<see cref = "ShortcutOpenPending"/> meanwhile); a call while
    /// that open is pending cancels it. Use <see cref = "Open"/> or <see cref = "OpenStandalone"/> for an
    /// immediate open.
    /// </summary>
    public static void Toggle()
    {
    }

    /// <summary>
    /// Shortcut path. Pass <see cref = "ReasonShortcutFor"/> so the log names the key
    /// (<c>shortcut:F10</c>); a bare <see cref = "Toggle()"/> stays <c>shortcut</c>.
    /// </summary>
    internal static void Toggle(string reason)
    {
    }

    /// <summary>Resolved reason of the last <see cref = "Close"/>; the shortcut route reads it.</summary>
    internal static string LastCloseReason { get; private set; }

    /// <summary>Open the directory. Search filters on every change (<c>onValueChanged</c>).</summary>
    public static IUiPanel Open(string? reason = null, [CallerMemberName] string caller = "")
    {
        return default !;
    }

    /// <summary>
    /// The Mods tab's landing page (<see cref = "ModsLanding"/>): the subtitle with the local and server summaries, what
    /// Progenitor is, the 2×2 tiles (Your settings, Server settings, Preferences, Collect logs) with the Last bundle line
    /// re-read every second, and the footer.
    /// </summary>
    private static void BuildLanding(IUiPanel panel)
    {
    }

    /// <summary>A collect started from the landing's tile and not yet seen finished; the outcome shows until this time (ms).</summary>
    private static bool _landingCollectWaiting;
    private static long _landingCollectUntil;
    private static IUiCellRow? _landingNotesRow;
    private static string _landingNoteShown;
    private static long LandingNowMs()
    {
        return default !;
    }

    /// <summary>The Collect logs tile's second line now (<see cref = "ModsLanding.CollectNote"/>).</summary>
    private static string LandingCollectNote()
    {
        return default !;
    }

    private static void PaintLandingCollectNote()
    {
    }

    /// <summary>
    /// The landing's <b>Your settings</b>: Progenitor's page selected exactly as its left-list row selects it: the
    /// <b>Required by Progenitor</b> group opened, the row highlighted (the list is drawn for the selection), the row's
    /// own click path (<see cref = "OpenMod"/>), and the row scrolled into view.
    /// </summary>
    internal static void OpenProgenitorFromLanding()
    {
    }

    /// <summary>What the last <see cref = "RevealSidebarRow"/> found and measured (<c>mods_ui nav_state</c> <c>sidebarReveal</c>).</summary>
    private static Dictionary<string, object?>? _sidebarRevealed;
    /// <summary>Scroll the Mods list so <paramref name = "pluginId"/>'s row is in view (now, and again once laid out).</summary>
    private static void RevealSidebarRow(string pluginId)
    {
    }

    /// <summary>Bumped by every landing build: a pending re-read of an older page stops.</summary>
    private static int _landingGeneration;
    /// <summary>
    /// Re-read the Last bundle line into the Collect logs tile's note every second while <paramref name = "row"/> lives, on
    /// the info lines' scheduler (<see cref = "UiInfoHandle.Scheduler"/>: the main thread in game, a test's in tests).
    /// </summary>
    private static void StartLandingRefresh(IUiCellRow row)
    {
    }

    /// <summary>The landing page's rows, for <c>widget_read</c>: each row's key (<c>landing</c>) and what it holds.</summary>
    private static readonly List<(IUiHandle Handle, string Key, object? Value)> _landingExtras;
    private static void Landing(IUiHandle? handle, string key, object? value)
    {
    }

    private static Dictionary<string, object?>? DescribeLandingRow(IUiHandle handle)
    {
        return default !;
    }

    /// <summary>MENUKIT2 round D: the name a registered mod is listed under, else its id.</summary>
    internal static string ModDisplayName(string pluginId)
    {
        return default !;
    }

    // ---- HOSTS1 round 5: the Mods list kept between opens -----------------------------------------
    /// <summary>The Mods list pane last built, and what it was built from (<see cref = "SidebarSignature"/>).</summary>
    private static IUiPanel? _modsListPanel;
    private static string _modsListSignature;
    /// <summary>The Mods list pane parked by a close or a tab switch, with its row state.</summary>
    private static IUiPanel? _parkedList;
    private static string _parkedSignature;
    private static readonly List<(IUiHandle Button, string Id, string Name)> _parkedRows;
    private static readonly List<(IUiHandle Handle, string Key, Func<object?> Value)> _parkedExtras;
    private static IUiLabel? _parkedEmpty;
    /// <summary>How the last Mods list came about: <c>built</c>, <c>reused-hidden</c> or <c>reused-parked</c> (readback).</summary>
    internal static string LastSidebarSource { get; private set; }

    private static int _listGeneration;
    /// <summary>
    /// HOSTS1 round 6: something the Mods list draws changed (a plugin loaded, failed, unloaded or was
    /// switched, a mod registered or left, the install index or ledger moved). Cheap: one counter.
    /// </summary>
    internal static void BumpListGeneration(string why = "")
    {
    }

    /// <summary>Round 11: what last moved the list counter (named in the <c>list built</c> line).</summary>
    internal static string LastListBumpReason { get; private set; }

    private static string _indexStamp;
    /// <summary>
    /// Round 11 (live round 10: every open after a join logged <c>list built (list 1→2)</c>): the install index
    /// served from the cache, or fetched again, moved the list counter each time even when it carried the
    /// same listings. The counter now moves only when what the list reads from the index changed: the
    /// listings' keys, manifest ids, versions and package names (<see cref = "IndexContentStamp"/>).
    /// </summary>
    private static void NoteIndexContent(string why)
    {
    }

    /// <summary>A stamp of the listings the Mods list reads (count plus a hash of key, id, version, package).</summary>
    internal static string IndexContentStamp(IInstallCatalog? catalog)
    {
        return default !;
    }

    internal static string IndexContentStamp(IReadOnlyList<CatalogEntry> entries)
    {
        return default !;
    }

    internal static int ListGeneration => default !;

    /// <summary>
    /// Everything the Mods list draws from, as a cheap key (round 6: round 5 recomputed the whole list to
    /// decide, about 220 ms): the inventory's change counter (<see cref = "ModMenuInventory.Generation"/>),
    /// this menu's (<see cref = "BumpListGeneration"/>), the install ledger stamp, the search text, the
    /// filter, the group toggles and the row width. Equal keys draw the same list, so a kept list is
    /// shown again instead of rebuilt; any change rebuilds.
    /// </summary>
    internal static string SidebarSignature()
    {
        return default !;
    }

    /// <summary>
    /// Show the kept Mods list when it still draws what would be built now: the list hidden by Escape
    /// (still held) or the one parked by a close or a tab switch. False: build.
    /// </summary>
    private static bool TryReuseSidebar(string signature)
    {
        return default !;
    }

    /// <summary>
    /// Keep the Mods list (hidden, objects active) for the next open instead of disposing it; any other pane
    /// that held the sidebar slot (Configuration's) is disposed as before.
    /// </summary>
    private static void ParkSidebar(IUiPanel? panel)
    {
    }

    private static void ForgetParkedList()
    {
    }

    /// <summary>World leave, Core unload, consent block: the kept list goes with the rest.</summary>
    internal static void DisposeParkedList()
    {
    }

    private static bool _listPrewarmed;
    /// <summary>
    /// Build the Mods list once, hidden, the first time the game's menu is seen in a Core generation, so
    /// the first MODS click can show it instead of building it. Nothing is shown; if the list has changed
    /// by the click, the open builds as before.
    /// </summary>
    /// <summary>
    /// Round 10: follow the inventory from Core install on (NativeModsEntry.Install), not from the MODS tab's
    /// attach: round 9 subscribed only when the native route attached, which the join never reached, so no
    /// kept list was ever refreshed after a join.
    /// </summary>
    internal static void InstallListKeeper()
    {
    }

    internal static void PrewarmModsList()
    {
    }

    private static bool _generationWatched;
    private static bool _refreshQueued;
    /// <summary>Delay before a kept list is rebuilt after the inventory changed (the join settles first).</summary>
    internal const double ParkedRefreshDelaySeconds = 2.0;
    /// <summary>
    /// HOSTS1 round 9 (live: the first open after joining built the list, key <c>inv 0→2</c>, because the
    /// server context arrived after the prewarm): a change to what a kept list draws rebuilds it on a
    /// later frame while the workspace is closed, so the next open shows it.
    /// </summary>
    private static void OnInventoryGenerationChanged()
    {
    }

    /// <summary>
    /// Build (or rebuild) the kept Mods list, hidden, when the workspace is closed and the kept list does
    /// not draw what an open would build now; also when none is kept yet (a join before any open).
    /// </summary>
    internal static void RefreshParkedList()
    {
    }

    /// <summary>Game-free: whether an idle refresh may build (never while open or suspended), and why not.</summary>
    internal static bool MayRefreshParked(bool open, bool suspended, out string why)
    {
        why = default !;
        return default !;
    }

    private static void BuildParkedList(string what)
    {
    }

    /// <summary>Not disposed, and its Unity objects still exist (nothing swept them meanwhile).</summary>
    private static bool PanelAlive(IUiPanel panel)
    {
        return default !;
    }

    /// <summary>Whether a kept Mods list is parked (readback and tests).</summary>
    internal static bool SidebarParked => default !;

    // ---- round 7: one inventory snapshot and one ledger scan per list build -----------------------
    private static int _buildScope;
    private static ModMenuInventorySnapshot? _scopedSnapshot;
    private static IReadOnlyList<InstalledLedgerRow>? _scopedLedger;
    private static IReadOnlyDictionary<string, string>? _scopedReloadFiles;
    /// <summary>
    /// The inventory snapshot: inside a list build (<see cref = "_buildScope"/>) the first one is reused, so a
    /// build takes one snapshot (it walks the loaded plugins and reflects over reloaded assemblies) instead
    /// of one for the model, one for the catalog names and one for the ledger query.
    /// </summary>
    private static ModMenuInventorySnapshot InventorySnapshot()
    {
        return default !;
    }

    private static void EnterBuildScope()
    {
    }

    private static void LeaveBuildScope()
    {
    }

    private static IReadOnlyList<Handshake.ModRecord>? _scopedProvided;
    /// <summary>Round 9: the handshake's provided rows, copied once per list build instead of once per row.</summary>
    internal static IReadOnlyList<Handshake.ModRecord> ProvidedRecords()
    {
        return default !;
    }

    /// <summary>The last key the Mods list was built with, and what differed from the kept one.</summary>
    internal static string LastListKeyChange { get; private set; }

    private static void BuildSidebar()
    {
    }

    private static void BuildSidebarCore(string signature)
    {
    }

    /// <summary>
    /// MODS1/MODS2: one collapsible sidebar group — its caption row, and its rows when expanded.
    /// The rows are drawn in <see cref = "ModsSidebarModel.Rows"/> order, which is sidebar order.
    /// </summary>
    private static void BuildSidebarGroup(IUiPanel panel, IReadOnlyList<ModsSidebarRow> rows, ModProvenance provenance, string caption, bool expanded, Action toggle, float rowWidth, IReadOnlyDictionary<string, ModsListEntry> entries)
    {
    }

    public static IUiPanel OpenMod(string pluginId, string? reason = null, [CallerMemberName] string caller = "")
    {
        return default !;
    }

    /// <summary>
    /// MODSPAGE1: the rows between the head and the Settings section — the provenance block, the
    /// update offer, this plugin's custom pages and the last action sentence. The head already
    /// carries the version and the status, so the inventory's own <c>Location · Status</c> and
    /// <c>Version …</c> lines are not repeated.
    ///
    /// <para><b>MODSPOLISH1</b> (live on the client 2026-09-13): the provenance was three
    /// full-size body rows that mostly repeated the head — <c>Server requirement unknown</c>, the
    /// sidebar subtitle <c>1.0.19 · another tool</c> (the head's own meta version and the word the
    /// action button already implies) and the read-only sentence. The subtitle row is gone and the
    /// rest is <see cref = "ModPageCopy.ProvenanceBlock"/>: one muted block under the head, which is
    /// where <c>Matched by name</c> (LINK1) already sat.</para>
    /// </summary>
    /// <summary>MODPAGE2: the Details row cells of the update offer and the kept versions.</summary>
    internal const string CellOpenInInstall = "open";
    internal const string CellRestore = "restore";
    /// <summary>The Details row that opens the mod's own listing in Install Mods.</summary>
    internal const string RowPageInstallListing = "page-install-listing";
    internal const string ViewInInstallMods = "View in Install Mods";
    private static void BuildModPageNotes(IUiPanel panel, string pluginId, ModMenuRegistration? mod, ModsSidebarRow? sidebarRow, ModPageModel? model = null, ModPagePane? page = null)
    {
    }

    /// <summary>
    /// SETTINGS1: the sections a mod page draws inline — each <c>.Settings(title, …)</c> group, then
    /// the plugin's other config entries, keybinds and actions from the settings catalog. Replaces
    /// MODSPAGE1's group buttons and the "All settings and keybinds" pane (docs/mod-settings.md).
    /// </summary>
    internal static List<ModSettingsSection> BuildSettingsSections(string pluginId, ModMenuRegistration? mod)
    {
        return default !;
    }

    /// <summary>
    /// Three homes: the Server tab's sections — the groups of Progenitor's page registration that
    /// <see cref = "ProgenitorPage.ServerTabTitles"/> names, in that order, with no catalog rows (every one of them is placed).
    /// </summary>
    internal static List<ModSettingsSection> BuildServerTabSections()
    {
        return default !;
    }

    /// <summary>
    /// SETTINGS1 stage 2: is this mod's server part known to run on the joined server, read now from
    /// the inventory (the per-server pause and the server's handshake request) — the evidence the
    /// framework line reads. Unknown grays a needs-server-part row (docs/mod-settings.md).
    /// </summary>
    /// <summary>
    /// COUNTERPART-SAMPLES (live 2026-09-29: a page opened before the join kept "not confirmed
    /// running" until the mod was selected again). The joined server's handshake evidence changed — a
    /// request, the join's accepted result, or the join's end (<see cref = "Handshake.NotifyServerPartEvidence"/>).
    /// The open mod page rewrites its server-part cell and re-grays its needs-server-part rows in
    /// place; nothing is rebuilt. Returns whether a page was refreshed.
    /// </summary>
    internal static bool NoteServerPartChanged(string reason)
    {
        return default !;
    }

    /// <summary>Tests: stands in for the joined server's facts the settings scopes read (null: the live facts).</summary>
    internal static Func<string, SettingsScopeContext>? ScopeContextForTests;
    /// <summary>
    /// Settings scopes (step 4): what the mod page knows about the joined server — connected or not, the
    /// handshake (ok, waiting for it, or no Progenitor answer), this mod's server part, whether this player
    /// may edit server-wide settings (the server's remote-install status: admin list or adminauth; no
    /// status, as from an older Core, leaves it to the server), and the server's name and address.
    /// </summary>
    internal static SettingsScopeContext SettingsScopeContextFor(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// Settings scopes: the joined server's answer changed (handshake evidence, its remote-install status).
    /// An open mod page re-grays in place, or is rebuilt when a row's control changes (admin or not).
    /// </summary>
    internal static bool NoteSettingsScopeChanged(string reason)
    {
        return default !;
    }

    /// <summary>Tests: how many settings rebuilds kept the page's scroll position.</summary>
    internal static int ScrollKeepingRebuilds { get; private set; }

    /// <summary>
    /// Settings organization review (live 2026-10-05: after Apply on a Server rules field the page jumped to its top): a
    /// rebuild of the open page for the server's answer is not a navigation, so the content keeps its scroll position.
    /// <see cref = "OpenMod"/> builds the page after its own capture-and-restore ran, so the position is written again
    /// once the page is shown, and once more on the next frame after the layout settles.
    /// </summary>
    private static void RebuildModKeepingScroll(string id, string reason)
    {
    }

    private static ServerPartState ServerPartForSettings(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// SETTINGS1 stage 2: a settings page was registered (a plugin loaded). The directory refreshes
    /// so a mod that only has a page still lists settings; the open page is not rebuilt under the
    /// player.
    /// </summary>
    internal static void NotifySettingsPageChanged(string pluginId)
    {
    }

    /// <summary>
    /// SETTINGS1 stage 2: a settings page went (its plugin unloaded, on any reason). Its page held the
    /// plugin's predicates, actions and info functions, so an open page of that mod closes — as a
    /// departing <see cref = "ModMenuRegistration"/> does — and its dialogs close with it.
    /// </summary>
    internal static void NotifySettingsPageRemoved(string pluginId)
    {
    }

    /// <summary>
    /// The search field committed and the view has already filtered its rows in place. Only the
    /// text is remembered here, so a later rebuild of the same page keeps it. No rebuild: the
    /// commit fires on focus loss too, and a rebuild would destroy the control the player just
    /// clicked before the click lands.
    /// </summary>
    private static void OnModSettingsSearch(string pluginId, string text)
    {
    }

    /// <summary>
    /// <b>Reset all to defaults</b>: ask first, in the kit dialog, naming how many settings change.
    /// The dialog holds no rows: <b>Yes</b> re-reads them from the page's live view, and only when that
    /// view is still the one on show for the same mod (review finding 2). The dialog is closed with
    /// the page on every path that drops it (<see cref = "ReleaseModPage"/>) and on the mod's unload.
    /// </summary>
    private static void OnModSettingsResetAll(ModSettingsView view)
    {
    }

    /// <summary>The plugin whose Reset-all dialog is open, or empty.</summary>
    private static string _resetAllPlugin;
    /// <summary>
    /// Yes on the Reset-all dialog. Refused unless <paramref name = "view"/> is still the settings view of
    /// the page on show for its mod; the rows are the view's own, read now.
    /// </summary>
    internal static bool ConfirmResetAll(ModSettingsView view)
    {
        return default !;
    }

    /// <summary>Close the Reset-all dialog if it is the one open. Any other dialog is left alone.</summary>
    internal static void CloseResetAllDialog()
    {
    }

    /// <summary>
    /// SETTINGS1: the framework line's evidence. The version is the loaded plugin's own when the
    /// inventory observed one, else the installed file's; the sides come from the listing and then
    /// the plugin's network declaration; the server part is reported only for a two-sided mod, from
    /// the per-server pause and the server's handshake request.
    /// </summary>
    private static ModFrameworkLine BuildFrameworkLine(string pluginId, ModPageModel model, ModsSidebarRow? row, bool settingsPendingRestart = false, PluginIdentification? plain = null, bool plainKnown = false)
    {
        return default !;
    }

    /// <summary>
    /// The mod page band's two side cells, or null to draw the band without them. Live 2026-10-03: on a
    /// fresh Core generation HotDemo's band read <c>Client: Not installed · Server: Not installed</c>
    /// although it ran on both sides — the Install pane had no installed-state scan yet (only an Install
    /// tab build hands one in), so every half read absent for want of evidence. The page now takes the
    /// same cheap scan the Install tab takes (ledgers, files, inventory; no network) when the pane has
    /// none; when there is still none, the band omits the side cells rather than claim "Not installed".
    /// </summary>
    internal static Progenitor.Install.SideCellsDecision? PageSideCells(InstallModsPane pane, CatalogEntry entry, Func<InstalledStateQuery?> scan)
    {
        return default !;
    }

    /// <summary>Drop the mod page and release what its settings view holds (pending server requests).</summary>
    private static void ReleaseModPage()
    {
    }

    /// <summary>
    /// PINS2: an unloading plugin's mod page goes even when the workspace is closed or shows another tab: the page
    /// model, its settings view and the description column's page drawn last. Matched by plugin id.
    /// </summary>
    private static void ReleaseModPageFor(string pluginId)
    {
    }

    /// <summary>
    /// Draw <paramref name = "pluginId"/>'s custom page <paramref name = "pageId"/> now (the workspace's own navigation). It
    /// does not open the game's menu: in a world a closed workspace drawn this way leaves the player on the game's
    /// spellbook page. A mod opens its page with <see cref = "PluginMenu.OpenPage"/>.
    /// </summary>
    public static IUiPanel OpenPage(string pluginId, string pageId, string? reason = null, [CallerMemberName] string caller = "")
    {
        return default !;
    }

    private static void OpenSettings(ModMenuRegistration mod, ModSettingsGroup group, string? reason = null, [CallerMemberName] string caller = "")
    {
    }

    /// <summary>
    /// Overview / refresh: same <see cref = "Open"/> navigation (clear selection, overview pane)
    /// but the list must start at the top. <see cref = "Open"/> itself still preserves while
    /// already open — row selection shares that path through <see cref = "Begin"/>.
    /// Also clears the search field and its filter, so the sidebar returns to its default
    /// unfiltered state. The filter change is <see cref = "TryChangeSearch"/> (exactly once);
    /// <see cref = "Open"/> is the single rebuild, so the scroll reset and the empty field
    /// cannot fight a second sidebar pass.
    /// </summary>
    private static void OpenOverviewRefresh()
    {
    }

    private static IUiPanel Begin(string title, string? pluginId, string pageKind = "overview", string pageId = "")
    {
        return default !;
    }

    private static void EnsureModsTabForBegin()
    {
    }

    /// <summary>
    /// Switch owned tabs. Never calls <see cref = "Close()"/>. <see cref = "ModsTabSwitchResult.RequestedClose"/>
    /// stays false and WhileShown capture stays registered via the strip pane.
    /// </summary>
    internal static void SelectWorkspaceTab(ModsTab tab)
    {
    }

    private static void EnsureTabState()
    {
    }

    // ---- round 12: the tab strip kept between opens, like the list --------------------------------
    private static IUiPanel? _stripPanel;
    private static string _stripKey;
    private static bool _stripNative;
    private static IUiPanel? _parkedStrip;
    private static string _parkedStripKey;
    /// <summary>
    /// What the strip draws: the selected tab (its tone) and the captions. A kept strip is reused while this
    /// is unchanged and it was drawn from the native tab donor (a flat strip is rebuilt, since the native
    /// donor may be reachable now).
    /// </summary>
    internal static string StripKey(ModsTab selected, (string Caption, MenuRowTone Tone)[] rows)
    {
        return default !;
    }

    /// <summary>Whether a kept strip may be shown again (game-free rule).</summary>
    internal static bool MayReuseStrip(string keptKey, bool keptNative, string key)
    {
        return default !;
    }

    private static void BuildStrip()
    {
    }

    /// <summary>Round 12: build the tab strip hidden and keep it, when the workspace is closed and none is kept.</summary>
    internal static void PrebuildStrip()
    {
    }

    /// <summary>Keep the strip (hidden) for the next open instead of disposing it.</summary>
    private static void ParkStrip(IUiPanel? panel)
    {
    }

    private static void DisposeParkedStrip()
    {
    }

    /// <summary>
    /// Size the strip through the runtime panel (<see cref = "MenuPanelLayout.ForStrip"/>).
    /// <see cref = "Ui.ConfigureMenuPanel"/> is the two-pane path and would land
    /// this on a sidebar or detail card.
    /// </summary>
    private static void ConfigureStripPanel(IUiPanel panel)
    {
    }

    /// <summary>
    /// Resolve the native frame before the first pane layout. In game a miss
    /// keeps canvases unshown until <see cref = "TryPresentAfterNativeFrame"/>.
    /// </summary>
    private static void PrepareWorkspaceShow()
    {
    }

    private static bool MayPresentNow(string site)
    {
        return default !;
    }

    private static void ShowWorkspacePanel(IUiPanel panel)
    {
    }

    private static void FinishWorkspaceShow()
    {
    }

    internal static void TryPresentAfterNativeFrame()
    {
    }

    private static void ShowHeldWorkspacePanel(IUiPanel? panel)
    {
    }

    /// <summary>Round 11: which workspace pane a panel is, for the per-pane show spans.</summary>
    private static string PaneKindOf(IUiPanel panel)
    {
        return default !;
    }

    internal static void NoteWorkspaceShown()
    {
    }

    private static string CurrentFramePath()
    {
        return default !;
    }

    private static int ReadShowFrame()
    {
        return default !;
    }

    private static void RememberCurrentTab()
    {
    }

    private static void RestoreModsMemory()
    {
    }

    private static void RestoreInstallMemory()
    {
    }

    private static void RestoreConfigurationMemory()
    {
    }

    private static void RestoreServerMemory()
    {
    }

    /// <summary>
    /// LIST2: the Install tab is one list-view pane. There is no catalog sidebar any more;
    /// the search field, toolbar, chips, header, rows and drawer all live in the content pane.
    /// </summary>
     
    /// <summary>
    /// Run <paramref name = "action"/> on the next Core frame tick. A handler added while
    /// <see cref = "Plugin.Frame"/> is being raised first runs on the following tick, so a step that
    /// schedules the next one gets a frame each.
    /// </summary>
    private static void OnNextFrame(Action action)
    {
    }

    private static void BuildInstallPanes()
    {
    }

    /// <summary>
    /// Build (or rebuild) the Install list view: rows in sort order, the drawer under the
    /// opened row, the pending bar and the footer. A search edit never comes here (it
    /// refilters in place); a drawer toggle, a sort change and a flow phase change do.
    /// </summary>
    private static void BuildInstallDetail()
    {
    }

    /// <summary>
    /// How many two-line listing rows the content viewport shows at the current frame; the
    /// pane requests icons for that many rows plus its lookahead, never for the whole index.
    /// </summary>
    private static int InstallViewportRows()
    {
        return default !;
    }

    /// <summary>INSTALLSIDES1: the Install list viewport's height in px at the current frame (the drawer's 80% is of this).</summary>
    private static float InstallListViewport()
    {
        return default !;
    }

    /// <summary>The on-disk README/icon memory under <c>BepInEx/progenitor-cache/</c> (null in tests: memory only).</summary>
    private static ListingDiskCache? EnsureListingDiskCache()
    {
        return default !;
    }

    /// <summary>
    /// The per-process listing-icon cache: one fetch in flight through the catalog's
    /// transport, disk-backed, decoded by the client's sprite decoder on the main thread.
    /// Null in tests and on a catalog without a transport.
    /// </summary>
    private static IconCache? EnsureIconCache()
    {
        return default !;
    }

    /// <summary>
    /// <c>Configure in Mods ▸</c> (LIST2): switch the strip to the Mods tab with that plugin
    /// selected. The Mods page memory carries the selection through <see cref = "SelectWorkspaceTab"/>.
    /// </summary>
    internal static void OpenInstalledFromInstall(string pluginId)
    {
    }

    /// <summary>
    /// The installed plugin a listing's <b>Configure in Mods</b> opens when the listing names no plugin id the Mods list
    /// has (a package key). Of the rows these files tie to that package (<see cref = "SharePackageOf"/>: the ledger, or a
    /// package manifest beside the DLL) and the rows whose id the listing itself names (its manifest id or plugin
    /// identity), a row that is both wins: the package's own plugin. A package that installs several plugins otherwise
    /// opens the first tied row in Mods-list order, and a row only the listing names comes last. Null when none.
    /// </summary>
    internal static string? InstalledPluginOfPackage(ModsSidebarModel inventory, string packageKey)
    {
        return default !;
    }

    private static void RebuildConfigurationAfterAction()
    {
    }

    private static void RebuildInstallDetailAfterAction()
    {
    }

    private static void RefreshInstallDetailIfSelectionChanged()
    {
    }

    private static void BuildConfigurationPanes()
    {
    }

    /// <summary>
    /// F34 (live 2026-10-08): the server root every server-side read uses (ledger, pending, reload folder): the private game's
    /// own folder while this client hosts one (the route's folder, as installs write it), else the configured folder;
    /// none on a forced-remote route (REMOTETEST1). Before, the Install rows read the configured dedicated server while the
    /// route wrote to the private game.
    /// </summary>
    internal static string? ServerReadRoot(string? hostedBepInEx, string? configuredBepInEx, bool forcedRemote)
    {
        return default !;
    }

    /// <summary>
    /// Review M-e (2026-10-08): the private game's BepInEx root only while the route decision says the private game is the
    /// local route (<see cref = "Install.ServerRouteSelector.HostedApplies"/>, not forced remote); else null. The catalog's write
    /// root and every server-side read use this, so a stale hosting flag never routes reads or writes there.
    /// </summary>
    internal static string? HostedRouteBepInExRoot()
    {
        return default !;
    }

    /// <summary>
    /// LOCALDETECT1: the auto-detected local server's BepInEx root only while the route decision makes it this connection's
    /// local route (not forced remote) and the live-server fence passes for it; else null.
    /// </summary>
    internal static string? DetectedRouteBepInExRoot()
    {
        return default !;
    }

    /// <summary>
    /// LOCALDETECT1: the BepInEx root that replaces the configured one for this connection: the private game's
    /// (<see cref = "HostedRouteBepInExRoot"/>), else the auto-detected local server's (<see cref = "DetectedRouteBepInExRoot"/>),
    /// else null (the configured folder).
    /// </summary>
    internal static string? RouteOverrideBepInExRoot()
    {
        return default !;
    }

    /// <summary>REMOTETEST1 for the server-side reads (always false in the test build, which has no route decision).</summary>
    private static bool ForcedRemoteForReads => default !;

    /// <summary>INSTORD1: the validated local server's BepInEx root, or null when Configuration has none.</summary>
    private static string? ServerBepInExRootOrNull()
    {
        return default !;
    }

    /// <summary>INSTORD1: plugin ids the Mods-tab inventory sees on this client (the dependency lane's loaded set).</summary>
    private static IReadOnlyList<string> LoadedPluginGuidsOnClient()
    {
        return default !;
    }

    /// <summary>INSTORD1: does Progenitor's install ledger on the client root or the validated server root name this listing?</summary>
    private static bool IsLedgeredOnAnyRoot(CatalogEntry entry)
    {
        return default !;
    }

    private static InstallModsPane EnsureInstallPane()
    {
        return default !;
    }

    /// <summary>
    /// F20: the connected players' character names from the client world's <c>User</c> entities
    /// (the read the chat's <c>/w</c> completion makes), or null when there is no client world.
    /// This player is in the list: finding the local user would need a new generic instantiation.
    /// </summary>
    private static IReadOnlyList<string>? ConnectedPlayerNames()
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1 per-side: the connected server's handshake list for one listing — known when the
    /// client has the server's list for this join; the version of the matching plugin, or null.
    /// </summary>
    private static (bool Known, string? Version) ServerHandshakeVersionOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Mod compatibility C3: the connected server's own judgment of this client's version of a listing (its requirement
    /// row with the catalog's Version matching, per-mod rule and range, through <see cref = "ServerVersionCheck"/>). False
    /// when not connected, when the server does not check the mod, or when its required version is not
    /// <paramref name = "serverVersion"/>.
    /// </summary>
    private static bool ServerAcceptsVersion(CatalogEntry entry, string clientVersion, string serverVersion)
    {
        return default !;
    }

    /// <summary>REMOTEINST1: the remote channel changed; refresh the Install rows in place.</summary>
    internal static void NoteRemoteInstallChanged()
    {
    }

    private static long _routeAtTicks;
    /// <summary>
    /// REMOTEINST1: the route, decided at most once a second. The "is the connected server this
    /// folder's server" half reads the folder's ServerHostSettings.json and looks for its process —
    /// the same check Stop server makes — which is too heavy to repeat for every row of a build.
    /// </summary>
    internal static Progenitor.Install.ServerRoute CurrentServerRoute()
    {
        return default !;
    }

    private static IReadOnlyList<Progenitor.Install.LocalServerCandidate>? _foundServers;
    private static long _foundServersAt;
    /// <summary>
    /// INSTALLSIDES1: the picker's facts — the connected server (named as the confirmations name it),
    /// the configured folder and the dedicated-server folders the existing discovery finds on this PC
    /// (Steam libraries, the registry, a running server). The discovery reads disk and the registry,
    /// so its answer is kept for 30 seconds.
    /// </summary>
    private static Progenitor.Install.ServerPickerInputs CurrentPickerInputs()
    {
        return default !;
    }

    /// <summary>The name the connected server's signed catalog carries (empty when none arrived this join).</summary>
    private static string ConnectedCatalogName()
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES1: a dedicated-server folder picked on the Install tab becomes the configured one —
    /// validated exactly as Configuration's Apply validates it, written to <c>[Mods] DedicatedServerPath</c>,
    /// and the catalog rebuilt for that root. Returns the refusal, or null.
    /// </summary>
    private static string? ApplyPickedServerFolder(string path)
    {
        return default !;
    }

    private static string _connectedName;
    private static string _connectedNameKey;
    private static long _connectedNameAt;
    private static string _hostNameRoot;
    private static string _hostNameValue;
    private static long _hostNameAtTicks;
    /// <summary>
    /// CONFIRMTARGET1: the server a step touches, from the same facts the route is decided on. The
    /// local folder's name comes from its ServerHostSettings.json (re-read at most every two
    /// seconds); the connected server is named by Bootstrap's join record, because the remote
    /// channel carries no server name.
    /// </summary>
    internal static Progenitor.Install.ServerIdentity CurrentServerIdentity(bool remote)
    {
        return default !;
    }

    private static Progenitor.Install.ServerRouteDecision _decision;
    private static bool _forcedRemoteLogged;
    /// <summary>REMOTETEST1: the last decided route was forced remote, so the local folder is not this tab's to read or write.</summary>
    internal static bool ForcedRemoteNow => default !;

    private static string _decisionKey;
    private static LocalServerFolder? _routeFolder;
    private static string? _routeFolderPath;
    private static string _portRoot;
    private static int _portValue;
    private static long _portAtTicks;
    /// <summary>
    /// REMOTEINST1 live fix: the route reads its own validated folder off <c>[Mods]
    /// DedicatedServerPath</c>. It used to read the workspace's <c>_folder</c>, which the workspace
    /// drops on close — so with the Mods workspace closed (the bridge, a chat-driven check) the
    /// configured local server read as "none configured", the connected server as a remote one, and
    /// the route as remote/not-admin instead of local.
    /// </summary>
    internal static Progenitor.Install.ServerRouteDecision CurrentRouteDecision()
    {
        return default !;
    }

    private static string _verifiedKey;
    private static bool _verifiedValue;
    private static long _verifiedAt;
    /// <summary>
    /// LOCALROUTE1: is the connected server at a public <paramref name = "address"/> the configured folder's server? The loopback
    /// rejoin's own decision (<c>JoinLocalRoute.IsLocalServer</c> over <c>JoinFlowLive.LocalServerFacts</c>): the folder's
    /// server running on this PC under the connected server's name and operator key (its signed catalog). The folder's facts
    /// come from <c>LocalFolderFactsCache</c> (computed off the main thread; none yet reads as not verified), and the answer is
    /// kept 5 seconds per address, port and folder.
    /// </summary>
    private static bool VerifiedThisPcServer(string address, int port, string root)
    {
        return default !;
    }

    private static LocalServerFolder? RouteFolder(string configured)
    {
        return default !;
    }

    private static IInstallCatalog Catalog()
    {
        return default !;
    }

    private static void EnsureCatalog()
    {
    }

    /// <summary>
    /// LIST3 item 10: once per workspace open (not per tab switch), serve the on-disk index at
    /// once and refresh it — the first open of the session always fetches, a later one only
    /// when the index on show is older than <see cref = "InstallIndexRefresher.RefreshInterval"/>.
    /// Nothing runs while Thunderstore is off in Configuration, in tests, or without a refresher.
    /// </summary>
    private static void EnsureIndexForOpen()
    {
    }

    /// <summary>
    /// Round 12: serve the cached install index now, without fetching, when it was not served yet; the same
    /// serve an open does (<see cref = "EnsureIndexForOpen"/>), so the next open finds it served.
    /// </summary>
    private static void ServeCachedIndexNow()
    {
    }

    /// <summary>The automatic index refresher (null in tests). For readback and the ops layer.</summary>
    internal static InstallIndexRefresher? IndexRefresher => default !;

    /// <summary>JOINFLOW2: <c>[Mods] UseThunderstore</c> (the join screens' Thunderstore installs honor it too).</summary>
    internal static bool ThunderstoreEnabled
    {
        get
        {
            return default !;
        }
    }

    /// <summary>JOINFLOW2: <c>[Mods] ShowNsfwContent</c>: a package its author flagged NSFW installs only when it is on.</summary>
    internal static bool ShowNsfwContent
    {
        get
        {
            return default !;
        }
    }

    private static void EnsureBindings()
    {
    }

    /// <summary>Bind <c>[Mods]</c> once on the shared cfg (Core install / first workspace open).</summary>
    internal static void BindModsConfig(ConfigFile file)
    {
    }

    private static LocalServerFolder? _syncedServerFolder;
    private static string? _syncedServerPath;
    // Config may load after binding. Revalidate on a path or folder change, not every UI tick.
    private static void SyncConfiguredServerFolder()
    {
    }

    private static ConfigFile? TrySharedConfigFile()
    {
        return default !;
    }

    private static void QueueInstallIndexLoad()
    {
    }

    /// <summary>TSTRAFFIC1: <paramref name = "force"/> is the pane's Retry: it goes out during a failure backoff.</summary>
    private static void QueueInstallIndexLoad(bool force)
    {
    }

    private static CatalogLoadResult CompletedIndexResult(Task<CatalogLoadResult> task)
    {
        return default !;
    }

    private static CatalogLoadResult CompletedIndexValue(Task<CatalogLoadResult> completed)
    {
        return default !;
    }

    private static void CompleteInstallIndexLoad(InstallModsPane pane, CatalogLoadResult result)
    {
    }

    private static void QueueListingDocuments()
    {
    }

    private static ListingDocumentSet CompletedListingDocuments(Task<ListingDocumentSet> task)
    {
        return default !;
    }

    private static void CompleteListingDocuments(InstallModsPane pane, ListingDocumentSet result)
    {
    }

    private static void ArmInstallFrame()
    {
    }

    private static void DisarmInstallFrame()
    {
    }

    private static void TickInstallPane()
    {
    }

    private static void ReleaseTabWorkspace()
    {
    }

    private sealed class EmptyInstallCatalog : IInstallCatalog
    {
        public InstallProgress Status => default !;

        public Task<CatalogLoadResult> LoadIndexAsync(CancellationToken cancellationToken)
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

        public Task<InspectCallResult> DownloadAndInspectAsync(string key, CancellationToken cancellationToken)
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

        public Task<ListingDocumentSet> LoadListingDocumentsAsync(string key, CancellationToken cancellationToken)
        {
            return default !;
        }
    }

    private static void ReleaseWorkspaceChrome()
    {
    }

    /// <summary>Round 6: a close or an Escape keeps the backdrop (hidden) for the next open.</summary>
    private static void ParkWorkspaceChrome()
    {
    }

    private static void ClosePanel()
    {
    }

    private static void CloseContent()
    {
    }

    public static void Close(string? reason = null, [CallerMemberName] string caller = "")
    {
    }

    /// <summary>
    /// Owned close for <see cref = "Handshake.ServerContextCleared"/>: panes disposed, WhileShown
    /// capture released. Logs once while the workspace was open. NativeModsEntry drops the
    /// curtain and HUD observers on the same notification.
    /// </summary>
    internal static bool CloseForLifecycle(string reason)
    {
        return default !;
    }

    internal static void InstallLifecycleWatch()
    {
    }

    internal static void UninstallLifecycleWatch()
    {
    }

    internal static void Remove(ModMenuRegistration mod)
    {
    }

    internal static void RemoveAll(object owner)
    {
    }

    internal static void Uninstall()
    {
    }

    /// <summary>
    /// Player path for <c>mods_ui open site=top-tab</c>: request native FullscreenMenu so the
    /// owned Mods button can attach. Same call NativeModsEntry already uses when Mods is open
    /// with HUD None.
    /// </summary>
    public static bool TryRequestFullscreenMenu()
    {
        return default !;
    }

    /// <summary>
    /// GAMEMENU1: dismiss the game's full-screen menu back to gameplay — <c>HUDMenuManager.GoToMenu(None)</c>,
    /// the call the workspace's own Escape handling makes (<see cref = "NotifyHiddenByEscape"/>). False when
    /// the menu is not current or there is no client world.
    /// </summary>
    public static bool TryDismissFullscreenMenu()
    {
        return default !;
    }

    /// <summary>
    /// GAMEMENU1: the Mods shortcut's own toggle (<see cref = "Toggle(string)"/>) with a caller's reason, so a
    /// bridge-driven open takes the exact F10 route (raise the menu, open on MODS, settle) and logs who asked.
    /// </summary>
    public static void ToggleFrom(string reason)
    {
    }

    /// <summary>Current HUD menu type for a failed top-tab open. No scene walk.</summary>
    public static string DescribeHudMenuType()
    {
        return default !;
    }

    /// <summary>
    /// <c>mods_ui</c> route probe (job NATIVE3): true while an owned eighth outer tab is
    /// registered with the game's <c>FullscreenMenuMapper</c>. Always false in the test build.
    /// </summary>
    public static bool RouteIsNative => default !;
    /// <summary>
    /// TABS2: a shortcut open in a world is waiting for the FullscreenMenu and the MODS tab
    /// (<see cref = "ModsShortcutRoute"/>). Public for the Dev <c>mods_ui open site=shortcut</c> readback.
    /// </summary>
    public static bool ShortcutOpenPending => default !;

    /// <summary>
    /// TABS2: open the workspace as the standalone window, never through the FullscreenMenu (the
    /// shortcut's fallback window). Cancels a routed open; in a world the menu is not raised under it.
    /// Public for <c>mods_ui open site=standalone</c>.
    /// </summary>
    public static void OpenStandalone(string? reason = null)
    {
    }

    /// <summary>
    /// Native-route open for <c>mods_ui open site=top-tab</c> (job NATIVE3 §2): the same path a
    /// click on the owned tab runs — typed <c>SetState(7)</c> through the registration with
    /// readback, then the stored workspace open. <paramref name = "steps"/> names the steps that
    /// ran (<c>SelectOwned+OpenWorkspace</c>); false with <paramref name = "why"/> when the route
    /// is not native, the workspace is already open or suspended, or the select refused.
    /// </summary>
    public static bool TryOpenNativeRoute(out string why, out string steps)
    {
        why = default !;
        steps = default !;
        return default !;
    }

    /// <summary>
    /// Native-route close for <c>mods_ui close</c> (job NATIVE3 §2): the owned <see cref = "Close"/>,
    /// then the typed return transition to the saved native page while the mapper still selects
    /// the owned one (<c>CloseWorkspace+ReturnSelection</c>). False only when the route is not native.
    /// </summary>
    public static bool TryCloseNativeRoute(out string why, out string steps)
    {
        why = default !;
        steps = default !;
        return default !;
    }

    /// <summary>
    /// How many times the full workspace status was built (<see cref = "DescribeWorkspace"/>). The light bridge
    /// reads must not move it (bridge-cost rule, docs/bridge-ops-ui.md).
    /// </summary>
    internal static int StatusBuilds { get; private set; }

    /// <summary>
    /// Workspace facts the Dev <c>mods_ui</c> op reads. No Unity. Never throws: a failed
    /// inventory or handle walk returns empty collections rather than failing the op.
    /// </summary>
    public static object DescribeWorkspace()
    {
        return default !;
    }

    private static object DescribeWorkspaceCore()
    {
        return default !;
    }

    /// <summary>
    /// The footer the workspace's main pane draws, as the pane holds it — so the readback is what was
    /// asked of the runtime, not a second computation of it. Empty when no main pane is held.
    /// </summary>
    internal static string WorkspaceFooterText()
    {
        return default !;
    }

    /// <summary>Same live-filter path as the sidebar Search field (<c>onValueChanged</c>).</summary>
    public static void ApplySearch(string? text)
    {
    }

    /// <summary>
    /// The search, and what it did: which tab it filtered and, on the Install tab, the counts after
    /// it — so a bridge search that seems to do nothing says why.
    /// </summary>
    public static Dictionary<string, object?> ApplySearchReport(string? text)
    {
        return default !;
    }

    /// <summary>
    /// Rebuild the list after catalog changes (fixture rows, a plugin load). No-op while
    /// closed or suspended. Does not change the selected plugin or page. An explicit call
    /// rebuilds now and cancels a queued per-fixture refresh.
    /// </summary>
    public static void RefreshDirectory()
    {
    }

    /// <summary>
    /// One sidebar rebuild on the next frame, shared by every <see cref = "Remove"/> in the
    /// same tick. Per-fixture <see cref = "RefreshDirectory"/> was rows × whole-scene font
    /// lookup on the Unity main thread.
    /// </summary>
    private static void QueueDirectoryRefresh()
    {
    }

    private static void FlushDirectoryRefresh()
    {
    }

    private static void CancelDirectoryRefresh()
    {
    }

    /// <summary>
    /// Case-insensitive match on display name or id. Empty / whitespace matches every row.
    /// Pure string work: the gameplay block is <see cref = "UiCaptureMode.WhileShown"/> on both
    /// panes (Core input context order 599) plus <c>TextFieldFocused</c> while the TMP field
    /// has EventSystem selection.
    /// </summary>
    internal static bool MatchesSearch(string? id, string? name, string? search)
    {
        return default !;
    }

    private static void OnSearchFieldChanged(string value)
    {
    }

    /// <summary>
    /// Update the filter string. Returns true when it actually changed. Does not
    /// rebuild: Overview / refresh needs the change counted without a second
    /// sidebar pass that would fight the scroll reset.
    /// </summary>
    private static bool TryChangeSearch(string? text)
    {
        return default !;
    }

    private static void CommitSearch(string? text, bool rebuildNow, string reason)
    {
    }

    /// <summary>
    /// Show or hide already-built catalog rows. Must not rebuild the sidebar:
    /// the search field stays focused and its handle identity is unchanged.
    /// </summary>
    private static void RefilterCatalogRows()
    {
    }

    private static void QueueSearchRebuild()
    {
    }

    private static void FlushSearchRebuild()
    {
    }

    private static void CancelSearchRebuild()
    {
    }

    private static string CurrentSearch()
    {
        return default !;
    }

    private static void SyncSearchFromLiveField()
    {
    }

    private static void RestoreSearchFocus()
    {
    }

    private static TMP_InputField? FindSearchInputField()
    {
        return default !;
    }

    private static float SidebarRowWidth()
    {
        return default !;
    }

    private static object DescribePaneScroll(bool sidebar, int visibleRows)
    {
        return default !;
    }

    private static int CountVisibleCatalogRows(int matching)
    {
        return default !;
    }

    private static int CountLiveVisibleRows(ScrollRect list)
    {
        return default !;
    }

    /// <summary>
    /// Select a plugin page the way the sidebar / overview buttons do.
    /// <paramref name = "page"/> is <c>overview</c>, <c>settings</c>, or <c>custom</c>.
    /// </summary>
    public static object Select(string? plugin, string page, string? group)
    {
        return default !;
    }

    /// <summary>
    /// Switch the owned workspace tab. <paramref name = "tab"/> is <c>mods</c>, <c>install</c>, <c>server</c>,
    /// <c>keybinds</c>, or <c>preferences</c> (<c>configuration</c> stays an alias). Keeps the workspace open and
    /// <see cref = "UiCaptureMode.WhileShown"/> capture. Never calls <see cref = "Close()"/>.
    /// </summary>
    public static object SelectTab(string? tab)
    {
        return default !;
    }

    /// <summary>Canonical status name for <c>mods_ui</c> parse, or false when it is not a tab.</summary>
    public static bool TryParseWorkspaceTab(string? name, out string statusName)
    {
        statusName = default !;
        return default !;
    }

    /// <summary>
    /// Owned close/back: custom or menu-hosted settings go back to the mod overview;
    /// otherwise the workspace closes. Matches the "Back to …" / "Close Mods" buttons.
    /// </summary>
    public static string CloseOrBack()
    {
        return default !;
    }

    /// <summary>
    /// DIALOGS3 <c>mods_ui dialog_choose</c>: answer the open dialog (a button's caption, <c>yes</c>, <c>no</c>,
    /// <c>cancel</c> or an index) by clicking its button. Works with the workspace closed.
    /// </summary>
    public static object ChooseDialog(string? choice)
    {
        return default !;
    }

    /// <summary>
    /// WIPECONFIRM1 <c>mods_ui dialog_type {text}</c>: type into the open prompt's field as the player's typing would (a typed
    /// confirmation unlocks its main button when the word matches). The field draws the text, as typing would. Returns the
    /// dialog readback.
    /// </summary>
    public static object TypeDialog(string? text)
    {
        return default !;
    }

    /// <summary>
    /// DROPDOWN1 <c>mods_ui dropdown_choose {label, value}</c>: open the visible dropdown named <paramref name = "label"/>
    /// (its row caption) the way a click does, and pick <paramref name = "value"/> (an option's value or caption) from its
    /// list. One write when the pick differs; picking the current value only closes the list. Returns
    /// <c>{label, value, written, dropdown}</c>.
    /// </summary>
    public static object ChooseDropdown(string? pane, string? label, string? value)
    {
        return default !;
    }

    /// <summary>
    /// RADIO1: <c>mods_ui radio_choose {label, value, pane?}</c>: choose one line of a visible radio list, as a click on
    /// that line does (one write when it differs; never a toggle). <paramref name = "label"/> is the row's caption;
    /// <paramref name = "value"/> an option's value or label.
    /// </summary>
    public static object ChooseRadio(string? pane, string? label, string? value)
    {
        return default !;
    }

    /// <summary>
    /// OPTIONHOVER1 <c>mods_ui hover {label, option, pane?}</c>: put the pointer over option <paramref name = "option"/> (its
    /// value or label) of the visible dropdown or radio list whose row caption is <paramref name = "label"/>, through the same
    /// state the pointer slots set. A closed dropdown's list opens first, as a click opens it (no write). With
    /// <paramref name = "leave"/> the pointer leaves the options instead (the list stays as it is). Returns <c>{label, kind,
    /// hovered, option {index, value, label, description}, open, details}</c>; <c>details</c> is the details pane now
    /// (<see cref = "DetailsPane"/>).
    /// </summary>
    public static object HoverOption(string? pane, string? label, string? option, bool leave)
    {
        return default !;
    }

    /// <summary>
    /// C5 <c>mods_ui hover {label, cell, pane?}</c>: put the pointer on hover cell <paramref name = "cell"/> of the visible cell
    /// row <paramref name = "label"/> (its key, such as <c>mod:&lt;id&gt;</c> for a Mods list entry), or take it off with
    /// <paramref name = "leave"/>, through the cell's own pointer slot (the path its trigger takes). Returns
    /// <c>{label, cell, entered, column {heading, body}}</c>; <c>column</c> is the open mod page's description column, or
    /// null when no mod page is drawn.
    /// </summary>
    public static object HoverCell(string? label, string? cell, bool leave)
    {
        return default !;
    }

    /// <summary>An option's index by value, else by label (case-insensitive); -1 when none.</summary>
    internal static int OptionIndex(IReadOnlyList<UiChoiceOption> options, string? valueOrLabel)
    {
        return default !;
    }

    /// <summary>
    /// OPTIONHOVER1: the details pane (the settings page's description column) of the page on screen now — the raw settings
    /// page, else the Preferences, Server or mod page — as <see cref = "ModSettingsDescription.Readback"/> (<c>row, source,
    /// heading, body, notes, tone, option, optionLabel, optionDescription, text</c>), or null when no settings page is drawn.
    /// <c>mods_ui widget_read</c> reports it as <c>details</c>.
    /// </summary>
    public static Dictionary<string, object?>? DetailsPane()
    {
        return default !;
    }

    private static string RadioCaption(UiOptionsHandle radio)
    {
        return default !;
    }

    private static string DropdownCaption(UiChoiceHandle choice)
    {
        return default !;
    }

    public static object[] ReadVisibleWidgets(string? pane)
    {
        return default !;
    }

    /// <summary>
    /// Invoke the widget's UiSlotTable handler exactly once (the same target the Bootstrap
    /// trampoline uses). Optional <paramref name = "value"/> is written onto toggles, sliders
    /// and inputs before the dispatch so the handler sees the new value.
    /// </summary>
    public static object ClickVisibleWidget(string? pane, string? label, int? index, string? value)
    {
        return default !;
    }

    private static string CurrentPageKind()
    {
        return default !;
    }

    private static object DescribeServerListField(ModMenuInventory.ServerListStatus list)
    {
        return default !;
    }

    private static int WorkspacePaneCount()
    {
        return default !;
    }

    private static List<KeyValuePair<string, string>> CatalogEntries()
    {
        return default !;
    }

    internal static (string Caption, MenuRowTone Tone)[] StripRows()
    {
        return default !;
    }

    internal static bool StripIsShown => default !;

    /// <summary>
    /// Tab-strip buttons for <c>mods_ui rects</c>: caption, selected, and
    /// canvas-space geometry from <see cref = "MenuPanelLayout.ForStrip"/>. Empty
    /// when the workspace is closed.
    /// </summary>
    internal static object[] DescribeStripRows(bool visible)
    {
        return default !;
    }

    /// <summary>
    /// The live objects of the listing-page pinned header for <c>mods_ui rects</c>:
    /// <c>band</c> (the non-scrolling header rect), <c>viewport</c> (the body
    /// ScrollRect viewport), <c>title</c>, <c>action</c> (primary button),
    /// <c>remove</c> (secondary, when shown) and <c>reason</c>. Dev measures them
    /// through the same screen-projection every other rect uses. Empty when the
    /// Install tab is not showing a listing; a key may map to null when that
    /// object was not built. Public because Dev has no InternalsVisibleTo.
    /// </summary>
    public static Dictionary<string, GameObject?> ListingHeaderObjects()
    {
        return default !;
    }

    private static GameObject? HandleGameObject(IUiHandle? handle)
    {
        return default !;
    }

    /// <summary>
    /// Listing-page pinned header and body viewport in canvas space: the
    /// game-free geometry oracle the layout tests compare against. <c>mods_ui
    /// rects</c> measures the live objects (<see cref = "ListingHeaderObjects"/>)
    /// instead, because canvas-space numbers are not client pixels (gen 39
    /// reported <c>x=-456</c>). Empty when the Install tab is not showing a listing.
    /// </summary>
    public static object[] DescribeListingHeaderRects()
    {
        return default !;
    }

    /// <summary>
    /// HOT3 defect 3: the Install pane reports a <c>hotLoaded</c> / <c>hotUnloaded</c> change. The
    /// inventory snapshot is marked owed and, when the Mods tab is the one on show, its sidebar is
    /// rebuilt at once — that rebuild is the retake (<see cref = "ModMenuInventory.Snapshot"/>). The
    /// Install tab retakes through its own <see cref = "BuildInstallDetail"/>, which the pane requests.
    /// </summary>
    internal static void NoteInventoryChanged(string reason)
    {
    }

    /// <summary>
    /// INSTALLUX2 item 4: a Mods-sidebar rebuild the workspace still owes, set by a completed hot
    /// load (<see cref = "NoteInventoryChanged"/>) or by a moved install ledger, and paid by the next
    /// Mods-tab select.
    /// </summary>
    private static bool _modsSidebarRefreshOwed;
    /// <summary>The install ledger fingerprint the last Mods build was drawn from.</summary>
    private static string _modsLedgerStamp;
    /// <summary>
    /// INSTALLUX2 item 4 test seam: the install ledger fingerprint. Production reads the write time
    /// and length of <c>progenitor-install.json</c> under each of the catalog service's two roots —
    /// the same cheap stamp POLISH1's <c>InstallCatalogService.ReconcileChangedLedgers</c> compares,
    /// read rather than consumed, because that call clears its own stamps and the Install tab's
    /// <c>RecheckLedgers</c> would otherwise have eaten the change before the Mods tab asked.
    /// </summary>
    internal static Func<string>? InstallLedgerStampProbe { get; set; }

    private static string CurrentInstallLedgerStamp()
    {
        return default !;
    }

    private static string LedgerStampOf(string? bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX2 item 4: pay a rebuild the Mods sidebar owes, on Mods-tab select. Two triggers: a
    /// hot load that completed while another tab was selected, and an install ledger whose stamp
    /// moved since the last Mods build (a pending install or an uninstall marker written on the
    /// Install tab). Either way the list and the page are redrawn from a fresh snapshot without the
    /// workspace being closed and reopened.
    /// </summary>
    private static void RefreshModsAfterInstallChange()
    {
    }

    private static InstalledStateQuery CurrentInstalledQuery()
    {
        return default !;
    }

    // ---- MODS1: provenance-labeled Mods sidebar ------------------------------------------
    /// <summary>The install-ledger rows of both roots, INSTORD2. Never throws: provenance is evidence, not a gate.</summary>
    private static IReadOnlyList<InstalledLedgerRow> CurrentLedger()
    {
        return default !;
    }

    /// <summary>
    /// MODS1/MODS2: the decided Mods sidebar — provenance per row, the player's mods first, then
    /// the server-only group, then the required group.
    /// </summary>
    private static ModsSidebarModel CurrentSidebarModel(bool applySearch = true)
    {
        return default !;
    }

    /// <summary>
    /// FWALLOW1 seam: the folder Bootstrap's reloader loads from. Production asks
    /// <c>Reload.PluginReloader.Folder</c>; tests point it at a temporary directory.
    /// </summary>
    internal static Func<string>? ReloadFolderProbe { get; set; }
    /// <summary>FWALLOW1 seam: a DLL's plugin GUIDs. Production reads its metadata (<see cref = "ReloadFolderPlugins.ReadGuids"/>).</summary>
    internal static Func<string, IReadOnlyList<string>>? ReloadGuidsProbe { get; set; }

    /// <summary>FWALLOW1: <c>BepInEx/progenitor-reload</c>, or empty when it cannot be named.</summary>
    internal static string ReloadFolder()
    {
        return default !;
    }

    /// <summary>
    /// FWALLOW1: plugin id → the DLL in the reload folder that declares it, read once per list build.
    /// Never throws: provenance is evidence, not a gate.
    /// </summary>
    private static IReadOnlyDictionary<string, string> CurrentReloadFiles()
    {
        return default !;
    }

    /// <summary>
    /// MODS2: the loader's version for its <c>Required</c> row. Read from the chainloader's own
    /// assembly version (<c>BepInEx.Unity.IL2CPP.IL2CPPChainloader</c>) — <c>BepInEx.Paths</c>
    /// carries folders, not a version. Empty when it cannot be read; the row then says
    /// <c>Version unknown</c>.
    /// </summary>
    private static string LoaderVersion()
    {
        return default !;
    }

    /// <summary>MODS1: expand or collapse the <c>On this server (N)</c> group.</summary>
    private static void OnServerGroupToggle()
    {
    }

    /// <summary>MODS2: expand or collapse the last group, <c>Required (N)</c>.</summary>
    private static void OnRequiredGroupToggle()
    {
    }

    /// <summary>MODS1: the Install-tab listing that carries a loaded plugin id, and the version it lists.</summary>
    internal readonly struct ModsInstallLink
    {
        internal ModsInstallLink(string key, string version)
        {
        }

        internal string Key { get; }
        internal string Version { get; }
        internal bool Resolved => default !;
    }

    /// <summary>
    /// MODS1 seam: plugin id → the Install-tab listing that carries it. Production resolves it from
    /// the loaded index and the inspected-identity cache; null means the index does not name it.
    /// </summary>
    internal static Func<string, ModsInstallLink?>? InstallLinkProbe { get; set; }
    /// <summary>
    /// MODS1 seam: plugin id → the removal result. Production uses the same ledger-scoped remover
    /// the Install tab uses (<see cref = "InstallModsPane.OnRemoveClick"/> /
    /// <c>InstallCatalogService.RemovePackage</c>), and falls back to
    /// <see cref = "ServerInstall.RemovePackage"/> on the roots this plugin's own ledger rows name.
    /// </summary>
    internal static Func<string, ServerInstallResult>? InstalledRemover { get; set; }
    /// <summary>MODS1: the last sentence a Mods-page Remove or Update produced. Cleared on navigation.</summary>
    internal static string ModsActionNote => default !;

    internal const string UpdateAvailablePrefix = "Update available: ";
    internal const string OpenInInstallCaption = "Show in Install mods";
    internal const string NoListingNote = "No Install listing names this mod, so nothing was removed.";
    private static ModsInstallLink? ResolveInstallLink(string pluginId)
    {
        return default !;
    }

    private static Dictionary<string, ModsInstallLink>? _installLinks;
    private static object? _installLinksCatalog;
    private static int _installLinksGeneration;
    /// <summary>
    /// Plugin id to its listing (by manifest id first, then the resting identity's plugin GUID), in index
    /// order, so the first listing that matches wins as before. Rebuilt when the catalog or the list
    /// generation (bumped when the index is served or fetched) changes.
    /// </summary>
    private static Dictionary<string, ModsInstallLink> InstallLinkMap(IInstallCatalog catalog)
    {
        return default !;
    }

    // ---- MODSPAGE1: the mod page ----------------------------------------------------------
    /// <summary>
    /// MODSPAGE1: the pending-uninstall state and the three actions that need it. Job INSTALL2 owns
    /// the ledger flag and assigns this; null keeps today's behavior (see
    /// <see cref = "IModUninstallSeam"/>).
    /// </summary>
    internal static IModUninstallSeam? UninstallSeam { get; set; }
    /// <summary>
    /// The plugin names the reloader reports loaded right now, the same seam the Install pane reads
    /// (<c>Reload.PluginReloader.LoadedPluginNames</c>). A hot-loaded copy's Uninstall unloads it
    /// now instead of owing a restart, so the prompt says so. Never throws; a failure is empty.
    /// </summary>
    internal static Func<IReadOnlyList<string>>? ReloaderNamesProbe { get; set; }

    /// <summary>
    /// LINK1 readback key, merged onto the mod page's title row:
    /// <c>page-listing {matched: source|identity|id|name|none, key, rating}</c>.
    /// </summary>
    internal const string RowPageListing = "page-listing";
    /// <summary>The last store page a Like-section link asked to open. Readback and tests.</summary>
    internal static string? LastStoreUrl { get; private set; }

    /// <summary>The mod page built last, or null while the overview or another tab is on show.</summary>
    /// <summary>
    /// INSTALLUX2 item 1: hand the mod page the panel source its prompt dialog is built from. The
    /// pane never names the runtime, so a game-free test substitutes a fake panel here instead.
    /// Set once, not per build: a factory a test installed must survive the next OpenMod.
    /// </summary>
    private static void EnsureModPageDialogFactory()
    {
    }

    internal static ModPagePane? ModPage => default !;
    /// <summary>The y/n prompt the mod page has open.</summary>
    internal static ModPromptKind ModPrompt => default !;

    /// <summary>
    /// MODSPAGE1 resolution order for an installed plugin's listing:
    /// <list type="number">
    /// <item>the install-ledger row's own source (<c>package:&lt;Owner-Name&gt;@&lt;version&gt;</c>),
    /// which is what Progenitor wrote when it installed the mod;</item>
    /// <item>with <paramref name = "deep"/>, <see cref = "ResolveInstallLink"/> — the index's own
    /// <c>progenitor.json</c> id, then the inspected-identity cache's plugin GUID;</item>
    /// <item>with <paramref name = "deep"/>, a listing whose plugin file name would be
    /// <c>&lt;pluginId&gt;.dll</c>, or whose package name is the plugin id.</item>
    /// <item>LINK1: with <paramref name = "deep"/>, <see cref = "PluginListingMatcher"/> — the loaded
    /// plugin's own display name (or assembly file stem) spelling the package name. This is the step
    /// that gives a mod another tool installed its description, README, store link and like count.</item>
    /// </list>
    /// The sidebar resolves shallow (step 1 only): step 2 reads the identity cache from disk per
    /// entry, which is a page cost, not a per-row one.
    /// </summary>
    private static CatalogEntry? ResolveListingEntry(string pluginId, ModsSidebarRow? row, bool deep)
    {
        return default !;
    }

    /// <summary>
    /// ABOUTSRC1: the resolved listing only when <see cref = "InstalledListingCheck"/> ties it to these files
    /// (the ledger row's package and version, or a package manifest beside the DLL). Every caller that shows
    /// a listing's facts for an installed mod goes through this; the unverified listing is not shown.
    /// </summary>
    private static CatalogEntry? VerifiedListingEntry(string pluginId, ModsSidebarRow? row, bool deep)
    {
        return default !;
    }

    /// <summary>
    /// ABOUTSRC1: this side's ledger rows first (<see cref = "InstalledListingCheck.LedgerOfThisSide"/>: a server-root
    /// row is the local server's file and never verifies the copy this client loaded); the manifest beside the DLL
    /// is read only when the ledger does not name the package.
    /// </summary>
    private static ListingCheck VerifyListing(CatalogEntry? entry, ModsSidebarRow? row, string pluginFile)
    {
        return default !;
    }

    /// <summary>
    /// ABOUTSRC1 seam: the DLL a plugin was loaded from, by plugin id. Null (production) reads the
    /// reload-folder file, the ledger's client file, the loaded assembly's location and the chainloader.
    /// </summary>
    internal static Func<string, string?>? PluginFileProbe { get; set; }

    /// <summary>ABOUTSRC1: the plugin's DLL on this machine, or empty when it is not known.</summary>
    private static string PluginFileOf(string pluginId, ModsSidebarRow? row)
    {
        return default !;
    }

    /// <summary>
    /// ABOUTSRC1: what the plugin says about itself: the embedded README and <c>[ModAbout]</c> its load
    /// recorded (or, for a plugin Progenitor did not load, its chainloader instance's), the text beside its
    /// DLL, and the description it registered with <c>ctx.Menu</c>, else its assembly description.
    /// </summary>
    private static PluginAboutFacts PluginAboutOf(string pluginId, ModMenuRegistration? mod, string pluginFile)
    {
        return default !;
    }

    /// <summary>
    /// LINK1: the same resolution, with the rule that found it. The rule matters because the weakest
    /// one — a name — may show a listing and must never remove a file or resolve a dependency.
    /// </summary>
    private readonly struct ListingResolution
    {
        internal ListingResolution(CatalogEntry? entry, ListingMatchKind kind)
        {
        }

        internal CatalogEntry? Entry { get; }
        internal ListingMatchKind Kind { get; }
        /// <summary>Shown, never acted on.</summary>
        internal bool NameOnly => default !;
    }

    private static ListingResolution ResolveListing(string pluginId, ModsSidebarRow? row, bool deep)
    {
        return default !;
    }

    /// <summary>
    /// Which of the two rules <see cref = "ResolveInstallLink"/> used: the listing's own
    /// <c>progenitor.json</c> id, or the inspected-identity cache's plugin GUID.
    /// </summary>
    private static ListingMatchKind KindOfLink(CatalogEntry entry, string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// LINK1 step 4: the name sweep for a plugin no ledger row, identity record or listing id names —
    /// the five mods another tool installed on this client. The answer is remembered in
    /// <c>progenitor-cache/identity/loaded/&lt;guid&gt;.json</c> with its confidence, and recomputed
    /// when the loaded version changes; a remembered "nothing names it" is an empty key, so a miss
    /// costs one sweep, not one per page open.
    /// </summary>
    private static ListingResolution MatchLoadedPluginToListing(string pluginId, ModsSidebarRow? row, IInstallCatalog catalog)
    {
        return default !;
    }

    /// <summary>
    /// What this process knows about one loaded plugin: its GUID, the name it registered, the version
    /// observed, and the DLL a ledger row names when one does. <c>Version unknown</c> is the
    /// inventory's placeholder, not a version, so it is passed on as nothing.
    /// </summary>
    private static LoadedPluginIdentity LoadedIdentityOf(string pluginId, ModsSidebarRow? row)
    {
        return default !;
    }

    /// <summary>
    /// LINK1: the remembered name matches. Memory-only in tests; under the game it is
    /// <c>BepInEx/progenitor-cache/identity/loaded/</c>.
    /// </summary>
    private static LoadedListingIdentityCache LoadedListings
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// The README text for one listing: what the catalog already fetched this session, else the
    /// on-disk cache (<c>progenitor-cache/readme/…</c>). A miss is empty — the page then says "no
    /// description available" rather than fetching from a page build.
    /// </summary>
    private static string ReadmeFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// HOT3: is this row's copy the one the reloader holds, so Uninstall unloads it now? Answered
    /// from the reloader's own report against the listing's identities, the same comparison the
    /// Install tab uses. Without a listing there is no identity to compare, so it is false.
    /// </summary>
    private static bool IsHotLoadedRow(ModsSidebarRow? row, CatalogEntry? entry)
    {
        return default !;
    }

    private static IReadOnlyList<string> ReloaderNames()
    {
        return default !;
    }

    private static bool IsUninstallPending(string pluginId)
    {
        return default !;
    }

    /// <summary>Does this plugin expose Progenitor settings — a registered group, or catalog rows?</summary>
    private static bool HasProgenitorSettings(string pluginId, ModMenuRegistration? mod)
    {
        return default !;
    }

    /// <summary>MODSPAGE1: everything the page draws for one row, decided from evidence.</summary>
    private static ModPageModel BuildModPageModel(string pluginId, ModMenuRegistration? mod, ModsSidebarRow? row)
    {
        return default !;
    }

    /// <summary>The action button: open the y/n prompt for this row's state. Nothing is changed yet.</summary>
    private static void OnModsActionClick(string pluginId)
    {
    }

    private static void OnModsPromptNo(string pluginId)
    {
    }

    /// <summary>
    /// The uninstall prompt's <b>Yes, uninstall and restart</b>: the prompt's yes, then, once the removal is marked, the shared
    /// restart button (<see cref = "RestartAfterUninstall"/>). A removal that did not take asks for nothing.
    /// </summary>
    private static void OnModsPromptYesAndRestart(string pluginId, string name)
    {
    }

    /// <summary>The prompt's yes: the one place a Mods-page action changes anything.</summary>
    private static void OnModsPromptYes(string pluginId)
    {
    }

    /// <summary>
    /// F2/F7: what a Mods-page action changed is read again: the inventory (the list and the page), and the Install tab's
    /// installed-state scan (the side cells and the pending-restart banner).
    /// </summary>
    internal static void RefreshAfterPageAction()
    {
    }

    private static ServerInstallResult Seam(Func<ServerInstallResult> call)
    {
        return default !;
    }

    /// <summary>A seam result as one sentence (<see cref = "ModPageCopy.SeamNote"/>): a no-op never reads as success (F36).</summary>
    private static string NoteOf(ServerInstallResult result, string done)
    {
        return default !;
    }

    /// <summary>MODS1: what a ledger-scoped removal produced, as the page's one sentence.</summary>
    private static string NoteForRemoval(ModsSidebarRow row, ServerInstallResult result)
    {
        return default !;
    }

    /// <summary>The Settings section's store link: the listing's package page, through the OS.</summary>
    private static void OnModsStoreLinkClick(string pluginId)
    {
    }

    /// <summary>Seam: the BepInEx folder the help resolver reads (the cache and Progenitor's own folder). Null reads <c>Paths.BepInExRootPath</c>.</summary>
    internal static Func<string>? HelpBepInExRootProbe { get; set; }
    /// <summary>Seam: opens a <c>file://</c> URI. Null opens it through the OS browser (<c>Application.OpenURL</c>).</summary>
    internal static Action<string>? HelpOpener { get; set; }
    /// <summary>The last help URI the Help button opened. Readback and tests.</summary>
    internal static string? LastHelpUri { get; private set; }

    private static readonly HashSet<string> HelpFailureLogged;
    private static string HelpBepInExRoot()
    {
        return default !;
    }

    /// <summary>
    /// The help file one mod's page offers (<see cref = "ModHelp.Resolve"/>): for the Progenitor entry, the Progenitor guide
    /// under <c>BepInEx/progenitor-core</c>; otherwise the mod's own folder, its embedded help, then its declared path.
    /// </summary>
    private static ModHelpTarget HelpTargetOf(string pluginId, ModsSidebarRow? row)
    {
        return default !;
    }

    /// <summary>
    /// Extract (when embedded; the bytes are read from the assembly now) and open one help target in the browser as a
    /// <c>file://</c> URI. Only an <c>.html</c> / <c>.htm</c> file is opened. False, logged once per
    /// <paramref name = "pluginId"/>, when it could not be opened. Only a user's button press calls this.
    /// </summary>
    private static bool OpenHelpTarget(string pluginId, ModHelpTarget target)
    {
        return default !;
    }

    /// <summary>
    /// The Progenitor guide only (<see cref = "ModHelp.ProgenitorGuidePath"/>, else <c>help/index.html</c>, under
    /// <c>BepInEx/progenitor-core</c>), for the overview's Help guide tile; <see cref = "ModHelpTarget.None"/> when the
    /// package does not ship it.
    /// </summary>
    internal static ModHelpTarget ProgenitorGuideTarget()
    {
        return default !;
    }

    private static void OnModsHelpClick(string pluginId)
    {
    }

    /// <summary>
    /// MODSPAGE1: the state a sidebar row's marker reports. Shallow by design — the sidebar must not
    /// read the identity cache once per row (see <see cref = "ResolveListingEntry"/>).
    /// </summary>
    /// <remarks>
    /// POLISH2 item 2: the decision reads the ledger rows the row already carries
    /// (<see cref = "ModPageStates.DecideFromLedger"/>) instead of only counting them, so a copy the
    /// local server has already promoted reads <c>installed</c> here exactly as it does on the Install
    /// tab. Live (client gen 2, 2026-09-13) ECF and AutoLatchGates were promoted by the restarted
    /// local server, the Install tab read them <c>installed</c> / <c>halves.server: loaded</c>, and
    /// this sidebar still said <c>pendload</c> for both.
    /// </remarks>
    private static ModPageState SidebarStateOf(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>
    /// MODSPAGE1: does this sidebar row carry the red <c>(!)</c> — a Progenitor package that requires
    /// its server half with only the client half installed? Shallow resolution, so a listing the
    /// ledger does not name cannot raise it.
    /// </summary>
    private static bool SidebarWarningOf(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>
    /// The sidebar caption: exactly the mod's name, clipped to the space the row's marker leaves.
    /// KIT1 draws the marker as a part of the row (<see cref = "IUiMarkedButton"/>) rather than as
    /// characters in this string, so a click, a search match and the readback all see the name.
    /// HEAD2: no dot is drawn any more, so the name gets back the width one used to cost — which is
    /// also what stops a long id (live: <c>ExampleCommandFramework</c>) running under it.
    /// Two-line sidebar rows remain the MODS1 gap.
    /// </summary>
    internal static string SidebarCaptionOf(ModsSidebarRow row, float rowWidth)
    {
        return default !;
    }

    /// <summary>
    /// POLISH4 item 3: the name a sidebar row shows. Normally the name the plugin registered — but a
    /// Progenitor-ledgered mod that nothing has loaded registered no name, and the row fell back to
    /// its plugin GUID. Live (deploy #76) HotDemo's pending install drew as
    /// <c>progenitor.hotdemo</c>.
    ///
    /// <para>So for a ledgered row with no name of its own the listing's name is used instead: the
    /// name half of the package key its ledger rows carry (<c>Progenitor-HotDemo</c> → <c>HotDemo</c>),
    /// and failing that the key <paramref name = "keyProbe"/> resolves from the identity cache. The
    /// GUID is untouched everywhere it is an identity — it stays the row's <c>Id</c> and the
    /// readback's <c>entries[].id</c>; only the caption changes.</para>
    /// </summary>
    internal static string SidebarNameOf(ModsSidebarRow row, Func<string, string?>? keyProbe)
    {
        return default !;
    }

    /// <summary>
    /// <c>Progenitor-HotDemo</c> → <c>HotDemo</c>. Empty when the value is not a package key — a plugin
    /// GUID (the old ledger spelling, and the id itself) is never read as one.
    /// </summary>
    private static string ListingNameHalf(string? packageKey, string pluginId)
    {
        return default !;
    }

    /// <summary>The marker in front of a sidebar row, or empty: the red <c>(!)</c> of a missing server half.</summary>
    internal static string SidebarMarkerOf(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>
    /// The state dot's tone on a sidebar row: <b>never one</b> (HEAD2, decided 2026-09-13, live
    /// 3840×1080 — "lets not use the lights (yellow in this case) on the listing in the menu on the
    /// left"). A pending load drew a yellow square and a pending uninstall an orange one; the state
    /// is still the page's <c>Status:</c> word, still the Install tab's badge, and still named in
    /// this readback (<c>entries[].state</c>), so nothing is lost by not coloring the list.
    ///
    /// <para>Kept as a method, and asked by both the row and the readback, so the two cannot
    /// disagree; the kit's <c>panel.Button(caption, marker, dot)</c> keeps its dot parameter for
    /// other callers. The red <c>(!)</c> marker stays — it is a warning, not a state light.</para>
    /// </summary>
    internal static LabelTone? SidebarDotOf(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>The version this plugin's own ledger rows record, else the version the inventory observed.</summary>
    private static string LedgerVersionOf(ModsSidebarRow row)
    {
        return default !;
    }

    private static bool IsPromotedLedger(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>The BepInEx root a ledgered <c>progenitor-pending</c>/<c>progenitor-reload</c> file sits under.</summary>
    private static string? BepInExRootOfLedgerFile(string? path)
    {
        return default !;
    }

    /// <summary>
    /// MODS1: remove exactly what this plugin's own install-ledger rows name, on each root that
    /// names them. Used when the Install index carries no listing for the plugin.
    /// </summary>
    private static ServerInstallResult RemoveLedgeredRows(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>FWALLOW1: the last reload-folder removal's result (readback and tests).</summary>
    internal static ServerInstallResult? LastReloadRemoval { get; private set; }

    /// <summary>
    /// FWALLOW1: Uninstall for a <see cref = "ModProvenance.Reload"/> row — delete the one DLL in the
    /// reload folder that declares it, and only if it is still the file the row was built with
    /// (<see cref = "ReloadFolderPlugins.Remove"/>).
    /// </summary>
    private static ServerInstallResult RemoveReloadMod(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>MODS1 player action on the Mods page: Remove a ledgered Progenitor install.</summary>
    private static ServerInstallResult RemoveInstalledMod(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>
    /// MODS1, the reverse of <see cref = "OpenInstalledFromInstall"/>: jump from a Mods row to its
    /// Install-tab listing (its <c>Update available</c> line).
    /// </summary>
    internal static void OpenInstallFromInstalled(string pluginId, string? catalogKey = null)
    {
    }

    internal static string ServerGroupCaption(int count)
    {
        return default !;
    }

    /// <summary>MODS2: the last group's caption, <c>Required (N)</c>.</summary>
    internal static string RequiredGroupCaption(int count)
    {
        return default !;
    }

    private static object[] SidebarEntries()
    {
        return default !;
    }

    private static object[] SidebarEntriesCore()
    {
        return default !;
    }

    private static List<UiHandle> VisibleHandles(string? pane)
    {
        return default !;
    }

    private static void AddChildren(List<UiHandle> list, IUiPanel? panel)
    {
    }

    /// <summary>
    /// INSTALLUX2 item 1: the modal dialog's own panel, read as part of the content pane. Without
    /// it <c>mods_ui widget_read</c> and <c>widget_click</c> would stop finding the confirmation the
    /// moment it left the page's rows, and every bridge click on <c>yes</c> / <c>no</c> would miss.
    /// </summary>
    private static IUiPanel? OpenDialogPanel()
    {
        return default !;
    }

    private static IUiPanel? HostedSettingsPanel()
    {
        return default !;
    }

    private static object DescribeWidget(UiHandle handle, string pageKind)
    {
        return default !;
    }

    private static object? ReadWidgetTmp(UiHandle handle)
    {
        return default !;
    }

    private static string WidgetKind(UiHandle handle)
    {
        return default !;
    }

    private static string WidgetValue(UiHandle handle)
    {
        return default !;
    }

    private static string WidgetSource(UiHandle handle, string label, string pageKind)
    {
        return default !;
    }

    private static int InvokeWidget(UiHandle handle, string? value, out string newValue)
    {
        newValue = default !;
        return default !;
    }

    /// <summary>
    /// Rebuild the list pane only. Must not change the selected plugin or page — an inventory
    /// refresh or search commit is not a navigation. Must not clear <c>_search</c>: only
    /// Overview / refresh does that, through <see cref = "OpenOverviewRefresh"/>.
    /// </summary>
    internal static void RebuildSidebar(string? reason = null, [CallerMemberName] string caller = "")
    {
    }

    private static IUiPanel? SettingsHeld()
    {
        return default !;
    }

    /// <summary>
    /// Escape while the search field is focused and non-empty: clear it, restore the
    /// full list and placeholder, keep the workspace open, fire the filter change
    /// exactly once. Subsequent Hide calls in the same physical press no-op — both
    /// the rest of this OnBootstrapKey snapshot and the paired BackAction (17) that
    /// <c>UiInputContext.Update</c> invokes immediately after Escape (27). Empty or
    /// unfocused: return false and today's hide-all path runs. The input context
    /// still takes Back/Menu_Close, so a consumed Escape never leaks into the game
    /// menu.
    /// </summary>
    internal static bool TryConsumeEscapeHide()
    {
        return default !;
    }

    /// <summary>
    /// Shown-input pump backup for the pump-first execution order. Only the
    /// clear and leave branches (SEARCHCLEAR1): closing is <c>OnBootstrapKey</c>'s job, so a pump sample
    /// must not hide the workspace or emit a second diagnostic line.
    /// </summary>
    internal static void TryClearSearchOnEscape()
    {
    }

    /// <summary>The artwork intensity on the image, or null before the first layout.</summary>
    internal static float? BackgroundIntensityApplied()
    {
        return default !;
    }

    private static bool TitleBandShown()
    {
        return default !;
    }

    /// <summary>
    /// HOSTS1 round 7: the hosts readback as one dictionary, so the Dev status can carry every field by
    /// copying it (round 6 added fields to <c>DescribeWorkspace</c>, which the Dev status merges field by
    /// field, so they never reached <c>mods_ui status</c>).
    /// </summary>
    public static Dictionary<string, object?> DescribeHostsStatus()
    {
        return default !;
    }

    /// <summary>HOSTS1: the host this workspace is drawn in, for <see cref = "WorkspaceInputPolicy"/>.</summary>
    internal static WorkspaceHost EscapeHost()
    {
        return default !;
    }

    /// <summary>
    /// Key-up, panel close, uninstall, pump unarm. Must not run from
    /// <see cref = "NotifyHiddenByEscape"/>: that hook sits between the paired
    /// 27 and 17 dispatches of one press.
    /// </summary>
    internal static void NoteEscapeReleased()
    {
    }

    private static void LogSearchEscape(UiSearchEscape.Decision decision, bool focused, int length, bool alreadyCleared)
    {
    }

    private static int CountShownWorkspacePanes()
    {
        return default !;
    }

    /// <summary>
    /// SEARCHCLEAR1 (requested 2026-10-09: text typed for something else stayed in the search and the
    /// next open read "No matching mods"): the workspace closed (<see cref = "Close"/>, or Escape hid it), so
    /// the Mods search and the Install search are emptied and the next open starts unfiltered. Switching
    /// tabs or mod pages while the workspace stays open keeps them. The Install filters the Preferences
    /// switch remembers do not include the search (<see cref = "InstallFilterMemory"/>).
    /// </summary>
    internal static void ResetSearchesForClose()
    {
    }

    private static void ClearSearchBoxFromEscape()
    {
    }

    private static void NoteHideIfNeeded(string caller)
    {
    }

    private static string DescribeState()
    {
        return default !;
    }

    private static string ResolveReason(string? reason, string caller)
    {
        return default !;
    }

    private static void LogTransition(string transition, string from, string to, string reason, string caller)
    {
    }

    private static void LogInfoOnce(string line)
    {
    }

    private static void CaptureScroll()
    {
    }

    /// <summary>
    /// Set around a <see cref = "RestoreScroll"/> that must also survive the layout's settle pass (a Keybinds rebuild after
    /// a save; user report 2026-10-10). Other restores are left alone so a tab's own jump is never overridden.
    /// </summary>
    private static bool _armContentPreserve;
    private static void RestoreScroll()
    {
    }

    private static void ReadScroll(ScrollRect scroll, out float normalized, out float offsetY, float remembered)
    {
        normalized = default !;
        offsetY = default !;
    }

    private static void RestoreOne(ScrollRect? scroll, float npos, float offsetY, string pane)
    {
    }

    /// <summary>
    /// Read-only panes, sidebar rows and visible widgets for <c>mods_ui rects</c>.
    /// Identities only; pixel conversion lives in the Dev op. Never throws.
    /// </summary>
    public static object DescribeGeometry()
    {
        return default !;
    }

    /// <summary>
    /// Read-only FullscreenMenu graphic probe for <c>mods_ui menu</c>. Never
    /// throws, never <c>SetActive</c>s. Live Unity reads live in
    /// <c>ModsWorkspaceChrome</c>; tests receive the offline shape.
    /// </summary>
    public static object DescribeFullscreenMenu()
    {
        return default !;
    }

    /// <summary>
    /// Read-only title/Play scene probe for <c>mods_ui scene</c>. Never throws,
    /// never <c>SetActive</c>s, never <c>GoToView</c>s. Live Unity reads live in
    /// <c>UnityUiRuntime</c>; tests receive the offline shape.
    /// </summary>
    public static object DescribeMenuScene()
    {
        return default !;
    }

    /// <summary>
    /// Read-only pointer probe for <c>mods_ui hit</c>. Client-area pixels, same
    /// space as <c>mods_ui rects</c>. Never clicks, focuses, or writes Unity.
    /// </summary>
    public static object DescribePointerHit(float x, float y)
    {
        return default !;
    }

    /// <summary>
    /// RADIOCLICK1 <c>mods_ui click_at {x, y}</c> or <c>{row}</c>: one click through the event system's raycast and the
    /// hit object's own click handler, as a pointer click is dispatched (no OS input, no focus). Returns <c>{x, y,
    /// unityX, unityY, row, hit, ours, handler, handlerKind, invoked, why?, error?}</c>. Tests receive an offline shape.
    /// </summary>
    public static object ClickAt(float x, float y, string? row)
    {
        return default !;
    }

    /// <summary>
    /// Read-only native outer-tab visual probe for <c>mods_ui tabs</c>. Never
    /// drives HighlightImage / ForceSelect. Tests receive the offline shape.
    /// </summary>
    public static object DescribeOuterTabs()
    {
        return default !;
    }

    /// <summary>
    /// Owned Escape / Bootstrap Back hook. Ui has already hidden every shown panel.
    /// Logs one <c>hide reason=escape</c> while a workspace is held. Does not dispose:
    /// <see cref = "CloseOrBack"/> remains the explicit back/close path.
    /// </summary>
    internal static void NotifyHiddenByEscape()
    {
    }
}

/// <summary>
/// Game-free shaping for the read-only <c>mods_ui scene</c> probe. Live Unity
/// reads live in <c>UnityUiRuntime</c>; tests drive a fake tree through
/// <see cref = "Walk"/>. Internal: Dev calls <see cref = "ModsMenu.DescribeMenuScene"/>.
/// </summary>
internal static class ModsMenuScene
{
    /// <summary>MenuParent walk stops after this many objects and sets <c>truncated</c>.</summary>
    public const int WalkCap = 2048;
    /// <summary>MenuParent descendants deeper than this are not visited (MenuParent is depth 0).</summary>
    public const int MaxDepth = 6;
    public const string WhyOffline = "offline";
    public const string WhyNoViewManager = "no-view-manager";
    public const string WhyViewThrewPrefix = "view-threw:";
    private static readonly string[] ExactTypes =
    {
        "Image",
        "RawImage",
        "Camera",
        "ParticleSystem",
        "VideoPlayer",
        "Canvas",
        "CanvasGroup",
        "SpriteRenderer",
        "MeshRenderer",
        "Volume",
    };
    private static readonly string[] TypeTokens =
    {
        "Fog",
        "Smoke",
        "Vignette",
        "Ambience",
        "Background",
        "Particle",
        "VFX",
        "Video",
    };
    /// <summary>One GameObject in a fake MenuParent tree the tests walk.</summary>
    public sealed class Node
    {
        public string Name { get; init; } = "";
        public bool ActiveSelf { get; init; }
        public bool ActiveInHierarchy { get; init; }
        public IReadOnlyList<string> TypeNames { get; init; } = Array.Empty<string>();
        public float? CanvasGroupAlpha { get; init; }
        public string? Sprite { get; init; }
        public string? Material { get; init; }
        public string? Shader { get; init; }
        public IReadOnlyList<Node> Children { get; init; } = Array.Empty<Node>();
    }

    /// <summary>
    /// True when <paramref name = "typeName"/> is one of the named renderers or
    /// its short name contains Fog / Smoke / Vignette / Ambience / Background /
    /// Particle / VFX / Video.
    /// </summary>
    public static bool TypeMatters(string? typeName)
    {
        if (string.IsNullOrEmpty(typeName))
            return false;
        string name = typeName;
        int plus = name.LastIndexOf('+');
        int dot = name.LastIndexOf('.');
        int cut = plus > dot ? plus : dot;
        if (cut >= 0)
            name = name.Substring(cut + 1);
        for (int i = 0; i < ExactTypes.Length; i++)
        {
            if (string.Equals(name, ExactTypes[i], StringComparison.Ordinal))
                return true;
        }

        for (int i = 0; i < TypeTokens.Length; i++)
        {
            if (name.IndexOf(TypeTokens[i], StringComparison.OrdinalIgnoreCase) >= 0)
                return true;
        }

        return false;
    }

    /// <summary>
    /// <c>Image</c> / <c>RawImage</c> rows carry <c>sprite</c>, <c>material</c>
    /// and <c>shader</c> so a cloned Play backdrop can be matched to the native one.
    /// </summary>
    public static bool ReportsGraphicAssets(string? typeName)
    {
        if (string.IsNullOrEmpty(typeName))
            return false;
        string name = typeName;
        int plus = name.LastIndexOf('+');
        int dot = name.LastIndexOf('.');
        int cut = plus > dot ? plus : dot;
        if (cut >= 0)
            name = name.Substring(cut + 1);
        return string.Equals(name, "Image", StringComparison.Ordinal) || string.Equals(name, "RawImage", StringComparison.Ordinal);
    }

    public static bool ReportsGraphicAssets(IReadOnlyList<string>? typeNames)
    {
        if (typeNames == null)
            return false;
        for (int i = 0; i < typeNames.Count; i++)
        {
            if (ReportsGraphicAssets(typeNames[i]))
                return true;
        }

        return false;
    }

    public static List<string> FilterTypes(IReadOnlyList<string>? typeNames)
    {
        var list = new List<string>();
        if (typeNames == null)
            return list;
        for (int i = 0; i < typeNames.Count; i++)
        {
            string t = typeNames[i];
            if (!TypeMatters(t))
                continue;
            bool seen = false;
            for (int j = 0; j < list.Count; j++)
            {
                if (string.Equals(list[j], t, StringComparison.Ordinal))
                {
                    seen = true;
                    break;
                }
            }

            if (!seen)
                list.Add(t);
        }

        return list;
    }

    public static bool TryBeginVisit(int walked, int cap, out bool truncated)
    {
        truncated = walked >= cap;
        return !truncated;
    }

    public static Dictionary<string, object?> NodeRow(string path, bool activeSelf, bool activeInHierarchy, IReadOnlyList<string>? typeNames, float? canvasGroupAlpha, string? sprite = null, string? material = null, string? shader = null)
    {
        var row = new Dictionary<string, object?>
        {
            ["path"] = path ?? "",
            ["activeSelf"] = activeSelf,
            ["activeInHierarchy"] = activeInHierarchy,
            ["components"] = FilterTypes(typeNames),
        };
        if (canvasGroupAlpha != null)
            row["canvasGroupAlpha"] = canvasGroupAlpha.Value;
        if (ReportsGraphicAssets(typeNames))
        {
            row["sprite"] = sprite ?? "";
            row["material"] = material ?? "";
            row["shader"] = shader ?? "";
        }

        return row;
    }

    /// <summary>
    /// Depth-first walk of <paramref name = "root"/>. Stops at <paramref name = "maxDepth"/>
    /// (root is 0) and after <paramref name = "cap"/> nodes, setting <paramref name = "truncated"/>.
    /// </summary>
    public static List<Dictionary<string, object?>> Walk(Node? root, int maxDepth, int cap, out int walked, out bool truncated)
    {
        var rows = new List<Dictionary<string, object?>>();
        walked = 0;
        truncated = false;
        if (root == null)
            return rows;
        string path = string.IsNullOrEmpty(root.Name) ? "" : root.Name;
        Visit(root, path, 0, maxDepth, cap, rows, ref walked, ref truncated);
        return rows;
    }

    private static void Visit(Node node, string path, int depth, int maxDepth, int cap, List<Dictionary<string, object?>> rows, ref int walked, ref bool truncated)
    {
        if (!TryBeginVisit(walked, cap, out truncated))
            return;
        rows.Add(NodeRow(path, node.ActiveSelf, node.ActiveInHierarchy, node.TypeNames, node.CanvasGroupAlpha, node.Sprite, node.Material, node.Shader));
        walked++;
        if (depth >= maxDepth)
            return;
        var children = node.Children;
        if (children == null)
            return;
        for (int i = 0; i < children.Count; i++)
        {
            var child = children[i];
            if (child == null)
                continue;
            string name = string.IsNullOrEmpty(child.Name) ? i.ToString(CultureInfo.InvariantCulture) : child.Name;
            string childPath = string.IsNullOrEmpty(path) ? name : path + "/" + name;
            Visit(child, childPath, depth + 1, maxDepth, cap, rows, ref walked, ref truncated);
            if (truncated)
                return;
        }
    }

    public static Dictionary<string, object?> View(string name, int value) => new()
    {
        ["name"] = name ?? "",
        ["value"] = value,
    };
    public static Dictionary<string, object?> GameObjectState(bool present, bool activeSelf, bool activeInHierarchy) => new()
    {
        ["present"] = present,
        ["activeSelf"] = activeSelf,
        ["activeInHierarchy"] = activeInHierarchy,
    };
    public static Dictionary<string, object?> MissingObject() => GameObjectState(false, false, false);
    public static Dictionary<string, object?> Video(string type, bool? isPlaying, bool? isPrepared, bool? enabled) => new()
    {
        ["type"] = type ?? "",
        ["isPlaying"] = isPlaying,
        ["isPrepared"] = isPrepared,
        ["enabled"] = enabled,
    };
    public static Dictionary<string, object?> TitleView(bool present, bool activeSelf, bool? videoImageEnabled, IReadOnlyList<object>? video) => new()
    {
        ["present"] = present,
        ["activeSelf"] = activeSelf,
        ["videoImageEnabled"] = videoImageEnabled,
        ["video"] = video ?? Array.Empty<object>(),
    };
    public static Dictionary<string, object?> Camera(string name, bool enabled, string clearFlags, int cullingMask, float depth, bool hasTargetTexture) => new()
    {
        ["name"] = name ?? "",
        ["enabled"] = enabled,
        ["clearFlags"] = clearFlags ?? "",
        ["cullingMask"] = cullingMask,
        ["depth"] = depth,
        ["hasTargetTexture"] = hasTargetTexture,
    };
    public static Dictionary<string, object?> Root(string name, bool activeSelf) => new()
    {
        ["name"] = name ?? "",
        ["activeSelf"] = activeSelf,
    };
    public static Dictionary<string, object?> Stamp(int frame, int width, int height) => new()
    {
        ["frame"] = frame,
        ["width"] = width,
        ["height"] = height,
    };
    public static Dictionary<string, object?> Shape(object? view, string? viewWhy, Dictionary<string, object?>? ambience, Dictionary<string, object?>? music, Dictionary<string, object?>? titleView, bool menuParentPresent, string? menuParentPath, IReadOnlyList<Dictionary<string, object?>>? menuParentChildren, int walked, bool truncated, IReadOnlyList<Dictionary<string, object?>>? cameras, IReadOnlyList<Dictionary<string, object?>>? roots, Dictionary<string, object?>? stamp, Dictionary<string, object?>? playBackdrop = null, Dictionary<string, object?>? titleVideo = null)
    {
        return new Dictionary<string, object?>
        {
            ["view"] = view,
            // TITLEVIDEO1: {players, retired, pending, lastQuit}.
            ["titleVideo"] = titleVideo ?? TitleVideoPolicy.Readback(0, false),
            ["viewWhy"] = viewWhy,
            ["ambience"] = ambience ?? MissingObject(),
            ["music"] = music ?? MissingObject(),
            ["titleView"] = titleView ?? TitleView(false, false, null, null),
            ["menuParent"] = new Dictionary<string, object?>
            {
                ["present"] = menuParentPresent,
                ["path"] = menuParentPath ?? "",
                ["children"] = menuParentChildren ?? Array.Empty<Dictionary<string, object?>>(),
                ["walked"] = walked,
                ["truncated"] = truncated,
                ["cap"] = WalkCap,
                ["maxDepth"] = MaxDepth,
            },
            ["cameras"] = cameras ?? Array.Empty<Dictionary<string, object?>>(),
            ["roots"] = roots ?? Array.Empty<Dictionary<string, object?>>(),
            ["stamp"] = stamp ?? Stamp(0, 0, 0),
            ["playBackdrop"] = playBackdrop ?? NativeModsEntry.DescribePlayBackdrop(),
        };
    }

    public static Dictionary<string, object?> Offline() => Shape(view: null, viewWhy: WhyOffline, ambience: MissingObject(), music: MissingObject(), titleView: TitleView(false, false, null, null), menuParentPresent: false, menuParentPath: "", menuParentChildren: Array.Empty<Dictionary<string, object?>>(), walked: 0, truncated: false, cameras: Array.Empty<Dictionary<string, object?>>(), roots: Array.Empty<Dictionary<string, object?>>(), stamp: Stamp(0, 0, 0));
    public static Dictionary<string, object?> Failed(string? error)
    {
        var result = Offline();
        result["error"] = error ?? "";
        return result;
    }
}

/// <summary>
/// Game-free shaping for the read-only <c>mods_ui menu</c> probe. Live Unity
/// reads live in <c>ModsWorkspaceChrome</c>; tests drive a fake graphic list
/// through <see cref = "Walk"/>. Internal: Dev calls
/// <see cref = "ModsMenu.DescribeFullscreenMenu"/>.
/// </summary>
internal static class ModsFullscreenMenuProbe
{
    /// <summary>Menu-root walk stops after this many objects and sets <c>truncated</c>.</summary>
    public const int WalkCap = 1024;
    /// <summary>Descendants deeper than this are not visited (menu root is depth 0).</summary>
    public const int MaxDepth = 6;
    public const string WhyOffline = "offline";
    public const string WhyNoMenu = "no-fullscreen-menu";
    public const string TypeImage = "Image";
    public const string TypeRawImage = "RawImage";
    public const string TypeTmp = "TMP";
    /// <summary>One GameObject in a fake FullscreenMenu tree the tests walk.</summary>
    public sealed class Node
    {
        public string Name { get; init; } = "";
        public string? GraphicType { get; init; }
        public bool Enabled { get; init; } = true;
        public bool ActiveInHierarchy { get; init; } = true;
        public string Zone { get; init; } = NativeFrameExtent.ZoneElsewhere;
        public float X { get; init; }
        public float Y { get; init; }
        public float W { get; init; }
        public float H { get; init; }
        public string Sprite { get; init; } = "";
        public float R { get; init; }
        public float G { get; init; }
        public float B { get; init; }
        public float A { get; init; } = 1f;
        public int SortingOrder { get; init; }
        public IReadOnlyList<Node> Children { get; init; } = Array.Empty<Node>();
    }

    public static bool IsGraphicType(string? typeName)
    {
        if (string.IsNullOrEmpty(typeName))
            return false;
        return string.Equals(typeName, TypeImage, StringComparison.Ordinal) || string.Equals(typeName, TypeRawImage, StringComparison.Ordinal) || string.Equals(typeName, TypeTmp, StringComparison.Ordinal);
    }

    public static Dictionary<string, object?> Rect(float x, float y, float w, float h) => new()
    {
        ["x"] = x,
        ["y"] = y,
        ["w"] = w,
        ["h"] = h,
    };
    public static Dictionary<string, object?> GraphicRow(string path, string type, bool enabled, bool activeInHierarchy, Dictionary<string, object?> rect, string? sprite, float r, float g, float b, float a, int sortingOrder, string zone) => new()
    {
        ["path"] = path ?? "",
        ["type"] = type ?? "",
        ["enabled"] = enabled,
        ["activeInHierarchy"] = activeInHierarchy,
        ["rect"] = rect,
        ["sprite"] = sprite ?? "",
        ["rgba"] = new[]
        {
            r,
            g,
            b,
            a
        },
        ["sortingOrder"] = sortingOrder,
        ["zone"] = zone ?? NativeFrameExtent.ZoneElsewhere,
    };
    public static List<Dictionary<string, object?>> Walk(Node? root, int maxDepth, int cap, out int walked, out bool truncated)
    {
        var rows = new List<Dictionary<string, object?>>();
        walked = 0;
        truncated = false;
        if (root == null)
            return rows;
        string path = string.IsNullOrEmpty(root.Name) ? "" : root.Name;
        Visit(root, path, 0, maxDepth, cap, rows, ref walked, ref truncated);
        return rows;
    }

    private static void Visit(Node node, string path, int depth, int maxDepth, int cap, List<Dictionary<string, object?>> rows, ref int walked, ref bool truncated)
    {
        if (!ModsMenuScene.TryBeginVisit(walked, cap, out truncated))
            return;
        walked++;
        if (IsGraphicType(node.GraphicType))
        {
            rows.Add(GraphicRow(path, node.GraphicType ?? "", node.Enabled, node.ActiveInHierarchy, Rect(node.X, node.Y, node.W, node.H), node.Sprite, node.R, node.G, node.B, node.A, node.SortingOrder, node.Zone));
        }

        if (depth >= maxDepth)
            return;
        var children = node.Children;
        if (children == null)
            return;
        for (int i = 0; i < children.Count; i++)
        {
            var child = children[i];
            if (child == null)
                continue;
            string name = string.IsNullOrEmpty(child.Name) ? i.ToString(CultureInfo.InvariantCulture) : child.Name;
            string childPath = string.IsNullOrEmpty(path) ? name : path + "/" + name;
            Visit(child, childPath, depth + 1, maxDepth, cap, rows, ref walked, ref truncated);
            if (truncated)
                return;
        }
    }

    public static Dictionary<string, object?> Tree(bool present, string? path, int walked, bool truncated, IReadOnlyList<Dictionary<string, object?>>? graphics) => new()
    {
        ["present"] = present,
        ["path"] = path ?? "",
        ["walked"] = walked,
        ["truncated"] = truncated,
        ["cap"] = WalkCap,
        ["maxDepth"] = MaxDepth,
        ["graphics"] = graphics ?? Array.Empty<Dictionary<string, object?>>(),
    };
    public static Dictionary<string, object?> Stamp(int frame, int width, int height) => new()
    {
        ["frame"] = frame,
        ["width"] = width,
        ["height"] = height,
    };
    public static Dictionary<string, object?> Shape(Dictionary<string, object?>? menu, Dictionary<string, object?>? hosted, Dictionary<string, object?>? stamp)
    {
        return new Dictionary<string, object?>
        {
            ["menu"] = menu ?? Tree(false, "", 0, false, null),
            ["hosted"] = hosted ?? Tree(false, "", 0, false, null),
            ["stamp"] = stamp ?? Stamp(0, 0, 0),
        };
    }

    public static Dictionary<string, object?> Offline() => Shape(Tree(false, "", 0, false, null), Tree(false, "", 0, false, null), Stamp(0, 0, 0));
    public static Dictionary<string, object?> Missing(string? why)
    {
        var result = Offline();
        result["why"] = string.IsNullOrEmpty(why) ? WhyNoMenu : why;
        return result;
    }

    public static Dictionary<string, object?> Failed(string? error)
    {
        var result = Offline();
        result["error"] = error ?? "";
        return result;
    }
}

/// <summary>
/// Game-free shaping for the read-only <c>mods_ui hit</c> / <c>tabs</c> probes
/// and the <c>Ui: tabdiag</c> live-path logs. Live Unity reads live in
/// <c>UnityUiRuntime</c> / <c>NativeModsEntry</c>; tests drive the JSON keys
/// and log format here.
/// </summary>
internal static class ModsMenuTabDiag
{
    internal const string LogPrefix = "Ui: tabdiag ";
    internal const string HoverFunction = "ResolveHoveredPanel";
    internal const string WhyOffline = "offline";
    internal const string WhyNoStrip = "no-strip";
    internal const string WhyNoHit = "no-hit";
    internal const string WhyNoEventSystem = "no-event-system";
    internal const string WhyArmedRect = "armed-rect";
    internal const string WhyRowInput = "row-input";
    internal const int HeldTickMs = 1000;
    internal const int RaycastCap = 8;
    internal const int ArmedFieldsCap = 16;
    internal const int StripRowsCap = 8;
    internal const int NativeTabsCap = 16;
    internal static bool ShouldLogHeldTick(long nowMs, long lastLogMs) => lastLogMs == long.MinValue || nowMs - lastLogMs >= HeldTickMs;
    internal static string FormatClickStrip(float x, float y, int slot, string? invoked)
    {
        var sb = new System.Text.StringBuilder(LogPrefix);
        sb.Append("click-strip x=").Append(FormatFloat(x));
        sb.Append(" y=").Append(FormatFloat(y));
        sb.Append(" slot=").Append(slot.ToString(CultureInfo.InvariantCulture));
        sb.Append(" invoked='").Append(string.IsNullOrEmpty(invoked) ? "none" : invoked).Append('\'');
        return sb.ToString();
    }

    internal static string FormatFocusField(float x, float y, string? field, string? why)
    {
        var sb = new System.Text.StringBuilder(LogPrefix);
        sb.Append("focus-field x=").Append(FormatFloat(x));
        sb.Append(" y=").Append(FormatFloat(y));
        sb.Append(" field='").Append(string.IsNullOrEmpty(field) ? "none" : field).Append('\'');
        sb.Append(" why=").Append(string.IsNullOrEmpty(why) ? WhyNoHit : why);
        return sb.ToString();
    }

    internal static string FormatHeldTick(int cleared, int nativeTabsLit)
    {
        var sb = new System.Text.StringBuilder(LogPrefix);
        sb.Append("held-tick cleared=").Append(cleared.ToString(CultureInfo.InvariantCulture));
        sb.Append(" nativeTabsLit=").Append(nativeTabsLit.ToString(CultureInfo.InvariantCulture));
        return sb.ToString();
    }

    internal static void ClientPointToUnity(float clientX, float clientY, int screenHeight, out float unityX, out float unityY)
    {
        unityX = clientX;
        unityY = screenHeight - clientY;
    }

    internal static Dictionary<string, object?> Rect(float x, float y, float width, float height) => new()
    {
        ["x"] = x,
        ["y"] = y,
        ["width"] = width,
        ["height"] = height,
    };
    internal static Dictionary<string, object?> UnityRectToClient(float minX, float minY, float maxX, float maxY, int screenHeight)
    {
        float width = maxX - minX;
        float height = maxY - minY;
        return Rect(minX, screenHeight - maxY, width, height);
    }

    internal static Dictionary<string, object?> CentreToClient(float cx, float cy, float width, float height, int screenHeight)
    {
        float minX = cx - width * 0.5f;
        float minY = cy - height * 0.5f;
        return UnityRectToClient(minX, minY, minX + width, minY + height, screenHeight);
    }

    internal static Dictionary<string, object?> HoverRow(string? name, string? why) => new()
    {
        ["function"] = HoverFunction,
        ["name"] = name,
        ["why"] = why,
    };
    internal static Dictionary<string, object?> HitShape(float x, float y, Dictionary<string, object?>? stripSlot, string? stripSlotWhy, IReadOnlyList<Dictionary<string, object?>>? stripRowHit, Dictionary<string, object?>? clickWouldInvoke, string? clickWouldInvokeWhy, Dictionary<string, object?>? hoverRow, Dictionary<string, object?>? focusField, string? focusFieldWhy, IReadOnlyList<Dictionary<string, object?>>? armedFields, Dictionary<string, object?>? uguiRaycast, string? uguiRaycastWhy, float? unityX = null, float? unityY = null)
    {
        return new Dictionary<string, object?>
        {
            ["x"] = x,
            ["y"] = y,
            ["unityX"] = unityX,
            ["unityY"] = unityY,
            ["stripSlot"] = stripSlot,
            ["stripSlotWhy"] = stripSlotWhy,
            ["stripRowHit"] = stripRowHit ?? Array.Empty<Dictionary<string, object?>>(),
            ["clickWouldInvoke"] = clickWouldInvoke,
            ["clickWouldInvokeWhy"] = clickWouldInvokeWhy,
            ["hoverRow"] = hoverRow ?? HoverRow(null, WhyOffline),
            ["focusField"] = focusField,
            ["focusFieldWhy"] = focusFieldWhy,
            ["armedFields"] = armedFields ?? Array.Empty<Dictionary<string, object?>>(),
            ["uguiRaycast"] = uguiRaycast,
            ["uguiRaycastWhy"] = uguiRaycastWhy,
        };
    }

    internal static Dictionary<string, object?> OfflineHit(float x, float y) => HitShape(x, y, stripSlot: null, stripSlotWhy: WhyOffline, stripRowHit: Array.Empty<Dictionary<string, object?>>(), clickWouldInvoke: null, clickWouldInvokeWhy: WhyOffline, hoverRow: HoverRow(null, WhyOffline), focusField: null, focusFieldWhy: WhyOffline, armedFields: Array.Empty<Dictionary<string, object?>>(), uguiRaycast: null, uguiRaycastWhy: WhyOffline);
    internal static Dictionary<string, object?> FailedHit(float x, float y, string? error)
    {
        var result = OfflineHit(x, y);
        result["error"] = error ?? "";
        return result;
    }

    internal static Dictionary<string, object?> StripSlot(int index, string? name, Dictionary<string, object?>? origin, IReadOnlyList<Dictionary<string, object?>>? slots, string? why = null) => new()
    {
        ["index"] = index,
        ["name"] = name,
        ["origin"] = origin,
        ["slots"] = slots ?? Array.Empty<Dictionary<string, object?>>(),
        ["why"] = why,
    };
    internal static Dictionary<string, object?> StripRow(int index, string? name, Dictionary<string, object?>? rect) => new()
    {
        ["index"] = index,
        ["name"] = name,
        ["rect"] = rect,
    };
    internal static Dictionary<string, object?> ClickWouldInvoke(int index, string? name) => new()
    {
        ["index"] = index,
        ["name"] = name,
    };
    internal static Dictionary<string, object?> FocusField(string? id, Dictionary<string, object?>? rect, bool? readOnly, bool? isFocused, bool? interactable, string? tab, string? why = null) => new()
    {
        ["id"] = id,
        ["rect"] = rect,
        ["readOnly"] = readOnly,
        ["isFocused"] = isFocused,
        ["interactable"] = interactable,
        ["tab"] = tab,
        ["why"] = why,
    };
    internal static Dictionary<string, object?> ArmedField(string? id, Dictionary<string, object?>? rect, bool? readOnly, bool? isFocused, bool? interactable, string? tab) => new()
    {
        ["id"] = id,
        ["rect"] = rect,
        ["readOnly"] = readOnly,
        ["isFocused"] = isFocused,
        ["interactable"] = interactable,
        ["tab"] = tab,
    };
    internal static Dictionary<string, object?> UguiRaycast(string? path, int? sortingOrder, bool? ours, string? why = null) => new()
    {
        ["path"] = path,
        ["sortingOrder"] = sortingOrder,
        ["ours"] = ours,
        ["why"] = why,
    };
    internal static Dictionary<string, object?> TabsShape(IReadOnlyList<Dictionary<string, object?>>? native, Dictionary<string, object?>? owned, string? ownedWhy, int nativeTabsLit, string? outerTabVisual, bool holdHeld, bool holdCleared, string? why = null) => new()
    {
        ["why"] = why,
        ["native"] = native ?? Array.Empty<Dictionary<string, object?>>(),
        ["owned"] = owned,
        ["ownedWhy"] = ownedWhy,
        ["nativeTabsLit"] = nativeTabsLit,
        ["outerTabVisual"] = outerTabVisual ?? "",
        ["holdHeld"] = holdHeld,
        ["holdCleared"] = holdCleared,
    };
    internal static Dictionary<string, object?> OfflineTabs() => TabsShape(native: Array.Empty<Dictionary<string, object?>>(), owned: null, ownedWhy: WhyOffline, nativeTabsLit: 0, outerTabVisual: "", holdHeld: false, holdCleared: false, why: WhyOffline);
    internal static Dictionary<string, object?> FailedTabs(string? error)
    {
        var result = OfflineTabs();
        result["error"] = error ?? "";
        return result;
    }

    private static string FormatFloat(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);
}

/// <summary>A mod's menu contribution. Disposing it releases page builders and open widgets.</summary>
public sealed class ModMenuRegistration : IDisposable
{
    internal object Owner { get; }
    public string PluginId { get; }
    public string Name { get; }
    public string Description { get; }
    public bool IsDisposed { get; private set; }
    internal List<ModSettingsGroup> Groups { get; } = new();
    internal Dictionary<string, Action<IUiPanel>> Pages { get; } = new(StringComparer.Ordinal);
    /// <summary>The mod's own header content, or null for the default title and by-line.</summary>
    internal Action<IUiPanel>? HeaderBuilder { get; private set; }

    internal ModMenuRegistration(object owner, string id, string name, string description)
    {
        Owner = owner;
        PluginId = id;
        Name = name;
        Description = description ?? "";
    }

    public ModMenuRegistration Settings(string title, params ConfigEntryBase[] entries)
    {
        Check(title);
        if (entries == null)
            throw new ArgumentNullException(nameof(entries));
        foreach (var entry in entries)
            if (entry == null)
                throw new ArgumentException("A setting cannot be null.");
        if (Groups.Exists(g => g.Title == title))
            throw new ArgumentException("Duplicate settings group: " + title);
        Groups.Add(new ModSettingsGroup(title, (ConfigEntryBase[])entries.Clone()));
        return this;
    }

    /// <summary>
    /// Draw this mod's own header content on its page, in place of the default title and
    /// <c>by author · one-liner</c> line. The builder gets the page's panel after the framework's
    /// status line has been drawn, so it can add rows under that line and never change it. Called
    /// on every page build; its widgets are disposed with the page. A builder that throws is logged
    /// and the default header is drawn instead. Once per registration.
    /// </summary>
    public ModMenuRegistration Header(Action<IUiPanel> build)
    {
        if (IsDisposed)
            throw new ObjectDisposedException(nameof(ModMenuRegistration));
        if (build == null)
            throw new ArgumentNullException(nameof(build));
        if (HeaderBuilder != null)
            throw new ArgumentException("A header is already registered.");
        HeaderBuilder = build;
        return this;
    }

    /// <summary>Build with the supplied panel; its widgets and callbacks are disposed by the host.</summary>
    public ModMenuRegistration Page(string title, Action<IUiPanel> build)
    {
        Check(title);
        if (build == null)
            throw new ArgumentNullException(nameof(build));
        Pages.Add(title, build);
        return this;
    }

    private void Check(string title)
    {
        if (IsDisposed)
            throw new ObjectDisposedException(nameof(ModMenuRegistration));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A page title is required.");
    }

    public void Dispose()
    {
        if (IsDisposed)
            return;
        IsDisposed = true;
        ModsMenu.Remove(this);
        Pages.Clear();
        Groups.Clear();
        HeaderBuilder = null;
    }
}

internal sealed class ModSettingsGroup
{
    internal string Title { get; }
    internal ConfigEntryBase[] Entries { get; }

    internal ModSettingsGroup(string title, ConfigEntryBase[] entries)
    {
        Title = title;
        Entries = entries;
    }
}
