using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Networking;

namespace Progenitor.Install;
/// <summary>
/// HOT1: a local folder that stands in for a package source. <c>[Install] LocalIndexPath</c> names
/// a folder holding an <c>index.json</c> in the same Thunderstore v1 shape the fetched index uses,
/// whose version <c>download_url</c> and <c>icon</c> are <c>file:///…</c> URLs. Its entries are
/// merged in front of the fetched ones, so a dummy listing can exercise the whole
/// download → inspect → admit → plan → install lane with no network at all.
/// </summary>
internal sealed class LocalIndexSource
{
    public const string IndexFileName = "index.json";
    public const string ReadmeFileName = "README.md";
    public const string ChangelogFileName = "CHANGELOG.md";
    /// <summary>Index files larger than this are refused rather than read (same ceiling as the fetched index).</summary>
    public const long MaxIndexBytes = ThunderstoreAdapter.DefaultMaxJsonBytes;
    public LocalIndexSource(string? folder)
    {
    }

    /// <summary>The configured folder, or null when the key is empty (the default).</summary>
    public string? Folder { get; }
    public bool Configured => default !;

    // F11: how many listings the last successful Load read; the folder's own README.md stands in for a
    // listing's only when this is 1.
    private volatile int _listingCount;
    public string? IndexPath => default !;

    /// <summary>
    /// Read and parse the local index. A folder that is not configured, has no <c>index.json</c>,
    /// or holds malformed JSON produces a failed load with the reason — never an exception, and
    /// never an empty success that would look like "the source has no packages".
    /// </summary>
    public LocalIndexLoad Load()
    {
        return default !;
    }

    /// <summary>
    /// LOCALSIDE1 (live 2026-10-07: server-only local packages listed both sides and offered "Install on
    /// both" until they were inspected): each listing whose zip is a local file under the folder takes the
    /// side its <c>progenitor.json</c> declares, so the row is right before any inspection. Lowest
    /// precedence: a verified-manifest record or an inspection of the bytes replaces it in
    /// <see cref = "InstallCatalogService"/>'s merge. A zip that is missing, too big or declares no side
    /// leaves the listing as the index described it.
    /// </summary>
    private static IReadOnlyList<CatalogEntry> WithDeclaredSides(IReadOnlyList<CatalogEntry> entries, string folder)
    {
        return default !;
    }

    /// <summary>Zips bigger than this are not opened for their declared side (the dummy packages are a few KiB).</summary>
    public const long MaxSideZipBytes = LocalTestSource.MaxZipBytes;
    private static readonly object SideGate;
    private static readonly Dictionary<string, (long Length, DateTime Write, PackageSide Side)> SideCache;
    /// <summary>
    /// LOCALSIDE1: the side a local package's root <c>progenitor.json</c> declares
    /// (<see cref = "PackageInspector.ReadDeclaredSide"/>), cached by path, size and last write time.
    /// Unknown for a missing, oversized or unreadable zip. Never throws.
    /// </summary>
    internal static PackageSide DeclaredSideOfZip(string zip)
    {
        return default !;
    }

    /// <summary>
    /// The README and changelog of one local listing, per package (F11, live 2026-10-07: every listing
    /// of a folder showed the one <c>README.md</c> beside <c>index.json</c>, so ReloadExample's page
    /// showed TimedBuffExample's text). Each document comes from the listing's own zip (its zip-root
    /// <c>README.md</c> / <c>CHANGELOG.md</c>, as a Thunderstore package carries them). The files beside
    /// <c>index.json</c> stand in only when the index lists this one package; otherwise a document
    /// the zip lacks is an unavailable set naming the miss. No fetch.
    /// </summary>
    public ListingDocumentSet Documents(CatalogEntry entry)
    {
        return default !;
    }

    /// <summary>True when <paramref name = "url"/> is a <c>file://</c> URL under the configured folder.</summary>
    public bool Owns(string? url)
    {
        return default !;
    }

    /// <summary>
    /// Local entries first, then every fetched entry whose key no local entry already claims. The
    /// key rules are the fetched index's own (<c>{owner}-{name}</c>, case-insensitive), so a local
    /// listing that shadows a real one replaces it rather than appearing twice.
    /// </summary>
    public static IReadOnlyList<CatalogEntry> Merge(IReadOnlyList<CatalogEntry>? local, IReadOnlyList<CatalogEntry>? fetched, out int shadowed)
    {
        shadowed = default !;
        return default !;
    }

    private static string? TryReadText(string path)
    {
        return default !;
    }

    /// <summary>The zip-root README and changelog of one local package; null where it has none.</summary>
    internal readonly struct ZipDocuments
    {
        public static readonly ZipDocuments None;
        public ZipDocuments(string? readme, string? changelog)
        {
        }

        public string? Readme { get; }
        public string? Changelog { get; }
    }

    private static readonly object DocGate;
    private static readonly Dictionary<string, (long Length, DateTime Write, ZipDocuments Docs)> DocCache;
    /// <summary>
    /// F11: a local package's own zip-root <c>README.md</c> and <c>CHANGELOG.md</c>, each bounded to
    /// <see cref = "ThunderstoreListingDocuments.MaxBodyBytes"/>, cached by path, size and last write time
    /// (asked on page builds). A missing, oversized or unreadable zip has none. Never throws.
    /// </summary>
    internal static ZipDocuments DocumentsOfZip(string zip)
    {
        return default !;
    }

