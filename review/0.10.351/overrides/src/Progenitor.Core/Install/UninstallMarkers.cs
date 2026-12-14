using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Progenitor.Install;
/// <summary>
/// INSTALL2 item 4: the pending uninstall of an ordinary (non-hot) mod that is <em>loaded</em>.
///
/// <para>Deleting the file of a loaded plugin does not unload it — only a hot-loadable Progenitor mod
/// can be dropped in process — so the old Remove deleted the reload copy while the assembly stayed
/// live, and the row had to say "removed — still loaded until this process restarts". That left the
/// player with no way back, and a crash before the restart lost the mod for nothing. So the removal
/// is now a <em>request</em>: the file stays exactly where it is, a marker named
/// <c>&lt;file&gt;.uninstall</c> is written beside it, and the ledger row is flagged
/// <c>uninstallPending</c>. Nothing is deleted while the process runs.</para>
///
/// <para>Bootstrap honors the marker at the next start — <c>PendingInstalls.RemoveMarkedAtStart</c>,
/// which runs before the promote and therefore before the first reload scan — and deletes the DLL
/// and the marker together. Bootstrap cannot read this ledger (it cannot reference Core), so the
/// flagged row is dropped afterwards by <see cref = "ServerInstall.ReconcilePromoted"/>, which the menu
/// runs on every open: a flagged row whose file is gone is a removal that has been carried out.</para>
///
/// <para>The marker's name is deliberately <c>&lt;name&gt;.dll.uninstall</c>: both reloaders
/// enumerate the reload root with one flat <c>*.dll</c> pattern, and a name whose extension is
/// <c>.uninstall</c> is not matched by it, so no reloader has to learn about this file.
/// <c>The_reload_glob_ignores_an_uninstall_marker</c> pins that.</para>
/// </summary>
internal static class UninstallMarkers
{
    /// <summary>The suffix appended to the reload copy's own file name. Mirrored by <c>PendingInstalls.UninstallMarkerSuffix</c>.</summary>
    public const string MarkerSuffix = ".uninstall";
    /// <summary>The status of a marking call that found nothing of the package to mark.</summary>
    public const string NothingToMark = "nothing of that package is installed here";
    /// <summary>The status of a cancel that found no pending removal.</summary>
    public const string NothingPending = "no pending removal for that package";
    /// <summary>The marker that condemns <paramref name = "filePath"/>.</summary>
    public static string MarkerFor(string filePath)
    {
        return default !;
    }

    /// <summary>Is this a marker path?</summary>
    public static bool IsMarker(string? path)
    {
        return default !;
    }

    /// <summary>The file a marker condemns, or null when <paramref name = "markerPath"/> is not a marker.</summary>
    public static string? MarkedFile(string? markerPath)
    {
        return default !;
    }

    /// <summary>
    /// Every marker in one folder, flat — the same depth both reloaders scan, so this never names a
    /// file a reloader would not have loaded.
    /// </summary>
    public static IReadOnlyList<string> MarkersIn(string? folder)
    {
        return default !;
    }

    /// <summary>The marker's one line: when the removal was asked for, and which bytes it condemns.</summary>
    public static string MarkerText(string sha256, DateTime requestedUtc)
    {
        return default !;
    }

    /// <summary>Test seam for the marker timestamp; <see cref = "DateTime.UtcNow"/> in the game.</summary>
    internal static Func<DateTime>? ClockUtc { get; set; }

    private static DateTime Now()
    {
        return default !;
    }

    /// <summary>
    /// Ask for <paramref name = "source"/>'s installed files under this root to be removed at the next
    /// start: a marker beside each one, and the ledger row flagged. The files are not touched.
    /// Only <c>mod</c> rows are marked — a <c>pending</c> row is a file that never loaded, and
    /// canceling that install is a plain delete (<see cref = "ServerInstall.RemovePackage"/>).
    /// </summary>
    public static ServerInstallResult Mark(string? bepInExRoot, string? source)
    {
        return default !;
    }

    /// <summary>Reactivate: drop the markers and the flag, so the next start changes nothing.</summary>
    public static ServerInstallResult Cancel(string? bepInExRoot, string? source)
    {
        return default !;
    }

    /// <summary>
    /// Does this root hold a pending removal for <paramref name = "source"/>? The flag first — it is
    /// what the ledger records — and the marker on disk as well, so a ledger that could not be
    /// rewritten still reads as pending.
    /// </summary>
    public static bool IsPending(string? bepInExRoot, string? source)
    {
        return default !;
    }

    /// <summary>
    /// Every ledger <c>source</c> under this root with a pending removal — the flag, or a marker on
    /// disk beside the file the row names. One ledger read, so a pane can ask once per build instead
    /// of once per listing.
    /// </summary>
    public static IReadOnlyList<string> PendingSources(string? bepInExRoot)
    {
        return default !;
    }

    private static string? RootOf(string? bepInExRoot)
    {
        return default !;
    }

    private static ServerInstallResult Apply(string? bepInExRoot, string? source, bool mark)
    {
        return default !;
    }

    private static bool TryWriteMarker(string marker, string sha256, DateTime now)
    {
        return default !;
    }
}
