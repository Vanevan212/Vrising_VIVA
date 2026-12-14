using System;
using System.Collections.Generic;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>
/// AUTOUPDATE1 (M6.1): the Install tab's update list, Simple and Advanced alike. Pinned above the column header while a
/// mod Progenitor installed has a newer version (and <b>Update mods</b> is not Off): a band <c>Updates · Checked 14:05 ·
/// 2 updates</c> with <b>Update all</b>, then one row per mod (at most <see cref = "MaxUpdateRows"/>; <b>Update all</b>
/// covers the rest) with <b>Update</b> and <b>Keep 1.2.0</b>, and kept mods with <b>Unpin</b>. The buttons run
/// <see cref = "ClientUpdates"/>, which goes through the same install pipeline as a listing's own Update.
/// </summary>
internal sealed partial class InstallModsPane
{
    internal const string UpdatesBandKey = "install-updates";
    internal const string UpdateRowPrefix = "install-update:";
    internal const string CellUpdatesText = "updates-text";
    internal const string CellUpdateAll = "update-all";
    internal const string CellUpdateText = "update-text";
    internal const string CellUpdateOne = "update";
    internal const string CellUpdateKeep = "keep";
    internal const int MaxUpdateRows = 4;
    internal const string UpdateResultKey = "install-update-result";
    /// <summary>The Install tab's line for the last automatic updates: <c>Updated automatically at 14:05: …</c>.</summary>
    internal static string AutoResultLine(UpdateNotice n)
    {
        return default !;
    }

    private IUiHandle? _updatesBand;
    private readonly List<(string Package, IUiHandle Row)> _updateRows;
    private string _updatesBuiltFor;
    /// <summary>What the update list last built from (the pane rebuilds when <see cref = "UpdatesStamp"/> moves).</summary>
    internal string UpdatesBuiltFor => default !;

    private static int _stampVersion;
    private static string _stampRun;
    private static long _stampSlowAt;
    private static string _stampSlow;
    private static string _stamp;
    /// <summary>
    /// The report version, the run state, the mode and what the connected server blocks: a change means the list needs a
    /// rebuild. Read every frame while the Install tab shows, so it is cached: the version and run state are compared each
    /// call, the mode and the connected server's rows at most once a second.
    /// </summary>
    internal static string UpdatesStamp()
    {
        return default !;
    }

    internal static string UpdateAllCaption(string runState, int count)
    {
        return default !;
    }

    /// <summary>The band's cells. Game-free.</summary>
    internal static List<CellSpec> UpdatesBandCells(string header, string caption)
    {
        return default !;
    }

    /// <summary>One mod's row cells. Game-free.</summary>
    internal static List<CellSpec> UpdateRowCells(UpdateItem item, string blocked = "")
    {
        return default !;
    }

    /// <summary>The rows the list shows: unpinned first, then kept, at most <see cref = "MaxUpdateRows"/>.</summary>
    internal static List<UpdateItem> UpdateRowsShown(UpdateReport report)
    {
        return default !;
    }

    /// <summary>Build the band and its rows (called by <c>Build</c> among the pinned top rows).</summary>
    private void BuildUpdateRows(IUiPanel panel)
    {
    }

    /// <summary>AUTOUPDATE5: Progenitor's own entry in the update list.</summary>
    internal const string ProgenitorRowKey = "install-update-progenitor";
    /// <summary>
    /// AUTOUPDATE5: the Progenitor row's cells. Game-free. <c>Progenitor 2026.10.12 → 2026.10.14</c>, then how it applies
    /// (automatically, or why not), with <b>Update</b> when a click may install it.
    /// </summary>
    internal static List<CellSpec> ProgenitorRowCells(SelfOffer offer, bool busy)
    {
        return default !;
    }

    private void BuildProgenitorRow(IUiPanel panel)
    {
    }

    /// <summary>AUTOUPDATE5: the Progenitor row's <b>Update</b> (bridge: <c>auto_update self_apply</c>).</summary>
    internal string PressUpdateProgenitor()
    {
        return default !;
    }

    /// <summary><b>Update all</b> (bridge: <c>widget_click label=install-updates/update-all</c>).</summary>
    internal string PressUpdateAll()
    {
        return default !;
    }

    /// <summary>One row's <b>Update</b>.</summary>
    internal string PressUpdateOne(string package)
    {
        return default !;
    }

    /// <summary>A row's <b>Keep x</b> / <b>Unpin</b>.</summary>
    internal string PressKeep(string package)
    {
        return default !;
    }

    /// <summary>The band's readback: <c>updates {header, count, button, rows[]}</c>.</summary>
    private Dictionary<string, object?> UpdatesBandWidget()
    {
        return default !;
    }

    /// <summary>One update row's readback: <c>update {…}</c>.</summary>
    private Dictionary<string, object?>? UpdateRowWidget(string key)
    {
        return default !;
    }
}
