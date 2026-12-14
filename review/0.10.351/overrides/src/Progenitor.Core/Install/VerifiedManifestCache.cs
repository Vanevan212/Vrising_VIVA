using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Progenitor.Networking;
using Progenitor.Plugins;
using Progenitor.Persistence;

namespace Progenitor.Install;
/// <summary>
/// INSTALLFAIL1 follow-up (live 2026-10-03): what an inspection proved about one package version's
/// <c>progenitor.json</c> — its manifest and its declared side — kept at
/// <c>BepInEx/progenitor-cache/verified/&lt;namespace&gt;/&lt;name&gt;/&lt;version&gt;.json</c>.
///
/// <para>The inspection itself lives only in the catalog's memory, so a Core hot swap dropped it and
/// HotDemo's row fell back from the manifest-verified <c>side: both</c> (Client cell
/// <c>Missing: the server has it</c>) to the listing's guess (<c>Not installed</c>). A Thunderstore
/// version's bytes never change, so the facts read from them are rediscovered from here when a new
/// catalog merges its index. They describe the row only: an install still downloads, inspects and
/// plans from the bytes before it writes anything.</para>
/// </summary>
internal sealed class VerifiedManifestCache
{
    public const string FolderName = "verified";
    private const int Schema = 1;
    private readonly string _root;
    public VerifiedManifestCache(string bepInExRoot)
    {
    }

    public string Root => default !;

    /// <summary>One remembered package version.</summary>
    internal sealed class Record
    {
        public Record(ManifestMod manifest, PackageSide side, string? effectivePeers = null)
        {
        }

        public ManifestMod Manifest { get; }
        public PackageSide Side { get; }
        /// <summary>
        /// Mod compatibility C3: the range this version's own build uses for its peers (its declared
        /// <c>compatibility.peers</c>, else the image's explicit rule, else the same minor version), or null when the
        /// inspection could not read the plugin image or the record predates ranges.
        /// </summary>
        public string? EffectivePeers { get; }
    }

    public static string Key(string ns, string name, string version)
    {
        return default !;
    }

    public string PathFor(string ns, string name, string version)
    {
        return default !;
    }

    /// <summary>Remember a manifest-verified inspection of one listing version. Best-effort; never throws.</summary>
    public bool Write(CatalogEntry entry, PackageInspection inspection)
    {
        return default !;
    }

    /// <summary>Every remembered version, keyed by <see cref = "Key"/>. Empty when nothing was verified or the folder is unreadable.</summary>
    public Dictionary<string, Record> ReadAll()
    {
        return default !;
    }

    /// <summary>One remembered version (<see cref = "PathFor"/>), or null when it was never verified or cannot be read.</summary>
    public Record? Find(string? ns, string? name, string? version)
    {
        return default !;
    }

    /// <summary>
    /// Mod compatibility C3: the effective peer range of package <paramref name = "packageKey"/> (<c>Owner-Name</c>, as the
    /// install ledger and the update list key it) at <paramref name = "version"/>, from its verified inspection; null when
    /// that version was never inspected, or the inspection could not read the plugin image.
    /// </summary>
    public string? EffectivePeersOf(string? packageKey, string? version)
    {
        return default !;
    }

    private static (string Key, Record? Record) TryRead(string path)
    {
        return default !;
    }

    internal static string SideName(PackageSide side)
    {
        return default !;
    }

    internal static PackageSide ParseSide(string value)
    {
        return default !;
    }

    private static string Read(JsonElement obj, string name)
    {
        return default !;
    }

    private static int ReadInt(JsonElement obj, string name)
    {
        return default !;
    }
}
