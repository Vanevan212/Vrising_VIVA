using System;
using System.Collections.Generic;
using System.Globalization;
using Progenitor.Ui;

namespace Progenitor.Networking;
/// <summary>
/// JOINFLOW1: the row specs of the join screens, game-free so the geometry and the keys have tests. Every
/// untrusted string (the message, mod names, the admins' reasons) goes into a cell, whose text the runtime
/// always escapes (<c>UiRichText.Literal</c>), so a message cannot carry markup.
/// </summary>
internal static class JoinFlowLayout
{
    internal const string MessageRow = "join-message";
    internal const string MessageReaderRow = "join-message-reader";
    internal const string CellText = "text";
    internal const string MessageFooterRow = "join-message-footer";
    internal const string SummaryRow = "join-summary";
    internal const string DontShowRow = "join-dont-show";
    internal const string CellCheck = "check";
    internal const string CellLabel = "label";
    internal const string RequiredHeadRow = "join-required-head";
    internal const string RecommendedHeadRow = "join-recommended-head";
    internal const string CellCount = "count";
    internal const string NoticeRow = "join-notice";
    internal const string ModsChangedRow = "join-mods-changed";
    internal const string CoreRefusedRow = "join-core-refused";
    internal const string CoreBodyRow = "join-core-body";
    internal const string ButtonUpdateProgenitor = "update-progenitor";
    internal const string FooterRow = "join-footer";
    internal const string CellAction = "action";
    internal const string CellName = "name";
    internal const string TrustErrorRow = "join-trust-error";
    internal const string ButtonsRow = "join-buttons";
    internal const string ButtonLeave = "leave";
    internal const string ButtonContinue = "continue";
    /// <summary>The message page's quiet "View mods" (offered only when the mods page would not follow Continue).</summary>
    internal const string ButtonViewMods = "view-mods";
    /// <summary>
    /// Whether the message page offers Leave: only before the player is in the world (a refused join or an install
    /// window), where it is the way out. In the world and in an admin's preview it is not drawn (requested 2026-10-06:
    /// "There shouldn't be a leave button here. It takes the player back to the title screen."); Continue closes the
    /// page and the game's own menu leaves.
    /// </summary>
    internal static bool OffersLeave(JoinFlowSession session)
    {
        return default !;
    }

    /// <summary>The message page's buttons: Leave (only before the world), View mods when offered, Continue.</summary>
    internal static List<DialogButton> MessageButtons(JoinFlowSession session)
    {
        return default !;
    }

    internal const string ButtonBack = "back";
    internal const string ButtonClose = "close";
    internal const string ButtonInstall = "install";
    // JOINFLOW2
    internal const string ButtonTsInstall = "ts-install";
    internal const string ButtonJoinNow = "join-now";
    internal const string ButtonRestart = "restart";
    internal const string ButtonLater = "later";
    internal const string ButtonCancel = "cancel";
    internal const string TsKeyChangedRow = "join-ts-key-changed";
    internal const string TsWarningRow = "join-ts-warning";
    internal const string ResultBodyRow = "join-result-body";
    internal const string RejoinStatusRow = "join-rejoin-status";
    internal const string RejoinRequiredHeadRow = "join-rejoin-required-head";
    internal const string RejoinRecommendedRow = "join-rejoin-recommended";
    internal static string RejoinSummaryRow(int i)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the Result page's title.</summary>
    internal static string ResultTitle(JoinResultOffer o)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the Result page's body (with the manual-start sentence when the relauncher cannot run).</summary>
    internal static string ResultBody(JoinResultOffer o)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the Result page's button keys, in order.</summary>
    internal static IReadOnlyList<string> ResultButtonKeys(JoinResultOffer o)
    {
        return default !;
    }

    internal static List<DialogButton> ResultButtons(JoinResultOffer o)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the Thunderstore confirmation's facts: the server, its key, then each package and version.</summary>
    internal static List<DialogFact> TsTrustFacts(JoinThunderstoreFacts t)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the "Use version X" warnings of a confirmation, one sentence each, or empty.</summary>
    internal static string TsWarnings(JoinThunderstoreFacts t)
    {
        return default !;
    }

