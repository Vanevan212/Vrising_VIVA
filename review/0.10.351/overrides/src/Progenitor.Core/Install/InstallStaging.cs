using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Progenitor.Networking;

namespace Progenitor.Install;
/// <summary>
/// Writes approved artifacts under <c>BepInEx/progenitor-staging/index/…</c> and, on confirm,
/// into <c>BepInEx/progenitor-pending/index/</c> for restart installs. This job never writes
/// <c>progenitor-reload/</c> — same-session hot load is a later coordinator integration.
/// </summary>
internal static class InstallStaging
{
    public const string HostKey = InstallReasons.IndexHostKey;
    public static string StagingRoot(string bepInExRoot)
    {
        return default !;
    }

    public static string PendingRoot(string bepInExRoot)
    {
        return default !;
    }

    public static string ReloadRoot(string bepInExRoot)
    {
        return default !;
    }

    /// <summary>
    /// Copy the installable DLL from the inspected zip into staging under the <c>index</c> host
    /// key, then into pending. Returns the pending path. Idempotent: a matching file already
    /// present is left alone. A failed preflight writes nothing.
    /// </summary>
    /// <param name = "ownRoot">
    /// INSTALLFAIL1: <paramref name = "bepInExRoot"/> is the root of the process running this call
    /// (the client's own folder on a client). A restart install there is ledgered on that root
    /// whatever the plan's target, and the ledger is created when the root has none.
    /// </param>
    public static ExecuteCallResult ExecuteToPending(string bepInExRoot, InstallPlan plan, PackageInspection inspection, string zipPath, bool ownRoot = false)
    {
        return default !;
    }

    /// <summary>
    /// SERVERINST1: a pending file written for the <see cref = "InstallTarget.LocalServer"/> (or
    /// Both) target under a root that carries Progenitor's server ledger is recorded there as
    /// <c>pending</c>, so the server uninstall can remove it. A client root has no ledger and
    /// is untouched.
    /// </summary>
    private static void AppendServerLedger(string bepInExRoot, InstallPlan plan, string pendingFile, string sha256, long size, bool ownRoot = false)
    {
    }

    /// <summary>
    /// INSTORD1: extract and write every companion DLL of an approved ordinary package beside the
    /// plugin's pending file, verify each by hash, and ledger it. Returns null on success or the
    /// refusal sentence; on a refusal the companions this call wrote are removed again.
    /// </summary>
    internal static string? WriteCompanions(string bepInExRoot, InstallPlan plan, string zipPath, string pendingFile)
    {
        return default !;
    }

    private static void RollBack(List<string> written)
    {
    }

    internal static bool TryPreflight(string bepInExRoot, InstallPlan plan, out string stagingFile, out string pendingFile, out string? error)
    {
        stagingFile = default !;
        pendingFile = default !;
        error = default !;
        return default !;
    }

    internal static string? InstallableDllHash(InstallPlan plan, PackageInspection inspection)
    {
        return default !;
    }

    internal static byte[]? ExtractInstallableDll(string zipPath, InstallPlan plan, PackageInspection inspection)
    {
        return default !;
    }

    internal static void AtomicWrite(string path, byte[] bytes)
    {
    }

    internal static bool IsUnderReload(string bepInExRoot, string path)
    {
        return default !;
    }

    internal static void TryDelete(string path)
    {
    }
}
