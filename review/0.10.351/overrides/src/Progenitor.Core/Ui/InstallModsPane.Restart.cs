using System;
using System.Collections.Generic;
using Progenitor.Install;
using Progenitor.Networking;

namespace Progenitor.Ui;
/// <summary>
/// INSTALLRESTART1: the Install tab's pending-restart bar, Simple and Advanced alike. One solid band (the mod page's status
/// band) pinned above the column header while a client install, update or removal waits for V Rising to restart: the
/// sentence (<c>2 mods load after a restart</c>) and one key-cap button (<c>Restart now</c>, <c>Restart and rejoin
/// &lt;server&gt;</c> or <c>Restart and resume &lt;save&gt;</c>), which opens the confirmation. The bottom pending bar stays
/// as it was (its list of pending rows and Restart server now).
/// </summary>
internal sealed partial class InstallModsPane
{
    internal const string RestartBandKey = "install-restart";
    internal const string CellRestartText = "restart-text";
    internal const string CellRestartButton = "restart-button";
    /// <summary>The bar's offer (live: <c>JoinFlowClient.CurrentRestartOffer</c>). Null: no bar.</summary>
    internal Func<ClientRestartOffer>? RestartOfferProbe { get; set; }
    /// <summary>The bar's button (live: <c>JoinFlowClient.PressRestartButton</c>, which opens the confirmation).</summary>
    internal Action? RestartPress { get; set; }

    private IUiHandle? _restartBand;
    private ClientRestartOffer _restartOffer;
    /// <summary>The catalog has listings (the index loaded): its pending rows are the ones the bar counts.</summary>
    internal bool HasEntries
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The bar drawn by the last build (readback and tests); null when none.</summary>
    internal IUiHandle? RestartBandHandle => default !;
    /// <summary>The offer the last build drew (<see cref = "ClientRestartOffer.None"/> when no bar).</summary>
    internal ClientRestartOffer RestartOfferShown => default !;

    /// <summary>The band's cells: the sentence (filling the row) and the key-cap button. Game-free.</summary>
    internal static List<CellSpec> RestartBandCells(ClientRestartOffer offer)
    {
        return default !;
    }

    /// <summary>Build the band when something waits for a restart (called by <c>Build</c> among the pinned top rows).</summary>
    private void BuildRestartBand(IUiPanel panel)
    {
    }

    /// <summary>The bar's button (bridge: <c>widget_click label=install-restart/restart-button</c>).</summary>
    internal void PressRestart()
    {
    }

    /// <summary>The band's readback: <c>pendingRestart {count, mods, canRestart, rejoinTarget, …}</c>.</summary>
    private Dictionary<string, object?> RestartBandWidget()
    {
        return default !;
    }

    /// <summary>
    /// The client changes that wait for V Rising to restart, in list order: a pending install or update whose client half is
    /// pending (or whose halves cannot be read: this process's own write), a client copy waiting while the server's loads,
    /// and a pending removal with a client half. Changes waiting only on a server are not counted: a game restart does not
    /// apply them.
    /// </summary>
    /// <summary>F7: the Mods list's switch holds this listing's plugin off (tests: <see cref = "SwitchedOffProbe"/>).</summary>
    internal Func<string, bool>? SwitchedOffProbe { get; set; }

    private bool SwitchedOff(CatalogEntry entry)
    {
        return default !;
    }

    internal List<(CatalogEntry Entry, bool Remove)> ClientPendingEntries()
    {
        return default !;
    }
}
