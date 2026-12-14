using System;
using System.Collections.Generic;
using System.IO;
using Progenitor.Networking;

namespace Progenitor.Install;
/// <summary>JOINFLOW4: one file on disk that declares a plugin GUID.</summary>
internal sealed class ModCopy
{
    public string Path { get; init; }
    /// <summary><c>reload</c>, <c>pending</c> or <c>plugins</c>.</summary>
    public string Folder { get; init; }
    /// <summary>The <c>[BepInPlugin]</c> version read from the file.</summary>
    public string Version { get; init; }
    public string Name => default !;
}

/// <summary>JOINFLOW4: what the version store asks of the running game (tests supply a fake).</summary>
internal interface IModVersionRuntime
{
    /// <summary>Every DLL declaring <paramref name = "modId"/>: <c>progenitor-reload</c> (flat), <c>progenitor-pending</c>, and the chainloader's copy.</summary>
    IReadOnlyList<ModCopy> CopiesOf(string modId);
    /// <summary>MANAGED1: the mod manager that installed a <c>BepInEx/plugins</c> copy, else null.</summary>
    string? ManagedBy(string modId);
    bool UnsafeHarmony(string modId);
    /// <summary>
    /// Why the reloader cannot unload <paramref name = "modId"/> now, as a sentence ("" when it can). The live runtime
    /// names the concrete cause (ctx.UnsafeHarmony, a retiring generation, an older Bootstrap); the default derives it
    /// from <see cref = "UnsafeHarmony"/>.
    /// </summary>
    string UnloadBlocker(string modId)
    {
        return default !;
    }

    /// <summary>Loaded reload plugins that would be unloaded with it (its dependents).</summary>
    int Dependents(string modId);
    /// <summary>The dependents' names for the route reason, or "".</summary>
    string DependentNames(string modId)
    {
        return default !;
    }

    bool LoaderBusy { get; }

    /// <summary>The version this client declares for it now (its handshake row), or null when it is not loaded.</summary>
    string? LoadedVersion(string modId);
    /// <summary>
    /// The reloader's own answer: true while it holds a loaded plugin with this GUID, false when it does not, null when
    /// it cannot say (an older Bootstrap). A swap under another file name waits on this before it writes.
    /// </summary>
    bool? ReloaderHolds(string modId);
    /// <summary>The level and version rule it declares now (names), or empty.</summary>
    (string Level, string Rule) Declared(string modId);
    /// <summary>The server-mods record names this file (a server's copy): its host key, else null.</summary>
    string? ServerRecordHost(string fileName);
}

/// <summary>JOINFLOW4: one swap the join plans: the mod, the kept version the server needs, and its route.</summary>
internal sealed class JoinSwapPlan
{
    public string Id { get; init; }
    public string Version { get; init; }
    public ModVersionDecision Decision { get; init; }
}

/// <summary>
/// JOINFLOW4: the version store as the client uses it — find the active copy, decide the route, park, swap, restore.
/// Game-free: the running game is behind <see cref = "IModVersionRuntime"/>.
/// </summary>
internal sealed class ModVersionService
{
    public ModVersionService(ModVersionEngine engine, IModVersionRuntime runtime)
    {
    }

    public ModVersionEngine Engine { get; }
    public IModVersionRuntime Runtime { get; }

    public ModVersionManifest Manifest()
    {
        return default !;
    }

    /// <summary>The active reload copy, or null; <paramref name = "refusal"/> when the copies on disk rule a park or swap out.</summary>
    public ModCopy? ActiveCopy(string modId, out ModVersionDecision? refusal, out List<ModCopy> others)
    {
        refusal = default !;
        others = default !;
        return default !;
    }

    /// <summary>The route facts for a swap of <paramref name = "modId"/>.</summary>
    public ModVersionRouteFacts Facts(string modId, IReadOnlyList<ModCopy> others, bool forceRestart, bool midJoin, string? ignorePending = null)
    {
        return default !;
    }

    private string UnloadBlockerOf(string modId)
    {
        return default !;
    }

    private static string SafeText(Func<string> read)
    {
        return default !;
    }

    /// <summary>
    /// Keep the active copy of <paramref name = "modId"/> before something else replaces it (the server's copy, a
    /// Thunderstore version, the bridge's force-park). The route decides how: removed now when the reloader can
    /// unload it, else kept loaded and marked for removal at the next start.
    /// </summary>
    public ModVersionResult KeepActive(string modId, ActiveVersion? replacement, bool forceRestart = false, bool requireMove = false, bool midJoin = false)
    {
        return default !;
    }

