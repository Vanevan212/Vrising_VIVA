using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Progenitor.Persistence;

namespace Progenitor.Install;
/// <summary>
/// A <c>VRisingServer.exe</c> seen running from inside the validated folder: the pid, the full
/// image path (never a name match) and the raw command line when it could be read.
/// </summary>
internal sealed class ServerProcessInfo
{
    public ServerProcessInfo(int pid, string path, string? commandLine = null, string? workingDirectory = null)
    {
    }

    public int Pid { get; }
    /// <summary>Full executable path inside the validated folder. Every stop matches on this.</summary>
    public string Path { get; }
    /// <summary>The live command line, or empty when the read failed. Empty means an argument-less launch record.</summary>
    public string CommandLine { get; }
    /// <summary>
    /// The process's own <c>CurrentDirectory.DosPath</c>, or empty when it could not be read — in
    /// which case the record falls back to the exe's folder (SERVERINST4).
    /// </summary>
    public string WorkingDirectory { get; }
}

/// <summary>
/// <c>BepInEx/progenitor-server-launch.json</c>: how the server Progenitor stopped had been
/// started, so <c>Start server</c> can put it back with exactly the same exe, arguments and
/// working directory. Written only after a stop Progenitor performed; never invented.
/// </summary>
internal sealed class ServerLaunchRecord
{
    public const int CurrentSchema = 1;
    public const string FileName = "progenitor-server-launch.json";
    public const string ByProgenitor = "progenitor";
    private readonly List<string> _args;
    public ServerLaunchRecord(string exe, IEnumerable<string>? args, string workingDirectory, DateTime stoppedUtc, string by = ByProgenitor)
    {
    }

    public int Schema => default !;
    public string Exe { get; }
    public IReadOnlyList<string> Args => default !;
    public string WorkingDirectory { get; }
    public DateTime StoppedUtc { get; }
    public string By { get; }

    public static string PathFor(string serverRoot)
    {
        return default !;
    }

    /// <summary>Null when absent, torn, or a schema this build does not read.</summary>
    public static ServerLaunchRecord? TryRead(string? serverRoot)
    {
        return default !;
    }

    /// <summary>Temp-plus-move so a crash mid-write never leaves a half record.</summary>
    public void Write(string serverRoot)
    {
    }

    public string ToJson()
    {
        return default !;
    }

    /// <summary>
    /// The record for a live process: exe from the matched full path, arguments from its command
    /// line (the first token is the image, not an argument), working directory from the exe's
    /// folder. An unreadable command line yields an empty argument list rather than a guess.
    /// </summary>
    public static ServerLaunchRecord FromProcess(ServerProcessInfo process, DateTime stoppedUtc)
    {
        return default !;
    }

    /// <summary>
    /// Windows command-line split: a quoted run keeps its spaces, <c>""</c> inside a quoted run is
    /// a literal quote, backslashes are only special before a quote. Used to turn the live command
    /// line into the argument vector the record replays.
    /// </summary>
    public static IReadOnlyList<string> SplitCommandLine(string? commandLine)
    {
        return default !;
    }

    private static string ReadString(JsonElement obj, string name)
    {
        return default !;
    }
}

/// <summary>What the pane shows under <c>Stop server</c>, and <c>serverInstall.stop.state</c>.</summary>
internal enum ServerStopState
{
    Idle = 0,
    Requested = 1,
    Saving = 2,
    Stopped = 3,
    Failed = 4,
    ForcePrompt = 5,
    /// <summary>SERVERINST4: the server answered and accepted. The save is in flight.</summary>
    Replied = 6,
    /// <summary>SERVERINST4: the save was accepted but never landed. Nothing quit; the server is still running.</summary>
    SaveTimeout = 7,
    /// <summary>SERVERINST4: the server refused because this client's user is not an admin there.</summary>
    NotAdmin = 8,
}

internal sealed class ServerStopOutcome
{
    public ServerStopOutcome(ServerStopState state, string reason, ServerLaunchRecord? record = null)
    {
    }

    public ServerStopState State { get; }
    public string Reason { get; }
    /// <summary>The launch record written by a successful stop, else null.</summary>
    public ServerLaunchRecord? Record { get; }
}

internal sealed class ServerStartOutcome
{
    public ServerStartOutcome(bool ok, int pid, string line)
    {
    }

    public bool Ok { get; }
    public int Pid { get; }
    public string Line { get; }
}

