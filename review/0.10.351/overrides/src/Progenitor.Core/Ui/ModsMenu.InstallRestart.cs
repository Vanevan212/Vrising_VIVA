using System;
using System.Collections.Generic;
using Progenitor.Install;
using Progenitor.Networking;
using Progenitor.PluginActions;

namespace Progenitor.Ui;
/// <summary>
/// INSTALLRESTART1: the Mods window's side of the pending-restart bar — the pending client changes it counts, the same bar
/// at the top of the Mods tab's list, the after-restart check, and the bridge's <c>mods_ui restart</c>.
/// </summary>
public static partial class ModsMenu
{
    internal const string ModsRestartTextKey = "mods-restart";
    internal const string ModsRestartButtonKey = "mods-restart-button";
    /// <summary>Tests only: replaces the pending changes (the Install tab's rows and the ledger).</summary>
    internal static Func<IReadOnlyList<PendingClientChange>>? PendingRestartForTests { get; set; }

    /// <summary>
    /// The client changes waiting for a restart: the Install tab's pending rows once its index is loaded, else the client
    /// ledger's pending installs (the Mods tab before the Install tab was opened).
    /// </summary>
    internal static IReadOnlyList<PendingClientChange> ClientPendingRestart()
    {
        return default !;
    }

    /// <summary>
    /// An ordinary plugin marked for removal at the next start (<see cref = "ModSwitch.RequestRemove"/>: the preloader's
    /// request file) waits for a restart as a ledger removal does. Neither the Install tab's rows nor the ledger name a
    /// plugin another tool installed (a loose DLL in <c>BepInEx/plugins</c>, a folder), so without this its removal reached
    /// no Restart offer and <b>Yes, uninstall and restart</b> had nothing to restart for.
    /// </summary>
    internal static List<PendingClientChange> PlainRemovals(PluginFileState? state)
    {
        return default !;
    }

    /// <summary>The restart offer names this mod (by plugin id, else by name).</summary>
    internal static bool OfferCovers(ClientRestartOffer offer, string pluginId, string name)
    {
        return default !;
    }

    /// <summary>Added to the page's note when <b>Yes, uninstall and restart</b> cannot ask for the restart during a join.</summary>
    internal const string RestartAfterUninstallJoining = "Restart once the join has finished.";
    /// <summary>Added to the page's note when the restart offer does not cover the removal.</summary>
    internal const string RestartAfterUninstallNotCovered = "Restart the game to finish the uninstall.";
    /// <summary>
    /// <b>Yes, uninstall and restart</b>, after the removal was marked: the shared restart button (its confirmation, the
    /// Manual-mode <c>Quit to desktop</c> wording, its double-press and mid-join guards), and only when the pending offer
    /// covers this mod, so an unrelated pending change never restarts in its place. Returns <c>confirm</c> when the
    /// confirmation opened, else the sentence to add to the page's note.
    /// </summary>
    internal static string RestartAfterUninstall(string pluginId, string name)
    {
        return default !;
    }

    /// <summary>The note of a combined uninstall and restart: the removal's, then why no confirmation opened (if none did).</summary>
    internal static string NoteAfterUninstallRestart(string removal, string restart)
    {
        return default !;
    }

    private static List<PendingClientChange>? _removals;
    private static long _removalsAt;
    /// <summary>Seconds the client's pending removals are reused (review L-c: a ledger read and a file check per row).</summary>
    internal const double RemovalsCacheSeconds = 5;
    /// <summary>
    /// Review L-c (2026-10-08): the ledger rows marked for removal, read at most every <see cref = "RemovalsCacheSeconds"/>
    /// (the list key asks every 2 s on the main thread). A removal this window marks is seen within that time, and
    /// <see cref = "ForgetLedgerRemovals"/> drops the answer at once.
    /// </summary>
    private static List<PendingClientChange> CachedLedgerRemovals()
    {
        return default !;
    }

    /// <summary>Drop the cached removals (an uninstall or a cancel just changed them).</summary>
    internal static void ForgetLedgerRemovals()
    {
    }

    /// <summary>Each removal the list does not already name (by plugin id or name).</summary>
    internal static void MergeRemovals(List<PendingClientChange> list, IReadOnlyList<PendingClientChange> removals)
    {
    }

    private static IReadOnlyList<InstalledLedgerRow> SafeLedger()
    {
        return default !;
    }

    /// <summary>F28: the client file a ledger row names carries its removal marker (tests replace it).</summary>
    internal static Func<string, bool> ClientRemovalMarked { get; set; }

    private static bool DefaultRemovalMarked(string filePath)
    {
        return default !;
    }

    /// <summary>
    /// F28 (live 2026-10-08): a client mod marked for removal at the next start (the Mods page's Uninstall of a loaded copy,
    /// or the Install tab's) waits for a restart as an install does. The Install tab's rows count only listings in its index,
    /// and the ledger fallback counted only pending downloads, so a removal of a mod the index does not list reached no
    /// Restart offer. Each client ledger row whose file carries the removal marker is one removal, once per package, unless
    /// the list already names that mod.
    /// </summary>
    internal static void AddLedgerRemovals(List<PendingClientChange> list, IReadOnlyList<InstalledLedgerRow> ledger, Func<string, bool> marked)
    {
    }

    private static bool PluginLoadedNow(string id)
    {
        return default !;
    }

    /// <summary>AUTOUPDATE5: a Progenitor release staged for the next launch is one more change the restart applies.</summary>
    private static void AddProgenitorRestart(List<PendingClientChange> list)
    {
    }

    /// <summary>After the restart: whether this start runs the change's plugin (its id, else a loaded row with its name).</summary>
    internal static bool RunsNowAfterRestart(PendingClientChange change)
    {
        return default !;
    }

    /// <summary>The bar's part of the Mods list key: the list is rebuilt when the bar changes.</summary>
    internal static string RestartListKey()
    {
        return default !;
    }

    private static long _restartKeyAt;
    private static string _restartKey;
    /// <summary>
    /// The Mods tab: the same bar at the top of the list (two band rows in the narrow column: the sentence, then the button).
    /// </summary>
    private static void AddListRestartBand(IUiPanel panel)
    {
    }

    /// <summary>
    /// Bridge <c>mods_ui restart</c>: <c>op</c> <c>read</c> (default) the bar and the records; <c>press</c> the button (opens
    /// the confirmation); <c>confirm</c> / <c>cancel</c> answer it; <c>pickup</c> takes a dry run's after-restart record now.
    /// <c>dryRun</c> with <c>confirm</c> writes the records and reports the relaunch without leaving or quitting.
    /// </summary>
    public static object RestartOp(string? op, bool dryRun)
    {
        return default !;
    }
}
