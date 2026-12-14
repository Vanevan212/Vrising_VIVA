using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Progenitor.Install.Admission;
using Progenitor.Networking;
using Progenitor.Plugins;

namespace Progenitor.Install;
/// <summary>
/// Opens a downloaded zip without loading any assembly. Enumerates entries, reads
/// Thunderstore <c>manifest.json</c> and <c>progenitor.json</c> if present, hashes each DLL,
/// and refuses traversal, absolute paths, symlinks, duplicate destinations, expansion bombs,
/// reserved names, and (for placement) destinations outside the allowed plugin folders.
/// Zip hash and per-DLL hashes are separate, labeled values.
/// </summary>
internal static class PackageInspector
{
    public const int DefaultMaxEntries = 256;
    public const long DefaultMaxUncompressedBytes = 64L * 1024 * 1024;
    public const int DefaultMaxExpansionRatio = 100;
    public const int DefaultMaxJsonBytes = 256 * 1024;
    public const string ProgenitorJsonName = "progenitor.json";
    public const string ThunderstoreManifestName = "manifest.json";
    private const int UnixSymlinkMask = 0xF000;
    private const int UnixSymlinkType = 0xA000;
    private static readonly JsonDocumentOptions JsonOptions;
    public static PackageInspection InspectFile(string zipPath, string? expectedZipSha256 = null, PackageInspectOptions? options = null)
    {
        return default !;
    }

    internal static PackageInspection InspectArchive(ZipArchive zip, string zipSha256, long zipSize, PackageInspectOptions options)
    {
        return default !;
    }

    /// <summary>
    /// C3: the <c>[NetworkCompatibility]</c> declaration of the package's plugin image (the entry point whose GUID is
    /// progenitor.json's <c>id</c>, else the only entry point), or null when no read DLL has one.
    /// </summary>
    internal static PluginCompatFacts? PluginCompatOf(IReadOnlyList<KeyValuePair<string, ArtifactBytes>>? dlls, string? id)
    {
        return default !;
    }

    /// <summary>
    /// C3: the two peer ranges say the same thing: both absent, or both present with the same text once whitespace is
    /// removed (<c>&gt;= 1.2.0 &lt;2.0.0</c> equals <c>&gt;=1.2.0 &lt;2.0.0</c>).
    /// </summary>
    internal static bool PeersAgree(string? json, string? image)
    {
        return default !;
    }

    private static string StripSpace(string? text)
    {
        return default !;
    }

    internal static bool TryNormalizeEntryPath(string rawName, out string relative, out string? error)
    {
        relative = default !;
        error = default !;
        return default !;
    }

    internal static bool IsDisallowedPluginDestination(string relative)
    {
        return default !;
    }

    internal static bool IsAllowedReloadDestination(string relative)
    {
        return default !;
    }

    private static bool StartsWithFolder(string path, string folder)
    {
        return default !;
    }

    private static bool IsZipRoot(string destination)
    {
        return default !;
    }

    internal static bool IsDirectory(ZipArchiveEntry entry)
    {
        return default !;
    }

    internal static bool IsSymlink(ZipArchiveEntry entry)
    {
        return default !;
    }

    private static string Leaf(string relative)
    {
        return default !;
    }

    internal static byte[] ReadEntry(ZipArchiveEntry entry)
    {
        return default !;
    }

    internal static string HashBytes(byte[] bytes)
    {
        return default !;
    }

    private static string HashEntry(ZipArchiveEntry entry)
    {
        return default !;
    }

    private static bool TryReadJsonObject(ZipArchiveEntry entry, int maxBytes, out JsonDocument? doc, out string? error)
    {
        doc = default !;
        error = default !;
        return default !;
    }

    internal static bool TryParseProgenitorJson(JsonElement root, out ProgenitorJson parsed, out string? error)
    {
        parsed = default !;
        error = default !;
        return default !;
    }

    internal static bool TryParseSide(string text, out PackageSide side)
    {
        side = default !;
        return default !;
    }

    /// <summary>
    /// LOCALSIDE1: the side the root <c>progenitor.json</c> of an open package declares, read by the
    /// inspector's own rules (the zip-root entry only, bounded to <paramref name = "maxJsonBytes"/>, parsed
    /// with <see cref = "TryParseProgenitorJson"/>) and nothing else: no hashes, no layout checks. Unknown when
    /// there is none, it is too big or it does not parse. Never throws. A listing hint before inspection,
    /// never a verdict: the full inspection still decides and replaces it.
    /// </summary>
    internal static PackageSide ReadDeclaredSide(ZipArchive archive, int maxJsonBytes = DefaultMaxJsonBytes)
    {
        return default !;
    }

    private static bool HashMatchesInstallableBytes(string expected, string zipSha, IReadOnlyList<ArtifactHash> dllHashes, IReadOnlyList<string> entryAssemblies)
    {
        return default !;
    }

    private static void ReadStringArray(JsonElement root, string name, List<string> into)
    {
    }

    private static string? ReadString(JsonElement el, string name)
    {
        return default !;
    }

    private static bool ReadBool(JsonElement el, string name)
    {
        return default !;
    }

    private static long? ReadInt64(JsonElement el, string name)
    {
        return default !;
    }

    private static PackageInspection Refuse(string reason, string zipSha, long zipSize, IReadOnlyList<string>? names = null, long uncompressed = 0, IReadOnlyList<ArtifactHash>? dlls = null)
    {
        return default !;
    }

    internal readonly struct ProgenitorJson
    {
        public ProgenitorJson(ManifestMod manifest, PackageSide side, bool hotLoadable, string? sha256, IReadOnlyList<PluginDependency> dependencies, IReadOnlyList<string> entryAssemblies, string peers = "")
        {
        }

        /// <summary>C3: <c>compatibility.peers</c>, trimmed; empty when not declared.</summary>
        public string Peers { get; }
        public ManifestMod Manifest { get; }
        public PackageSide Side { get; }
        public bool HotLoadable { get; }
        public string? Sha256 { get; }
        public IReadOnlyList<PluginDependency> Dependencies { get; }
        public IReadOnlyList<string> EntryAssemblies { get; }
    }

    private sealed class BoundedReadStream : Stream
    {
        private readonly Stream _inner;
        private readonly long _max;
        private long _read;
        public BoundedReadStream(Stream inner, long max)
        {
        }

        public override bool CanRead => default !;
        public override bool CanSeek => default !;
        public override bool CanWrite => default !;
        public override long Length => default !;

        public override long Position
        {
            get
            {
                return default !;
            }

            set
            {
            }
        }

        public override void Flush()
        {
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return default !;
        }

        public override void SetLength(long value)
        {
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return default !;
        }
    }
}

internal sealed class PackageInspectOptions
{
    public static PackageInspectOptions Default { get; }
    public int MaxEntries { get; init; }
    public long MaxUncompressedBytes { get; init; }
    public int MaxExpansionRatio { get; init; }
    public int MaxJsonBytes { get; init; }
}
