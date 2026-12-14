using System;
using System.Collections.Generic;
using Progenitor.Install;

namespace Progenitor.Networking;
/// <summary>JOINTURNON: what the Mods list's switch did for the join screens (or the bridge).</summary>
internal sealed class JoinSwitchResult
{
    public bool Ok { get; init; }
    /// <summary>The switch's own sentence (<c>Turned on.</c>, <c>Turns on at the next start.</c>, a refusal).</summary>
    public string Message { get; init; }
    /// <summary>The switch is live: the change happened now (else it is recorded for the next start).</summary>
    public bool Now { get; init; }
    /// <summary>The switch's mode: <c>live</c>, <c>restart</c>, <c>unavailable</c>, <c>refused</c>, <c>hidden</c>.</summary>
    public string Mode { get; init; }
    public string Name { get; init; }
    /// <summary>Live 2026-10-05: turned on, but the per-server pause keeps it unloaded until the player leaves.</summary>
    public bool PausedHere { get; init; }
    /// <summary>Turned on, but it loads only when the player leaves (the joined server holds other mods paused).</summary>
    public bool LoadsAfterLeave { get; init; }

    public static JoinSwitchResult Fail(string message)
    {
        return default !;
    }
}

/// <summary>
/// JOINTURNON: the join screens' Turn on. A mod the player turned off in the Mods list is installed but not loaded, so
/// the handshake does not see it and the page used to offer a needless download. The screens now turn it on through the
/// Mods list's own switch (<c>ModSwitch.Set</c>, the same enable state, so the list shows it on afterwards): a
/// hot-loadable Progenitor mod loads now (the join continues as for other live fixes), anything else is recorded for
/// the next start and feeds Restart and rejoin.
/// </summary>
internal static partial class JoinFlowClient
{
    /// <summary>How long a turned-on hot mod may take to be declared before the screens move on anyway.</summary>
    internal const double TurnOnWaitSeconds = 8;
    /// <summary>
    /// The player's turned-off copy of a mod as the Mods list's switch sees it, or null (live: <c>ModsMenu.JoinOffCopyOf</c>,
    /// set by <see cref = "JoinFlowLive"/>; tests pin it). Null probe: no row offers Turn on.
    /// </summary>
    internal static Func<string, JoinOffCopy?>? OffCopyProbe { get; set; }
    /// <summary>Press the Mods list's switch for a mod (id, on) (live: <c>ModsMenu.SwitchForJoin</c>; tests pin it).</summary>
    internal static Func<string, bool, JoinSwitchResult>? SwitchProbe { get; set; }

    // Mods the screens turned on during this join: id → (name, version, route now|restart, required). The rejoin record and
    // the batch's result read it; a new join attempt forgets it.
    private static readonly Dictionary<string, (string Name, string Version, string Route, bool Required)> TurnedOnThisJoin;
    private sealed class TurnOnWait
    {
        public List<(string Id, string Version)> WaitFor { get; init; }
        public double Deadline { get; init; }
        public JoinMode Mode { get; init; }
        public int Generation { get; init; }
        public string Names { get; init; }
    }

    private static readonly List<TurnOnWait> TurnOnWaits;
    // Called with Gate held from OnJoinAttempt.
    private static void ForgetTurnOnsLocked()
    {
    }

    /// <summary>
    /// The facts' off-copy lookup for one model build: the probe asked once per mod (it reads the switch's state file
    /// and the preloader's renamed files), or null without a probe.
    /// </summary>
    private static Func<string, JoinOffCopy?>? OffCopyOfForBuild()
    {
        return default !;
    }

    private static JoinOffCopy? SafeOffCopy(string id)
    {
        return default !;
    }

    private static JoinSwitchResult SafeSwitch(string id, bool on)
    {
        return default !;
    }

    /// <summary>The effects' Turn on: each target through the Mods list's switch, then what the join needs next.</summary>
    private static string TurnOnLive(IReadOnlyList<JoinTurnOnTarget> targets, out JoinResultOffer? offer)
    {
        offer = default !;
        return default !;
    }

    // Called with Gate held: what the Result page offers after a restart-route turn-on — Restart and rejoin once nothing
    // else on the page still needs attention (the rest needs its own fix first), else null (the line says it).
    private static JoinResultOffer? RestartOfferAfterTurnOnLocked(string summary, ICollection<string> loadingNow)
    {
        return default !;
    }

    // Called with Gate held.
    private static JoinInstallRowState? InstallStateOfLocked(string key)
    {
        return default !;
    }

    private static void NoteTurnedOn(JoinTurnOnTarget t, string route)
    {
    }

    /// <summary>
    /// JOINTURNON: an install, update or server copy of a mod the player turned off switches it on first (a Progenitor
    /// mod only), so the copy the fix brings is not held off by the old choice and the Mods list shows it on.
    /// </summary>
    private static void TurnOnForFix(IEnumerable<string> ids)
    {
    }

    /// <summary>Once a frame: the hot turn-ons whose plugins are now declared (or whose wait ran out) move the join on.</summary>
    private static void TickTurnOns(double now)
    {
    }

    private static void FinishTurnOn(TurnOnWait w)
    {
    }

    /// <summary>
    /// The bridge's <c>join_ui mod_switch</c>: press the Mods list's switch for <paramref name = "id"/> without the UI, then
    /// refresh the screens. The reply's <c>switch</c> says what the switch did; <c>offCopy</c> what the screens now see.
    /// </summary>
    internal static Dictionary<string, object?> BridgeSwitch(string id, bool on)
    {
        return default !;
    }

    /// <summary>The readback of an off copy, or null.</summary>
    internal static Dictionary<string, object?>? DescribeOffCopy(JoinOffCopy? off)
    {
        return default !;
    }

    private static List<object?> DescribeTurnedOnLocked()
    {
        return default !;
    }
}
