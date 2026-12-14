using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Progenitor.Networking;
/// <summary>
/// JOINFLOW2: the server a join went to, as the rejoin needs it: the address, port and transport the game's
/// own <c>LaunchGame</c> used (Bootstrap's connect record), the server's name and operator key, and whether
/// the join used a password (whether — never the password).
/// </summary>
internal sealed class JoinTarget
{
    public const string ProtocolSteamIPv4 = "SteamIPv4";
    public const string ProtocolLidgren = "Lidgren";
    public string Address { get; set; }
    public int Port { get; set; }
    /// <summary><c>SteamIPv4</c> or <c>Lidgren</c>; anything else cannot be rejoined.</summary>
    public string Protocol { get; set; }
    public string ServerName { get; set; }
    public string Fingerprint { get; set; }
    /// <summary>The join used a password: the rejoin asks for it again and never stores it.</summary>
    public bool NeedsPassword { get; set; }
    /// <summary>A private game this client hosts: restarting ends it, so no rejoin is offered.</summary>
    public bool HostedByThisClient { get; set; }
    /// <summary>
    /// SERVEREMPTY1: connect through the game's own password prompt (<c>GameHelper.LaunchPasswordProtectedGame</c>, which
    /// opens <c>Join_PasswordView</c>) instead of connecting at once. Set for the Server tab's Last server Join of a server
    /// that was joined with a password; the password is typed there (or filled by a mod such as RetainedPassword), never
    /// stored by Progenitor.
    /// </summary>
    public bool PromptForPassword { get; set; }
    /// <summary>
    /// JOINPW1: connect without a password first, and open the game's own password prompt (as
    /// <see cref = "PromptForPassword"/> does) only when the server refuses that connect with <c>IncorrectPassword</c>. Set
    /// for the Server tab's Last server Join: the record's <c>needsPassword</c> is a hint, never the decision.
    /// </summary>
    public bool PromptOnPasswordRefusal { get; set; }

    /// <summary>The transport's canonical spelling, or empty when it is not one the rejoin can use.</summary>
    public static string CanonicalProtocol(string? protocol)
    {
        return default !;
    }

    /// <summary>An address and port the game can connect to again with a known transport.</summary>
    public bool CanReconnect => default !;
    /// <summary><c>1.2.3.4:9876</c>.</summary>
    public string Endpoint => default !;
}

/// <summary>One installed row the rejoin record remembers (for the after-relaunch summary).</summary>
internal sealed class RejoinRow
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Package { get; set; }
    public string Version { get; set; }
    public bool Required { get; set; }
    /// <summary>
    /// <c>loaded</c>, <c>after-restart</c>, <c>failed</c>, <c>refused</c>, or <c>server-must-update</c>; for a required row
    /// the batch did not touch <c>ready</c> or <c>missing</c>; JOINTURNON: <c>turned-on</c> (the player's turned-off copy was
    /// switched on for the next start; <see cref = "Version"/> is that copy's) or <c>turned-off</c> (still off).
    /// </summary>
    public string Result { get; set; }
}

/// <summary>
/// JOINFLOW2: <c>BepInEx/config/progenitor-rejoin.json</c> — written just before "Restart and rejoin" quits the
/// game, read once at the next start when the main menu is ready. It holds where to reconnect and what was
/// installed, and <b>never</b> a password: the type has no field for one, and the reader ignores any.
/// </summary>
internal sealed class RejoinRecord
{
    public const int Schema = 1;
    public string Address { get; set; }
    public int Port { get; set; }
    public string Protocol { get; set; }
    public string ServerName { get; set; }
    public string Fingerprint { get; set; }
    /// <summary>The server asked for a password when it was joined (never the password itself).</summary>
    public bool NeedsPassword { get; set; }
    /// <summary>When the record was written (ISO UTC).</summary>
    public string Created { get; set; }
    /// <summary>Set when a start picked the record up, so a second start never uses it again.</summary>
    public bool Used { get; set; }
    /// <summary>
    /// Written by the bridge's dry run (nothing quit): a start leaves it alone; only <c>join_ui rejoin_now</c>
    /// picks it up.
    /// </summary>
    public bool DryRun { get; set; }
    /// <summary>
    /// REJOINSELF1: the game process that wrote the record (<see cref = "RejoinStore.ProcessStamp"/>: its id and start
    /// time). A start pickup in that same process leaves the record alone, so only the relaunched game uses it. Empty in
    /// records written before this field existed: they are picked up as before.
    /// </summary>
    public string Writer { get; set; }
    public List<RejoinRow> Rows { get; set; }

