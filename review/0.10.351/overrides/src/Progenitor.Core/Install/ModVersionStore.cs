using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Progenitor.Install;
/// <summary>
/// JOINFLOW4: where a parked copy came from. <see cref = "User"/> is a copy nobody installed for a server (the
/// player's own install, a deploy, a mod dropped in by hand); it is never evicted unless the player asks.
/// </summary>
internal enum ModVersionSource
{
    User = 0,
    Thunderstore = 1,
    Server = 2,
}

/// <summary>JOINFLOW4: a copy of the same mod id from the server-mods record (<c>progenitor-server-mods.txt</c>), kept with a parked copy.</summary>
internal sealed class ParkedRecordRow
{
    public string Sha256 { get; set; }
    public string FileName { get; set; }
    public string Id { get; set; }
    public string Version { get; set; }
    public string HostKey { get; set; }
    public string Host { get; set; }
    public bool Always { get; set; }
    public string InstalledUtc { get; set; }
}

/// <summary>JOINFLOW4: the install-ledger row (<c>progenitor-install.json</c>) of a copy, kept while the copy is parked.</summary>
internal sealed class ParkedLedgerRow
{
    public string Path { get; set; }
    public string Sha256 { get; set; }
    public long Size { get; set; }
    public string Category { get; set; }
    public string Source { get; set; }
    public string WrittenUtc { get; set; }
    public string PluginId { get; set; }
    public string Route { get; set; }
}

/// <summary>JOINFLOW4: one parked (kept, not loaded) copy of a mod.</summary>
internal sealed class ParkedVersion
{
    public string Version { get; set; }
    /// <summary>The store folder under the mod's folder (the version, or <c>version~sha8</c> when two builds share a version).</summary>
    public string Dir { get; set; }
    /// <summary>The file name the copy had when it was active, and gets back when it is swapped in.</summary>
    public string File { get; set; }
    public string Sha256 { get; set; }
    public long Size { get; set; }
    public ModVersionSource Source { get; set; }
    /// <summary><c>Owner-Name@1.8.2</c> for Thunderstore, <c>fp@host</c> for a server's copy, else empty.</summary>
    public string SourceDetail { get; set; }
    /// <summary>Where it was active: <c>reload</c> or <c>pending</c>.</summary>
    public string Placement { get; set; }
    /// <summary>The player's own copy (see <see cref = "ModVersionSource.User"/>): never evicted.</summary>
    public bool UserInstalled { get; set; }
    public DateTime ParkedUtc { get; set; }
    public DateTime LastUsedUtc { get; set; }
    /// <summary>The handshake level and version rule this copy declared when it was active (empty when unknown).</summary>
    public string Level { get; set; }
    public string Rule { get; set; }
    public ParkedLedgerRow? Ledger { get; set; }
    public ParkedRecordRow? Record { get; set; }
    /// <summary>
    /// A copy a server sent (an older Core's server-copy install) that the player never made their own. Since 2026-10-05
    /// such a copy is never swapped back in: it is skipped by every pick and deleted at Core start.
    /// </summary>
    public bool ServerSent => default !;

    public ParkedVersion Clone()
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the copy that is active now, as far as the store knows it (set when the store or the join flow placed it).</summary>
internal sealed class ActiveVersion
{
    public string Version { get; set; }
    /// <summary>The active file's name in <c>progenitor-reload</c> (empty when not known, e.g. a Thunderstore install still running).</summary>
    public string File { get; set; }
    public string Sha256 { get; set; }
    /// <summary>The server key (<c>fp@host</c>) it was placed for, or empty when it is the player's choice.</summary>
    public string ForServer { get; set; }
    public string ForServerName { get; set; }
    public ModVersionSource Source { get; set; }

    public ActiveVersion Clone()
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: a swap queued for the next start (the restart route).</summary>
internal sealed class PendingSwap
{
    public string Version { get; set; }
    /// <summary>The pending file, relative to the BepInEx root (<c>progenitor-pending/x.dll</c>).</summary>
    public string PendingFile { get; set; }
    /// <summary>The name it promotes to in <c>progenitor-reload</c>.</summary>
    public string File { get; set; }
    public string Sha256 { get; set; }
    /// <summary>The active file marked for removal at the next start (relative), or empty.</summary>
    public string Marked { get; set; }
    public string ForServer { get; set; }
    public string ForServerName { get; set; }
    public DateTime QueuedUtc { get; set; }

    public PendingSwap Clone()
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: one mod's versions in the store.</summary>
internal sealed class ModVersionEntry
{
    public string Id { get; set; }
    /// <summary>The version the player prefers: the one they last chose, else (empty) the newest copy they installed.</summary>
    public string Preferred { get; set; }
    public ActiveVersion? Active { get; set; }
    public PendingSwap? Pending { get; set; }
    public List<ParkedVersion> Parked { get; set; }

    /// <summary>The kept copy of <paramref name = "version"/>; of two builds of one version, the most recently parked.</summary>
    public ParkedVersion? FindParked(string? version)
    {
        return default !;
    }