/// <summary>
/// Stop and start the user's OWN validated local dedicated-server folder. Every operation
/// matches the process by its full executable path inside that folder (never by name), so a
/// <c>VRisingServer.exe</c> anywhere else — including the live dedicated root — is never seen
/// and never signaled.
///
/// <para><b>Graceful route.</b> When the folder is identified as the server this client is
/// talking to and that server answered the Progenitor handshake (the install ledger is not required), the stop is a
/// server-side <c>.stop-server</c> command: the server saves the world and only then quits. The
/// identity check is the cheapest reliable one available offline — the folder's own
/// <c>ServerHostSettings.json</c> (found from the launch record's <c>-persistentDataPath</c>
/// when there is one, else under the install) names the game port, and that port must equal the
/// port the client is currently connected to (<see cref = "ConnectedServerPort"/>). It is a file
/// read plus a value this process already holds: no socket, no dev-bridge token, no
/// network.</para>
///
/// <para><b>Force route.</b> Without Progenitor on that server, without a usable identity, or
/// when the graceful route is silent for <see cref = "GracefulTimeoutSeconds"/>, the pane offers
/// <c>Stop server (force)</c> behind its own prompt; that is a <c>Kill</c> on the matched
/// process and nothing else.</para>
/// </summary>
internal static class ServerProcessControl
{
    public const int GracefulTimeoutSeconds = 20;
    public const int ForceExitTimeoutSeconds = 10;
    public const string StopCommandName = "stop-server";
    public const string ReasonNoFolder = "No validated local dedicated-server folder.";
    public const string ReasonNotRunning = "No VRisingServer.exe is running from that folder.";
    public const string ReasonNoTransport = "No command route to that server from this client.";
    public const string ReasonNotProgenitor = "Progenitor is not installed on that server.";
    /// <summary>
    /// SERVERINST5: the port mismatch names both values. "This client is not connected to that
    /// server." was true but unactionable — it did not say which server the client <em>was</em> on,
    /// so a wrong <c>-persistentDataPath</c> read and a genuinely different instance looked
    /// identical. A port of 0 (nothing recorded yet) prints <c>unknown</c>.
    /// </summary>
    public static string ReasonNotThisServer(int connectedPort, int folderPort)
    {
        return default !;
    }

    private static string PortText(int port)
    {
        return default !;
    }

    /// <summary>
    /// SERVERINST5: this Bootstrap predates the <c>LaunchGame</c> connect record
    /// (<c>BootstrapLink.RecordsConnectPort</c> false), so no port is knowable in this process and a
    /// Core reload cannot fix it — only restarting the client on the current Bootstrap can.
    /// </summary>
    public const string ReasonBootstrapTooOld = "This Bootstrap does not record the joined server's port (restart with the current Bootstrap).";
    public const string ReasonGracefulTimeout = "The server did not stop within " + "20" + " seconds.";
    public const string ReasonStillRunning = "The process did not exit.";
    public const string ReasonAlreadyRunning = "That server is already running.";
    public const string ReasonNoLaunchRecord = "no launch record yet (stop it once through Progenitor, or start it yourself)";
    public const string StoppedLine = "Stopped";
    /// <summary>SERVERINST4: the graceful route needs a completed Progenitor handshake with that server.</summary>
    public const string ReasonNoHandshake = "This client has not completed a Progenitor handshake with that server.";
    /// <summary>SERVERINST4: the server answered that this client's user is not an admin there.</summary>
    public const string ReasonNotAdmin = "That server refused: only an admin can stop it.";
    /// <summary>SERVERINST4: the save was accepted but no save file appeared, so nothing quit.</summary>
    public const string ReasonSaveTimeout = "The server accepted the stop and triggered a save, but no save file appeared within " + "15 seconds. It did not quit.";
    /// <summary>SERVERINST4: the server answered that the save itself failed.</summary>
    public const string ReasonSaveFailed = "The server could not save the world, so it is still running.";
    /// <summary>Longest <c>process.commandLine</c> the readback carries.</summary>
    public const int CommandLineReadbackMax = 512;
    /// <summary>Test seam: server root → the running process, or null. Production uses <see cref = "ServerInstall.FindRunningServer"/> plus a command-line read.</summary>
    internal static Func<string, ServerProcessInfo?>? RunningProbe { get; set; }
    /// <summary>Test seam: kill the matched process. Production calls <c>Process.Kill</c> on that pid after re-matching its full path.</summary>
    internal static Func<ServerProcessInfo, bool>? KillOverride { get; set; }
    /// <summary>Test seam: exe, args, workingDirectory → pid. Production is <c>Process.Start</c> with no shell and no window changes.</summary>
    internal static Func<string, IReadOnlyList<string>, string, int>? StartOverride { get; set; }
    /// <summary>
    /// Test seam and the client's command route: send a <see cref = "StopServerRequest"/> carrying
    /// this correlation nonce. Production is
    /// <c>CustomEvents.SendToServer&lt;StopServerRequest&gt;</c> on
    /// <see cref = "Networking.CustomEventPolicy.StopServerEventId"/>, wired by
    /// <see cref = "StopServerEvents"/>; null means this client has no route, and the stop falls
    /// through to the force prompt.
    /// </summary>
    internal static Func<int, bool>? SubmitCommand { get; set; }
    /// <summary>
    /// Test seam and the client's reply inbox: the <see cref = "StopServerReply"/> received for this
    /// nonce, or null while none has arrived. Production is <see cref = "StopServerEvents.ReplyFor"/>.
    /// </summary>
    internal static Func<int, StopServerReply?>? PollReply { get; set; }
    /// <summary>
    /// SERVERINST4 identity check: true when this client's Progenitor handshake with the connected
    /// server completed. Production reads <c>Handshake.LastClientResult == "ok"</c>, which is set
    /// only from a <c>PrhQ</c> Result packet — a packet nothing but a Progenitor server sends. The
    /// graceful route is therefore never offered to a server that is not running Progenitor, on top
    /// of the ledger and port checks.
    /// </summary>
    internal static Func<bool>? ProgenitorHandshakeOk { get; set; }
    /// <summary>
    /// Test seam: every state the current stop passes through, in order. The pane records the
    /// sequence so <c>stop.state</c> reports <c>requested → replied → saving → stopped</c> rather
    /// than only the outcome.
    /// </summary>
    internal static Action<ServerStopState>? StopProgress { get; set; }
    /// <summary>Game port this client is currently connected to, or 0 when not connected. Used only by the identity check.</summary>
    internal static Func<int>? ConnectedServerPort { get; set; }
    /// <summary>
    /// SERVERINST5: whether the Bootstrap in this process records the joined port at all
    /// (<c>BootstrapLink.RecordsConnectPort</c>, wired by <see cref = "StopServerEvents.Install"/>).
    /// Null means "assume it does": that is the shape every test that only sets
    /// <see cref = "ConnectedServerPort"/> expects, and it keeps a missing wire from inventing a
    /// Bootstrap-too-old verdict. A throw fails closed to too-old.
    /// </summary>
    internal static Func<bool>? ConnectPortRecorded { get; set; }
    /// <summary>
    /// SERVERINST5 readback only: <c>"&lt;protocol&gt;://&lt;address&gt;:&lt;port&gt;"</c> for the
    /// server this client joined, or "". Never part of the gate — the gate compares ports.
    /// </summary>
    internal static Func<string>? ConnectedServerDescription { get; set; }

