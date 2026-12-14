using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>
/// AUTOUPDATE1 (M6.1): the Mods window's half of client update detection. Wires <see cref = "ClientUpdates"/> to the
/// Install tab's catalog (the index this client already read), runs a detection pass whenever that index changes, and
/// feeds a join screens' fresh index read into the same catalog, so no read is made for updates alone.
/// </summary>
public static partial class ModsMenu
{
    private static bool _updatesWired;
    private static string _updatesRebuildTried;
    /// <summary>The <c>[AutoUpdate] Mods</c> entry (null before the shared config is bound).</summary>
    internal static UpdateMode UpdatesModeSetting
    {
        get
        {
            return default !;
        }
    }

    internal static bool UpdatesPromptSetting
    {
        get
        {
            return default !;
        }
    }

    /// <summary>AUTOUPDATE2: <c>[AutoUpdate] MajorVersions</c> is Automatic.</summary>
    internal static bool UpdatesMajorAutomatic
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Run a detection pass on the index on show (no request). Wires the probes the first time.</summary>
    internal static void RecheckUpdates(string why)
    {
    }

    private static void WireClientUpdates()
    {
    }

    internal const string ModUpdatesLabel = "Updates";
    /// <summary>
    /// The per-mod choice that follows Preferences › Updates › <b>Update mods</b>: <c>Default (Automatic)</c> and so on
    /// (user report 2026-10-09: "Global" did not say where the value lives).
    /// </summary>
    internal const string ModUpdatesDefaultWord = "Default";
    /// <summary>The help line under the mod page's <b>Updates</b> row.</summary>
    internal const string ModUpdatesHelp = "How this mod updates. Default follows Preferences › Updates.";
    /// <summary>The link row under it that opens Preferences at its Updates group (one place in the history).</summary>
    internal const string ModUpdatesLinkKey = "link-preferences-updates";
    internal const string ModUpdatesLinkCaption = "Preferences » Updates";
    /// <summary>The per-mod choice's captions, in <see cref = "ClientAutoUpdate.ModeChoices"/> order. Game-free.</summary>
    internal static string[] ModUpdateChoiceLabels(string defaultWord, string installedVersion)
    {
        return default !;
    }

    /// <summary>
    /// Each choice's short explanation, in the same order (decided 2026-10-09), shown where the kit shows a hovered
    /// option's description (OPTIONHOVER1). Game-free.
    /// </summary>
    internal static string[] ModUpdateChoiceDescriptions(string defaultWord, string installedVersion)
    {
        return default !;
    }

    /// <summary>The mod page link's click (and <c>widget_click label=link-preferences-updates/open</c>).</summary>
    internal static void OpenPreferencesUpdatesFromLink()
    {
    }

    /// <summary>The package whose ledger rows name <paramref name = "pluginId"/>, or empty.</summary>
    internal static string PackageOfPlugin(string pluginId)
    {
        return default !;
    }