    /// <summary>
    /// The kept copy of <paramref name = "version"/> that may be swapped in: as <see cref = "FindParked"/>, skipping copies a
    /// server sent (<see cref = "ParkedVersion.ServerSent"/>).
    /// </summary>
    public ParkedVersion? FindUsable(string? version)
    {
        return default !;
    }

    public ModVersionEntry Clone()
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the paths of the version store, under a BepInEx root.</summary>
internal sealed class ModVersionPaths
{
    public const string FolderName = "progenitor-versions";
    public const string ManifestName = "versions.json";
    public const string JournalName = "journal.json";
    public const string PartSuffix = ".part";
    public const string PlacementReload = "reload";
    public const string PlacementPending = "pending";
    public ModVersionPaths(string bepInExRoot)
    {
    }

    public string BepInExRoot { get; }
    public string Root => default !;
    public string Manifest => default !;
    public string Journal => default !;
    public string Reload => default !;
    public string Pending => default !;
    public string Plugins => default !;
    /// <summary>The game folder (the parent of BepInEx), where the install ledger's paths are rooted.</summary>
    public string GameRoot => default !;

    /// <summary>The stored file of a parked copy.</summary>
    public string StoredFile(string modId, ParkedVersion p)
    {
        return default !;
    }

    /// <summary>Relative to the BepInEx root, forward slashes.</summary>
    public string Relative(string absolute)
    {
        return default !;
    }

    public string Absolute(string relative)
    {
        return default !;
    }

    /// <summary>A mod id, version or file name used as one path segment: <c>[A-Za-z0-9._~+-]</c>, 1–96 characters, not dots only.</summary>
    public static bool IsSafeSegment(string? s)
    {
        return default !;
    }

    /// <summary>A file the store may write back into a loader folder: a safe segment ending <c>.dll</c>.</summary>
    public static bool IsSafeDllName(string? name)
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the store's bounds.</summary>
internal sealed class ModVersionLimits
{
    public static readonly ModVersionLimits Default;
    /// <summary>At most this many parked copies per mod (copies the player installed are kept beyond it).</summary>
    public int MaxPerMod { get; set; }
    /// <summary>At most this many bytes of parked copies in all (128 MiB).</summary>
    public long MaxTotalBytes { get; set; }
    /// <summary>The largest single copy the store accepts (64 MiB, the transfer's own ceiling is lower).</summary>
    public long MaxFileBytes { get; set; }
}

/// <summary>JOINFLOW4: <c>progenitor-versions/versions.json</c>, schema 1. Written temp-plus-move; a torn file reads as empty.</summary>
internal sealed class ModVersionManifest
{
    public const int Schema = 1;
    public List<ModVersionEntry> Mods { get; }

    public ModVersionEntry? Find(string? id)
    {
        return default !;
    }

    public ModVersionEntry GetOrAdd(string id)
    {
        return default !;
    }

    /// <summary>Drop entries with nothing parked, nothing active for a server and nothing queued.</summary>
    public void Compact()
    {
    }

    public long TotalBytes
    {
        get
        {
            return default !;
        }
    }

    public ModVersionManifest Clone()
    {
        return default !;
    }

    // ---- JSON ----------------------------------------------------------------------------------
    public static ModVersionManifest Read(string path, out string error)
    {
        error = default !;
        return default !;
    }

    public static ModVersionManifest Parse(string? json, out string error)
    {
        error = default !;
        return default !;
    }

    private static ModVersionEntry? ReadEntry(JsonElement item)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    public void Write(string path)
    {
    }

    internal static string SourceName(ModVersionSource s)
    {
        return default !;
    }

    internal static ModVersionSource SourceOf(string s)
    {
        return default !;
    }

    internal static string Stamp(DateTime utc)
    {
        return default !;
    }

    private static DateTime Time(JsonElement obj, string name)
    {
        return default !;
    }

    private static string Str(JsonElement obj, string name)
    {
        return default !;
    }
}

/// <summary>JOINFLOW4: the store's file primitives: hashing, atomic writes through <c>.part</c>, quiet deletes.</summary>
internal static class ModVersionFiles
{
    public static string Sha256Hex(byte[] bytes)
    {
        return default !;
    }

    public static string Short(string? sha)
    {
        return default !;
    }

    /// <summary>The sha256 of a file, or "" when it is absent, or null when it exists and cannot be read.</summary>
    public static string? ShaOf(string path)
    {
        return default !;
    }

    /// <summary>
    /// Write <paramref name = "bytes"/> to <paramref name = "path"/> through a unique <c>.part</c> name and a move, then
    /// stamp it now: a copy keeps its source's write time, and the reloader's one-second settle window must see a
    /// fresh file, never an old stamp that would let it load the same second the previous copy is still loaded.
    /// The read-back must hash to the bytes written, else the file is deleted and this throws.
    /// </summary>
    public static void WriteAtomic(string path, byte[] bytes, DateTime? stamp = null)
    {
    }

    public static bool TryDelete(string path)
    {
        return default !;
    }

    /// <summary>Delete the <c>.part</c> leftovers a crash left under the store.</summary>
    public static int SweepParts(string root)
    {
        return default !;
    }
}
