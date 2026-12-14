using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Progenitor.Networking;
using Progenitor.Plugins;

namespace Progenitor.Install;
/// <summary>AUTOUPDATE1 (M6.1): <c>[AutoUpdate] Mods</c>. AUTOUPDATE2: Automatic applies updates in the apply window.</summary>
internal enum UpdateMode
{
    Automatic = 0,
    Notify = 1,
    Off = 2,
}

/// <summary>AUTOUPDATE1: the setting's words and defaults (decisions of 2026-10-09).</summary>
internal static class UpdateSettings
{
    public const string Section = "AutoUpdate";
    public const string ModsKey = "Mods";
    public const string PromptKey = "PromptBeforeJoin";
    public const string MajorKey = "MajorVersions";
    /// <summary>Major versions only notify by default (decision 1).</summary>
    public const string DefaultMajor = "Notify";
    public static readonly string[] MajorWords;
    /// <summary><c>[AutoUpdate] MajorVersions</c>: true for Automatic; anything else (Notify, empty, unknown) is Notify.</summary>
    public static bool MajorAutomatic(string? text)
    {
        return default !;
    }

    /// <summary>A per-mod mode word, or null for "use the global choice" (empty or unknown).</summary>
    public static UpdateMode? ParsePerMod(string? text)
    {
        return default !;
    }

    /// <summary>Clients: Automatic for mods (decision 1).</summary>
    public const string DefaultMode = "Automatic";
    /// <summary>The pre-join prompt is on by default (decision 2).</summary>
    public const bool DefaultPrompt = true;
    public static readonly string[] ModeWords;
    public static UpdateMode Parse(string? text)
    {
        return default !;
    }

    public static string Word(UpdateMode mode)
    {
        return default !;
    }

    /// <summary>What a mode does (the Preferences row's help and the bridge's <c>modeEffect</c>).</summary>
    public static string Effect(UpdateMode mode)
    {
        return default !;
    }
}

/// <summary>One package Progenitor installed on this client (a ledger row set), as update detection reads it.</summary>
internal sealed class ManagedPackage
{
    /// <summary>The listing key (<c>Owner-Name</c>) from the ledger's <c>package:&lt;key&gt;@&lt;version&gt;</c>.</summary>
    public string Key { get; set; }
    public string Version { get; set; }
    /// <summary>The first plugin GUID a ledger row names, or empty.</summary>
    public string PluginId => default !;
    /// <summary>Every plugin GUID the package's ledger rows name (a package can carry more than one plugin).</summary>
    public List<string> PluginIds { get; }
    /// <summary>A ledgered file is gone or its bytes changed after Progenitor wrote it: not managed (design, Terms).</summary>
    public bool Changed { get; set; }
    /// <summary>Waiting for the next start (every row is <c>pending</c>).</summary>
    public bool Pending { get; set; }
}

/// <summary>One listing of the index Progenitor already read, reduced to what detection needs.</summary>
internal sealed class IndexListing
{
    public string Key { get; set; }
    /// <summary>The name shown to the player (the package name with underscores as spaces).</summary>
    public string Name { get; set; }
    /// <summary>The newest active version the index lists.</summary>
    public string Latest { get; set; }
    public bool Deprecated { get; set; }
    public bool Nsfw { get; set; }
    /// <summary>From <c>[Install] LocalIndexPath</c> (decision 10).</summary>
    public bool Local { get; set; }
    /// <summary>The newest version's dependency strings (<c>Owner-Name-1.2.3</c>).</summary>
    public IReadOnlyList<string> Dependencies { get; set; }
}

