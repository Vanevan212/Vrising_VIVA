using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using Progenitor.Persistence;

namespace Progenitor.Install;
/// <summary>JOINFLOW4: why a store operation refused or failed.</summary>
internal enum ModVersionCode
{
    Ok = 0,
    NotFound = 1,
    HashMismatch = 2,
    AllowlistRefused = 3,
    ManagedElsewhere = 4,
    TwoCopies = 5,
    Busy = 6,
    Queued = 7,
    BadName = 8,
    TooLarge = 9,
    Protected = 10,
    Failed = 11,
    NothingToDo = 12,
}

/// <summary>JOINFLOW4: the answer of a store operation (plain values; the bridge and the screens show <see cref = "Message"/>).</summary>
internal sealed class ModVersionResult
{
    public bool Ok { get; init; }
    public ModVersionCode Code { get; init; }
    public string Message { get; init; }
    /// <summary><c>now</c> or <c>restart</c> for a swap, else empty.</summary>
    public string Route { get; init; }
    public string Version { get; init; }
    /// <summary>
    /// A swap now under another file name: the displaced copy is removed and kept, and the kept copy is written by
    /// <see cref = "ModVersionEngine.CompletePlace"/> once the displaced plugin has unloaded.
    /// </summary>
    public bool AwaitingPlace { get; init; }

    public static ModVersionResult Done(string message, string route = "", string version = "")
    {
        return default !;
    }

    public static ModVersionResult Refuse(ModVersionCode code, string message)
    {
        return default !;
    }

    public static string CodeName(ModVersionCode c)
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the ledger and record rows of one copy (either may be absent).</summary>
internal sealed class ParkedBooks
{
    public static readonly ParkedBooks None;
    public ParkedLedgerRow? Ledger { get; init; }
    public ParkedRecordRow? Record { get; init; }
}

/// <summary>
/// JOINFLOW4: the install ledger (<c>progenitor-install.json</c>) and the server-mods record
/// (<c>progenitor-server-mods.txt</c>) describe the <b>active</b> files only. Parking a copy takes its rows out (they
/// travel with the parked entry), and swapping it back in puts them back under the path it lands on. Every call is
/// idempotent, because the journal's recovery may run it twice.
/// </summary>
internal interface IModVersionBooks
{
    /// <summary>The rows of the file at <paramref name = "bepRelPath"/> (relative to the BepInEx root), read only.</summary>
    ParkedBooks Peek(string modId, string bepRelPath, string fileName);
    /// <summary>Remove the rows of that file.</summary>
    void Remove(string modId, string bepRelPath, string fileName);
    /// <summary>Put <paramref name = "books"/> back for the file now at <paramref name = "bepRelPath"/>.</summary>
    void Put(string modId, ParkedBooks books, string bepRelPath, string fileName, string sha256, long size, bool pending);
}

/// <summary>JOINFLOW4: books that keep nothing (tests and a process without a ledger).</summary>
internal sealed class NoModVersionBooks : IModVersionBooks
{
    public static readonly NoModVersionBooks Instance;
    public ParkedBooks Peek(string modId, string bepRelPath, string fileName)
    {
        return default !;
    }

    public void Remove(string modId, string bepRelPath, string fileName)
    {
    }

    public void Put(string modId, ParkedBooks books, string bepRelPath, string fileName, string sha256, long size, bool pending)
    {
    }
}

/// <summary>JOINFLOW4: the engine's surroundings (tests supply plain values and fault points).</summary>
internal sealed class ModVersionEnv
{
    public ModVersionEnv(ModVersionPaths paths)
    {
    }

