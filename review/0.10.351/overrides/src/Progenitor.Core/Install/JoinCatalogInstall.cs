using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Networking;

namespace Progenitor.Install;
/// <summary>
/// JOINFLOW2: download progress for the join screens' rows. The package download runs inside the Install tab's
/// own fetcher; a row sets <see cref = "Current"/> before it asks for its package, and
/// <see cref = "ProgressCatalogTransport"/> reports the bytes of the responses read under it (the value flows into
/// the fetcher's worker through the execution context, so two rows downloading at once each see their own).
/// </summary>
internal static class JoinDownloadProgress
{
    private static readonly AsyncLocal<Action<long, long?>?> Sink;
    public static Action<long, long?>? Current
    {
        get
        {
            return default !;
        }

        set
        {
        }
    }

    /// <summary>0–100 of <paramref name = "read"/> over <paramref name = "total"/>, or -1 when the total is unknown.</summary>
    public static int Percent(long read, long? total)
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: a transport that counts the body bytes of a response read under <see cref = "JoinDownloadProgress.Current"/>.</summary>
internal sealed class ProgressCatalogTransport : ICatalogTransport
{
    private readonly ICatalogTransport _inner;
    public ProgressCatalogTransport(ICatalogTransport inner)
    {
    }

    public Task<CatalogTransportResponse> SendAsync(CatalogTransportRequest request, CancellationToken cancellationToken)
    {
        return default !;
    }

    private sealed class CountingStream : Stream
    {
        private readonly Stream _inner;
        private readonly long? _total;
        private readonly Action<long, long?> _sink;
        private long _read;
        public CountingStream(Stream inner, long? total, Action<long, long?> sink)
        {
        }

        public override bool CanRead => default !;
        public override bool CanSeek => default !;
        public override bool CanWrite => default !;
        public override long Length => default !;

        public override long Position
        {
            get
            {
                return default !;
            }

            set
            {
            }
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return default !;
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            return default !;
        }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            return default !;
        }

        private int Note(int n)
        {
            return default !;
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return default !;
        }

        public override void SetLength(long value)
        {
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
        }

        protected override void Dispose(bool disposing)
        {
        }
    }
}

/// <summary>JOINFLOW2: the result of reading the package index for a join.</summary>
internal sealed class JoinIndexLoad
{
    public JoinIndexLoad(string json, string stamp, IReadOnlyDictionary<string, PackageVersions> versions, string error)
    {
    }

    /// <summary>The fetched (or cached) Thunderstore index body, or <c>[]</c> when none could be read.</summary>
    public string Json { get; }
    public string Stamp { get; }
    /// <summary>Package → its version list (local index first), for the packages asked about.</summary>
    public IReadOnlyDictionary<string, PackageVersions> Versions { get; }
    /// <summary>Why the Thunderstore index could not be read (the local index may still have answered), or empty.</summary>
    public string Error { get; }
}

/// <summary>
/// JOINFLOW2: the package index the join screens read — the same Thunderstore v1 index the Install tab reads, through
/// the same fetcher rules, with the configured local index (<c>[Install] LocalIndexPath</c>) in front of it. A fetched
/// body is reused for <see cref = "Age"/> (<see cref = "MaxAge"/> on the join screens, <see cref = "ServerMaxAge"/> for the
/// server's install-window read); when the fetch fails, the Install tab's cached copy
/// (<c>BepInEx/progenitor-cache/index.json</c>) answers instead. TSTRAFFIC1: in the game the fetch is a
/// <see cref = "ConditionalIndexFetch"/>, so a check past the age costs a 304 while Thunderstore's index is unchanged.
/// </summary>
internal sealed class JoinPackageIndex
{
    /// <summary>The join screens' reuse window (a check past it is conditional).</summary>
    public static readonly TimeSpan MaxAge;
    /// <summary>TSTRAFFIC1: the server's install-window read (<c>ServerPackageAvailability</c>) reuses a read this long.</summary>
    public static readonly TimeSpan ServerMaxAge;
    private readonly Func<CancellationToken, Task<CatalogTextFetchResult>> _fetch;
    private readonly Func<string?> _cached;
    private readonly Func<string?> _localIndexPath;
    private readonly Func<DateTime> _now;
    private readonly SemaphoreSlim _gate;
    private string? _json;
    private DateTime _fetchedUtc;
    public JoinPackageIndex(Func<CancellationToken, Task<CatalogTextFetchResult>> fetch, Func<string?>? cachedIndexJson = null, Func<string?>? localIndexPath = null, Func<DateTime>? now = null, TimeSpan? maxAge = null)
    {
    }