/// <summary>One mod with a newer version in the index.</summary>
internal sealed class UpdateItem
{
    public string Package { get; set; }
    public string Name { get; set; }
    public string Installed { get; set; }
    public string Latest { get; set; }
    /// <summary>The newest version's major number is higher than the installed one's.</summary>
    public bool Major { get; set; }
    /// <summary>Kept at this version (<b>Keep this version</b>), or empty.</summary>
    public string PinnedAt { get; set; }
    public bool Pinned => default !;
    /// <summary>Packages the newest version needs that are not installed: the update asks first (decision 3).</summary>
    public IReadOnlyList<string> NewDependencies { get; set; }
    public string PluginId => default !;
    /// <summary>Every plugin GUID of the package: a server requirement on any of them caps the update.</summary>
    public IReadOnlyList<string> PluginIds { get; set; }
    public bool Local { get; set; }
    /// <summary>The installed copy waits for the next start.</summary>
    public bool Pending { get; set; }
    /// <summary>AUTOUPDATE2: Automatic mode applies this update in the apply window (<see cref = "UpdatePolicy"/>).</summary>
    public bool Auto { get; set; }
    /// <summary>AUTOUPDATE2: why it is not applied automatically, or empty.</summary>
    public string NotAutoReason { get; set; }
    /// <summary>AUTOUPDATE2: the per-mod mode word (<c>Automatic</c>, <c>Notify</c>), or empty for the global choice.</summary>
    public string PerMod { get; set; }
    /// <summary>AUTOUPDATE2: <see cref = "Latest"/> is in the failed list (its reason), or empty.</summary>
    public string FailedBefore { get; set; }

    /// <summary>The list row's text: <c>ChatSkin 1.2.0 → 1.3.0 · major</c>.</summary>
    public string Line
    {
        get
        {
            return default !;
        }
    }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>A managed package detection looked at and did not list, with why.</summary>
internal sealed class UpdateSkip
{
    public UpdateSkip(string package, string reason)
    {
    }

    public string Package { get; }
    public string Reason { get; }
}

/// <summary>The result of one detection pass.</summary>
internal sealed class UpdateReport
{
    public static readonly UpdateReport Empty;
    public UpdateReport(IReadOnlyList<UpdateItem> items, IReadOnlyList<UpdateSkip> skipped, int managed, DateTime computedUtc, string indexStamp)
    {
    }

    /// <summary>Every mod with a newer version, pinned ones included (they sort last).</summary>
    public IReadOnlyList<UpdateItem> Items { get; }
    public IReadOnlyList<UpdateSkip> Skipped { get; }
    /// <summary>How many managed packages detection read.</summary>
    public int Managed { get; }
    public DateTime ComputedUtc { get; }
    public string IndexStamp { get; }

    /// <summary>The badge's N: updates that are not pinned and whose version did not fail to load before (AUTOUPDATE2).</summary>
    public int Count
    {
        get
        {
            return default !;
        }
    }

    public bool HasRun => default !;

    public UpdateItem? Find(string package)
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE1 review item 7: the version order updates use. Numeric parts compare as numbers with missing parts as
/// zero (<c>1.2</c> equals <c>1.2.0</c>), a leading <c>v</c> and build metadata (<c>+…</c>) are ignored, and on equal
/// numbers a release is newer than a prerelease (<c>1.2.0</c> updates <c>1.2.0-beta</c>, never the reverse); two
/// prereleases compare by their tag. A part that is not a number compares as text.
/// </summary>
internal static class UpdateVersions
{
    public static bool IsNewer(string? candidate, string? installed)
    {
        return default !;
    }

    public static int Compare(string? a, string? b)
    {
        return default !;
    }