    public ModVersionPaths Paths { get; }
    public Func<DateTime> Now { get; set; }
    /// <summary>The reload allowlist's verdict on (file name, sha256): null when it may load, else why not.</summary>
    public Func<string, string, string?> Allow { get; set; }
    public IModVersionBooks Books { get; set; }
    public ModVersionLimits Limits { get; set; }
    public Action<string>? Info { get; set; }
    public Action<string>? Warn { get; set; }
    /// <summary>Tests: called at each named step of an operation; a throw there is a crash at that point.</summary>
    public Action<string>? Fault { get; set; }
}

/// <summary>How a park leaves the active copy.</summary>
internal enum ParkMode
{
    /// <summary>The active file is removed now: the reloader unloads it within a second.</summary>
    Move = 0,
    /// <summary>The active file stays loaded and gets a <c>.uninstall</c> marker: Bootstrap removes it at the next start, before the promote.</summary>
    CopyAndMark = 1,
}

/// <summary>JOINFLOW4: what to park.</summary>
internal sealed class ParkRequest
{
    public string ModId { get; init; }
    /// <summary>The active file (absolute), in <c>progenitor-reload</c>.</summary>
    public string ActivePath { get; init; }
    public string Version { get; init; }
    public ModVersionSource Source { get; init; }
    public string SourceDetail { get; init; }
    public bool UserInstalled { get; init; }
    public string Level { get; init; }
    public string Rule { get; init; }
    public ParkMode Mode { get; init; }
    /// <summary>What replaces it (the server's version), recorded as the active version, or null.</summary>
    public ActiveVersion? Replacement { get; init; }
}

/// <summary>JOINFLOW4: the active copy a swap displaces (null when there is none).</summary>
internal sealed class SwapActive
{
    public string Path { get; init; }
    public string Version { get; init; }
    public ModVersionSource Source { get; init; }
    public string SourceDetail { get; init; }
    public bool UserInstalled { get; init; }
    public string Level { get; init; }
    public string Rule { get; init; }
}

/// <summary>JOINFLOW4: what to swap in.</summary>
internal sealed class SwapRequest
{
    public string ModId { get; init; }
    public string Version { get; init; }
    /// <summary>True: the restart route (pending + marker). False: now (the reloader swaps it within a couple of seconds).</summary>
    public bool Restart { get; init; }
    public SwapActive? Active { get; init; }
    /// <summary>The server key it is swapped in for (empty: the player's own choice, which also makes it preferred).</summary>
    public string ForServer { get; init; }
    public string ForServerName { get; init; }
}

/// <summary>
/// JOINFLOW4: the version store's file operations. Every operation that touches more than one file writes a journal
/// (<c>progenitor-versions/journal.json</c>) first, holding the manifest before and after, the files it creates, and
/// the one observable fact that decides whether it committed. A crash anywhere leaves either the old state or the
/// new one: <see cref = "Recover"/> (run at Core start) checks that fact and rolls forward or back. Writes go through
/// <c>.part</c> and a move; a parked copy is hash-checked before it is swapped in.
/// </summary>
internal sealed class ModVersionEngine
{
    private readonly ModVersionEnv _env;
    private readonly object _gate;
    private string _awaitingMod;
    private DateTime _awaitingSince;
    public ModVersionEngine(ModVersionEnv env)
    {
    }

    public ModVersionEnv Env => default !;
    private ModVersionPaths P => default !;

    public ModVersionManifest Read()
    {
        return default !;
    }

    private ModVersionManifest ReadLocked()
    {
        return default !;
    }

    public bool JournalPending => default !;

    /// <summary>The journal on disk (raw JSON), or empty.</summary>
    public string JournalText()
    {
        return default !;
    }

    // ---- park ----------------------------------------------------------------------------------
    public ModVersionResult Park(ParkRequest r)
    {
        return default !;
    }

    private ModVersionResult ParkLocked(ParkRequest r)
    {
        return default !;
    }

    /// <summary>
    /// The parked slot for (version, bytes): the same copy refreshed, or a new folder. A slot is only reused without a
    /// copy when its file is on disk with those bytes under that name (review: a row whose file went missing must never
    /// stand in for the copy that is about to be removed). Reused under another file name, the old stored file is
    /// <paramref name = "orphan"/>, deleted once the operation commits.
    /// </summary>
    private ParkedVersion PlaceParked(string modId, ModVersionEntry entry, string version, string file, string sha, long size, DateTime now, out bool needCopy, out string? orphan)
    {
        needCopy = default !;
        orphan = default !;
        return default !;
    }

    // ---- updates (AUTOUPDATE2) -------------------------------------------------------------------
    /// <summary>
    /// AUTOUPDATE2: keep a downloaded, verified copy (an update) in the store so <see cref = "SwapIn"/> can place it as any
    /// kept copy. It is the player's own (never evicted unless asked) and carries the ledger row it gets when it is active.
    /// One file, then the manifest: a crash between leaves a stray file the next add of that version overwrites.
    /// </summary>
    public ModVersionResult AddCopy(string modId, string version, string fileName, byte[] bytes, ParkedLedgerRow? ledger, ModVersionSource source, string sourceDetail)
    {
        return default !;
    }

    /// <summary>
    /// AUTOUPDATE2 (phase 1 open issue 1): a swap is queued for the next start and a newer kept copy should load instead.
    /// The queued pending file and its ledger row are superseded. Review M3: journaled like a swap. The journal (manifest
    /// before and after, the image expected) is written first; then the new image replaces the queued file <b>in place</b>
    /// (same name, one atomic move), so there is never a second pending copy of the plugin to promote; then the books and
    /// the manifest. A crash before the move leaves the old queue (undone at Core start); after it, the queue is finished.
    /// The active copy stays marked; the version that was queued stays kept.
    /// </summary>
    public ModVersionResult Requeue(string modId, string version)
    {
        return default !;
    }

