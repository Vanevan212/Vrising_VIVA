using System;
using System.Collections.Generic;

namespace Progenitor.Ui;
/// <summary>
/// Three homes (docs/settings-organization.md, "Three homes (2026-10-06)"): the Server tab, and the left lists of
/// Preferences, Server and Progenitor's page. A left-list click scrolls the content to its group, opens it when it is a
/// closed drawer, and highlights the item; the highlight follows the scroll (<see cref = "TickSectionNav"/>). Each jump is a
/// place in the back/forward history (the tab and the group).
/// </summary>
public static partial class ModsMenu
{
    private static ServerTabPane? _serverPane;
    /// <summary>The left-list highlight per tab (Preferences, Server, and Mods for Progenitor's page).</summary>
    private static readonly Dictionary<ModsTab, SectionNavTracker> SectionTrackers;
    /// <summary>The left-list rows drawn for Preferences and Server: (row, tab, group).</summary>
    private static readonly List<(IUiCellRow Row, ModsTab Tab, string Group)> _sectionNavRows;
    /// <summary>SERVEREMPTY1: the Server tab's dimmed left-list rows in its empty states: (row, group). No highlight, no jump.</summary>
    private static readonly List<(IUiCellRow Row, string Group)> _dimmedNavRows;
    /// <summary>Tests only: the Last server facts (else none in tests; live: the file, Bootstrap and the join flow).</summary>
    internal static Func<Progenitor.Networking.LastServerFacts>? LastServerFactsForTests;
    /// <summary>Tests only: what the Last server Join does (else the join flow's reconnect, after closing the Mods window).</summary>
    internal static Func<Progenitor.Networking.LastServerRecord, string>? LastServerJoinForTests;
    /// <summary>A jump waiting for its tab's content to be drawn: (tab, group).</summary>
    private static (ModsTab Tab, string Group)? _sectionJump;
    /// <summary>What the last jump measured (readback <c>sectionJump</c> on <c>nav_state</c>).</summary>
    private static Dictionary<string, object?>? _sectionJumped;
    /// <summary>Progenitor's page reached at a group through its left list, until the Mods page changes.</summary>
    private static string _navModsGroupPlugin;
    private static string _navModsGroup;
    private static float _sectionOffsetSeen;
    private static SectionNavTracker TrackerFor(ModsTab tab)
    {
        return default !;
    }

    /// <summary>The groups the left list shows on <paramref name = "tab"/> now.</summary>
    internal static IReadOnlyList<string> SectionGroupsFor(ModsTab tab)
    {
        return default !;
    }

    private static SettingsScopeContext SafeServerContext()
    {
        return default !;
    }

    // ---- the Server tab ---------------------------------------------------------------------------
    /// <summary>Three homes: draw the Server tab — its left list of groups, then the content (<see cref = "ServerTabPane"/>).</summary>
    private static void BuildServerPanes()
    {
    }

    /// <summary>The Server tab after a server answer: rebuilt when what it draws changed, else re-evaluated in place.</summary>
    private static bool NoteServerTabScopeChanged(string reason)
    {
        return default !;
    }

    /// <summary>SERVEREMPTY1: the Last server row's facts now.</summary>
    private static Progenitor.Networking.LastServerFacts LastServerFactsNow()
    {
        return default !;
    }

    /// <summary>
    /// SERVEREMPTY1: the Last server row's <b>Join</b>: Join now's reconnect to the recorded server (the Joining page, or the
    /// game's password prompt for a server joined with a password). Once it started, the Mods window closes so the page or
    /// the prompt can be seen.
    /// </summary>
    private static string JoinLastServerFromTab(Progenitor.Networking.LastServerRecord record)
    {
        return default !;
    }

    /// <summary>The close reason when the Server tab's Last server Join starts a join.</summary>
    internal const string ReasonServerJoin = "server-join";
    // ---- the left lists ---------------------------------------------------------------------------
    /// <summary>
    /// SERVEREMPTY1: the Server tab's groups dimmed in its empty states: the left list's row look in the muted tone, a plain
    /// row (no hover, no click, never highlighted), keyed <c>nav/&lt;slug&gt;</c> as the live rows are.
    /// </summary>
    private static void AddDimmedNavRows(IUiPanel sidebar, IReadOnlyList<string> groups)
    {
    }

    /// <summary>Draw <paramref name = "tab"/>'s left-list rows (Preferences, Server), highlighted as the tracker says.</summary>
    private static void AddSectionNavRows(IUiPanel sidebar, ModsTab tab, IReadOnlyList<string> groups)
    {
    }

