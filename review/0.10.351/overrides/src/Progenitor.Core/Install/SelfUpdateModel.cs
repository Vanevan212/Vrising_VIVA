using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;
using Progenitor.SelfUpdate;

namespace Progenitor.Install;
/// <summary>
/// AUTOUPDATE5: the settings of Progenitor's own update. <c>[AutoUpdate] Progenitor</c> is Automatic on a client and
/// Notify on a server (chosen 2026-10-09, pending the user's confirmation). <c>[AutoUpdate] SelfUpdateDevOverride</c> is
/// a cfg-only developer key for the live test: it lets a development build or a process with the Dev bridge update
/// itself. Off by default; never set on a player's install.
/// </summary>
internal static class SelfUpdateSettings
{
    public const string Section = UpdateSettings.Section;
    public const string ProgenitorKey = "Progenitor";
    public const string DevOverrideKey = "SelfUpdateDevOverride";
    public const string ClientDefault = "Automatic";
    public const string ServerDefault = "Notify";
    public const string Help = "Automatic installs a new Progenitor release at the title screen (a new Bootstrap takes effect at the next start); " + "Notify only shows it; Off hides it. A Progenitor a mod manager installed, a development build and a release that " + "changes a protocol only notify. Progenitor's versions are dates, so Major versions does not apply to it.";
    public const string ServerHelp = "Automatic, Notify or Off. Automatic swaps a new Progenitor Core while no player is online; a new Bootstrap applies at " + "the next restart. A Progenitor a mod manager installed, a development build and a release that changes a protocol " + "only notify. Progenitor's versions are dates, so Major versions does not apply to it.";
    public const string DevOverrideHelp = "Developer testing only. Lets a development build, or a process with the Dev bridge loaded, update Progenitor itself " + "(normally they only report). Off by default.";
    public static string DefaultFor(bool server)
    {
        return default !;
    }

    /// <summary>This process's default (a server binds Notify even when the Preferences bindings are made there).</summary>
    public static string DefaultHere => default !;
}

