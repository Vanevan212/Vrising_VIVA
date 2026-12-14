using System;
using System.Collections.Generic;
using System.Globalization;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>INSTALLSIMPLE1: player-facing words of the Simple view and the view switch.</summary>
internal static class InstallSimpleCopy
{
    public const string ViewSimple = "Simple";
    public const string ViewAdvanced = "Advanced";
    public const string Explanation = "Simple chooses the client, server, or both from the mod's requirements and what's already installed. Confirmations show where changes apply. Use Advanced to manage each side separately.";
    public const string ShowUpdates = "Updates";
    public const string HeaderVersion = "Version";
    public const string HeaderStatus = "Status";
    /// <summary>
    /// Settings organization stage 8: the Simple toolbar's link to Progenitor's Server settings. The spec's <c>›</c> is drawn
    /// as <c>»</c>, the Latin-1 glyph the store link already uses: the game font is not known to have U+203A.
    /// </summary>
    public const string ServerSettingsLink = "Server settings \u00BB";
    /// <summary>SIMPLESCOPE1: the Simple drawer's muted note on a both-sides mod this player acts on only for this PC.</summary>
    public static string ServerHalfManaged(string server)
    {
        return default !;
    }

    /// <summary>SIMPLESCOPE1: the <c>Not changed</c> fact of a confirmation that leaves a side alone.</summary>
    public const string FactNotChanged = "Not changed";
    public const string ClientKeepsCopy = "This client: its copy stays as it is";
    public const string ClientHasNone = "This client: nothing is installed here";
    public static string ServerKeepsCopy(string server)
    {
        return default !;
    }

    public static string ServerAdminsManage(string server)
    {
        return default !;
    }

    /// <summary>F14: an admin's this-PC-only action on a both-sides mod the server has no copy of.</summary>
    public static string ServerHasNone(string server)
    {
        return default !;
    }

    /// <summary>F14: the same while nothing has said whether the server has a copy (or its copy is being removed).</summary>
    public static string ServerUnchanged(string server)
    {
        return default !;
    }
}

/// <summary>
/// INSTALLSIMPLE1 (decided 2026-10-04): the Simple view of the Install mods tab — one row per
/// mod (icon, Mod, Version, Status, one button), the Show chips All / Installed / Updates, the search
/// and the drawer. Advanced is the per-side screen unchanged; a view switch on the search row picks
/// between them and the choice is remembered in <c>[Mods] InstallView</c>. The Simple row is combined
/// from the same per-side decision the Advanced row draws (<see cref = "InstallSimpleRules"/>), and its
/// button runs the same flows and confirmations the side buttons do.
/// </summary>
internal sealed partial class InstallModsPane
{
    /// <summary>The toolbar's view switch: two chips at the left of the search row.</summary>
    public const string CellViewSimple = "view-simple";
    /// <inheritdoc cref = "CellViewSimple"/>
    public const string CellViewAdvanced = "view-advanced";
    /// <summary>
    /// Settings organization stage 8 (decision 7): the toolbar's <b>Server settings »</b> link, in Simple's server context
    /// row while connected (see <see cref = "ServerSettingsLinkShown"/>). Clicked with <c>widget_click label=simple-server/server-settings</c>.
    /// </summary>
    public const string CellServerSettings = "server-settings";
    /// <summary>Whether this player is an admin of the joined Progenitor server (live: the Server settings rows' fact). Not a gate for the Server settings link.</summary>
    internal Func<bool>? ServerSettingsAdminProbe { get; set; }
    /// <summary>Three homes: opens the Server tab (live: <c>ModsMenu.OpenServerTabFromLink</c>). Null: no link.</summary>
    internal Action? OpenServerSettings { get; set; }
    /// <summary>
    /// The link is drawn: the Simple view while connected, for every player there. The Server tab shows read-only access
    /// to a player who is not an admin and its own empty state on a server without Progenitor, so the link is not gated
    /// on admin (<see cref = "ServerSettingsAdminProbe"/> does not decide it).
    /// </summary>
    internal bool ServerSettingsLinkShown => default !;
    internal IUiCellRow? SimpleServerRow { get; private set; }