    /// <summary>
    /// JOINFLOW2: the Rejoin page's body: <c>V Rising restarted to finish installing.</c> (after a restart; empty for Join
    /// now) while it runs — the status line under it is the one <c>Connecting to … 30%</c> —
    /// runs, then the outcome (<c>Joined …</c>, the failure, <c>Canceled.</c>, the password sentence). Live
    /// 2026-10-05: the body kept saying Connecting after the join.
    /// </summary>
    internal static string RejoinBodyText(JoinRejoinView v)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the required rows of the summary on one wrapped line (<c>Alpha: Ready · Beta: Still missing</c>).</summary>
    internal static string RejoinRequiredLine(RejoinSummary s)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the Rejoin page's status line with its percentage while it runs.</summary>
    internal static string RejoinStatus(JoinRejoinView v)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the Rejoin page's one button: Cancel while it runs, then Continue (joined) or Close.</summary>
    internal static DialogButton RejoinButton(JoinRejoinView v)
    {
        return default !;
    }

    /// <summary>The message box wraps this many lines at most; a longer message scrolls in a reader block.</summary>
    internal const int MaxBoxLines = 14;
    internal const float MessageFontSize = DialogLayout.BodyFontSize;
    internal const float LineHeight = DialogLayout.BodyLineHeight;
    internal const float ActionWidth = 170f;
    internal static string RequiredRow(string id)
    {
        return default !;
    }

    internal static string RecommendedRow(string key)
    {
        return default !;
    }

    /// <summary>Wrapped lines of the message at the box's width: each paragraph wraps on its own.</summary>
    internal static int MessageLines(string text, float width)
    {
        return default !;
    }

    /// <summary>True when the message fits the framed box (and so can tick live).</summary>
    internal static bool FitsBox(string text, float width)
    {
        return default !;
    }

    /// <summary>The framed message box: one wrapping cell on a solid band.</summary>
    internal static CellRowSpec MessageBox(string text, float width)
    {
        return default !;
    }

    /// <summary>A long message as a scrolling reader block (plain lines; drawn without markup).</summary>
    internal static CellRowSpec MessageReader(string text, float width)
    {
        return default !;
    }

    // ---- JOINLINKS1: the link confirmation and the mods page's section bands --------------------
    /// <summary>The link confirmation's full URL: pale blue, wrapping, as many lines as it needs (never cut).</summary>
    internal static CellRowSpec LinkUrl(string url, float width)
    {
        return default !;
    }

    /// <summary>
    /// A section's heading row on its band: the title in capitals in the section's heading color, the note
    /// (<c>4 of 6 ready</c>) at the right in its note color. The first row of the section.
    /// </summary>
    internal static CellRowSpec SectionHeading(string key, string title, string count, CellSection section, bool alone = false)
    {
        return default !;
    }

    // ---- CLIENTPOLICY2: "Not allowed on this server" inside the red band ---------------------------
    internal const string NotAllowedHeadRow = "join-notallowed-head";
    internal const string ChecksRow = "join-checks";
    internal static string NotAllowedRowKey(string id)
    {
        return default !;
    }

    internal const string NotAllowedGapRow = "join-notallowed-gap";
    /// <summary>
    /// The space above the sub-heading inside the red band (live 2026-10-05 it sat right under the last required row). The
    /// panel reserves at least a row's floor for it, and <see cref = "CellRowSpec.InSection"/> draws the band that tall.
    /// </summary>
    internal const float NotAllowedGap = 14f;
    /// <summary>The gap row before the sub-heading: a middle row of the red band with nothing in it.</summary>
    internal static CellRowSpec NotAllowedSpacer()
    {
        return default !;
    }

    /// <summary>
    /// The sub-heading inside the red band, drawn like a section heading (capitals, the heading color, the count at the
    /// right): <c>NOT ALLOWED ON THIS SERVER · 2 mods</c>. A middle row of the section.
    /// </summary>
    internal static CellRowSpec NotAllowedHeading(int count, bool last = false)
    {
        return default !;
    }

    /// <summary>The action cell's width: the longest caption a not-allowed row can show, at least <see cref = "ActionWidth"/>.</summary>
    internal static float NotAllowedActionWidth()
    {
        return default !;
    }

    /// <summary>The action cell of a not-allowed row: the wide button width while it has a button, else the ready-word width.</summary>
    internal static float NotAllowedActionWidthOf(JoinNotAllowedRow row)
    {
        return default !;
    }

    /// <summary>The width a not-allowed row's name and line get inside <paramref name = "width"/> (the action cell and padding taken off).</summary>
    internal static float NotAllowedTextWidth(JoinNotAllowedRow row, float width)
    {
        return default !;
    }

