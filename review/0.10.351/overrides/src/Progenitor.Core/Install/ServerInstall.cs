using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Progenitor.Install;
/// <summary>The client's own current Progenitor image: the only install source. Never a download.</summary>
internal sealed class ServerInstallSource
{
    public ServerInstallSource(string bootstrapPath, string corePath, string version)
    {
    }

    public string BootstrapPath { get; }
    public string CorePath { get; }
    public string Version { get; }

    /// <summary>Client image under <paramref name = "clientBepInExRoot"/> (<c>plugins/</c> + <c>progenitor-core/</c>).</summary>
    public static ServerInstallSource FromClientRoot(string clientBepInExRoot, string version)
    {
        return default !;
    }

    /// <summary>The running client's image, or null when BepInEx paths are unavailable (tests, no Bootstrap).</summary>
    public static ServerInstallSource? Detect()
    {
        return default !;
    }
}

internal enum ServerInstallState
{
    NotInstalled = 0,
    Installed = 1,
    UpdateAvailable = 2,
    Refused = 3,
}

/// <summary>What the Configuration pane shows and <c>mods_ui</c> reads back.</summary>
internal sealed class ServerInstallStatus
{
    public ServerInstallStatus(ServerInstallState state, string version, string reason, ServerInstallLedger? ledger, string installedBootstrapSha, string clientBootstrapSha, string installedCoreSha, string clientCoreSha)
    {
    }

    public ServerInstallState State { get; }
    public string Version { get; }
    public string Reason { get; }
    public ServerInstallLedger? Ledger { get; }
    public string InstalledBootstrapSha { get; }
    public string ClientBootstrapSha { get; }
    public string InstalledCoreSha { get; }
    public string ClientCoreSha { get; }

    public IReadOnlyList<string> LedgerFiles
    {
        get
        {
            return default !;
        }
    }

    public string StateName => default !;
}

internal sealed class ServerInstallResult
{
    public ServerInstallResult(bool ok, string message, IReadOnlyList<string> removed, IReadOnlyList<string> skipped, bool noOp = false, bool hotUnloaded = false, IReadOnlyList<string>? dependents = null)
    {
    }

    public bool Ok { get; }
    public string Message { get; }
    /// <summary>Uninstall: ledger files deleted. Install: files written.</summary>
    public IReadOnlyList<string> Removed { get; }
    /// <summary>Uninstall: ledger files left in place because their bytes changed.</summary>
    public IReadOnlyList<string> Skipped { get; }
    public bool NoOp { get; }
    /// <summary>
    /// HOT1: one of the removed files was a <c>progenitor-reload/</c> copy, so the reloader unloads
    /// that plugin within a second and nothing stays loaded until a restart.
    /// </summary>
    public bool HotUnloaded { get; }
    /// <summary>
    /// DEPS1: the ledgered packages that list the removed package among their own Thunderstore
    /// dependencies. Non-empty on a removal that was refused for that reason, and on a forced removal
    /// it names what was broken on purpose. The readback is <c>removed.dependents[]</c>.
    /// </summary>
    public IReadOnlyList<string> Dependents { get; }

    public static ServerInstallResult Refuse(string reason)
    {
        return default !;
    }

    /// <summary>DEPS1: refused because other installs depend on this package; nothing was deleted.</summary>
    public static ServerInstallResult RefuseWithDependents(string reason, IReadOnlyList<string> dependents)
    {
        return default !;
    }
}

/// <summary>
/// INSTORD2: what one <see cref = "ServerInstall.ReconcilePromoted"/> pass changed on a root. Empty
/// when the ledger was absent, carried no stale <c>pending</c> row, or could not be rewritten.
/// </summary>
internal sealed class LedgerReconcileResult
{
    public LedgerReconcileResult(IReadOnlyList<string> rewritten, IReadOnlyList<string> dropped)
    {
    }

    /// <summary>Rows now naming their promoted <c>progenitor-reload/</c> path as category <c>mod</c>.</summary>
    public IReadOnlyList<string> Rewritten { get; }
    /// <summary>Rows dropped because the pending file is gone and no reload copy carries its bytes.</summary>
    public IReadOnlyList<string> Dropped { get; }
    public bool Changed => default !;
}