    public const string KindDedicated = "dedicated";
    public const string KindHosted = "hosted";
    /// <summary>INSTALLRESTART1: <c>dedicated</c> (a server to dial again; the default and every older record) or <c>hosted</c>.</summary>
    public string Kind { get; set; }
    /// <summary>INSTALLRESTART1: the hosted save to resume (its name as the title screen's Continue shows it); empty for a server.</summary>
    public string Save { get; set; }
    public bool IsHosted => default !;

    /// <summary>
    /// The server to dial. INSTALLRESTART1: a server joined with a password goes through the game's own password prompt
    /// (<see cref = "JoinTarget.PromptForPassword"/>, as the Server tab's Last server Join does), where RetainedPassword or the
    /// player fills it; Progenitor never stores it.
    /// </summary>
    public JoinTarget ToTarget()
    {
        return default !;
    }

    /// <summary>A record a start can act on: a hosted save with a name, or a server with an address, port and transport.</summary>
    public bool Usable => default !;

    public static RejoinRecord From(JoinTarget target, IEnumerable<RejoinRow> rows, DateTime nowUtc)
    {
        return default !;
    }

    /// <summary>The JSON on disk: sorted keys, plain values. There is no password key.</summary>
    public string ToJson()
    {
        return default !;
    }

    /// <summary>Parse; false (and null) for anything that is not a record of this schema. Unknown keys are ignored.</summary>
    public static bool TryParse(string? json, out RejoinRecord? record)
    {
        record = default !;
        return default !;
    }

    private static string Str(JsonElement el, string name)
    {
        return default !;
    }

    private static bool Bool(JsonElement el, string name)
    {
        return default !;
    }
}

/// <summary>What a start found in <c>progenitor-rejoin.json</c>.</summary>
internal enum RejoinPickup
{
    /// <summary>No record.</summary>
    None = 0,
    /// <summary>A fresh, unused record: rejoin now (it is marked used first).</summary>
    Rejoin = 1,
    /// <summary>Older than <see cref = "RejoinStore.MaxAge"/>: deleted, ignored.</summary>
    Expired = 2,
    /// <summary>A start already picked it up: deleted, ignored.</summary>
    AlreadyUsed = 3,
    /// <summary>Not a record (malformed, another schema, no address): deleted, ignored.</summary>
    Invalid = 4,
    /// <summary>
    /// REJOINSELF1: written by this same game process (it is restarting): left on disk untouched, neither marked used
    /// nor deleted, for the relaunched game to pick up.
    /// </summary>
    OwnProcess = 5,
}

/// <summary>
/// JOINFLOW2: the rejoin record's file rules, game-free. Written atomically; picked up once — a fresh record
/// is marked <c>used</c> on disk before it is acted on, so a crash during the rejoin never loops; a record
/// older than <see cref = "MaxAge"/> (or one written in the future by a wrong clock, beyond a minute) is
/// deleted unread.
/// </summary>
internal static class RejoinStore
{
    public const string FileName = "progenitor-rejoin.json";
    public const int MaxRows = 64;
    public const int MaxBytes = 64 * 1024;
    public static readonly TimeSpan MaxAge;
    private static readonly TimeSpan FutureSkew;
    public static void Write(string path, RejoinRecord record)
    {
    }

    /// <summary>The record on disk without changing it (readback), or null.</summary>
    public static RejoinRecord? Peek(string path)
    {
        return default !;
    }

    /// <summary>
    /// REJOINSELF1: this game process, as <c>&lt;process id&gt;:&lt;start time, UTC ticks&gt;</c> (a reused id never
    /// matches). It is the same for every Core generation of one process, since it comes from the process itself.
    /// Tests replace it to stand in for a relaunched game.
    /// </summary>
    internal static Func<string> ProcessStamp { get; set; }

    private static string? _currentStamp;
    internal static string CurrentProcessStamp()
    {
        return default !;
    }

    /// <summary>The record was written by <paramref name = "process"/> (an empty stamp on either side never matches).</summary>
    public static bool WrittenBy(RejoinRecord r, string? process)
    {
        return default !;
    }

    /// <summary>
    /// Take the record for this start: <see cref = "RejoinPickup.Rejoin"/> with the record (now marked used on
    /// disk), or why it was ignored (and deleted). REJOINSELF1: with <paramref name = "ownProcess"/> (the start pickup
    /// passes <see cref = "ProcessStamp"/>), a record that process wrote answers <see cref = "RejoinPickup.OwnProcess"/>
    /// and stays on disk unchanged; null skips that check (the bridge's <c>rejoin_now</c>). Never throws.
    /// </summary>
    public static RejoinPickup Take(string path, DateTime nowUtc, out RejoinRecord? record, string? ownProcess = null)
    {
        record = default !;
        return default !;
    }