    /// <summary>
    /// A not-allowed row's drawn name and second line, fitted to <paramref name = "textWidth"/> as the required rows' are
    /// (live 2026-10-05 at 3840x1080: "Not allowed · It stays off until you…", "Progenitor API Validation …"): the lead
    /// (<c>Not allowed</c>, <c>Paused for this server</c>, <c>Turns off at restart</c>), then the version, then the short
    /// detail, each only while the whole line fits; a lead that alone is too long, and a long name, are cut with <c>…</c>.
    /// The readback's <c>line</c> keeps every part; the long "stays off" sentence is the Turn off and restart confirmation's.
    /// </summary>
    internal static void NotAllowedLine(JoinNotAllowedRow row, float textWidth, out string name, out string lead, out string note)
    {
        name = default !;
        lead = default !;
        note = default !;
    }

    /// <summary>True when every drawn part of the row fits its width (the readback's <c>fits</c>; a test asserts it).</summary>
    internal static bool NotAllowedFits(JoinNotAllowedRow row, float width)
    {
        return default !;
    }

    /// <summary>One not-allowed row: the name over its lead and note, then Pause for this server / Turn off and restart, or the resolved word.</summary>
    internal static CellRowSpec NotAllowed(JoinNotAllowedRow row)
    {
        return default !;
    }

    /// <summary>The same, fitted to <paramref name = "width"/> (the row's width in the band).</summary>
    internal static CellRowSpec NotAllowed(JoinNotAllowedRow row, float width)
    {
        return default !;
    }

    /// <summary>The section a mods-page row belongs to, with its last row's bottom rim.</summary>
    internal static CellRowSpec InSection(CellRowSpec row, CellSection section, bool last)
    {
        return default !;
    }

    /// <summary>The width a section row's cells get (its padding taken off both sides).</summary>
    internal static float SectionRowWidth(float width)
    {
        return default !;
    }

    /// <summary>One plain centered or left line (muted, warn, danger…), wrapping when long.</summary>
    internal static CellRowSpec Line(string key, string text, CellTone tone, float width, CellAlign align = CellAlign.Center, float fontSize = 15f)
    {
        return default !;
    }

    /// <summary>A section heading with a count at the right (<c>Required to join · 4 of 6 ready</c>).</summary>
    internal static CellRowSpec Heading(string key, string title, string count, float gapAbove = -1f)
    {
        return default !;
    }

    /// <summary>A switch and its caption on one row (the "don't show again" and trust boxes).</summary>
    internal static CellRowSpec Check(string key, string caption, bool on, float width, CellTone tone = CellTone.Normal)
    {
        return default !;
    }

    /// <summary>
    /// One required row: the name over its source, version line and tags (two lines), then its action — a
    /// steel button, or <c>✓ Ready</c> in the ok tone.
    /// </summary>
    internal static CellRowSpec Required(JoinRequiredRow row)
    {
        return default !;
    }

    /// <summary>Same, with the row's <c>New</c> / <c>Changed</c> tag (<see cref = "JoinShowPolicy.RowChanges"/>) leading its tags.</summary>
    internal static CellRowSpec Required(JoinRequiredRow row, string change)
    {
        return default !;
    }

    /// <summary>Same, fitted to <paramref name = "width"/> (the row's width in the popup).</summary>
    internal static CellRowSpec Required(JoinRequiredRow row, string change, float width)
    {
        return default !;
    }

    /// <summary>
    /// JOINFLOW2: the same with the row's install in the current batch: while it runs, and once it loaded or waits
    /// for the restart, its state (<c>Downloading 62%</c>, <c>Loaded</c>, <c>After restart</c>) stands where the
    /// button was; a refused row shows <c>Refused</c> there (it is not offered again this join) and leads its
    /// line with the reason; a failed row keeps its button (to try again) and leads its line with the reason.
    /// The tags follow what the install did (<see cref = "JoinText.TagsAfter"/>), not the catalog's prediction.
    /// </summary>
    internal static CellRowSpec Required(JoinRequiredRow row, string change, float width, JoinInstallRowState? state)
    {
        return default !;
    }

    private static CellRowSpec RequiredCore(JoinRequiredRow row, string change, float width)
    {
        return default !;
    }

    /// <summary>
    /// The action cell's width of a required row: <see cref = "ActionWidth"/>, or the Use Progenitor caption's width when it
    /// is longer (C4, live 2026-10-10: <c>Use Progenitor 2026.10.900</c> was cut to <c>Use Progenitor 2…</c> in 170 px).
    /// </summary>
    internal static float RequiredActionWidth(JoinRequiredRow row)
    {
        return default !;
    }