    /// <summary>The package key a Progenitor-installed mod's ledger rows name, or empty.</summary>
    internal static string PackageOfRow(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>
    /// AUTOUPDATE2: on a Progenitor-installed mod's page, in its Details grid: <b>Updates</b> (Default (Automatic) / Automatic /
    /// Notify / Off / Keep 1.2.0, the game's dropdown bar) with the <b>Preferences » Updates</b> link under it, <b>Roll back</b>
    /// when an earlier version is kept, and the versions that failed to load with <b>Clear failed versions</b>. MODPAGE2: the
    /// row and each option describe themselves in the description column.
    /// </summary>
    internal static void DrawModUpdateControls(IUiPanel panel, string pluginId, ModsSidebarRow row, ModPagePane? page = null)
    {
    }

    internal const string CellRollBack = "rollback";
    internal const string CellClearFailed = "clear-failed";
    internal const string RollBackHelp = "Put the previous version back now (or at the next start), and keep this mod at it.";
    /// <summary>A text link's caption sits this far inside its button cell (measured live 2026-10-09: 6 px right of the margin).</summary>
    internal const float ModUpdatesLinkCaptionPad = 6f;
    /// <summary>A package the plan needs is installed when the Install tab's own state says so (any tool's copy counts).</summary>
    private static bool DependencyInstalledNow(string key)
    {
        return default !;
    }

    /// <summary>AUTOUPDATE2: one update through the version store (main thread); null when the install route writes it.</summary>
    private static StoreUpdateResult? ApplyThroughStore(PreparedUpdate p, InstallPlanSet set)
    {
        return default !;
    }

    /// <summary>
    /// AUTOUPDATE2 review M2: what can be read about a plugin's load: Bootstrap's admission snapshot (null on an older
    /// Bootstrap), Core's registry outcome (Progenitor plugins only) and the reloader's record of the file (any plugin it
    /// loads; a failed load records its exception). <paramref name = "stem"/> empty: the store's active copy names it.
    /// </summary>
    private static LoadFacts LoadFactsOf(string pluginId, string stem)
    {
        return default !;
    }

    /// <summary>
    /// AUTOUPDATE2: wait until the image is loaded, failed or the deadline passed (<see cref = "LoadCheck"/>: 15 s, pushed back
    /// while the loader is busy, at most 120 s).
    /// </summary>
    private static Task<(LoadVerdict, string)> WaitImageLoaded(string pluginId, string sha)
    {
        return default !;
    }

    /// <summary>AUTOUPDATE2: the apply window's facts now (main thread).</summary>
    private static ApplyWindowFacts ApplyWindowNow()
    {
        return default !;
    }

    private static void AfterUpdateWrite()
    {
    }

    private static bool OpenUpdateConfirm(string title, string body, IReadOnlyList<(string Label, string Value)> facts, string yesCaption, Action onYes, Action onNo)
    {
        return default !;
    }

    private static void ShowUpdateResult(string title, string body)
    {
    }

    /// <summary>
    /// A join screens' read brought a fresh index body (JoinPackageIndex). Feed it to the Install tab's catalog (off the
    /// main thread) so detection sees it, without a request of its own.
    /// </summary>
    internal static void AdoptJoinIndex(string json, string stamp)
    {
    }

    /// <summary>
    /// The title screen: serve the cached index (no request) so the badge is right before any open, and run a pass.
    /// Called once per Core generation from the Mods entry's tick.
    /// </summary>
    internal static void PrimeUpdates()
    {
    }

    private static double _sourceNextCheck;
    /// <summary>
    /// AUTOUPDATE2 (phase 1 open issue 3): <c>[Install] DevThunderstoreUrl</c> takes effect without a Core reload. Every
    /// two seconds (the Mods entry's tick) the index URL the catalog was built for is compared with the one the setting
    /// gives now (the loopback and developer-tree rule of <see cref = "ThunderstoreMirror"/> still decides); on a change the
    /// catalog, its refresher and the Install tab are rebuilt, the new URL's cached index is served and one check is made
    /// (a dev-only setting change, not a timer). Nothing changes while an update or install runs; the next tick retries.
    /// INSTALLERR1 (live 2026-10-14: a URL cleared in a world kept the stand-in's list and checked the old http base): it
    /// runs in a world too, every Install-tab build forces it (<paramref name = "force"/>), and a shown Install tab is redrawn
    /// for the new source (<paramref name = "rebuildPanes"/>). It also watches for the network coming back (<see cref = "WatchNetworkForRetry"/>).
    /// </summary>
    internal static void FollowIndexSource()
    {
    }

    private static bool _followingSource;
    internal static void FollowIndexSource(bool force, bool rebuildPanes)
    {
    }

    private static string _sourceDeferredFor;
    private static bool InstallTabShown => default !;

    /// <summary>
    /// INSTALLERR1: after a source change, the new source's cached index (several MB of JSON) is read and parsed off the
    /// main thread, as the refresh's own body is; then, on the main thread, it is handed to the pane, the one check is
    /// queued (after the cache, so an older copy never lands over a fresher answer) and a shown Install tab is redrawn.
    /// The pane reads as loading meanwhile.
    /// </summary>
    private static void ServeCachedIndexOffThreadThenCheck()
    {
    }

    private static bool? _networkWasUp;
    /// <summary>
    /// INSTALLERR1: the network came back (no usable interface, then one): retry a failed check at once instead of waiting
    /// for the ladder. Read every two seconds, only while the Install tab is shown with a failed check; no event handler is
    /// attached, so nothing is left behind on unload.
    /// </summary>
    private static void WatchNetworkForRetry()
    {
    }

    /// <summary>The index URL the catalog was built for (bridge readback).</summary>
    internal static string CatalogIndexUrl => default !;

    /// <summary>
    /// Bridge (<c>auto_update</c>): the update state, the badge as drawn, the Install tab list and the pre-join prompt.
    /// </summary>
    internal static Dictionary<string, object?> DescribeUpdates()
    {
        return default !;
    }

    /// <summary>
    /// Bridge actions: <c>recheck</c>, <c>pin</c>, <c>unpin</c>, <c>update</c>, <c>update_all</c>; AUTOUPDATE2: <c>auto_run</c>,
    /// <c>rollback</c> (<c>plugin</c>), <c>mode</c> (<c>package</c>, <c>choice</c>), <c>clear_failed</c>, <c>forget_attempts</c>,
    /// <c>start_check</c>, <c>subtitle_dot</c> (<c>choice</c> on/off).
    /// </summary>
    internal static Dictionary<string, object?> UpdatesAction(string action, string? package, string? host = null, int port = 0, string? plugin = null, string? choice = null)
    {
        return default !;
    }
}
