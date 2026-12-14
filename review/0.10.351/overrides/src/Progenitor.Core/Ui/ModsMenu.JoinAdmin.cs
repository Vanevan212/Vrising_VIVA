using System;
using System.Collections.Generic;
using Progenitor.Install;
using Progenitor.Networking;

namespace Progenitor.Ui;
/// <summary>
/// JOINADMIN1 (join flow stage 3): what the admin panel borrows from the Install tab — its catalog (the
/// recommend picker's Thunderstore search) and its server update (the alert's "Update on server"). The panel's
/// entry point is the "Players joining this server" row on Progenitor's page (<see cref = "JoinServerSettings"/>),
/// no longer a button on the Install tab's toolbar.
/// </summary>
public static partial class ModsMenu
{
    /// <summary>The Install tab's catalog listings matching <paramref name = "query"/> (the recommend picker).</summary>
    internal static IReadOnlyList<CatalogEntry> JoinAdminCatalogSearch(string? query)
    {
        return default !;
    }

    /// <summary>CLIENTPOLICY1: the install-ledger rows of both roots (the client report's packages). Never throws.</summary>
    internal static IReadOnlyList<InstalledLedgerRow> JoinAdminLedger()
    {
        return default !;
    }

    /// <summary>The listing a loaded plugin came from, or null.</summary>
    internal static CatalogEntry? JoinAdminEntryForPlugin(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// Whether the Install tab offers a server update for plugin <paramref name = "pluginId"/> now; with
    /// <paramref name = "start"/>, start it exactly as the row's Server Update button does.
    /// </summary>
    internal static bool JoinAdminServerUpdate(string pluginId, bool start, out string listingKey, out string latest, out string why)
    {
        listingKey = default !;
        latest = default !;
        why = default !;
        return default !;
    }
}