    private static void Split(string? version, out string[] numbers, out string prerelease)
    {
        numbers = default !;
        prerelease = default !;
    }
}

/// <summary>
/// AUTOUPDATE1: which managed mods have an update, from the index Progenitor already read and the install ledger. Pure:
/// no file, network or game access (the caller reads both off the main thread).
/// </summary>
internal static class UpdateDetection
{
    public const string SkipChanged = "its files changed or are gone since Progenitor wrote them";
    public const string SkipNotListed = "not in the index";
    public const string SkipDeprecated = "the listing is deprecated";
    public const string SkipNsfw = "the listing is marked NSFW and Show mods with NSFW content is off";
    public const string SkipLoader = "the loader or Progenitor itself (Progenitor's own update is listed on its own)";
    public const string SkipOff = "updates are off for this mod";
    /// <summary>
    /// AUTOUPDATE2: detection with the per-mod modes, the failed list and the automatic policy. A mod whose own mode is
    /// Off is skipped (no notice, no download); every listed item carries <see cref = "UpdateItem.Auto"/>.
    /// </summary>
    public static UpdateReport Detect(IReadOnlyList<ManagedPackage> managed, IReadOnlyDictionary<string, IndexListing> index, UpdatePins? file, UpdateMode global, bool majorsAutomatic, Func<string, bool>? dependencyPresent, bool showNsfw, DateTime nowUtc, string indexStamp = "")
    {
        return default !;
    }

    public static UpdateReport Detect(IReadOnlyList<ManagedPackage> managed, IReadOnlyDictionary<string, IndexListing> index, IReadOnlyDictionary<string, string>? pins, Func<string, bool>? dependencyPresent, bool showNsfw, DateTime nowUtc, string indexStamp = "")
    {
        return default !;
    }

    /// <summary>The first number of <paramref name = "latest"/> is higher than that of <paramref name = "installed"/>.</summary>
    public static bool IsMajor(string? installed, string? latest)
    {
        return default !;
    }

    private static bool TryMajor(string? version, out int major)
    {
        major = default !;
        return default !;
    }

    /// <summary><c>Owner-Name-1.2.3</c> → <c>Owner-Name</c>; empty when it does not have that shape.</summary>
    public static string DependencyKey(string? dependency)
    {
        return default !;
    }

    private static IReadOnlyList<string> MissingDependencies(IReadOnlyList<string>? deps, Func<string, bool>? present, string self)
    {
        return default !;
    }
}

/// <summary>What a server required at its last handshake (one mod), remembered for the pre-join prompt.</summary>
internal sealed class ServerRequirement
{
    public string ModId { get; set; }
    public string Version { get; set; }
    public NetworkVersionRule Rule { get; set; }
    /// <summary>
    /// Mod compatibility C3: the server build's effective peer range for this mod, from its signed (extended) catalog;
    /// empty when not known (an older server, or no catalog seen yet).
    /// </summary>
    public string Peers { get; set; }
    /// <summary>
    /// C3: how the server judges this mod when not by ranges (<c>exact</c>, <c>minor</c>, <c>at-least</c>, <c>any</c>),
    /// from its catalog; empty when not known or under declared ranges.
    /// </summary>
    public string Match { get; set; }
    /// <summary>
    /// C3: the server-wide Version matching its request bits announced (<c>exact</c>, <c>minor</c>), or empty for declared
    /// ranges and older servers.
    /// </summary>
    public string Matching { get; set; }

    public ServerRequirement Copy()
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE1: the handshake rows that cap an update (a client-only row is never compared).</summary>
internal static class ServerRequirements
{
    public static List<ServerRequirement> Of(IEnumerable<Handshake.ModRecord>? rows)
    {
        return default !;
    }

    /// <summary>
    /// C3: the rows with the server's Version matching from its request bits (<see cref = "VersionMatchJudge.ModeOf"/>):
    /// under Exact or Same minor for all the rule bytes are the server's rewritten strict rules.
    /// </summary>
    public static List<ServerRequirement> Of(IEnumerable<Handshake.ModRecord>? rows, VersionMatchingMode mode)
    {
        return default !;
    }

    /// <summary><c>exact</c>, <c>minor</c>, or empty for declared ranges.</summary>
    public static string MatchingWord(VersionMatchingMode mode)
    {
        return default !;
    }

    /// <summary>
    /// C3: a signed catalog's per-mod facts (<see cref = "ManifestMod.Peers"/>, <see cref = "ManifestMod.Match"/>) as
    /// requirement rows to merge (<see cref = "Merge"/>). Rows without either are left out.
    /// </summary>
    public static List<ServerRequirement> FromCatalog(IEnumerable<ManifestMod>? mods)
    {
        return default !;
    }