    /// <summary>The <c>process.connectedTo</c> readback value, or "" when nothing was recorded.</summary>
    public static string ConnectedTo()
    {
        return default !;
    }

    /// <summary>
    /// <c>"&lt;protocol&gt;://&lt;address&gt;:&lt;port&gt;"</c>, or "" when the address or the port
    /// is missing. A missing protocol still formats (<c>"127.0.0.1:9976"</c>): the address and port
    /// are what identify the server, the transport name is a label.
    /// </summary>
    public static string FormatConnectedTo(string? protocol, string? address, int port)
    {
        return default !;
    }

    internal static Func<DateTime>? ClockUtc { get; set; }
    /// <summary>Test seam: the poll wait between process checks. Production sleeps; tests advance their clock instead.</summary>
    internal static Action<int>? SleepMs { get; set; }

    internal static void ResetForTests()
    {
    }

    // ---- Review H1 (2026-10-08): the live-server fence -----------------------------------------------------------
    /// <summary>Review H1: Progenitor never stops, kills or starts the live dedicated server.</summary>
    public const string ReasonLiveServer = "That is the live dedicated server; Progenitor never stops or starts it.";
    /// <summary>
    /// Review H1: the fence every stop, kill and start passes: the folder, and a launch record's exe, working directory
    /// and arguments, or a running process's path and command line, must not name the live dedicated server
    /// (<see cref = "WorldRestore.WorldRestorePaths.IsLiveServerPath"/>, <see cref = "Hosted.HostedPathRules.IsForbiddenLiveServerPath"/>,
    /// <see cref = "WorldRestore.WorldRestorePaths.IsLiveServerCommandLine"/>).
    /// </summary>
    internal static bool IsLiveServer(string? root, ServerLaunchRecord? record = null, ServerProcessInfo? process = null)
    {
        return default !;
    }

    private static string SafeDirectoryOf(string path)
    {
        return default !;
    }

    private static readonly object FenceCacheGate;
    private static readonly Dictionary<string, (bool Live, long At)> FenceCache;
    /// <summary>
    /// Review L3 (2026-10-08): <see cref = "IsLiveServer"/> for the frame's caption reads, reused for 30 s per root and
    /// process (path, command line, working directory), so the path resolution does not run on every caption sync.
    /// The stop and the start themselves always ask <see cref = "IsLiveServer"/> afresh.
    /// </summary>
    internal static bool IsLiveServerCached(string? root, ServerProcessInfo? process = null)
    {
        return default !;
    }

    private static readonly Dictionary<string, (string Refusal, long At)> ReplayCache;
    /// <summary>
    /// Review L3: <see cref = "StartRefusal"/> for the record a running process would leave (what "Save, stop and start
    /// again" would replay), reused for 30 s per root and process, for the frame's caption reads.
    /// </summary>
    internal static string ReplayRefusalCached(string root, ServerProcessInfo process)
    {
        return default !;
    }