    /// <summary>
    /// The server context row's second line. <c>Remote management</c> only on the remote route; a connected server with a
    /// blocked route (no Progenitor, remote installs off, status pending, not an admin) names the route's reason instead.
    /// </summary>
    internal static string SimpleServerState(ServerRoute route, bool connected)
    {
        return default !;
    }

    private void BuildSimpleServerContext(IUiPanel panel)
    {
    }

    /// <summary>The link's cell: a key cap at the right of the search row.</summary>
    internal static CellSpec ServerSettingsLinkCell()
    {
        return default !;
    }

    /// <summary>The link was clicked: the Server tab (one place in the back/forward history).</summary>
    internal bool PressServerSettings()
    {
        return default !;
    }

    /// <summary>Readback <c>serverSettingsLink {shown, target, landing, label}</c> (the shape of the other link rows).</summary>
    internal Dictionary<string, object?> ServerSettingsLinkToWidget()
    {
        return default !;
    }

    /// <summary>Simple's Version column.</summary>
    public const float SimpleVersionWidth = 96f;
    /// <summary>Simple's status words (<c>↑ Update available</c>, <c>Removed at next start</c> on one line).</summary>
    public const float SimpleStatusWidth = 200f;
    /// <summary>Simple's one button: wide enough for its longest caption, so every row's button lines up.</summary>
    public static readonly float SimpleButtonWidth;
    // ---- The view and where it is remembered --------------------------------------------------
    /// <summary>
    /// Reads the remembered view (<c>[Mods] InstallView</c>). Null (tests, an older wiring): no view
    /// switch and the Advanced screen, exactly as before.
    /// </summary>
    internal Func<string?>? ViewProbe { get; set; }
    /// <summary>Writes the view the player picked (<see cref = "InstallViewSetting.ValueOf"/>).</summary>
    internal Action<string>? ViewSink { get; set; }

    private InstallView? _viewRead;
    /// <summary>The view on show. Read from the setting once per build; the switch sets it at once.</summary>
    internal InstallView View
    {
        get
        {
            return default !;
        }
    }

    internal bool IsSimple => default !;
    /// <summary>The switch is drawn whenever the view is remembered somewhere.</summary>
    internal bool ViewSwitchShown => default !;

    /// <summary>
    /// The view switch was pressed: remember the view and rebuild the tab in it. An open confirmation
    /// is answered No first (it belongs to a row of the other view).
    /// </summary>
    public bool SetView(InstallView view)
    {
        return default !;
    }

    /// <summary>Readback <c>view {mode, stored, switchShown}</c>.</summary>
    internal Dictionary<string, object?> ViewToWidget()
    {
        return default !;
    }

    // ---- Where Simple acts -------------------------------------------------------------------
    /// <summary>
    /// The server Simple points the per-side decision at: the connected server, else none (this PC
    /// only). The Advanced picker's choice is kept for Advanced and not used here.
    /// </summary>
    private static ServerPickEntry SimplePick(IReadOnlyList<ServerPickEntry> entries)
    {
        return default !;
    }

    /// <summary>
    /// Does a Simple button act on the connected server too? Only when connected and the existing
    /// Server target's route to that server is open: the remote route (the server authorized this
    /// player: on its admin list or adminauthed, and allowed) or the local-folder route (the joined
    /// server is this PC's configured folder, which the Server target installs to without admin).
    /// Without a picker (tests, an older wiring) only the remote route proves a connection.
    /// </summary>
    internal bool SimpleActsOnServer
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// SIMPLESCOPE1 (project rule, 2026-10-07): what Simple acts on, with the reason: <c>all</c> (this PC and the connected
    /// server, for its admin on the remote route, or the joined server is this PC's folder) or <c>client-only</c> (not
    /// connected, or the connected server's route is not open to this player: its words).
    /// </summary>
    internal (string Scope, string Reason) SimpleScope
    {
        get
        {
            return default !;
        }
    }

