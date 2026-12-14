using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Progenitor.Networking;
using Progenitor.SelfUpdate;

namespace Progenitor.Install;
/// <summary>
/// Mod compatibility C4 (docs/mod-compatibility.md, Exact applies to Progenitor itself): a server under <b>Exact version for
/// all</b> holds players to its own Progenitor build. The join screens' <b>Use Progenitor X</b> places that build for the
/// server: from a kept copy with its sha256 (no download), else the release from the Thunderstore index (downloaded, and
/// refused unless its Core is the server's sha256). It is put in place at the title screen through the self-update path:
/// <list type="bullet">
/// <item>a Core whose protocol the running Bootstrap accepts is swapped in place (the running Bootstrap stays: only Core is
/// compared with the server); another protocol stages the build's own Bootstrap and starts at the next launch;</item>
/// <item>automatic Progenitor updates wait while a build is placed (<see cref = "PlacementHold"/>);</item>
/// <item>once a join was accepted with it (<see cref = "NoteJoinAccepted"/>) and the player is back at the title screen, the
/// copy that ran before is put back, with its self-install record; a placement never used for a join is put back after
/// <see cref = "SelfPlacement.MaxUnusedDays"/>.</item>
/// </list>
/// A development build, a mod-manager install or changed files never place (the row says so). Game-free: the probes are the
/// self-update ones.
/// </summary>
internal static partial class SelfUpdates
{
    /// <summary>A Use Progenitor press waiting for its image or for the title screen.</summary>
    private sealed class PlaceRequest
    {
        public ProgenitorRequirement Requirement;
        public string Server;
        public string Package;
        public string Phase;
        public SelfImage? Image;
        public string Error;
        public DateTime Utc;
    }

    private static PlaceRequest? _place;
    /// <summary>
    /// The placement, as the decisions read it (review fix): a damaged file is moved aside and logged, and the placement of
    /// the build that runs now is recovered from the copy kept beside that build, so the player's own copy (not the placed
    /// build) is still the one given back.
    /// </summary>
    internal static SelfPlacement? LoadPlacement(string root, string runningCoreSha)
    {
        return default !;
    }

    /// <summary>A restore was tried during this title-screen visit (cleared when the apply window closes).</summary>
    private static bool _restoreTriedThisVisit;
    /// <summary>The journal is the restore of a build placed for a server (its new Core is the player's own copy).</summary>
    internal static bool IsRestoreJournal(string root, SelfJournal j)
    {
        return default !;
    }

    /// <summary>
    /// The joined server's Progenitor requirement while connected (live: its verified catalog), or null. A click on Update
    /// for another build is refused while it is set.
    /// </summary>
    internal static Func<ProgenitorRequirement?>? ConnectedRequirement { get; set; }

    private static bool IsServer()
    {
        return default !;
    }

    /// <summary>The Progenitor releases of the index this process reads (empty before it was read).</summary>
    public static IReadOnlyList<SelfRelease> Releases
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Where the server's build can come from (the join screens' row): a kept copy, the index, or nowhere.</summary>
    public static ProgenitorExact.FixSource SourceOf(ProgenitorRequirement req)
    {
        return default !;
    }

    private static readonly HashSet<string> IndexAsked;
    /// <summary>
    /// Raised (on the main thread) when the Progenitor releases of the index were read again; the join screens rebuild
    /// their Progenitor row (live: <c>JoinFlowClient.MarkVersionsDirty</c>).
    /// </summary>
    internal static Action? ReleasesRead { get; set; }

    /// <summary>One index check per required release and session (client only), when the release is not listed yet.</summary>
    private static void AskIndexFor(string version)
    {
    }

    private static SelfRelease? ListedRelease(string version)
    {
        return default !;
    }

    /// <summary>The version a placement is being prepared, committed or swapped in for, or empty.</summary>
    public static string PlacingVersion
    {
        get
        {
            return default !;
        }
    }

    private static ProgenitorExact.ClientFacts? _clientFacts;
    private static double _clientFactsAt;
    private static int _clientFactsVersion;
    /// <summary>
    /// The join screens' facts about this client's own Progenitor (rebuilt at most every <see cref = "FactsSeconds"/>, or when
    /// a placement or an update moved <see cref = "Version"/>; the join screens rebuild their model often).
    /// </summary>
    public static ProgenitorExact.ClientFacts ClientFacts()
    {
        return default !;
    }

    /// <summary>Why automatic updates (and a click on Update) wait for a build placed for a server, or empty.</summary>
    internal static string PlacementHold()
    {
        return default !;
    }

    private static string ServerWords(string server)
    {
        return default !;
    }

    /// <summary>Why a click on Update must not install <paramref name = "version"/> while connected, or empty.</summary>
    internal static string ConnectedExactReason(string version)
    {
        return default !;
    }

    /// <summary>
    /// <b>Use Progenitor X</b>: prepare the server's build and put it in place at the title screen. False with the reason when
    /// it cannot be placed from here; true with what happens next.
    /// </summary>
    public static bool Place(ProgenitorRequirement req, string server, out string message)
    {
        message = default !;
        return default !;
    }

    /// <summary>True when the apply window is closed only by the join screens (the refusal), which close on the press.</summary>
    private static bool IsTitleOnlyClosed()
    {
        return default !;
    }

    /// <summary>The image of a placement is read: check it is the server's build, then wait for the title screen.</summary>
    private static void Prepared(PlaceRequest request, SelfImage image, string from)
    {
    }

    /// <summary>Main thread, from Handshake: a join was accepted. A placed build that runs now has been used.</summary>
    public static void NoteJoinAccepted()
    {
    }

    /// <summary>The placement half of the tick. Returns what it did, or empty to go on with automatic updates.</summary>
    private static string TickPlacement(string root)
    {
        return default !;
    }

    /// <summary>
    /// The placement is over without a restore: the build placed before it for another server comes back as the placement
    /// when that is what runs now (a chained placement that did not load), else the file goes.
    /// </summary>
    private static void Drop(string root, SelfPlacement p, string running, string why)
    {
    }

    /// <summary>The player's own build could not be put back: the placement ends and the running build stays.</summary>
    private static void GiveUp(string root, SelfPlacement p, string why)
    {
    }

    /// <summary>Main thread, the window open: keep both copies, write the placement and the journal, stage and swap.</summary>
    private static string CommitPlacement(string root, PlaceRequest r, SelfFacts facts)
    {
        return default !;
    }

    /// <summary>Main thread, the window open: put the copy that ran before the placement back.</summary>
    private static string BeginRestore(string root, SelfPlacement p, SelfFacts facts)
    {
        return default !;
    }

    /// <summary>Write the journal and stage the image: a Core swap (hot) or a Bootstrap for the next launch. <c>ok …</c> or the failure.</summary>
    private static string Stage(string root, SelfJournal journal, SelfImage image, SelfRouteKind route, string reason)
    {
        return default !;
    }

    private static Dictionary<string, object?>? DescribePlacing()
    {
        return default !;
    }

    /// <summary>Bridge and tests: forget a placement being prepared (a failed one is replaced by the next press anyway).</summary>
    public static bool ForgetPlacing()
    {
        return default !;
    }
}