    // ---- Review M2 (2026-10-08): a start names its own save folder, never the default one ----------------------------
    public const string ReasonNoPersistentDataPath = "The launch record has no -persistentDataPath, so the server would use the default save folder another server may use.";
    public const string ReasonDefaultSavePath = "The launch record uses the default save folder (AppData\\LocalLow\\Stunlock Studios\\VRisingServer), which the live server may use.";
    /// <summary>Tests: the default save folder (null: the user's <c>AppData\LocalLow\Stunlock Studios\VRisingServer</c>).</summary>
    internal static string? DefaultSaveRootForTests { get; set; }

    /// <summary>The dedicated server's default save folder: the one used without <c>-persistentDataPath</c>.</summary>
    internal static string DefaultSaveRoot
    {
        get
        {
            return default !;
        }
    }

    /// <summary>The value of <c>-persistentDataPath</c> (or <c>-persistentDataPath=value</c>), resolved against the working directory; null when absent.</summary>
    internal static string? PersistentDataPathOf(IReadOnlyList<string> args, string? workingDirectory)
    {
        return default !;
    }

    /// <summary>Final review: "under" with a comparison that cannot be made counting as under (not allowed).</summary>
    private static bool UnderOrUnknown(string path, string root)
    {
        return default !;
    }

    /// <summary>
    /// "" when a launch record may start this folder's server, else why not: the live-server fence (H1), exactly the
    /// folder's own exe and a working directory inside it (M-d), and its own save folder: a <c>-persistentDataPath</c>
    /// that is not the default one (M2).
    /// </summary>
    internal static string StartRefusal(string root, ServerLaunchRecord record)
    {
        return default !;
    }

    /// <summary>
    /// Review M2: "" when <paramref name = "args"/> give the server its own save folder (a <c>-persistentDataPath</c> that is
    /// not the default one), else why not. LOCALDETECT1 applies the same rule to an auto-detected server.
    /// </summary>
    internal static string SaveFolderRefusal(IReadOnlyList<string> args, string? workingDirectory)
    {
        return default !;
    }

    /// <summary>LOCALDETECT1 review: the running server's command line could not be read, so its arguments are unknown.</summary>
    public const string ReasonCommandLineUnknown = "Progenitor can't read that server's command line, so it can't rule out the live server's data; it sends no stop.";
    /// <summary>
    /// LOCALDETECT1 review (fail closed): the stop gate for an auto-detected local server. <see cref = "GracefulAvailable"/>,
    /// and the running process's own command line must have been read (an unreadable one would pass the argument fence
    /// blind), and its save folder must be its own (<see cref = "SaveFolderRefusal"/>).
    /// </summary>
    public static bool GracefulAvailableDetected(string? serverRoot, out string reason)
    {
        reason = default !;
        return default !;
    }

    private static bool LivePath(string? path)
    {
        return default !;
    }

    // ---- Review M-c (2026-10-08): one start at a time, process-wide ------------------------------------------------
    private static readonly object StartGate;
    private static bool _starting;
    public const string ReasonStartInFlight = "A start of that server is already in progress.";
    /// <summary>True while a start (Preferences' Start server, or the wait-and-start after Save, stop and start again) runs.</summary>
    internal static bool StartInFlight
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// Review L4 (2026-10-08): the start lock spans Core generations and processes: a named mutex in this session's
    /// namespace, held by the claiming thread (claim and release run in the same method), next to the in-process flag
    /// (a mutex is re-entrant on its own thread).
    /// </summary>
    internal const string StartMutexName = "Local\\Progenitor.ServerStart";
    [ThreadStatic]
    private static System.Threading.Mutex? _startMutex;
    /// <summary>Tests: false skips the named mutex (parallel test hosts share the session namespace).</summary>
    internal static bool UseStartMutex { get; set; }

    private static bool TryClaimStart()
    {
        return default !;
    }

    private static void ReleaseStart()
    {
    }

    // ---- Review M1 (2026-10-08): the local stop goes only to the process bound to the joined port --------------------
    public const string ReasonPortOwnerUnknown = "Progenitor can't tell which process uses the joined port, so it sends no stop.";
    public static string ReasonPortNotThisProcess(int port)
    {
        return default !;
    }

    /// <summary>Test seam: the pids bound to a UDP port (null: unknown). Null probe: the system's UDP table.</summary>
    internal static Func<int, IReadOnlyCollection<int>?>? UdpOwnerProbe { get; set; }

    private static readonly object UdpGate;
    private static int _udpPort;
    private static IReadOnlyCollection<int>? _udpOwners;
    private static long _udpAt;
    /// <summary>The pids with a UDP socket on <paramref name = "port"/> (IPv4 and IPv6), reused for 2 s; null when the table could not be read.</summary>
    internal static IReadOnlyCollection<int>? UdpPortOwners(int port)
    {
        return default !;
    }