    internal const string ScopeAll = "all";
    internal const string ScopeClientOnly = "client-only";
    /// <summary>SIMPLESCOPE1: this client is joined to a server (the picker's Connected entry, else a route block only a connection gives).</summary>
    internal bool ConnectedServerKnown
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// SIMPLESCOPE1: the Simple drawer's note on a both-sides mod Simple acts on only for this PC while joined: the server
    /// half is the admins'. Empty otherwise.
    /// </summary>
    internal string SimpleServerHalfNote(CatalogEntry entry)
    {
        return default !;
    }

    // ---- Which listings Simple shows -----------------------------------------------------------
    private HashSet<string>? _dependedOn;
    /// <summary>A library or dependency package (<see cref = "InstallLibraries"/>): Advanced only.</summary>
    internal bool IsLibrary(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Simple lists only listings for the current game update (when it is known), like Advanced's
    /// default <c>Current game update</c> filter, except a mod with a copy on a side Simple acts on,
    /// which stays listed so it can be updated or removed.
    /// </summary>
    internal const bool SimpleCurrentUpdateOnly = true;
    /// <summary>The Simple row of one listing (hidden ones carry their reason).</summary>
    internal InstallSimpleRow SimpleRowFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Listed in Simple at all (the chips' and the count's baseline).</summary>
    internal bool SimpleListed(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Shown in Simple now: listed, matching the search and the Show chip.</summary>
    internal bool SimpleVisible(CatalogEntry entry)
    {
        return default !;
    }

    internal static bool SimpleShowMatches(InstallSimpleRow row, InstallSimpleShow show)
    {
        return default !;
    }

    /// <summary>Simple's Show choice (per catalog for the process, like Advanced's filters).</summary>
    internal InstallSimpleShow SimpleShow => default !;

    public void SetSimpleShow(InstallSimpleShow show)
    {
    }

    /// <summary>The Show chips' counts: listings each choice would show with the search as it is.</summary>
    internal IReadOnlyDictionary<InstallSimpleShow, int> SimpleCounts()
    {
        return default !;
    }

    private IReadOnlyDictionary<InstallSimpleShow, int>? _lastSimpleCounts;
    // ---- Sort ------------------------------------------------------------------------------------
    /// <summary>
    /// Simple's order: Advanced's sorts for the columns Simple shows — Mod (A to Z), Released (newest
    /// first, the default) and Downloads (most first); undated or uncounted listings last either way.
    /// </summary>
    internal List<CatalogEntry> SimpleSorted(IReadOnlyList<CatalogEntry> entries)
    {
        return default !;
    }

    /// <summary>
    /// A click on a sortable Simple header, as in Advanced: a new column sorts in its natural direction,
    /// the sorted column reverses. Only Mod, Released and Downloads sort here.
    /// </summary>
    public void SimpleHeaderSort(string? key)
    {
    }

    internal string SimpleSortName => default !;
    internal string SimpleSortDirection => default !;

    // ---- Cells -----------------------------------------------------------------------------------
    /// <summary>The view switch: two chips, the current view on the selected gold face.</summary>
    internal List<CellSpec> ViewSwitchCells()
    {
        return default !;
    }

    /// <summary>The Mod cell's two lines: the name over <c>one-liner · owner</c>.</summary>
    internal static string SimpleNameText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Simple's cell keys in order: expand, icon, Mod, Released, Downloads, Version, the status words and
    /// the one button. Released stays left of the right-aligned group; Downloads, Version, the status and
    /// the button pack from the right edge in that order, so the words sit immediately left of the button.
    /// </summary>
    public static readonly IReadOnlyList<string> SimpleKeys;
    /// <summary>One Simple row (see <see cref = "SimpleKeys"/>). Released and Downloads are Advanced's own cells.</summary>
    internal List<CellSpec> SimpleRowCells(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Advanced's column widths and narrow-pane drop order (Released, then Downloads; never the sorted one).</summary>
    private void ShapeSimple(List<CellSpec> cells)
    {
    }

    private static CellSpec SimpleStatusCell(InstallSimpleRow simple)
    {
        return default !;
    }

    private static CellSpec SimpleButtonCell(InstallSimpleRow simple)
    {
        return default !;
    }

    /// <summary>
    /// Simple's header: Mod (A to Z), Released (newest first), Downloads (most first), Version, and Status
    /// over the words and the button. Captions, widths and sort marks as in Advanced.
    /// </summary>
    internal List<CellSpec> SimpleHeaderCells()
    {
        return default !;
    }

    /// <summary>Simple's one filter row: the Show caption and its three chips with their counts.</summary>
    internal List<CellSpec> SimpleFilterCells()
    {
        return default !;
    }

    private CellSpec SimpleChip(string key, string caption, InstallSimpleShow show, IReadOnlyDictionary<InstallSimpleShow, int> counts)
    {
        return default !;
    }

    /// <summary>Selected: the gold face; <c>Updates</c> with matches: the amber attention rim.</summary>
    internal static CellTone SimpleChipTone(bool on, InstallSimpleShow show, int count)
    {
        return default !;
    }

    /// <summary>Build Simple's filter row and wire its chips (the keys Advanced uses for the same choices).</summary>
    private void BuildSimpleFilters(IUiPanel panel)
    {
    }

    private void SyncSimpleChips()
    {
    }

    private void SyncSimpleChip(string key, string caption, InstallSimpleShow show, IReadOnlyDictionary<InstallSimpleShow, int> counts)
    {
    }

    /// <summary>Rewrite one Simple row's status and button in place (a button cell cannot appear here; the rebuild adds it).</summary>
    private void SyncSimpleCells(IUiCellRow row, CatalogEntry entry)
    {
    }

    /// <summary>Does the built Simple row have the button cell its decision now needs?</summary>
    private bool SimpleButtonFits(IUiCellRow row, CatalogEntry entry)
    {
        return default !;
    }

    // ---- The one button ------------------------------------------------------------------------
    /// <summary>The Simple install box acts on both sides already: no second "on both" yes.</summary>
    private bool _promptSimpleBoth;
    /// <summary>
    /// A Simple row's button: the side flows the Advanced buttons run. One side: that side's button.
    /// Both sides: Install / Update is the row's existing <c>Install on both</c> / <c>Update both</c>
    /// flow (one confirmation naming both targets); Uninstall, Cancel install and Cancel uninstall
    /// are the whole-row confirmations that name every half they reach.
    /// </summary>
    public bool OnSimpleClick(string key)
    {
        return default !;
    }

    private bool OpenWholePrompt(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>The open install box came from a Simple both-sides button.</summary>
    internal bool PromptIsSimpleBoth => default !;

    // ---- Readback ------------------------------------------------------------------------------
    /// <summary>
    /// Readback <c>listing.simple {kind, status, statusText, glyph, tone, button, buttonName, targets[],
    /// acted[], listed, hidden}</c>.
    /// </summary>
    internal Dictionary<string, object?> SimpleToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Readback of Simple's filter row: <c>filters {view, show, counts {all, installed, update}, rows}</c>.</summary>
    internal Dictionary<string, object?> SimpleFiltersToWidget()
    {
        return default !;
    }

    /// <summary>Readback <c>header.columns</c> in Simple.</summary>
    internal Dictionary<string, object?> SimpleColumnsToWidget()
    {
        return default !;
    }

    /// <summary>A short readback count, for logs and tests.</summary>
    internal string SimpleCountsText()
    {
        return default !;
    }
}