    /// <summary>How long this index reuses a fetched body before it checks again.</summary>
    public TimeSpan Age { get; }
    /// <summary>How many times the Thunderstore index was fetched (tests).</summary>
    public int Fetches { get; private set; }
    /// <summary>
    /// AUTOUPDATE1: a fetched body (not a reused one), with its stamp. The client hands it to the Install tab's catalog
    /// so update detection sees every index this client reads. Runs on the fetching thread; must not throw.
    /// </summary>
    public Action<string, string>? OnFetched { get; set; }

    /// <summary>Read the version lists of <paramref name = "wanted"/> (package → version a server named).</summary>
    public Task<JoinIndexLoad> LoadAsync(IReadOnlyDictionary<string, string> wanted, CancellationToken cancellationToken)
    {
        return default !;
    }

    /// <summary>The same, choosing each version under its mod's rule (<paramref name = "rules"/>: package → rule).</summary>
    public Task<JoinIndexLoad> LoadAsync(IReadOnlyDictionary<string, string> wanted, IReadOnlyDictionary<string, Plugins.NetworkVersionRule>? rules, CancellationToken cancellationToken)
    {
        return default !;
    }

    private string? SafeLocalIndex()
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: the live seams the catalog installer asks (tests supply plain values).</summary>
internal sealed class JoinInstallRules
{
    /// <summary><c>[Mods] UseThunderstore</c>.</summary>
    public Func<bool> ThunderstoreEnabled { get; set; }
    /// <summary><c>[Mods] ShowNsfwContent</c>.</summary>
    public Func<bool> ShowNsfw { get; set; }
    /// <summary>
    /// The tool that installed this listing's loaded copy when Progenitor did not (MANAGED1: "Managed elsewhere";
    /// <c>r2modman</c> when known, else <c>another tool</c>), or null when Progenitor manages it or it is not installed.
    /// </summary>
    public Func<CatalogEntry, string?> ManagedElsewhere { get; set; }
    /// <summary>Run the write on the game's main thread (the Install tab writes from a click, on that thread).</summary>
    public Func<Func<ExecuteSetResult>, Task<ExecuteSetResult>> RunOnMain { get; set; }
    /// <summary>Is the plugin loaded in this process now (hot-load confirmation).</summary>
    public Func<string, bool> PluginLoaded { get; set; }
    /// <summary>How long a hot write waits for the reloader to report the plugin loaded.</summary>
    public TimeSpan LoadConfirmWindow { get; set; }
    public Func<TimeSpan, CancellationToken, Task> Delay { get; set; }
    /// <summary>
    /// JOINFLOW4: before "Use version X" writes the server's version, keep (park) the newer active copy. Answers
    /// (ok, the sentence, moved: the copy was removed now and the plugin unloads within a second). Null: no store.
    /// </summary>
    public Func<JoinInstallRequest, (bool Ok, string Note, bool Moved)>? KeepBeforeReplace { get; set; }
    /// <summary>JOINFLOW4: how long the write waits for a parked plugin to unload before it plans.</summary>
    public TimeSpan UnloadWait { get; set; }
}

/// <summary>
/// JOINFLOW2: installs one Thunderstore package for the join screens through the Install tab's own machinery — a
/// catalog service (<see cref = "InstallCatalogService"/>) built for this batch: the exact version from the
/// package's version list, the download with its size cap and the inspection, the plan with its dependencies and
/// the trusted hotLoadable admission, and the write into <c>progenitor-reload</c> (loads now) or
/// <c>progenitor-pending</c> (next start) with its ledger row. Every Install tab refusal holds; the join adds the
/// ones a server-named package needs (the package must be the mod the server named, a server-only package is
/// refused, a download that is not Thunderstore's is refused).
/// </summary>
internal sealed class JoinCatalogInstaller : IJoinPackageInstaller
{
    private readonly Func<InstallCatalogService> _catalogFactory;
    private readonly JoinPackageIndex _index;
    private readonly IReadOnlyList<JoinInstallRequest> _batch;
    private readonly JoinInstallRules _rules;
    private readonly SemaphoreSlim _writeGate;
    private readonly object _prepareGate;
    private Task<Prepared>? _prepared;
    public JoinCatalogInstaller(Func<InstallCatalogService> catalogFactory, JoinPackageIndex index, IReadOnlyList<JoinInstallRequest> batch, JoinInstallRules? rules = null)
    {
    }

