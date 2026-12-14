using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>Empty / loading / error surfaces for the Install tab. Ready is the list view.</summary>
internal enum InstallPaneSurface
{
    Ready = 0,
    NoSourceEnabled = 1,
    IndexNotLoaded = 2,
    Loading = 3,
    Error = 4,
}

/// <summary>On-demand README fetch state for the opened drawer. Not per-frame.</summary>
internal enum ListingDocState
{
    Idle = 0,
    Loading = 1,
    Ready = 2,
    Unavailable = 3,
}

/// <summary>
/// Primary-action phase of the opened listing (DL1). Download/check is separate from
/// execution approval: <see cref = "Reviewing"/> holds an approval that a target change drops.
/// </summary>
internal enum InstallActionPhase
{
    Idle = 0,
    Downloading = 1,
    Inspected = 2,
    Reviewing = 3,
    Executing = 4,
    Done = 5,
    Failed = 6,
    Cancelled = 7,
}

/// <summary>The one install fact a row shows (LIST2): what its button says and how it reads back.</summary>
internal enum InstallListingState
{
    /// <summary>Not installed; the button offers Install.</summary>
    None = 0,
    /// <summary>Download, check or write in progress.</summary>
    Installing = 1,
    /// <summary>Loaded (or present) — nothing to do; installed mods link to the Mods tab.</summary>
    Installed = 2,
    /// <summary>Written to pending; loads at the next restart.</summary>
    Pending = 3,
    /// <summary>A newer listing than the installed one.</summary>
    Update = 4,
    /// <summary>A Thunderstore tool, not a plugin; never installable from here.</summary>
    Tool = 5,
    /// <summary>The planner refused; the exact reason sits under the button.</summary>
    Blocked = 6,
    /// <summary>
    /// INSTORD1: a loaded Progenitor-ledgered install whose files were just removed. The process
    /// still holds the assembly until it restarts, so the row says so rather than reading
    /// not-installed.
    /// </summary>
    Removed = 7,
    /// <summary>
    /// MODS2: the plugin loader (BepInExPack). Already installed by definition - Progenitor runs
    /// because of it - and Progenitor never writes <c>BepInEx/core</c>, so the row is disabled and
    /// counts as not installable, exactly like <see cref = "Tool"/>.
    /// </summary>
    Loader = 8,
    /// <summary>
    /// INSTALL2 item 4: installed, still loaded, and asked to go at the next start. The file is on
    /// disk with a <c>.uninstall</c> marker beside it; the row is orange, its one-liner says
    /// <see cref = "InstallModsCopy.UninstalledPendingLine"/> and its button offers
    /// <see cref = "InstallModsCopy.Reactivate"/>.
    /// </summary>
    PendingUninstall = 9,
    /// <summary>
    /// REMOTEINST1 per-side status: a declared both-sided mod missing a half, or with the two halves
    /// at different versions. The button (if any) installs or updates the missing or older half.
    /// </summary>
    Sides = 10,
}

/// <summary>
/// INSTALL2 item 3: the y/n confirmation open under one row. One per pane at a time; the kind is
/// decided by the row's state when the button was pressed, never by the button's caption.
/// </summary>
internal enum InstallPromptKind
{
    None = 0,
    /// <summary><c>Install &lt;name&gt; &lt;version&gt;?</c> — the only install confirmation; the target comes from the setting.</summary>
    Install = 1,
    /// <summary><c>Uninstall &lt;name&gt; &lt;version&gt;?</c></summary>
    Uninstall = 2,
    /// <summary><c>Keep &lt;name&gt; installed?</c> — the Reactivate confirmation.</summary>
    Reactivate = 3,
    /// <summary><c>Cancel installing &lt;name&gt;?</c> — a pending install that has not loaded.</summary>
    CancelInstall = 4,
}

/// <summary>One target-control choice. Absent when the local server is not configured.</summary>
internal readonly struct InstallTargetChoice
{
    public InstallTargetChoice(InstallTarget target, string caption, bool available)
    {
    }

    public InstallTarget Target { get; }
    public string Caption { get; }
    public bool Available { get; }
}

/// <summary>Player-facing copy of the Install list view (LIST2). Game-free constants; no hash, tier or framework wording.</summary>
internal static class InstallModsCopy
{
    // ---- Toolbar and filters ---------------------------------------------------------
    public const string SearchPlaceholder = "Search mods";
    public const string SideCaption = "Side";
    public const string NoRestartChip = "No restart needed";
    /// <summary>INSTALLFILTERS1: "Current game update (Oakveil)" (was "Current update").</summary>
    public const string CurrentUpdateChip = "Current game update";
    // INSTALLFILTERS1: the Show group (single choice, each with its match count) and the Only group.
    public const string ShowCaption = "Show";
    public const string OnlyCaption = "Only";
    public const string ShowAll = "All";
    public const string ShowInstalled = "Installed";
    public const string ShowMissing = "Missing a side";
    public const string ShowUpdate = "Needs update";
    /// <summary><c>Missing a side 2</c>: a Show chip's caption with its count.</summary>
    public static string ShowChipCaption(string caption, int count)
    {
        return default !;
    }

    // The one-line summary: "Showing 12 · missing a side · client mods · current game update only".
    public const string SummaryShowing = "Showing";
    public const string SummaryInstalled = "installed";
    public const string SummaryMissing = "missing a side";
    public const string SummaryUpdate = "needing an update";
    public const string SummaryClient = "client mods";
    public const string SummaryServer = "server mods";
    public const string SummaryBoth = "mods for both sides";
    public const string SummaryNoRestart = "no restart needed";
    public const string SummaryCurrent = "current game update only";
    public const string SummaryMatching = "matching";
    public const string ClearFilters = "Clear filters";
    public const string Listings = "listings";
    public const string Listing = "listing";
    public const string Filtered = "filtered";
    public const string Shown = "shown";
    public const string Descriptions = "descriptions";
    // ---- Header ----------------------------------------------------------------------
    public const string HeaderMod = "Mod";
    public const string HeaderAuthor = "Author";
    public const string HeaderSide = "Side";
    public const string HeaderVersion = "Version";
    public const string HeaderReleased = "Released";
    /// <summary>INSTALLCOLS1: when this machine installed the mod (see <see cref = "InstallTimes"/>).</summary>
    public const string HeaderInstalled = "Installed";
    public const string HeaderDownloads = "Downloads";
    /// <summary>INSTALLCOLS1: the Status column — the state text and the one button, right-aligned.</summary>
    public const string HeaderStatus = "Status";
    /// <summary>INSTALLSIDES1: the Client column (this game's copy); the Server column's caption names the picked server.</summary>
    public const string HeaderClient = "Client";
    /// <summary>INSTALLSIDES1: the drawer's own close button, at its top.</summary>
    public const string Collapse = "Collapse";
    /// <summary>INSTALLSIDES2 item 4: the README reader window's dismissal.</summary>
    public const string ReaderClose = "Close";
    // LIMITS1: the confirmation's side-only and both-sides answers.
    public const string PromptYesClientOnly = "Yes, client only";
    public const string PromptYesServerOnly = "Yes, server only";
    public const string PromptYesInstallBoth = "Yes, install on both";
    public const string PromptYesUpdateBoth = "Yes, update both";
    public const string BothNoServer = "No server is picked, so only this client is installed.";
    public const string BothPrivateGames = "The private games this client hosts load this client's copy.";
    public const string BothAdminOnly = "Only a server admin can install it on the server.";
    public const string BothOtherSideBlocked = "The other side cannot be installed from here.";
    /// <summary>INSTALLSIDES1: the expand button's hover text and readback.</summary>
    public const string ExpandTooltip = "Show details";
    /// <inheritdoc cref = "ExpandTooltip"/>
    public const string CollapseTooltip = "Hide details";
    /// <summary>INSTALLSIDES1: the author line under a listing's name.</summary>
    public const string ByPrefix = "by ";
    /// <summary>INSTALLSIDES1: the toolbar's label before the server picker.</summary>
    public const string ServerPickerLabel = "Server";
    /// <summary>INSTALLSIDES1: the picker dialog marks the server in effect with this (Latin-1, in every game font).</summary>
    public const string PickedMark = "» ";
    /// <summary>INSTALLSIDES1: a picked folder this pane has no way to make the configured one.</summary>
    public const string PickerCannotApply = "This server folder cannot be chosen here; set it under Configuration.";
    /// <summary>INSTALLSIDES1: the picker dialog's way out without a change.</summary>
    public const string PickerCancel = "Close";
    /// <summary>INSTALLSIDES1: the drawer's facts.</summary>
    public const string FactLatest = "Latest version";
    /// <inheritdoc cref = "FactLatest"/>
    public const string FactReleased = "Released";
    /// <inheritdoc cref = "FactLatest"/>
    public const string FactSide = "Side";
    /// <inheritdoc cref = "FactLatest"/>
    public const string FactInstalledHere = "Installed here";
    /// <inheritdoc cref = "FactLatest"/>
    public const string FactNsfw = "NSFW content";
    /// <summary>The <c>NSFW content</c> fact's value: whose flag it is.</summary>
    public const string NsfwFlagged = "Flagged by the author";
    /// <summary>The <c>Installed here</c> fact of a listing this machine does not have.</summary>
    public const string NotInstalledHere = "Not on this PC";
    /// <summary>The <c>Side</c> fact's words.</summary>
    public const string SideFactClient = "Client (this game)";
    /// <inheritdoc cref = "SideFactClient"/>
    public const string SideFactServer = "Server";
    /// <inheritdoc cref = "SideFactClient"/>
    public const string SideFactBoth = "Client and server";
    /// <inheritdoc cref = "SideFactClient"/>
    public const string SideFactUnknown = "Unknown until checked";
    /// <inheritdoc cref = "SideFactClient"/>
    public const string SideFactTagged = " (from its Thunderstore tags)";
    /// <summary>The <c>Side</c> fact for a listing.</summary>
    public static string SideFact(PackageSide side, bool fromTags)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: the note under a listing's name when it does not carry the current update's tag
    /// (<c>Built for Gloomrot</c>). Nothing is shown when it does. It replaces the old Update column,
    /// which said the current tag on every row.
    /// </summary>
    public const string BuiltForPrefix = "Built for ";
    /// <summary>INSTALLCOLS1: the same note for a listing that carries no update tag at all.</summary>
    public const string NoUpdateTag = "No update tag";
    // ---- The primary action ----------------------------------------------------------
    public const string InstallRestart = "Install · restart";
    /// <summary>
    /// UI polish (2026-10-01): the Install button says where the mod goes; the restart a write owes is
    /// shown by the Status label after it (<c>Pending game restart</c> / <c>Pending server restart</c>).
    /// </summary>
    public const string InstallOnServer = "Install on server";
    /// <inheritdoc cref = "InstallOnServer"/>
    public const string InstallOnBoth = "Install on both";
    /// <inheritdoc cref = "InstallOnServer"/>
    public const string UpdateOnServer = "Update on server";
    /// <inheritdoc cref = "InstallOnServer"/>
    public const string UpdateOnBoth = "Update on both";
    /// <inheritdoc cref = "InstallOnServer"/>
    public const string UpdateHere = "Update";
    /// <summary>
    /// F20: the pending action row's button when a server restart applies the changes. It asks the
    /// server to save and stop; nothing in Progenitor starts it again by itself, so it does not say
    /// "Restart".
    /// </summary>
    public const string StopServerToApply = "Stop server to apply";
    /// <summary>F20: the same button while the request is in flight (disabled).</summary>
    public const string StoppingServer = "Stopping…";
    /// <summary>F20: the stop confirmation's heading, <c>Stop Name?</c>.</summary>
    public static string StopServerHeading(string name)
    {
        return default !;
    }

    public const string StopServerYes = "Save and stop";
    public const string StopServerNo = "Cancel";
    public const string StopServerClose = "Close";
    public const string StopServerNote = "The server saves the world, then quits. Everyone on it is disconnected, you included.";
    public const string StopFactServer = "Server";
    public const string StopFactPlayers = "Players online";
    public const string StopFactStartsAgain = "Starts again";
    /// <summary>F20: what the client cannot know is said, not guessed.</summary>
    public const string PlayersUnknown = "Unknown: this client cannot see who is connected there.";
    public const string PlayersNone = "None that this client can see.";
    /// <summary>At most this many names are listed in the confirmation; the rest are counted.</summary>
    public const int PlayersListed = 6;
    /// <summary>
    /// F20: <c>3 (this client's list, you included): A, B, C</c>. The client world's <c>User</c>
    /// entities are what it knows; they include this player.
    /// </summary>
    public static string PlayerCounter(System.Collections.Generic.IReadOnlyList<string>? names)
    {
        return default !;
    }

    /// <summary>F20: how a local dedicated server starts again. Progenitor does not start it by itself.</summary>
    public const string StartsAgainLocal = "Not by itself. Start it with Start server under Preferences › Local server, or the way you usually start it.";
    /// <summary>F20: how a connected (remote) server starts again.</summary>
    public const string StartsAgainRemote = "Not by Progenitor. Your host, panel or script starts it again.";
    /// <summary>The footer's tail after "Name stopped." on each route.</summary>
    public const string StoppedLocalTail = "Start it again with Start server under Preferences › Local server.";
    public const string StoppedRemoteTail = "Your host, panel or script starts it again.";
    /// <summary>
    /// F30 (live 2026-10-08): the configured local dedicated server that Progenitor can start again (Preferences › Local
    /// server › Start server) gets a real restart: the pending bar, the drawer and the confirmation say so.
    /// </summary>
    public const string StopAndStartAgain = "Save, stop and start again";
    /// <summary>F30: the confirmation's heading when Progenitor starts the server again, <c>Restart Name?</c>.</summary>
    public static string RestartServerHeading(string name)
    {
        return default !;
    }

    public const string StartsAgainByProgenitor = "Yes: Progenitor starts it again from its folder once it has stopped, and you can rejoin when it's back.";
    /// <summary>F30: the footer's tail after "Name stopped." while Progenitor starts it again.</summary>
    public const string StartingAgainTail = "Starting it again…";
    /// <summary>F30: the footer once Progenitor started the server again.</summary>
    public static string StartedAgainLine(string name)
    {
        return default !;
    }

    /// <summary>F30: the footer when the start after the stop failed: the reason, then the manual way.</summary>
    public static string StartAgainFailedLine(string name, string why)
    {
        return default !;
    }

    /// <summary>F20: the local route's stop needs a connection to that server running Progenitor; why not.</summary>
    public static string StopUnavailable(string reason)
    {
        return default !;
    }

    public const string RestartConnectedServer = "restart the connected server to apply.";
    public const string RestartBothConnected = "restart the game and the connected server to apply.";
    public const string Install = "Install";
    public const string Installing = "Installing…";
    public const string Installed = "Installed";
    public const string InstalledPending = "Installed · restart to load";
    public const string UpdateRestart = "Update · restart";
    /// <summary>INSTALLCOLS1: a Thunderstore tool's state text; it has no button.</summary>
    public const string ToolNotPlugin = "Tool, not a plugin";
    /// <summary>INSTALLCOLS1: the Status column's text for an install still waiting in <c>progenitor-pending/</c>.</summary>
    public const string StatusPendingLoad = Progenitor.Install.InstallStatusLabels.PendingGameRestart;
    /// <summary>INSTALLCOLS1: the Status column's text for a mod that goes at the next start (ledgered or not).</summary>
    public const string StatusRemovedAtNextStart = Progenitor.Install.InstallStatusLabels.RemovalPendingGameRestart;
    /// <summary>INSTALLCOLS1: the Status column's text for INSTORD1's removed-but-still-loaded row.</summary>
    public const string StatusRemovedStillLoaded = Progenitor.Install.InstallStatusLabels.RemovalPendingGameRestart;
    /// <summary>
    /// INSTALL2 item 2: the mock's small <c>new</c> tag beside <see cref = "Installed"/>, for a mod
    /// this session hot loaded.
    ///
    /// <para>INSTALLUX2 item 2 retired it — the user: "Let's get rid of the install new features.
    /// Just change it to an uninstall button." No caption carries the tag any more; the constants
    /// stay only so the <c>listing.newTag</c> readback key can keep saying false.</para>
    /// </summary>
    public const string NewTag = " · new";
    /// <inheritdoc cref = "NewTag"/>
    public const string InstalledNew = Installed + NewTag;
    /// <summary>
    /// INSTALLUX2 item 2: an installed row's own button. The row states what it IS (the status
    /// word beside it) and offers the one thing left to do.
    /// </summary>
    public const string Uninstall = "Uninstall";
    /// <summary>
    /// INSTALLUX2 item 2: the button of a row whose install is still only a pending file.
    /// INSTALLCOLS1: says what it cancels (user, 2026-09-29: "maybe cancel should be cancel uninstall").
    /// </summary>
    public const string CancelInstallButton = "Cancel install";
    /// <summary>REMOTEINST1: the button of a row whose server step is still downloading or verifying.</summary>
    public const string CancelRemote = "Cancel";
    /// <summary>REMOTEINST1: the short Status words of a server install that failed; the reason sits in the drawer.</summary>
    public const string RemoteFailedStatus = "Server install failed";
    /// <summary>REMOTEINST1: the confirmation body of a remote install.</summary>
    public const string RemoteInstallBody = "Installs on the server you are connected to. The server downloads it from Thunderstore itself; " + "a hot-loadable Progenitor mod loads now, anything else at the next server restart.";
    /// <summary>REMOTEINST1: the same, for an update of a server copy.</summary>
    public const string RemoteUpdateBody = "Updates the copy on the server you are connected to. The server downloads the new version from Thunderstore itself.";
    /// <summary>REMOTEINST1: the uninstall body of a server copy (remote route).</summary>
    /// <summary>SRVUNINST1: the Client cell's words for a copy in <c>progenitor-reload</c> that no ledger lists (FWALLOW1).</summary>
    public const string InReloadFolder = "in progenitor-reload";
    /// <summary>LOCALONLY1: the Server cell of a listing only this PC's local test source carries, on the remote route.</summary>
    public const string LocalOnlyServerWord = "Local test source only: the server can't fetch it";
    /// <summary>LOCALONLY1: the sentence that says why no server half is installed or offered.</summary>
    /// <summary>F16: the drawer line for a listing the connected server installs from its own local test source.</summary>
    public static string ServerLocalSourceSentence(string version)
    {
        return default !;
    }

    public const string LocalOnlyServerSentence = "This listing comes from this PC's local test source ([Install] LocalIndexPath); the connected server can't fetch it, so only this client's copy is installed.";
    /// <summary>SRVUNINST1 review: the lead of a whole-row box's sentence about this client's copy that no ledger lists.</summary>
    public const string ThisClientCopy = "This client's copy: ";
    /// <summary>The same copy when nothing here removes it.</summary>
    public const string ThisClientCopyStays = "This client's copy stays.";
    /// <summary>SRVUNINST1 review: the uninstall box's fact label for this client's copy no ledger lists.</summary>
    public const string FactThisClient = "This client";
    /// <summary>That fact's value when nothing here removes the copy.</summary>
    public const string ThisClientCopyStaysValue = "Stays: nothing here can remove this copy.";
    public const string RemoteUninstallBody = "Removes it from the server you are connected to. Only files Progenitor installed are removed.";
    /// <summary>INSTALLCOLS1: the button of a row that is removed at the next start. Never a bare "Cancel".</summary>
    public const string CancelUninstall = "Cancel uninstall";
    /// <summary>
    /// INSTALL2 item 2: the button of an uninstalled-but-pending row. INSTALLCOLS1: the row's button
    /// now reads <see cref = "CancelUninstall"/>; this stays the action's label and the readback's
    /// <c>reactivate</c> action name, and the confirmation still asks "Keep … installed?".
    /// </summary>
    public const string Reactivate = "Reactivate";
    /// <summary>SETTINGS1 stage 3: the button that cancels a waiting next-start uninstall of a mod another tool installed.</summary>
    public const string PlainCancel = CancelUninstall;
    /// <summary>INSTALL2 item 2: the one-liner an uninstalled-but-pending row shows in place of its description.</summary>
    public const string UninstalledPendingLine = "Uninstalled · removed at the next restart";
    /// <summary>MODS2: the loader row's caption. Disabled, and in the ok tone: it IS installed.</summary>
    public const string LoaderInstalled = "Installed · loader";
    /// <summary>MODS2: the loader row's drawer note.</summary>
    public const string LoaderNote = "The plugin loader is already installed; Progenitor never writes BepInEx/core.";
    public const string CannotInstall = "Cannot install";
    // ---- MANAGED1: installed, but not by this manager ------------------------------------
    /// <summary>
    /// MANAGED1: the muted, non-clickable label in the button slot of an installed row the install
    /// ledger does not name (copied by hand, deployed by a script, or installed by another mod
    /// manager). There is no Uninstall for such a row: the user's decision is that this menu only
    /// removes what it installed. Same width as <see cref = "InstallRestart"/>.
    /// </summary>
    public const string ManagedElsewhere = "Managed elsewhere";
    /// <summary>MANAGED1: the prefix of <see cref = "ManagedBy"/> when the other tool is known.</summary>
    public const string ManagedByPrefix = "Managed by ";
    /// <summary>
    /// MANAGED1: <c>Managed by &lt;tool&gt;</c> when the other manager is known and the caption is no
    /// wider than <see cref = "ManagedElsewhere"/>; <see cref = "ManagedElsewhere"/> otherwise.
    /// </summary>
    public static string ManagedBy(string? tool)
    {
        return default !;
    }

    /// <summary>MANAGED1: the drawer note of a row labeled <see cref = "ManagedElsewhere"/>.</summary>
    public const string ManagedElsewhereNote = "Installed outside the Progenitor mod manager (by hand, a script or another mod manager), " + "so it can't be uninstalled here. To remove it, delete its files from BepInEx/plugins or use " + "the tool that installed it.";
    /// <summary>MANAGED1: the line after <see cref = "ManagedElsewhereNote"/> that names the detected files.</summary>
    public const string ManagedElsewhereFilesPrefix = "Files: ";
    /// <summary>
    /// MANAGED1: <see cref = "ManagedElsewhereNote"/>, plus <c>Files: a, b</c> on a second line when the
    /// installed-state scan found this listing's files. Only the note when none are known.
    /// </summary>
    public static string ManagedElsewhereNoteFor(IReadOnlyList<string>? files)
    {
        return default !;
    }