    /// <summary>One address family's <c>MIB_UDP(6)TABLE_OWNER_PID</c>; true when it was read.</summary>
    private static bool ReadUdpOwners(int family, int rowSize, int portOffset, int pidOffset, int port, HashSet<int> into)
    {
        return default !;
    }

    private static void ReadUdpRows(IntPtr buffer, int rowSize, int portOffset, int pidOffset, int port, HashSet<int> into)
    {
    }

    [System.Runtime.InteropServices.DllImport("iphlpapi.dll", SetLastError = true)]
    private static extern uint GetExtendedUdpTable(IntPtr table, ref int size, bool order, int family, int tableClass, uint reserved);
    public static string StopStateName(ServerStopState state)
    {
        return default !;
    }

    /// <summary>
    /// <c>process.commandLine</c>: the live command line without the image token (which is already
    /// <c>process.path</c>), each token that contains whitespace re-quoted, truncated to
    /// <see cref = "CommandLineReadbackMax"/> characters with a trailing ellipsis. Never invented — an
    /// unreadable command line reads as <c>""</c>.
    /// </summary>
    public static string RedactCommandLine(string? commandLine)
    {
        return default !;
    }

    public static string ForcePromptBody(string? serverRoot)
    {
        return default !;
    }

    public static string StartedLine(int pid)
    {
        return default !;
    }

    public static string RefusedLine(string reason)
    {
        return default !;
    }

    public static string StartUnavailableLine()
    {
        return default !;
    }

    /// <summary>The running server of <paramref name = "serverRoot"/>, or null. Never signals it.</summary>
    public static ServerProcessInfo? Running(string? serverRoot)
    {
        return default !;
    }

    /// <summary>
    /// The scan now, on the calling thread, and the cache updated. Off the main thread, or for an explicit one-shot user
    /// action that must see the process itself (Force stop and its wait for exit).
    /// </summary>
    public static ServerProcessInfo? RunningNow(string? serverRoot)
    {
        return default !;
    }

    /// <summary>Seconds a cached answer serves the main thread before a background refresh starts.</summary>
    internal const double RunningCacheSeconds = 3;
    /// <summary>Is the caller the game's main thread (tests: never, unless set).</summary>
    internal static Func<bool> OnMainThread { get; set; }

    /// <summary>
    /// Review 2026-10-07: the last answer per server folder, refreshed in the background. Thread-safe; a refresh per folder
    /// at a time.
    /// </summary>
    internal static class RunningCache
    {
        private sealed class Entry
        {
            public ServerProcessInfo? Value;
            public DateTime At;
            public bool Known;
            public bool Refreshing;
        }

        private static readonly object Gate;
        private static readonly Dictionary<string, Entry> Entries;
        /// <summary>Tests: run the refresh inline instead of on the thread pool.</summary>
        internal static Action<Action>? Scheduler { get; set; }
        internal static Func<DateTime> Clock { get; set; }

        internal static ServerProcessInfo? Get(string root)
        {
            return default !;
        }

        /// <summary>Whether an answer for <paramref name = "root"/> has arrived yet.</summary>
        internal static bool Known(string root)
        {
            return default !;
        }

        internal static void Store(string root, ServerProcessInfo? value)
        {
        }

        internal static void Clear()
        {
        }
    }

    /// <summary>
    /// True when the graceful command route may be used for this folder: a command transport exists, and the folder's game port is the one this client is
    /// connected to. <paramref name = "reason"/> names the first check that failed.
    /// </summary>
    public static bool GracefulAvailable(string? serverRoot, out string reason)
    {
        reason = default !;
        return default !;
    }

    /// <summary>
    /// The game port this folder's server listens on, from its <c>ServerHostSettings.json</c>
    /// (<c>-persistentDataPath</c> of the launch record first, then the install's own settings
    /// folders), or 0 when no settings file could be read.
    /// </summary>
    public static int HostPort(string serverRoot)
    {
        return default !;
    }

    internal static IReadOnlyList<string> HostSettingsCandidates(string serverRoot)
    {
        return default !;
    }

    /// <summary>Tests: the host-settings candidates a command line names.</summary>
    internal static IReadOnlyList<string> HostSettingsCandidatesFromArgs(IReadOnlyList<string> args)
    {
        return default !;
    }

    private static void AddPersistentDataCandidates(List<string> list, IReadOnlyList<string> args)
    {
    }

