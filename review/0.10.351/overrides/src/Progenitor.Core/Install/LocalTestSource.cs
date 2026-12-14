using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.Json;

namespace Progenitor.Install;
/// <summary>One listing of the local test index that provides a plugin GUID.</summary>
internal sealed class LocalTestMatch
{
    public LocalTestMatch(string key, string version, string name, IReadOnlyList<string>? active = null, long size = 0, bool hotLoadable = false)
    {
    }

    /// <summary>The listing's <c>Owner-Name</c> key (the local index's spelling).</summary>
    public string Key { get; }
    /// <summary>The listing's newest version.</summary>
    public string Version { get; }
    public string Name { get; }
    /// <summary>Every active version the local index lists for it (the installer picks from these).</summary>
    public IReadOnlyList<string> Active { get; }
    /// <summary>The newest version's <c>file_size</c>, or 0.</summary>
    public long Size { get; }
    /// <summary>The package's <c>progenitor.json</c> declares <c>hotLoadable</c>.</summary>
    public bool HotLoadable { get; }
}

/// <summary>What one local zip declares, read without loading anything.</summary>
internal sealed class LocalZipFacts
{
    public static readonly LocalZipFacts None;
    public LocalZipFacts(string manifestId, bool hotLoadable, IReadOnlyList<string> pluginGuids)
    {
    }

    /// <summary>The <c>progenitor.json</c> <c>id</c>, or empty.</summary>
    public string ManifestId { get; }
    public bool HotLoadable { get; }
    /// <summary>Every <c>[BepInPlugin]</c> GUID its DLLs declare.</summary>
    public IReadOnlyList<string> PluginGuids { get; }
    /// <summary>
    /// The one plugin an install of this package is accepted as (the join installer's own rule): the
    /// <c>progenitor.json</c> id, else the single plugin of an ordinary package; empty when it cannot be told.
    /// </summary>
    public string AcceptedPlugin => default !;
}

/// <summary>
/// LOCALJOIN1 (debug, requested 2026-10-07): the join window's last resort for a required mod the server
/// named no usable source for, when — and only when — <c>[Install] LocalIndexPath</c> is configured. Each
/// listing of that local index (<see cref = "LocalIndexSource"/>, HOT1) is mapped to the one plugin an install of
/// it is accepted as (<see cref = "LocalZipFacts.AcceptedPlugin"/>), read from the local zip without loading
/// anything. A server row is matched by its plugin GUID only (never a name). The install itself is the join's
/// usual lane (<see cref = "JoinCatalogInstaller"/>), which already accepts the configured local index's downloads.
/// </summary>
internal static class LocalTestSource
{
    /// <summary>The words every place uses for it: the row's source, its button and its note.</summary>
    public const string Words = "local test source";
    public const string InstallCaption = "Install (local test source)";
    public const string UpdateCaption = "Update (local test source)";
    /// <summary>The row's note when the local listing does not serve the version the server needs.</summary>
    public static string WrongVersion(string has, string needs)
    {
        return default !;
    }

    /// <summary>Zips bigger than this are not opened (the dummy packages are a few KiB).</summary>
    public const long MaxZipBytes = 64L * 1024 * 1024;
    private static readonly object Gate;
    private static readonly Dictionary<string, (long Length, DateTime Write, LocalZipFacts Facts)> ZipCache;
    /// <summary>
    /// GUID → the local listing providing it, for the configured folder; empty when it is not configured or
    /// has no readable index. A GUID two listings provide is left out (no guess). Never throws.
    /// <paramref name = "factsOfZip"/> replaces the zip read (tests).
    /// </summary>
    public static Dictionary<string, LocalTestMatch> Map(string? folder, Func<string, LocalZipFacts>? factsOfZip = null)
    {
        return default !;
    }

    private static Dictionary<string, LocalTestMatch>? _cached;
    private static string _cachedFolder;
    private static string _cachedIndexStamp;
    private static List<(string Path, string Stamp)> _cachedZips;
    private static string Stamp(string path)
    {
        return default !;
    }

    private static Dictionary<string, LocalTestMatch> Build(string? folder, Func<string, LocalZipFacts>? factsOfZip, List<(string Path, string Stamp)>? zipsRead)
    {
        return default !;
    }

    /// <summary>The local file a <c>file:///</c> download URL names, when it lies inside <paramref name = "root"/>; else null.</summary>
    internal static string? ZipPathOf(string? url, string root)
    {
        return default !;
    }

    /// <summary>What a local package declares: its <c>progenitor.json</c> id and hotLoadable, and its DLLs' plugin GUIDs.</summary>
    internal static LocalZipFacts FactsOfZip(string zip)
    {
        return default !;
    }

    private static void Add(List<string> list, string guid)
    {
    }

    /// <summary>Tests only.</summary>
    internal static void ResetForTests()
    {
    }
}