    /// <summary>The age and use rules alone.</summary>
    public static RejoinPickup Judge(RejoinRecord r, DateTime nowUtc)
    {
        return default !;
    }

    public static bool Delete(string path)
    {
        return default !;
    }

    public static string PickupName(RejoinPickup p)
    {
        return default !;
    }
}

/// <summary>How "Restart and rejoin" can bring the game back.</summary>
internal enum RelaunchMode
{
    /// <summary>A detached relauncher waits for this process to exit, then asks Steam to start V Rising.</summary>
    Automatic = 0,
    /// <summary>The game closes; the player starts it again (the record still reconnects them).</summary>
    Manual = 1,
}

/// <summary>
/// JOINFLOW2: the relauncher — the one place a process is started for "Restart and rejoin". It is the inbox
/// Windows PowerShell with an inline command (no new executable, no script file, no encoded command), started
/// detached and hidden. It waits for this exact process (its id and start time, so a reused id is never waited
/// on), lets Steam notice the exit, and asks Steam to start the game once through <c>steam://run/1604030</c>
/// (the way <c>tools/launch-client.ps1</c> does). It asks a second time only when no process with this game's
/// executable path appeared, so two copies never start; and it never starts the game while this one is still
/// running (it gives up after <see cref = "WaitSeconds"/>).
/// </summary>
internal static class RelaunchCommand
{
    /// <summary>
    /// The broker's one-line script: it asks Windows (<c>Win32_Process.Create</c>, hidden window) to create the helper
    /// from <paramref name = "fileName"/> and <paramref name = "arguments"/>, prints the helper's process id and exits 0
    /// (exit 1 with the reason on standard error). It travels on the broker's command line, which Windows passes as
    /// Unicode, so a non-ASCII install path arrives intact; it contains no double quote (the helper's command line
    /// gets its double quotes from <c>[char]34</c>), so <see cref = "Arguments"/> can wrap it exactly.
    /// </summary>
    internal static string BrokerScript(string fileName, string arguments)
    {
        return default !;
    }

    /// <summary>The broker's <c>powershell.exe</c> arguments (<see cref = "BrokerScript"/> as an inline command).</summary>
    internal static string BrokerArguments(string fileName, string arguments)
    {
        return default !;
    }

    /// <summary>How long the game waits for the broker's answer before it kills the broker and reports a manual start.</summary>
    public const int BrokerTimeoutSeconds = 15;
    /// <summary>The restart log keeps at most this many lines: the helper trims it when it starts, leaving room for its run.</summary>
    public const int LogMaxLines = 200;
    // The most lines one restart adds (the helper's steps and the game's broker line).
    private const int LogLinesPerRun = 8;
    // A PowerShell expression for a string that may contain double quotes: single-quoted pieces joined by [char]34.
    private static string QuoteWithDoubleQuotes(string value)
    {
        return default !;
    }

    public const string SteamRunUrl = "steam://run/1604030";
    /// <summary>How long the relauncher waits for the old process to exit.</summary>
    public const int WaitSeconds = 180;
    /// <summary>Steam keeps an app "running" for a few seconds after it exits (seen live 2026-09-12).</summary>
    public const int SettleSeconds = 8;
    /// <summary>Maximum additional wait for Steam to release the previous game session.</summary>
    public const int SteamExitSeconds = 180;
    /// <summary>
    /// How long it watches for the new process before asking Steam once more. A slow Steam start took more than 30 s
    /// (2026-10-09), and a second ask while the first launch was still starting made Steam show "Game already running".
    /// </summary>
    public const int AppearSeconds = 90;
    /// <summary>Steam's own record that it is running or launching the app (<c>Running</c> = 1).</summary>
    public const string SteamAppKey = @"HKCU:\Software\Valve\Steam\Apps\1604030";
    /// <summary>The PowerShell script (one line): wait, settle, start once, re-ask only if nothing appeared.</summary>
    public static string Script(int pid, long startTicksUtc, string gameExePath, string url = SteamRunUrl, string? logPath = null)
    {
        return default !;
    }

