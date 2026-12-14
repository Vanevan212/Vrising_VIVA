using System;
using System.Collections.Generic;
using System.IO;

namespace Progenitor.Install;
/// <summary>AUTOUPDATE2: one update the version store applies (the verified bytes of the new plugin image).</summary>
internal sealed class StoreUpdateRequest
{
    /// <summary>The listing key (<c>Owner-Name</c>).</summary>
    public string Package { get; init; }
    /// <summary>The listing version written (the store keeps the copy under this version).</summary>
    public string Version { get; init; }
    public string PluginId { get; init; }
    public byte[] Bytes { get; init; }
    /// <summary>The image is admitted for a hot load apart from the old copy being loaded (the store's route then decides).</summary>
    public bool HotImage { get; init; }
    /// <summary>Why the image is not hot (the admission's reason), for the result line.</summary>
    public string NotHotReason { get; init; }
    /// <summary>The ledger row the copy carries while it is active (path and sha are set when it is placed).</summary>
    public ParkedLedgerRow? Ledger { get; init; }
}

/// <summary>AUTOUPDATE2: what the store did with an update.</summary>
internal sealed class StoreUpdateResult
{
    /// <summary>The store does not hold this mod's active copy (another route writes it): nothing was done.</summary>
    public bool NotApplicable { get; init; }
    public bool Ok { get; init; }
    /// <summary><c>now</c> (the reloader swaps it within seconds) or <c>restart</c> (the next start).</summary>
    public string Route { get; init; }
    /// <summary>The file placed (or queued), absolute.</summary>
    public string Path { get; init; }
    public string Sha256 { get; init; }
    /// <summary>The version it replaced, kept in the store (empty when none was active).</summary>
    public string Previous { get; init; }
    public string Message { get; init; }
    /// <summary>What was superseded on the way (a pending copy), or empty.</summary>
    public string Superseded { get; init; }
    /// <summary>A swap under another file name waits for the old copy to unload (the frame's pump places it).</summary>
    public bool AwaitingPlace { get; init; }
    /// <summary>Review H1: not written now (the apply window closed, or the copy is placed for a server): tried later, not a failure.</summary>
    public bool Deferred { get; init; }

    public static StoreUpdateResult Defer(string why)
    {
        return default !;
    }

    public static StoreUpdateResult Skip(string why)
    {
        return default !;
    }

    public static StoreUpdateResult Fail(string why)
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE2: updates through the version store (JOINFLOW4). The new image is kept as a copy, then swapped in like any
/// kept copy: the active copy is parked first (journal, read back), then the new one is written under the same file name,
/// so the reloader unloads and loads it in one scan (now), or it is queued in <c>progenitor-pending</c> with the old copy
/// marked (restart). A queued update is superseded by a newer one (phase 1 open issue 1); a copy another install left in
/// <c>progenitor-pending</c> for this package is superseded when the install ledger shows Progenitor wrote it.
/// Game-free: the store is behind <see cref = "ModVersionService"/>.
/// </summary>
internal static class StoreUpdate
{
    /// <summary>
    /// Removes a pending copy another install wrote for this package (absolute path): true with what it did, false with
    /// why it may not (not Progenitor's, other bytes, another package). Live: <see cref = "PendingSupersede.TryRemove"/>.
    /// </summary>
    internal delegate bool RemovePending(string package, string path, out string message);
    public static StoreUpdateResult Apply(ModVersionService? svc, StoreUpdateRequest req, RemovePending? removePending)
    {
        return default !;
    }

    private static string PreviousOf(ModVersionService svc, string id, ModCopy active)
    {
        return default !;
    }

    /// <summary>
    /// The copy <b>Roll back</b> returns to: the most recently kept copy of the player's own (not one a server sent) that is
    /// older than the active version and not the queued one. Null when there is none.
    /// </summary>
    public static ParkedVersion? RollbackTarget(ModVersionEntry? entry)
    {
        return default !;
    }

    /// <summary>
    /// Put <paramref name = "version"/> (a kept copy) back: now when the reloader can, else at the next start. While an update
    /// waits for the next start, that queued copy is superseded by this one. <paramref name = "forget"/>: delete the kept
    /// copy of that version afterward (a version that failed to load).
    /// </summary>
    public static ModVersionResult RollBack(ModVersionService? svc, string pluginId, string version, string forget = "")
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE2 (phase 1 open issue 1): a copy waiting in <c>progenitor-pending</c> that Progenitor's install ledger shows it
/// wrote for the same package (a pending row with this path and these bytes) may be replaced by a newer update. Anything
/// else in the way is refused, as before.
/// </summary>
internal static class PendingSupersede
{
    /// <summary>The ledger row of <paramref name = "path"/> when it is this package's pending copy with the ledgered bytes, else null with why.</summary>
    public static ServerInstallLedgerEntry? OwnRow(string gameRoot, string package, string path, out string why)
    {
        why = default !;
        return default !;
    }

    /// <summary>Delete this package's pending copy and its ledger row (see <see cref = "OwnRow"/>).</summary>
    public static bool TryRemove(string gameRoot, string package, string path, out string message)
    {
        message = default !;
        return default !;
    }
}