    /// <summary>
    /// Graceful stop: send a <see cref = "StopServerRequest"/> on Progenitor's own reliable event
    /// channel, then watch for the matching <see cref = "StopServerReply"/> and for the matched
    /// process to exit, for up to <see cref = "GracefulTimeoutSeconds"/>. Exit writes the launch
    /// record from the command line captured before the stop.
    ///
    /// <para>The reply is what this route gained in SERVERINST4: a refusal now <em>says so</em>
    /// (<see cref = "ServerStopState.NotAdmin"/>, <see cref = "ServerStopState.SaveTimeout"/>,
    /// <see cref = "ServerStopState.Failed"/>) instead of looking like silence, and only real silence
    /// ends at <see cref = "ServerStopState.ForcePrompt"/>. This route never kills anything: a named
    /// refusal is a stop that did not happen, not a reason to skip the save.</para>
    /// </summary>
    public static ServerStopOutcome Stop(string? serverRoot)
    {
        return default !;
    }

    /// <summary>
    /// A named refusal from the server. Each one is terminal: the server is still running, and the
    /// pane says which check failed rather than offering the kill as if nothing had answered.
    /// </summary>
    private static ServerStopOutcome Refused(StopReplyReason reason)
    {
        return default !;
    }

    private static void Report(ServerStopState state)
    {
    }

    /// <summary>Force stop: <c>Kill</c> on the process matched by full path inside the folder, then wait ≤ 10 s for exit.</summary>
    public static ServerStopOutcome ForceStop(string? serverRoot)
    {
        return default !;
    }

    public const string ReasonScanFailed = "The process list could not be read, so Progenitor can't tell whether that server is running.";
    public const string ReasonNoFreshRecord = "this stop did not read the server's command line, so its launch is unknown";
    public const string ReasonNotServerExe = "The launch record does not start that folder's own VRisingServer.exe.";
    public const string ReasonBadWorkingDirectory = "The launch record's working directory is outside that folder.";
    /// <summary>
    /// Start the folder's server from its launch record: exactly the recorded exe, arguments and working directory.
    /// Review M-c: one start at a time process-wide, and the process list is read now (never the cached answer), so a
    /// second press right after a start finds the new server.
    /// </summary>
    public static ServerStartOutcome Start(string? serverRoot)
    {
        return default !;
    }

    /// <summary>
    /// F30 and review M-a/M-b: start the server again after Progenitor's own stop, from the record that stop wrote
    /// (<paramref name = "record"/>, built from <paramref name = "stopped"/>, a process with a pid and a read command line).
    /// Waits for that process to exit (its handle, its full path re-matched), then needs two clean reads of the process
    /// list (a read error refuses) before it starts anything. Runs off the main thread; holds the start lock throughout,
    /// so Preferences' Start server cannot start a second server meanwhile.
    /// </summary>
    internal static ServerStartOutcome StartAgainAfterStop(string? serverRoot, ServerProcessInfo? stopped, ServerLaunchRecord? record, int exitWaitSeconds)
    {
        return default !;
    }

    /// <summary>The checks every start passes, then the start itself; the new process is stored in the cache.</summary>
    private static ServerStartOutcome StartCore(string root, ServerLaunchRecord record)
    {
        return default !;
    }

    /// <summary>Review M-d: <paramref name = "exe"/> is <c>&lt;root&gt;\VRisingServer.exe</c> after canonicalization.</summary>
    internal static bool IsFoldersServerExe(string root, string? exe)
    {
        return default !;
    }

    /// <summary>Test seam: wait for pid's exit (pid, full path, seconds) and say whether it exited. Null: the process handle.</summary>
    internal static Func<int, string, int, bool>? PidExitProbe { get; set; }

    /// <summary>
    /// Review M-b: wait on the stopped process itself. A pid that no longer exists, or that now belongs to another
    /// image (recycled), has exited; otherwise its handle is waited on.
    /// </summary>
    private static bool WaitForPidExit(int pid, string path, int seconds)
    {
        return default !;
    }

    /// <summary>
    /// Review M-b: one read of the process list now. False when it could not be read (an error, or a VRisingServer
    /// whose image path is unreadable), so "nothing seen" is never mistaken for "not running".
    /// </summary>
    /// <summary>Test seam: one read of the process list (root to (read ok, the process or null)). Null: the real scan.</summary>
    internal static Func<string, (bool Ok, ServerProcessInfo? Running)>? ScanProbe { get; set; }

    private static bool TryScanNow(string root, out ServerProcessInfo? running)
    {
        running = default !;
        return default !;
    }

    /// <summary>The command line a record replays, for the cache and the readback.</summary>
    internal static string JoinCommandLine(string exe, IReadOnlyList<string> args)
    {
        return default !;
    }

    /// <summary>Windows argument quoting (the inverse of <see cref = "ServerLaunchRecord.SplitCommandLine"/>).</summary>
    internal static string QuoteArgument(string? arg)
    {
        return default !;
    }

    /// <summary>
    /// Write the launch record for a process that has just exited. Best effort: a failed write is not a failed stop.
    /// Review M-a: a process whose command line could not be read never replaces a record that has arguments (that
    /// launch would lose its world and ports); the existing record stays and is returned.
    /// </summary>
    public static ServerLaunchRecord? WriteLaunchRecord(string serverRoot, ServerProcessInfo process)
    {
        return default !;
    }