    /// <summary>
    /// C3: copy each catalog row's <see cref = "ServerRequirement.Peers"/> and <see cref = "ServerRequirement.Match"/> onto
    /// the requirement of the same mod at the same version. Returns how many rows changed.
    /// </summary>
    public static int Merge(IList<ServerRequirement>? into, IEnumerable<ServerRequirement>? catalog)
    {
        return default !;
    }

    /// <summary>
    /// C3: a signed catalog's <c>matching</c> (<see cref = "ManifestBody.Matching"/>) as a <see cref = "ServerRequirement.Matching"/>
    /// word: <c>exact</c>, <c>minor</c>, or empty for declared ranges. Null when the catalog did not say (the current form,
    /// an older server) or said something this build does not know; the request bits then stay in force.
    /// </summary>
    public static string? CatalogMatching(string? word)
    {
        return default !;
    }

    /// <summary>
    /// C3: set every row's <see cref = "ServerRequirement.Matching"/> to <paramref name = "matching"/> (from
    /// <see cref = "CatalogMatching"/>); null leaves them. Returns how many rows changed.
    /// </summary>
    public static int ApplyMatching(IList<ServerRequirement>? rows, string? matching)
    {
        return default !;
    }
}

/// <summary>One update the pre-join prompt offers, or holds back because of the server.</summary>
internal sealed class PreJoinOffer
{
    public UpdateItem Item { get; set; }
    /// <summary>The version offered (the newest the server accepts), or empty when held.</summary>
    public string Version { get; set; }
    /// <summary>Why it is not offered (the server needs another version), or empty.</summary>
    public string Held { get; set; }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>The pre-join prompt's decision for one server.</summary>
internal sealed class PreJoinDecision
{
    public bool Show { get; set; }
    /// <summary>Why nothing is shown (<c>off</c>, <c>prompt-off</c>, <c>nothing</c>, <c>dismissed</c>, …), or empty.</summary>
    public string Why { get; set; }
    public List<PreJoinOffer> Offers { get; }
    public List<PreJoinOffer> Held { get; }
    /// <summary>The session key a <b>Join anyway</b> remembers (server plus the offered versions).</summary>
    public string DismissKey { get; set; }
    /// <summary>The server's requirements were known from an earlier join.</summary>
    public bool RequirementsKnown { get; set; }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE1: the pre-join prompt (decision 2). Offers each unpinned update the server would accept, as remembered from
/// its last handshake and catalog (mod compatibility C3, <see cref = "ServerVersionCheck"/>): the server's match when it has
/// one (exact, same minor, at least, any), else the newer side's declared range, else today's cap (an Exact rule offers
/// only the required version, a Minor rule only one with the same major.minor). A mod the server does not check is offered
/// at the newest. Pure.
/// </summary>
internal static class PreJoinOffers
{
    public static PreJoinDecision Decide(UpdateReport report, IReadOnlyList<ServerRequirement>? requirements, UpdateMode mode, bool promptOn, string serverKey, ICollection<string>? dismissed, Func<UpdateItem, string, string?>? candidateRange = null)
    {
        return default !;
    }

    /// <summary>The dialog's body: one sentence listing the offered updates.</summary>
    public static string Body(PreJoinDecision d)
    {
        return default !;
    }

    internal static ServerRequirement? FindRequirement(IReadOnlyList<ServerRequirement>? reqs, IReadOnlyList<string> pluginIds)
    {
        return default !;
    }

    /// <summary>
    /// Review item 5: the update to <c>item.Latest</c> breaks a version the server this client is connected to checks
    /// (its live handshake rows): the reason, or empty when it does not.
    /// </summary>
    public static string BlockedBy(UpdateItem item, IReadOnlyList<ServerRequirement>? connected, Func<UpdateItem, string, string?>? candidateRange = null)
    {
        return default !;
    }

