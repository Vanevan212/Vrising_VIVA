using System;
using System.Collections.Generic;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>
/// SRVUNINST1: the Mods page's Uninstall per side. Live (2026-10-07, ExampleCommandFramework on the
/// connected test server, client copy absent): the page offered Uninstall, its confirmation promised
/// removal from "your local server", and Yes ran only the client's ledger seam, which refused the
/// plugin as not ours in a one-line note. The page now decides each side before it asks
/// (<see cref = "ModUninstallPlan"/>): the client copy by its own remover, the server copy through the
/// Install tab's route — the connected server's admin uninstall (<see cref = "RemoteInstallClient"/>)
/// or the configured local folder. Nothing removable means a disabled button and the reason, never a
/// confirmation; the server's answer becomes the page's note when it arrives.
/// </summary>
public static partial class ModsMenu
{
    /// <summary>Tests: the route the page decides the server copy by. Null: the Install tab's route.</summary>
    internal static Func<ServerRoute>? PageRouteProbe { get; set; }
    /// <summary>Tests: the server a side's words name (true: the connected one). Null: the Install tab's.</summary>
    internal static Func<bool, ServerIdentity>? PageServerIdentityProbe { get; set; }

    // The page whose remote uninstall is in flight: its plugin, the package it was sent as, the
    // client half's sentence to keep in front of the server's, and the server named in the answer.
    private static string _modsRemotePlugin;
    private static string _modsRemotePackage;
    private static string _modsRemoteLead;
    private static ServerIdentity? _modsRemoteServer;
    private static bool _modsRemoteFinished;
    // The Uninstall plan the open box shows (Yes sends exactly this one, or nothing).
    private static ModUninstallPlan? _modPromptPlan;
    /// <summary>The Mods page's remote uninstall being followed (readback), or empty.</summary>
    internal static string ModsRemotePackage => default !;

    private static ServerRoute PageRoute()
    {
        return default !;
    }

    private static ServerIdentity? PageServerIdentity(bool remote)
    {
        return default !;
    }

    /// <summary>
    /// The plan for one page, from the same evidence the page and the Install tab already read: the
    /// row's ledger and provenance, the uninstall seam, the route, and the connected server's rows
    /// (its ledger row for the listing, then its row for this plugin GUID).
    /// </summary>
    private static ModUninstallPlan BuildUninstallPlan(string pluginId, ModsSidebarRow? row, CatalogEntry? evidence, PackageSide side, bool clientHalf, bool serverHalf, bool hot)
    {
        return default !;
    }

    /// <summary>
    /// Carry out a confirmed plan: the client copy by its remover (the seam also takes the local
    /// folder's copy, as it always has), then the server copy through the remote request. Returns the
    /// page's sentence; the server's answer replaces its half when it arrives.
    /// </summary>
    private static string RunUninstallPlan(string pluginId, ModsSidebarRow row, ModPageModel model, ModUninstallPlan plan)
    {
        return default !;
    }

    /// <summary>The Install tab's remote uninstall request for the server copy; the sentence for its first step.</summary>
    private static string SendServerUninstall(string pluginId, ModUninstallPlan plan, string clientNote)
    {
        return default !;
    }

    /// <summary>
    /// The remote channel changed: when it is the page's uninstall, its step or answer becomes the
    /// page's note and the open page is rebuilt (the server's side cell and plan follow its rows). After
    /// a finished step the status is asked again (<see cref = "RemoteInstallClient.Accept(RemoteInstallProgress)"/>);
    /// the page is rebuilt once more when it arrives, then the uninstall is no longer followed.
    /// </summary>
    private static void NoteModPageRemoteChanged()
    {
    }

    // ---- the Install tab's client copy that no ledger lists ------------------------------------
    /// <summary>The Mods list row of a reload-folder plugin no ledger lists (FWALLOW1), or null.</summary>
    private static ModsSidebarRow? ReloadRowOf(string pluginId)
    {
        return default !;
    }