    private sealed class Prepared
    {
        public InstallCatalogService? Catalog;
        public JoinIndexLoad? Index;
        public string Error;
    }

    private Task<Prepared> Prepare(CancellationToken ct)
    {
        return default !;
    }

    private Task<Prepared> PrepareCore(CancellationToken ct)
    {
        return default !;
    }

    public Task<JoinInstallOutcome> InstallAsync(JoinInstallRequest request, Action<JoinInstallPhase, int> progress, CancellationToken ct)
    {
        return default !;
    }

    /// <summary>LOCALJOIN1: a reason worded for Thunderstore, reworded for the local test source.</summary>
    internal static string LocalWords(string reason)
    {
        return default !;
    }

    private Task<JoinInstallOutcome> InstallCoreAsync(JoinInstallRequest request, Action<JoinInstallPhase, int> progress, CancellationToken ct)
    {
        return default !;
    }

    /// <summary>
    /// JOINFLOW4: wait (at most <see cref = "JoinInstallRules.UnloadWait"/>) until the parked plugin is no longer loaded.
    /// False when it still is (or the wait was canceled).
    /// </summary>
    private Task<bool> WaitUnloaded(string pluginId, CancellationToken ct)
    {
        return default !;
    }

    private Task<bool> ConfirmLoaded(string pluginId, CancellationToken ct)
    {
        return default !;
    }

    /// <summary>An https download on thunderstore.io or one of its hosts (its CDN).</summary>
    internal static bool IsThunderstoreUrl(string? url)
    {
        return default !;
    }

    private static bool IsRefusal(string? error)
    {
        return default !;
    }

    private static JoinInstallOutcome Refused(string reason)
    {
        return default !;
    }

    private static JoinInstallOutcome Failed(string reason)
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: the reasons a join-screen install shows on its row. US English.</summary>
internal static class JoinInstallText
{
    public const string ThunderstoreOff = "Thunderstore is turned off in Mods > Configuration.";
    public const string NotThunderstore = "Its download is not on Thunderstore, so it is not installed from here.";
    public const string Nsfw = "Its author flagged it NSFW. Turn on Show NSFW content in Mods > Configuration to install it.";
    public const string SideMismatch = "It is a server-only mod; it does not install on your game.";
    public const string NotConfirmed = "written to progenitor-reload; the reloader has not reported it loaded yet";
    public static string IndexUnavailable(string why)
    {
        return default !;
    }

    public static string NotListed(string package)
    {
        return default !;
    }

    public static string VersionGone(string package, string version, string latest)
    {
        return default !;
    }

    public static string WrongPlugin(string package, string found, string wanted)
    {
        return default !;
    }

    public static string UnknownPlugin(string package, string wanted)
    {
        return default !;
    }

    /// <summary>JOINFLOW4: the newer copy could not be kept, so nothing replaces it.</summary>
    public static string NotKept(string have, string why)
    {
        return default !;
    }

    /// <summary>JOINFLOW4: the kept copy did not unload in time, so the server's version is not written beside it.</summary>
    public static string NotUnloaded(string have, string version)
    {
        return default !;
    }

    public static string ManagedElsewhere(string manager)
    {
        return default !;
    }

    public static string SizeMismatch(long listed, long received)
    {
        return default !;
    }
}