    /// <summary>
    /// C4, the Progenitor row's line (live 2026-10-10: <c>Newer than the server's · you have 2026.10.90…</c> hid the build
    /// the server needs): what it needs comes first; then the player's version, then the status lead, while they fit.
    /// </summary>
    private static void ProgenitorLine(JoinRequiredRow row, float noteWidth, ref string lead, out string note)
    {
        note = default !;
    }

    /// <summary>
    /// A required row's second line, fitted to <paramref name = "noteWidth"/>: the colored lead (the status of
    /// a row that needs attention, then the <c>New</c>/<c>Changed</c>/<c>Installed</c> tag) and the note
    /// (the version; then, while they fit, the source and the restart tag). A ready row keeps the full
    /// version line with its tags.
    /// </summary>
    internal static void AttentionLine(JoinRequiredRow row, string tag, float noteWidth, out string lead, out string note, out CellTone tone)
    {
        lead = default !;
        note = default !;
        tone = default !;
    }

    /// <summary>The version part of a row that needs attention: <c>needs 1.2</c>, <c>you have 1.1, needs 1.2</c>, <c>you have 1.3, server 1.2</c>.</summary>
    internal static string CompactVersion(JoinRequiredRow row)
    {
        return default !;
    }

    /// <summary>The source in a few words, longest first: <c>Thunderstore · Owner</c> then <c>Thunderstore</c>, <c>no download source</c>.</summary>
    internal static IReadOnlyList<string> ShortSources(JoinRequiredRow row)
    {
        return default !;
    }

    /// <summary>
    /// The mods page's buttons. Live 2026-10-04: "Install 0 mods" was drawn with nothing to install. The
    /// install button shows only when something can be installed; with every required mod ready the
    /// closing button reads Continue; ← Server message when the server has one.
    /// </summary>
    internal static List<DialogButton> ModsButtons(JoinFlowSession session)
    {
        return default !;
    }

    /// <summary>
    /// The line under the mods page's subtitle: <c>Installed 1 mod. You're ready to play.</c> when this join
    /// installed mods and everything is ready, else the lists-changed line when the page opened for a
    /// change, else empty.
    /// </summary>
    internal static string ModsChangedText(JoinFlowSession session)
    {
        return default !;
    }

    private static List<DialogButton> ModsButtonsCore(JoinFlowSession session)
    {
        return default !;
    }

    /// <summary>The status word a row that needs attention leads with: <c>Missing</c>, <c>Update needed</c>, <c>Newer than the server's</c>, <c>Server doesn't run it</c>.</summary>
    internal static string StatusWord(JoinRequiredRow row)
    {
        return default !;
    }

    /// <summary>One recommended row: its checkbox, the name over the admin's reason and its source, and <c>Installed</c>.</summary>
    internal static CellRowSpec Recommended(JoinRecommendedRow row, bool on)
    {
        return default !;
    }

    /// <summary>Same, with the row's <c>New</c> / <c>Changed</c> tag.</summary>
    internal static CellRowSpec Recommended(JoinRecommendedRow row, bool on, string change)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: the same with the row's install in the current batch, its state where <c>Installed</c> goes.</summary>
    internal static CellRowSpec Recommended(JoinRecommendedRow row, bool on, string change, JoinInstallRowState? state)
    {
        return default !;
    }

    private static CellRowSpec RecommendedCore(JoinRecommendedRow row, bool on, string change)
    {
        return default !;
    }

    /// <summary>A recommended row's state cell while it shows a word: the longest word's width.</summary>
    internal static float RecommendedActionWidth => default !;

    /// <summary>A recommended row's second line parts: the quoted reason, <c>Thunderstore · owner</c>, the version (each empty when absent).</summary>
    private static List<string> RecommendedNoteParts(JoinRecommendedRow row, out string reason, out string source, out string version)
    {
        reason = default !;
        source = default !;
        version = default !;
        return default !;
    }

    /// <summary>
    /// The recommended row's second line, most complete first (<see cref = "CellSpec.NoteChoices"/>): the reason, source and
    /// version; the reason and version; the reason alone, which is cut (keeping its closing quote) only at the row's edge.
    /// Without a reason: the source and version, then the source.
    /// </summary>
    internal static IReadOnlyList<string> RecommendedNoteChoices(string reason, string source, string version)
    {
        return default !;
    }

    /// <summary>
    /// The trust page's Server fact: the name, then the address when there is one (<c>1.2.3.4:9876</c>), or
    /// <c>via Steam</c> when the connection is a Steam relay identity. Live 2026-10-04: the raw relay id was
    /// shown in parentheses as if it were an address.
    /// </summary>
    internal static string ServerFact(string serverName, string host)
    {
        return default !;
    }
}

