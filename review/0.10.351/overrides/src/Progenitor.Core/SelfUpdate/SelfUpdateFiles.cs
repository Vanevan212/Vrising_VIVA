using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Progenitor.SelfUpdate;
/// <summary>
/// AUTOUPDATE5 (M6.5): the files of Progenitor's own update, shared by Core (which downloads, keeps and stages a release)
/// and Bootstrap (which counts starts and restores the previous copy at start, before Core loads). File-only and game-free:
/// this source is compiled into both assemblies and the tests, so it must not reference either one.
/// <list type="bullet">
/// <item><c>BepInEx/progenitor-self-install.json</c>: the self-install record (which Progenitor release Progenitor
/// installed here, and the sha256 of its files). An install whose files match it is <b>managed</b>.</item>
/// <item><c>BepInEx/progenitor-versions/progenitor/&lt;version&gt;-&lt;sha8&gt;/</c>: kept releases (the version store for
/// Progenitor itself): <c>Progenitor.dll</c>, <c>Progenitor.Bootstrap.dll</c>, <c>addresslib/*.json</c> and
/// <c>release.json</c>.</item>
/// <item><c>BepInEx/progenitor-versions/progenitor/self-update.json</c>: the journal of the update in progress and the
/// versions that failed (never applied automatically again).</item>
/// </list>
/// </summary>
internal static class SelfPaths
{
    public const string StoreFolder = "progenitor-versions";
    public const string StoreSub = "progenitor";
    public const string StateFileName = "self-update.json";
    public const string RecordFileName = "progenitor-self-install.json";
    public const string KeptInfoName = "release.json";
    public const string CoreFolder = "progenitor-core";
    public const string CoreFile = "Progenitor.dll";
    public const string BootstrapFile = "Progenitor.Bootstrap.dll";
    public const string TablesFolder = "addresslib";
    public const string NextSuffix = ".next";
    public static string Store(string root)
    {
        return default !;
    }

    public static string State(string root)
    {
        return default !;
    }

    public static string Record(string root)
    {
        return default !;
    }

    public static string CoreDll(string root)
    {
        return default !;
    }

    public static string CoreNext(string root)
    {
        return default !;
    }

    public static string Tables(string root)
    {
        return default !;
    }

    public static string DefaultBootstrap(string root)
    {
        return default !;
    }

    /// <summary>A kept release's folder from its path relative to the BepInEx root (as the journal stores it).</summary>
    public static string Absolute(string root, string relative)
    {
        return default !;
    }

    public static string Relative(string root, string absolute)
    {
        return default !;
    }

    /// <summary>The store folder name of a release: <c>&lt;version&gt;-&lt;first 8 of the Core sha256&gt;</c>, safe characters only.</summary>
    public static string KeptDirName(string version, string coreSha)
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: one version of Progenitor that failed (never applied automatically again).</summary>
internal sealed class SelfFailed
{
    public string Version { get; set; }
    public string Reason { get; set; }
    public DateTime Utc { get; set; }
}

/// <summary>
/// AUTOUPDATE5: the update in progress. States: <c>staged</c> (a Bootstrap release waits for the next launch),
/// <c>swapping</c> (a Core hot swap was requested), <c>trial</c> (the new release runs; starts are counted until Core
/// marks it healthy), <c>ok</c>, <c>failed</c>, <c>rolledback</c> (the start-loop guard restored the previous copy),
/// <c>superseded</c> (another copy was deployed over it; nothing is judged).
/// </summary>
internal sealed class SelfJournal
{
    public const string Staged = "staged";
    public const string Swapping = "swapping";
    public const string Trial = "trial";
    public const string Ok = "ok";
    public const string Failed = "failed";
    public const string RolledBack = "rolledback";
    public const string Superseded = "superseded";
    public string State { get; set; }
    public string Version { get; set; }
    public string Previous { get; set; }
    public string Package { get; set; }
    /// <summary>The new and the previous release in the store, relative to the BepInEx root.</summary>
    public string NewDir { get; set; }
    public string PrevDir { get; set; }
    public string NewCore { get; set; }
    /// <summary>Empty: the release keeps the running Bootstrap.</summary>
    public string NewBootstrap { get; set; }
    public string PrevCore { get; set; }
    public string PrevBootstrap { get; set; }
    /// <summary><c>hot</c> (a Core swap) or <c>restart</c> (Bootstrap, at the next launch).</summary>
    public string Route { get; set; }
    /// <summary>Starts of the new release that did not reach Core's healthy mark yet.</summary>
    public int Starts { get; set; }
    public DateTime Utc { get; set; }
    public string Note { get; set; }
    public bool InProgress => default !;

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: <c>self-update.json</c> (schema 1): the journal and the failed versions.</summary>
internal sealed class SelfState
{
    public const int Schema = 1;
    public const int MaxFailed = 16;
    public SelfJournal? Journal { get; set; }
    public List<SelfFailed> Failed { get; }