/// <summary>AUTOUPDATE5: one version of Progenitor's own package in the index.</summary>
internal sealed class SelfRelease
{
    public string Package { get; set; }
    public string Version { get; set; }
    public string DownloadUrl { get; set; }
    public long Size { get; set; }
    public bool Active { get; set; }
    public bool Deprecated { get; set; }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE5: Progenitor's own versions from the Thunderstore v1 index body this process already read (the cached
/// <c>progenitor-cache</c> copy). No request of its own. Only the packages <see cref = "LoaderPackages.IsProgenitorPackage"/>
/// names count.
/// </summary>
internal static class SelfIndex
{
    public static List<SelfRelease> Parse(string? json)
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: how this Progenitor was installed, as far as updating itself is concerned.</summary>
internal enum SelfInstallKind
{
    /// <summary>Its files match the self-install record (or a ledger <c>framework</c> row): it may update itself.</summary>
    Managed,
    /// <summary>No record: installed by hand. Notify; the Install tab's <b>Update</b> installs a release and records it.</summary>
    Hand,
    /// <summary>A mod manager installed it. Notify only: update it where it was installed.</summary>
    ModManager,
    /// <summary>A record exists but the files changed since (another copy was put in place). Notify only.</summary>
    Changed,
    /// <summary>A development build (a sub-release version) or a process with the Dev bridge: reports only.</summary>
    Development,
}

/// <summary>AUTOUPDATE5: what detection reads (all game-free values).</summary>
internal sealed class SelfFacts
{
    public bool IsServer { get; set; }
    public string CoreVersion { get; set; }
    public string BootstrapVersion { get; set; }
    public string CoreSha { get; set; }
    public string BootstrapSha { get; set; }
    public SelfInstallRecord? Record { get; set; }
    /// <summary>A ledger <c>framework</c> row names these exact Bootstrap and Core files (a server folder this client installed).</summary>
    public bool LedgerFramework { get; set; }
    public bool ModManager { get; set; }
    public bool DevBridge { get; set; }
    public bool DevOverride { get; set; }
    public UpdateMode Mode { get; set; }
    public SelfState State { get; set; }
    /// <summary>
    /// Releases whose images were read and change a protocol (version → what changed): this session's, and the held notes
    /// of earlier sessions that still apply (<see cref = "SelfHeldFile"/>). Filled by <see cref = "SelfUpdates"/>; detection
    /// marks such a release notify only.
    /// </summary>
    public IReadOnlyDictionary<string, string>? ProtocolChanges { get; set; }
}

/// <summary>AUTOUPDATE5: the detection result.</summary>
internal sealed class SelfOffer
{
    public static readonly SelfOffer None;
    public SelfInstallKind Kind { get; set; }
    /// <summary>The version running now, as updates compare it (the record's release, else the newer component version).</summary>
    public string Installed { get; set; }
    /// <summary>The release offered, or null.</summary>
    public SelfRelease? Release { get; set; }
    /// <summary>
    /// The release changes a compatibility protocol (Bootstrap/Core or handshake), learned from its downloaded images: a
    /// breaking update, notify only (decided 2026-10-09). Empty when it does not, or before its images were read.
    /// Progenitor's versions are dates (<c>year.month.build</c>), so the version number never marks a release as breaking.
    /// </summary>
    public string ProtocolChange { get; set; }
    public bool Breaking => default !;
    /// <summary>The newest version is in the failed list (nothing newer exists): shown, never applied automatically.</summary>
    public string FailedBefore { get; set; }
    /// <summary>Applied without asking in the next apply window.</summary>
    public bool Auto { get; set; }
    /// <summary>Why it is not automatic (empty when it is).</summary>
    public string NotAutoReason { get; set; }
    /// <summary>A click may install it (managed or a hand install, not a development build, nothing holding it).</summary>
    public bool Clickable { get; set; }
    /// <summary>
    /// Why neither a click nor a pass may install it now although it is offered (C4: a build placed for a server,
    /// <see cref = "SelfDetection.Hold"/>), or empty.
    /// </summary>
    public string Held { get; set; }
    public bool Available => default !;
    /// <summary>The Install tab's line: <c>Progenitor 2026.10.12 → 2026.10.14</c>.</summary>
    public string Line => default !;

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE5: which Progenitor release is offered, and whether it applies itself (pure). The decisions of 2026-10-09:
/// a client applies automatically by default, a server notifies; a development build or a process with the Dev bridge
/// never updates itself, only reports; a copy a mod manager installed (no self-install record) only notifies. Progenitor's
/// version is a date (<c>year.month.build</c>): the year and month carry no meaning for updates (decided
/// 2026-10-09). A release is breaking only when it changes a protocol, which is known once its images were read
/// (<see cref = "SelfFacts.ProtocolChanges"/>, <see cref = "SelfProtocols"/>); such a release only notifies.
/// </summary>
internal static class SelfDetection
{
    public const string WhyNotify = "Update Progenitor is set to Notify";
    public const string WhyDev = "this is a development build of Progenitor; it never updates itself";
    public const string WhyBridge = "the Dev bridge is loaded; a test process never updates itself";
    public const string WhyModManager = "a mod manager installed Progenitor here; update it where you installed it";
    public const string WhyHand = "Progenitor was installed by hand; Update installs the release and records it";
    public const string WhyChanged = "Progenitor's files changed since Progenitor installed them";
    public const string WhyProtocol = "it changes a protocol; it is never applied without a click";
    /// <summary>A version with a sub-release number (<c>2026.10.12.3</c>): a development build (docs/versioning.md).</summary>
    public static bool IsSubRelease(string? version)
    {
        return default !;
    }

    /// <summary>The release part of a version (<c>2026.10.12.3</c> → <c>2026.10.12</c>).</summary>
    public static string ReleaseOf(string? version)
    {
        return default !;
    }

    public static SelfInstallKind KindOf(SelfFacts f)
    {
        return default !;
    }

    /// <summary>The release of the update in progress runs (its trial, before the record is written): it is what is installed.</summary>
    public static bool RunsJournalRelease(SelfFacts f)
    {
        return default !;
    }

    /// <summary>The installed version updates compare with.</summary>
    public static string InstalledOf(SelfFacts f, SelfInstallKind kind)
    {
        return default !;
    }

    /// <summary>
    /// The offer while something holds Progenitor's own update (<paramref name = "hold"/>, C4: a build placed for a server):
    /// neither automatic nor clickable, with the hold as the reason, so the readback matches the refused click (live
    /// 2026-10-10: <c>clickable</c> read true while the click answered <c>held: …</c>). The offer itself is unchanged when
    /// nothing holds it.
    /// </summary>
    public static SelfOffer Hold(SelfOffer offer, string? hold)
    {
        return default !;
    }