    /// <summary>The committed half of a requeue: the pending row names the new image, the manifest the new queue.</summary>
    private void FinishRequeueLocked(ModVersionJournal j)
    {
    }

    private string _orphanStamp;
    /// <summary>How often the orphan check parsed the manifest (tests: it parses only when the file changed).</summary>
    public int OrphanManifestReads { get; private set; }

    private readonly List<(string Id, string PendingRel)> _queued;
    /// <summary>
    /// AUTOUPDATE2: a swap queued for the next start whose pending file is gone in this session (a Cancel install deleted
    /// it) would still remove the marked active copy at the next start and leave the player without the mod. Each such
    /// queue is dropped: the active copy's removal marker goes and its install-ledger row comes back. A file the start
    /// already promoted is not an orphan (the reload copy holds the queued bytes). One line per change; the ids dropped in
    /// <paramref name = "dropped"/>. Review L3: cheap when nothing is queued: the manifest is parsed only when its file
    /// changed, and the queued files are checked with one existence test each.
    /// </summary>
    public List<string> UnqueueOrphans(out List<string> dropped)
    {
        dropped = default !;
        return default !;
    }

    public List<string> UnqueueOrphans()
    {
        return default !;
    }

    // ---- swap ----------------------------------------------------------------------------------
    public ModVersionResult SwapIn(SwapRequest r)
    {
        return default !;
    }

    private ModVersionResult SwapLocked(SwapRequest r)
    {
        return default !;
    }

    /// <summary>The mod whose swap waits for its displaced plugin to unload (this engine's swap), or empty.</summary>
    public string AwaitingMod
    {
        get
        {
            return default !;
        }
    }

    /// <summary>When that swap removed the displaced copy.</summary>
    public DateTime AwaitingSince
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// The second half of a swap under another file name: write the kept copy (hash-checked again) now that the
    /// displaced plugin has unloaded, and commit. Idempotent: with nothing waiting it answers <c>nothing-to-do</c>.
    /// </summary>
    public ModVersionResult CompletePlace()
    {
        return default !;
    }

    /// <summary>
    /// Give up a swap that waits for its unload (the displaced plugin never unloaded): the displaced copy goes back to
    /// its place (the reloader sees a changed file and keeps one copy), the kept one stays kept.
    /// </summary>
    public string AbortWaiting(string why)
    {
        return default !;
    }

    /// <summary>
    /// Give up a waiting swap because another copy of the mod took over (another install wrote one): the displaced copy
    /// stays kept and is not put back beside it; the incoming copy stays kept; the active copy is no longer the store's.
    /// </summary>
    public string AbortPlace(string why)
    {
        return default !;
    }

    private string AbortPlaceLocked(ModVersionJournal j, string why)
    {
        return default !;
    }

    /// <summary>The active version a journal's manifest records for a mod (for the log and the answer).</summary>
    private static string VersionIn(string manifestJson, string modId)
    {
        return default !;
    }

    // ---- journal ------------------------------------------------------------------------------
    /// <summary>
    /// Finish or undo an operation a crash interrupted. The committing fact: a park moved (the active file is no
    /// longer those bytes) or marked (the marker exists); a swap placed its file (the target holds the incoming bytes),
    /// or removed the active copy, in which case the target is written from the kept copy and the swap rolls forward.
    /// Anything short of that rolls back: the files this operation created are deleted and the old manifest is written.
    /// </summary>
    public string Recover()
    {
        return default !;
    }

    private string TryRecoverLocked(bool forceUndo = false)
    {
        return default !;
    }

    /// <summary>A kept file to read back: there, and those bytes (an empty path is never read).</summary>
    private bool Readable(string rel, string sha)
    {
        return default !;
    }

    private string RecoverLocked(bool forceUndo = false)
    {
        return default !;
    }

    private bool StoredIntact(string rel, string sha)
    {
        return default !;
    }

    /// <summary>The committed half of an operation: drop the swapped-in copy from the store, the books, the manifest, the journal.</summary>
    private void FinishLocked(ModVersionJournal j)
    {
    }

    private void WriteManifestJson(string json)
    {
    }

    private static void TryDeleteEmptyDir(string? dir)
    {
    }

