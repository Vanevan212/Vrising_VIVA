using System;
using System.Collections.Generic;
using Progenitor.Install;

namespace Progenitor.Ui;
/// <summary>SRVUNINST1: what removes the client's copy of a mod from the Mods page.</summary>
internal enum ClientRemover
{
    /// <summary>Nothing: no client copy, or one Progenitor cannot tell is its own.</summary>
    None = 0,
    /// <summary>The install ledger, through the uninstall seam (marked for the next start, or unloaded now).</summary>
    Seam = 1,
    /// <summary>FWALLOW1: the one DLL in <c>BepInEx/progenitor-reload</c> that declares it, deleted now.</summary>
    Reload = 2,
}

/// <summary>SRVUNINST1: what removes the server's copy of a mod from the Mods page.</summary>
internal enum ServerRemover
{
    None = 0,
    /// <summary>The connected server's admin uninstall (the Install tab's remote request).</summary>
    Remote = 1,
    /// <summary>The configured local server folder's ledger, through the same seam as the client copy.</summary>
    LocalSeam = 2,
}

/// <summary>SRVUNINST1: the evidence the plan is decided from. Plain values, so every branch has a test.</summary>
internal sealed class ModUninstallFacts
{
    internal string Name { get; init; }
    // ---- the client copy ---------------------------------------------------------------------
    internal bool ClientPresent { get; init; }
    /// <summary>F1: this client's install record names the mod, but no catalog listing maps its plugin id yet.</summary>
    internal bool ClientLedgeredUnresolved { get; init; }
    /// <summary>The remover the caller found for the client copy; <see cref = "ClientRemover.None"/> when none.</summary>
    internal ClientRemover Client { get; init; }
    /// <summary>The seam's copy is the reloader's own, so it unloads now.</summary>
    internal bool ClientHot { get; init; }
    internal string ReloadFile { get; init; }
    internal IReadOnlyList<string> AlsoRemoves { get; init; }
    // ---- the server copy ---------------------------------------------------------------------
    internal bool ServerPresent { get; init; }
    /// <summary>The server route the Install tab uses now (REMOTEINST1).</summary>
    internal ServerRoute Route { get; init; }
    /// <summary>The connected server's ledger row for this mod's listing, or null.</summary>
    internal RemoteServerRow? LedgerRow { get; init; }
    /// <summary>The connected server's row for this plugin GUID (<see cref = "RemotePluginRef"/>), or null.</summary>
    internal RemoteServerRow? PluginRow { get; init; }
    /// <summary>Local route only: the ledger names a copy on the local server folder that the seam resolves.</summary>
    internal bool LocalServerOurs { get; init; }
    /// <summary>F10: that copy goes now: the local server's reloader holds a trusted hot-unloadable image (the server's state).</summary>
    internal bool LocalServerHot { get; init; }
    /// <summary>The server the server copy is on, for the words that name it.</summary>
    internal ServerIdentity? Server { get; init; }
    /// <summary>The listing says the mod runs on the server only.</summary>
    internal bool ServerOnlyMod { get; init; }
    /// <summary>
    /// The server refused this mod's last uninstall for its dependency check and allows the override
    /// (<see cref = "RemoteUninstallForce.Offers"/>): the next one is sent with force, and the confirmation says so.
    /// </summary>
    internal RemoteInstallProgress? LastRefusal { get; init; }
}

/// <summary>
/// SRVUNINST1: what the Mods page's Uninstall does for one mod, per side — decided before the
/// confirmation opens, so the dialog says exactly what will happen and a mod nothing can remove has
/// no confirmation at all, only the reason. Each side is decided as the Install tab decides it: the
/// client copy by its own remover, the server copy by the route (the connected server's admin
/// uninstall, or the configured local folder).
/// </summary>
internal sealed class ModUninstallPlan
{
    // ---- words --------------------------------------------------------------------------------
    internal const string ClientNotOurs = CatalogUninstallSeam.NotOurs;
    /// <summary>F1: a ledgered mod whose listing is not in the catalog yet (never "not ours").</summary>
    internal const string ClientLedgerNotMapped = "Progenitor installed this mod, but its listing is not loaded yet; open Install Mods once, then uninstall it here.";
    internal static string ServerNotOursLocal(string server)
    {
        return default !;
    }

