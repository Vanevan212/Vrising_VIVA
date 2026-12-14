using System;
using Progenitor.Networking;
using Progenitor.Plugins;

namespace Progenitor.Ui;
/// <summary>
/// JOINTURNON: the Mods list's switch as the join screens (Turn on) and the dev bridge (<c>join_ui mod_switch</c>) use it.
/// One source of truth: the same <see cref = "ModSwitch"/> decision and <see cref = "ModEnableState"/> / preloader requests
/// the switch on a mod's page uses, so the list shows the change afterwards.
/// </summary>
public static partial class ModsMenu
{
    /// <summary>
    /// The player's turned-off copy of <paramref name = "id"/>, or null: not installed, running, part of Progenitor, off only
    /// because a dependency is off, or merely paused for a server (<c>ServerModPause</c> is not the player's choice).
    /// </summary>
    internal static JoinOffCopy? JoinOffCopyOf(string id)
    {
        return default !;
    }

    /// <summary>
    /// CLIENTPOLICY2: the player switched <paramref name = "id"/> off in the Mods list and it is still loaded until the next
    /// start (an ordinary plugin the preloader renames off, or a restart-only Progenitor mod): the switch's own pending state.
    /// </summary>
    internal static bool JoinTurnsOffAtNextStart(string id)
    {
        return default !;
    }

    /// <summary>A turned-off Progenitor mod's version: its last load's metadata, else Bootstrap's pause table.</summary>
    private static string OffProgenitorVersion(string id)
    {
        return default !;
    }

    /// <summary>
    /// Press the switch of <paramref name = "id"/> from outside its page: the list's own path (<see cref = "ApplySwitch"/>'s
    /// steps, without the confirmation and without moving the workspace to the mod). A live change steps off the mod's
    /// page first when it is on show; turning a Progenitor mod off also turns off, at the next start, the ordinary
    /// plugins that need it. The list redraws through <see cref = "ModSwitch.Changed"/>.
    /// </summary>
    internal static JoinSwitchResult SwitchForJoin(string id, bool on)
    {
        return default !;
    }
}