    /// <summary>
    /// Swap kept <paramref name = "version"/> in. <paramref name = "forServer"/> empty: the player's own choice (it becomes
    /// preferred). <paramref name = "midJoin"/>: called outside the handshake while a join is under way (refused).
    /// </summary>
    public ModVersionResult Swap(string modId, string version, string forServer, string forServerName, bool forceRestart = false, bool midJoin = false, bool nowOnly = false)
    {
        return default !;
    }

    /// <summary>
    /// The second half of a swap under another file name: write the kept copy once the displaced plugin is no longer
    /// loaded (or <paramref name = "force"/>, after the caller's deadline). Null while it still waits; the
    /// <c>nothing-to-do</c> answer when no swap waits.
    /// </summary>
    public ModVersionResult? TryCompletePlace(bool force)
    {
        return default !;
    }

    /// <summary>Give up a swap whose displaced plugin never unloaded: the displaced copy goes back.</summary>
    public string AbortWaiting(string why)
    {
        return default !;
    }

    /// <summary>Swap the player's preferred version back in (the bridge's and the mod page's Restore).</summary>
    public ModVersionResult RestorePreferred(string modId, string? version = null, bool midJoin = false)
    {
        return default !;
    }

    /// <summary>
    /// At Core start (2026-10-05, server distribution removed): delete every kept copy a server sent
    /// (<see cref = "ModVersionSource.Server"/>, not the player's own), so "Use kept" can never swap server-sent bytes
    /// back in. Copies from Thunderstore and the player's own are untouched. One line per copy deleted or left.
    /// </summary>
    public List<string> ForgetServerCopies()
    {
        return default !;
    }

    /// <summary>True when <see cref = "ForgetServerCopies"/> was skipped because a swap was still being finished.</summary>
    public bool ForgetServerCopiesDue { get; private set; }

    /// <summary>Run <see cref = "ForgetServerCopies"/> again when an earlier pass had to wait; empty otherwise.</summary>
    public List<string> ForgetServerCopiesIfDue()
    {
        return default !;
    }

    /// <summary>
    /// At Core start, after <see cref = "ModVersionEngine.Reconcile"/>: a mod whose server copy was recorded as active
    /// but which has no copy on disk at all (the start removed the player's marked copy, then refused or lost the
    /// server's pending one) gets the player's preferred kept copy back, so the player is never left without the mod.
    /// </summary>
    public List<string> RepairMissingActive()
    {
        return default !;
    }

    /// <summary>
    /// After leaving a server (no world): every mod whose active copy was placed for a server gets the player's
    /// preferred version back — now when the reloader can swap it, else queued for the next start. A mod with nothing
    /// to restore is simply marked as the player's.
    /// </summary>
    public List<string> RestoreAfterLeave()
    {
        return default !;
    }

    /// <summary>
    /// The same, one swap at a time: <paramref name = "more"/> when a swap waits for its displaced plugin to unload (the
    /// caller runs this again once it is placed).
    /// </summary>
    public List<string> RestoreAfterLeave(out bool more)
    {
        more = default !;
        return default !;
    }

    private bool HasPendingCopy(string modId)
    {
        return default !;
    }

    /// <summary>The swaps a join needs: for every kept mod the server asked about, the kept version its check accepts.</summary>
    public List<JoinSwapPlan> PlanForJoin(IReadOnlyList<Handshake.ModRecord> asked, IReadOnlyList<Handshake.ModRecord> provided, Func<string, bool>? paused = null)
    {
        return default !;
    }

    /// <summary>Why a kept copy cannot be swapped in as it is on disk (its hash or the allowlist), or null.</summary>
    public string? KeptCopyProblem(string modId, ParkedVersion p)
    {
        return default !;
    }

    /// <summary>Where the active copy came from, and whether it is the player's own.</summary>
    private (ModVersionSource Source, string Detail, bool User) Provenance(string modId, ModCopy active)
    {
        return default !;
    }

    private string VersionOf(string modId, ModCopy active)
    {
        return default !;
    }

    private static bool Safe(Func<bool> f)
    {
        return default !;
    }

    private static int SafeInt(Func<int> f)
    {
        return default !;
    }
}
