using System;
using System.Collections.Generic;
using System.Threading;
using Progenitor.Networking;

namespace Progenitor.Ui;
public static partial class ModsMenu
{
    private static readonly List<ModSettingsView> SearchViews;
    private static string? _searchReturnPlugin;
    private static float _searchReturnScroll, _searchReturnOffset;
    private static bool _showingSearch;
    private static string _searchReturnKind, _searchReturnPage;
    internal static List<ModSettingsSection> SearchSections(IReadOnlyList<ModSettingsSection> sections, string query)
    {
        return default !;
    }

    private static bool MatchesModOrSettings(string id, string name)
    {
        return default !;
    }

    // Search matching reads each mod's sections once per settings revision instead of once per row
    // per keystroke. Only matching reads them (labels, sections, help, predicates); the results pane
    // builds fresh sections for the mods it shows, because a released view releases its items.
    private readonly record struct SettingsStamp(int List, int Pages, int Keys, int Sources, int Scoped);
    private static readonly Dictionary<string, (ModMenuRegistration? Mod, List<ModSettingsSection> Sections)> SearchSectionCache;
    private static SettingsStamp _searchCacheStamp;
    private static int _settingsSectionsRevision;
    private static bool _searchResultsQueued;
    private static long _searchResultsDue;
    internal const int SearchResultsDelayMs = 200;
    /// <summary>How many times search matching built a mod's sections (tests).</summary>
    internal static int SearchSectionBuilds { get; private set; }

    private static SettingsStamp CurrentSettingsStamp()
    {
        return default !;
    }

    private static List<ModSettingsSection> CachedSettingsSections(string id)
    {
        return default !;
    }

    private static bool SettingsMatch(string id)
    {
        return default !;
    }

    private static void QueueSearchResults()
    {
    }

    private static void FlushSearchResults()
    {
    }

    private static void CancelSearchResults()
    {
    }

    private static void ReleaseSearchViews()
    {
    }

    private static void UpdateSearchResults()
    {
    }

    private static void OpenSearchSetting(string id, string item)
    {
    }

    private static void OpenSearchMod(string id)
    {
    }
}
