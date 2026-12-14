using System;
using System.Collections.Generic;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>What the Install tab says about the mod list itself. Game-free.</summary>
internal sealed class InstallIndexView
{
    /// <summary>The surface the build draws (Ready: the list).</summary>
    public InstallPaneSurface Surface { get; init; }
    /// <summary>The last failed check (null after a success): the tooltip's words and the log's cause.</summary>
    public IndexProblem? Problem { get; init; }
    /// <summary>No list on show: the one centered line (<c>Connecting to Thunderstore…</c>, then <c>…still trying</c>).</summary>
    public string Message { get; init; }
    /// <summary>No list on show: a second, smaller line about the source (the stand-in, or the session fallback), or empty.</summary>
    public string SubLine { get; init; }
    /// <summary>A list on show: the small muted line over it (source and age, <c>Updated 2 hours ago</c>), or empty.</summary>
    public string StatusLine { get; init; }
    /// <summary>The hover text on the line (the cause and the raw error), or empty when there is nothing to explain.</summary>
    public string Tooltip { get; init; }
    /// <summary>The stand-in's <c>host:port</c> while it is the source, else null.</summary>
    public string? DevSource { get; init; }
    /// <summary>The stand-in refused, and this session uses thunderstore.io (the cfg is unchanged).</summary>
    public bool Fallback { get; init; }
    /// <summary>Several checks failed in a row; the tab says so (still quietly).</summary>
    public bool Loud { get; init; }
}

/// <summary>
/// INSTALLERR1 (user decision 2026-10-14: "in most cases the user just wants it to work, retry automatically, don't worry
/// about the buttons"): the Install tab never shows an error wall or a Retry button. While the tab is shown a failed check
/// is retried by itself (<see cref = "IndexAutoRetry"/>: 2 s, 5 s, 10 s, 30 s, then every 60 s), and at once when the tab is
/// opened, the network comes back or the source changes. With no list it reads <c>Connecting to Thunderstore…</c>, and
/// only after several failures <c>Can't reach Thunderstore right now; still trying</c>, the cause and the raw error in its
/// tooltip and the log. A list on show stays, under one small muted age line. A local stand-in that refuses is left for
/// thunderstore.io for the session, without touching the cfg.
/// </summary>
internal sealed partial class InstallModsPane
{
    internal const string IndexStatusKey = "install-index-status";
    internal const string IndexLineKey = "install-index-line";
    internal const string IndexSubKey = "install-index-sub";
    internal const string CellIndexText = "text";
    public const string DetailsTooltipTitle = "Details";
    /// <summary>The centered line's top margin, size and column; the sub line's and the status line's size (canvas units).</summary>
    internal const float StateBlockTop = 96f;
    internal const float StateLineSize = GameArt.GameSettingsLook.DetailsBodyText;
    internal const float StateLineMaxWidth = 640f;
    internal const float StateSubSize = 16f;
    internal const float StatusLineSize = 16f;
    internal const float StatusLineRow = 24f;
    /// <summary>The stand-in's <c>host:port</c> while it is the source (tests set it; default <see cref = "IndexProblem.DevSourceNow"/>).</summary>
    internal Func<string?>? DevSourceProbe { get; set; }
    /// <summary>The session fell back from the stand-in (tests set it; default <see cref = "ThunderstoreMirror.SessionFallbackActive"/>).</summary>
    internal Func<bool>? FallbackProbe { get; set; }
    /// <summary>The effective index URL now (tests set it; default <see cref = "IndexProblem.SourceUrlNow"/>).</summary>
    internal Func<string>? SourceUrlProbe { get; set; }
    /// <summary>The Install tab is on screen (the Mods menu's; default: the pane was built). Automatic retries run only then.</summary>
    internal Func<bool>? TabShownProbe { get; set; }
    /// <summary>
    /// The index source changed under this pane (the stand-in refused and the session fell back): the Mods menu follows it,
    /// posted to its next main-thread turn, never inside the result's own call.
    /// </summary>
    internal Action? SourceChangedHook { get; set; }