    /// <summary>
    /// C3: why the server <paramref name = "reqs"/> describe would refuse <c>item.Latest</c>, or empty
    /// (<see cref = "ServerVersionCheck"/>). <paramref name = "candidateRange"/> gives the effective peer range of a version of
    /// the package from its inspection, or null when it was never inspected.
    /// </summary>
    internal static string HeldReason(UpdateItem item, IReadOnlyList<ServerRequirement>? reqs, Func<UpdateItem, string, string?>? candidateRange, string subject)
    {
        return default !;
    }

    internal static string MinorOf(string version)
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE1: <c>BepInEx/config/progenitor-auto-update.json</c> (schema 1): the per-mod <b>Keep this version</b> pins,
/// keyed by package so they survive reinstalls and Core swaps. Plain values; the caller does the file IO off the main thread.
/// </summary>
internal sealed class UpdatePins
{
    public const string FileName = "progenitor-auto-update.json";
    public const int Schema = 1;
    public Dictionary<string, string> Pins { get; }
    /// <summary>AUTOUPDATE2: the per-mod mode (<c>Automatic</c>, <c>Notify</c>, <c>Off</c>); absent: the global choice.</summary>
    public Dictionary<string, string> Modes { get; }
    /// <summary>AUTOUPDATE2: versions that failed to load and were rolled back; never applied automatically again.</summary>
    public Dictionary<string, List<FailedVersion>> Failed { get; }
    /// <summary>AUTOUPDATE2: restart updates the next start checks (loaded, else rolled back).</summary>
    public Dictionary<string, StartCheck> Verify { get; }

    public const int MaxFailedPerMod = 16;
    public UpdateMode? ModeOf(string package)
    {
        return default !;
    }

    /// <summary>The failed-list row for <paramref name = "version"/>, or null.</summary>
    public FailedVersion? FailedOf(string package, string version)
    {
        return default !;
    }

    /// <summary>Add (or refresh) a failed version. The newest <see cref = "MaxFailedPerMod"/> are kept.</summary>
    public void AddFailed(string package, string version, string reason, DateTime utc)
    {
    }

    private static string Clip(string? s, int n)
    {
        return default !;
    }

    public static UpdatePins Parse(string? json)
    {
        return default !;
    }

    /// <summary>Parse; <paramref name = "ok"/> is false for text that is not a JSON object (a torn or foreign file).</summary>
    public static UpdatePins Parse(string? json, out bool ok)
    {
        ok = default !;
        return default !;
    }

    private static string Str(JsonElement e, string name)
    {
        return default !;
    }

    private static DateTime Time(JsonElement e, string name)
    {
        return default !;
    }

    private static string Stamp(DateTime utc)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    private static List<string> Sorted(IEnumerable<string> keys)
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE2: one version in a mod's failed list.</summary>
internal sealed class FailedVersion
{
    public string Version { get; set; }
    public string Reason { get; set; }
    public DateTime Utc { get; set; }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE2: a restart update to check after the next start (the plugin, the image expected, the copy to go back to).</summary>
internal sealed class StartCheck
{
    public string PluginId { get; set; }
    /// <summary>The version written (the store's name for it).</summary>
    public string Version { get; set; }
    public string Sha256 { get; set; }
    /// <summary>The version it replaced (kept in the version store), or empty.</summary>
    public string Previous { get; set; }
    /// <summary>The file name it was queued under (the reloader's record is keyed by its stem).</summary>
    public string File { get; set; }
    public DateTime Utc { get; set; }
}

/// <summary>
/// AUTOUPDATE2: whether an update is applied automatically. Pinned: never. The mod's own mode, else the global one, must
/// be Automatic; a major version needs <b>Major versions</b> Automatic; an update that would install a new mod asks first
/// (decision 3); a version in the failed list is never retried automatically.
/// </summary>
internal static class UpdatePolicy
{
    public const string WhyKept = "kept at this version";
    public const string WhyNotify = "updates for it only notify";
    public const string WhyMajor = "a major version (Major versions is Notify)";
    public static void Apply(UpdateItem item, UpdateMode global, UpdatePins? file, bool majorsAutomatic)
    {
    }

