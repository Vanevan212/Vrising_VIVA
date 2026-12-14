using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Progenitor.Install;
/// <summary>
/// REMOTEINST1: the client's half of the remote install channel, game-free. It holds what the
/// connected server last said (its status, its ledger rows, each operation's latest step), sends
/// requests through an injected sender, and is reset whenever the connection ends. The Install tab
/// reads it; nothing in here guesses — no status from the server means no remote route.
/// </summary>
internal sealed class RemoteInstallClient
{
    /// <summary>
    /// How long after a completed handshake the client waits for the server's status push before
    /// treating the server as one without remote installs (an older Progenitor server sends none).
    /// </summary>
    public const double StatusGraceSeconds = 10;
    public static RemoteInstallClient Shared { get; }

    private readonly object _gate;
    private RemoteInstallStatus? _status;
    private double? _handshakeSeenAt;
    private int _nextNonce;
    private readonly Dictionary<int, (RemoteInstallOp Op, string Package)> _ops;
    private readonly Dictionary<string, RemoteInstallProgress> _latest;
    private readonly Dictionary<string, double> _lastHeard;
    /// <summary>
    /// A running step with no word from the server for this long is treated as lost (the server's
    /// Core reloaded or the reply was dropped): the row stops saying "Downloading on server…".
    /// The server's own total timeout is 120 seconds by default.
    /// </summary>
    public const double StaleSeconds = 180;
    private ulong _steamId;
    /// <summary>Sends one encoded request to the connected server. Null on a process with no client route.</summary>
    internal Func<byte[], bool>? Send { get; set; }
    /// <summary>Raised (on whatever thread delivered the packet) when the status, the rows or a step changed.</summary>
    internal Action? Changed { get; set; }
    /// <summary>Where the last SteamID a server reported for this player is kept between sessions.</summary>
    internal string? SteamIdFile { get; set; }
    internal Func<double> Now { get; set; }

    /// <summary>The server's last status, or null.</summary>
    public RemoteInstallStatus? Status
    {
        get
        {
            return default !;
        }
    }

    /// <summary>True once the connected server has answered on this channel during this connection.</summary>
    public bool ServerSupportsRemote
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// The route inputs for the Install tab. A handshake without a status push for
    /// <see cref = "StatusGraceSeconds"/> reads as "remote installs off" rather than "still checking".
    /// </summary>
    public ServerRouteInputs Inputs(bool localConfigured, bool connected, bool connectedIsLocal, bool handshakeOk)
    {
        return default !;
    }

    // ---- inbound ---------------------------------------------------------------------------
    /// <summary>Decode and adopt one server packet. False when it is not a well-formed reply.</summary>
    public bool Accept(ReadOnlySpan<byte> packet)
    {
        return default !;
    }

    public void Accept(RemoteInstallStatus status)
    {
    }

    public void Accept(RemoteInstallProgress progress)
    {
    }

    private void Notify()
    {
    }

    // ---- outbound --------------------------------------------------------------------------
    /// <summary>REMOTEFOLLOW1: how often an open Install tab re-asks while the route waits on authorization.</summary>
    public static readonly TimeSpan BlockedRefresh;
    /// <summary>REMOTEFOLLOW1: how often an open Install tab re-asks otherwise (rows another admin changed).</summary>
    public static readonly TimeSpan IdleRefresh;
    private DateTime _lastStatusAsk;
    /// <summary>
    /// REMOTEFOLLOW1 (live 2026-10-03: after the adminlist was restored the route stayed
    /// <c>not-admin</c> for 15+ s until the tab was reopened). The server only sends a status when
    /// asked, so an open Install tab asks again on a short beat while the route is blocked by
    /// authorization (not admin, not allowed, no answer yet) and on a long one otherwise. The answer
    /// re-decides the route and refreshes the Server cells through <see cref = "Changed"/>. Returns
    /// whether a request was sent.
    /// </summary>
    public bool RequestStatusIfDue(DateTime nowUtc, bool authorizationBlocked)
    {
        return default !;
    }

    /// <summary>Ask the server for its status and (for an allowed admin) its ledger rows.</summary>
    public bool RequestStatus()
    {
        return default !;
    }

    /// <summary>
    /// Start one operation. Returns the nonce, or 0 with <paramref name = "refusal"/> set when nothing
    /// was sent (no route, a malformed id, an operation for this package already in flight).
    /// </summary>
    public int Begin(RemoteInstallOp op, string package, string version, bool force, out string? refusal)
    {
        refusal = default !;
        return default !;
    }

    /// <summary>Ask the server to cancel this package's running step.</summary>
    public bool Cancel(string package)
    {
        return default !;
    }

    // ---- reads for the Install tab ----------------------------------------------------------
    /// <summary>The latest step of the operation on this package, finished or not; null when there was none.</summary>
    public RemoteInstallProgress? LatestFor(string? package)
    {
        return default !;
    }

    /// <summary>The running (non-terminal) step for this package, or null.</summary>
    public RemoteInstallProgress? InFlightFor(string? package)
    {
        return default !;
    }

    private RemoteInstallProgress? InFlightLocked(string package)
    {
        return default !;
    }

    /// <summary>Forget a finished step's message (the player acknowledged it by acting on the row again).</summary>
    public void ClearFinished(string? package)
    {
    }

    /// <summary>
    /// The server's ledger row for one listing, matched with the same spelling rule the local
    /// ledgers use (the Thunderstore key, or a plugin id the identity cache ties to it).
    /// </summary>
    public RemoteServerRow? RowFor(CatalogEntry? entry, LedgerIdentityProbe? identity = null)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1: the server's row for one plugin GUID (<c>plugin:&lt;guid&gt;</c>), which says what an
    /// uninstall of it would do there. Null when the server sent no rows or did not identify it (an
    /// older server never does).
    /// </summary>
    public RemoteServerRow? PluginRowFor(string? pluginId)
    {
        return default !;
    }

    /// <summary>
    /// F16: the connected server's own local test index offers <paramref name = "key"/> (its status row <c>local:&lt;key&gt;</c>),
    /// with the version that index has; null when it does not (or the server is older).
    /// </summary>
    public RemoteServerRow? LocalOfferFor(string? key)
    {
        return default !;
    }

    // ---- SteamID ---------------------------------------------------------------------------
    /// <summary>
    /// The SteamID a Progenitor server last resolved for this player (this session, else the one
    /// kept from an earlier session). 0 when no server has said.
    /// </summary>
    public ulong LastKnownSteamId
    {
        get
        {
            return default !;
        }
    }

    private ulong ReadSteamId()
    {
        return default !;
    }

    private void PersistSteamId(ulong id)
    {
    }

    // ---- lifetime --------------------------------------------------------------------------
    /// <summary>
    /// The connection ended: the server's status and every running step are forgotten. A finished
    /// step's result (refused, failed, done) stays until this package's next operation, so a reply
    /// that landed just before a reconnect or a Core-swap refresh is still on the row; a step still
    /// running reads as lost.
    /// </summary>
    public void Reset()
    {
    }

    /// <summary>Every package's latest step (a copy).</summary>
    public IReadOnlyList<KeyValuePair<string, RemoteInstallProgress>> AllLatest()
    {
        return default !;
    }

    internal void ResetForTests()
    {
    }

    private int NextNonce()
    {
        return default !;
    }

    private int NextNonceLocked()
    {
        return default !;
    }
}
