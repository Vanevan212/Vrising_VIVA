using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Install;
using Progenitor.Plugins;

namespace Progenitor.Networking;
/// <summary>
/// The server's read of the Thunderstore index for the packages its catalog and its client mod policy name
/// (2026-10-05), so the install window opens only for a package that serves the version the server needs. The same
/// index and lookup the join screens use (<see cref = "JoinPackageIndex"/>, <see cref = "ThunderstoreVersions"/>): the
/// configured local index (<c>[Install] LocalIndexPath</c>) in front of the fetched one, reused for 30 minutes
/// (TSTRAFFIC1: was 10; a check past that is a conditional request that costs a 304 while the index is unchanged), the
/// server's cached copy when the fetch fails.
///
/// <para>The handshake path never waits on the network: <see cref = "Availability"/> answers from the last completed read,
/// and <see cref = "Want"/> starts a background read when a package is new or the read is older than
/// <see cref = "MaxAge"/>. A package not read yet answers <see cref = "PackageVersionAvailability.Unknown"/>, which is not a
/// fix, so a server that cannot reach the index kicks exactly as before.</para>
/// </summary>
internal sealed class ServerPackageAvailability : IDisposable
{
    public static readonly TimeSpan MaxAge;
    /// <summary>After a read that threw, no new read starts for this long (a handshake must not refetch every time).</summary>
    public static readonly TimeSpan RetryAfterFailure;
    private readonly Func<IReadOnlyDictionary<string, string>, CancellationToken, Task<JoinIndexLoad>> _load;
    private readonly Func<DateTime> _now;
    private readonly object _gate;
    private readonly HashSet<string> _wanted;
    private Dictionary<string, PackageVersions> _versions;
    private HashSet<string> _read;
    private DateTime _readUtc;
    private DateTime _failedUtc;
    private Task? _running;
    private string _lastError;
    private IDisposable[] _owned;
    private bool _disposed;
    public ServerPackageAvailability(Func<IReadOnlyDictionary<string, string>, CancellationToken, Task<JoinIndexLoad>> load, Func<DateTime>? now = null, params IDisposable[] owned)
    {
    }

    /// <summary>Release what the live reader owns (its HTTP transport and handler); no read starts afterwards.</summary>
    public void Dispose()
    {
    }

    /// <summary>The read in flight, or null (tests await it).</summary>
    public Task? Running
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Why the last read could not reach the Thunderstore index (the local index may still have answered), or empty.</summary>
    public string LastError
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// The packages to keep read. Starts a background read when one of them was not part of the last read, or that read
    /// is older than <see cref = "MaxAge"/>; never waits. Returns the read it started, or null.
    /// </summary>
    public Task? Want(IEnumerable<string>? packages)
    {
        return default !;
    }

    private Task ReadAsync(Dictionary<string, string> wanted)
    {
        return default !;
    }

    /// <summary>
    /// Whether <paramref name = "package"/> serves a version the server accepts for <paramref name = "version"/> under
    /// <paramref name = "rule"/> (<see cref = "ThunderstoreVersions.Availability"/>). <see cref = "PackageVersionAvailability.Unknown"/>
    /// when the package was not part of a completed read.
    /// </summary>
    public PackageVersionAvailability Availability(string package, string version, NetworkVersionRule rule)
    {
        return default !;
    }
}
