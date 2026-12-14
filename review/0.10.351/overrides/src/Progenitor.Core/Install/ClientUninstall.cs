using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Progenitor.Persistence;

namespace Progenitor.Install;
/// <summary>
/// MODS2: one uninstall request, as it sits on disk in
/// <c>BepInEx/progenitor-uninstall.json</c>. <see cref = "Files"/> are relative to the BepInEx
/// root with forward slashes.
/// </summary>
internal sealed class ClientUninstallRequest
{
    public ClientUninstallRequest(DateTime requestedUtc, IReadOnlyList<string> files)
    {
    }

    public int Schema => default !;
    public DateTime RequestedUtc { get; }
    public IReadOnlyList<string> Files { get; }
}

/// <summary>
/// MODS2, the client half of <c>Uninstall Progenitor from this client</c>. This type only ever
/// writes, reads or deletes the marker file: nothing is removed while the game runs, because the
/// files being removed are the ones this process has loaded. Bootstrap honors the marker at the
/// next start, before Core loads (its mirror is <c>Progenitor.Bootstrap.UninstallAtStart</c> —
/// Bootstrap and Core cannot reference each other, the same reason <c>ReloaderHost</c> mirrors
/// <c>PluginReloader</c>; the schema and the two file names must stay in step).
///
/// <para>Every path in the marker is relative to the BepInEx root and is checked, on write and
/// again on read, against <see cref = "IsAllowedRelativePath"/>: nothing absolute, nothing that
/// walks up, and never <c>core/</c>. A marker that carries one bad path is refused whole rather
/// than partly applied.</para>
/// </summary>
internal static class ClientUninstall
{
    public const int CurrentSchema = 1;
    /// <summary>The request Bootstrap reads at start. Lives directly under the BepInEx root.</summary>
    public const string FileName = "progenitor-uninstall.json";
    /// <summary>
    /// Written by Bootstrap once it has honored a request. It is the evidence that the removal
    /// ran even though Bootstrap's own DLL can only be deleted at the next reboot.
    /// </summary>
    public const string DoneFileName = "progenitor-uninstall.done";
    /// <summary>BepInEx's own folder. Never written and never deleted by Progenitor.</summary>
    public const string LoaderCoreFolder = "core";
    /// <summary>Folders under the BepInEx root that belong to Progenitor alone.</summary>
    public static readonly IReadOnlyList<string> OwnedFolders;
    /// <summary>Files under <c>BepInEx/plugins/</c> that are Progenitor's own plugins.</summary>
    public static readonly IReadOnlyList<string> OwnedPluginFileNames;
    /// <summary>
    /// Progenitor's files under <c>BepInEx/patchers/</c>: the preloader, and the package archive a mod-manager install
    /// carries Core's folder in (the preloader's <c>PackagePayload.FileName</c>). Left behind, the archive would put Core
    /// back at the next start.
    /// </summary>
    public static readonly IReadOnlyList<string> OwnedPatcherFileNames;
    /// <summary>BepInEx's patcher folder, beside <see cref = "InstalledState.PluginsFolder"/>.</summary>
    public const string PatchersFolder = "patchers";
    public const string PromptHeading = "Remove Progenitor from this client?";
    public const string PromptPrefix = "At the next start of V Rising, Progenitor removes itself, every mod it installed";
    public const string PromptSuffix = "its ledger and caches. Mods installed by other tools and BepInEx stay. The game starts without Progenitor.";
    internal static Func<DateTime>? ClockUtc { get; set; }

    /// <summary>The prompt body: the count, the paths, and what is kept.</summary>
    public static string PromptText(IReadOnlyList<string>? files)
    {
        return default !;
    }

    /// <summary>
    /// Everything this client would remove: the ledgered mod / pending / reload files, Core,
    /// Bootstrap, the dev bridge and samples, the caches, the install ledger and the marker
    /// itself. Only paths that exist now are listed, so the prompt names real files; the marker
    /// is always last because it is written after the plan is made.
    /// </summary>
    public static IReadOnlyList<string> Plan(string? bepInExRoot, IReadOnlyList<InstalledLedgerRow>? ledger = null)
    {
        return default !;
    }

    /// <summary>The marker on disk, or null when absent, torn, a foreign schema, or unsafe.</summary>
    public static ClientUninstallRequest? TryRead(string? bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// Write the request. Refuses (and writes nothing) when the plan is empty or names a path
    /// outside the BepInEx root.
    /// </summary>
    public static bool TryWrite(string? bepInExRoot, IReadOnlyList<string> files)
    {
        return default !;
    }

    /// <summary>Cancel: the request file is the whole state, so deleting it is the cancel.</summary>
    public static bool Cancel(string? bepInExRoot)
    {
        return default !;
    }

    public static string PathFor(string? bepInExRoot)
    {
        return default !;
    }

    public static string ToJson(ClientUninstallRequest request)
    {
        return default !;
    }

    /// <summary>
    /// A path the marker may carry: relative, no drive, no rooted segment, no <c>..</c>, and never
    /// BepInEx's own <c>core/</c>. Mirrored in Bootstrap; both sides check it.
    /// </summary>
    public static bool IsAllowedRelativePath(string? relative)
    {
        return default !;
    }

    public static string Normalize(string? relative)
    {
        return default !;
    }

    private static bool Exists(string root, string relative)
    {
        return default !;
    }

    /// <summary>The direct subfolders of <paramref name = "folder"/>, as root-relative paths; links are skipped.</summary>
    private static IEnumerable<string> Subfolders(string root, string folder)
    {
        return default !;
    }

    private static IEnumerable<string> EnumerateFolder(string root, string folder)
    {
        return default !;
    }

    private static string? TryRelative(string root, string absolute)
    {
        return default !;
    }
}