    private static bool WaitForExit(string serverRoot, int seconds)
    {
        return default !;
    }

    private static void DefaultSleep(int ms)
    {
    }

    private static bool IsInside(string serverRoot, string path)
    {
        return default !;
    }

    private static DateTime Now()
    {
        return default !;
    }

    private static ServerProcessInfo? MatchByPath(string fullPath)
    {
        return default !;
    }

    // HOSTPROBE: QueryFullProcessImageName, not MainModule. MainModule walks the target's module
    // list (milliseconds per process) and this runs on the main thread from the join-flow
    // last-server recheck while a VRisingServer is up (for example a hosted private game).
    private static string SafePath(Process proc)
    {
        return default !;
    }

    // --- PEB decoding ---------------------------------------------------------------------------
    //
    // Offsets are x64 only; the dedicated server is x64 and a 32-bit target is refused rather than
    // read with the wrong strides. They are constants here, and unit-tested against a byte fixture,
    // so a mis-decode shows up in the suite instead of as an empty launch record on a live stop.
    /// <summary>x64 <c>PEB.ProcessParameters</c>.</summary>
    internal const int PebProcessParametersOffset = 0x20;
    /// <summary>x64 <c>PROCESS_BASIC_INFORMATION.PebBaseAddress</c>.</summary>
    internal const int ProcessBasicInformationPebOffset = 0x08;
    /// <summary>x64 <c>RTL_USER_PROCESS_PARAMETERS.CurrentDirectory.DosPath</c> (the CURDIR's first field).</summary>
    internal const int CurrentDirectoryDosPathOffset = 0x38;
    /// <summary>x64 <c>RTL_USER_PROCESS_PARAMETERS.CommandLine</c>.</summary>
    internal const int CommandLineOffset = 0x70;
    /// <summary>Bytes of an x64 <c>UNICODE_STRING</c>: two USHORTs, four bytes of padding, an 8-byte pointer.</summary>
    internal const int UnicodeStringBytes = 16;
    /// <summary>
    /// Decode one x64 <c>UNICODE_STRING</c> out of a copied buffer:
    /// <c>USHORT Length; USHORT MaximumLength; ULONG (padding); PWSTR Buffer;</c> — the padding is
    /// the reason <c>Buffer</c> is at +8 and not at +4, and getting that wrong reads half a pointer.
    /// <paramref name = "byteLength"/> is <c>Length</c> in bytes, not characters. False when the
    /// buffer is too short, the length is odd (a UTF-16 string cannot be), or the pointer is null
    /// with a non-zero length.
    /// </summary>
    internal static bool TryDecodeUnicodeString(ReadOnlySpan<byte> buffer, int offset, out int byteLength, out ulong address)
    {
        byteLength = default !;
        address = default !;
        return default !;
    }

    /// <summary>
    /// Decode <paramref name = "byteLength"/> bytes of little-endian UTF-16 out of
    /// <paramref name = "bytes"/>, stopping at the first NUL so a buffer whose <c>Length</c> counts a
    /// terminator does not carry it into the argument vector.
    /// </summary>
    internal static string DecodeWideString(ReadOnlySpan<byte> bytes, int byteLength)
    {
        return default !;
    }

    /// <summary>Read an x64 pointer out of a copied buffer.</summary>
    internal static bool TryReadPointer(ReadOnlySpan<byte> buffer, int offset, out ulong address)
    {
        address = default !;
        return default !;
    }

    private static bool KillMatched(string serverRoot, ServerProcessInfo process)
    {
        return default !;
    }

    /// <summary>
    /// Review L-b (2026-10-08): the server gets its own console, minimized and not activated (SW_SHOWMINNOACTIVE, as
    /// <c>tools/test-server.ps1</c> starts it), so it neither shares the client's BepInEx console nor takes focus.
    /// </summary>
    internal const short ShowMinNoActive = 7;
    internal const uint CreateNewConsole = 0x00000010;
    internal const uint CreateUnicodeEnvironment = 0x00000400;
    internal const uint CreateBreakawayFromJob = 0x01000000;
    /// <summary>The dedicated server's Steam app id.</summary>
    internal const string ServerSteamAppId = "1604030";
    /// <summary>
    /// Review L2 (2026-10-08): the client's Steam variables name the game's app (and its overlay); the server gets its own
    /// <c>SteamAppId</c> and none of the client's game ids.
    /// </summary>
    internal static void CleanSteamEnvironment(IDictionary<string, string?> environment)
    {
    }

    private const int StartfUseShowWindow = 0x00000001;
    private static int StartProcess(ServerLaunchRecord record)
    {
        return default !;
    }