/// <summary>
/// Install Progenitor onto a validated same-machine dedicated-server folder from the client's
/// own image, and remove it again together with every file the ledger says Progenitor wrote
/// there. Copies and deletes files only: this type never starts, stops or signals a process,
/// and it refuses while a <c>VRisingServer.exe</c> from inside the folder is running.
/// Stopping and starting that server is <see cref = "ServerProcessControl"/>'s job, offered by the
/// same pane directly under this toggle.
/// </summary>
internal static class ServerInstall
{
    public const string BootstrapRelative = "BepInEx/plugins/" + Hosted.Staging.Layout.BootstrapDllName;
    public const string CoreRelative = "BepInEx/" + Hosted.Staging.Layout.CoreFolderName + "/" + Hosted.Staging.Layout.CoreDllName;
    public const string PendingRelative = "BepInEx/" + Networking.ModManifestPending.PendingFolderName;
    public const string ReloadRelative = "BepInEx/" + Networking.ModFolders.ReloadFolderName;
    public const string RefusalNoBepInEx = "BepInEx is not installed on the server";
    public const string RefusalRunningPrefix = "VRisingServer.exe is running from that folder";
    /// <summary>SERVERINST3: the toggle stays refused while the server runs, but Progenitor can now stop it — the row is right below.</summary>
    public const string RefusalRunningSuffix = "Stop the server first (Stop server below), then install or remove.";
    public const string RefusalUnwritable = "The server folder is not writable.";
    public const string RefusalNoSpace = "Not enough free space on the server's drive.";
    public const string RefusalNoClientImage = "This client's own Progenitor files were not found, so there is nothing to copy.";
    public const string RefusalNoFolder = "No validated local dedicated-server folder.";
    public const string RefusalCopyMismatch = "A copied file did not hash as the client's file; the partial install was removed.";
    public const string RestartNote = "(server needs a restart)";
    public const string NotInstalledStatus = "Progenitor is not installed on this server";
    public const string PromptPrefix = "This removes Progenitor from the server AND every mod Progenitor installed there";
    public const string PromptSuffix = "Mods installed by other tools are not touched. The server needs a restart.";
    private static readonly string[] OwnedFolders;
    /// <summary>Test seam: server root → full path of a running <c>VRisingServer.exe</c> inside it, or null. Production scans processes by full path.</summary>
    internal static Func<string, string?>? RunningServerProbe { get; set; }
    /// <summary>Test seam: server root → free bytes. Production reads the drive.</summary>
    internal static Func<string, long>? FreeSpaceOverride { get; set; }
    /// <summary>Test seam: directory → writable. Production shares <see cref = "LocalServerFolder"/>'s probe.</summary>
    internal static Func<string, bool>? WriteAccessOverride { get; set; }
    internal static Func<DateTime>? ClockUtc { get; set; }

    public static string StateName(ServerInstallState state)
    {
        return default !;
    }

    public static string InstalledStatus(string version)
    {
        return default !;
    }

    public static string UpdateStatus(ServerInstallStatus status)
    {
        return default !;
    }

    public static string RunningRefusal(string exePath)
    {
        return default !;
    }

    /// <summary>The uninstall confirmation. Lists N and the ledger's paths.</summary>
    public static string PromptText(ServerInstallLedger? ledger)
    {
        return default !;
    }

    /// <summary>Read-only: ledger, client hashes and refusals. Never writes.</summary>
    public static ServerInstallStatus Inspect(string? serverRoot, ServerInstallSource? source)
    {
        return default !;
    }

    /// <summary>
    /// Copy Bootstrap and Core from the client image, verify each copy's sha, create the
    /// pending and reload folders, write the ledger. Identical hashes already installed is a
    /// no-op; different hashes replace the two framework files and keep the ledger's mod and
    /// pending entries. A failed copy removes what this call wrote.
    /// </summary>
    public static ServerInstallResult Install(string? serverRoot, ServerInstallSource? source)
    {
        return default !;
    }

    /// <summary>
    /// Remove ledger <c>mod</c> and <c>pending</c> files (and a promoted copy of the same bytes
    /// under <c>progenitor-reload/</c>), then <c>framework</c> files, then empty Progenitor
    /// folders, then the ledger. A file whose bytes changed is reported and kept; a file that
    /// is not in the ledger is never touched.
    /// </summary>
    public static ServerInstallResult Uninstall(string? serverRoot)
    {
        return default !;
    }