    /// <summary>The dialog tag of the Install tab's reload-folder uninstall.</summary>
    internal const string ReloadUninstallDialogTag = "modReloadUninstall";
    /// <summary>
    /// SRVUNINST1: the Install tab's Uninstall of a reload-folder copy — the Mods page's own FWALLOW1
    /// confirmation and removal (the file is deleted now; the reloader unloads it).
    /// </summary>
    private static void OpenReloadUninstallDialog(ModsSidebarRow row, string name)
    {
    }

    /// <summary>FWALLOW1's removal as one sentence, with the inventory told when it worked.</summary>
    private static string RemoveReloadNow(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>
    /// <see cref = "InstallModsPane.PlainUninstallNow"/>: a whole-row Uninstall's client copy that no ledger
    /// lists, removed by its own remover without a second box.
    /// </summary>
    private static string PlainUninstallNow(string pluginId, string name)
    {
        return default !;
    }

    /// <summary>
    /// <see cref = "InstallModsPane.PlainUninstallSentence"/>: what <see cref = "PlainUninstallNow"/> would do
    /// to this copy, in the words its own box uses (the reload-folder file and every plugin it holds, or
    /// the preloader's move); empty when nothing here can remove it.
    /// </summary>
    private static string PlainUninstallSentence(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1 (live 2026-10-07: an uninstalled HotDemo read "turn it back on in the Mods list"): what this
    /// client has of a required mod the server no longer sees. Turned off (the switch, or the preloader's off copy);
    /// else installed in some form (loaded, or a reload-folder file); else not installed. A key that is a package id
    /// rather than a plugin GUID is not judged (the server notice keeps its own advice).
    /// </summary>
    internal static Networking.RecheckLocalState RecheckLocalStateOf(string key)
    {
        return default !;
    }

    /// <summary>F1: the package keys the install-ledger rows name for <paramref name = "pluginId"/> (any root).</summary>
    internal static IReadOnlyList<string> LedgerPackageKeysOf(string pluginId)
    {
        return default !;
    }

    private static long _reconciledAt;
    /// <summary>
    /// F26: when <paramref name = "row"/> has a pending ledger row, fold the promotions the roots recorded (Bootstrap promotes a
    /// pending copy at that process's start) into the ledgers, at most every two seconds. True when a ledger changed (the
    /// inventory is refreshed then).
    /// </summary>
    internal static bool ReconcileIfPending(ModsSidebarRow row)
    {
        return default !;
    }

    private static bool _ledgerLookupServed;
    /// <summary>
    /// F1 (live 2026-10-07): before the Mods page decides about a ledgered mod, the catalog that maps its plugin id to its
    /// ledger key is there: the cached index served (as an open of the workspace serves it) and the local index merged.
    /// Once per Core generation; cheap afterwards.
    /// </summary>
    internal static void EnsureCatalogForLedger()
    {
    }

    /// <summary>NOTICEOPEN1: the Install Mods catalog lists <paramref name = "key"/> (a plugin GUID). Never throws.</summary>
    internal static bool InstallListedOf(string key)
    {
        return default !;
    }

    /// <summary>
    /// NOTICEOPEN1 (standing rule 2026-10-07): the in-game notice's open button. <c>install</c>: the Mods workspace on the
    /// Install Mods tab with the mod's listing selected (or, when no listing is known, the tab searched for its name);
    /// <c>mods</c>: the Mods list at the mod's page (its switch turns it back on). Opens the workspace first, as a mod link does.
    /// </summary>
    internal static void OpenForPolicyNotice(string kind, string key, string name)
    {
    }

    private static bool SeamServerUnloadsNow(IModUninstallSeam? seam, string pluginId)
    {
        return default !;
    }

    private static bool SeamUnloadsNow(IModUninstallSeam? seam, string pluginId, bool hot)
    {
        return default !;
    }

    private static string Join(string a, string b)
    {
        return default !;
    }

    private static void ResetServerUninstall()
    {
    }
}