    public static SelfOffer Detect(SelfFacts facts, IReadOnlyList<SelfRelease> releases)
    {
        return default !;
    }
}

/// <summary>
/// The compatibility protocols a Progenitor release is judged by (decided 2026-10-09): the Bootstrap/Core protocol
/// (<c>CoreLayout.ProtocolVersion</c> / <c>BootstrapLink.ProtocolVersion</c>) and the handshake protocol
/// (<c>Networking.Handshake.ProtocolVersion</c>). A release that changes either is breaking; one that keeps both is a
/// normal update whatever its date version says (pure).
/// </summary>
internal static class SelfProtocols
{
    /// <summary>
    /// What <paramref name = "image"/> changes against the running protocols, or empty when nothing does. An image without
    /// a readable handshake protocol (0) cannot be shown to keep it, so it counts as a change.
    /// </summary>
    public static string ChangeOf(SelfImage image, int runningBootstrapProtocol, int runningHandshakeProtocol)
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: a downloaded Progenitor release, read from its package zip (nothing loaded or run).</summary>
internal sealed class SelfImage
{
    public byte[] Core { get; set; }
    public byte[] Bootstrap { get; set; }
    public Dictionary<string, byte[]> Tables { get; }
    public string CoreSha { get; set; }
    public string BootstrapSha { get; set; }
    /// <summary>The sha256 of the downloaded package zip (set by the downloader's caller; empty when unknown).</summary>
    public string PackageSha { get; set; }
    public int CoreProtocol { get; set; }
    public int BootstrapProtocol { get; set; }
    /// <summary>The Core image's <c>Progenitor.Networking.Handshake.ProtocolVersion</c>, or 0 when it has none.</summary>
    public int HandshakeProtocol { get; set; }
    public string CoreVersion { get; set; }
    public string BootstrapVersion { get; set; }
    /// <summary>The package's own version (<c>manifest.json</c>), or empty.</summary>
    public string PackageVersion { get; set; }
    public string Changelog { get; set; }
    public string Error { get; set; }
    public bool Ok => default !;
}

/// <summary>
/// AUTOUPDATE5: reads a Progenitor package zip: <c>BepInEx/plugins/Progenitor.Bootstrap.dll</c>,
/// <c>BepInEx/progenitor-core/Progenitor.dll</c> and its <c>addresslib/*.json</c>, either as files (the manual zip) or inside
/// <c>BepInEx/patchers/progenitor-files.zip</c> (the Thunderstore package). The Core/Bootstrap protocol and the
/// versions are read from each image's metadata (<c>Progenitor.BootstrapLink.ProtocolVersion</c>,
/// <c>Progenitor.Bootstrap.CoreLayout.ProtocolVersion</c>), and Core's handshake protocol
/// (<c>Progenitor.Networking.Handshake.ProtocolVersion</c>); nothing is loaded.
/// </summary>
internal static class SelfImageReader
{
    public const long MaxEntryBytes = 64L * 1024 * 1024;
    public const string CoreProtocolType = "Progenitor.BootstrapLink";
    public const string BootstrapProtocolType = "Progenitor.Bootstrap.CoreLayout";
    public const string HandshakeProtocolType = "Progenitor.Networking.Handshake";
    public const string ProtocolField = "ProtocolVersion";
    public static SelfImage Read(byte[] zip)
    {
        return default !;
    }

    /// <summary>
    /// Mod compatibility C4: a kept release (<see cref = "SelfStore"/>) read back as an image: its <c>Progenitor.dll</c>, its
    /// Bootstrap when one was kept, and its address tables. Nothing is loaded; the protocols are read from metadata.
    /// </summary>
    public static SelfImage ReadKept(string dir)
    {
        return default !;
    }

    /// <summary>The package archive the Thunderstore zip carries under <c>BepInEx/patchers/</c> (the preloader's <c>PackagePayload.FileName</c>).</summary>
    public const string PayloadFile = "progenitor-files.zip";
    /// <summary>Bootstrap, Core or an address table, by its path in the package (or in its archive).</summary>
    private static void Take(SelfImage image, string path, ZipArchiveEntry entry)
    {
    }