    /// <summary>
    /// The arguments for <c>powershell.exe</c>. The script contains no double quote (paths cannot, and every
    /// string in it is single-quoted with <c>'</c> doubled), so wrapping it in one pair of double quotes is
    /// exact under the Windows command-line rules.
    /// </summary>
    public static string Arguments(string script)
    {
        return default !;
    }

    /// <summary>The inbox Windows PowerShell under <paramref name = "systemDirectory"/> (<c>C:\Windows\System32</c>).</summary>
    public static string PowerShellPath(string systemDirectory)
    {
        return default !;
    }

    /// <summary>A PowerShell single-quoted string literal: <c>'</c> doubled, nothing else special.</summary>
    internal static string Quote(string value)
    {
        return default !;
    }

    /// <summary>
    /// Automatic when Steam is running and handles <c>steam://</c> and PowerShell is there; else Manual (the
    /// game still quits, after saying "Start it again and Progenitor will reconnect you").
    /// </summary>
    public static RelaunchMode Decide(bool steamUrlHandler, bool steamRunning, bool powerShellPresent)
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: the after-relaunch summary (step 4), from the record and what this start loaded.</summary>
internal sealed class RejoinSummary
{
    public int RequiredReady { get; set; }
    public int RequiredTotal { get; set; }
    public int RecommendedAdded { get; set; }
    /// <summary>One line per required row: name and <c>Ready</c>, <c>Still missing</c> or <c>Server must update</c>.</summary>
    public List<KeyValuePair<string, string>> Required { get; }

    /// <summary>
    /// Build from the record's rows: a required row is Ready when this start runs the version it needed
    /// (part by part equal), Server must update when the record says so, else Still missing; a recommended row
    /// counts as added when this start runs it.
    /// </summary>
    public static RejoinSummary From(RejoinRecord record, Func<string, string?> loadedVersionOf)
    {
        return default !;
    }

    /// <summary>
    /// The same from the join screens' data once the join answered: every required row of the page model
    /// (Ready, Server must update when this client is ahead with nothing to install, else Still missing), and the
    /// recommended rows of the record this start runs.
    /// </summary>
    public static RejoinSummary FromModel(JoinPageModel model, RejoinRecord? record, Func<string, string?> loadedVersionOf)
    {
        return default !;
    }

    /// <summary><c>After the restart: 2 of 3 required mods ready.</c></summary>
    public string Line(bool afterRestart)
    {
        return default !;
    }
}

/// <summary>JOINFLOW2: the live side the reconnect drives (tests supply a fake).</summary>
internal interface IJoinConnectHost
{
    /// <summary>A client world exists (in a game, or on its way in or out).</summary>
    bool WorldExists { get; }

    /// <summary>No client world, the title view on show: a connect can start.</summary>
    bool MainMenuReady { get; }

    /// <summary>In the world and the handshake answered ok.</summary>
    bool JoinedOk { get; }

    /// <summary>The game's own Leave (the production ExitGame view).</summary>
    void RequestLeave();
    /// <summary>Back to the title view when no world is left but the menu is not on show (the disconnect screen).</summary>
    void RequestMainMenu();
    /// <summary>Connect to <paramref name = "target"/> the way the dev bridge's <c>connect</c> does (<c>GameHelper.LaunchGame</c>).</summary>
    bool Launch(JoinTarget target, out string error);
    /// <summary>
    /// SERVEREMPTY1: open the game's own password prompt for <paramref name = "target"/> (<c>GameHelper.LaunchPasswordProtectedGame</c>);
    /// the game connects once the player confirms it. False with the reason when it cannot.
    /// </summary>
    bool LaunchPasswordPrompt(JoinTarget target, out string error)
    {
        error = default !;
        return default !;
    }

    /// <summary>
    /// Live 2026-10-05: the game's own connect failed (its client is in the error state: the loading screen's
    /// <c>Error: Connection timed out</c>). <paramref name = "reasonName"/> is the game's
    /// <c>ConnectionStatusChangeReason</c> by name (<c>Timeout</c>, <c>IncorrectPassword</c>; words come from
    /// <see cref = "JoinText.ConnectFailureWords"/>); <paramref name = "kicked"/> when the server disconnected the client (a
    /// refusal, whose own screens follow).
    /// </summary>
    bool TryConnectFailure(out string reasonName, out bool kicked)
    {
        reasonName = default !;
        kicked = default !;
        return default !;
    }

    /// <summary>
    /// INSTALLRESTART1: the title screen's Continue caption (<c>MainMenuNewView._ContinueText</c>: the newest hosted save's
    /// server name, or the newest server's), or null when it cannot be read.
    /// </summary>
    string? ContinueText => default !;

