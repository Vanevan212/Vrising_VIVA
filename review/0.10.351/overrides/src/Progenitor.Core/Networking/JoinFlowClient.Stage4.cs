using System;
using System.Collections.Generic;
using Progenitor.Install;

namespace Progenitor.Networking;
/// <summary>JOINFLOW4: the join screens' side of keeping both versions (Use kept X, the readback, the idle rule).</summary>
internal static partial class JoinFlowClient
{
    /// <summary>The joined server as the screens name it.</summary>
    internal static string ServerLabelNow
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// The joined server's name as this client knows it now (empty when unknown), when <paramref name = "host"/> is this
    /// join's; else empty. The screens' titles re-read it: the name can become known after the page was built.
    /// </summary>
    internal static string ServerNameNowFor(string? host)
    {
        return default !;
    }

    /// <summary>
    /// Something of the join flow is under way, so the version store must not swap back yet: the screens are open (the
    /// refusal screens included), a Thunderstore batch runs, a reconnect is in flight, or a fresh rejoin record waits.
    /// </summary>
    internal static bool BusyForVersions
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Answer the handshake again on this connection (live: <c>Handshake.ReDeclareSelf</c>; tests: a stand-in).</summary>
    internal static Func<bool> ReAnswerHandshake { get; set; }

    /// <summary>
    /// 2026-10-05: whether this client can fix the server's asked row <paramref name = "guid"/> by itself during the join, so
    /// its answer may declare it (the install window's local fix): a copy the player turned off that hot-loads and passes
    /// the server's check (Turn on, now), or a kept copy the server's check accepts that swaps in now (Use kept). A restart
    /// route fixes nothing inside the join, so it is not declared. Never throws.
    /// </summary>
    internal static bool CanFixLocally(string guid)
    {
        return default !;
    }

    /// <summary>"Use kept X": swap the kept copy in through the store; the Result page says what comes next.</summary>
    private static string UseKeptLive(JoinRequiredRow row, out JoinResultOffer? offer)
    {
        offer = default !;
        return default !;
    }

    /// <summary>The readback of a row's kept versions, or null.</summary>
    internal static Dictionary<string, object?>? DescribeKept(JoinRequiredRow row)
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the screens' sentences for kept copies. US English.</summary>
internal static class JoinKeptText
{
    public static string Refused(string name, string version, string why)
    {
        return default !;
    }

    public static string Swapped(string name, string version)
    {
        return default !;
    }

    public static string Swapping(string name, string version)
    {
        return default !;
    }

    public static string SwappedWindow(string name, string version)
    {
        return default !;
    }

    public static string SwappedInPlace(string name, string version)
    {
        return default !;
    }

    public static string SwappedRefused(string name, string version)
    {
        return default !;
    }

    public static string Queued(string name, string version)
    {
        return default !;
    }
}