/// <summary>
/// JOINFLOW1: draws the join screens (<see cref = "JoinFlowClient"/>'s session) in the game's popup look — the
/// dialog chrome, the steel popup buttons and the game serif — and routes their buttons, Escape and the
/// dev bridge to the session. One panel at a time, rebuilt when the page or its facts change, disposed
/// (never hidden) when the screens close.
/// </summary>
internal static class JoinFlowPanel
{
    public const string PluginId = "progenitor";
    private static readonly object Owner;
    private static readonly OwnedPanel Owned;
    private static bool _installed;
    private static IDisposable? _escape;
    private static readonly List<IUiCellRow> RecommendedRows;
    private static IUiCellRow? _messageRow;
    /// <summary>JOINLINKS1: the long message's reader block (links are read back from it), or null.</summary>
    private static IUiCellRow? _readerRow;
    /// <summary>JOINLINKS1: the link confirmation drawn over the message page, or null.</summary>
    private static JoinLinkDialog? _link;
    /// <summary>JOINLINKS1: the section bands the mods page drew (row key to "red" / "green"), for the readback.</summary>
    private static readonly Dictionary<string, string> DrawnSections;
    private static bool _liveCountdown;
    private static double _nextTick;
    /// <summary>The server name the drawn title used, and when the name is checked again (once a second).</summary>
    private static string _drawnLabel;
    private static double _nextNameCheck;
    /// <summary>The server a page title names: the name this client knows now, else the model's, else the address.</summary>
    internal static string TitleLabel(JoinPageModel model)
    {
        return default !;
    }

    /// <summary>
    /// The message or mods page drawn with an address (or another name) while a better one is known now: redraw once so
    /// the title names the server.
    /// </summary>
    private static void RefreshTitleName()
    {
    }

    private static JoinPage _drawnPage;
    /// <summary>True while a screen is on show.</summary>
    public static bool IsOpen => default !;

    internal static void Install()
    {
    }

    internal static void Uninstall()
    {
    }

    private static void OnDenyReport(ModDenyReport report)
    {
    }

    /// <summary>The admin's Preview button: the message page as a player sees it now, from the settings as this client sees them.</summary>
    public static void OpenPreview()
    {
    }

    /// <summary>The player's "Server message" button on Progenitor's page: the message page again (and the mods page behind it).</summary>
    public static void ShowServerMessage()
    {
    }

    /// <summary>Progenitor's page, <b>View mods</b>: the joined server's mods page (required and recommended mods).</summary>
    public static void ShowServerMods()
    {
    }

    internal static bool TryOpenPreview()
    {
        return default !;
    }

    /// <summary>Redraw the current page (or close when the session closed).</summary>
    internal static void Redraw()
    {
    }

    private static void Drop()
    {
    }

    private static void Build(JoinFlowSession session)
    {
    }

    private static void BuildMessage(IUiPanel panel, JoinFlowSession session, float width)
    {
    }

    /// <summary>
    /// JOINLINKS1: "Open this link?" on the message page's panel: the body names the server's admins, then the
    /// exact URL that opens (pale blue, wrapping, never cut), the copy status, and Cancel / Copy link / Open in browser.
    /// </summary>
    private static void BuildLinkDialog(IUiPanel panel, JoinLinkDialog link, float width)
    {
    }

    private static void BuildMods(IUiPanel panel, JoinFlowSession session, float width)
    {
    }

    /// <summary>
    /// JOINFLOW2: the Thunderstore confirmation: the key-change line when this address's key changed, the warnings, Back
    /// and Install. (The red risk band went 2026-10-05 on request: the title already says the mods come from
    /// Thunderstore.)
    /// </summary>
    private static void BuildTsTrust(IUiPanel panel, JoinFlowSession session, float width)
    {
    }

    /// <summary>JOINFLOW2: Restart needed (Later / Restart and rejoin) or Ready to join (Later / Join now).</summary>
    private static void BuildResult(IUiPanel panel, JoinFlowSession session, float width)
    {
    }

    /// <summary>JOINFLOW2: Rejoining / Joining: the progress line, the summary when there is one, Cancel (then Continue or Close).</summary>
    private static void BuildRejoin(IUiPanel panel, JoinFlowSession session, float width)
    {
    }

    private static string Rendered(JoinSection? section, out bool live)
    {
        live = default !;
        return default !;
    }

