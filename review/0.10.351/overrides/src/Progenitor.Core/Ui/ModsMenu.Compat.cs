using System;
using System.Collections.Generic;
using Progenitor.Install;
using Progenitor.Networking;
using Progenitor.Plugins;

namespace Progenitor.Ui;
/// <summary>
/// Mod compatibility C5: the evidence behind the Works across versions marker (the list entry and the page row) and the
/// mod page's developer details. The words and the decisions are in <see cref = "ModAcrossVersions"/> and
/// <see cref = "ModDevDetails"/>; this file only gathers plain values.
/// </summary>
public static partial class ModsMenu
{
    // ---- the declared range -----------------------------------------------------------------------
    /// <summary>Tests: the declared <c>Peers</c> of an inspected package version (package key, version), or null.</summary>
    internal static Func<string, string, string?>? InspectedPeersProbe { get; set; }

    private static readonly Dictionary<string, string> InspectedPeers;
    /// <summary>
    /// The <c>Peers</c> range <paramref name = "pluginId"/> declares at <paramref name = "version"/>, or empty. The loaded copy's
    /// attribute (<see cref = "ModRegistryEntry.Compat"/>) counts only when its version is the one shown; otherwise an
    /// installed copy's verified inspection (<c>progenitor-cache/verified</c>, the ledger's package at that version) when
    /// its <c>progenitor.json</c> names this plugin. Nothing else is guessed: the Thunderstore index carries no ranges.
    /// </summary>
    internal static string DeclaredPeersOf(string pluginId, ModsSidebarRow? row, string version)
    {
        return default !;
    }

    private static bool SameVersion(string? a, string? b)
    {
        return default !;
    }

    /// <summary>The declared range of an inspected package version, remembered per package version (an inspection never changes).</summary>
    private static string InspectedPeersOf(string pluginId, string package, string version)
    {
        return default !;
    }

    /// <summary>
    /// The remembered answer for <paramref name = "key"/>, else <paramref name = "lookup"/>'s. Only a found inspection is
    /// remembered (an inspection never changes); a miss is asked again next time, so the marker appears once the package's
    /// inspection is written.
    /// </summary>
    internal static string InspectedPeersCached(string key, Func<(bool Found, string Peers)> lookup)
    {
        return default !;
    }

    // ---- the developer details --------------------------------------------------------------------
    /// <summary>The mods whose developer details are expanded (kept while the workspace is open).</summary>
    private static readonly HashSet<string> DevExpanded;
    internal static bool DevDetailsExpanded(string pluginId)
    {
        return default !;
    }

    /// <summary>Tests: the network half of the developer details (offers, messages, the server's row) for a mod id.</summary>
    internal static Func<string, (IReadOnlyDictionary<string, int> Offers, IReadOnlyList<ModMessageSummary> Messages, ModDevPeer? Peer)>? DevNetProbe { get; set; }

    /// <summary>
    /// The developer details of a Progenitor plugin loaded on this side (it has a registry entry), else null: other mods
    /// show no section.
    /// </summary>
    internal static ModDevFacts? DevFactsOf(string pluginId)
    {
        return default !;
    }

    /// <summary>The section heading's click: fold or unfold this mod's developer details and redraw the page in place.</summary>
    internal static void OnDevDetailsToggle(string pluginId)
    {
    }

    /// <summary>The workspace closed: the sections fold again next time.</summary>
    private static void ForgetDevDetails()
    {
    }

    internal static void ResetCompatDetailsForTests()
    {
    }
}