    // ---- INSTORD1: Remove ------------------------------------------------------------
    public const string Remove = "Remove";
    public const string RemoveRestartToUnload = "Remove \u00b7 restart to unload";
    public const string RemovedPending = "Removed";
    public const string RemovedNeedsRestart = "Removed \u2014 still loaded until this process restarts";
    public const string RemoveFailed = "Nothing was removed";
    /// <summary>
    /// POLISH3 item A: the local server's half was on disk and the uninstall could not take it. Said
    /// out loud rather than reported as a success, which is what hid the live defect.
    /// </summary>
    public const string ServerHalfNotTaken = "The local server's copy could not be removed";
    public const string RestartRequired = "Restart required";
    public const string NoRestartNeeded = "No restart needed";
    /// <summary>
    /// Job LIST4 item 4. The two disclosure glyphs every caption in this pane uses, in one
    /// place: WGL4's BLACK RIGHT-POINTING POINTER (U+25BA) and BLACK DOWN-POINTING TRIANGLE
    /// (U+25BC). The small-triangle pair this pane used before — U+25B8 <c>▸</c> and U+25BE
    /// <c>▾</c> — is outside WGL4 and drew TMP's missing-glyph box on the live client
    /// (<c>More info ☐</c>), the same defect job LIST3 fixed for
    /// <see cref = "MenuPanelLayout.SortIndicator"/>.
    /// </summary>
     // Live 2026-09-12: U+25BA also drew as TMP's missing-glyph box in the game font, so the
    // expand marker is Latin-1 » (U+00BB), present in every font the game ships.
    public const string GlyphExpand = "»";
    /// <inheritdoc cref = "GlyphExpand"/>
    public const string GlyphCollapse = "▼";
    public const string ConfigureInMods = "Configure in Mods " + GlyphExpand;
    public const string TargetClient = "My client (and private games I host)";
    public const string TargetServer = "Server";
    public const string TargetBoth = "Both";
    public const string StaleWarnMark = "⚠ ";
    // ---- Drawer ----------------------------------------------------------------------
    public const string MoreInfo = "More info " + GlyphExpand;
    public const string LessInfo = "Less info " + GlyphCollapse;
    public const string ReadFullDescription = "Read full description";
    public const string FactDependencies = "Dependencies";
    public const string FactPackage = "Package";
    /// <summary>INSTORD2: the plugin GUID a prior inspection recorded, shown at rest without a download.</summary>
    public const string FactPlugin = "Plugin";
    public const string FactUpdateTag = "Update tag";
    public const string FactDownloads = "Downloads";
    public const string LoadsInClient = "my client";
    public const string LoadsInServer = "the server (private games I host, or a dedicated server)";
    public const string LoadsInBoth = "my client and the server";
    public const string LoadsInUnknown = "unknown until checked";
    public const string LoadsInPrefix = "loads in ";
    public const string StaleSuffix = " — may be incompatible with the current patch";
    public const string LoadingDescription = "Loading description…";
    public const string DescriptionUnavailablePrefix = "Full description unavailable";
    public const string NoDescription = "No description.";
    public const string ReadMoreOnThunderstore = "Read more on Thunderstore";
    public const int ReadmePlainCap = MarkdownPlain.DefaultMaxChars;
    public const string DependenciesNone = "none";
    public const string SizeUnknown = "unknown";
    public const string UpdatedUnknown = "unknown";
    public const string UpdateTagNone = "—";
    public const string Dash = "—";
    // ---- Pending bar and footer ------------------------------------------------------
    public const string RestartNow = "Restart now";
    public const string RefreshIndex = "Refresh index";
    public const string CloseMods = "Close Mods";
    public const string OverviewRefresh = "Overview / refresh";
    // ---- Surfaces --------------------------------------------------------------------
    public const string NoSourceEnabled = "No catalog source is enabled. Turn Thunderstore on under Configuration, or drop a pre-fetched index.";
    public const string IndexNotLoaded = "The package index is not loaded.";
    public const string Loading = "Loading the package index…";
    public const string ErrorRetry = "Retry";
    public const string NoMatchingListings = "No matching listings.";
    public const string TargetUnavailable = "Local server target is unavailable. Pending changes for it are blocked.";
    public const string DownloadCancelled = "Download canceled — nothing was written";
    // ---- Review copy kept for the planner's ApplyNow reason (AdmissionTests pin it) ----
    public const string MyClient = "My client";
    public const string LocalServerOnly = "Local server only";
    public const string Both = "Both";
    public const string ReviewInstallation = "Review installation";
    public const string TakesEffectAtRestart = "takes effect at next restart";
    public const string ApplyNowUnavailable = "Apply now: not yet available (executor)";
    /// <summary>
    /// HOT2: what an admitted apply-now install actually costs. The reloader scans
    /// <c>progenitor-reload/</c> once a second, so "seconds" is the observed cost of the write plus
    /// that scan — not a promise about the plugin's own load time.
    /// </summary>
    public const string NoRestartLoadsInSeconds = "no restart — loads in seconds";
    /// <summary>
    /// HOT4: the second drawer line of a mixed <c>Both</c> install — the client half is live, the
    /// local server's copy waits for that process's own next start. The sentence is INSTORD2's own
    /// server reason (<see cref = "InstalledState.PromotedServerReason"/>) said as a half.
    /// </summary>
    public const string ServerHalfPending = "Local server: installed, loads at its next start";
    /// <summary>HOT2: the folder an admitted confirm writes into, named in the review line.</summary>
    public const string ReloadFolderPrefix = "BepInEx/progenitor-reload/";
    public const string TargetPrefix = "Target: ";
    public const string ConfirmWrites = "Confirm writes ";
    /// <summary>The target caption of the review line.</summary>
    public static string TargetCaption(InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// The review line: <c>Review installation — Target: My client · takes effect at next restart ·
    /// Confirm writes BepInEx/progenitor-pending/index/x.dll</c>. Readback only on this tab.
    /// </summary>
    /// <param name = "executorAvailable">
    /// HOT2: the plan's <see cref = "InstallPlan.ExecutorAvailable"/>. With an apply-now decision AND an
    /// executor the line promises <see cref = "NoRestartLoadsInSeconds"/> and names the reload file the
    /// confirm writes. Without an executor an apply-now decision keeps the old honest sentence — the
    /// pending file and a restart — because that is what confirming would actually do.
    /// </param>
    public static string ReviewLine(InstallTarget target, InstallDecision decision, string? pendingFileName, bool executorAvailable = false)
    {
        return default !;
    }

    /// <summary>Toolbar count (LIST2): <c>N listings</c> at the defaults; <c>F listings filtered · M shown</c> when narrowed.</summary>
    public static string CountText(int shown, int filtered, bool atDefaults)
    {
        return default !;
    }

    /// <summary>The small toolbar text while READMEs fetch: <c>descriptions 12/296</c>; empty when idle or done.</summary>
    public static string DescriptionsText(bool running, int done, int total)
    {
        return default !;
    }

    /// <summary>The chip caption: <c>Current update (Oakveil)</c>; the bare label while the current update is unknown.</summary>
    public static string CurrentUpdateChipCaption(string? tag)
    {
        return default !;
    }

    /// <summary><c>Oakveil Update</c> → <c>Oakveil</c> for the chip and the Update column.</summary>
    public static string StripUpdateSuffix(string? tag)
    {
        return default !;
    }

    // ---- INSTALL2 item 3: the y/n confirmations --------------------------------------
    public const string PromptNo = "No";
    /// <summary>LOCALDETECT1 review: the server folder changed while the confirmation was open; nothing was written.</summary>
    public const string ServerFolderChanged = "The server folder changed while this box was open (you joined another server), so nothing was written. Open it again to act on the new server.";
    /// <summary>LOCALDETECT1 review: the install's target changed between the box and the write; nothing was written.</summary>
    public const string ServerTargetChanged = "Where this install goes changed after you confirmed it (the server connection changed), so nothing was written. Open it again to see where it goes now.";
    public const string PromptYesInstall = "Yes, install";
    public const string PromptYesUninstall = "Yes, uninstall";
    /// <summary>INSTALL2 item 6: the Yes of an uninstall that other installed mods depend on.</summary>
    public const string PromptYesUninstallAnyway = "Yes, uninstall anyway";
    public const string PromptYesKeep = "Yes, keep it";
    public const string PromptYesCancel = "Yes, cancel";
    /// <summary>
    /// INSTALLUX1 item 1: a refused install replaces the body with its reason and leaves one way out.
    /// There is nothing to say yes to, so the box drops <see cref = "PromptNo"/> and its Yes for this.
    /// </summary>
    public const string PromptClose = "Close";
    /// <summary>INSTALLUX1 item 1: <c>Cannot install — &lt;reason&gt;</c>, the refused body.</summary>
    public static string CannotInstallBody(string? reason)
    {
        return default !;
    }

    /// <summary>INSTALLUX1 item 2: the Configuration row's caption on the Install tab's own copy.</summary>
    public const string DefaultTargetLabel = "Default install target";
    /// <inheritdoc cref = "DefaultTargetLabel"/>
    public const string DefaultTargetHelp = "Where Install puts a mod. Follow the mod's side sends a server mod to the server and a client mod to your client. " + "Server means your configured local server folder when you are not connected or are connected to it, otherwise the " + "server you are connected to when you are its admin; with neither, a server mod installs to your client and the row says why.";
    /// <summary>The uninstall body of a hot-loaded mod: the reloader drops it with the file.</summary>
    public const string UninstallHotBody = "Unloads now; nothing to restart.";
    /// <summary>
    /// POLISH3 item A: the same mod with a downloaded copy still waiting on the local server. One Yes
    /// unloads the client's half and deletes that copy, so the body says both.
    /// </summary>
    public const string UninstallHotServerPendingBody = "Unloads now on the client and cancels the pending install on the local server.";
    /// <summary>
    /// POLISH3 item A: the same mod with a promoted copy the local server has loaded. That half
    /// cannot be taken from under a running server, so it is marked for its next start.
    /// </summary>
    public const string UninstallHotServerLoadedBody = "Unloads now on the client; removed from the local server at its next restart.";
    /// <summary>REQRULE3: the local server's reloader holds its copy too, so the one Yes unloads both now.</summary>
    public const string UninstallHotServerNowBody = "Unloads now on the client and on the local server; nothing to restart.";
    /// <summary>REQRULE3: the local server's copy alone, held by its reloader: removed now.</summary>
    public const string UninstallNowServerBody = "Removed from the local server now; its reloader unloads it, nothing to restart.";
    /// <summary>REQRULE3: the local server's reloader drops its copy now; this game's copy waits for its restart.</summary>
    public const string UninstallServerNowGameLaterBody = "Unloads now on the local server; removed from V Rising at its next restart, and it stays loaded on this game until then.";
    /// <summary>
    /// POLISH3 item A: the hot uninstall's body for the local server's half —
    /// <see cref = "InstalledState.HalfNone"/>, <see cref = "InstalledState.HalfPending"/> or
    /// <see cref = "InstalledState.HalfLoaded"/>. Live (deploy #74) the box promised "nothing to
    /// restart" while a server copy it never touched sat in <c>progenitor-pending/</c>.
    /// </summary>
    public static string UninstallHotBodyFor(string? serverHalf)
    {
        return default !;
    }

    /// <summary>The uninstall body of a loaded copy this process cannot drop: the client's half.</summary>
    public const string UninstallRestartBody = "Removed at the next restart of V Rising; it stays loaded until then.";
    /// <summary>The same sentence for a copy that only the local server holds (POLISH2 item 3).</summary>
    public const string UninstallRestartServerBody = "Removed at the next restart of the local server; it stays loaded until then.";
    /// <summary>The same sentence for a copy both processes hold (POLISH2 item 3).</summary>
    public const string UninstallRestartBothBody = "Removed at the next restart of V Rising and the local server; it stays loaded until then.";
    /// <summary>Both uninstall bodies end with this: nothing under <c>BepInEx/config</c> is touched.</summary>
    public const string SettingsKeptBody = "Your settings for it are kept.";
    public const string ReactivateBody = "Cancels the pending removal; nothing changes at the next restart.";
    public const string CancelInstallBody = "Cancels the pending install; the downloaded file is deleted.";
    /// <summary>INSTALL2 item 3: <c>Install CryptSnooze 2.0.4?</c></summary>
    public static string PromptInstallHeading(string name, string version)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 3: <c>Uninstall CryptSnooze 2.0.4?</c></summary>
    public static string PromptUninstallHeading(string name, string version)
    {
        return default !;
    }

    /// <summary>CONFIRMTARGET2: <c>Update RustyRepairs to 1.2.3?</c></summary>
    public static string PromptUpdateHeading(string name, string version)
    {
        return default !;
    }

    /// <summary>CONFIRMTARGET2: <c>Uninstall RustyRepairs?</c> — the version is in the facts.</summary>
    public static string PromptUninstallShortHeading(string name)
    {
        return default !;
    }

    /// <summary>CONFIRMTARGET2: the update confirmation's Yes.</summary>
    public const string PromptYesUpdate = "Yes, update";
    // ---- CONFIRMTARGET2: the confirmation's facts block -----------------------------------
    public const string FactMod = "Mod";
    public const string FactServer = "Server";
    public const string FactFolder = "Folder";
    public const string FactAddress = "Address";
    public const string FactAlsoOn = "Also on";
    public const string FactTakesEffect = "Takes effect";
    public const string FactRequires = "Requires";
    public const string FactSettings = "Your settings";
    public const string FactServerCopy = "Server copy";
    /// <summary>
    /// F6: the <c>Server</c> fact of the client cell's install box that also offers the server: which answer
    /// writes it (<c>Forms Test (only with Yes, install on both)</c>).
    /// </summary>
    public static string ServerOnlyWith(string server, string bothCaption)
    {
        return default !;
    }

    /// <summary>REQRULE6: the same with the server's kind: <c>Forms Test (on this PC; only with Yes, install on both)</c>.</summary>
    public static string ServerOnlyWith(ServerIdentity server, string bothCaption)
    {
        return default !;
    }

    /// <summary>F6: that box's <c>This client</c> fact: when this client's copy loads, which both answers install.</summary>
    public static string ThisClientBothAnswers(string effect)
    {
        return default !;
    }

    /// <summary>F6 follow-up: the Server cell box's <c>This client</c> fact when it also offers both: <c>Only with Yes, install on both</c>.</summary>
    public static string ClientOnlyWith(string bothCaption)
    {
        return default !;
    }

    public const string ThisGameValue = "This game";
    public const string LocalServerUnnamed = "Your local server";
    public const string ConnectedServerUnnamed = "The connected server";
    public const string EffectNow = "Now (hot-loaded)";
    public const string EffectGameRestart = "At the next game restart";
    public const string EffectServerRestart = "At the next server restart";
    public const string EffectBothRestart = "At the next game and server restart";
    public const string EffectMixed = "Now on this game; at the next server restart on the server";
    public const string EffectChecking = "Checking the package…";
    public const string EffectRemote = "Now if it hot-loads, else at the next server restart";
    /// <summary>F33: removing a server copy still waiting in its pending folder.</summary>
    public const string EffectRemoteCancelsPending = "Now (cancels the pending server install)";
    /// <summary>F33 (live 2026-10-08): the install box's <c>Source</c> fact for a listing the server's own local index offers.</summary>
    public const string FactSource = "Source";
    /// <summary>F33: <c>Night Garden's local test source (1.0.0)</c>.</summary>
    public static string ServerLocalSourceFact(string server, string version)
    {
        return default !;
    }

    public const string EffectUnloadNow = "Now (unloads)";
    public const string EffectUnloadNowCancelsServer = "Now; also cancels the pending server install";
    public const string EffectUnloadNowServerLater = "Now on this game; at the next server restart on the server";
    /// <summary>REQRULE3: this game's copy waits for its restart while the local server's reloader drops its copy now.</summary>
    public const string EffectGameRestartServerNow = "Now on the server; at the next game restart on this game";
    public const string SettingsKeptValue = "Kept";
    public const string RequiresInstalled = "installed";
    public const string RequiresAlongside = "will be installed alongside";
    public const string RequiresBlocks = "missing (blocks the install)";
    public const string NoteServerRestart = "The server must be restarted for this to load.";
    public const string NoteGameRestart = "The game must be restarted for this to load.";
    public const string NoteBothRestart = "The game and the server must be restarted for this to load.";
    public const string NoteRemovedServerRestart = "It stays loaded until the server restarts.";
    public const string NoteRemovedGameRestart = "It stays loaded until the game restarts.";
    public const string NoteRemovedBothRestart = "It stays loaded until the game and the server restart.";
    /// <summary><c>RustyRepairs 1.2.2 by iTestTeam</c>.</summary>
    public static string ModFactValue(string name, string version, string owner)
    {
        return default !;
    }

    /// <summary>The <c>Server</c> fact: the name, else what kind of server it is.</summary>
    public static string ServerFactValue(ServerIdentity server)
    {
        return default !;
    }

    /// <summary>
    /// REQRULE6 (user report 2026-10-08): which kind of server the <c>Server</c> fact names: the configured folder on this PC
    /// (its facts show the folder) or a remote one (its facts show the address).
    /// </summary>
    public static string ServerKindSuffix(ServerIdentity server)
    {
        return default !;
    }

    // ---- REQRULE6: where the action goes, in the title and the first fact ---------------------------
    public const string FactInstallsOn = "Installs on";
    public const string FactRemovesFrom = "Removes from";
    public const string ThisGameOnly = "This game only";
    public const string ServerOnly = "The server only";
    public const string ServerOnlyClientHasIt = "The server only — this game already has it";
    public const string ServerOnlyClientKeepsIt = "The server only — this game keeps its copy";
    public const string ServerOnlyNotThisGame = "The server only — not this game";
    /// <summary><c>this game</c>, <c>Progenitor Forms Test</c> or <c>this game and Progenitor Forms Test</c>: the object of "on" / "from".</summary>
    public static string TargetWords(bool client, bool server, string serverName)
    {
        return default !;
    }

    /// <summary><c>This game and Progenitor Forms Test</c>.</summary>
    public static string BothValue(string serverName)
    {
        return default !;
    }

    /// <summary>The Client cell's box that also offers both: <c>This game only, or this game and Name with Yes, install on both</c>.</summary>
    public static string ClientOrBothValue(string serverName, string bothCaption)
    {
        return default !;
    }

    /// <summary>The Server cell's box that also offers both: <c>Name only, or this game and Name with Yes, install on both</c>.</summary>
    public static string ServerOrBothValue(string serverName, string bothCaption)
    {
        return default !;
    }

    private static string Capital(string text)
    {
        return default !;
    }

    /// <summary><c>Install HotDemo 0.1.0 on Progenitor Forms Test?</c></summary>
    public static string PromptInstallHeadingOn(string name, string version, string target)
    {
        return default !;
    }

    /// <summary><c>Update RustyRepairs to 1.2.3 on this game?</c></summary>
    public static string PromptUpdateHeadingOn(string name, string version, string target)
    {
        return default !;
    }

    /// <summary><c>Uninstall RustyRepairs from this game and Progenitor Forms Test?</c></summary>
    public static string PromptUninstallHeadingFrom(string name, string target)
    {
        return default !;
    }

    /// <summary><c>Cancel installing RustyRepairs on Progenitor Forms Test?</c></summary>
    public static string PromptCancelInstallHeadingOn(string name, string target)
    {
        return default !;
    }

    /// <summary><c>Keep RustyRepairs installed on this game?</c></summary>
    public static string PromptReactivateHeadingOn(string name, string target)
    {
        return default !;
    }

    /// <summary>
    /// A <c>Requires</c> value: <c>ExampleCommandFramework 0.10.4 — installed on that server</c>,
    /// <c>… — will be installed alongside</c>, <c>… — missing (blocks the install)</c>.
    /// <paramref name = "where"/> is <see cref = "InstallSummary.WhereFound"/>'s place, or empty.
    /// </summary>
    public static string RequiresValue(string package, string version, bool present, bool blocks, string? where)
    {
        return default !;
    }

    /// <summary>
    /// CONFIRMTARGET1: a confirmation body that touches a server starts with the line naming it —
    /// <see cref = "ServerIdentity.ServerLine"/>, or <see cref = "ServerIdentity.BothLine"/> when this
    /// game is written too — then the body as before.
    /// </summary>
    public static string WithServerLine(string body, ServerIdentity? server, bool both)
    {
        return default !;
    }

    /// <summary>
    /// CONFIRMTARGET1: the local server's fixed words name it when its name is known
    /// (<c>… restart of Progenitor Forms Test …</c>).
    /// </summary>
    public static string NameLocalServer(string body, ServerIdentity? server)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 3: <c>Keep CryptSnooze installed?</c> — the Reactivate confirmation.</summary>
    public static string PromptReactivateHeading(string name)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 3: <c>Cancel installing CryptSnooze?</c></summary>
    public static string PromptCancelInstallHeading(string name)
    {
        return default !;
    }

    private static string Named(string name, string version)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 6: <c>Other installed mods need it: A, B.</c></summary>
    public static string DependentsWarning(IReadOnlyList<string>? dependents)
    {
        return default !;
    }

    /// <summary>The pending bar with no pending uninstalls.</summary>
    public static string PendingBar(int count)
    {
        return default !;
    }

    // ---- POLISH1 defect H: which process has to restart ------------------------------
    /// <summary>The <c>pending.sides</c> readback values, and what each one asks the player to do.</summary>
    public const string SidesClient = "client";
    /// <inheritdoc cref = "SidesClient"/>
    public const string SidesServer = "server";
    /// <inheritdoc cref = "SidesClient"/>
    public const string SidesBoth = "both";
    /// <inheritdoc cref = "SidesClient"/>
    public const string SidesNone = "none";
    public const string RestartGame = "restart the game to apply.";
    public const string RestartLocalServer = "restart the local server to apply.";
    public const string RestartBoth = "restart the game and the local server to apply.";
    /// <summary>
    /// POLISH1 defect H: the sentence for the sides the pending changes are actually on. Live
    /// (deploy #70) two installs were pending on the local server alone and the bar said "restart the
    /// game to apply" — the one restart that would not have applied them.
    /// </summary>
    public static string RestartSentence(string? sides)
    {
        return default !;
    }

    /// <summary>The same sentence naming the server the route writes to: the local server, or the connected one.</summary>
    public static string RestartSentence(string? sides, bool remote)
    {
        return default !;
    }

    /// <summary>
    /// POLISH2 item 3: the uninstall prompt's body for the halves the file is actually on — the same
    /// side rule as <see cref = "RestartSentence"/>. Live (deploy #70) AutoLatchGates was installed on
    /// the local server alone and its prompt promised the next restart of V Rising, which would not
    /// have removed anything. <see cref = "SidesNone"/> and an unknown value keep the client sentence,
    /// because the client is the process this menu runs in.
    /// </summary>
    public static string UninstallRestartBodyFor(string? sides)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 item 5: the pending bar — <c>2 mods installed · 1 uninstalled — restart the game to
    /// apply. »</c>. The glyph is the pane's own expand marker: the text is a button, and pressing it
    /// lists the pending mods under the bar.
    /// </summary>
    /// <param name = "sides">
    /// POLISH1 defect H: <see cref = "SidesClient"/> | <see cref = "SidesServer"/> |
    /// <see cref = "SidesBoth"/> — which processes have to restart for these changes. Null (and
    /// <see cref = "SidesNone"/>, which cannot happen while there is anything to count) keeps the
    /// client sentence, so a caller that does not know the sides says what the bar always said.
    /// </param>
    public static string PendingBar(int count, int uninstall, string? sides = null)
    {
        return default !;
    }

    /// <inheritdoc cref = "PendingBar(int, int, string? )"/>
    public static string PendingBar(int count, int uninstall, string? sides, bool remote)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 5: one expanded pending row's state caption.</summary>
    public const string PendingItemToLoad = "Pending restart · to load";
    /// <inheritdoc cref = "PendingItemToLoad"/>
    public const string PendingItemToUninstall = "Pending restart · to uninstall";
    /// <summary>
    /// CONFIRMTARGET1: a pending row whose change waits on a server says which one —
    /// <c>Pending restart of Progenitor Forms Test · to load</c>. Null keeps the plain caption.
    /// </summary>
    public static string PendingItemCaption(bool toLoad, ServerIdentity? server)
    {
        return default !;
    }

    public static string DescriptionUnavailable(string? reason)
    {
        return default !;
    }
}

/// <summary>Sort/label facts of one row as the list computes them (game-free, for tests and readback).</summary>
internal readonly struct InstallRowAction
{
    public InstallRowAction(InstallListingState state, string label, CellTone tone, bool enabled, bool restart, string reason, string managed = "", string plainPluginId = "", string managedWhy = "", string status = "", bool remote = false)
    {
    }

    /// <summary>
    /// MANAGED1: the muted label drawn in the button slot of an installed row this manager did not
    /// install (<see cref = "InstallModsCopy.ManagedElsewhere"/> / <c>Managed by &lt;tool&gt;</c>).
    /// Empty on every other row.
    /// </summary>
    public string Managed { get; }
    /// <summary>
    /// INSTALLCOLS1: why the preloader cannot remove a managed-elsewhere mod, in a few words
    /// (<c>Shares its folder with another mod</c>) — the Status column's second line. Empty when
    /// unknown and on every other row.
    /// </summary>
    public string ManagedWhy { get; }
    /// <summary>
    /// SETTINGS1 stage 3: a mod another tool installed that the preloader can uninstall at the next
    /// start (its plugin GUID); its button goes to <see cref = "InstallModsPane.PlainActionHandler"/>, not
    /// to the ledgered-install prompts. Empty on every other row.
    /// </summary>
    public string PlainPluginId { get; }
    public bool Plain => default !;
    /// <summary>
    /// REMOTEINST1: the Status column's words when they are not the state's own (a remote step in
    /// flight, the route an install used, why a server row has no route). Empty everywhere else.
    /// </summary>
    public string StatusText { get; }
    /// <summary>REMOTEINST1: this row acts on the connected server (the remote route), not on a local root.</summary>
    public bool Remote { get; }

    /// <summary>The same action with <see cref = "StatusText"/> replaced.</summary>
    public InstallRowAction WithStatus(string status)
    {
        return default !;
    }

    /// <summary>The same action with a short Status label and its full sentence as the drawer note.</summary>
    public InstallRowAction WithStatus(string status, string reason)
    {
        return default !;
    }

    public InstallListingState State { get; }
    public string Label { get; }
    public CellTone Tone { get; }
    public bool Enabled { get; }
    public bool Restart { get; }
    /// <summary>The note under the button: the planner reason when blocked, the error when failed, otherwise empty.</summary>
    public string Reason { get; }
}

/// <summary>
/// Install-mods tab (LIST2): one full-width list view — search, toolbar, filter chips, a
/// sortable column header, one two-line <c>CellRow</c> per listing and a drawer of kit rows
/// under the opened row. Reads <see cref = "IInstallCatalog"/> snapshots; catalog/network work
/// stays on the async interface. Installs execute to pending only — <c>progenitor-reload/</c>
/// is never written from here.
/// </summary>
internal sealed partial class InstallModsPane
{
    public const string SearchBy = "description, name, owner";
    /// <summary>HOT3 defect 3: the two reasons this pane asks for a fresh Mods inventory snapshot.</summary>
    public const string InventoryReasonHotLoaded = "hotLoaded";
    /// <inheritdoc cref = "InventoryReasonHotLoaded"/>
    public const string InventoryReasonHotUnloaded = "hotUnloaded";
    /// <summary>
    /// POLISH3 item A: an uninstall that took the local server's half. The Mods tab lists a mod from
    /// the ledgers, so a canceled or marked server half changes that list too — live the Mods tab
    /// kept reading <c>pendload</c> after the Uninstall.
    /// </summary>
    public const string InventoryReasonUninstalled = "uninstalled";
    /// <summary>
    /// POLISH3 item A readback <c>removed.halves {client, server}</c>: what the one Yes did to each
    /// half. <c>none</c> — nothing of it was on that side; <c>unloaded</c> — the reload copy went and
    /// the reloader dropped the assembly; <c>removed</c> — the files were deleted; <c>cancelled</c> —
    /// a downloaded pending copy that never loaded was deleted; <c>marked</c> — a loaded copy was
    /// marked for its process's next start; <c>failed</c> — that half refused.
    /// </summary>
    public const string UninstallHalfNothing = "none";
    /// <inheritdoc cref = "UninstallHalfNothing"/>
    public const string UninstallHalfUnloaded = "unloaded";
    /// <inheritdoc cref = "UninstallHalfNothing"/>
    public const string UninstallHalfRemoved = "removed";
    /// <inheritdoc cref = "UninstallHalfNothing"/>
    public const string UninstallHalfCancelled = "cancelled";
    /// <inheritdoc cref = "UninstallHalfNothing"/>
    public const string UninstallHalfMarked = "marked";
    /// <inheritdoc cref = "UninstallHalfNothing"/>
    public const string UninstallHalfFailed = "failed";
    public const int ListingSnippetChars = 60;
    public const string LayoutAlignment = "left";
    /// <summary>Row keys of the fixed rows; listing rows use the catalog key, drawer rows <see cref = "DrawerKeyPrefix"/> + key.</summary>
    public const string ToolbarKey = "toolbar";
    public const string FiltersKey = "filters";
    public const string HeaderKey = "header";
    public const string DrawerKeyPrefix = "drawer:";
    /// <summary>INSTALLSIDES1: the drawer's scrolling body row, under its head.</summary>
    public const string DrawerBodyKeyPrefix = "drawerBody:";
    /// <summary>INSTALLSIDES1: the server picker dialog's tag, kind and key.</summary>
    public const string PickerDialogKind = "server-picker";
    /// <summary>INSTALL2 item 3: the confirmation's own rows — the heading, the body, and the button row.</summary>
    public const string PromptKeyPrefix = "prompt:";
    /// <inheritdoc cref = "PromptKeyPrefix"/>
    public const string PendingItemKeyPrefix = "pendingItem:";
    /// <summary>Cell keys.</summary>
    public const string CellIcon = "icon";
    public const string CellName = "name";
    public const string CellAuthor = "author";
    public const string CellSide = "side";
    public const string CellVersion = "version";
    public const string CellReleased = "released";
    /// <summary>INSTALLCOLS1: the Installed date column (INSTALLSIDES1: gone from the row; the drawer's <c>Installed here</c> fact).</summary>
    public const string CellInstalled = "installed";
    /// <summary>INSTALLSIDES1: the row's expand/collapse button, the only thing that opens or closes its drawer.</summary>
    public const string CellExpand = "expand";
    /// <summary>INSTALLSIDES1: the quiet <c>Install on both</c> / <c>Update both</c> shortcut under the mod's name.</summary>
    public const string CellBoth = "both";
    /// <summary>
    /// Chat stage 3 (mod links): the quiet <c>Share</c> button over the right end of the name's first line,
    /// shown while the pointer is on the row; a listing whose key is not a Thunderstore package id keeps a
    /// hidden plain cell under the same key, so the row's cells stay the same set.
    /// </summary>
    public const string CellShare = "share";
    /// <summary>Chat stage 3 (mod links): <b>Share in chat</b> in the drawer head.</summary>
    public const string CellShareDrawer = "shareInChat";
    /// <summary>INSTALLSIDES1: the Client column — the state words and up to two buttons.</summary>
    public const string CellClient = "client";
    /// <inheritdoc cref = "CellClient"/>
    public const string CellClientA = "client-a";
    /// <inheritdoc cref = "CellClient"/>
    public const string CellClientB = "client-b";
    /// <summary>INSTALLSIDES1: the Server column — the picked server's state words and up to two buttons.</summary>
    public const string CellServer = "server";
    /// <inheritdoc cref = "CellServer"/>
    public const string CellServerA = "server-a";
    /// <inheritdoc cref = "CellServer"/>
    public const string CellServerB = "server-b";
    /// <summary>INSTALLSIDES1: the drawer head's cells.</summary>
    public const string CellCollapse = "collapse";
    /// <inheritdoc cref = "CellCollapse"/>
    public const string CellConfigure = "configure";
    /// <inheritdoc cref = "CellCollapse"/>
    public const string CellRestartNow = "restartNow";
    /// <inheritdoc cref = "CellCollapse"/>
    public const string CellReadFull = "readFull";
    /// <summary>INSTALLSIDES1: the drawer body's indent and its scrolling text block.</summary>
    public const string CellIndent = "indent";
    /// <inheritdoc cref = "CellIndent"/>
    public const string CellBody = "body";
    /// <summary>INSTALLSIDES1: the toolbar's server picker and its label.</summary>
    public const string CellServerLabel = "serverLabel";
    /// <inheritdoc cref = "CellServerLabel"/>
    public const string CellServerPick = "serverPick";
    public const string CellGap = "gap";
    public const string CellDownloads = "downloads";
    /// <summary>The Status column's button (the handle kept its LIST2 name, so bridge clicks on <c>&lt;row&gt;/install</c> still work).</summary>
    public const string CellInstall = "install";
    public const string CellSearch = "search";
    public const string CellCount = "count";
    public const string CellDescriptions = "descriptions";
    public const string CellSideCaption = "sideCaption";
    /// <summary>INSTALLFILTERS1: the second filter row (the Only group, the summary, Clear filters).</summary>
    public const string FiltersOnlyKey = "filters-only";
    /// <summary>
    /// INSTALLFILTERS1: on a row too narrow for the Side and Show groups side by side, the Show group
    /// wraps to a row of its own under this key (the readback's <c>filters.rows</c> lists the rows).
    /// </summary>
    public const string FiltersShowKey = "filters-show";
    public const string CellShowCaption = "showCaption";
    public const string CellShowAll = "show-all";
    public const string CellShowInstalled = "show-installed";
    public const string CellShowMissing = "show-missing";
    public const string CellShowUpdate = "show-update";
    public const string CellOnlyCaption = "onlyCaption";
    public const string CellSummary = "summary";
    public const string CellGroupGap = "groupGap";
    public const string CellSideAny = "side-any";
    public const string CellSideServer = "side-server";
    public const string CellSideClient = "side-client";
    public const string CellSideBoth = "side-both";
    public const string CellNoRestart = "norestart";
    public const string CellCurrent = "current";
    public const string CellClear = "clear";
    public const string CellTitle = "title";
    public const string CellAction = "action";
    /// <summary>
    /// Job LIST4 item 1. The drawer head's only cell: the one install fact
    /// (<see cref = "InstallModsCopy.RestartRequired"/> / <see cref = "InstallModsCopy.NoRestartNeeded"/>).
    /// The head no longer carries an <see cref = "CellAction"/> button — the listing row's
    /// Install-column button is the single primary action.
    /// </summary>
    public const string CellNote = "note";
    /// <summary>INSTALL2 item 3: the confirmation's two buttons.</summary>
    public const string CellPromptNo = "promptNo";
    /// <inheritdoc cref = "CellPromptNo"/>
    public const string CellPromptYes = "promptYes";
    /// <summary>LIMITS1: the confirmation's "Yes, install on both" / "Yes, update both" button.</summary>
    public const string CellPromptBoth = "promptBoth";
    /// <summary>
    /// INSTALLUX2 item 1: the single button of a refusal dialog (<c>Close</c>). It answers No, but
    /// it is its own handle so a bridge client can tell a refusal box from a y/n box by the cell it
    /// finds.
    /// </summary>
    public const string CellPromptClose = "promptClose";
    /// <summary>
    /// INSTALLUX2 item 2: the status text left of the Status column's button. INSTALLCOLS1: one of
    /// <see cref = "RowStatusText"/>'s texts on at most two lines (<c>Installed</c>,
    /// <c>Pending restart · to load</c>, <c>Removed at next start</c>, <c>Managed elsewhere</c>…).
    /// Empty on a row that has no install to state; the cell is always present so every row's
    /// button ends at the same right edge, and it takes the whole column when there is no button.
    /// </summary>
    public const string CellInstallStatus = "installStatus";
    /// <summary>INSTALL2 item 5: one expanded pending row — the listing's name and its pending state.</summary>
    public const string CellPendingName = "pendingName";
    /// <inheritdoc cref = "CellPendingName"/>
    public const string CellPendingState = "pendingState";
    /// <summary>Sort keys the header raises (<see cref = "CellSpec.SortKey"/>).</summary>
    public const string SortKeyName = "name";
    public const string SortKeyReleased = "released";
    public const string SortKeyDownloads = "downloads";
    /// <inheritdoc cref = "SortKeyName"/>
    public const string SortKeyAuthor = "author";
    /// <inheritdoc cref = "SortKeyName"/>
    public const string SortKeyInstalled = "installed";
    /// <summary>
    /// Column widths shared by the header and every listing row. INSTALLCOLS1 moved them to
    /// <see cref = "InstallColumns"/>, the one column model; these names stay for the callers that
    /// place a drawer row against the list's columns.
    /// </summary>
    public const float AuthorWidth = InstallColumns.AuthorWidth;
    public const float SideWidth = InstallColumns.SideWidth;
    public const float VersionWidth = InstallColumns.VersionWidth;
    public const float ReleasedWidth = InstallColumns.DateWidth;
    public const float InstalledWidth = InstallColumns.InstalledWidth;
    public const float DownloadsWidth = InstallColumns.DownloadsWidth;
    /// <summary>The pending bar's expanded rows: the mod's name takes this share of the row.</summary>
    public const float PendingNameFraction = 0.30f;
    /// <summary>The toolbar's search field (LIST3 defect 3): the mock's ≈ 380 px at the left of the toolbar.</summary>
    public const float SearchCellWidth = 380f;
    /// <summary>Rows the icon request covers beyond the viewport estimate, above and below.</summary>
    public const int IconLookahead = 10;
    public const int DefaultViewportRows = 16;
    /// <summary>Pinned rows above the list: the toolbar (with the search field), the filter row and the column header.</summary>
    public const int TopChromeRows = 3;
    /// <summary>Pinned rows under the list without a pending bar: none (LIST3 item 9 — Escape and the native tabs close the workspace).</summary>
    public const int FooterRows = 0;
    public const int PendingBarRows = 2;
    /// <summary>The Install pane's layout: the whole frame width, no sidebar column, no pane title (LIST3 items 6 and 8).</summary>
    public const MenuPaneMode PaneMode = MenuPaneMode.FullWidth;
    /// <summary>
    /// How many two-line listing rows fit the list viewport of a pane <paramref name = "paneHeight"/>
    /// tall (whole rows; the pinned top chrome and, when there is one, the pending bar are
    /// reserved first). The same arithmetic <c>UnityPanel</c> insets the viewport with.
    /// </summary>
    public static int VisibleListingRows(float paneHeight, bool pendingBar = false)
    {
        return default !;
    }

