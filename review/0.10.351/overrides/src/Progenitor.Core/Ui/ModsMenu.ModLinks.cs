using System;
using System.Collections.Generic;
using Progenitor.Chat;
using Progenitor.Install;
using Progenitor.Plugins;

namespace Progenitor.Ui;
/// <summary>
/// Chat stage 3 (mod links): what <see cref = "ModLinks"/> borrows from the workspace. A mod's Thunderstore
/// package comes from the install ledger first (<c>package:Namespace-Name@version</c>, what Progenitor wrote
/// when it installed the mod), then from the Install-tab listing that names the plugin by its manifest id or
/// inspected identity (<see cref = "ResolveInstallLink"/>). A listing matched by name alone is never shared or
/// treated as installed. Opening a link only selects a page; nothing here downloads, installs or switches.
/// </summary>
public static partial class ModsMenu
{
    /// <summary>The open and close reason of a mod link (the transition log names it).</summary>
    internal const string ReasonModLink = "mod-link";
    /// <summary>Readback key of the Share cell's package on a Mods list entry (<c>modsListEntry.share</c>).</summary>
    internal const string ShareReadbackKey = "share";
    /// <summary>Open the workspace for a link, the way the Open Mods key does (in a world through the game's menu).</summary>
    internal static void OpenForModLink()
    {
    }

    /// <summary>The open reason of <see cref = "PluginMenu.OpenPage"/> (the transition log names it).</summary>
    internal const string ReasonModPage = "mod-page";
    /// <summary>Whether <paramref name = "pluginId"/> registered a custom page titled <paramref name = "title"/>.</summary>
    internal static bool HasPage(string pluginId, string title)
    {
        return default !;
    }

    /// <summary>
    /// <see cref = "PluginMenu.OpenPage"/>: open the Mods menu the way its key does (in a world through the game's menu,
    /// which finishes on a later frame), then show the mod's custom page on the Mods tab. Calling <see cref = "OpenPage"/>
    /// straight away skips the game's menu, so in a world the player is left on its spellbook page (2026-10-09, the
    /// controls sample's Ctrl+F7). False, opening nothing, when there is no such page.
    /// </summary>
    internal static bool RequestModPage(string pluginId, string title)
    {
        return default !;
    }

    /// <summary>With the workspace open, the Mods tab with the mod selected and its custom page shown.</summary>
    private static void ShowModPage(string pluginId, string title)
    {
    }

    /// <summary>The installed packages and the catalog's state, read with the workspace open. Never throws.</summary>
    internal static ModLinkFacts ModLinkFacts()
    {
        return default !;
    }

    /// <summary>A link to an installed mod: its page in the Mods tab, through the ordinary selection path.</summary>
    internal static void OpenModLinkInstalled(string pluginId)
    {
    }

    /// <summary>
    /// A link to a mod that is not installed: its listing in Install Mods, the same jump as
    /// <b>Show in Install mods</b>. A search left on the tab is cleared so it cannot hide the listing.
    /// </summary>
    internal static void OpenModLinkCatalog(string catalogKey)
    {
    }

    /// <summary>
    /// The Thunderstore package (<c>Namespace-Name</c>) and version an installed row can be shared as, or
    /// empty strings. The ledger's package source wins; else the listing that names the plugin's id or
    /// identity. Only a valid package id is returned (a Nexus or file listing key is not one).
    /// </summary>
    internal static (string Package, string Version) SharePackageOf(ModsSidebarRow row)
    {
        return default !;
    }

    /// <summary>The Share control of an installed mod (a Mods list row or its page).</summary>
    internal static string ShareInstalled(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// The Share control of an Install Mods listing: the package without a version, so the link keeps
    /// pointing at the newest listing.
    /// </summary>
    internal static string ShareCatalog(string catalogKey)
    {
        return default !;
    }

    private static List<ChatModCandidate>? _suggestInstalled;
    private static double _suggestInstalledAt;
    private static readonly System.Diagnostics.Stopwatch SuggestClock;
    /// <summary>
    /// CHAT11: mods the chat's <c>[mod:</c> suggestions can offer for <paramref name = "partial"/>: the installed mods that
    /// have a Thunderstore package (read at most every 5 s), and the Thunderstore listings when the list is already loaded
    /// (the Mods menu loads it; chat never fetches). Never throws.
    /// </summary>
    internal static List<ChatModCandidate> ModLinkSuggestions(string partial)
    {
        return default !;
    }

    /// <summary>Whether the Thunderstore list is loaded for the chat's suggestions.</summary>
    internal static bool ModCatalogLoaded()
    {
        return default !;
    }

    /// <summary>The Install pane's share seam (<see cref = "InstallModsPane.ShareInChat"/>).</summary>
    private static void OnInstallShare(string catalogKey)
    {
    }
}
