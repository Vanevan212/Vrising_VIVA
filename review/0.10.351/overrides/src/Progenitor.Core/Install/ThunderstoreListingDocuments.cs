using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace Progenitor.Install;
/// <summary>
/// On-demand Thunderstore README for one listing version.
/// In-memory cache is per <c>{namespace}/{name}/{version}</c> for the process
/// lifetime of this instance.
///
/// <para>TSTRAFFIC1: the changelog is not fetched: nothing displays it, so the set's changelog half
/// reads unavailable with <see cref = "InstallReasons.ChangelogNotFetched"/> (a local listing's changelog
/// still comes from its zip, <see cref = "LocalIndexSource"/>). With a <see cref = "ListingDiskCache"/> and
/// the listing's release stamp, the README persists under
/// <c>progenitor-cache/readme/&lt;ns&gt;/&lt;name&gt;/&lt;version&gt;.md</c> and a 404 is remembered beside
/// it (<c>&lt;version&gt;.readme.missing</c>) for <see cref = "ListingDiskCache.MissingFor"/> or until the
/// release stamp changes, so it is not asked again on the next game start. Requests ask for a gzip
/// body and log one line each.</para>
/// </summary>
internal sealed class ThunderstoreListingDocuments
{
    public const int MaxBodyBytes = 256 * 1024;
    private readonly Dictionary<string, ListingDocumentSet> _cache;
    private readonly object _gate;
    private readonly ListingDiskCache? _disk;
    private readonly Func<DateTime> _now;
    private int _requests;
    public ThunderstoreListingDocuments(ListingDiskCache? disk = null, Func<DateTime>? now = null)
    {
    }

    /// <summary>Network requests made (tests).</summary>
    public int Requests
    {
        get
        {
            return default !;
        }
    }

    public static string CacheKey(string ns, string name, string version)
    {
        return default !;
    }

    public bool TryGet(string cacheKey, out ListingDocumentSet set)
    {
        set = default !;
        return default !;
    }

    public int CachedCount
    {
        get
        {
            return default !;
        }
    }

    public Task<ListingDocumentSet> LoadAsync(string ns, string name, string version, CatalogFetcher fetcher, CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>
    /// The same; <paramref name = "releaseStamp"/> (the listing's release stamp, as the README files use it)
    /// enables the disk copies and the 404 memory. Null: memory only, as before.
    /// </summary>
    public Task<ListingDocumentSet> LoadAsync(string ns, string name, string version, string? releaseStamp, CatalogFetcher fetcher, CancellationToken cancellationToken)
    {
        return default !;
    }

    private Task<(bool Ok, string? Error, string Markdown)> FetchReadme(string ns, string name, string version, string? releaseStamp, CatalogFetcher fetcher, CancellationToken cancellationToken)
    {
        return default !;
    }
}

/// <summary>README and changelog for one listing version. Empty markdown is a successful fetch.</summary>
internal sealed class ListingDocumentSet
{
    public ListingDocumentSet(string key, string? version, bool readmeOk, string? readmeError, string? readmeMarkdown, bool changelogOk, string? changelogError, string? changelogMarkdown)
    {
    }

    public string Key { get; }
    public string? Version { get; }
    public bool ReadmeOk { get; }
    public string? ReadmeError { get; }
    public string ReadmeMarkdown { get; }
    public bool ChangelogOk { get; }
    public string? ChangelogError { get; }
    public string ChangelogMarkdown { get; }

    public static ListingDocumentSet Unavailable(string key, string error)
    {
        return default !;
    }
}

/// <summary><c>mods_ui widget_read</c> listing-page document state.</summary>
internal readonly struct ListingDocReadback
{
    public ListingDocReadback(string state, int chars, string? reason)
    {
    }

    /// <summary><c>loading</c>, <c>ready</c>, or <c>unavailable</c>.</summary>
    public string State { get; }
    public int Chars { get; }
    public string? Reason { get; }

    public object ToWidget()
    {
        return default !;
    }
}