    /// <summary>
    /// Progenitor's groups under its entry in the Mods list (the Required group), shown while its page is open. The rows
    /// are list extras, so a kept list keeps them.
    /// </summary>
    private static void AddProgenitorNavRows(IUiPanel panel, float rowWidth)
    {
    }

    /// <summary>Show Progenitor's left-list rows only while its page is the one open, and paint the highlight.</summary>
    private static void RefreshProgenitorNavRows()
    {
    }

    /// <summary>Paint every left-list row of <paramref name = "tab"/> with its tracker's highlight.</summary>
    private static void PaintSectionNav(ModsTab tab)
    {
    }

    private static Dictionary<string, object?> NavRowReadback(ModsTab tab, string group)
    {
        return default !;
    }

    /// <summary>The <c>widget_read</c> extra of a Preferences or Server left-list row, or null.</summary>
    private static Dictionary<string, object?>? DescribeSectionNavRow(IUiHandle handle)
    {
        return default !;
    }

    // ---- jumps ------------------------------------------------------------------------------------
    /// <summary>
    /// A left-list click (or <c>mods_ui section</c>): scroll <paramref name = "tab"/>'s content to <paramref name = "group"/>,
    /// open it when it is a closed drawer, highlight the item. Selects the tab first when another is shown. The one
    /// per-frame observer records the place (the tab and the group).
    /// </summary>
    internal static bool JumpToGroup(ModsTab tab, string group)
    {
        return default !;
    }

    /// <summary>Progenitor's page's left list: open the page (the Required group too) and jump to <paramref name = "group"/>.</summary>
    internal static bool JumpToProgenitorGroup(string group)
    {
        return default !;
    }

    /// <summary>The heading <paramref name = "group"/> scrolls to on <paramref name = "tab"/>, or null when it is not drawn.</summary>
    private static IUiHandle? SectionHeading(ModsTab tab, string group)
    {
        return default !;
    }

    private static ModSettingsView? SectionView(ModsTab tab)
    {
        return default !;
    }

    /// <summary>
    /// After <paramref name = "tab"/>'s content is drawn: a jump waiting for it opens its drawer, highlights its item and
    /// scrolls its heading to the top on the next frame (when the layout has settled).
    /// </summary>
    private static void ConsumeSectionJump(ModsTab tab)
    {
    }

    /// <summary>A drawer opened or closed: the next frame works out the group at the top again.</summary>
    internal static void NoteSectionScrollMoved()
    {
    }

    /// <summary>The tab whose left list follows the scroll now, or null.</summary>
    private static ModsTab? SectionNavTab()
    {
        return default !;
    }

    /// <summary>
    /// Three homes, once a frame (from <see cref = "TickNavigation"/>): when the content's scroll offset moved, the group at
    /// the top of the view becomes the highlighted left-list item. One offset read per frame; the headings are measured only
    /// when it moved.
    /// </summary>
    internal static void TickSectionNav()
    {
    }

    /// <summary>The left-list group whose heading is at the top of <paramref name = "panel"/>'s view, or null.</summary>
    private static string? GroupAtTop(ModsTab tab, IUiPanel panel)
    {
        return default !;
    }

    /// <summary>
    /// <c>mods_ui section {tab?, group}</c>: the left-list click, by name or slug, on the given tab (default: the one shown).
    /// </summary>
    public static object SectionOp(string? tab, string? group)
    {
        return default !;
    }

    /// <summary>
    /// <c>mods_ui drawer {group, open?}</c>: toggle (or set) a drawer of the tab shown, as a click on its header does.
    /// </summary>
    public static object DrawerOp(string? group, bool? open)
    {
        return default !;
    }

    private static IEnumerable<string> DrawerNames(ModSettingsView view)
    {
        return default !;
    }

    /// <summary>The left lists and drawers for <c>mods_ui nav_state</c>: <c>sectionNav {tab, groups, highlighted, jumped, drawers, lastJump}</c>.</summary>
    internal static Dictionary<string, object?> SectionNavReadback()
    {
        return default !;
    }

    /// <summary>
    /// <c>widget_click label=nav/&lt;group&gt;</c> or <c>drawer/&lt;group&gt;</c> (a caption or a slug) as the row key the
    /// rows carry (<c>nav/&lt;slug&gt;</c>, <c>drawer-&lt;slug&gt;</c>); any other label unchanged.
    /// </summary>
    internal static string? NormalizeSectionLabel(string? label)
    {
        return default !;
    }

    /// <summary>Forget the left lists and the Server tab (the workspace closed, or Core unloads).</summary>
    private static void ResetSectionNav()
    {
    }
}