    public static string WhyNot(UpdateItem item, UpdateMode effective, bool majorsAutomatic)
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE2: the facts the apply window reads (live: the world, the join flow, the loader, the store).</summary>
internal sealed class ApplyWindowFacts
{
    public bool AtTitle { get; set; }
    public bool InWorld { get; set; }
    public bool Joining { get; set; }
    public bool PreJoinHolding { get; set; }
    public bool Hosting { get; set; }
    public bool LoaderBusy { get; set; }
    public bool StoreBusy { get; set; }
    public bool RestoreDue { get; set; }
    public bool RunnerBusy { get; set; }
    public bool StoreMissing { get; set; }
}

/// <summary>
/// AUTOUPDATE2: when an automatic update may be applied: at the title screen (which is also right after leaving a server)
/// with no client world, no join in progress or held, no hosted private game, no Core swap or plugin reload in flight, the
/// version store idle and done restoring the player's versions after a leave, and no other update running.
/// </summary>
internal static class ApplyWindow
{
    /// <summary>Empty when the window is open, else why it is closed.</summary>
    public static string Closed(ApplyWindowFacts f)
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE1: <c>BepInEx/config/progenitor-server-requirements.json</c>: what each server asked at its last handshake
/// (mod id, version, rule), keyed by the address this client dialed. The pre-join prompt reads it before a connect, the
/// only moment it can cap an update at the server's version. At most <see cref = "MaxServers"/> servers, oldest dropped.
/// Mod compatibility C3 adds, all optional: the server's <c>matching</c> (<c>exact</c>, <c>minor</c>; from its request
/// bits) and per mod its catalog's <c>peers</c> and <c>match</c> (<see cref = "NoteCatalog"/>). The schema stays 1.
/// </summary>
internal sealed class ServerRequirementMemory
{
    public const string FileName = "progenitor-server-requirements.json";
    public const int Schema = 1;
    public const int MaxServers = 32;
    public const int MaxMods = 256;
    private sealed class Server
    {
        public DateTime SeenUtc;
        public List<ServerRequirement> Mods;
    }

    private readonly Dictionary<string, Server> _servers;
    public int Count => default !;

    /// <summary>The key for an address: <c>host:port</c>, lower case.</summary>
    public static string KeyOf(string? host, int port)
    {
        return default !;
    }

    /// <summary>
    /// Review item 4: the key for a dialed server, by transport. A peer-to-peer join is keyed on the target's id
    /// (<c>steamp2p://76561198000000001</c>, <c>eosp2p://&lt;id&gt;</c>); an address join on protocol plus address and port
    /// (<c>steamipv4://127.0.0.1:9976</c>). Empty when nothing identifies the server.
    /// </summary>
    public static string KeyFor(string? protocol, string? host, int port, ulong steamId, string? eosId)
    {
        return default !;
    }

    public IReadOnlyList<ServerRequirement>? Find(string key)
    {
        return default !;
    }

    public void Note(string key, IEnumerable<ServerRequirement> mods, DateTime nowUtc)
    {
    }

    /// <summary>
    /// C3: a verified catalog of the server at <paramref name = "key"/> arrived: its per-mod <c>peers</c> and <c>match</c>
    /// are merged into what that server's request asked (<see cref = "ServerRequirements.Merge"/>). A server without a
    /// remembered request is not created. Returns true when anything changed.
    /// </summary>
    public bool NoteCatalog(string key, IEnumerable<ServerRequirement>? catalog, string? matching = null)
    {
        return default !;
    }

    public static ServerRequirementMemory Parse(string? json)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    public static string RuleWord(NetworkVersionRule rule)
    {
        return default !;
    }

    public static NetworkVersionRule RuleOf(string word)
    {
        return default !;
    }

    private static string Str(JsonElement e, string name)
    {
        return default !;
    }
}
