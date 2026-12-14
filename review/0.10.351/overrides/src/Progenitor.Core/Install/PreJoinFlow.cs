using System;
using System.Collections.Generic;

namespace Progenitor.Install;
/// <summary>What the pre-join flow asks of the game (live: <c>PreJoinGate</c>; tests: a fake).</summary>
internal interface IPreJoinHost
{
    /// <summary>
    /// Show one dialog. <paramref name = "dropped"/> runs when the dialog goes away without an answer (another dialog took
    /// the screen, its panel was hidden, Core unloaded). False when no dialog could open.
    /// </summary>
    bool Ask(PreJoinQuestion question, Action<string> answered, Action dropped);
    /// <summary>Launch the held join again, unchanged (the gate lets this one call through).</summary>
    void Launch(object connect, string why);
    /// <summary>Restart the game and join this server after it starts (the restart bar's restart and rejoin). False when it cannot.</summary>
    bool RestartAndJoin(object connect, out string error);
    /// <summary>Can <see cref = "RestartAndJoin"/> join this server again after a restart (an address join without a password).</summary>
    bool CanRestartAndJoin(object connect);
    /// <summary>Start the update runner on these packages; <c>done</c> runs on the main thread.</summary>
    bool BeginUpdate(IReadOnlyList<string> packages, Action<IReadOnlyList<PreparedUpdate>, UpdateRunEnd> done, out string message);
    /// <summary>Wait until every listed hot update is the loaded image (or the window passes); the bool says whether all were.</summary>
    void WaitLoaded(IReadOnlyList<HotWrite> writes, Action<bool, string> then);
    void Log(string line);
    /// <summary>Review H1: an update is being downloaded or written (an automatic pass included); a join waits for it.</summary>
    bool UpdateWriting => default !;

    /// <summary>Run <paramref name = "action"/> on the main thread after <paramref name = "seconds"/>.</summary>
    void After(double seconds, Action action)
    {
    }
}

/// <summary>A hot-written plugin to wait for: the reloader must report this image (sha256) loaded for this plugin id.</summary>
internal readonly struct HotWrite
{
    public HotWrite(string pluginId, string path, string name, string sha256 = "")
    {
    }

    public string PluginId { get; }
    public string Path { get; }
    public string Name { get; }
    /// <summary>AUTOUPDATE2: the image expected (known before the file is placed), or empty to read it from <see cref = "Path"/>.</summary>
    public string Sha256 { get; }
}

/// <summary>How a runner batch ended for the caller.</summary>
internal enum UpdateRunEnd
{
    /// <summary>Written (each member's outcome says loaded / restart / failed).</summary>
    Applied = 0,
    /// <summary>The player cancelled the runner's own confirmation (a new dependency asked first).</summary>
    Cancelled = 1,
    /// <summary>Nothing could be prepared (every package refused).</summary>
    NothingPrepared = 2,
}

/// <summary>One dialog the flow shows. Answers are button keys: <see cref = "PreJoinFlow.KeyMain"/>, <see cref = "PreJoinFlow.KeyExtra"/>, <see cref = "PreJoinFlow.KeyCancel"/>.</summary>
internal sealed class PreJoinQuestion
{
    public string Kind { get; set; }
    public string Title { get; set; }
    public string Body { get; set; }
    public string Note { get; set; }
    public string MainCaption { get; set; }
    /// <summary>A third button, or empty.</summary>
    public string ExtraCaption { get; set; }
    public string CancelCaption { get; set; }
    public string Key { get; set; }
}

/// <summary>
/// AUTOUPDATE1 (decision 2), review fixes 2026-10-09: the pre-join prompt's state machine, game-free. A join is held
/// only while one of this flow's dialogs is open or its update runs; every way a dialog can end releases or moves the
/// hold, and a new launch that finds a hold with neither replaces it (a stale hold is never left blocking joins).
///
/// <para>Paths: <b>Update first</b> runs the updater (no second confirmation, but a new dependency still asks first;
/// cancelling that returns to the prompt); hot updates are waited for until the reloader reports the new image loaded,
/// then the join is launched; an update that needs a restart asks <b>Restart and join</b> / <b>Join with the current
/// version</b> / <b>Cancel</b>; a failure asks <b>Join anyway</b> / <b>Cancel</b>. <b>Cancel</b> and a dropped dialog
/// launch nothing.</para>
/// </summary>
internal sealed class PreJoinFlow
{
    public const string KeyMain = "main";
    public const string KeyExtra = "extra";
    public const string KeyCancel = "cancel";
    public const string KindPrompt = "prejoin-updates";
    public const string KindRestart = "prejoin-restart";
    public const string KindFailed = "prejoin-failed";
    public const string KindNotLoaded = "prejoin-not-loaded";
    /// <summary>Review H1: how long a join waits for a running update before it goes on anyway (fail open).</summary>
    public const double RunnerWaitSeconds = 60;
    private const double RunnerPollSeconds = 0.25;
    private readonly IPreJoinHost _host;
    private readonly HashSet<string> _dismissed;
    private object? _held;
    private string _heldKey;
    private PreJoinDecision? _decision;
    private int _token;
    public PreJoinFlow(IPreJoinHost host)
    {
    }

    /// <summary><c>idle</c>, <c>asking</c> (a dialog is open), <c>updating</c> (the runner or the load wait is running).</summary>
    public string State { get; private set; }
    /// <summary>The open dialog's kind while <see cref = "State"/> is <c>asking</c>.</summary>
    public string Asking { get; private set; }
    public bool Holding => default !;
    public string HeldKey => default !;
    public string LastResult { get; private set; }
    public ICollection<string> Dismissed => default !;
    public PreJoinDecision? LastDecision => default !;

    /// <summary>
    /// A join is about to launch (inside <c>LaunchGame</c>). True lets it run; false holds it. A hold whose dialog is gone
    /// and whose update is not running is stale and is replaced by this launch.
    /// </summary>
    public bool OnLaunch(object connect, string key, Func<PreJoinDecision> decide)
    {
        return default !;
    }

    /// <summary>Poll until no update is being written (or the wait ends), then <paramref name = "then"/>; a newer hold cancels it.</summary>
    private void WaitForRunner(int token, double waited, Action then)
    {
    }

    /// <summary>The held join after the wait: the prompt when there is something to offer, else the join itself.</summary>
    private void DecideHeld(Func<PreJoinDecision> decide)
    {
    }

    private bool AskPrompt()
    {
        return default !;
    }

    /// <summary>Show a dialog; on any answer run <paramref name = "answered"/>; a dropped dialog releases the hold.</summary>
    private bool AskOrRelease(PreJoinQuestion q, Action<string> answered)
    {
        return default !;
    }

    private void UpdateFirst()
    {
    }

    private void AfterUpdate(IReadOnlyList<PreparedUpdate> prepared, UpdateRunEnd end)
    {
    }

    private void AskFailed(string body)
    {
    }

    private void AskNotLoaded(string body)
    {
    }

    private void AskRestart(string body)
    {
    }

    private void Relaunch(string why)
    {
    }

    /// <summary>Drop the hold without launching (Cancel, a dropped dialog, a stale hold).</summary>
    public void Release(string why)
    {
    }

    private void ClearHold(string why)
    {
    }

    /// <summary>Core unload: a held join is dropped (announced), never launched by a dead generation.</summary>
    public void Unload()
    {
    }

    public int ForgetDismissed()
    {
        return default !;
    }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}