    /// <summary>The list viewport in px for a pane <paramref name = "paneHeight"/> tall.</summary>
    public static float ListViewportHeight(float paneHeight, bool pendingBar = false)
    {
        return default !;
    }

    /// <summary>
    /// Hook for the package inspector (LIST2): once a package's <c>[BepInProcess]</c> is known
    /// the probe answers its side; null (the default) leaves the listing's derived side.
    /// </summary>
    public static Func<CatalogEntry, PackageSide?>? ProcessFilterProbe { get; set; }

    /// <summary>Per-catalog state that outlives one pane: filters, sort, READMEs, the fetch run, the open drawer and this session's installs.</summary>
    private sealed class ListState
    {
        public readonly InstallSearchFilters Filters;
        public readonly Dictionary<string, string> ReadmeIndex;
        public readonly HashSet<string> ReadmeUnavailable;
        public readonly HashSet<string> SessionPending;
        public readonly HashSet<string> SessionInstalled;
        /// <summary>INSTORD1: listings whose ledgered files this session removed while they were loaded.</summary>
        public readonly HashSet<string> SessionRemoved;
        /// <summary>
        /// HOT3: listings this session wrote straight into <c>progenitor-reload/</c>
        /// (<see cref = "ExecuteCallResult.HotLoaded"/>). Their Remove is a hot unload, so the row says
        /// <see cref = "InstallModsCopy.Remove"/> and not <c>Remove · restart to unload</c> even in the
        /// second before the reloader's scan picks the file up.
        /// </summary>
        public readonly HashSet<string> SessionHotLoaded;
        /// <summary>
        /// HOT3 live (deploy #65): listings this session hot unloaded. The reloader drops the
        /// assembly about a second after the file goes and the Mods inventory snapshot this pane was
        /// built with still names the plugin, so a rebuild immediately after the Remove read that
        /// stale evidence back as installed. A key in here is not loaded until something installs it
        /// again, whatever the probe and the snapshot still say.
        /// </summary>
        public readonly HashSet<string> SessionHotUnloaded;
        /// <summary>
        /// INSTALL2 item 4: listings this session marked for removal at the next start. The ledger
        /// flag is the durable record (<see cref = "UninstallMarkers"/>); this is what a pane rebuilt
        /// before the ledger could be re-read still knows, and it is the only evidence a catalog
        /// without a ledger view (the tests' fake) has.
        /// </summary>
        public readonly HashSet<string> SessionUninstallPending;
        /// <summary>INSTALL2 item 3: the confirmation open under a row, and which row it belongs to.</summary>
        public InstallPromptKind Prompt;
        /// <inheritdoc cref = "Prompt"/>
        public string? PromptKey;
        /// <summary>INSTALL2 item 5: the pending bar's list is expanded.</summary>
        public bool PendingOpen;
        public ReadmePrefetchScheduler? Prefetch;
        public IconCache? Icons;
        public ListingDiskCache? Disk;
        /// <summary>
        /// DESCCACHE1: README index keys (<c>key@version</c>) already looked up in the disk cache for
        /// the current <see cref = "Disk"/>. Replaces a single "adopted" flag, which was set by the first
        /// build even when the index had not finished loading, so every listing that arrived later was
        /// never read from disk and was downloaded again on every game start (live 2026-09-29:
        /// "descriptions 49/299" with 310 README files already cached).
        /// </summary>
        public readonly HashSet<string> DiskChecked;
        /// <summary>
        /// README-STRUCT1: README markdown by index key (<c>key@version</c>) — this session's fetches
        /// and the <c>.md</c> files read back from the disk cache — so the drawer keeps headings and
        /// code when the catalog's in-memory documents are gone (a new process or Core generation).
        /// </summary>
        public readonly Dictionary<string, string> ReadmeMarkdown;
        /// <summary>README-STRUCT1: index keys whose <c>.md</c> file was already looked for.</summary>
        public readonly HashSet<string> MarkdownChecked;
        /// <summary>
        /// README-STRUCT1: index keys whose drawer had only the plain text and asked the network once
        /// for the markdown (a README cached before the <c>.md</c> files existed). Never asked twice.
        /// </summary>
        public readonly HashSet<string> StructureFetchTried;
        public string? OpenKey;
        /// <summary>
        /// INSTALLSIDES1: the listing whose drawer is open. Only its expand button (and the drawer's
        /// own Collapse) changes it; the flow listing (<see cref = "OpenKey"/>) follows the buttons.
        /// </summary>
        public string? DrawerKey;
        /// <summary>INSTALLSIDES1: the server picker's choice (an entry id), or null for the default.</summary>
        public string? PickedServer;
        /// <summary>INSTALLSIDES1: listings whose last write this session went to the server alone.</summary>
        public readonly HashSet<string> SessionServerOnly;
        public bool MoreInfo;
        public bool FullDescription;
        /// <summary>INSTALLSIMPLE1: the Simple view's Show chip (Advanced keeps its own in <see cref = "Filters"/>).</summary>
        public InstallSimpleShow SimpleShow;
        /// <summary>
        /// INSTALLSIMPLE1: Simple's sort (Mod, Released or Downloads; newest released by default) and whether
        /// it runs against the column's natural direction. Advanced keeps its own in <see cref = "Filters"/>.
        /// </summary>
        public InstallSort SimpleSort;
        /// <inheritdoc cref = "SimpleSort"/>
        public bool SimpleSortReversed;
    }

    private static readonly ConditionalWeakTable<IInstallCatalog, ListState> ProcessState;
    private readonly IInstallCatalog _catalog;
    private readonly ListState _state;
    private readonly Action<Action> _post;
    private readonly ICatalogClock? _clock;
    private bool _indexLoadAttempted;
    private string? _lastError;
    private string _search;
    private InstallTarget _target;
    private LocalServerFolder? _server;
    // REMOTEINST1: the open Install box is a remote-only install (nothing is written here), and the
    // listing whose server half follows a local Both install to the connected server.
    private bool _promptRemoteOnly;
    /// <summary>CONFIRMTARGET2: the open install box updates a copy that is already there.</summary>
    private bool _promptUpdate;
    /// <summary>CONFIRMTARGET2: the open install box is an update (remote or local).</summary>
    internal bool IsUpdatePrompt => default !;

    private RemoteInstallOp _promptRemoteOp;
    private string? _remoteAfterLocal;
    // REMOTEINST1 per-side: the half an "Install on server/client" or "Update …" press writes.
    private InstallTarget? _targetOverride;
    private InstalledStateQuery? _installedQuery;
    // HOT3: the reloader's loaded-plugin report for this build (null = not read yet).
    private IReadOnlyList<string>? _loadedNames;
    private CurrentUpdateResolution? _currentUpdate;
    private int _lastShown;
    private int _lastFiltered;
    private int _lastTotal;
    private int _viewportRows;
    private Action? _detailRebuild;
    private Action<string>? _openInstalled;
    private bool _restartRequested;
    // LIST3 item 10: true while an automatic index refresh is in flight (the surface reads Loading until entries exist).
    private bool _indexRefreshing;
    // Built handles (one pane build).
    private IUiPanel? _panel;
    private IUiCellRow? _toolbar;
    private IUiCellRow? _filters;
    /// <summary>INSTALLFILTERS1: the second filter row (Only, the summary, Clear filters).</summary>
    private IUiCellRow? _filtersOnly;
    /// <summary>INSTALLFILTERS1: every filter row as built, and the row each filter cell is on.</summary>
    private readonly List<IUiCellRow> _filterRows;
    private readonly Dictionary<string, IUiCellRow> _filterRowOf;
    private void OnFilterClick(string key, Action action)
    {
    }

    private void SetFilterCell(string key, string? text = null, CellTone? tone = null, bool? visible = null)
    {
    }

    /// <summary>The filter rows as built (one to three, see <see cref = "FilterRowsFor"/>).</summary>
    internal IReadOnlyList<IUiCellRow> FilterRows => default !;

    private IUiCellHeader? _header;
    private IUiLabel? _emptyLabel;
    private readonly List<(IUiCellRow Row, CatalogEntry Entry, string? IconUrl)> _rows;
    private readonly Dictionary<string, int> _rowIndex;
    // ICON2: the URL asked for and when, so a Failed entry is asked again after IconCache.RetryAfter
    // instead of being gated out of every later RequestVisibleIcons for the life of the build.
    private readonly Dictionary<string, DateTime> _iconRequested;
    private readonly List<IUiHandle> _drawerHandles;
    private IUiCellRow? _drawerHead;
    private IUiLabel? _drawerReason;
    private IUiHandle? _readmeFirst;
    private readonly List<IUiHandle> _pendingBar;
    private int _readmeBlockCount;
    private CancellationTokenSource? _iconCts;
    // Drawer documents (the opened listing's README).
    private string _docsKey;
    private ListingDocState _readmeState;
    private string? _readmeReason;
    private string _readmePlain;
    // Primary flow (DL1). The phase belongs to the opened listing: a selection change or a
    // pane teardown bumps _pageToken so a late completion for another page is dropped.
    private InstallActionPhase _phase;
    private int _pageToken;
    private CancellationTokenSource? _downloadCts;
    private Task? _activeDownload;
    private string? _downloadKey;
    private string? _downloadVersion;
    private string? _actionError;
    private ServerInstallResult? _lastRemoveResult;
    /// <summary>POLISH3 item A: what the last Uninstall did to each half. See <see cref = "UninstallHalfNothing"/>.</summary>
    private (string Client, string Server) _lastUninstallHalves;
    private string? _approvedHash;
    private InstallTarget _approvedTarget;
    private InstallPlan? _lastPlan;
    private ExecuteCallResult? _executeResult;
    private string? _resultSha256;
    private int _droppedCompletions;
    private bool _dropLogged;
    // INSTALLUX1 item 1: the confirmation opens on the click, before the download and inspection
    // that produce the plan. _promptPlanReady says whether that work has finished (readback
    // plan.ready); _promptRefusal replaces the body when it refused; _promptYesPending remembers a
    // Yes the player pressed while it was still running, so it is honored the moment it lands.
    private bool _promptPlanReady;
    private string? _promptRefusal;
    private bool _promptYesPending;
    // INSTALL2 item 3: the planned set behind the open Install confirmation (DEPS1), the set that
    // was written, and the dependents the open Uninstall confirmation has to warn about (item 6).
    private InstallPlanSet? _planSet;
    private ExecuteSetResult? _executeSet;
    private IReadOnlyList<string> _promptDependents;
    private Task? _activeSetPlan;
    public InstallModsPane(IInstallCatalog catalog) : this(catalog, null, null)
    {
    }

    /// <summary>
    /// <paramref name = "post"/> marshals fetch results onto the game main thread (ModsMenu
    /// passes <c>MainThread.Post</c>); tests leave it null and run inline. <paramref name = "clock"/>
    /// paces the README fetch (<see cref = "ReadmePrefetchScheduler.MinSpacing"/>).
    /// </summary>
    public InstallModsPane(IInstallCatalog catalog, ICatalogClock? clock, Action<Action>? post)
    {
    }

    // ---- Settings organization stage 3: remembered filters and sort -----------------------------
    /// <summary>
    /// The remembered filters and sort (<see cref = "InstallFilterMemory"/>), read when a catalog's list state is first
    /// made in a session, or null when nothing is remembered (the Configuration tab's switch is off). Set by the Mods
    /// menu; null (tests, an older wiring) starts from the defaults.
    /// </summary>
    internal static Func<string?>? RememberedFiltersLoad { get; set; }
    /// <summary>Writes the filters and sort to remember; the Mods menu's sink stores them only while the switch is on.</summary>
    internal static Action<string>? RememberedFiltersSave { get; set; }

    private static ListState NewListState()
    {
        return default !;
    }

    /// <summary>The filters and sort on show now, as remembered text.</summary>
    internal string FilterMemoryText()
    {
        return default !;
    }

    /// <summary>Hand the filters and sort on show to <see cref = "RememberedFiltersSave"/> (a tab switch, the workspace closing).</summary>
    internal void SaveFilterMemory()
    {
    }

    // ---- Wiring ---------------------------------------------------------------------
    /// <summary>Filter row state. Shared per catalog instance for the process; on disk only while the Configuration tab's Remember switch is on.</summary>
    public InstallSearchFilters Filters => default !;
    public InstallSort Sort => default !;
    public ReadmePrefetchScheduler Prefetch => default !;
    /// <summary>The listing-icon cache (per catalog for the process). Null: image cells keep the placeholder.</summary>
    public IconCache? Icons => default !;

    public void SetIconCache(IconCache? icons)
    {
    }

    /// <summary>The on-disk README/icon memory. Null (tests): memory only.</summary>
    public void SetDiskCache(ListingDiskCache? disk)
    {
    }

    public ListingDiskCache? DiskCache => default !;

    /// <summary>How many listing rows the viewport shows; icons are requested for that many plus <see cref = "IconLookahead"/>.</summary>
    public void SetViewportRows(int rows)
    {
    }

    public int ViewportRows => default !;

    /// <summary>Phase-change hook: ModsMenu posts a pane rebuild on the next Drain; tests rebuild inline or observe the state.</summary>
    public void SetDetailRebuild(Action? rebuild)
    {
    }

    /// <summary>The <c>Configure in Mods ►</c> route: ModsMenu switches the strip to Mods and selects the plugin.</summary>
    public void SetOpenInstalled(Action<string>? open)
    {
    }

    private static LedgerIdentityProbe MemoizeIdentity(LedgerIdentityProbe probe)
    {
        return default !;
    }

    private sealed class IdentityMemo
    {
        private readonly LedgerIdentityProbe _probe;
        private readonly Dictionary<CatalogEntry, string?> _answers;
        internal IdentityMemo(LedgerIdentityProbe probe)
        {
        }

        internal string? Read(CatalogEntry entry)
        {
            return default !;
        }
    }

    /// <summary>
    /// True once the installed-state scan (ledgers, files, inventory) has been handed in. Before that
    /// every side reads as absent for want of evidence, not because nothing is installed: a mod page
    /// opened before the Install tab must scan first (<c>ModsMenu.PageSideCells</c>), never draw that.
    /// </summary>
    internal bool HasInstalledQuery => default !;

    public void SetInstalledQuery(InstalledStateQuery? query)
    {
    }

    /// <summary>
    /// POLISH1 defect C: re-reconcile the install ledgers of both roots and, when one moved, re-take
    /// everything this build had already read from them. Called at the top of <see cref = "Build"/>,
    /// which is every menu open and every tab select.
    ///
    /// <para>The order matters and is the whole defect. The menu scans the roots
    /// (<c>CurrentInstalledQuery</c>) and then builds; a reconcile that runs inside the build is
    /// therefore behind the snapshot the rows are drawn from, so a promote it just recorded would
    /// first appear one rebuild later — or never, since nothing else asks. So a reconcile that changed
    /// something re-scans here and hands the pane the new query.</para>
    ///
    /// <para>Returns true when a ledger changed. Never throws: a stale row is a wrong caption, a
    /// throwing one is no tab at all.</para>
    /// </summary>
    internal bool RecheckLedgers()
    {
        return default !;
    }

    /// <summary>
    /// POLISH1 defect C: the reconcile pass. Defaults to the catalog service's own
    /// <c>ReconcileChangedLedgers</c>; a test substitutes one and answers whether it changed anything.
    /// </summary>
    internal Func<bool>? LedgerRecheckProbe { get; set; }
    /// <summary>
    /// POLISH1 defect C: the re-scan a changed ledger needs. Defaults to scanning both of the
    /// service's roots again, carrying this build's inventory rows over (the inventory is the menu's,
    /// and a promote on disk does not change it). A test substitutes one, or leaves it null with no
    /// service so its synthetic query stands.
    /// </summary>
    internal Func<InstalledStateQuery?>? InstalledQueryRescan { get; set; }

    private void RescanInstalledQuery()
    {
    }

    /// <summary>
    /// HOT3 defect 1: the plugin names the reloader reports loaded right now. Defaults to
    /// <see cref = "Reload.PluginReloader.LoadedPluginNames"/> — the same seam HOT2's admission
    /// snapshot reads the loaded plugin through, and the only evidence that is current rather than as
    /// old as this pane's build. A test substitutes a list; never throws.
    /// </summary>
    internal Func<IReadOnlyList<string>>? LoadedPluginsProbe { get; set; }
    /// <summary>
    /// HOT3 defect 3: called with <c>hotLoaded</c> / <c>hotUnloaded</c> when this session's install or
    /// remove changed what is loaded in this process, so <c>ModsMenu</c> can retake
    /// <see cref = "ModMenuInventory.Snapshot"/> instead of leaving the Mods tab drawn from the list the
    /// workspace opened with. Null (tests, and any pane without a menu) does nothing.
    /// </summary>
    internal Action<string>? InventoryRefresh { get; set; }
    /// <summary>
    /// HOT3 live (deploy #65): the pane's delayed marshaler — <c>MainThread.PostDelayed</c>, wired by
    /// <c>ModsMenu</c>. Used for the one re-check after a hot unload, so a probe result that was still
    /// stale at the rebuild is corrected without polling. Null (tests, unless substituted) schedules nothing.
    /// </summary>
    internal Action<double, Action>? PostDelayedHook { get; set; }

    /// <summary>
    /// How long after a hot unload the pane looks once more. The reloader scans
    /// <c>progenitor-reload/</c> once a second, so two seconds is one scan plus slack — not a promise
    /// about the unload, which the row already reflects through <see cref = "ListState.SessionHotUnloaded"/>.
    /// </summary>
    public const double HotUnloadRecheckSeconds = 2d;
    /// <summary>
    /// SRVUNINST1 (live 2026-10-07): a fresh installed-state scan with the inventory read again (the Mods
    /// menu's). <see cref = "InstalledQueryRescan"/> carries the build's inventory over, which still lists a
    /// plugin the reloader has just unloaded. Null falls back to <see cref = "RescanInstalledQuery"/>.
    /// </summary>
    internal Func<InstalledStateQuery?>? FreshInstalledQueryProbe { get; set; }

    /// <summary>
    /// SRVUNINST1 (live 2026-10-07: after HotDemo's reload-folder copy was deleted and unloaded, its
    /// Client cell still read "Installed 0.1.0 · Managed elsewhere" 8 s later): a client copy outside
    /// the ledger was removed. The rows read a fresh scan now, and once more after the reloader's next
    /// scan has unloaded it (<see cref = "HotUnloadRecheckSeconds"/>), since the build's scan predates both.
    /// </summary>
    internal void NoteClientCopyRemoved()
    {
    }

    /// <summary>HOT3: the <see cref = "HotUnloadRecheckSeconds"/> re-check. Dropped if the pane was released or the selection moved.</summary>
    private void ScheduleHotUnloadRecheck()
    {
    }

    /// <summary>The reloader's current report, or empty. Evidence, never a gate: a failure is empty.</summary>
    internal IReadOnlyList<string> LoadedPluginNames()
    {
        return default !;
    }

    /// <summary>HOT3: drop the cached reloader report, so the next read is after this install/remove.</summary>
    private void ForgetLoadedPlugins()
    {
    }

    // Build-scoped answers (see Build): null outside a build, so every other caller reads live.
    private Dictionary<CatalogEntry, InstalledStateResult>? _detectMemo;
    private Dictionary<CatalogEntry, bool>? _ledgerMemo;
    private void BeginBuildMemo()
    {
    }

    private void EndBuildMemo()
    {
    }

    private void ForgetBuildMemo()
    {
    }

    /// <summary>
    /// HOT3: one installed-state read for the pane — the scanned files, ledger and inventory of this
    /// build plus the reloader's live report. The listing's cached plugin GUID is deliberately not
    /// read here: <see cref = "RestingIdentity"/> goes to the identity cache on disk, and this runs for
    /// every visible row of every build and for every row of <see cref = "PendingCount"/>.
    /// </summary>
    private InstalledStateResult DetectInstalled(CatalogEntry entry)
    {
        return default !;
    }

    private Dictionary<CatalogEntry, InstalledStateResult>? _detectClientMemo;
    /// <summary>
    /// INSTALLSIDES2 item 6: this client's own evidence only — the client root's pending and reload
    /// files, the client ledger rows, and what this process loaded. <see cref = "DetectInstalled"/>
    /// reads both roots for the listing as a whole; a promoted copy on the local server read through
    /// it as "loaded" made the Client cell say <c>Installed 0.1.0 · Managed elsewhere</c> for a mod
    /// this client did not have (live 2026-10-03, HotDemo).
    /// </summary>
    internal InstalledStateResult DetectClient(CatalogEntry entry)
    {
        return default !;
    }

    private InstalledStateResult DetectClientNow(CatalogEntry entry)
    {
        return default !;
    }