    public bool IsFailed(string version)
    {
        return default !;
    }

    public void AddFailed(string version, string reason, DateTime utc)
    {
    }

    public static SelfState Parse(string? json)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    internal static string Str(JsonElement e, string name)
    {
        return default !;
    }

    internal static DateTime Time(JsonElement e, string name)
    {
        return default !;
    }
}

/// <summary>
/// AUTOUPDATE5: the self-install record, <c>BepInEx/progenitor-self-install.json</c>: the Progenitor release Progenitor
/// installed here and the sha256 of its Bootstrap and Core. Written when an update Progenitor installed reaches Core's
/// healthy mark (or was restored by the start-loop guard). Files that match it are managed: only those update themselves.
/// </summary>
internal sealed class SelfInstallRecord
{
    public const int Schema = 1;
    public string Package { get; set; }
    public string Version { get; set; }
    public string CoreSha { get; set; }
    public string BootstrapSha { get; set; }
    public DateTime InstalledUtc { get; set; }
    /// <summary>Where it came from: <c>thunderstore</c>, or <c>rollback</c> after the start-loop guard.</summary>
    public string Source { get; set; }

    public bool Matches(string coreSha, string bootstrapSha)
    {
        return default !;
    }

    public static SelfInstallRecord? Parse(string? json)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: <c>release.json</c> of a kept release.</summary>
internal sealed class SelfKept
{
    public string Version { get; set; }
    public string Package { get; set; }
    public string CoreSha { get; set; }
    public string BootstrapSha { get; set; }
    public int Protocol { get; set; }
    /// <summary><c>thunderstore</c> (downloaded) or <c>installed</c> (the copy that ran before an update).</summary>
    public string Source { get; set; }
    public DateTime KeptUtc { get; set; }
    /// <summary>The folder name under the store (filled when listed).</summary>
    public string Dir { get; set; }

    public static SelfKept? Parse(string? json)
    {
        return default !;
    }

    public string ToJson()
    {
        return default !;
    }

    public Dictionary<string, object?> Describe()
    {
        return default !;
    }
}

/// <summary>AUTOUPDATE5: reads and writes of the files above. Every call catches; nothing here throws.</summary>
internal static class SelfFiles
{
    private static readonly object Gate;
    public static string Sha256(byte[] bytes)
    {
        return default !;
    }

    /// <summary>The sha256 of a file, or empty when it cannot be read.</summary>
    public static string Sha256File(string path)
    {
        return default !;
    }

    private static string Hex(byte[] h)
    {
        return default !;
    }

    /// <summary>Write through a temp file in the same folder, then move it over the target.</summary>
    public static bool WriteAtomic(string path, byte[] bytes, out string error)
    {
        error = default !;
        return default !;
    }

    public static bool WriteAtomic(string path, string text, out string error)
    {
        error = default !;
        return default !;
    }

    public static SelfState ReadState(string root)
    {
        return default !;
    }

    /// <summary>Read, change and write the state under one lock. <paramref name = "change"/> returns false to write nothing.</summary>
    public static bool EditState(string root, Func<SelfState, bool> change, out string error)
    {
        error = default !;
        return default !;
    }

    public static SelfInstallRecord? ReadRecord(string root)
    {
        return default !;
    }

    public static bool WriteRecord(string root, SelfInstallRecord record, out string error)
    {
        error = default !;
        return default !;
    }

    public static SelfKept? ReadKept(string dir)
    {
        return default !;
    }

    /// <summary>Copy a kept release's address tables over the live ones (the live folder keeps files the release does not have).</summary>
    public static int CopyTables(string fromDir, string toDir)
    {
        return default !;
    }
}