    private static string Rendered(JoinSection? section, out bool live, out bool hasTime)
    {
        live = default !;
        hasTime = default !;
        return default !;
    }

    // Whether the message page on show draws "Times shown in your local time." (readback drawn.timesLine).
    private static bool _timesLine;
    // ---- the handlers every button and the bridge share ------------------------------------
    /// <summary>Press a screen button by its key (<see cref = "JoinFlowLayout"/>'s <c>Button*</c>). Returns what happened.</summary>
    internal static string Press(string button)
    {
        return default !;
    }

    /// <summary>JOINFLOW2: Restart and rejoin with the bridge's dry run (the record is written; nothing quits).</summary>
    internal static string Restart(bool dryRun)
    {
        return default !;
    }

    internal static string RowAction(string id)
    {
        return default !;
    }

    /// <summary>CLIENTPOLICY2: a "Not allowed on this server" row's action (Pause for this server, Turn off and restart).</summary>
    internal static string NotAllowedAction(string id)
    {
        return default !;
    }

    internal static string ToggleRecommended(string key)
    {
        return default !;
    }

    internal static string SetDontShowAgain(bool on)
    {
        return default !;
    }

    private static bool OnEscape()
    {
        return default !;
    }

    /// <summary>Escape on the screens (the bridge drives the same path as the key). Escape on the link confirmation cancels it.</summary>
    internal static string Escape()
    {
        return default !;
    }

    // ---- JOINLINKS1: links in the server message --------------------------------------------------
    /// <summary>
    /// Production: copy to the clipboard (the bridge's test clipboard while one is armed, never the player's).
    /// Tests replace it.
    /// </summary>
    internal static Func<string, bool> CopyToClipboard { get; set; }
    /// <summary>Production: <c>Application.OpenURL</c>. Tests replace it; it is only ever handed an http(s) URL.</summary>
    internal static Action<string> OpenUrl { get; set; }

    private static bool DefaultCopy(string text)
    {
        return default !;
    }

    private static void DefaultOpen(string url)
    {
    }

    /// <summary>The links of the message as drawn on the message page now (what <see cref = "OpenLink"/> indexes).</summary>
    internal static IReadOnlyList<UiTextLink> MessageLinks()
    {
        return default !;
    }

    /// <summary>A click on the message box or reader: the link TMP found under the pointer opens the confirmation.</summary>
    private static void ClickedLink(IUiCellRow row)
    {
    }

    /// <summary>
    /// Open the confirmation for the message's link <paramref name = "index"/> (the on-screen click and the
    /// bridge's <c>link_click</c>). Only on the message page.
    /// </summary>
    internal static string OpenLink(int index)
    {
        return default !;
    }

    /// <summary>A link confirmation button: <c>copy</c>, <c>cancel</c> or <c>open</c>.</summary>
    internal static string LinkButton(string button)
    {
        return default !;
    }

    private static string Act(Func<JoinFlowSession, string> action)
    {
        return default !;
    }

    // ---- frame ------------------------------------------------------------------------------
    private static double Now()
    {
        return default !;
    }

    /// <summary>
    /// Per frame, after the client's own frame steps (<see cref = "JoinFlowClient.FrameSteps"/>, subscribed
    /// separately): the deny panel's sweep, a panel hidden by someone else, and the live countdown once a second
    /// while the message page with a ticking <c>{reset}</c> is on show. Nothing else.
    /// </summary>
    internal static void OnFrame()
    {
    }

    /// <summary>The drawn rows, for the bridge (<c>join_ui read</c>): what is actually on screen.</summary>
    internal static Dictionary<string, object?> DescribeDrawn()
    {
        return default !;
    }

    private static string LiveWorldStamp()
    {
        return default !;
    }

    private static bool LiveInWorldReady()
    {
        return default !;
    }

    private static string? LoadedName(string id)
    {
        return default !;
    }

    /// <summary>The joined server's name as the Mods menu knows it (its folder on this PC, else its catalog), or empty.</summary>
    private static string? ConnectedServerName()
    {
        return default !;
    }

    /// <summary>
    /// Leave from the join screens. In a world (joined, or connected inside an install window) this is the
    /// game's own Leave: the production <c>ExitGame</c> view (the path the dev bridge's <c>disconnect</c>
    /// uses), which returns to the main menu. On the disconnect screen the client is already disconnected
    /// and the screens only close; the game's Back button returns to the menu.
    /// </summary>
    private static void LeaveToMenu()
    {
    }
}