    /// <summary>
    /// <see cref = "InstallStaging"/> hook: a pending file written under a server root that
    /// carries a ledger is appended as <c>pending</c>. A root without a ledger (the client)
    /// is left alone.
    /// </summary>
    public static bool TryAppendPending(string bepInExRoot, string pendingFile, string sha256, long size, string source, string? pluginId = null)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1: the game root that owns a <c>BepInEx</c> folder. The ledger lives at
    /// <c>&lt;game root&gt;/BepInEx/progenitor-install.json</c> on the client exactly as it does on
    /// the server, so one type records both sides.
    /// </summary>
    public static string? GameRootOf(string bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1: record one file the ordinary-package route wrote under
    /// <paramref name = "bepInExRoot"/>. Unlike <see cref = "TryAppendPending"/> this creates the
    /// ledger when the root does not carry one yet, which is the normal case on the client: the
    /// client has no framework install to have written one. Only files under the root are recorded.
    /// </summary>
    public static bool TryAppendInstalledFile(string bepInExRoot, string absoluteFile, string sha256, long size, string source, string category, bool hot = false, string? pluginId = null, bool sweepHotFlags = true)
    {
        return default !;
    }

    /// <summary>
    /// INSTALL2 defect A: drop every <c>hot</c> flag this root carries, once per process. The flag
    /// means "the process that wrote it hot loaded this file and can hot unload it"; a flag found by a
    /// <em>new</em> process was written by one that has ended, so the file is an ordinary loaded mod
    /// and its removal owes a restart. Called before the first read of the flags and before the
    /// executor writes one, so the ordering cannot leave a stale flag readable.
    ///
    /// <para>The live defect this closes: CryptSnooze — an ordinary package installed through the
    /// restart route and promoted at a restart — read <c>Installed · new</c> and its uninstall deleted
    /// the loaded file at once, because the hot decision came from the reloader's report and the
    /// reloader loads every DLL in its folder.</para>
    /// </summary>
    public static void ClearHotFlags(string bepInExRoot)
    {
    }

    /// <summary>Roots whose stale hot flags this process has already cleared.</summary>
    private static readonly HashSet<string> HotSwept;
    /// <summary>Tests only: forget which roots were swept, so a fresh temp root starts clean.</summary>
    internal static void ResetHotSweepForTests()
    {
    }

    /// <summary>
    /// INSTALL2 defect A: the ledger sources under this root whose file this process hot loaded.
    /// Stale flags are cleared first, so on a fresh process this is empty until the executor writes.
    /// </summary>
    public static IReadOnlyList<string> HotSources(string bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD2: bring the install ledger back in step with what Bootstrap did to the files.
    /// Bootstrap promotes a pending DLL with <c>File.Move</c>, so after a restart a <c>pending</c>
    /// row names a file that is gone. A row whose bytes are now a DLL under
    /// <c>progenitor-reload/</c> is rewritten to that path as category <c>mod</c> (same source, sha
    /// and size, new timestamp); a row with no reload copy of those bytes is dropped as
    /// promote-lost. <c>framework</c> and <c>mod</c> rows and every row whose file is still there
    /// are left untouched, and the ledger is only rewritten when something changed.
    /// </summary>
    public static LedgerReconcileResult ReconcilePromoted(string? bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1 (live 2026-10-07: a test server's ledger still named
    /// an old HotDemo DLL name in <c>progenitor-reload</c> after the file was gone, and both tabs
    /// read the mod as installed there): an installed (<c>mod</c>) package row whose file is no longer
    /// on disk is only an install record. Pending rows are <see cref = "ReconcilePromoted"/>'s, and a row
    /// already marked for removal is dropped there too, so neither is an orphan here. A path that
    /// cannot be resolved counts as present, and so does a copy turned off on disk (<c>.old</c>).
    /// </summary>
    public static bool IsOrphanRow(string gameRoot, ServerInstallLedgerEntry entry)
    {
        return default !;
    }

    /// <summary>
    /// SRVUNINST1: drop <paramref name = "package"/>'s orphan rows (<see cref = "IsOrphanRow"/>) from the
    /// ledger. Nothing on disk is touched — there is nothing left to delete. The result lists the
    /// dropped rows' paths; NoOp when there were none.
    /// </summary>
    public static ServerInstallResult DropOrphanRows(string? bepInExRoot, string package)
    {
        return default !;
    }

    /// <summary>
    /// REQRULE4 (live 2026-10-08: the test server's ledger still listed a HotDemo DLL under the plugin id it had before the
    /// rename, the file long gone, beside the current row): the orphan rows (<see cref = "IsOrphanRow"/>) that a newer row of
    /// the same package supersedes, one written at the same time or later that names a file still on disk. Those are dropped
    /// by every reconcile. An orphan with no such sibling (a package whose only record lost its file) stays: dropping it
    /// would silently un-ledger an install some other tool broke, and the uninstall still clears it
    /// (<see cref = "DropOrphanRows"/>). Only ledger rows are dropped; no file is touched.
    /// </summary>
    /// <remarks>
    /// F38 (live 2026-10-08: the rule above did not fire on the test server): the pre-rename row was
    /// <c>package:OldOwner-HotDemo@0.1.0</c> and the current one <c>package:Progenitor-HotDemo@0.1.0</c> — the owner was
    /// renamed with the plugin id. A newer row with the same package <em>name</em> (the part after the owner) supersedes
    /// the orphan too: the orphan names a file that is gone, so dropping its record loses nothing on disk.
    /// </remarks>
    internal static List<ServerInstallLedgerEntry> SupersededOrphans(string gameRoot, IReadOnlyList<ServerInstallLedgerEntry> rows)
    {
        return default !;
    }

    /// <summary>F38: the same listing key, or the same package name under another owner (<c>OldOwner-HotDemo</c> / <c>Progenitor-HotDemo</c>).</summary>
    internal static bool SamePackageName(string a, string b)
    {
        return default !;
    }

    /// <summary>Is the file a ledger row names still on disk? An unreadable path counts as still there.</summary>
    private static bool FileStillThere(string root, ServerInstallLedgerEntry entry)
    {
        return default !;
    }

    /// <summary>The DLL under <c>progenitor-reload/</c> with this row's bytes: the same leaf first, then any.</summary>
    private static string? FindPromotedCopy(string root, ServerInstallLedgerEntry entry)
    {
        return default !;
    }

    private static readonly HashSet<string> ReconcileLogged;
    private static void LogReconcile(string root, List<string> rewritten, List<string> dropped)
    {
    }

    /// <summary>Every ledger <c>source</c> recorded under this root, for the dependency check.</summary>
    public static IReadOnlyList<string> LedgerSources(string bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD1 Remove: delete the ledgered <c>pending</c> and <c>mod</c> files whose
    /// <c>source</c> names <paramref name = "source"/> — that package and nothing else — plus the
    /// promoted copy of the same bytes under <c>progenitor-reload/</c>, and drop those rows. A file
    /// whose bytes changed is reported and kept; a file the ledger does not name is never touched.
    /// The framework's own rows are left alone.
    /// </summary>
    public static ServerInstallResult RemovePackage(string bepInExRoot, string source)
    {
        return default !;
    }

    /// <summary>
    /// Review 2026-10-07 (M4): cancel a written-but-not-loaded copy and nothing else: delete the <c>pending</c> rows whose
    /// source is exactly <paramref name = "source"/> (this version), and drop those rows. A loaded copy of the same package
    /// (another version, or a promoted copy) is never touched, unlike <see cref = "RemovePackage"/>.
    /// </summary>
    public static ServerInstallResult RemovePendingOnly(string bepInExRoot, string source)
    {
        return default !;
    }

    /// <summary>Review 2026-10-07 (L9): a ledgered path a removal may delete lies inside the root's BepInEx folder.</summary>
    internal static bool IsUnderBepInEx(string gameRoot, string abs)
    {
        return default !;
    }

    /// <summary>
    /// INSTORD2: the same row source, or the same <c>package:Ns-Name</c> at another version. The row
    /// offers Remove whenever the ledger names the package at any version
    /// (<see cref = "OrdinaryDependencies.LedgerHas"/>), so removal has to reach that row too;
    /// matching the version exactly made Remove a no-op after the listing moved on.
    /// </summary>
    internal static bool SourceNamesSamePackage(string? rowSource, string? source)
    {
        return default !;
    }

    internal static bool HasBepInExCore(string serverRoot)
    {
        return default !;
    }

    private static void RemoveCategory(string root, ServerInstallLedger ledger, string category, List<string> removed, List<string> skipped)
    {
    }

    /// <summary>Bootstrap promotes pending files into <c>progenitor-reload/</c> unchanged: the same bytes there are Progenitor's too.</summary>
    private static void RemovePromotedCopies(string root, ServerInstallLedgerEntry entry, List<string> removed)
    {
    }

    private static bool HashMatches(string path, string sha)
    {
        return default !;
    }

    private static void RemoveEmptyTree(string dir)
    {
    }

    private static void RollBack(List<string> written)
    {
    }

    private static DateTime Now()
    {
        return default !;
    }

    private static long FreeSpace(string root)
    {
        return default !;
    }

    private static bool HasWriteAccess(string directory)
    {
        return default !;
    }

    /// <summary>Full path of a <c>VRisingServer.exe</c> whose image lives inside <paramref name = "serverRoot"/>, else null. Never signals the process.</summary>
    internal static string? FindRunningServer(string serverRoot)
    {
        return default !;
    }

    /// <summary>
    /// Review M-b: the scan, saying whether it could be trusted. False on a scan error or when a VRisingServer's image
    /// path could not be read (that one might be this folder's); then <paramref name = "path"/> is null and means nothing.
    /// </summary>
    internal static bool TryFindRunningServerNow(string serverRoot, out string? path)
    {
        path = default !;
        return default !;
    }

    /// <summary>The scan itself (off the main thread, or for an explicit one-shot action such as Force stop).</summary>
    internal static string? FindRunningServerNow(string serverRoot)
    {
        return default !;
    }

    internal static string ExecutablePath(Process proc)
    {
        return default !;
    }

    /// <summary>
    /// Job SERVERINST4. The target's command line and working directory, read out of its own PEB.
    /// This is how <c>Start server</c> can replay a launch it did not perform: without the argument
    /// vector the launch record is an exe and nothing else, and a dedicated server started with
    /// <c>-persistentDataPath</c> / <c>-saveName</c> replayed bare would load a different world.
    ///
    /// <para><b>The walk.</b> <c>NtQueryInformationProcess(ProcessBasicInformation)</c> gives
    /// <c>PebBaseAddress</c>; <c>PEB.ProcessParameters</c> gives
    /// <c>RTL_USER_PROCESS_PARAMETERS</c>; its <c>CommandLine</c> and
    /// <c>CurrentDirectory.DosPath</c> are <c>UNICODE_STRING</c>s whose buffers are one more
    /// <c>ReadProcessMemory</c> each. Every offset is x64 and
    /// <see cref = "ServerProcessControl.TryDecodeUnicodeString"/> owns the decoding, under test
    /// against a byte fixture.</para>
    ///
    /// <para><b>Read-only, and refused rather than guessed.</b> The handle is
    /// <c>PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_VM_READ</c> — no write, no terminate, no
    /// suspend — and nothing here signals the process. A 32-bit target, a missing ntdll export, a
    /// refused handle, a short read or a torn structure all return false, and the caller then keeps
    /// an argument-less record rather than inventing one.</para>
    /// </summary>
    internal static bool TryReadProcessCommandLine(int pid, out string commandLine, out string workingDirectory)
    {
        commandLine = default !;
        workingDirectory = default !;
        return default !;
    }

    /// <summary>Bytes of <c>PROCESS_BASIC_INFORMATION</c> up to and including <c>PebBaseAddress</c>.</summary>
    private const int ProcessBasicInformationMinBytes = ServerProcessControl.ProcessBasicInformationPebOffset + 8;
    private static string ReadRemoteUnicodeString(IntPtr handle, byte[] block, int offset)
    {
        return default !;
    }

    private static bool TryReadRemote(IntPtr handle, ulong address, int length, out byte[] buffer)
    {
        buffer = default !;
        return default !;
    }

    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(IntPtr processHandle, int informationClass, byte[] processInformation, int processInformationLength, out int returnLength);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, IntPtr dwSize, out IntPtr lpNumberOfBytesRead);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool IsWow64Process(IntPtr hProcess, out bool wow64Process);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr hObject);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageName(IntPtr hProcess, int dwFlags, StringBuilder lpExeName, ref int lpdwSize);
    private static string Short(string sha)
    {
        return default !;
    }
}