    private IndexProblem? _problem;
    private DateTime? _indexStampUtc;
    private bool _indexFromCache;
    private string? _indexSource;
    private readonly IndexAutoRetry _autoRetry;
    private int _retryGeneration;
    private DateTime? _nextRetryUtc;
    private Action? _refreshIndex;
    private IUiCellRow? _indexStatus;
    private readonly List<IUiHandle> _indexBlock;
    private InstallIndexView? _lastIndexView;
    /// <summary>The failure the last check reported (null after a success).</summary>
    internal IndexProblem? IndexProblemShown => default !;
    /// <summary>The source URL of the list on show (null: not known).</summary>
    internal string? IndexSourceShown => default !;
    internal IndexAutoRetry AutoRetry => default !;
    /// <summary>When the next automatic retry is due (null: none planned).</summary>
    internal DateTime? NextRetryUtc => default !;
    /// <summary>The small status line over the list the last build drew (null: none).</summary>
    internal IUiCellRow? IndexStatusRow => default !;
    /// <summary>The centered rows the last build drew in place of the list (the line, the sub line).</summary>
    internal IReadOnlyList<IUiHandle> IndexBlockRows => default !;

    /// <summary>
    /// INSTALLERR1: a load the Mods menu runs itself has started (the new source's cache read off the main thread, then
    /// its check): the tab reads as connecting, not as "not loaded", until it reports.
    /// </summary>
    internal void NoteLoadStarted()
    {
    }

    /// <summary>An install flow is under way (download and check, the review, the write): the tab is not rebuilt for a source change.</summary>
    internal bool FlowActive => default !;

    private DateTime NowUtc()
    {
        return default !;
    }

    private string? DevSource()
    {
        return default !;
    }

    private bool Fallback()
    {
        return default !;
    }

    private string SourceUrl()
    {
        return default !;
    }

    private bool TabShown()
    {
        return default !;
    }

    /// <summary>
    /// The list on show belongs to another source than the current one (the dev URL was set or cleared, or the session fell
    /// back): it must not be shown. The Mods menu rebuilds the catalog for the new source.
    /// </summary>
    internal bool ShownFromOtherSource()
    {
        return default !;
    }

    /// <summary>Remember what a check says (called from <see cref = "NoteLoadResult(CatalogLoadResult)"/>).</summary>
    private void NoteIndexState(CatalogLoadResult result, string? sourceUrl, bool fromCache, bool keptCached, bool outstanding)
    {
    }

    /// <summary>Plan the next automatic retry after <paramref name = "delay"/>; it runs only while the tab is shown.</summary>
    private void ScheduleAutoRetry(TimeSpan delay)
    {
    }

    /// <summary>A planned retry is due: send it when the tab is shown and nothing is in flight. Returns what it did.</summary>
    internal string RunAutoRetry()
    {
        return default !;
    }

    /// <summary>
    /// Retry now when the last check failed: the tab was opened, the network came back, or the source changed. Cancels the
    /// planned retry; does nothing while a check is in flight. Returns what it did.
    /// </summary>
    internal string RetryNowIfFailing()
    {
        return default !;
    }

    /// <summary>What to say about the mod list now. Game-free; <paramref name = "nowUtc"/> words the list's age.</summary>
    internal InstallIndexView IndexView(bool thunderstoreEnabled, bool nexusEnabled, DateTime nowUtc)
    {
        return default !;
    }

    /// <summary>The small muted line over a list on show: one cell, 16 px, left-aligned with the rows' names.</summary>
    internal static CellRowSpec StatusRowSpec(string line)
    {
        return default !;
    }

    /// <summary>The centered line's column: <see cref = "StateLineMaxWidth"/>, never wider than the row.</summary>
    internal static float StateLineWidth(float rowWidth)
    {
        return default !;
    }

    /// <summary>A centered muted line in place of the list (wrapping in its column, as tall as its lines).</summary>
    internal static CellRowSpec CenteredLineSpec(string key, string line, float rowWidth, float fontSize, float gapAbove)
    {
        return default !;
    }

    /// <summary>The status line over a list on show (pinned above the restart bar and the column header).</summary>
    private void BuildIndexStatus(IUiPanel panel, InstallIndexView view)
    {
    }

    /// <summary>A surface other than the list: one centered muted line, and the source's line under it when there is one.</summary>
    private void BuildIndexSurface(IUiPanel panel, InstallIndexView view)
    {
    }

    /// <summary>Readback on the status line and the centered rows: <c>indexState {surface, message, statusLine, cause, …}</c>.</summary>
    private bool TryDescribeIndexRow(IUiHandle handle, out Dictionary<string, object?>? extra)
    {
        extra = default !;
        return default !;
    }

    internal Dictionary<string, object?> DescribeIndexState()
    {
        return default !;
    }
}
