using System;
using Progenitor.Networking;
using ProjectM;
using ProjectM.Network;
using Unity.Entities;

namespace Progenitor.Install;
/// <summary>Why a <see cref = "StopServerReply"/> says what it says. One byte on the wire.</summary>
internal enum StopReplyReason : byte
{
    /// <summary>No reason carried.</summary>
    None = 0,
    /// <summary>The sender is not an admin on this server. Refused before the save path is touched.</summary>
    NotAdmin = 1,
    /// <summary>Accepted: the world save was triggered and the process will quit once it lands.</summary>
    Saving = 2,
    /// <summary>The save was refused or threw. The server is still running.</summary>
    SaveFailed = 3,
    /// <summary>The save was accepted but no save file appeared within the confirmation window. Nothing quit.</summary>
    SaveTimeout = 4,
    /// <summary>This process has no world-save path at all, so it will not quit.</summary>
    NoSavePath = 5,
    /// <summary>The save landed but nothing could schedule the quit.</summary>
    NoQuitPath = 6,
    /// <summary>
    /// The request's schema is not one this server reads. Refused without touching the save path.
    /// A client that predates this value reads it as a failed stop, which is what it is.
    /// </summary>
    UnsupportedRequest = 7,
    /// <summary>Review (L1): this sender asked too often (more than 5 requests in 60 s). Older clients read it as a failed stop.</summary>
    RateLimited = 8,
}

/// <summary>
/// Client → server: "save the world and stop". Sent on
/// <see cref = "CustomEventPolicy.StopServerEventId"/>. <see cref = "Nonce"/> is this client's
/// correlation value and is echoed by every reply; a reply for a different nonce belongs to an
/// earlier attempt and is dropped.
/// </summary>
internal struct StopServerRequest
{
    public const int CurrentSchema = 1;
    public int Schema;
    public int Nonce;
    public static StopServerRequest For(int nonce)
    {
        return default !;
    }
}

/// <summary>
/// Server → client, on the same id. Deliberately a different size from
/// <see cref = "StopServerRequest"/>, and each side registers only its own direction, so the
/// size-checked <c>CustomEvents.TryRead&lt;T&gt;</c> can never read one as the other.
/// </summary>
internal struct StopServerReply
{
    public const int CurrentSchema = 1;
    public int Schema;
    public int Nonce;
    public byte Accepted;
    public byte ReasonCode;
    public static StopServerReply For(int nonce, bool accepted, StopReplyReason reason)
    {
        return default !;
    }

    public bool IsAccepted => default !;
    public StopReplyReason Reason => default !;
    public bool IsCurrentSchema => default !;
}

/// <summary>
/// Job SERVERINST4. The transport under Progenitor's graceful <b>Stop server</b>, and the
/// production wiring of <see cref = "ServerProcessControl"/>'s and
/// <see cref = "ServerStopCommand"/>'s seams.
///
/// <para><b>Why not chat.</b> The stop used to be submitted as the text <c>.stop-server</c> through
/// whatever console route the client had, which meant the pane could not tell "the server refused
/// me" from "nothing was listening": there was no answer to correlate, so silence was the only
/// failure mode and every one of them fell to the force prompt — a kill, no save. This is
/// Progenitor's own reliable event channel instead: one reserved id, a nonce, and a reply that says
/// <em>which</em> check failed. <c>.stop-server</c> stays as a second entry to the same
/// <see cref = "ServerStopCommand.Execute"/> path, for an admin who would rather type it.</para>
///
/// <para><b>Admin.</b> The server re-reads <c>User</c> off the sender entity that
/// <c>CustomEvents</c> resolved from the connection and authorizes it with
/// <see cref = "ServerAdminList.AuthorizeShared"/>: on the admin list the game loads, <c>User.IsAdmin</c>
/// (adminauth), or the host of this private game — the rule the remote-install channel applies, so
/// an admin who installed a server mod can stop the server to load it. (F21, live 2026-10-07: this
/// used to test <c>User.IsAdmin</c> or the host only, so an admin-list admin who never ran
/// adminauth was refused, silently.) Nothing about identity or privilege travels inside the
/// request; a non-admin is answered <see cref = "StopReplyReason.NotAdmin"/> before the save path is
/// touched, and every decision is logged on the server.</para>
/// </summary>
internal static class StopServerEvents
{
    public const int EventId = CustomEventPolicy.StopServerEventId;
    private static bool _installed;
    private static int _nextNonce;
    /// <summary>The newest reply this client received, or null. One attempt is in flight at a time.</summary>
    private static StopServerReply? _lastReply;
    /// <summary>A fresh correlation value. Never 0, so "no attempt" and "attempt 0" cannot be confused.</summary>
    public static int NextNonce()
    {
        return default !;
    }