    // ---- bookkeeping ---------------------------------------------------------------------------
    /// <summary>Record what is active for a mod (a Thunderstore or server copy placed for a server).</summary>
    public void NoteActive(string modId, ActiveVersion? active)
    {
    }

    public ModVersionResult SetPreferred(string modId, string version)
    {
        return default !;
    }

    /// <summary>Delete one kept copy. A copy the player installed is only deleted with <paramref name = "force"/> (they asked).</summary>
    public ModVersionResult Forget(string modId, string version, bool force)
    {
        return default !;
    }

    /// <summary>
    /// At Core start: finish an interrupted operation, settle a swap the start promoted (or did not), drop parked rows
    /// whose file is gone, and sweep <c>.part</c> leftovers. Returns one line per change.
    /// </summary>
    public List<string> Reconcile()
    {
        return default !;
    }

    // ---- bounds ----------------------------------------------------------------------------------
    /// <summary>Apply the bounds now (the bridge and tests). Returns what was dropped.</summary>
    public List<string> Evict()
    {
        return default !;
    }

    private List<string> EvictLocked(string keepMod, string keepVersion)
    {
        return default !;
    }

    // ---- helpers ---------------------------------------------------------------------------------
    private void Step(string name)
    {
    }

    private void Info(string line)
    {
    }

    private void Warn(string line)
    {
    }
}

/// <summary>Tests: a simulated crash. The engine does not recover from it (a crash does not either).</summary>
internal sealed class FaultException : Exception
{
    public FaultException(string step) : base("fault at " + step)
    {
    }
}

/// <summary>JOINFLOW4: the store's bounds: at most N copies per mod and a total size, oldest-unused dropped first.</summary>
internal static class ModVersionBounds
{
    /// <summary>
    /// What to drop, as (mod, version, dir). Never the player's own copies, never a mod's preferred version, never a
    /// copy queued for the next start, never (<paramref name = "keepMod"/>, <paramref name = "keepVersion"/>) — the copy
    /// the operation just kept. A mod whose copies are all protected may stay over the count.
    /// </summary>
    public static List<(string Id, string Version, string Dir)> Plan(ModVersionManifest m, ModVersionLimits limits, string keepMod, string keepVersion)
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: <c>progenitor-versions/journal.json</c>: one operation in progress.</summary>
internal sealed class ModVersionJournal
{
    public const string OpPark = "park";
    public const string OpSwap = "swap";
    /// <summary>AUTOUPDATE2 review M3: a queued swap's pending file replaced in place by a newer kept copy.</summary>
    public const string OpRequeue = "requeue";
    public string Op { get; set; }
    public string ModId { get; set; }
    /// <summary>park: <c>move</c> / <c>mark</c>; swap: <c>now</c> / <c>restart</c>.</summary>
    public string Mode { get; set; }
    public string Before { get; set; }
    public string After { get; set; }
    /// <summary>The displaced (active) file, relative to the BepInEx root, its sha256 and name.</summary>
    public string Active { get; set; }
    public string ActiveSha { get; set; }
    public string ActiveFile { get; set; }
    /// <summary>Where the displaced copy is kept (swap), relative.</summary>
    public string ActiveStored { get; set; }
    /// <summary>swap: the file placed, and its sha256 (the committing fact).</summary>
    public string Target { get; set; }
    public string TargetSha { get; set; }
    /// <summary>park: the copy written into the store; swap: the incoming kept copy.</summary>
    public string Stored { get; set; }
    public string StoredSha { get; set; }
    public string Marker { get; set; }
    public List<string> Created { get; set; }
    /// <summary>Files deleted only once the operation commits (a kept copy's old stored name).</summary>
    public List<string> DeleteAfter { get; set; }
    public ParkedLedgerRow? IncomingLedger { get; set; }
    public ParkedRecordRow? IncomingRecord { get; set; }
    public long IncomingSize { get; set; }

    public void Write(string path)
    {
    }

    public static ModVersionJournal? Read(string path, out string error)
    {
        error = default !;
        return default !;
    }

    private static string S(JsonElement o, string name)
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the store's sentences. US English.</summary>
internal static class ModVersionText
{
    public static string HashMismatch(string id, string version, string expected, string actual)
    {
        return default !;
    }

    public static string Allowlist(string id, string version, string file, string why)
    {
        return default !;
    }

    public static string InTheWay(string file, bool pending)
    {
        return default !;
    }

    public static string SwappedNote(string version)
    {
        return default !;
    }

    public static string AwaitingNote(string version)
    {
        return default !;
    }

    public static string QueuedNote(string version)
    {
        return default !;
    }
}