    /// <summary>
    /// INSTALLRESTART1: press the title screen's Continue (<c>MainMenuNewView.ContinueButton_OnClick</c>, the production
    /// path that hosts the newest save through <c>HostGame</c>). False with the reason when it cannot.
    /// </summary>
    bool PressContinue(out string error)
    {
        error = default !;
        return default !;
    }
}

/// <summary>
/// JOINFLOW2: Join now and the after-relaunch rejoin, game-free. Leaves the server (or the disconnect screen)
/// for the main menu, then connects to the same address, port and transport, and watches the join: joined when
/// the world is up and the handshake said ok, failed when it was refused or nothing happened in time.
/// </summary>
internal sealed class JoinReconnect
{
    public const double LeaveTimeoutSeconds = 30;
    public const double ConnectTimeoutSeconds = 120;
    /// <summary>A kick waits this long for the refusal's own screens before the page says it failed.</summary>
    public const double KickGraceSeconds = 3;
    private readonly IJoinConnectHost _host;
    private bool _sawConnectUnderway;
    private double _failureSeenAt;
    private double _phaseStart;
    private bool _leaveRequested;
    private bool _menuRequested;
    private bool _cancelLeaveRequested;
    public JoinReconnect(JoinTarget target, IJoinConnectHost host, double now, JoinTarget? fallback = null)
    {
    }

    /// <summary>The address being connected to now (LOCALREJOIN1: the loopback first, then the original as the fallback).</summary>
    public JoinTarget Target { get; private set; }

    private JoinTarget? _fallback;
    /// <summary>LOCALREJOIN1: the first address failed and the reconnect moved on to the original one.</summary>
    public bool UsedFallback { get; private set; }
    /// <summary>LOCALREJOIN1: why the first address was given up (empty unless <see cref = "UsedFallback"/>).</summary>
    public string FallbackReason { get; private set; }
    /// <summary>
    /// <c>leaving</c>, <c>connecting</c>, <c>joined</c>, <c>failed</c>, <c>canceled</c>; and <c>prompted</c> when the game's own
    /// password prompt took over (<see cref = "JoinTarget.PromptForPassword"/>): the game connects from there.
    /// </summary>
    public string Phase { get; private set; }
    public string Error { get; private set; }
    /// <summary><c>LaunchGame</c> was called.</summary>
    public bool Launched { get; private set; }
    public bool Canceled { get; private set; }
    public bool Finished => default !;

    /// <summary>The game's reason name for <c>IncorrectPassword</c>, the server's refusal of a connect without its password.</summary>
    public const string IncorrectPasswordReason = "IncorrectPassword";
    /// <summary>
    /// JOINPW1: the server refused the connect without a password (<see cref = "JoinTarget.PromptOnPasswordRefusal"/>); the
    /// reconnect went back to the title view to open the game's password prompt.
    /// </summary>
    public bool PasswordRefused { get; private set; }

    private bool _passwordRefusalTaken;
    /// <summary>True once, after <see cref = "PasswordRefused"/> was set: the caller notes the refusal (the last-server hint).</summary>
    public bool TakePasswordRefusal()
    {
        return default !;
    }

    /// <summary>A canceled connect still has a world to leave.</summary>
    public bool NeedsTicking => default !;

    /// <summary>The progress bar: leaving 10, connecting 30 rising to 90, joined 100.</summary>
    public int Progress(double now)
    {
        return default !;
    }

    public void Tick(double now)
    {
    }

    /// <summary>The join this connect started was refused (its screens take over).</summary>
    public void Refused()
    {
    }

    /// <summary>F22 review (M2): the connect failed with no answer from any server (a timeout, no connection).</summary>
    public bool NoServerAnswered { get; private set; }

    public void Cancel()
    {
    }

    /// <summary>
    /// LOCALREJOIN1 review: the game's connect failures that mean no server answered (the only ones the fallback address
    /// is tried for): <c>Timeout</c>, <c>FailedToEstablishConnection</c>, <c>Unknown</c>, <c>ClientError</c>, or no reason.
    /// </summary>
    internal static bool NoAnswer(string? reasonName)
    {
        return default !;
    }

    /// <summary>
    /// LOCALREJOIN1: the connect to the first address failed without an answer from the server: start over (leave the
    /// failed connect for the title view, then connect) at the fallback address, once. False when there is none.
    /// </summary>
    private bool FallBack(string why, double now)
    {
        return default !;
    }

    private void Fail(string why)
    {
    }

    private static void Try(Action a)
    {
    }
}