    internal static string ServerUnreported(string server)
    {
        return default !;
    }

    internal static string ServerManagedElsewhere(string server)
    {
        return default !;
    }

    internal static string ServerAlreadyPending(string server)
    {
        return default !;
    }

    internal const string ServerNotConnected = "Join the server as an admin to remove its copy.";
    internal const string ServerNotProgenitor = "The server doesn't run Progenitor, so its copy cannot be removed from here.";
    internal const string ServerChecking = "Checking what this server allows; try again in a moment.";
    internal const string PlayersUnaffected = " Players without it are not affected.";
    /// <summary>The body sentence for the server's copy, from what its row says the server will do.</summary>
    internal static string ServerSentence(string server, RemoteRowState state, bool byPlugin)
    {
        return default !;
    }

    internal static string LocalServerSentence(string server, bool also, bool now = false)
    {
        return default !;
    }

    // ---- the decision -------------------------------------------------------------------------
    internal ClientRemover Client { get; private init; }
    internal ServerRemover Server { get; private init; }
    /// <summary>What the remote request names: a Thunderstore key, or <c>plugin:&lt;guid&gt;</c>.</summary>
    internal string RemotePackage { get; private init; }
    internal RemoteRowState RemoteState { get; private init; }
    internal bool RemoteByPlugin { get; private init; }
    /// <summary>The client copy is unloaded now (else marked for the next start), as the seam decides it.</summary>
    internal bool ClientUnloadsNow { get; private init; }
    /// <summary>F10: the local server folder's copy goes now (that server's reloader holds it), not at its next restart.</summary>
    internal bool ServerUnloadsNow { get; private init; }
    /// <summary>The remote request skips the server's dependency check (after a refusal that allows it).</summary>
    internal bool RemoteForce { get; private init; }
    internal string ClientWhyNot { get; private init; }
    internal string ServerWhyNot { get; private init; }
    /// <summary>The server's name as the page's sentences use it.</summary>
    internal string ServerName { get; private init; }
    /// <summary>The server the server copy is on (for the result note's words).</summary>
    internal ServerIdentity? Identity { get; private init; }
    internal bool CanAct => default !;
    /// <summary>REQRULE6: the heading's <c>from …</c> words: this game, the server, or both, as the removers act.</summary>
    internal string TargetWords => default !;

    /// <summary>The disabled button's reason: each side's own, client first. Empty while the plan can act.</summary>
    internal string WhyNot
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The confirmation's body: one sentence per side that is removed, then what stays.</summary>
    internal string Body { get; private set; }

    internal static ModUninstallPlan Decide(ModUninstallFacts facts)
    {
        return default !;
    }

    private static (ServerRemover Remover, string Why, string Package, RemoteRowState State, bool ByPlugin) DecideServer(ModUninstallFacts facts, string name)
    {
        return default !;
    }

    private static string Compose(ModUninstallPlan plan, ModUninstallFacts facts, string name)
    {
        return default !;
    }

    private static string Lower(string sentence)
    {
        return default !;
    }

    /// <summary>
    /// The page's sentence for the server's answer to its uninstall: the step while it runs, what was
    /// done when it finished, and the server's own reason when it refused or failed.
    /// </summary>
    internal static string ResultNote(RemoteInstallProgress? progress, ServerIdentity? server)
    {
        return default !;
    }

    private static string Capital(string sentence)
    {
        return default !;
    }

    /// <summary>The page's note when Yes finds a different plan than the box showed: nothing is sent.</summary>
    internal const string ChangedNote = "Changed since the box opened, so nothing was done. Check the page and try again.";
    /// <summary>Would the two plans do exactly the same thing, in the same words?</summary>
    internal static bool SameAction(ModUninstallPlan? a, ModUninstallPlan? b)
    {
        return default !;
    }

    /// <summary>The readback of the plan (<c>page-uninstall</c>).</summary>
    internal Dictionary<string, object?> Readback()
    {
        return default !;
    }
}
