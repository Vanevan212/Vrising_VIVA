using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Progenitor.SelfUpdate;

namespace Progenitor.Install;
/// <summary>
/// Mod compatibility C4: a Progenitor build placed for one server under its <b>Exact version for all</b>
/// (docs/mod-compatibility.md, Exact applies to Progenitor itself). The server's Core is put in place for that server only,
/// never as the player's preferred version: automatic Progenitor updates wait while it is placed, and once the player has
/// joined with it and is back at the title screen, the copy that ran before is put back (the self-install record too).
/// Pure model; the file is <see cref = "SelfPlacedStore"/>.
/// </summary>
internal sealed class SelfPlacement
{
    public const int Schema = 1;
    /// <summary>The swap was requested (hot) or staged (restart) and has not loaded yet.</summary>
    public const string Placing = "placing";
    /// <summary>The placed build runs.</summary>
    public const string Placed = "placed";
    /// <summary>The previous copy is being put back.</summary>
    public const string Restoring = "restoring";
    /// <summary>A placement that was never used for a join is restored after this long.</summary>
    public const double MaxUnusedDays = 3;
    /// <summary>A restore whose swap did not run is tried this many times, then given up (the placed build stays).</summary>
    public const int MaxRestoreAttempts = 3;
    public string State { get; set; }
    /// <summary>The server it was placed for, as the join screens named it (display and log only).</summary>
    public string Server { get; set; }
    public string Version { get; set; }
    public string CoreSha { get; set; }
    /// <summary>The copy that ran before, kept in the version store (relative to the BepInEx root).</summary>
    public string PreviousVersion { get; set; }
    public string PreviousCoreSha { get; set; }
    public string PreviousBootstrapSha { get; set; }
    public string PreviousDir { get; set; }
    /// <summary>The self-install record before the placement (written back after the restore), or null when there was none.</summary>
    public SelfInstallRecord? PreviousRecord { get; set; }
    public DateTime PlacedUtc { get; set; }
    /// <summary>A join was accepted while the placed build ran.</summary>
    public bool Joined { get; set; }
    public string Note { get; set; }
    /// <summary>Restores tried that did not bring the player's own copy back.</summary>
    public int RestoreAttempts { get; set; }
    /// <summary>
    /// A build placed for another server that this placement replaced (empty when none): it comes back as the placement when
    /// this one never loads, so the player's own copy is still given back later.
    /// </summary>
    public string EarlierServer { get; set; }
    public string EarlierVersion { get; set; }
    public string EarlierCoreSha { get; set; }
    public bool EarlierJoined { get; set; }
    public DateTime EarlierPlacedUtc { get; set; }

    /// <summary>Remember <paramref name = "earlier"/> (a placement in state Placed) as the one this placement replaces.</summary>
    public void RememberEarlier(SelfPlacement earlier)
    {
    }

    /// <summary>The replaced placement as it was (Placed, the same build to give back), or null when there was none.</summary>
    public SelfPlacement? Earlier()
    {
        return default !;
    }

    /// <summary>Restore is due: the placed build was used for a join, or it was never used and is old.</summary>
    public bool RestoreDue(DateTime nowUtc)
    {
        return default !;
    }

    public static SelfPlacement? Parse(string? json)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>
/// C4: <c>BepInEx/config/progenitor-self-placed.json</c>, Core only (Bootstrap neither compiles nor reads it, so this needs
/// no Bootstrap change). An unreadable file reads as no placement; every call catches.
/// </summary>
internal static class SelfPlacedStore
{
    public const string FileName = "progenitor-self-placed.json";
    public static string PathOf(string bepInExRoot)
    {
        return default !;
    }

    public static SelfPlacement? Read(string bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// Review fix: the copy kept beside the placed build (<c>progenitor-versions/progenitor/&lt;version&gt;-&lt;sha8&gt;/placed.json</c>),
    /// so a damaged placement file can be recovered for the build that runs, and the player's own copy is still given back.
    /// </summary>
    public const string MarkerName = "placed.json";
    public static string MarkerOf(string bepInExRoot, SelfPlacement p)
    {
        return default !;
    }

    public static bool Write(string bepInExRoot, SelfPlacement placement, out string error)
    {
        error = default !;
        return default !;
    }

    public static void Delete(string bepInExRoot)
    {
    }

    /// <summary>
    /// Review fix: read the placement; a file that exists but does not parse is moved aside (<c>.bad-&lt;utc&gt;</c>) and
    /// <paramref name = "damaged"/> names where, so it is logged once and never read as "no placement" again.
    /// </summary>
    public static SelfPlacement? ReadChecked(string bepInExRoot, out string damaged)
    {
        damaged = default !;
        return default !;
    }

    /// <summary>
    /// Review fix: the placement whose placed build runs now (<paramref name = "runningCoreSha"/>), from the marker kept beside
    /// that build, or null when the running build was not placed for a server.
    /// </summary>
    public static SelfPlacement? Recover(string bepInExRoot, string runningCoreSha)
    {
        return default !;
    }
}
