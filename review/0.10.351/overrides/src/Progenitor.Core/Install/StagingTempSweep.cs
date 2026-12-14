using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Progenitor.Install;
/// <summary>
/// INSTALLSIDES2 item 7: removes abandoned package downloads from the staging <c>tmp</c> folder
/// (<c>BepInEx/progenitor-staging/index/tmp/*.part</c>).
///
/// <para>Every download lands there as <c>&lt;name&gt;.zip.&lt;guid&gt;.part</c>. A failed fetch deletes its
/// own file, but a finished one stays as the zip the catalog inspects and installs from, and it is
/// only remembered in that catalog's memory. A game restart or a Core hot swap drops the memory, so
/// the file is orphaned; live (2026-10-03) the client held about 64 MB of them, 43 for HotDemo
/// alone.</para>
///
/// <para>Only <c>*.part</c> files directly in the folder are touched. A file is removed when it is
/// older than <see cref = "DefaultMaxAge"/> by its last write (a running download writes as it goes, so
/// its file is never old) and the running catalog does not hold it (<c>keep</c>: the zips this
/// generation downloaded and may still install from).</para>
/// </summary>
internal static class StagingTempSweep
{
    /// <summary>How old an unheld <c>.part</c> must be before it counts as abandoned.</summary>
    public static readonly TimeSpan DefaultMaxAge;
    public const string PartPattern = "*.part";
    internal sealed class Result
    {
        public List<string> Removed { get; }
        public long RemovedBytes { get; set; }
        public int Kept { get; set; }
        public int Failed { get; set; }

        /// <summary>One log line: counts, size and the removed file names (capped).</summary>
        public string Describe(string folder)
        {
            return default !;
        }
    }

    public static string FormatBytes(long bytes)
    {
        return default !;
    }

    /// <summary>
    /// Remove abandoned <c>.part</c> files from <paramref name = "tempDir"/>. A missing folder is an empty
    /// result. Never throws.
    /// </summary>
    public static Result Sweep(string? tempDir, DateTime nowUtc, TimeSpan maxAge, IEnumerable<string>? keep = null)
    {
        return default !;
    }
}