    private static byte[] ReadAll(ZipArchiveEntry entry)
    {
        return default !;
    }

    /// <summary>The assembly's simple name must be <paramref name = "name"/>; reads the protocol constant and the version.</summary>
    internal static bool TryReadAssembly(byte[] bytes, string name, string protocolType, out int protocol, out string version, out string error)
    {
        protocol = default !;
        version = default !;
        error = default !;
        return default !;
    }

    /// <summary>Reads <c>&lt;protocolType&gt;.ProtocolVersion</c> (an int constant) from an image; false when it has none.</summary>
    internal static bool TryReadConstant(byte[] bytes, string protocolType, out int protocol)
    {
        protocol = default !;
        return default !;
    }

    private static bool FindProtocol(MetadataReader md, string protocolType, out int protocol)
    {
        protocol = default !;
        return default !;
    }

    /// <summary><c>2026.10.12.0</c> → <c>2026.10.12</c>; a sub-release keeps its fourth part.</summary>
    internal static string FormatVersion(Version v)
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: how a release is applied.</summary>
internal enum SelfRouteKind
{
    /// <summary>Same bytes as the running copy: nothing to apply (the record is brought up to date).</summary>
    Current,
    /// <summary>Only Core changed and its protocol matches the running Bootstrap: Core is swapped in place.</summary>
    Hot,
    /// <summary>Bootstrap changed: staged as <c>.next</c>, the release starts at the next launch.</summary>
    Restart,
    Refused,
}

/// <summary>AUTOUPDATE5: the route of a release against the running copy (pure).</summary>
internal static class SelfRoute
{
    public static (SelfRouteKind Kind, string Why) Decide(SelfImage image, string runningCoreSha, string runningBootstrapSha, int runningProtocol)
    {
        return default !;
    }

    /// <summary>
    /// Mod compatibility C4: the route of a build placed for a server (or the player's own copy put back after it). Only Core
    /// is compared with the server, so a Core whose protocol the running Bootstrap accepts is swapped in place and the running
    /// Bootstrap stays, whatever the release's own Bootstrap is. Another protocol needs the image's own Bootstrap: staged, it
    /// starts at the next launch (the restart route).
    /// </summary>
    public static (SelfRouteKind Kind, string Why) Placement(SelfImage image, string runningCoreSha, int runningProtocol)
    {
        return default !;
    }

    private static bool Same(string a, string b)
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE5 (mod-compatibility decision 7): the version store for Progenitor itself,
/// <c>progenitor-versions/progenitor/&lt;version&gt;-&lt;sha8&gt;/</c>. Every update keeps the release it installs and the copy
/// that ran before it, so an Exact server's Core can be found without a download (selection only: the swap for a server
/// is M7). Bounded at <see cref = "MaxKept"/> releases; the journal's two are never pruned.
/// </summary>
internal static class SelfStore
{
    public const int MaxKept = 4;
    /// <summary>Keep a release (idempotent by folder). Returns the folder relative to the BepInEx root, or empty with an error.</summary>
    public static string Keep(string root, SelfKept info, byte[] core, byte[] bootstrap, IReadOnlyDictionary<string, byte[]>? tables, out string error)
    {
        error = default !;
        return default !;
    }

    /// <summary>Keep the address tables of a live folder (the running copy's) with a kept release.</summary>
    public static Dictionary<string, byte[]> LiveTables(string root)
    {
        return default !;
    }

    public static List<SelfKept> List(string root)
    {
        return default !;
    }

    /// <summary>
    /// The kept release an Exact server's Core matches: its sha256 when given (a release has one sha), else the newest kept
    /// copy of that version. Null when none is kept (the server's release is then downloaded, M7).
    /// </summary>
    public static SelfKept? Select(IReadOnlyList<SelfKept> kept, string version, string? coreSha)
    {
        return default !;
    }

    /// <summary>The folders to delete so at most <see cref = "MaxKept"/> stay; <paramref name = "protect"/> are never chosen.</summary>
    public static List<string> PrunePlan(IReadOnlyList<SelfKept> kept, ICollection<string> protect)
    {
        return default !;
    }

    public static int Prune(string root, ICollection<string> protect)
    {
        return default !;
    }
}