    private InstalledStateResult DetectInstalledNow(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>HOT3: was this listing hot unloaded this session, with none of its ledgered files back?</summary>
    private bool HotUnloadedNow(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>HOT3: is this listing's reload copy loaded by the reloader (its Remove a hot unload)?</summary>
    /// <summary>
    /// INSTALL2 defect A (live, deploy #69): is this listing's copy one <em>this process</em> hot
    /// loaded? Only two things say so — this session's own executor writes
    /// (<see cref = "ListState.SessionHotLoaded"/>) and the <c>hot</c> ledger flag the executor wrote,
    /// which is cleared for every row at the next start.
    ///
    /// <para>The reloader's loaded-plugin report is deliberately <b>not</b> evidence: the reloader
    /// loads every DLL in <c>progenitor-reload/</c>, including a copy Bootstrap promoted at start from
    /// an ordinary restart-route install. Reading that as "hot" made CryptSnooze say
    /// <c>Installed · new</c> and made its Uninstall delete a live, loaded file at once instead of
    /// writing the <c>.uninstall</c> marker. After a restart such a mod is an ordinary loaded mod.</para>
    /// </summary>
    /// <remarks>
    /// POLISH1 defect D adds the third source: a ledgered <c>mod</c> copy on this root that the
    /// reloader reports loaded <em>and</em> whose exact bytes the local reviewed policy covers for
    /// same-session activation on this side (<see cref = "HotUnloadQualification"/>). That is the same
    /// evidence the planner requires before the executor may write those bytes at all, so a mod that
    /// was hot loaded in an earlier session is hot-unloadable again after a restart instead of owing
    /// one. Live (deploy #70) <c>Progenitor-HotDemo</c> read <c>restart true</c> after a restart.
    ///
    /// <para>The session-scoped <c>new</c> tag does <b>not</b> follow: see
    /// <see cref = "IsNewThisSession"/>.</para>
    /// </remarks>
    internal bool IsHotLoaded(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// POLISH1 defect D: did <em>this session</em> hot load this listing? The two session-scoped
    /// sources — this pane's own executor writes and the <c>hot</c> ledger flag, which a fresh process
    /// clears for every row before the first read. Only this decides the small <c>new</c> tag
    /// (<see cref = "InstallModsCopy.InstalledNew"/>) and the <c>newTag</c> readback: the tag means
    /// "arrived while you were playing" (project rule), so a reviewed image that is merely
    /// hot-unloadable after a restart is <c>Installed</c> with no tag.
    /// </summary>
    internal bool IsNewThisSession(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// POLISH1 defect D: a ledgered reload copy on this root that the reloader has loaded
    /// (<see cref = "InstalledStateResult.HotLoaded"/>) and whose bytes are reviewed for same-session
    /// activation here. Both halves are required: the reloader loads every DLL in
    /// <c>progenitor-reload/</c>, promoted third-party mods included, and those are not collectible.
    /// </summary>
    private bool QualifiedHotLoaded(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// POLISH1 defect D: the local reviewed policy's answer for this listing's loaded image. Defaults
    /// to <c>BepInEx/config/progenitor-qualification.json</c> under the client root through
    /// <see cref = "Admission.QualificationPolicyCache"/> (re-read only when the file's stamp moves); a
    /// test substitutes <see cref = "QualifiedProbe"/>. Never throws: unreviewed is the safe answer.
    /// </summary>
    internal Func<CatalogEntry, bool>? QualifiedProbe { get; set; }

    private bool QualifiedForSameSession(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 defect A: the <c>hot</c> ledger flag for this listing. One ledger read per root per
    /// build (the flags are read together, like the pending-removal ones), and a fresh process clears
    /// every flag before the first read.
    /// </summary>
    private bool LedgerSaysHot(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 defect A: the ledger's own answer to "did this process hot load it", for a catalog
    /// without a service (the tests' fake). Null means "ask the catalog service".
    /// </summary>
    internal Func<CatalogEntry, bool>? HotLedgerProbe { get; set; }

    private HashSet<string>? _hotPackages;
    private HashSet<string> HotPackages()
    {
        return default !;
    }

    private void ForgetHotPackages()
    {
    }

    private void NoteInventoryChanged(string reason)
    {
    }

    /// <summary>The current game-update tag (<see cref = "CatalogUpdateTags.ResolveCurrent"/>), resolved once per build. Null when unknown.</summary>
    public string? CurrentUpdateTag => default !;
    /// <summary>Readback <c>currentUpdateSource</c>: <c>config</c> | <c>adapter</c> | <c>unknown</c>.</summary>
    public string CurrentUpdateSource => default !;

    private CurrentUpdateResolution CurrentUpdate
    {
        get
        {
            return default !;
        }
    }

    public string Search
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    /// <summary>The opened drawer's listing key (the selection), or null. INSTALLSIDES1: the drawer, not the flow.</summary>
    public string? SelectedKey => default !;
    /// <summary>INSTALLSIDES1: the listing the install flow belongs to (the last button pressed), or null.</summary>
    public string? FlowKey => default !;
    public InstallTarget Target => default !;
    public bool IndexLoadAttempted => default !;
    public string? LastError => default !;
    public InstallProgress Status => default !;
    /// <summary>Opening a catalog row yields a catalog identity, never an installed-plugin one.</summary>
    public ModsWorkspaceIdentity? SelectedIdentity => default !;

    public Task<CatalogLoadResult> BeginLoadIndex(CancellationToken cancellationToken)
    {
        return default !;
    }

    // True while a refresh runs over an index already on show (served from the cache or an
    // earlier fetch): a failure then keeps that list instead of replacing it with the error surface.
    private bool _refreshOverCache;
    /// <summary>
    /// LIST3 item 10: the automatic refresh through <paramref name = "refresher"/> — the fetched
    /// index replaces the cached one when it lands (<see cref = "NoteLoadResult"/>). A cached
    /// index already on show keeps the surface Ready meanwhile; with nothing on show it reads Loading.
    /// </summary>
    public Task<CatalogLoadResult> BeginIndexRefresh(InstallIndexRefresher refresher, CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>TSTRAFFIC1: <paramref name = "force"/> is the player's Retry (it goes out during a failure backoff).</summary>
    public Task<CatalogLoadResult> BeginIndexRefresh(InstallIndexRefresher refresher, CancellationToken cancellationToken, bool force)
    {
        return default !;
    }

    /// <summary>True while an index load or refresh started here has not reported back.</summary>
    public bool IndexRefreshing => default !;

    // INSTALLERR1: the source URL of the refresh in flight (its result's list belongs to it).
    private string? _pendingSource;
    public void NoteLoadResult(CatalogLoadResult result)
    {
    }

    /// <summary>
    /// INSTALLERR1: <paramref name = "sourceUrl"/> is the index URL the result's list came from (a list from another
    /// source than the current one is never shown); <paramref name = "fromCache"/> marks a list served from the disk cache.
    /// </summary>
    public void NoteLoadResult(CatalogLoadResult result, string? sourceUrl, bool fromCache)
    {
    }

    // ---- Filters, sort and search ---------------------------------------------------
    public void SetSideFilter(InstallSideFilter side)
    {
    }

    public void ToggleNoRestartOnly()
    {
    }

    public void ToggleCurrentUpdateOnly()
    {
    }

    /// <summary><c>Clear filters</c>: no search, any side, defaults. The sort is kept.</summary>
    public void ClearFilters()
    {
    }

    /// <summary>True at the defaults: empty search, any side, no restart chip off, current update on.</summary>
    public bool AtDefaults => default !;

    /// <summary>
    /// Change the sort to <paramref name = "sort"/> in its natural direction (INSTALLCOLS1:
    /// <see cref = "InstallColumns.NaturalDescending"/>). Rows are rebuilt in the new order through
    /// the rebuild hook.
    /// </summary>
    public void SetSort(InstallSort sort)
    {
    }

    /// <summary>INSTALLCOLS1: change the sort and its direction (<paramref name = "reversed"/> against the column's natural one).</summary>
    public void SetSort(InstallSort sort, bool reversed)
    {
    }

    /// <summary>
    /// INSTALLCOLS1: a click on a sortable header. A new column sorts in its natural direction;
    /// the column already sorted reverses. The toolbar's <c>Sort:</c> button is gone — the header
    /// is the one sort control, and nothing else read that button.
    /// </summary>
    public void HeaderSort(InstallSort sort)
    {
    }

    /// <summary>INSTALLCOLS1: the sorted column reads ▲ rather than ▼.</summary>
    public bool SortAscending => default !;

    private void MarkHeaderSorted()
    {
    }

    public static string SortKeyOf(InstallSort sort)
    {
        return default !;
    }

    /// <summary>
    /// A readback/bridge sort key as a sort. An unknown key is refused (false) and hands back the
    /// pane's default — POLISH2 item 1: Recently released, the same value a fresh
    /// <see cref = "InstallSearchFilters"/> carries, so the fallback and the default cannot drift.
    /// INSTALLCOLS1: this is also the migration of an old sort — <c>likes</c> and <c>rating</c>
    /// (removed in stage 3) and any key a newer build wrote are refused onto that default.
    /// </summary>
    public static bool TryParseSortKey(string? key, out InstallSort sort)
    {
        sort = default !;
        return default !;
    }

    /// <summary>Match counts as last refiltered: shown now, filtered away from the defaults, total in the index.</summary>
    public (int Shown, int Filtered, int Total) MatchCount => default !;

    public string CountText()
    {
        return default !;
    }

    /// <summary>
    /// Every listing this tab may show — the catalog's search minus the hidden ones (INSTALL2 item
    /// 1). Hiding happens here rather than in the filters so that nothing downstream can reach a
    /// hidden listing: no row is built for it, so it cannot be counted, filtered, sorted, revealed,
    /// counted as pending, or widen the Install column.
    /// </summary>
    public IReadOnlyList<CatalogEntry> AllEntries()
    {
        return default !;
    }

    // ---- INSTALLSIDES1: the NSFW filter ----------------------------------------------------------
    /// <summary>
    /// INSTALLSIDES1: <c>[Mods] ShowNsfwContent</c>, read when the list filters. Null (tests, a pane
    /// built before the bindings) reads the default, off.
    /// </summary>
    internal Func<bool>? ShowNsfwProbe { get; set; }

    /// <summary>Whether author-flagged NSFW listings are shown right now.</summary>
    public bool ShowNsfwContent
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// INSTALLSIDES1: the one NSFW rule. A listing is hidden when its author flagged it, the switch is
    /// off, and nothing of it is installed — an installed flagged mod stays listed so it can be seen
    /// and removed. An unflagged listing is never hidden by it.
    /// </summary>
    internal static bool NsfwHidden(bool flagged, bool show, bool installed)
    {
        return default !;
    }

    private bool NsfwHiddenNow(CatalogEntry entry, bool show)
    {
        return default !;
    }

    /// <summary>
    /// Is any copy of this listing on this client or the picked server — loaded, pending, marked, or
    /// written this session? Asked only for flagged listings, so its disk reads stay rare.
    /// </summary>
    internal bool InstalledAnywhere(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 item 1: a listing the tab does not show at all — any loader pack
    /// (<see cref = "LoaderPackages.KnownLoaderPackages"/> and the owner/prefix rule) and Progenitor's
    /// own packages. The loader used to have a read-only row; a row that can only say "already
    /// installed, and not by this menu" is noise, and Progenitor's own listing would offer to write
    /// the assembly drawing the row.
    /// </summary>
    public static bool IsHidden(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Filters and text search for one entry; README text counts when cached.</summary>
    public bool IsVisible(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Would the entry show at the defaults (no search, any side, current update on)? The count's baseline.</summary>
    public bool VisibleAtDefaults(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The entries that pass the filters and the search, in the current sort order.</summary>
    public IReadOnlyList<CatalogEntry> VisibleEntries()
    {
        return default !;
    }

    /// <summary>INSTALLCOLS1: <paramref name = "entries"/> in the pane's sort, direction and install times.</summary>
    internal List<CatalogEntry> SortedForView(IReadOnlyList<CatalogEntry> entries)
    {
        return default !;
    }

    /// <summary>Sort a set of entries by <paramref name = "sort"/>; ties keep the index order. Missing figures sort last.</summary>
    public static List<CatalogEntry> Sorted(IReadOnlyList<CatalogEntry> entries, InstallSort sort)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: as <see cref = "Sorted(IReadOnlyList{CatalogEntry}, InstallSort)"/>, against the
    /// column's natural direction when <paramref name = "reversed"/>. A listing with no figure for the
    /// column (undated, unpublished, not installed) sorts last in <em>both</em> directions.
    /// <paramref name = "installedAt"/> answers the Installed column; null reads every listing as not
    /// installed.
    /// </summary>
    internal static List<CatalogEntry> Sorted(IReadOnlyList<CatalogEntry> entries, InstallSort sort, bool reversed, Func<CatalogEntry, DateTime?>? installedAt)
    {
        return default !;
    }

    private static int CompareBy(CatalogEntry a, CatalogEntry b, InstallSort sort, bool reversed, DateTime? installedA, DateTime? installedB)
    {
        return default !;
    }

    private static int MissingLast(bool aMissing, bool bMissing)
    {
        return default !;
    }

    private static string ReleasedStamp(CatalogEntry entry)
    {
        return default !;
    }

    public static bool MatchesSearch(CatalogEntry entry, string? query)
    {
        return default !;
    }

    /// <summary>
    /// 2 = a term hit the description (description-title), 1 = name/owner/categories only,
    /// 0 = no match. Raw API metadata (uuid, urls, dates, download counts, dependency strings,
    /// package id/key) is never searched.
    /// </summary>
    public static int SearchRank(CatalogEntry entry, string? query)
    {
        return default !;
    }

    /// <summary>
    /// As <see cref = "SearchRank(CatalogEntry, string? )"/>, plus <paramref name = "readmeText"/>:
    /// the cached README plain text for this entry's version, or null when it has not been
    /// fetched. A term that only the README carries still matches (rank 1).
    /// </summary>
    public static int SearchRank(CatalogEntry entry, string? query, string? readmeText)
    {
        return default !;
    }

    // ---- READMEs: index, disk and the automatic fetch --------------------------------
    /// <summary>True when README plain text for this listing's version is known (memory or adopted from disk); search then matches it.</summary>
    public bool HasReadmeForSearch(CatalogEntry entry)
    {
        return default !;
    }

    public string SearchScope(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Record README plain text for search (and on disk when a cache is set). Unavailable READMEs record nothing.</summary>
    public void NoteReadmeForSearch(CatalogEntry entry, ListingDocumentSet documents)
    {
    }

    private string? ReadmeTextFor(CatalogEntry entry)
    {
        return default !;
    }

    private static string ReadmeIndexKey(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The release stamp a cached README was written for; a newer index stamp refetches.</summary>
    public static string ReadmeStamp(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Adopt READMEs an earlier pane (same catalog) fetched, then the disk cache, once per catalog and version set.</summary>
    private void AdoptCachedReadmes(IReadOnlyList<CatalogEntry> entries)
    {
    }

    /// <summary>
    /// TSTRAFFIC1: the most README fetches one build queues: the rows on screen, never more than this.
    /// About ten rows fit the native frame (<see cref = "VisibleListingRows"/>), so this is "what the player
    /// is looking at". Each version is fetched once ever (the disk cache), a scroll queues nothing,
    /// and the README text only feeds search and the drawer, so no look-ahead is worth its requests
    /// (icons keep theirs: a missing icon is a visible hole).
    /// </summary>
    public const int MaxReadmePrefetchPerBuild = 10;
    /// <summary>The README fetches one build may queue: <see cref = "ViewportRows"/>, at most <see cref = "MaxReadmePrefetchPerBuild"/>.</summary>
    public int ReadmePrefetchBudget => default !;

    /// <summary>
    /// TSTRAFFIC1: the rows on screen (from the first visible row, <see cref = "ReadmePrefetchBudget"/> of them)
    /// with a fetchable identity whose README is not known yet. Before TSTRAFFIC1 this was every listing in
    /// the index, so each Install build swept the whole index at 250 ms a request.
    /// </summary>
    public List<string> PendingReadmeKeys()
    {
        return default !;
    }

    /// <summary>
    /// The README prefetch for the rows on screen (TSTRAFFIC1; LIST2 swept the whole index): at most
    /// <see cref = "ReadmePrefetchBudget"/> listings per build, one request in flight, ≥ 250 ms apart,
    /// cancellable. Cached versions (memory or disk) and remembered failures are never re-requested.
    /// Every other README is fetched when its drawer opens. Returns the number queued.
    /// </summary>
    public int ResumePrefetch()
    {
        return default !;
    }

    public void CancelPrefetchDescriptions()
    {
    }

    private void OnPrefetchResult(string key, ListingDocumentSet documents)
    {
    }

    private void OnPrefetchFinished()
    {
    }

    /// <summary>Readback <c>descriptions {state, done, total}</c>: done = READMEs known for the index, total = fetchable listings.</summary>
    public (string State, int Done, int Total) DescriptionsProgress()
    {
        return default !;
    }

    public string DescriptionsText()
    {
        return default !;
    }

    // DESCCACHE1: the description fetch is behind the scenes; the toolbar no longer shows its
    // progress (the user, 2026-09-29: "we shouldn't need to see that number at all in the UI").
    // DescriptionsText / DescriptionsProgress stay for the bridge readback.
    private void SyncDescriptionsCell()
    {
    }

    // ---- Icons -------------------------------------------------------------------------
    /// <summary>The icon URL for a listing (Thunderstore's CDN by version full name), or null.</summary>
    public static string? IconUrlFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The listing keys whose icons the last build/refilter asked for (viewport rows ± <see cref = "IconLookahead"/>).</summary>
    public IReadOnlyCollection<string> RequestedIconUrls => default !;
    private DateTime IconNow => default !;

    /// <summary>
    /// Ask the cache for the icons of the rows that can be on screen: the first
    /// <see cref = "ViewportRows"/> + <see cref = "IconLookahead"/> visible rows. Ready sprites are
    /// painted at once; the rest arrive through <see cref = "IconCache.Arrived"/>. A URL that
    /// failed is asked again once <see cref = "IconCache.RetryAfter"/> has passed (ICON2 (c)).
    /// </summary>
    public void RequestVisibleIcons()
    {
    }

    /// <summary>
    /// INSTALLUX1 item 7, live (deploy #71): 149 rows read <c>icon.state missing</c> on the
    /// scrolled-to screen while <c>progenitor-cache/icons/</c> held 102 files, because this used to
    /// ask only for the first <see cref = "ViewportRows"/> + <see cref = "IconLookahead"/> visible rows
    /// and only from <c>Build</c> / <c>RefilterListings</c> — a scroll never asked for more. The
    /// window is now the rows around <paramref name = "firstVisible"/> (the pane's own scroll offset,
    /// or 0 at build), with <see cref = "IconLookahead"/> above and below; the request is idempotent
    /// per URL, so a notch costs a dictionary lookup per row.
    ///
    /// <para>Beside it, every visible row is asked through the DISK lane
    /// (<see cref = "IconCache.RequestFromDiskAsync"/>): a file already under
    /// <c>progenitor-cache/icons/</c> costs one read and no fetch, so a row scrolled to reads
    /// <c>ready</c> without ever having been in a network window. A disk miss retires silently and
    /// leaves the network lane to the window.</para>
    /// </summary>
    public void RequestIconWindow(int firstVisible)
    {
    }

    /// <summary>
    /// The index (among the rows the filters show) of the first row on screen, from the list's own
    /// scroll offset. Zero without a measurement — at build there is none, and the window is then
    /// the top of the list, exactly as before.
    /// </summary>
    internal int FirstVisibleRowIndex()
    {
        return default !;
    }

    /// <summary>
    /// How far down its content the list is scrolled, in px. Substituted by tests; in the game it
    /// is the live <c>ScrollRect</c>, read through <see cref = "UiReveal.TryOffset"/>.
    /// </summary>
    internal Func<float>? ScrollOffsetProbe { get; set; }

    private float ScrollOffsetY()
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX1 item 7: the wheel wrote a notch onto a list. The pane does not know which list,
    /// and does not need to — asking for its own current window again is idempotent per URL.
    /// Subscribed for the life of one build (<see cref = "Build"/>) and dropped by
    /// <see cref = "ResetHandles"/>, so a retired pane is never called.
    /// </summary>
    private void OnPanelScrolled()
    {
    }

    private Action? _scrollHook;
    private void HookScroll()
    {
    }

    private void UnhookScroll()
    {
    }

    private void OnIconArrived(string url)
    {
    }

    /// <summary>Pane teardown: outstanding icon requests for this build are dropped (ready icons stay cached).</summary>
    public void CancelIconRequests()
    {
    }

    // ---- Selection and the drawer -----------------------------------------------------
    /// <summary>
    /// Go to <paramref name = "key"/>: its drawer opens and its flow is the pane's (null closes both).
    /// The Mods menu's navigation and remembered selection come here. INSTALLSIDES1: a button on a
    /// row never does — it focuses the flow only (<see cref = "FocusListing"/>), so a press cannot open
    /// or close a drawer.
    /// </summary>
    public void SelectListing(string? key)
    {
    }

    private string? _revealListingKey;
    /// <summary>Explicit navigation reveals the expanded listing at the top; ordinary drawer clicks keep their anchor.</summary>
    public void RevealListing(string key)
    {
    }

    private void RevealSelectedListing()
    {
    }

    /// <summary>
    /// INSTALLSIDES1: make <paramref name = "key"/> the listing the install flow belongs to, without
    /// touching which drawer is open. A change closes the open confirmation and drops the old
    /// listing's flow, exactly as a change of selection always did.
    /// </summary>
    private void FocusListing(string? key)
    {
    }

    /// <summary>INSTALLSIDES1: open the drawer under <paramref name = "key"/> (null closes it). A change resets the drawer state.</summary>
    private void SetDrawer(string? key)
    {
    }

    /// <summary>The listing whose drawer is open, or null.</summary>
    public string? DrawerKey => default !;

    /// <summary>
    /// INSTALLSIDES1: the expand button (and the drawer's Collapse): open this row's drawer, or close
    /// it when it is the open one. Nothing else opens or closes a drawer — not a click on the row, its
    /// title or any of its buttons.
    ///
    /// <para>INSTALLSIDES2 (user feedback 2026-10-03: "the collapse and expansion of the drawers moves
    /// the whole window around, it should stay where it is"): the list stays still. The clicked row
    /// is measured before the rebuild and put back at the same distance from the viewport's top after
    /// it — opening row B while drawer A above it closes is compensated, so B does not jump. A drawer
    /// that reaches below the viewport is left there for the player to scroll to.</para>
    /// </summary>
    public void ToggleDrawer(string key)
    {
    }

    private string? _anchorKey;
    private float? _anchorY;
    /// <summary>The clicked row's top from the list viewport's top edge now, or null when it cannot be measured.</summary>
    private float? MeasureRowY(string key)
    {
        return default !;
    }

    /// <summary>
    /// Tests: stands in for the runtime's row measurement — (row key, the wanted distance or null to
    /// measure only) → (the row's distance now, the offset held afterwards). Null in the game.
    /// </summary>
    internal Func<string, float?, (float RowY, float Offset)?>? AnchorProbe { get; set; }
    public bool MoreInfoExpanded => default !;

    /// <summary>
    /// INSTALLSIDES1: the drawer shows every fact in its scrolling body, so there is no
    /// <c>More info</c> switch any more; this only flips the remembered flag a bridge may still read.
    /// </summary>
    public void ToggleMoreInfo()
    {
    }

    /// <summary>INSTALLSIDES2 item 4: the README reader window is open.</summary>
    public bool FullDescriptionShown => default !;

    private UiDialog? _readerDialog;
    /// <summary>The reader dialog's kind (its readback and <c>dialog</c> bridge name).</summary>
    public const string ReaderDialogKind = "readme";
    /// <summary>
    /// INSTALLSIDES2 item 4 (option A): <c>Read full description</c> opens the whole README in its own
    /// reader window — the game's popup with one scrolling text block (headings, body and code as
    /// the drawer drew them) and <c>Close</c>. The drawer stays compact and the list does not move.
    /// </summary>
    public void ShowFullDescription()
    {
    }

    internal bool OpenReader(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The whole README as reader lines (the one-liner first when the README does not repeat it).</summary>
    internal List<CellLine> ReaderLines(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Pane teardown (ModsMenu.ReleaseTabWorkspace): cancel the active download and forget the approval.</summary>
    public void CancelDownload()
    {
    }

    private void ResetFlow()
    {
    }

    private void RequestDetailRebuild()
    {
    }

    // ---- The DL1 flow ------------------------------------------------------------------
    public Task? ActiveDownload => default !;
    public InstallActionPhase Phase => default !;
    public int DroppedCompletions => default !;
    public string? ApprovedPlanHash => default !;
    public InstallPlan? LastPlan => default !;
    public ExecuteCallResult? LastExecuteResult => default !;
    public string? ActionError => default !;
    /// <summary>
    /// INSTALLUX1 item 2: the per-row target chooser is gone — the target comes from
    /// <c>[Install] DefaultTarget</c> — so this is always false. Kept because the
    /// <c>action.chooser</c> readback keeps its key.
    /// </summary>
    public bool TargetChooserOpen => default !;
    /// <summary>INSTALLUX1 item 1: the download + inspection behind the open box has finished (readback <c>plan.ready</c>).</summary>
    public bool PromptPlanReady => default !;
    /// <summary>INSTALLUX1 item 1: why the open install box cannot install anything, or null.</summary>
    public string? PromptRefusal => default !;
    /// <summary>INSTALLUX1 item 1: a Yes pressed before the inspection finished, waiting to be honored.</summary>
    internal bool PromptYesPending => default !;

    public static string PhaseName(InstallActionPhase phase)
    {
        return default !;
    }

    public static string TargetName(InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// Player action: the row's or the drawer's Install button. Opens the drawer for the
    /// listing, then downloads and checks it (<see cref = "InstallModsCopy.Installing"/>); once
    /// inspected, a single target executes to pending at once and more than one target shows
    /// the chooser, where the chosen target writes at once (job CONF2: the click on the action is
    /// the intent, so there is no second Confirm). Installed, pending, tool and busy rows ignore the click
    /// (an installed row opens its drawer instead).
    /// </summary>
    public bool OnInstallClick(string key)
    {
        return default !;
    }

    // ---- INSTALLUX1 item 2: the target comes from the setting ---------------------------
    /// <summary>
    /// INSTALLUX1 item 2: the <c>[Install] DefaultTarget</c> setting, read through
    /// <c>ConfigHelper</c> in the game and substituted by tests. A pane whose key was never bound
    /// reads <see cref = "DefaultInstallTarget.Default"/>.
    /// </summary>
    internal Func<DefaultInstallTargetSetting>? DefaultTargetProbe { get; set; }

    /// <summary>The setting this pane is installing by.</summary>
    public DefaultInstallTargetSetting DefaultTargetSetting
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// INSTALLUX1 item 2: the target one listing installs to, and whether a local-server answer had
    /// to fall back to the client because Configuration has no validated folder.
    /// </summary>
    public ResolvedInstallTarget ResolvedTargetFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>LOCALONLY1 tests: whether a listing comes from this PC's local test source. Null asks the catalog service.</summary>
    internal Func<CatalogEntry, bool>? LocalListingProbe { get; set; }

    /// <summary>LOCALONLY1: the listing is this PC's local test source's (<c>[Install] LocalIndexPath</c>).</summary>
    internal bool IsLocalListing(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// LOCALONLY1 (live 2026-10-07: a both-sides install of a local test package sent its server half, which the server
    /// refused as not on Thunderstore): on the remote route the connected server cannot fetch a listing that only this PC's
    /// local test source carries, so no server install is offered or sent for it.
    /// </summary>
    internal bool LocalOnlyOnRemote(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// F16 (live 2026-10-07): the connected server's own local test index offers this listing (its status says so), so the
    /// server installs it from there: its Server cell offers Install/Update and names that source. Null otherwise.
    /// </summary>
    internal RemoteServerRow? ServerLocalOffer(CatalogEntry entry)
    {
        return default !;
    }

    // ---- REMOTEINST1: the server route --------------------------------------------------------
    /// <summary>The connected server's remote-install channel. Null keeps the pane exactly as it was.</summary>
    internal RemoteInstallClient? RemoteServer { get; set; }
    /// <summary>The route the one Server target takes now. Null derives it from the local folder alone.</summary>
    internal Func<ServerRoute>? ServerRouteProbe { get; set; }
    /// <summary>
    /// CONFIRMTARGET1: which server a remote (true) or local-folder (false) step touches. Null
    /// derives the local one from this pane's validated folder and its <c>ServerHostSettings.json</c>
    /// name, and leaves the remote one unnamed.
    /// </summary>
    internal Func<bool, ServerIdentity>? ServerIdentityProbe { get; set; }

    private string _hostNameRoot;
    private string _hostName;
    private long _hostNameAtTicks;
    /// <summary>CONFIRMTARGET1: the server one step touches, for the words that name it.</summary>
    internal ServerIdentity ServerIdentityFor(bool remote)
    {
        return default !;
    }

    /// <summary>The folder's server name, re-read at most every two seconds (a build asks per row).</summary>
    private string LocalHostName(string root)
    {
        return default !;
    }

    /// <summary>
    /// CONFIRMTARGET1: the server an install, update or uninstall confirmation touches, and whether
    /// this game is written too. Null when the step touches only this game (or fell back to it).
    /// </summary>
    internal (ServerIdentity? Server, bool Both) PromptServerFor(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1 / F20: send the graceful Stop server request with this nonce (the pending bar's
    /// Stop server to apply and the drawer's Save and stop server). Wired to
    /// <see cref = "ServerProcessControl.SubmitCommand"/>; null hides both buttons. Never restarts.
    /// </summary>
    internal Func<int, bool>? RemoteRestartRequest { get; set; }

    /// <summary>
    /// The server route this pane installs by. INSTALLSIDES1: with a server picker, the picked
    /// server's route — the connected one keeps the selector's route, a local folder is the local
    /// route once it is the configured folder, and the private games and None have no route.
    /// </summary>
    public ServerRoute CurrentRoute
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The route the selector decided from the connection and the configured folder (REMOTEINST1).</summary>
    private ServerRoute DecidedRoute
    {
        get
        {
            return default !;
        }
    }

    // ---- INSTALLSIDES1: the server picker -----------------------------------------------------
    /// <summary>
    /// The facts the picker's list is built from (connected server, configured folder, folders found
    /// on this PC). Set by the Mods menu; null (tests, an older wiring) means no picker: the Server
    /// column follows the route as before.
    /// </summary>
    internal Func<ServerPickerInputs>? ServerPickerProbe { get; set; }
    /// <summary>
    /// Make a picked local folder the configured one (<c>[Mods] DedicatedServerPath</c>, validated);
    /// returns the refusal, or null when it was applied. Set by the Mods menu.
    /// </summary>
    internal Func<string, string?>? ApplyServerFolder { get; set; }
    /// <summary>
    /// Whether the private games this client hosts share its plugins folder
    /// (<c>HostedServerPluginsMode.Shared</c>, the default). Set by the Mods menu; null reads shared.
    /// </summary>
    internal Func<bool>? PrivateGamesSharedProbe { get; set; }

    private ServerPickerInputs? _pickerInputs;
    private long _pickerInputsAt;
    /// <summary>The picker's facts, read at most every two seconds (a build asks per row).</summary>
    private ServerPickerInputs? PickerInputs
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Drop the cached picker facts (a pick, a configured-folder change).</summary>
    internal void ForgetPickerInputs()
    {
    }

    /// <summary>The picker's entries now, in order; empty without a picker.</summary>
    internal IReadOnlyList<ServerPickEntry> PickerEntries()
    {
        return default !;
    }

    /// <summary>The server the Server column acts on, or null without a picker.</summary>
    internal ServerPickEntry? PickedServer
    {
        get
        {
            return default !;
        }
    }

    /// <summary>What the Server column is pointed at.</summary>
    internal ServerTargetKind ServerTarget
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The Server column's header caption.</summary>
    internal string ServerHeaderCaption()
    {
        return default !;
    }

    /// <summary>
    /// The player picked <paramref name = "id"/> in the server picker. A dedicated-server folder that is
    /// not the configured one is applied first (validated); a refusal keeps the old pick and says why.
    /// </summary>
    internal bool PickServer(string id)
    {
        return default !;
    }

    private string? _pickerError;
    /// <summary>
    /// The last pick, for the catalog a configured-folder change rebuilds (its pane starts with this
    /// pick rather than the default). A plain string: it dies with this Core generation.
    /// </summary>
    internal static string? RememberedPick { get; set; }
    /// <summary>Why the last pick was refused, or null.</summary>
    internal string? PickerError => default !;

    private UiDialog? _pickerDialog;
    /// <summary>
    /// The picker's dropdown bar was pressed: the game's popup with one button per server (the
    /// current one marked), <c>Cancel</c> to keep it.
    /// </summary>
    /// <summary>The picker dialog's body: what the pick does, then which server this client is connected to.</summary>
    private static string PickerBody(IReadOnlyList<ServerPickEntry> entries)
    {
        return default !;
    }

    internal bool OpenServerPicker()
    {
        return default !;
    }

    /// <summary>INSTALLSIDES1 readback <c>picker {picked, entries[], error, target}</c>.</summary>
    internal Dictionary<string, object?> PickerToWidget()
    {
        return default !;
    }

    // ---- INSTALLSIDES1: the two side cells --------------------------------------------------------
    private Dictionary<string, SideCellsDecision>? _sideMemo;
    /// <summary>Both cells of one listing (memoized for one build: the row, its readback and its clicks ask together).</summary>
    internal SideCellsDecision SideCellsFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The facts the per-side decision reads for one listing.</summary>
    internal SideCellInputs SideCellInputsOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES2 item 3: what the Server column offers a player the route refuses for want of
    /// admin. The connected server's status says whether this player is on its admin list; the
    /// existing <see cref = "AdminAuthFlow"/> decides whether <c>Authenticate as admin</c> applies
    /// (on the list, not authenticated, <c>[Ui] AdminAuthButton</c> on).
    /// </summary>
    internal AdminOffer AdminOfferNow()
    {
        return default !;
    }

    /// <summary>Tests: the admin offer without a server status. Null in the game.</summary>
    internal Func<AdminOffer>? AdminOfferProbe { get; set; }
    /// <summary>Tests and the bridge: what pressing <c>Authenticate as admin</c> runs. Null: the shared flow.</summary>
    internal Func<bool>? AuthenticateAction { get; set; }

    /// <summary>The local install flow is running for <paramref name = "entry"/> on <paramref name = "server"/>'s side.</summary>
    private bool FlowOn(CatalogEntry entry, bool server)
    {
        return default !;
    }

    /// <summary>A local flow's step on that side: <c>Installing…</c> while it downloads or writes; the refusal once planned.</summary>
    private (string Busy, string Refused) FlowWords(CatalogEntry entry, bool server)
    {
        return default !;
    }

    /// <summary>The Client cell's facts: what this client holds, who installed it and what can be done to it here.</summary>
    internal SideHalf ClientHalfOf(CatalogEntry entry)
    {
        return default !;
    }

    private string ClientVersionOf(CatalogEntry entry, InstalledStateResult detected)
    {
        return default !;
    }

    /// <summary>The Server cell's facts for the picked server (local folder or connected).</summary>
    internal SideHalf ServerHalfOf(CatalogEntry entry)
    {
        return default !;
    }

    private string ServerVersionOf(CatalogEntry entry)
    {
        return default !;
    }

    private HashSet<string>? _markedClient;
    private HashSet<string>? _markedServer;
    /// <summary>The listings marked for removal on one side's roots (one ledger read per side per build).</summary>
    private HashSet<string>? MarkedOn(bool server)
    {
        return default !;
    }

    private static bool MarkedMatches(HashSet<string> marked, CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>This client's copy is marked to go at the next game start.</summary>
    private bool ClientRemovalPending(CatalogEntry entry, (string Client, string Server) halves, InstalledStateResult detected)
    {
        return default !;
    }

    /// <summary>The local server's copy is marked to go at its next start.</summary>
    private bool ServerRemovalPending(CatalogEntry entry, (string Client, string Server) halves)
    {
        return default !;
    }

    // ---- INSTALLSIDES1: the side buttons ---------------------------------------------------------
    /// <summary>
    /// A side cell's button. Each acts on that side only and opens the same confirmations and runs
    /// the same executors as before: the local flow for this client or the local server folder, the
    /// remote route for a connected server. A press never opens or closes a drawer.
    /// </summary>
    public bool OnSideClick(string key, bool server, SideButton button)
    {
        return default !;
    }

    /// <summary>
    /// The quiet shortcut under the name: <c>Install on both</c> / <c>Update both</c>. The local
    /// folder takes both halves in one write; a connected server gets its half through the remote
    /// route once this client's half is written.
    /// </summary>
    public bool OnBothClick(string key)
    {
        return default !;
    }

    /// <summary>A pressed side whose target is refused: no box, no download; the reason is the action error.</summary>
    private bool RefuseSideTarget(string? refusal)
    {
        return default !;
    }

    /// <summary>The local install flow with its target fixed to the pressed side (the setting is not read).</summary>
    private bool BeginSideInstall(CatalogEntry entry, InstallTarget target, bool remoteAfter, bool update = false)
    {
        return default !;
    }

    private bool OpenSidePrompt(CatalogEntry entry, InstallPromptKind kind, bool server)
    {
        return default !;
    }

    /// <summary>The preloader's offer for this client's copy of a mod another tool installed, or null.</summary>
    private PlainOffer? PlainClientOffer(CatalogEntry entry)
    {
        return default !;
    }

    private bool InvokePlain(CatalogEntry entry, PlainOffer offer, bool cancel)
    {
        return default !;
    }

    /// <summary>The connected server's ledger row for this listing, when the remote route can manage it.</summary>
    internal RemoteServerRow? RemoteRowFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>REMOTEINST1: the remote state changed (a step, the status, the rows). Refresh the rows in place.</summary>
    internal void NoteRemoteChanged()
    {
    }

    private string? _remoteBuiltSignature;
    private int _remoteRebuilds;
    private int _remoteInPlace;
    /// <summary>REMOTETEST1 readback: remote changes that rebuilt the list, and those applied in place.</summary>
    internal (int Rebuilds, int InPlace) RemoteRefreshCounts => default !;

    /// <summary>The route and the pending bar's counts: what a remote change can alter that only a rebuild redraws.</summary>
    private string RemoteSignature()
    {
        return default !;
    }

    // ---- JOINADMIN1: the alert's server update ---------------------------------------------------
    // The "Players joining" entry point moved from this toolbar to Progenitor's page (Server settings).
    /// <summary>
    /// JOINADMIN1: does the Server cell of the listing for plugin <paramref name = "pluginId"/> offer Update now (the
    /// catalog knows a newer version than the server runs, through a route this player can use)? With
    /// <paramref name = "start"/>, hand off to that Update exactly as its button does: the filters are cleared, the
    /// search names the listing, and the remote update's confirmation opens under its row. False with
    /// <paramref name = "why"/> otherwise.
    /// </summary>
    internal bool ServerUpdateFor(string pluginId, bool start, out string listingKey, out string latest, out string why)
    {
        listingKey = default !;
        latest = default !;
        why = default !;
        return default !;
    }

    /// <summary>Does every button this row's side cells want exist as a button cell in the built row?</summary>
    private bool SideButtonsFit(IUiCellRow row, CatalogEntry entry)
    {
        return default !;
    }

    private bool OpenRemoteInstallPrompt(CatalogEntry entry, RemoteInstallOp op)
    {
        return default !;
    }

    private bool ConfirmRemoteInstall(CatalogEntry entry)
    {
        return default !;
    }

    private bool SendRemote(CatalogEntry entry, RemoteInstallOp op, bool force)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1: send the server copy's uninstall when the remote route manages one. Returns
    /// whether there was a server copy to act on; <paramref name = "sent"/> says whether the request left.
    /// </summary>
    private bool TryRemoteUninstall(CatalogEntry entry, bool force, out bool sent)
    {
        sent = default !;
        return default !;
    }

    /// <summary>
    /// REMOTEINST1: the row of a listing whose server half lives on the connected server, or null
    /// when the local rows decide. A remote-only listing (a Server mod, or the Server setting) is
    /// driven entirely by what the server reported: its step in flight, its ledger row, its last
    /// result.
    /// </summary>
    private InstallRowAction? RemoteActionFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1: a server-side row with no server route says why, in one line — the install
    /// itself still falls back to the client exactly as before.
    /// </summary>
    private InstallRowAction WithRouteNote(CatalogEntry entry, InstallRowAction action)
    {
        return default !;
    }

    /// <summary>Set <see cref = "Target"/> from the setting for this listing. Only an inferred target may fall back to the client.</summary>
    private ResolvedInstallTarget ApplyDefaultTarget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES1: the target the open install box writes to, as decided when it opened — a side
    /// button's own half, else the setting's. Every sentence and fact of the box reads this, so the
    /// box names the side the player pressed.
    /// </summary>
    private ResolvedInstallTarget PromptResolvedFor(CatalogEntry entry)
    {
        return default !;
    }

    private ResolvedInstallTarget? _promptResolved;
    private string? _promptResolvedKey;
    /// <summary>INSTALLSIDES1: which side an uninstall, cancel or keep box acts on. Whole is every earlier caller's.</summary>
    private enum PromptSide
    {
        Whole = 0,
        Client = 1,
        Server = 2,
    }

    private PromptSide _promptSide;
    /// <summary>SRVUNINST1: the open uninstall box is the server copy's <c>Uninstall anyway</c> (sent with force).</summary>
    private bool _promptForce;
    /// <summary>SRVUNINST1 review: the open whole-row Uninstall box's client copy no ledger lists (null: not that box).</summary>
    private (bool Has, string Sentence)? _promptClientPlain;
    /// <summary>SRVUNINST1 review: a Yes that found a different client copy than its box showed (listing key, note).</summary>
    private (string Key, string Note)? _uninstallChanged;
    /// <summary>INSTALLSIDES1 readback <c>action.promptSide</c>.</summary>
    internal string PromptSideName => default !;
    // ---- INSTALL2 item 3: the y/n confirmations ----------------------------------------
    /// <summary>The confirmation open under a row, or <see cref = "InstallPromptKind.None"/>.</summary>
    public InstallPromptKind Prompt => default !;
    /// <summary>The listing the open confirmation belongs to.</summary>
    public string? PromptKey => default !;
    /// <summary>INSTALL2 item 6: the installed mods that need the listing the open Uninstall confirmation would remove.</summary>
    internal IReadOnlyList<string> PromptDependents => default !;
    /// <summary>The planned set behind the open Install confirmation (null when the catalog has no set planner).</summary>
    internal InstallPlanSet? PlanSet => default !;
    /// <summary>The set the last confirmed install wrote.</summary>
    internal ExecuteSetResult? LastExecuteSet => default !;
    /// <summary>The set plan started by the last Install click, for tests to await.</summary>
    internal Task? ActiveSetPlan => default !;

    private bool PromptOpenFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Open one confirmation under <paramref name = "entry"/>'s row, selecting that row so the box is
    /// drawn where the player pressed. The Uninstall box asks for the dependents first (item 6), so
    /// its Yes can read <see cref = "InstallModsCopy.PromptYesUninstallAnyway"/> instead of refusing
    /// after the fact.
    /// </summary>
    private bool OpenPrompt(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>The confirmation's No: nothing is written, and an install's download approval is dropped.</summary>
    public bool PromptNo()
    {
        return default !;
    }

    private void ClosePrompt()
    {
    }

    private string? _yesTarget;
    /// <summary>
    /// LOCALDETECT1 review: where the open install box says each half goes: the resolved target, the remote send, the
    /// client fallback and the server it names (folder or address). The Yes records it; the write must still match.
    /// </summary>
    internal string BoxTargetSignature(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>InstallModsCopy.ServerTargetChanged, logged with both targets; nothing is written.</summary>
    private bool RefuseTargetChanged(string agreed, string now)
    {
        return default !;
    }

    private string? _promptServerRoot;
    private bool _promptServerRootPinned;
    /// <summary>
    /// LOCALDETECT1 review: the server BepInEx root the catalog writes now (live: the catalog's
    /// <c>ServerBepInExRoot</c>, which follows the connection). Null probe: none known, so nothing is pinned.
    /// </summary>
    internal Func<string?>? ServerWriteRootProbe { get; set; }

    private string? ServerWriteRoot()
    {
        return default !;
    }

    /// <summary>
    /// LOCALDETECT1 review: the confirmation names a server folder; if the write root moved since it opened (the player
    /// joined another local server), its Yes refuses rather than write to a folder the box did not name.
    /// </summary>
    internal bool ServerRootMovedSincePrompt()
    {
        return default !;
    }

    private bool RefuseMovedServerRoot()
    {
        return default !;
    }

    /// <summary>
    /// The confirmation's Yes. Install writes the planned set (dependencies first) or, with no set
    /// planner, the single approved plan; Uninstall marks a loaded copy for the next start or unloads a
    /// hot one now; Reactivate drops that mark; Cancel installing deletes the written pending file.
    /// </summary>
    public bool PromptYes()
    {
        return default !;
    }

    /// <summary>LOCALDETECT1 review: the box touches a local server folder, and the write root moved since it opened.</summary>
    private bool PromptMovedOffItsServer(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    private bool ConfirmInstall()
    {
        return default !;
    }

    /// <summary>REMOTEINST1: the server half of a Both install on the remote route.</summary>
    private void SendRemoteHalf(string? key)
    {
    }

    /// <summary>
    /// Fold one written set into the row states: the root decides this row's caption, and every
    /// dependency that was written is a row of its own that is now pending or loaded.
    /// </summary>
    private void AdoptSetResult(ExecuteSetResult written)
    {
    }

    private void NoteWritten(ExecuteMemberResult member)
    {
    }

    private bool ConfirmUninstall(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES1: the Client cell's Uninstall — this client's copy only. A hot copy unloads now;
    /// a loaded one is marked for the next start; nothing on a server is touched.
    /// </summary>
    private bool ConfirmClientUninstall(CatalogEntry entry, bool force, bool hot, Func<string, bool, bool, ServerInstallResult>? marker)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES1: the Server cell's Uninstall — the picked server's copy only. The remote route
    /// sends the server's own uninstall; the local folder cancels a pending copy or marks a loaded one
    /// for that server's next start. This client's copy is never touched.
    /// </summary>
    private bool ConfirmServerUninstall(CatalogEntry entry, bool force)
    {
        return default !;
    }

    /// <summary>
    /// POLISH3 item A: take the local server's half of one listing — delete its downloaded
    /// <c>progenitor-pending/</c> copy (<paramref name = "mark"/> false) or write the marker its next
    /// start honors (<paramref name = "mark"/> true). Never touches the client's roots, so the client
    /// half keeps whichever route its own state asks for. Returns false with
    /// <see cref = "_actionError"/> set when the server root refused.
    /// </summary>
    /// <summary>HOTDEMO1: the local server unloads its copy now when it is removed (see <see cref = "InstallCatalogService.ServerUnloadsNow"/>); a test substitutes <see cref = "ServerUnloadsNowProbe"/>.</summary>
    internal Func<CatalogEntry, bool>? ServerUnloadsNowProbe { get; set; }

    private bool ServerUnloadsNow(CatalogEntry entry, bool log = true)
    {
        return default !;
    }

    private bool ActOnServerHalf(CatalogEntry entry, bool force, bool mark)
    {
        return default !;
    }

    private bool ConfirmReactivate(CatalogEntry entry)
    {
        return default !;
    }

    private bool ConfirmCancelInstall(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Player action: <c>Download and check</c> (the first half of Install). One call per
    /// click while idle, failed or canceled; a second click while busy is ignored. The result
    /// is applied through the marshaler for the page token captured here.
    /// </summary>
    public bool BeginDownloadAndCheck()
    {
        return default !;
    }

    private Task DownloadAndInspectFlowAsync(string key, string version, int token, CancellationToken ct)
    {
        return default !;
    }

    private void CompleteDownload(string key, string version, int token, InspectCallResult result)
    {
    }

    /// <summary>
    /// After a successful inspection: a blocked plan shows <c>Cannot install</c> with the
    /// planner reason; with one target the plan is approved and written at once; with more the
    /// chooser opens and the chosen target is approved and written on its own click (job CONF2).
    /// </summary>
    private bool ContinueAfterInspection()
    {
        return default !;
    }

    /// <summary>
    /// DEPS1: plan the opened listing with its dependency closure. The members are downloaded and
    /// inspected, so this is async; the confirmation opens on the marshaler for the page token
    /// captured here, and a refused set leaves <c>Cannot install — &lt;dep&gt; refused: …</c> under the
    /// row instead of a box that promises an install that cannot happen.
    /// </summary>
    private void BeginSetPlan(Func<string, InstallTarget, CancellationToken, Task<InstallPlanSet>> planner, string key)
    {
    }

    private Task PlanSetAsync(Func<string, InstallTarget, CancellationToken, Task<InstallPlanSet>> planner, string key, InstallTarget target, int token)
    {
        return default !;
    }

    /// <summary>
    /// The inspection finished and the plan is good: the box that has been open since the click
    /// (INSTALLUX1 item 1) is now ready, so its body becomes the full summary and a Yes pressed
    /// while it was checking is honored here — once.
    /// </summary>
    private void OpenInstallPrompt()
    {
    }

    /// <summary>
    /// INSTALLUX1 item 1: the open install box could not be planned. Its body becomes
    /// <c>Cannot install — &lt;reason&gt;</c> and its only button is <c>Close</c>; a Yes that was
    /// waiting is dropped, because there is nothing to say yes to.
    /// </summary>
    private void RefuseOpenInstallPrompt(string? reason)
    {
    }

    /// <summary>The drawer's Cancel of a running download; a review is left (approval dropped).</summary>
    public void CancelPrimary()
    {
    }

    /// <summary>Approve the current plan (the review step). Confirm must follow with the same plan hash.</summary>
    public bool BeginReview()
    {
        return default !;
    }

    /// <summary>
    /// The write: the plan is recomputed and must still hash to the approved one (a
    /// target change or changed bytes refuse it); then execute to pending. A restart plan
    /// leaves the row <see cref = "InstallListingState.Pending"/>; a hot-load plan with an
    /// executor leaves it <see cref = "InstallListingState.Installed"/>.
    /// </summary>
    public ExecuteCallResult ConfirmExecute()
    {
        return default !;
    }

    private static string? HashPendingFile(string? path)
    {
        return default !;
    }

    /// <summary>
    /// Set the target. A change after inspection drops the approval; the plan is recomputed.
    /// INSTALLUX1 item 2 removed the chooser chips that used to call this from the pane; it stays
    /// for <c>ApplyDefaultTarget</c> and the bridge.
    /// </summary>
    public bool SelectTarget(InstallTarget target)
    {
        return default !;
    }

    public bool TrySetTarget(InstallTarget target, LocalServerFolder? server, out string? refusal)
    {
        refusal = default !;
        return default !;
    }

    /// <summary>
    /// Target control. My client is always present and is the default. Local server and
    /// Both appear only after Configuration has a validated folder. Both is never implied
    /// by package metadata. An invalid-later folder keeps the choices visible but unavailable.
    /// </summary>
    public static IReadOnlyList<InstallTargetChoice> TargetChoices(LocalServerFolder? server)
    {
        return default !;
    }

    public static InstallTarget DefaultTarget => default !;

    /// <summary>Package metadata never expands the selected targets. Both is explicit or not used.</summary>
    public static InstallTarget ResolveTarget(InstallTarget? selected, PackageSide side, LocalServerFolder? server)
    {
        return default !;
    }

    public static bool BothImpliedByMetadata(PackageSide side)
    {
        return default !;
    }

    public static bool TargetOperationBlocked(InstallTarget target, LocalServerFolder? server)
    {
        return default !;
    }

    /// <summary>
    /// HOT2: this pane can now hot load. All four gates exist — a reviewed qualification record, an
    /// available Bootstrap admission snapshot, the apply-now executor, and the recheck immediately
    /// before its write — so a confirmed install of an admitted package lands in
    /// <c>progenitor-reload/</c> and the reloader picks it up within a second.
    ///
    /// <para>This is a statement about the <em>lane</em>, not about any one package. The pane itself
    /// still never writes a reload file: it calls <c>_catalog.ExecuteToPending</c>, and the service
    /// routes to <c>HotLoadExecutor</c> only for a plan that is <c>ApplyNowEligible</c> on the root
    /// this process runs. Everything else is still the restart route.</para>
    /// </summary>
    public static bool CanHotLoadFromThisPane => default !;

    /// <summary>
    /// LOCALDETECT1 review: the route is local to a folder other than the configured one (the private game's or the
    /// auto-detected server's), not forced remote, and the catalog's server write root is that folder.
    /// </summary>
    internal bool RouteLocalFolderWritable()
    {
        return default !;
    }

    public PlanCallResult PlanSelected(LocalServerFolder? server)
    {
        return default !;
    }

    public ExecuteCallResult ExecuteToPending(string planHash)
    {
        return default !;
    }

    // ---- Row facts -------------------------------------------------------------------
    /// <summary>A Thunderstore <c>Tools</c> listing: never a plugin, never installable from here.</summary>
    public static bool IsTool(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Thunderstore tags it <c>Tools</c>.</summary>
    public static bool IsToolCategory(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>FIX-NONMODS: a mod manager application (<see cref = "NonModPackages.KnownModManagers"/>, by owner-name).</summary>
    public static bool IsModManager(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The download ceiling a listing is judged against (<c>[Install] MaxDownloadMB</c>); tests may set it.</summary>
    internal static long DownloadLimit
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    private static long? _downloadLimit;
    /// <summary>Tests: go back to the setting.</summary>
    internal static void ResetDownloadLimit()
    {
    }

    /// <summary>FIX-NONMODS: the listing's published package is over the download ceiling.</summary>
    public static bool IsTooLarge(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// The words a never-installable row shows (one rule for the side cells and the status): a tool,
    /// a mod manager app, or a package too large to download.
    /// </summary>
    internal static string NotInstallableText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The drawer's sentence for a never-installable row (empty for a plain tool).</summary>
    internal static string NotInstallableReason(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// MODS2: is this listing the plugin loader? Decided by <see cref = "LoaderPackages"/> from the
    /// listing's own owner/name metadata, never from a display name.
    /// </summary>
    public static bool IsLoader(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// MODS2: rows this menu never installs - a Thunderstore tool and the loader. Pending counts,
    /// filters and the drawer head ask this rather than naming the two states again.
    /// </summary>
    public static bool IsNotInstallable(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Does this plan need a restart? Only a hot-load plan with a live executor does not.</summary>
    public static bool PlanNeedsRestart(InstallPlan? plan)
    {
        return default !;
    }

    /// <summary>Before inspection: the listing's own declaration; after: the plan.</summary>
    public bool NeedsRestart(CatalogEntry entry)
    {
        return default !;
    }

    private bool IsOpen(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The side a listing loads in: the inspector's probe once it has looked, else the listing's derived side.</summary>
    public static PackageSide SideOf(CatalogEntry entry)
    {
        return default !;
    }

    public static CellTone SideTone(PackageSide side)
    {
        return default !;
    }

    /// <summary>The drawer's <c>loads in …</c> phrase for a side (a tool reads <c>—</c>).</summary>
    public static string LoadsIn(PackageSide side, bool tool = false)
    {
        return default !;
    }

    public static string StateName(InstallListingState state)
    {
        return default !;
    }

    /// <summary>
    /// The one install fact of a row: state, button caption and tone, and the note under
    /// the drawer button. Installed state comes from <see cref = "InstalledState.Detect"/> and
    /// this session's writes; the DL1 phase applies to the opened row only.
    /// </summary>
    public InstallRowAction ActionFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// UI polish: an Install or Update button says where it writes — <c>Install</c> (this client),
    /// <c>Install on server</c> (local folder or remote route), <c>Install on both</c> — and never
    /// "· restart"; the Status label after the write says what restart it owes.
    /// </summary>
    private InstallRowAction WithWhereCaption(CatalogEntry entry, InstallRowAction action)
    {
        return default !;
    }

    internal static string WhereCaption(ResolvedInstallTarget resolved, bool update)
    {
        return default !;
    }

    // ---- REMOTEINST1: per-side status ------------------------------------------------------------
    /// <summary>
    /// The connected server's handshake list for one listing: whether the list is known at all, and
    /// the version it lists for this mod (null when it does not list it). Set by the Mods menu.
    /// </summary>
    internal Func<CatalogEntry, (bool Known, string? Version)>? ServerHandshakeProbe { get; set; }
    /// <summary>
    /// Mod compatibility C3: (listing, this client's version, the server's version) is accepted by the connected server's
    /// own judgment (<c>ServerVersionCheck</c> on its requirement: Version matching, per-mod rules, ranges). Null or false:
    /// two different versions are a version mismatch, as before.
    /// </summary>
    internal Func<CatalogEntry, string, string, bool>? ServerAcceptsProbe { get; set; }

    /// <summary>Only a manifest-verified <c>side: both</c> declaration — the mod page's required-server rule.</summary>
    internal static bool NeedsBoth(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The two halves of one listing and where the server half's state came from.</summary>
    internal SideInputs SideInputsOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>A declared both-sided row says which half is missing, pending or older.</summary>
    private InstallRowAction WithSides(CatalogEntry entry, InstallRowAction action)
    {
        return default !;
    }

    /// <summary>Readback <c>sides {client, server, serverSource, needsBoth, mismatch}</c>.</summary>
    internal Dictionary<string, object?> SidesToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// The uninstall confirmation of a declared both-sided mod names exactly which sides it touches,
    /// and a side it cannot reach as left in place.
    /// </summary>
    internal string UninstallSidesSentence(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1 (decided): a copy that lives only on the server names the route that put it
    /// there. The local folder route's rows say "(local folder)"; the remote route's say "(remote)".
    /// A copy on this client keeps today's words.
    /// </summary>
    private InstallRowAction WithLocalRouteWords(CatalogEntry entry, InstallRowAction action)
    {
        return default !;
    }

    private InstallRowAction LocalActionFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 defect B: the sentence a <c>blocked</c> row shows. The plan's own reason when it has
    /// one, else the flow error (a refused dependency set's <c>Cannot install — &lt;dep&gt; refused: …</c>
    /// is only there), else the generic refusal — never empty.
    /// </summary>
    private string BlockedReason(string? planReason)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1: does Progenitor's own install ledger name this listing on either target? Only a
    /// ledgered install offers Remove; anything else is another tool's file and is never touched.
    /// Null probe (the default) means "no ledger view", and the row keeps its Installed caption.
    /// </summary>
    public Func<CatalogEntry, bool>? LedgerProbe { get; set; }
    /// <summary>
    /// INSTORD2: the identity a prior inspection of this listing recorded
    /// (<c>progenitor-cache/identity</c>). Defaults to the catalog service's own cache, so the
    /// drawer and the readback can name the plugin at rest without a download. A test may substitute one.
    /// </summary>
    internal Func<CatalogEntry, OrdinaryIdentityRecord?>? IdentityProbe { get; set; }

    internal OrdinaryIdentityRecord? RestingIdentity(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The <c>Plugin</c> drawer fact: <c>&lt;guid&gt; 1.2.0 · loads in the server</c>. Empty when nothing was inspected.</summary>
    internal string IdentityFact(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1: the Remove executor. Defaults to the catalog service's own ledger-scoped removal;
    /// a test may substitute one. A catalog without it (the empty catalog) cannot remove.
    /// </summary>
    public Func<string, ServerInstallResult>? Remover { get; set; }
    /// <summary>
    /// INSTALL2 item 6: the same removal, forced past the dependents warning. Defaults to the catalog
    /// service's own; falls back to <see cref = "Remover"/> for a catalog that has only the plain one.
    /// </summary>
    internal Func<string, bool, ServerInstallResult>? ForcingRemover { get; set; }
    /// <summary>
    /// INSTALL2 item 4: ask for one listing's loaded copies to be removed at the next start
    /// (<c>true</c>) — the marker and the ledger flag — or drop that request (<c>false</c>, the
    /// Reactivate). Defaults to the catalog service's own; a catalog without it cannot mark, and the
    /// Uninstall then falls back to <see cref = "Remover"/>.
    /// </summary>
    internal Func<string, bool, bool, ServerInstallResult>? UninstallMarker { get; set; }
    /// <summary>INSTALL2 item 4: is this listing's removal already pending on disk? Defaults to the catalog service's ledger read.</summary>
    internal Func<CatalogEntry, bool>? UninstallPendingProbe { get; set; }
    /// <summary>
    /// INSTALL2 item 6: the ledgered packages that need this one, asked <em>before</em> the removal so
    /// the confirmation can warn and offer <see cref = "InstallModsCopy.PromptYesUninstallAnyway"/>.
    /// Defaults to the catalog service's own <c>DependentsOf</c>.
    /// </summary>
    internal Func<string, IReadOnlyList<string>>? DependentsProbe { get; set; }
    /// <summary>
    /// DEPS1/INSTALL2 item 3: plan one listing together with everything it needs. Defaults to the
    /// catalog service's <c>PlanWithDependenciesAsync</c>; a catalog without it falls back to the
    /// plain plan, whose confirmation body names the dependencies without their versions.
    /// </summary>
    internal Func<string, InstallTarget, CancellationToken, Task<InstallPlanSet>>? SetPlanner { get; set; }
    /// <summary>DEPS1/INSTALL2 item 3: write one planned set, dependencies first. Defaults to the catalog service's own.</summary>
    internal Func<InstallPlanSet, ExecuteSetResult>? SetExecutor { get; set; }
    private InstallCatalogService? Service => default !;

    private Func<string, InstallTarget, CancellationToken, Task<InstallPlanSet>>? SetPlannerOrDefault
    {
        get
        {
            return default !;
        }
    }

    private Func<InstallPlanSet, ExecuteSetResult>? SetExecutorOrDefault => default !;

    private ServerInstallResult Remove(string key, bool force)
    {
        return default !;
    }

    /// <summary>
    /// POLISH3 item A: the removal narrowed to one side's roots. The injected seams
    /// (<see cref = "ForcingRemover"/>, <see cref = "Remover"/>) are whole-catalog fakes and are asked
    /// as before — a test that substitutes one is standing in for the roots it cares about — so
    /// scoping only changes what the real catalog service touches.
    /// </summary>
    private ServerInstallResult Remove(string key, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>
    /// POLISH3 item A: mark or unmark one listing on one side's roots. Falls back to the unscoped
    /// <see cref = "Marker"/> seam, which is what the fake catalogs supply.
    /// </summary>
    private ServerInstallResult Mark(string key, bool mark, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 4: mark or unmark one listing; null when this catalog cannot.</summary>
    private Func<string, bool, bool, ServerInstallResult>? Marker
    {
        get
        {
            return default !;
        }
    }

    private IReadOnlyList<string> DependentsOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 item 4: is this listing marked for removal at the next start? This session's own mark
    /// first (a pane rebuilt in the same breath knows it), then the ledger flag on disk.
    /// </summary>
    internal bool UninstallPendingNow(CatalogEntry entry)
    {
        return default !;
    }

    private HashSet<string>? _markedPackages;
    private HashSet<string> MarkedPackages()
    {
        return default !;
    }

    /// <summary>Forget the per-build pending-removal read: a mark, a cancel, a removal or a rebuild.</summary>
    private void ForgetMarkedPackages()
    {
    }

    private bool IsLedgered(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1 player action: Remove. Deletes exactly the pending and promoted files Progenitor's
    /// ledger names for this package (its companions included), drops those rows, and leaves the
    /// row <c>none</c> when nothing was loaded or <c>removed</c> when the process still holds the
    /// assembly. Never touches a file outside the ledger.
    /// </summary>
    public bool OnRemoveClick(string key)
    {
        return default !;
    }

    /// <inheritdoc cref = "OnRemoveClick(string)"/>
    /// <param name = "force">
    /// INSTALL2 item 6: delete it even though other ledgered installs list it as a dependency. Only
    /// the confirmation sets this, and only after its body has named those mods.
    /// </param>
    public bool OnRemoveClick(string key, bool force)
    {
        return default !;
    }

    /// <inheritdoc cref = "OnRemoveClick(string, bool)"/>
    /// <param name = "scope">
    /// POLISH3 item A: which side's roots this call takes the files from.
    /// <see cref = "InstallTarget.Client"/> when the local server's half was already handled on its own
    /// (canceled or marked) and this call owns only the client's; <see cref = "InstallTarget.Both"/>
    /// otherwise, which is every earlier caller's behavior.
    /// </param>
    public bool OnRemoveClick(string key, bool force, InstallTarget scope)
    {
        return default !;
    }

    /// <summary>The last Remove result, for the drawer note and readback.</summary>
    public ServerInstallResult? LastRemoveResult => default !;

    /// <summary>Readback <c>listing {id, state, restart, side, loadsIn, rating, …}</c> of a row.</summary>
    public Dictionary<string, object?> ListingToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// HOT4: what each process holds of this listing — <c>loaded</c> | <c>pending</c> | <c>none</c>
    /// per half. The client half counts as loaded on the same evidence the row's caption uses (the
    /// reloader's report or this session's own hot write), never on the file alone.
    /// </summary>
    internal (string Client, string Server) HalvesOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// POLISH2 item 3: which processes hold a copy of this listing right now —
    /// <see cref = "InstallModsCopy.SidesClient"/> | <see cref = "InstallModsCopy.SidesServer"/> |
    /// <see cref = "InstallModsCopy.SidesBoth"/>, and <see cref = "InstallModsCopy.SidesNone"/> when
    /// nothing the ledger names is on disk. A half counts when it is anything but
    /// <see cref = "InstalledState.HalfNone"/>: a pending half still has a file the uninstall removes.
    /// This is the same reading <see cref = "PendingSides"/> does for the bar, for one listing, and it
    /// is what the uninstall prompt names as the restart it owes.
    /// </summary>
    internal string InstalledSidesOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>POLISH3 item A readback <c>removed.halves {client, server}</c>.</summary>
    internal Dictionary<string, object?> UninstallHalvesToWidget()
    {
        return default !;
    }

    /// <summary>POLISH3 item A: what the last Uninstall did to each half, for the tests and the pane.</summary>
    internal (string Client, string Server) LastUninstallHalves => default !;

    /// <summary>HOT4 readback <c>listing.halves {client, server}</c>.</summary>
    internal Dictionary<string, object?> HalvesToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// HOT4: the drawer's second line for a mixed install — the client half is live and the local
    /// server's is written for its next start. Empty for every other state, including a both-pending
    /// install, whose single "Restart required" head note is already the whole truth.
    /// </summary>
    internal string ServerHalfNote(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>INSTORD2 readback <c>listing.ledger {client, server, version}</c>.</summary>
    internal Dictionary<string, object?> LedgerToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>INSTORD2 readback <c>listing.files [{path, kind, root}]</c> — <c>pending</c>|<c>reload</c>, <c>client</c>|<c>server</c>.</summary>
    internal List<Dictionary<string, object?>> FilesToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// ICON2 readback <c>listing.icon {state, cached, error}</c>: <c>none</c> when the listing has
    /// no icon URL, else the cache's state for it (<c>missing</c> until it is asked for);
    /// <c>cached</c> is true when the bytes came from the disk lane.
    /// </summary>
    public Dictionary<string, object?> IconToWidget(string? url)
    {
        return default !;
    }

    private static string IconStateName(IconState state)
    {
        return default !;
    }

    /// <summary>
    /// ICON2 readback <c>toolbar.icons {ready, queued, loading, failed, inFlightUrl, lastError,
    /// fetches, stalledSeconds}</c>: the counts are over the URLs this build asked for, so a stall
    /// is visible as <c>queued</c> standing still with a non-zero <c>stalledSeconds</c>.
    /// </summary>
    public Dictionary<string, object?> IconsToWidget()
    {
        return default !;
    }

    /// <summary>
    /// <c>action</c> readback of the opened listing: label/state plus the flow <c>phase</c>,
    /// the catalog's live <c>progress</c>, the last <c>error</c>, the current
    /// <c>plan {decision, target, reason, hash, approved}</c> and, once written,
    /// <c>result {path, sha256, alreadyPresent, hotLoaded, serverPendingPath, rechecked}</c> and, after a
    /// Remove, <c>removed {ok, noOp, hotUnloaded, files, skipped}</c> (HOT2).
    /// </summary>
    /// <summary>REMOTEINST1 readback <c>action.route</c>: the route, why it is blocked, and the server copy.</summary>
    internal Dictionary<string, object?> RouteToWidget(CatalogEntry entry)
    {
        return default !;
    }

    internal Dictionary<string, object?> ActionToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>HOT4 readback <c>plan.halves [{target, decision, executorAvailable, reason}]</c>.</summary>
    internal static List<Dictionary<string, object?>> HalvesToWidget(InstallPlan plan)
    {
        return default !;
    }

    /// <summary>INSTORD1 readback <c>plan.dependencies [{package, satisfiedBy}]</c>.</summary>
    private static List<Dictionary<string, object?>> DependenciesToWidget(InstallPlan plan)
    {
        return default !;
    }

    private string? ProgressText()
    {
        return default !;
    }

    public static string DecisionName(InstallDecision decision)
    {
        return default !;
    }

    /// <summary>Listings that load at the next restart: this session's writes plus pending files on disk.</summary>
    public int PendingCount()
    {
        return default !;
    }

    /// <summary>
    /// F20: the pending row's <c>Stop server to apply</c> and the drawer's <c>Save and stop server</c>.
    /// Opens the confirmation (the server, the players this client sees on it, how it starts again);
    /// its yes sends the one graceful stop request (<see cref = "ServerStopRequest"/>). While a request
    /// is in flight a press does nothing. Progenitor never starts the server again from here.
    /// </summary>
    public void RequestRestart()
    {
    }

    internal const string StopDialogKind = "stop-server";
    internal const string StopDialogRowKey = "install-stop-buttons";
    internal const string CellStopYes = "stopYes";
    internal const string CellStopNo = "stopNo";
    internal const string CellStopClose = "stopClose";
    private UiDialog? _stopDialog;
    /// <summary>The stop confirmation on screen, or null.</summary>
    internal UiDialog? StopDialog => default !;

    private void CloseStopDialog()
    {
    }

    /// <summary>F20: the one stop request this pane has out, and its outcome.</summary>
    private readonly ServerStopRequest _stop;
    internal ServerStopRequest StopRequest => default !;

    /// <summary>F20 test seam: the clock the stop request times out by. Null is the wall clock.</summary>
    internal Func<DateTime>? StopClock
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    /// <summary>F20: the reply inbox for a nonce. Null reads <see cref = "StopServerEvents.ReplyFor"/>.</summary>
    internal Func<int, StopServerReply?>? StopReplyProbe { get; set; }
    /// <summary>
    /// F20: the connected players' character names as this client's world lists them, or null when
    /// it cannot tell (not connected, no world). Wired by <c>ModsMenu</c>.
    /// </summary>
    internal Func<IReadOnlyList<string>?>? OnlinePlayersProbe { get; set; }
    /// <summary>F20: true while this client is connected to a server. Null means "cannot tell".</summary>
    internal Func<bool>? ConnectedProbe { get; set; }

    /// <summary>Seconds between reads of the answer while a stop request is in flight.</summary>
    public const double StopPollSeconds = 0.5;
    private IReadOnlyList<string>? OnlinePlayers()
    {
        return default !;
    }

    /// <summary>
    /// "" when the stop may be asked; otherwise why not. The remote route is the connected server
    /// itself. The local route must be the server this client is connected to, running Progenitor —
    /// the same check Preferences' Stop server makes (<see cref = "ServerProcessControl.GracefulAvailable"/>).
    /// </summary>
    private string StopGate(bool remote)
    {
        return default !;
    }

    private static string DefaultDetectedStopGate(string root)
    {
        return default !;
    }

    private static string TrimSep(string path)
    {
        return default !;
    }

    /// <summary>
    /// LOCALDETECT1 review: the auto-detected local server's folder while the route decision makes it the local route
    /// (live: ModsMenu's <c>DetectedRouteBepInExRoot</c>), else null. Its stop takes the stricter gate.
    /// </summary>
    internal Func<string?>? DetectedRouteFolderProbe { get; set; }
    /// <summary>Test seam: the detected server's extra stop gate (root → "" to allow). Null: <see cref = "ServerProcessControl.GracefulAvailableDetected"/>.</summary>
    internal Func<string, string?>? DetectedStopGate { get; set; }

    private string? DetectedRouteFolder()
    {
        return default !;
    }

    /// <summary>Test seam for the local route's gate: root → "" to allow, or why not. Null is <see cref = "ServerProcessControl.GracefulAvailable"/>.</summary>
    internal Func<string, string?>? LocalStopGate { get; set; }
    /// <summary>
    /// Review M-e: the private game's folder while the route decision makes it the local route (live: ModsMenu's
    /// <c>RouteOverrideBepInExRoot</c>; LOCALDETECT1: or the auto-detected local server's folder for this connection), else
    /// null. Null probe: the hosting flag (tests). Save, stop and start again stays the configured folder's only.
    /// </summary>
    internal Func<string?>? HostedRouteFolderProbe { get; set; }

    private string? HostedRouteFolder()
    {
        return default !;
    }

    // Review (L7): the local route's own folder: the hosted private game's while this client hosts one.
    private string LocalStopRoot()
    {
        return default !;
    }

    /// <summary>
    /// F20: the confirmation's yes. Sends the request, relabels and disables the button, and reads
    /// the answer every <see cref = "StopPollSeconds"/> until it ends. On the local route the process
    /// seen before the stop is kept so its launch record is written once it exits, which is what
    /// makes Preferences' Start server available.
    /// </summary>
    private void BeginStop(bool remote, ServerIdentity identity, bool startAgain = false)
    {
    }

    private string _stopRoot;
    private ServerProcessInfo? _stopProcess;
    /// <summary>F20: one read of the answer; the footer follows. Tests call it directly.</summary>
    internal void TickStopRequest()
    {
    }

    // ---- F30: Save, stop and start again (the configured local server Progenitor can start) ------------------------
    private bool _stopStartAgain;
    private volatile string _startAgainLine;
    /// <summary>F30: the footer's line once the start after the stop finished ("" until then).</summary>
    internal string StartAgainLine => default !;
    /// <summary>F30 test seam: runs the start (live: a background thread, never the main thread).</summary>
    internal Action<Action>? StartAgainRunner { get; set; }

    /// <summary>Seconds the start waits for the stopped server's process to exit.</summary>
    internal const int StartAgainExitWaitSeconds = 60;
    /// <summary>
    /// F30: the local route's configured, validated server folder (not a private game this client hosts), whose server
    /// is running now, so its process is what the stop's launch record replays. Never a remote server.
    /// </summary>
    internal bool CanStartAgain()
    {
        return default !;
    }

    private void BeginStartAgain(string root, string name, ServerProcessInfo? stopped, ServerLaunchRecord? record)
    {
    }

    private void ScheduleStartAgainSync()
    {
    }

    private void ScheduleStopTick()
    {
    }

    /// <summary>The pending bar's cells follow the stop request in place: caption, tone and sentence.</summary>
    private void SyncStopCells()
    {
    }

    /// <summary>The bar's sentence: the stop request's line while it has one, else the pending sentence.</summary>
    private string PendingLine(string sentence)
    {
        return default !;
    }

    public bool RestartRequested => default !;

    // ---- Text helpers ------------------------------------------------------------------
    public static string HeadingText(CatalogEntry entry)
    {
        return default !;
    }

    public static string HeaderAuthor(CatalogEntry entry)
    {
        return default !;
    }

    public static string HeaderVersion(CatalogEntry entry)
    {
        return default !;
    }

    public const string ReleasedSourceVersion = "version";
    public const string ReleasedSourcePackage = "package";
    public const string ReleasedSourceNone = "none";
    /// <summary>
    /// <c>YYYY-MM-DD</c> of the release date and where it came from
    /// (<see cref = "ReleasedSourceVersion"/> / <see cref = "ReleasedSourcePackage"/> /
    /// <see cref = "ReleasedSourceNone"/>). Empty when there is none. The index stamp is never a release date.
    /// </summary>
    public static string ReleasedDate(CatalogEntry entry, out string source)
    {
        source = default !;
        return default !;
    }

    public static string ReleasedSourceOf(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The drawer's date: <c>YYYY-MM-DD</c>, or <c>—</c> when none.</summary>
    public static string ReleasedText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: "today" for the short dates — the local date, which decides whether a date
    /// carries its year. A test substitutes a fixed day; null reads the machine's clock.
    /// </summary>
    internal Func<DateTime>? TodayProbe { get; set; }

    private DateTime Today()
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: the Released column — the same release date as the drawer (the version's
    /// <c>date_created</c>, else the package's <c>date_updated</c>) as a short plain date
    /// (<c>Sep 23</c>, <c>Sep '25</c> in another year), or <c>—</c>. The readback's
    /// <c>releasedDate</c> is the full <c>YYYY-MM-DD</c>.
    /// </summary>
    internal string ReleasedShortText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: the file a loaded plugin came from, for the Installed column of a mod another
    /// tool installed. Defaults to <see cref = "InstallTimes.PluginLocation"/>; a test substitutes one.
    /// </summary>
    internal static Func<string, string?>? PluginFileProbe { get; set; }

    private Dictionary<CatalogEntry, InstallTime>? _installedMemo;
    /// <summary>Is this row installed on this machine in a way the Installed column dates?</summary>
    private static bool DatesInstall(InstallListingState state)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: when this machine installed the listing, through the one shared rule
    /// (<see cref = "InstallTimes"/>): the earliest <c>writtenUtc</c> of the install-ledger rows that
    /// name the listing; else, for a mod another tool installed, its plugin file's creation time
    /// (last-write time when that cannot be read); else the file a Progenitor scan found.
    /// <see cref = "InstallTime.Unknown"/> for a listing that is not installed.
    /// </summary>
    internal InstallTime InstalledTimeFor(CatalogEntry entry)
    {
        return default !;
    }

    private InstallTime InstalledTimeNow(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The Installed column's sort key: the install time, or null (sorted last) when not installed.</summary>
    internal DateTime? InstalledUtcFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: the Installed column — the local date this machine installed the listing as a
    /// short plain date, or blank when it is not installed (or nothing says when).
    /// </summary>
    internal string InstalledText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Readback <c>listing.installed {date, utc, source}</c>.</summary>
    private Dictionary<string, object?> InstalledToWidget(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: the row width the column readback resolves against — the Install pane's
    /// full-width row for the last workspace frame (the 1920×1080 fallback before one exists). A
    /// test substitutes a width.
    /// </summary>
    internal Func<float>? ColumnRowWidthProbe { get; set; }

    internal float ColumnRowWidth()
    {
        return default !;
    }

    /// <summary>
    /// Readback <c>header.columns</c>: the stable set, the resolved width of every column at
    /// <see cref = "ColumnRowWidth"/> (0 for a dropped one), the dropped columns in the order they
    /// went, the drop priority itself, and which columns sort.
    /// </summary>
    internal Dictionary<string, object?> ColumnsToWidget()
    {
        return default !;
    }

    /// <summary>The drawer meta line: <c>by dyno · released 2026-08-30 · loads in my client</c> (+ the stale note).</summary>
    public string MetaLine(CatalogEntry entry)
    {
        return default !;
    }

    private static bool TryFormatDate(string? stamp, out string date)
    {
        date = default !;
        return default !;
    }

    /// <summary>ISO timestamp to <c>YYYY-MM-DD</c>. Unknown when the stamp cannot be parsed.</summary>
    public static string FormatReleasedDate(string? stamp)
    {
        return default !;
    }

    /// <summary>The Downloads column: <c>1,234,567</c>, or <c>—</c>.</summary>
    public static string DownloadsText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The drawer's Update tag fact: every tag the author set, without the <c> Update</c> suffix; <c>—</c> when untagged.</summary>
    public static string UpdateTagText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLCOLS1: the note that leads the second line under a listing's name, in the warn tone,
    /// when the listing does not carry the current update's tag — <c>Built for Gloomrot</c> (the
    /// author's last tag), or <c>No update tag</c> when it has none. Empty when it carries the
    /// current tag, and when the current update is unknown. This replaces LIST3's Update column,
    /// which repeated <c>Oakveil</c> on every row while the Current update filter was on.
    /// </summary>
    public static string UpdateNoteText(CatalogEntry entry, string? currentTag)
    {
        return default !;
    }

    public static string DescriptionText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The row's second line: the one-liner collapsed to one line (TMP ellipsis clips it to the cell).</summary>
    public static string ListingSnippet(string? description)
    {
        return default !;
    }

    /// <summary>
    /// The two-line name cell: <c>Name\nby owner</c>. INSTALLSIDES1: the author is the Mod column's
    /// second line (the Author column is gone); the one-liner opens the drawer instead.
    /// </summary>
    public static string NameCellText(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 item 2: the row's two lines as this pane draws them. An uninstalled-but-pending row
    /// replaces the one-liner with <see cref = "InstallModsCopy.UninstalledPendingLine"/> — what the mod
    /// does is no longer the useful sentence when it is on its way out.
    /// </summary>
    internal string RowNameText(CatalogEntry entry)
    {
        return default !;
    }

    public static string DependenciesFact(CatalogEntry entry)
    {
        return default !;
    }

    public static string SizeFact(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The Package fact: <c>zip · 1.2 MB</c>.</summary>
    public static string PackageFact(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Job LIST4 item 1. The drawer head's caption: the one install fact. A tool row has no
    /// install fact to state, so its head is blank rather than claiming a restart either way.
    /// </summary>
    internal static string HeadNoteText(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES2 item 5: the drawer head's note, one part per side the mod uses
    /// (<see cref = "SideCells.RestartNote"/>): the client from the open plan when there is one, else
    /// the listing's own declaration; the server from the picked server's route.
    /// </summary>
    internal string HeadNoteText(CatalogEntry entry, InstallRowAction action)
    {
        return default !;
    }

    /// <summary>
    /// Job LIST4 item B. Is this README block one the drawer already shows above it? A listing
    /// whose README opens by restating its own one-liner ("Removes version watermark") or by
    /// naming itself ("VRising-RemoveBuildNumberLabel", "RemoveBuildNumberLabel") produced four
    /// copies of the same sentence in an expanded drawer. Only an exact block — the trimmed,
    /// whitespace-collapsed text equal to one of those, ignoring case — is dropped: a paragraph
    /// that merely <em>starts</em> with the name is still the description and is kept.
    /// </summary>
    internal static bool IsDuplicateReadmeBlock(string? text, CatalogEntry entry)
    {
        return default !;
    }

    public InstallPaneSurface Surface(bool thunderstoreEnabled, bool nexusEnabled)
    {
        return default !;
    }

    public static string SurfaceMessage(InstallPaneSurface surface, string? error)
    {
        return default !;
    }

    /// <summary>Footer captions the Install tab pins: none since LIST3 item 9 (the pending bar is not a footer).</summary>
    public static IReadOnlyList<string> SidebarFooterCaptions { get; }

    public static bool FooterHasOverviewRefresh
    {
        get
        {
            return default !;
        }
    }

    // ---- Drawer documents -------------------------------------------------------------
    public ListingDocState ReadmeState => default !;
    public string ReadmePlain => default !;
    public int ReadmeBlockCount => default !;
    /// <summary>True once the opened listing's README is known (ready or unavailable).</summary>
    public bool ListingDocumentsSettled => default !;

    /// <summary>
    /// README-STRUCT1: the open drawer shows a README cached as plain text only (before the markdown
    /// was kept): ask the network once for the markdown, then keep what it answers (a failure leaves
    /// the plain text in place and is not retried).
    /// </summary>
    private bool NeedsStructureFetch()
    {
        return default !;
    }

    internal IUiHandle? ReadmeBodyHandle => default !;

    internal object ReadmeToWidget()
    {
        return default !;
    }

    /// <summary>Start the on-demand README fetch for the opened listing (the drawer shows <c>Loading description…</c> meanwhile).</summary>
    public Task<ListingDocumentSet> BeginLoadListingDocuments(CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>Apply a completed fetch on the main thread. Ignores a result for a listing that is no longer open.</summary>
    public void ApplyListingDocuments(ListingDocumentSet documents)
    {
    }

    public static string FormatReadme(string? markdown, string? listingUrl)
    {
        return default !;
    }

    internal static List<MarkdownBlock> FormatReadmeBlocks(string? markdown, string? listingUrl)
    {
        return default !;
    }

    /// <summary>
    /// The drawer's README rows for the opened listing: the catalog's markdown (this
    /// session's fetch) rendered per block, else the plain text adopted from disk one row
    /// per line. Empty while nothing is known.
    /// </summary>
    internal List<MarkdownBlock> ReadmeBlocksFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// Job LIST4 item B: drop the README blocks the drawer already shows above them (see
    /// <see cref = "IsDuplicateReadmeBlock"/>). Filtering here rather than at each call site keeps
    /// the cap, the <c>Read full description</c> split and the readback counts over one list.
    /// </summary>
    internal static List<MarkdownBlock> WithoutDuplicateBlocks(List<MarkdownBlock> blocks, CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// README-STRUCT1: the README markdown for this listing version, from this process's state or the
    /// disk cache's <c>.md</c> file (read once per key), or null.
    /// </summary>
    private string? ReadmeMarkdownFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// README-STRUCT1: the drawer's README is only the plain search text (no markdown in memory or on
    /// disk), so its headings and code would be drawn as paragraphs.
    /// </summary>
    private bool ReadmePlainOnly(CatalogEntry entry)
    {
        return default !;
    }

    private void ResetDocuments()
    {
    }

    private static string DocStateName(ListingDocState state)
    {
        return default !;
    }

    // ---- Build --------------------------------------------------------------------------
    /// <summary>The listing rows as built: key → (row, entry).</summary>
    internal IReadOnlyList<(IUiCellRow Row, CatalogEntry Entry, string? IconUrl)> Rows => default !;
    internal IUiCellRow? ToolbarRow => default !;
    internal IUiCellRow? FilterRow => default !;
    internal IUiCellRow? FilterOnlyRow => default !;
    internal IUiCellHeader? HeaderRow => default !;
    internal IUiCellRow? DrawerHeadRow => default !;
    internal IReadOnlyList<IUiHandle> DrawerHandles => default !;
    internal IUiLabel? DrawerReasonHandle => default !;

    /// <summary>The toolbar's search cell (LIST3): its <see cref = "CellSpec.Text"/> is the field's value, <see cref = "CellSpec.Placeholder"/> the hint.</summary>
    internal CellSpec? SearchCell
    {
        get
        {
            return default !;
        }
    }

    internal IUiLabel? EmptyLabelHandle => default !;
    internal IReadOnlyList<IUiHandle> PendingBarHandles => default !;

    /// <summary>
    /// INSTALLUX2 item 2: the status WORD one row states, or empty when the row has no install to
    /// state. The user: the row must SAY it is installed and offer Uninstall, not hide the removal
    /// behind an `Installed · new` toggle.
    /// </summary>
    /// <remarks>
    /// INSTALLCOLS1: the Status column's text — <c>Installed</c>, <c>Pending restart · to load</c>,
    /// <c>Removed at next start</c> (a ledgered and a plain pending uninstall alike),
    /// <c>Managed elsewhere</c> with the short reason on its second line, <c>Tool, not a plugin</c>.
    /// The column breaks it into at most two lines (<see cref = "InstallColumns.StatusLines"/>).
    /// </remarks>
    internal static string RowStatusText(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>The status text's tone: green installed, yellow pending, orange pending-uninstall, muted managed elsewhere and tools.</summary>
    internal static CellTone RowStatusTone(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX2 item 2: the caption of the button beside the status word — <c>Uninstall</c>,
    /// <c>Reactivate</c>, <c>Cancel</c> — or the row's own caption where there is no status word
    /// (a not-installed row keeps its single Install button). Empty when the row offers nothing.
    /// </summary>
    /// <remarks>
    /// INSTALLCOLS1: every caption says what it does — <c>Cancel install</c>, <c>Cancel uninstall</c>
    /// (the ledgered pending uninstall's <c>Reactivate</c> too), never a bare <c>Cancel</c>. Tools,
    /// the loader and a removed row state their fact and draw no button.
    /// </remarks>
    internal static string RowButtonText(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>
    /// MANAGED1: the label of a row that has no button because this manager did not install it
    /// (<see cref = "InstallModsCopy.ManagedElsewhere"/>). INSTALLCOLS1 draws it as the Status column's
    /// text. Empty whenever the row draws a button, and on every other row.
    /// </summary>
    internal static string RowManagedText(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>The button's tone: the row's own for a plain Install, warn for the two that take a mod away.</summary>
    internal static CellTone RowButtonTone(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX2 item 2 readback <c>listing.actions[]</c>: the buttons this row actually draws.
    /// A row whose only offer is its status word (an install managed elsewhere) lists none.
    /// </summary>
    internal static IReadOnlyList<string> RowActionNames(InstallRowAction action)
    {
        return default !;
    }

    /// <summary>What the preloader can do for a mod another tool installed (see <see cref = "PlainOfferProbe"/>).</summary>
    internal sealed class PlainOffer
    {
        internal bool CanUninstall { get; init; }
        internal bool RemovalPending { get; init; }
        /// <summary>Why it cannot, in a few words ("Shares its folder with another mod"); empty when it can.</summary>
        internal string Why { get; init; }
        /// <summary>A plain note when the last start could not carry out an uninstall; empty otherwise.</summary>
        internal string LastFailure { get; init; }
        /// <summary>
        /// SRVUNINST1: the copy is a DLL in this client's <c>progenitor-reload</c> that no ledger lists (FWALLOW1):
        /// its Uninstall deletes that file now and the reloader unloads it, as on the Mods page.
        /// </summary>
        internal bool Reload { get; init; }
    }

    /// <summary>
    /// SETTINGS1 stage 3 seam: plugin GUID → what the preloader can do for it. The Mods menu sets it
    /// (<c>ModSwitch</c> and <c>PluginFileActions.Identify</c>); null keeps every such row "Managed elsewhere".
    /// </summary>
    internal static Func<string, PlainOffer?>? PlainOfferProbe { get; set; }
    /// <summary>The Uninstall / Cancel press on such a row: (plugin GUID, display name, cancel).</summary>
    internal static Action<string, string, bool>? PlainActionHandler { get; set; }
    /// <summary>
    /// SRVUNINST1: remove such a copy now, without a second confirmation — for a whole-row Uninstall
    /// whose own box already named this client: (plugin GUID, display name) → the sentence of what was
    /// done. A reload-folder copy is deleted (the reloader unloads it); an ordinary plugin gets the
    /// preloader's next-start request. Null: the client copy is left and the row says so.
    /// </summary>
    internal static Func<string, string, string>? PlainUninstallNow { get; set; }
    /// <summary>SRVUNINST1 review: plugin GUID → the sentence of what <see cref = "PlainUninstallNow"/> does to that copy; empty when it cannot.</summary>
    internal static Func<string, string>? PlainUninstallSentence { get; set; }
    /// <summary>
    /// Chat stage 3 (mod links): a listing's Share control was pressed (its catalog key, a Thunderstore
    /// package id). The Mods menu sets it (<c>ModsMenu.ShareCatalog</c>); null draws no share control.
    /// </summary>
    internal static Action<string>? ShareInChat { get; set; }

    /// <summary>Whether a listing offers the share control: a share handler is set and its key is a package id.</summary>
    internal static bool CanShare(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The row's hidden share cell: the quiet button when the listing can be shared, else a plain hidden cell.</summary>
    internal static CellSpec ShareRowCell(CatalogEntry entry)
    {
        return default !;
    }

    private static PlainOffer? PlainOfferFor(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// The row spec of one listing (INSTALLSIDES1, Option A): the expand button, the icon, the Mod
    /// column (name over the author, the update note leading the second line, the quiet
    /// <c>Install on both</c> / <c>Update both</c> shortcut over its right end), Side, the Client and
    /// Server cells (<see cref = "SideCells"/>: each side's words and its own buttons), Released and
    /// Downloads. Widths come from the column model, so the header and every row share them.
    /// </summary>
    internal List<CellSpec> RowCells(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>The side columns' width on this pane's row (<see cref = "InstallColumns.SideColumnWidthFor"/>).</summary>
    internal float SideColumnWidthNow()
    {
        return default !;
    }

    /// <summary>The admin offer a server cell's lock button stands for (its caption while authenticating).</summary>
    private AdminOffer AdminOfferOf(SideCell server)
    {
        return default !;
    }

    /// <summary>
    /// One side's cells: the state words (broken into at most two lines, after the state's glyph) and
    /// its two button slots, all in the side's column (INSTALLSIDES2: the band and the button tint).
    /// </summary>
    private static void AddSideCells(List<CellSpec> cells, SideCell cell, string textKey, string aKey, string bKey, CellColumn column, float columnWidth, AdminOffer admin = AdminOffer.None)
    {
    }

    /// <summary>
    /// INSTALLSIDES2 live review 2: the mark before a side's words. <c>↑</c> means an update only; a
    /// missing half (a both-sided mod one side lacks) is <c>!</c> (WGL4) in the same amber, so the two
    /// cannot be confused. Installed keeps <c>✓</c>.
    /// </summary>
    internal static string SideGlyph(SideCell cell)
    {
        return default !;
    }

    /// <summary>The missing-half mark (U+0021).</summary>
    public const string MissingGlyph = "!";
    /// <summary>Room the state glyph and its space take before the words.</summary>
    private static float GlyphRoom(string glyph)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEFOLLOW1: one side button's laid-out width, the lock's room included. The state words get
    /// the column minus exactly these widths. Live, the Admin only button added the lock glyph's room
    /// but the words' width did not subtract it, so a row with that button was ~25 px wider than its
    /// column and the Mod cell shrank: CastleLink's Client and Server cells sat left of every other row.
    /// </summary>
    internal static float SideButtonCellWidth(string caption, SideButton button)
    {
        return default !;
    }

    /// <summary>The state words' width in a side column of <paramref name = "column"/> px with these buttons shown.</summary>
    internal static float SideTextWidthFor(float column, string captionA, SideButton a, string captionB, SideButton b)
    {
        return default !;
    }

    /// <summary>A side button's caption; the lock reads <c>Authenticating…</c> while the flow runs.</summary>
    internal static string SideButtonCaption(SideButton button, AdminOffer admin = AdminOffer.None)
    {
        return default !;
    }

    /// <summary>
    /// A side button: the game's popup button at its caption's width, tinted to its column, or — with
    /// nothing to offer — a hidden plain cell under the same key, so nothing can press a button the
    /// player cannot see. <c>Admin only</c> (and <c>Authenticating…</c>) is disabled and dim; the lock
    /// glyph before it is drawn only when the font has it.
    /// </summary>
    private static CellSpec SideButtonCell(string key, string caption, SideButton button, CellColumn column, AdminOffer admin = AdminOffer.None)
    {
        return default !;
    }

    /// <summary>
    /// The state words' tone in the kit's cell tones (INSTALLSIDES2 item 1): light green installed,
    /// amber an update or a missing half, pale blue waiting on a restart, muted not installed.
    /// </summary>
    internal static CellTone SideTone(SideCellTone tone)
    {
        return default !;
    }

    /// <summary>A side button's tone: the game's light caption; the popup button draws no color by tone but red for Danger.</summary>
    internal static CellTone SideButtonTone(SideButton button)
    {
        return default !;
    }

    /// <summary>
    /// The header cells: one per column, the same keys and widths as <see cref = "RowCells"/> (a side
    /// column's header spans its text and both button slots). Mod, Client (install date), Released
    /// and Downloads sort; Side and Server do not. The Server caption names the picked server.
    /// </summary>
    internal List<CellSpec> HeaderCells()
    {
        return default !;
    }

    /// <summary>
    /// VANILLA1: listing rows and their drawer use the Mods list's soft row — a faint light hover wash
    /// and a soft gold selected fill — rather than the kit's near-black hover and solid selected fill,
    /// so the two list tabs of the workspace answer the pointer the same way.
    /// </summary>
    internal const bool ListRowsSoft = true;
    /// <summary>The server picker's dropdown bar width on the toolbar.</summary>
    public const float PickerWidth = 360f;
    /// <summary>The <c>Server</c> label before the picker.</summary>
    public const float PickerLabelWidth = 64f;
    /// <summary>
    /// The toolbar cells (LIST3 defects 2–4): the search field at the left and the count as plain
    /// text. INSTALLSIDES1: the server picker at the right — the <c>Server</c> label and the game's
    /// dropdown bar naming the picked server — whenever the Mods menu wired a picker.
    /// </summary>
    internal List<CellSpec> ToolbarCells()
    {
        return default !;
    }

    /// <summary>Floor a flexible chip shrinks to on a narrow row (its caption then ellipsizes).</summary>
    public const float ChipMinWidth = 110f;
    /// <summary>
    /// Slack added to every chip's estimated caption width (LIST3 defect 1): the mean-glyph
    /// estimate under-measures a short capitalized word (<c>Any</c>, <c>Both</c> drew
    /// <c>A…</c> / <c>Bo…</c> live while <c>Server</c> / <c>Client</c> fit), so one glyph's
    /// worth of room is kept on top of the button padding.
    /// </summary>
    public static readonly float ChipCaptionSlack;
    /// <summary>
    /// One fixed width for the four side chips: the widest side caption (<c>Server</c>,
    /// which fit live) plus the slack, so <c>Any</c> and <c>Both</c> can never be narrower
    /// than a caption that is known to fit.
    /// </summary>
    public static readonly float SideChipWidth;
    private static string WidestSideCaption()
    {
        return default !;
    }

    /// <summary>The width a chip asks for: its caption estimate, the button padding and <see cref = "ChipCaptionSlack"/>.</summary>
    internal static float ChipNaturalWidth(string caption)
    {
        return default !;
    }

    /// <summary>
    /// A chip: a button cell sized to its caption. A short chip is fixed at that width; a
    /// <paramref name = "flexible"/> one (the long captions) asks for it and shrinks towards
    /// <see cref = "ChipMinWidth"/> when the row cannot hold everything. <paramref name = "width"/>
    /// fixes the chip at a shared width instead (the side chips).
    /// </summary>
    internal static CellSpec Chip(string key, string caption, bool on, CellAlign align = CellAlign.Left, bool flexible = false, float? width = null)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLFILTERS1 (user, 2026-10-03: "make the filters up top readable, and add a filter for
    /// missing … and needs update"): the first filter row — the <c>Side</c> group (Any · Client ·
    /// Server · Both) and the <c>Show</c> group (All · Installed · Missing a side · Needs update, each
    /// with its match count), single choice each. A selected chip is the filled gold face; the two
    /// attention chips take an amber rim while they have matches.
    /// </summary>
    internal List<CellSpec> SideShowCells()
    {
        return default !;
    }

    /// <summary>Every filter cell of every group, in bar order (Side, Show, Only, the summary, Clear).</summary>
    internal List<CellSpec> FilterCells()
    {
        return default !;
    }

    /// <summary>The Side group: its caption and the four single-choice chips.</summary>
    internal List<CellSpec> SideGroupCells()
    {
        return default !;
    }

    /// <summary>The Show group: its caption and the four single-choice chips with their counts.</summary>
    internal List<CellSpec> ShowGroupCells()
    {
        return default !;
    }

    /// <summary>
    /// The filter rows for a <paramref name = "rowWidth"/> px row, in order: <c>filters</c> (Side and
    /// Show side by side when they fit, else Side alone and <c>filters-show</c> under it) and
    /// <c>filters-only</c>. A group is never split, so it wraps whole to its own line; nothing
    /// shares a line with the search and picker row.
    /// </summary>
    internal List<(string Key, List<CellSpec> Cells)> FilterRowsFor(float rowWidth)
    {
        return default !;
    }

    /// <summary>A row's width at its cells' asks: fixed widths, the floors of the flexible ones, and the gaps.</summary>
    internal static float NaturalWidth(IReadOnlyList<CellSpec> cells)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLFILTERS1: the second filter row — the <c>Only</c> group (No restart needed · Current
    /// game update), independent toggles; the one-line summary of what the list shows; and
    /// <c>Clear filters</c> (off the defaults only). Two rows always, so the groups never crowd the
    /// search and picker row above them at any width.
    /// </summary>
    internal List<CellSpec> OnlyCells()
    {
        return default !;
    }

    /// <summary>The space between two filter groups.</summary>
    public const float GroupGap = 18f;
    private static CellSpec Caption(string key, string text)
    {
        return default !;
    }

    /// <summary>A Show chip: its caption and count, reserved wide enough for a three-digit count.</summary>
    private CellSpec ShowChip(string key, string caption, InstallShowFilter show, IReadOnlyDictionary<InstallShowFilter, int> counts)
    {
        return default !;
    }

    /// <summary>
    /// A Show chip's look: selected — the filled gold face; an attention chip (Missing a side, Needs
    /// update) with matches — the amber rim; otherwise the quiet dark face.
    /// </summary>
    internal static CellTone ShowChipTone(bool on, InstallShowFilter show, int count)
    {
        return default !;
    }

    // ---- INSTALLFILTERS1: the Show predicates and counts -------------------------------------
    /// <summary>
    /// Does one listing's pair of side cells pass <paramref name = "show"/>? The same decision the row
    /// draws (<see cref = "SideCells.Decide"/>), so the filter and the row cannot disagree:
    /// <list type="bullet">
    /// <item><c>Installed</c>: either cell holds a copy — installed, behind the listing, older than
    /// the other side, waiting on a restart or leaving at one.</item>
    /// <item><c>Missing a side</c>: either cell is <c>Missing</c> (<see cref = "SideCells.KindMissing"/>,
    /// drawn <c>! Missing: the server has it</c>): a manifest-verified both-sided mod one side has and
    /// the other lacks. A side the mod does not use, None, and Private games never are.</item>
    /// <item><c>Needs update</c>: either cell is behind the listing (<see cref = "SideCells.KindUpdate"/>)
    /// or older than the other side (<see cref = "SideCells.KindOlder"/>), drawn with <c>↑</c>.</item>
    /// </list>
    /// </summary>
    internal static bool ShowPredicate(SideCellsDecision sides, InstallShowFilter show)
    {
        return default !;
    }

    private static bool HasCopy(SideCell cell)
    {
        return default !;
    }

    private static bool NeedsUpdate(SideCell cell)
    {
        return default !;
    }

    /// <summary>Does the listing pass the Show filter that is on (All passes everything without reading its cells)?</summary>
    internal bool ShowMatches(CatalogEntry entry, InstallShowFilter show)
    {
        return default !;
    }

    /// <summary>
    /// The Show chips' counts: how many listings each choice would show, with the search, the Side
    /// group and the Only toggles as they are (the Show choice itself aside). Recomputed whenever the
    /// filter row is drawn or synced — after a search, a filter click, an install, a picker change
    /// or an index refresh.
    /// </summary>
    internal IReadOnlyDictionary<InstallShowFilter, int> ShowCounts()
    {
        return default !;
    }

    private IReadOnlyDictionary<InstallShowFilter, int>? _lastShowCounts;
    private double _lastCountsMs;
    /// <summary>
    /// LIMITS1 (typing lag): the per-side decisions the Show filter and its counts read, kept across
    /// re-filters. Live, each keystroke spent 114–191 ms in the input handler, re-deciding both side
    /// cells of every listing (installed-state, ledger and route reads) for the counts — and none of
    /// that changes while the player types. Dropped whenever it can change: a build, a new install
    /// scan, an install action on a row, a remote-install update, a picker change.
    /// </summary>
    private readonly Dictionary<string, SideCellsDecision> _sideCache;
    internal SideCellsDecision SideCellsCached(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>Forget the cached per-side decisions (see <see cref = "SideCellsCached"/>).</summary>
    internal void InvalidateSideCache()
    {
    }

    /// <summary>Tests and the readback: how many decisions are cached.</summary>
    internal int SideCacheCount => default !;

    /// <summary>Everything <see cref = "IsVisible"/> asks but the Show choice.</summary>
    private bool VisibleExceptShow(CatalogEntry entry)
    {
        return default !;
    }

    public void SetShowFilter(InstallShowFilter show)
    {
    }

    /// <summary>
    /// The one-line summary beside the Only group: <c>Showing 12 · missing a side · client mods ·
    /// current game update only</c> — the count shown, then each filter that narrows the list.
    /// </summary>
    internal string SummaryText()
    {
        return default !;
    }

    /// <summary>
    /// Build the whole tab into <paramref name = "panel"/>: the pinned search field, the
    /// toolbar, the filter row and the column header, then one row per listing (hidden when
    /// filtered out) with the drawer under the opened one, and the pending bar plus the
    /// footer at the bottom. Nothing here fetches on its own except the READMEs of the rows on
    /// screen (<see cref = "ResumePrefetch"/>, at most <see cref = "ReadmePrefetchBudget"/>) and the visible icons.
    /// </summary>
    public void Build(IUiPanel panel, bool thunderstoreEnabled, bool nexusEnabled, LocalServerFolder? server, Action refreshIndex, Action closeMods, DateTime utcNow)
    {
    }

    /// <summary>
    /// Build the rows a deferred <see cref = "Build"/> left out, in sort order, a frame's budget at a
    /// time. A later build or a disposed panel drops the remainder (by panel and generation). New
    /// rows take the filters as they are now; the count and icons follow once the list is whole.
    /// </summary>
    private void FillRows(IUiPanel panel, int generation)
    {
    }

    /// <summary>One listing's row (and its drawer when it is the opened one). False for a keyless entry.</summary>
    private bool AddListingRow(IUiPanel panel, CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>A side button slot was pressed: act on the button the cell offers in that slot now.</summary>
    internal bool OnSideSlot(string key, bool server, int slot)
    {
        return default !;
    }

    /// <summary>
    /// Build only the first screenful of rows in <see cref = "Build"/> and the rest over the next
    /// frames (<see cref = "FillRows"/>). Off by default, so a caller that reads every row right after
    /// the build still gets them; the Mods menu turns it on when the list opens at its top.
    /// </summary>
    public bool DeferRowFill { get; set; }
    /// <summary>
    /// Runs a <see cref = "FillRows"/> step on a later frame. The pane's post is not that in the game:
    /// work posted from inside the main-thread drain runs in the same drain. Null uses the post
    /// (a test's queue is its own frame).
    /// </summary>
    public Action<Action>? FrameScheduler { get; set; }

    private void NextFrame(Action step)
    {
    }

    /// <summary>Main-thread time one <see cref = "FillRows"/> frame may spend creating rows.</summary>
    public const int FillBudgetMs = 12;
    /// <summary>True while a deferred build still has rows to create.</summary>
    public bool FillPending => default !;

    private List<CatalogEntry>? _unbuilt;
    private int _fillGeneration;
    /// <summary>
    /// INSTALLSIDES2: after a drawer toggle's rebuild, put the clicked row back at the distance from
    /// the viewport's top it had before (<see cref = "ToggleDrawer"/>), once this build's rows are
    /// placed — inside <c>Build</c> they are still an intermediate layout (the LIST4 lesson). The
    /// marshaler is the pane's own; a build that has been replaced since is dropped by panel
    /// identity. No toggle, no write: the list keeps whatever offset it had.
    /// </summary>
    private void AnchorClickedRow()
    {
    }

    private void AnchorRowNow(string key, float wanted)
    {
    }

    /// <summary>
    /// Readback <c>drawer:&lt;key&gt;.anchoredTo {key, rowY, wantedY, offset}</c>: the last toggle's
    /// row, where it was measured after the rebuild (before the write), where it was before the
    /// toggle, and the content offset the list holds afterwards. Null when nothing was anchored.
    /// </summary>
    internal Dictionary<string, object?>? AnchoredToWidget()
    {
        return default !;
    }

    private (string Key, float RowY, float WantedY, float Offset)? _anchoredTo;
    private void ResetHandles()
    {
    }

    /// <summary>
    /// The pending bar, pinned under the list only while a listing waits for a restart
    /// (LIST3 item 9: no Refresh index / Close Mods rows — the index refreshes itself on
    /// open, and Escape or a native tab closes the workspace).
    /// </summary>
    /// <summary>UI polish: the pending action row's cell keys.</summary>
    internal const string PendingRowKey = "install-pending";
    internal const string CellPendingText = "pending-text";
    internal const string CellPendingRestart = "pending-restart";
    /// <summary>
    /// The pending bar's button: <c>Stop server to apply</c> (F20) when a server restart applies the changes
    /// (and a restart route exists), nothing when only a game restart does — nothing in the game can
    /// restart the game.
    /// </summary>
    internal string PendingRestartCaption(string sides)
    {
        return default !;
    }

    private void BuildPendingBar(IUiPanel panel, int pending)
    {
    }

    private readonly List<IUiHandle> _pendingItems;
    private string _pendingBarText;
    /// <summary>The pending action row's sentence (the readback and tests read it).</summary>
    internal string PendingBarText => default !;
    /// <summary>INSTALL2 item 5: the bar's list is expanded.</summary>
    public bool PendingListOpen => default !;

    /// <summary>INSTALL2 item 5: expand or collapse the list of pending mods under the bar.</summary>
    public void TogglePendingList()
    {
    }

    /// <summary>
    /// INSTALL2 item 5: the pending mods, in the list's own order — the ones that load at the next
    /// restart and the ones that go at it.
    /// </summary>
    /// <summary>
    /// CONFIRMTARGET1: one pending row's caption. A change that waits only on a server names it;
    /// one that waits on this game (alone or as well) keeps the plain caption.
    /// </summary>
    internal string PendingItemStateText(string key, bool toLoad)
    {
        return default !;
    }

    private CatalogEntry? FindEntry(string key)
    {
        return default !;
    }

    internal List<(string Key, string Name, InstallListingState State)> PendingItems()
    {
        return default !;
    }

    /// <summary>
    /// POLISH1 defect H readback <c>pending.sides</c>: which processes have to restart for the pending
    /// changes — <c>client</c>, <c>server</c>, <c>both</c>, or <c>none</c> when nothing is pending.
    ///
    /// <para>A pending install's side is where its files are: the <c>pending</c> halves of
    /// <see cref = "HalvesOf(CatalogEntry)"/>, which is read off the ledgered files on disk. A pending
    /// uninstall's side is where the files it will delete are. A row whose sides cannot be read at all
    /// — this session's own write with no ledger view behind it (the tests' fake catalog) — counts as
    /// the client, because the client is this process and the one restart the player controls from
    /// here; that is also exactly what the bar said before this existed.</para>
    /// </summary>
    public string PendingSides()
    {
        return default !;
    }

    /// <summary>INSTALL2 item 4/5: listings whose files go at the next restart.</summary>
    public int PendingUninstallCount()
    {
        return default !;
    }

    /// <summary>
    /// INSTALLSIDES1: the drawer under the opened row — two rows joined to it. The head
    /// (<c>drawer:&lt;key&gt;</c>, <see cref = "InstallDrawerLayout.HeadHeight"/> tall) carries the
    /// <c>Collapse</c> button, the install fact, and the drawer's actions (<c>Read full description</c>,
    /// <c>Configure in Mods</c>, the remote <c>Restart now</c>). The body (<c>drawerBody:&lt;key&gt;</c>)
    /// is one scrolling text block with its own bar: the reasons, the one-liner, the facts and the
    /// README. Both rows are selected, continue the row above (<see cref = "CellRowSpec.JoinAbove"/>:
    /// the accent rail and the fill run through the gaps) and start at
    /// <see cref = "InstallDrawerLayout.Indent"/>, under the mod's name, with a seam joining them to the
    /// row. The body is as tall as <see cref = "InstallDrawerLayout.BodyHeight"/> allows, so row and
    /// drawer take about 80% of the list and the next listing stays in view.
    /// </summary>
    private void BuildDrawer(IUiPanel panel, CatalogEntry entry)
    {
    }

    private IUiCellRow? _drawerBody;
    private float _drawerBodyHeight;
    private float _drawerContentEstimate;
    private int _drawerLines;
    /// <summary>The drawer's scrolling body row, for the readback and the tests.</summary>
    internal IUiCellRow? DrawerBodyRow => default !;

    private float _listViewport;
    /// <summary>
    /// INSTALLSIDES1: the list viewport's height in px (the Mods menu measures it from the workspace
    /// frame, as it does the visible row count). Zero or less leaves the fallback.
    /// </summary>
    public void SetListViewport(float px)
    {
    }

    /// <summary>The list viewport the drawer is sized against.</summary>
    internal float ListViewport => default !;

    /// <summary>
    /// INSTALLSIDES2 item 4: the compact drawer body's text, top to bottom: why an action was refused
    /// or failed, the route and server-half notes, the stale-tag warning, a short description (the
    /// one-liner, then the README's opening paragraphs cut to <see cref = "InstallDrawerLayout.ExcerptChars"/>),
    /// and the facts two to a line (latest version, released, downloads, side, installed here,
    /// requires, NSFW when flagged, package, plugin, update tag). <paramref name = "hasReadme"/> says a
    /// README is known, for the <c>Read full description</c> reader.
    /// </summary>
    /// <summary>
    /// The width one grid column of facts has: half the drawer body's text width, less a gutter
    /// (the second column starts at <see cref = "CellLayout.FactSecondColumnPercent"/>).
    /// </summary>
    internal float FactHalfWidth()
    {
        return default !;
    }

    /// <summary>The air kept between a left-column fact and the right column.</summary>
    internal const float FactGutter = 24f;
    /// <summary>A fact (its label, two spaces and its value, at the body size) fits one grid column.</summary>
    internal static bool FitsHalf((string Label, string Text) fact, float half)
    {
        return default !;
    }

    internal List<CellLine> DrawerLines(CatalogEntry entry, InstallRowAction action, out bool hasReadme)
    {
        hasReadme = default !;
        return default !;
    }

    private static CellLine LineOf(MarkdownBlock block)
    {
        return default !;
    }

    // ---- INSTALL2 item 3: the confirmation's words --------------------------------------
    /// <summary>The confirmation's heading for one row and kind.</summary>
    internal string PromptHeadingText(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// REQRULE6 (user report 2026-10-08: a Simple view Install of a mod "Missing on server" showed Not changed / This client
    /// and Takes effect, and the user could not tell it installs only the server's copy): which sides the box's Yes changes,
    /// and the server it names. The same rule the <c>Not changed</c> fact follows, plus the side buttons and a whole-row
    /// Cancel install, which cancels the halves that are pending.
    /// </summary>
    internal (bool Client, bool Server, ServerIdentity? Id) PromptTouches(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>REQRULE6: the heading's <c>on …</c> / <c>from …</c> words; empty for a box that offers two answers (its facts say which).</summary>
    internal string PromptTargetWords(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// REQRULE6: the first fact after <c>Mod</c>: <c>Installs on</c> / <c>Removes from</c> and the sides, so a server-only
    /// action says so before the server's details. A server-only action also says what this game has, so the box needs no
    /// <c>Not changed</c> line for it.
    /// </summary>
    private DialogFact? TargetFact(CatalogEntry entry, InstallPromptKind kind, (ServerIdentity Server, string BothCaption)? offered)
    {
        return default !;
    }

    /// <summary>CONFIRMTARGET2: the row opens an update — a newer version of a copy already there.</summary>
    private bool IsUpdateRow(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// CONFIRMTARGET2: the facts the install, update and uninstall boxes draw (labels muted,
    /// values bright), with the rows that do not apply left out. Empty for the other kinds.
    /// </summary>
    internal IReadOnlyList<DialogFact> PromptFacts(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// SIMPLESCOPE1 (project rule, 2026-10-07): a confirmation touching a server or a both-sides mod states each side: the
    /// <c>Server</c> and <c>Also on</c> facts name the sides it changes, and <c>Not changed</c> names the side it leaves —
    /// this client on a server-only action, the connected server on a this-PC-only action (for its admin: its copy stays,
    /// it doesn't have this mod, or nothing changes there while its half is unknown; for a player who is not its admin,
    /// its admins manage the server half).
    /// </summary>
    private void AddNotChanged(CatalogEntry entry, InstallPromptKind kind, ServerIdentity? server, bool both, List<DialogFact> facts)
    {
    }

    /// <summary>UNINSTREQ1: the <c>Required by</c> value for this listing's plugin, or empty. Never throws.</summary>
    private string RequiredByFor(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// F6: the server the client cell's install box also offers through its "Yes, install on both" (the configured
    /// folder's server on the local route, the connected one on the remote route) and that button's caption; null
    /// when the box offers no second side.
    /// </summary>
    internal (ServerIdentity Server, string BothCaption)? BothOfferServer(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>F6 follow-up: the both answer's caption of a Server cell install box that also offers this client, or empty.</summary>
    private string ServerCellBothCaption(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <param name = "sidesNamed">F6: the box names each side, so this client's effect is its <c>This client</c> fact.</param>
    private void AddInstallEffectAndRequires(CatalogEntry entry, ServerIdentity? server, List<DialogFact> facts, bool sidesNamed = false)
    {
    }

    /// <summary>
    /// F33 (live 2026-10-08): the connected server's effect from its own status row: a hot copy unloads (or an update
    /// loads) now, a copy loaded at its start goes at its next restart, a pending copy is canceled now. Only a row the
    /// status does not settle keeps "Now if it hot-loads, else at the next server restart".
    /// </summary>
    internal static string RemoteEffect(RemoteServerRow? row, bool uninstall)
    {
        return default !;
    }

    /// <summary>F33: the install box names the server's own local test source when that is where the server installs from.</summary>
    private void AddRemoteSource(CatalogEntry entry, ServerIdentity? server, List<DialogFact> facts)
    {
    }

    /// <summary>The <c>Takes effect</c> value of a plan's decision.</summary>
    internal static string EffectOf(InstallDecision decision, InstallTarget target, bool mixed)
    {
        return default !;
    }

    /// <summary>
    /// REQRULE3 (live 2026-10-08): HotDemo installed on both sides from the client, its server copy hot-loaded by the local
    /// server's reloader, and the uninstall box said "at the next server restart on the server" although the removal deletes
    /// that copy now (HOTDEMO1: <see cref = "ServerUnloadsNow"/>). The box asks the same question the removal does: the local
    /// server's half is loaded, its reload folder is watched from here and the copy is a trusted hot-loadable image. Any other
    /// loaded copy (the server not running, an image that is not hot-loadable) keeps the marker for its next start.
    /// </summary>
    /// <para>Review L1: the removal (<see cref = "ConfirmUninstall"/>, the Server cell's local uninstall) asks this same
    /// function, on any route: the local server folder's copy is the local server's whatever server this client joined.</para>
    private bool LocalServerHalfUnloadsNow(CatalogEntry entry, bool log = false)
    {
        return default !;
    }

    private void AddUninstallEffect(CatalogEntry entry, List<DialogFact> facts)
    {
    }

    /// <summary>
    /// CONFIRMTARGET2: at most one short sentence under the facts, only when something needs saying:
    /// a refusal, a fallback to this game, a restart the change waits on, other mods that need it,
    /// or a copy left where this menu cannot reach. Empty otherwise.
    /// </summary>
    internal string PromptNote(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// The confirmation's body. An install's is DEPS1's own sentences
    /// (<see cref = "InstallSummary.Describe(InstallPlanSet)"/> when the closure was planned, the plain
    /// plan otherwise), so the pane and the bridge say the same words; an uninstall's states what the
    /// removal costs and, when other installs need it, what it breaks (item 6).
    /// </summary>
    internal string PromptBodyText(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1 review: is there a client copy no ledger lists that this row's Uninstall can reach (a
    /// reload-folder DLL, an ordinary plugin), and the sentence of what removing it does (empty: it stays).
    /// </summary>
    internal (bool Has, string Sentence) WholeClientPlain(CatalogEntry entry)
    {
        return default !;
    }

    private string PromptBodyCore(CatalogEntry entry, InstallPromptKind kind, ServerIdentity? server)
    {
        return default !;
    }

    private string DependentsSuffix()
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX1 item 1: the install confirmation's body through its three lives. While the
    /// download and inspection run behind the open box it is the sentences the listing alone
    /// supports plus <c>Checking the package…</c>; when the plan lands it is DEPS1's full
    /// summary; when the plan refused it is <c>Cannot install — &lt;reason&gt;</c>.
    ///
    /// <para>The side word is the LISTING's (Server / Client / Both), not the target's: with the
    /// target coming from a setting, calling a server mod a "Client mod" because the player has no
    /// dedicated server would be false. When the target fell back to the client for want of a
    /// configured local server, the body says so (item 2).</para>
    /// </summary>
    internal string InstallPromptBody(CatalogEntry entry)
    {
        return default !;
    }

    /// <inheritdoc cref = "InstallPromptBody(CatalogEntry)"/>
    internal string InstallPromptBody(CatalogEntry entry, ServerIdentity? server)
    {
        return default !;
    }

    /// <summary>
    /// REMOTEINST1: the sentence a confirmation adds when the server half fell back to the client.
    /// With no server at all it is the sentence every earlier build wrote.
    /// </summary>
    internal static string FallbackSentence(ServerRoute route)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX2 item 3: the confirmation's side word — <c>Client and server mod by …</c> for a
    /// both-sided listing. POLISH3 item D folded that wording into
    /// <see cref = "InstallSummary.SideWord(PackageSide)"/> itself, so this is now a plain forward and
    /// every caller of either answers the same word. It is kept as the pane's named seam because the
    /// prompt tests and the bridge readback both ask for it by this name.
    /// </summary>
    internal static string PromptSideWord(PackageSide side)
    {
        return default !;
    }

    /// <summary>The confirmation's Yes caption; an uninstall that breaks other installs says so on the button.</summary>
    internal string PromptYesText(InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// The Yes button's requested tone: ok for the two that keep a mod, warn for the two that take one away.
    /// The dialog draws a destructive prompt (<see cref = "PromptIsDestructive"/>) in the danger tone instead.
    /// </summary>
    internal static CellTone PromptYesTone(InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>INSTALL2 item 3 readback: <c>action.prompt {kind, heading, body, yes, no, dependents, chooser, target}</c>.</summary>
    internal static string PromptName(InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX2 item 1: where the confirmation's panel comes from. Production leaves this null
    /// and the dialog is built with <c>Ui.Panel</c>; the game-free tests substitute a fake panel.
    /// A pane that has never been built (no <c>_panel</c>) opens no dialog rather than reaching for
    /// a runtime that is not there.
    /// </summary>
    internal Func<string, IUiPanel>? DialogPanelFactory { get; set; }
    /// <summary>The dialog this pane has on screen, or null. INSTALLUX2 item 1.</summary>
    internal UiDialog? PromptDialog => default !;

    private UiDialog? _promptDialog;
    private Func<string, IUiPanel>? DialogFactory()
    {
        return default !;
    }

    /// <summary>
    /// INSTALLUX2 item 1, the user on the INSTALLUX1 build: "it expands like the old behavior asking
    /// me if I want to stall like this instead of popping up a dialogue." The confirmation is a modal
    /// dialog in the middle of the screen now — nothing prompt-shaped is drawn in the row or its
    /// drawer. Only the presentation moved: the state machine
    /// (<see cref = "OpenPrompt"/> / <see cref = "PromptYes"/> / <see cref = "PromptNo"/>), the wording
    /// helpers and the handles (<c>prompt:&lt;key&gt;</c>, <c>promptYes</c> / <c>promptNo</c>, and
    /// <see cref = "CellPromptClose"/> for a refusal) are the ones INSTALL2 and INSTALLUX1 published.
    ///
    /// <para>Called again whenever the box's words change — the plan landing behind an open install
    /// box, a refusal replacing the body, a Yes taken before the inspection finished — because the
    /// kit's dialog is built once from the strings it is handed.</para>
    /// </summary>
    private void ShowPromptDialog(CatalogEntry? entry)
    {
    }

    /// <summary>LIMITS1: what the confirmation offers beyond the pressed side.</summary>
    internal readonly struct BothOffer
    {
        public BothOffer(bool offered, string sideOnlyCaption, string bothCaption, string note)
        {
        }

        public static BothOffer None => default !;
        /// <summary>The box carries a second yes that acts on both sides.</summary>
        public bool Offered { get; }
        /// <summary>The main yes then reads "Yes, client only" / "Yes, server only".</summary>
        public string SideOnlyCaption { get; }
        /// <summary>"Yes, install on both" / "Yes, update both".</summary>
        public string BothCaption { get; }
        /// <summary>Why the other side is not offered, for a mod both sides want; empty otherwise.</summary>
        public string Note { get; }
    }

    /// <summary>
    /// LIMITS1: the install confirmation opened from one side's Install or Update. It offers the
    /// other side too exactly when the row's own <c>Install on both</c> / <c>Update both</c>
    /// shortcut would (both cells carry the same action, so both routes allow it). A mod both sides
    /// want (manifest-verified) whose other side cannot be acted on says why instead: no server
    /// picked, the private games load this client's copy, admin only, or a route that refuses.
    /// </summary>
    internal BothOffer BothOfferFor(CatalogEntry entry, InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>Re-draw the open confirmation from the words it says now.</summary>
    private void ReopenPromptDialog()
    {
    }

    private void ClosePromptDialog()
    {
    }

    /// <summary>
    /// The Install tab's prompts whose Yes takes something away (Uninstall, and Cancel install, which
    /// deletes the downloaded file): Enter does not answer them and their Yes is drawn in the danger tone.
    /// </summary>
    internal static bool PromptIsDestructive(InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>
    /// <see cref = "PromptYesTone"/> in the kit's own tone enum: the dialog block takes a
    /// <see cref = "LabelTone"/>, the row cells a <see cref = "CellTone"/>, and both say the same thing.
    /// </summary>
    internal static LabelTone PromptYesLabelTone(InstallPromptKind kind)
    {
        return default !;
    }

    /// <summary>The confirmation's rows, for the readback and the tests.</summary>
    internal IReadOnlyList<IUiHandle> PromptHandles
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The confirmation's heading row, or null when no box is open.</summary>
    internal IUiLabel? PromptHeadingHandle => default !;

    private static IUiLabel AddBlockLabel(IUiPanel panel, MarkdownBlock block)
    {
        return default !;
    }

    /// <summary>Rewrite a row's side cells and the drawer head's install fact in place (the posted rebuild follows).</summary>
    private void SyncActionCells(CatalogEntry entry)
    {
    }

    private static bool IsButtonCell(IUiCellRow row, string key)
    {
        return default !;
    }

    private void SyncSide(IUiCellRow row, SideCell cell, string textKey, string aKey, string bKey)
    {
    }

    /// <summary>
    /// Show or hide already-built rows and rewrite the toolbar/filter cells in place. Never
    /// rebuilds the panel: the search field stays focused and its handle identity is unchanged.
    /// </summary>
    public void RefilterListings()
    {
    }

    /// <summary>INSTALLSIDES1: the drawer is two rows that always show together.</summary>
    private static bool DrawerHandleWanted(IUiHandle handle)
    {
        return default !;
    }

    // ---- LIMITS1: typing in the search field -------------------------------------------------
    /// <summary>How long after the last keystroke the list re-filters.</summary>
    public const double SearchDebounceSeconds = 0.22;
    /// <summary>A re-filter over this many milliseconds is logged (one frame at 60 fps).</summary>
    public const double RefilterBudgetMs = 16.0;
    private int _searchGeneration;
    private bool _searchPending;
    /// <summary>
    /// A keystroke: re-filter once typing pauses. Each keystroke supersedes the one before (a
    /// generation counter), so a burst of letters costs one re-filter. Without a delayed marshaler
    /// (tests, a pane with no menu) it re-filters at once.
    /// </summary>
    private void ScheduleSearchRefilter()
    {
    }

    /// <summary>SEARCHCLEAR1: re-filter now, superseding a re-filter that was waiting for typing to pause.</summary>
    private void RefilterSearchNow()
    {
    }

    /// <summary>
    /// SEARCHCLEAR1: the workspace closed, so the next open starts with an empty search. The rows are
    /// re-filtered in place (the pane is hidden; a later build reads the empty search).
    /// </summary>
    internal void ResetSearchForClose()
    {
    }

    /// <summary>A search re-filter is waiting for typing to pause.</summary>
    internal bool SearchRefilterPending => default !;

    private int _refilters;
    private double _lastRefilterMs;
    private double _maxRefilterMs;
    private int _lastChangedRows;
    private int _overBudget;
    /// <summary>
    /// The typing budget readback (<c>typing</c> on the toolbar): re-filters run, the last and the
    /// largest one's cost in milliseconds (this pane's own work: the visibility writes, the counts
    /// and the one layout the batch runs), how many rows the last one showed or hid, how many went
    /// over <see cref = "RefilterBudgetMs"/>, and whether one is waiting for typing to pause.
    /// </summary>
    internal Dictionary<string, object?> TypingToWidget()
    {
        return default !;
    }

    private void NoteRefilter(long startTicks, int changedRows)
    {
    }

    private void SyncToolbarAndChips()
    {
    }

    private void SetChip(string key, bool on)
    {
    }

    private void SyncShowChip(string key, string caption, InstallShowFilter show, IReadOnlyDictionary<InstallShowFilter, int> counts)
    {
    }

    // ---- Readback ------------------------------------------------------------------------
    /// <summary>
    /// <c>widget_read</c> extras for a handle this pane built: a listing row carries
    /// <c>listing {id, state, restart, side, loadsIn}</c> (with <c>icon {state, cached, error}</c>);
    /// the toolbar <c>count {shown, filtered, total}</c>, <c>descriptions {state, done, total}</c>,
    /// <c>icons {ready, queued, loading, failed, inFlightUrl, lastError, fetches, stalledSeconds}</c> and <c>sort</c>; the
    /// filter row <c>filters {…}</c>; the header <c>sort</c>; every drawer row
    /// <c>drawer: &lt;id&gt;</c> (the head also <c>action {…}</c>, the first README row
    /// <c>readme {…}</c>); the pending bar <c>pending {count}</c>.
    /// </summary>
    internal bool TryDescribeSidebarRow(IUiHandle handle, out Dictionary<string, object?>? extra)
    {
        extra = default !;
        return default !;
    }

    // ---- Private helpers -------------------------------------------------------------------
    private static string[] SplitTerms(string query)
    {
        return default !;
    }

    private static string CollapseWhitespace(string value)
    {
        return default !;
    }

    private static string PlainUntrusted(string text)
    {
        return default !;
    }

    private static string FormatSize(long bytes)
    {
        return default !;
    }

    private static bool Contains(string? value, string query)
    {
        return default !;
    }
}

/// <summary>
/// LIST3 item 10: the automatic package-index refresh. The last fetched index is kept under
/// <c>BepInEx/progenitor-cache/index.json</c> (its fetch time in <c>index.stamp</c>) and is
/// served the moment the Mods workspace opens; a check then runs once per open and replaces
/// it when it lands. A later open in the same session checks again only when the cache is older
/// than <see cref = "RefreshInterval"/>. Game-free: the fetch and the JSON sink are delegates
/// (<c>InstallCatalogService.LoadIndexFromJson</c> in the client).
///
/// <para>TSTRAFFIC1: in the client the check is a <see cref = "ConditionalIndexFetch"/>: a compressed,
/// conditional request that answers 304 (no body) while Thunderstore's index is unchanged, and
/// which owns the disk copy (body, stamp and validators). The delegate constructor (tests, an
/// older wiring) keeps the old behavior: a plain fetch whose body this class writes.</para>
/// </summary>
internal sealed class InstallIndexRefresher
{
    /// <summary>A cached index younger than this is not refetched by a later open in the same session.</summary>
    public static readonly TimeSpan RefreshInterval;
    public const string CacheFolderName = "progenitor-cache";
    public const string IndexFileName = "index.json";
    public const string StampFileName = "index.stamp";
    private readonly string? _dir;
    private readonly Func<string, string?, CatalogLoadResult> _loadJson;
    private readonly Func<CancellationToken, Task<CatalogTextFetchResult>> _fetch;
    private readonly ConditionalIndexFetch? _conditional;
    private readonly ICatalogClock _clock;
    private readonly object _gate;
    private DateTime? _cacheStampUtc;
    private bool _served;
    private bool _fetchedThisSession;
    private Task<CatalogLoadResult>? _inFlight;
    /// <param name = "bepInExRoot">The BepInEx folder the cache lives under; null keeps the cache in memory only.</param>
    /// <param name = "loadJson">The catalog's JSON sink (<c>LoadIndexFromJson(json, stamp)</c>).</param>
    /// <param name = "fetch">Fetch the index body (<c>CatalogFetcher.FetchTextAsync</c> on the index URL).</param>
    public InstallIndexRefresher(string? bepInExRoot, Func<string, string?, CatalogLoadResult> loadJson, Func<CancellationToken, Task<CatalogTextFetchResult>> fetch, ICatalogClock? clock = null)
    {
    }

    /// <summary>
    /// TSTRAFFIC1: the client wiring. <paramref name = "conditional"/> checks the index (304 reuses the
    /// cached body) and writes the disk copy; its cache must be this root's <c>progenitor-cache</c>.
    /// </summary>
    public InstallIndexRefresher(string? bepInExRoot, Func<string, string?, CatalogLoadResult> loadJson, ConditionalIndexFetch conditional, ICatalogClock? clock = null) : this(bepInExRoot, loadJson, ct => conditional.FetchAsync(ct), clock)
    {
    }

    /// <summary>TSTRAFFIC1: the conditional check behind this refresher, or null (delegate wiring).</summary>
    public ConditionalIndexFetch? Conditional => default !;
    /// <summary>INSTALLERR1: the index URL this refresher reads (its disk copy's), or null (delegate wiring: not known).</summary>
    public string? SourceUrl => default !;
    // LOCALTS1 (live 2026-10-09): the cache served is the one the conditional check writes, which is per index URL
    // (index.json for thunderstore.io, its own file for the dev stand-in). Before, a dev URL served thunderstore.io's copy.
    public string? IndexPath => default !;
    public string? StampPath => default !;

    /// <summary>True once the on-disk index was handed to the catalog this session.</summary>
    public bool CacheServed
    {
        get
        {
            return default !;
        }
    }

    /// <summary>True once a fetch completed successfully this session.</summary>
    public bool FetchedThisSession
    {
        get
        {
            return default !;
        }
    }

    /// <summary>When the index on show (cached or fetched) was fetched; null when nothing is known.</summary>
    public DateTime? CacheStampUtc
    {
        get
        {
            return default !;
        }
    }

    public bool Fetching
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// TSTRAFFIC1: carry this session's check over from the refresher a catalog rebuild replaced (a server folder
    /// change, e.g. joining a local server), so the rebuild does not count as a new session and check again. The
    /// new catalog is still served the cache on the next open.
    /// </summary>
    public void InheritSession(InstallIndexRefresher? previous)
    {
    }

    /// <summary>The stamp of the index on disk, or null when there is none (or it is unreadable).</summary>
    public bool TryReadCacheStamp(out DateTime stampUtc)
    {
        stampUtc = default !;
        return default !;
    }

    /// <summary>
    /// Serve the on-disk index once per session: read it, hand it to the catalog, remember
    /// its stamp. False when there is no cache, it is unreadable, or the catalog refused it.
    /// </summary>
    public bool TryServeCache(out CatalogLoadResult result)
    {
        result = default !;
        return default !;
    }

    /// <summary>
    /// Whether an open should fetch now: the first open of the session always does; a later
    /// one only when the index on show is older than <see cref = "RefreshInterval"/> (or nothing
    /// is on show). Never while a fetch is in flight.
    /// </summary>
    public bool ShouldFetch(DateTime utcNow)
    {
        return default !;
    }

    /// <summary>
    /// Fetch the index, write the cache, hand the body to the catalog. One fetch at a time: a
    /// second call while one runs returns the same task. The result is the catalog's answer
    /// (or the fetch failure); a failure leaves the cache and the catalog untouched.
    /// </summary>
    public Task<CatalogLoadResult> RefreshAsync(CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>
    /// The same; <paramref name = "force"/> (the player's Retry) goes out even while automatic checks are
    /// paused after repeated failures (<see cref = "ConditionalIndexFetch"/>).
    /// </summary>
    public Task<CatalogLoadResult> RefreshAsync(CancellationToken cancellationToken, bool force)
    {
        return default !;
    }

    private Task<CatalogLoadResult> RefreshCoreAsync(CancellationToken cancellationToken, bool force)
    {
        return default !;
    }

    private void WriteCache(string json, string stamp)
    {
    }
}

/// <summary>
/// Coalesces panel <c>Relayout</c> into one <c>RunLayout</c> per filter pass. Nested
/// <see cref = "Begin"/>/<see cref = "End"/> pairs flush only at depth zero, and only
/// when a visibility or text write asked for a layout.
/// </summary>
internal static class UiLayoutBatch
{
    private static int _depth;
    private static int _deferred;
    private static Action? _flush;
    public static void BindFlush(Action? flush)
    {
    }

    public static void Begin()
    {
    }

    public static void End()
    {
    }

    /// <summary>
    /// True when the caller should run layout now. False when a batch is open:
    /// the write is recorded and <see cref = "End"/> drains once.
    /// </summary>
    public static bool ShouldRunLayout()
    {
        return default !;
    }
}