    private static string? ReadEntryText(System.IO.Compression.ZipArchiveEntry entry)
    {
        return default !;
    }
}

/// <summary>
/// HOT1: resolves <c>[Install] LocalIndexPath</c> without the menu having to pass it. Bound lazily
/// on Progenitor's own <c>ConfigFile</c> the same way <see cref = "CatalogUpdateTags"/> binds
/// <c>CurrentUpdateTag</c>, so a configured folder takes effect the next time the Install tab
/// builds its catalog. Always null in tests, which pass the folder explicitly.
/// </summary>
internal static class LocalIndexConfig
{
    /// <summary>LOCALRELOAD1 tests: the configured value, standing in for <c>[Install] LocalIndexPath</c>. Null: the real key.</summary>
    internal static Func<string?>? TestOverride
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    // Per test flow, so a test running beside another never sees its folder.
    private static readonly System.Threading.AsyncLocal<Func<string?>?> TestOverrideLocal;
    public static string? Resolve()
    {
        return default !;
    }

    private static BepInEx.Configuration.ConfigFile? TrySharedConfigFile()
    {
        return default !;
    }
}

/// <summary>
/// HOT1: the most recently built <see cref = "InstallCatalogService"/>, held weakly so a retired Core
/// generation's catalog is never kept alive by this static. The bridge op reads the live merge
/// through it; nothing in the install lane depends on it.
/// </summary>
internal static class LocalIndexRegistry
{
    private static readonly object Gate;
    private static WeakReference<InstallCatalogService>? _current;
    internal static void Register(InstallCatalogService service)
    {
    }

    internal static InstallCatalogService? Current
    {
        get
        {
            return default !;
        }
    }
}

/// <summary>
/// HOT1: the <c>install_local</c> bridge op's Core entry point. Core grants Dev no
/// <c>InternalsVisibleTo</c>, so Dev finds this internal type and method by reflection rather than
/// widening Progenitor's public API surface. Returns plain data: no Unity types, no entities, no
/// game contact.
/// </summary>
internal static class InstallLocalIndexOps
{
    /// <summary>
    /// <c>{action: "status"}</c> (default) reports the configured folder, what the local index
    /// contributes and any merge error; <c>{action: "reload"}</c> re-reads the folder and merges it
    /// again first.
    /// </summary>
    internal static System.Collections.Generic.Dictionary<string, object?> Status(bool reload)
    {
        return default !;
    }

    /// <summary>
    /// HOT2 <c>{action: "qualify", zip, target, evidence}</c>: inspect the package with the ordinary
    /// non-executing pipeline and append a complete <see cref = "Admission.QualificationRecord"/> to
    /// <c>BepInEx/config/progenitor-qualification.json</c> (schema 1, atomic write).
    ///
    /// <para>A developer/operator tool. The record it writes is a <b>review claim</b> — "a person
    /// accepted these exact bytes on this exact build against this pairing" — and never a
    /// certification the package earned by itself: a record found inside a package is still ignored
    /// and reported, and this op does not change that. <c>evidence</c> is required so the file says
    /// where the review lives.</para>
    ///
    /// <para><paramref name = "bepInExRoot"/> defaults to the root the live catalog was built on. Reads
    /// bytes, writes one JSON file; loads nothing and contacts no game process.</para>
    /// </summary>
    internal static System.Collections.Generic.Dictionary<string, object?> Qualify(string? zip, string? target, string? evidence, string? bepInExRoot = null)
    {
        return default !;
    }

    private static System.Collections.Generic.List<string> KeysOf(IReadOnlyList<CatalogEntry> entries)
    {
        return default !;
    }
}

/// <summary>The outcome of one <see cref = "LocalIndexSource.Load"/>: entries, or the reason there are none.</summary>
internal sealed class LocalIndexLoad
{
    public LocalIndexLoad(bool ok, string? error, IReadOnlyList<CatalogEntry>? entries)
    {
    }

    public bool Ok { get; }
    public string? Error { get; }
    public IReadOnlyList<CatalogEntry> Entries { get; }

    public static LocalIndexLoad Failed(string error)
    {
        return default !;
    }
}

/// <summary>
/// HOT1: serves <c>file://</c> URLs from disk so the local dummy listing's <c>download_url</c> and
/// <c>icon</c> resolve with no network. Confined to one folder when a root is given; any other
/// scheme is refused (403) rather than read, and a missing file is a 404.
/// </summary>
internal sealed class FileCatalogTransport : ICatalogTransport
{
    private readonly string? _root;
    public FileCatalogTransport(string? root = null)
    {
    }

    public Task<CatalogTransportResponse> SendAsync(CatalogTransportRequest request, CancellationToken cancellationToken)
    {
        return default !;
    }

    private static CatalogTransportResponse Refused(int status)
    {
        return default !;
    }
}

/// <summary>
/// HOT1: one transport that serves <c>file://</c> from disk and hands everything else to the real
/// HTTPS transport, so a configured local index never changes how the fetched catalog is loaded.
/// </summary>
internal sealed class RoutingCatalogTransport : ICatalogTransport
{
    private readonly ICatalogTransport _inner;
    private readonly FileCatalogTransport _files;
    public RoutingCatalogTransport(ICatalogTransport inner, string? fileRoot = null)
    {
    }

    public Task<CatalogTransportResponse> SendAsync(CatalogTransportRequest request, CancellationToken cancellationToken)
    {
        return default !;
    }
}