    /// <summary>A Unicode environment block: <c>name=value\0</c> per variable, sorted by name, ending in an extra <c>\0</c>.</summary>
    internal static string EnvironmentBlock(IDictionary<string, string?> env)
    {
        return default !;
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private struct StartupInfoW
    {
        public int cb;
        public IntPtr lpReserved;
        public IntPtr lpDesktop;
        public IntPtr lpTitle;
        public int dwX;
        public int dwY;
        public int dwXSize;
        public int dwYSize;
        public int dwXCountChars;
        public int dwYCountChars;
        public int dwFillAttribute;
        public int dwFlags;
        public short wShowWindow;
        public short cbReserved2;
        public IntPtr lpReserved2;
        public IntPtr hStdInput;
        public IntPtr hStdOutput;
        public IntPtr hStdError;
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct ProcessInformation
    {
        public IntPtr hProcess;
        public IntPtr hThread;
        public int dwProcessId;
        public int dwThreadId;
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode, EntryPoint = "CreateProcessW")]
    private static extern bool CreateProcessW(string? applicationName, StringBuilder commandLine, IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint creationFlags, IntPtr environment, string? currentDirectory, ref StartupInfoW startupInfo, out ProcessInformation processInformation);
    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);
    /// <summary>Remove every <c>DOORSTOP_*</c> variable from a child's environment so Doorstop injects afresh. Returns the removed names.</summary>
    internal static IReadOnlyList<string> StripDoorstopEnvironment(IDictionary<string, string?> environment)
    {
        return default !;
    }
}

/// <summary>
/// Server side of the graceful stop. The command saves the world through the caller-supplied
/// save path and quits only after that save reports success; a failed save replies with the
/// reason and the process keeps running.
/// </summary>
internal static class ServerStopCommand
{
    public const string DeniedReply = "Only an admin can stop the server.";
    public const string SaveFailedPrefix = "World save failed, so the server is still running: ";
    public const string SavingReply = "Saving the world before stopping…";
    public const string StoppingReply = "World saved. Stopping the server.";
    public const string NoSaveReply = "No world save path is available on this process.";
    /// <summary>
    /// SERVERINST4: the save was accepted but no save file appeared within the confirmation window,
    /// so nothing quit. The world the operator asked to keep is the reason this is not a quit.
    /// </summary>
    public const string SaveTimeoutReply = "The world save was triggered but no save file appeared within " + "15 seconds, so the server is still running.";
    /// <summary>Server seam: trigger the world save, returning null when it was accepted or the reason it was not.</summary>
    internal static Func<string?>? SaveWorld { get; set; }
    /// <summary>
    /// Server seam, SERVERINST4: sample the save folder <b>before</b> the trigger and return the
    /// predicate that says whether the save has since landed. Null means completion is not
    /// observable on this process, and the quit then follows acceptance as it did before.
    /// </summary>
    internal static Func<Func<bool>>? SaveWatch { get; set; }
    /// <summary>
    /// Server seam, SERVERINST4: run an action after a delay, on the main thread. Production is
    /// <c>MainThread.PostDelayed</c>. This is why the confirmation is <em>not</em> a blocking wait:
    /// the queued <c>SavePersistentDataEvent</c> is serialized by a system on a later frame, so a
    /// loop that held this frame would wait for a save it was itself preventing.
    /// </summary>
    internal static Action<double, Action>? Schedule { get; set; }
    /// <summary>Server seam: quit on the next frame. Production is <c>UnityEngine.Application.Quit()</c> scheduled on the frame ticker.</summary>
    internal static Action? QuitNextFrame { get; set; }
    internal static Func<DateTime>? ClockUtc { get; set; }

    internal static void ResetForTests()
    {
    }

    /// <summary>
    /// Runs the command. Returns true when the quit was scheduled or the confirmation wait started.
    /// Non-admins are denied without touching the save path; a save that fails never reaches the
    /// quit.
    /// </summary>
    public static bool Execute(bool isAdmin, Action<string> reply)
    {
        return default !;
    }

    /// <summary>
    /// The same path with a structured failure channel, so the wire reply can name <em>which</em>
    /// check refused instead of shipping a sentence the client has to parse.
    /// <paramref name = "failed"/> is called at most once, and only on a path that does not quit.
    /// </summary>
    public static bool Execute(bool isAdmin, Action<string> reply, Action<StopReplyReason>? failed)
    {
        return default !;
    }

    /// <summary>
    /// Poll the save folder off-frame until the save lands, then quit. On
    /// <see cref = "Persistence.WorldSaveTrigger.SaveConfirmTimeoutSeconds"/> of no advance the server
    /// keeps running and the client is told <see cref = "StopReplyReason.SaveTimeout"/>: an unsaved
    /// quit is the one outcome this route exists to prevent.
    /// </summary>
    private static void ConfirmThenQuit(Func<bool> landed, Action quit, Action<string> reply, Action<StopReplyReason>? failed, Action<double, Action> schedule)
    {
    }

    private static DateTime Now()
    {
        return default !;
    }
}