    /// <summary>Client: forget any reply left from an earlier attempt before sending a new one.</summary>
    public static void ClearReply()
    {
    }

    /// <summary>Client: record a decoded reply. Internal so the transport tests can drive it.</summary>
    public static void AcceptReply(StopServerReply reply)
    {
    }

    /// <summary>Client: the reply for <paramref name = "nonce"/>, or null. A reply for another nonce is ignored.</summary>
    public static StopServerReply? ReplyFor(int nonce)
    {
        return default !;
    }

    /// <summary>
    /// Server: decide and act on one decoded request, with the authorization as a bare bool (the
    /// shape the earlier tests drive): true is <see cref = "RemoteAuthorizedBy.AdminAuth"/>.
    /// </summary>
    public static void Handle(int nonce, bool isAdmin, Action<StopServerReply> send)
    {
    }

    /// <summary>
    /// Server: decide and act on one decoded request. Split out from the packet handler so the
    /// admin refusal, the ordering (reply, then save, then quit) and every refusal reason are
    /// testable without a game. <paramref name = "send"/> is how the answer reaches that one client;
    /// <paramref name = "log"/> receives one line per decision and per step, so no request ends
    /// without a server log line (F21, live 2026-10-07).
    ///
    /// <para><b>Who may stop.</b> <paramref name = "authorizedBy"/> is
    /// <see cref = "ServerAdminList.AuthorizeShared"/>'s answer for the sender: on the admin list the
    /// game loads, <c>User.IsAdmin</c> (adminauth), or the host of this private game. That is the
    /// rule the remote-install channel applies (<c>RemoteInstallActor.Authorized</c>), so an admin who
    /// may install a server mod may also stop the server to load it.</para>
    ///
    /// <para><b>One stop at a time.</b> A request that arrives while an accepted stop is still
    /// saving is answered accepted/<see cref = "StopReplyReason.Saving"/> and starts nothing: the
    /// first request's save and quit stand.</para>
    /// </summary>
    public static void Handle(int nonce, RemoteAuthorizedBy authorizedBy, string? who, Action<StopServerReply> send, Action<string>? log, ulong senderId = 0)
    {
    }

    /// <summary>The server is saving for an accepted stop. Cleared by a refusal that does not quit.</summary>
    private static bool _stopping;
    private static DateTime _stoppingSince;
    /// <summary>Review (L2): an accepted stop older than this that did not quit no longer blocks a new one.</summary>
    internal const double StoppingStaleSeconds = 120;
    internal const int MaxPerWindow = 5;
    internal const int WindowSeconds = 60;
    private static readonly System.Collections.Generic.Dictionary<ulong, System.Collections.Generic.Queue<DateTime>> Requests;
    /// <summary>Tests: the clock. Null: UTC now.</summary>
    internal static Func<DateTime>? ClockOverride { get; set; }

    private static DateTime Clock()
    {
        return default !;
    }

    private static bool Admit(ulong senderId)
    {
        return default !;
    }

    internal static bool StoppingForTests => default !;

    /// <summary>The wire word of a reason, as the logs and the readback write it.</summary>
    public static string ReasonWord(StopReplyReason reason)
    {
        return default !;
    }

    /// <summary>
    /// What a client says after "&lt;server&gt; refused: " for one reason (the Install tab's
    /// footer). An unknown value from a newer server reads as a stop that did not happen.
    /// </summary>
    public static string RefusalText(StopReplyReason reason)
    {
        return default !;
    }

    private static void Log(Action<string>? log, string line)
    {
    }

    internal static void ResetForTests()
    {
    }

    /// <summary>
    /// Registered from <c>Plugin.Install</c>, next to <c>Networking.ServerSettings.Install()</c>,
    /// and released from <c>Plugin.Uninstall</c> beside it: the handler is context-owned and must
    /// not survive a Core generation.
    /// </summary>
    internal static unsafe void Install()
    {
    }

    internal static unsafe void Uninstall()
    {
    }

    private static bool SendRequest(int nonce)
    {
        return default !;
    }

    private static unsafe void OnReply(int _, byte* payload, int length)
    {
    }

    private static unsafe void OnRequest(int _, Entity userEntity, User user, byte* payload, int length)
    {
    }
}
