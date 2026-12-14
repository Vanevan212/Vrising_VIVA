using System;
using System.Collections.Generic;

namespace Progenitor.Install;
/// <summary>
/// DEPS1: one package the root listing needs, and why it is in the closure. Plain data — the
/// resolver never downloads, plans or writes anything.
/// </summary>
internal sealed class ClosureMember
{
    public ClosureMember(CatalogEntry? entry, string package, string version, string requestedVersion, string why, string satisfiedBy, string versionRule)
    {
    }

    /// <summary>
    /// The index listing this member installs, or null for a member that is already on the target
    /// and that the loaded index does not happen to carry.
    /// </summary>
    public CatalogEntry? Entry { get; }
    /// <summary><c>Namespace-Name</c> — the package, without the version.</summary>
    public string Package { get; }
    /// <summary>The version that will be installed: the index listing's own version.</summary>
    public string Version { get; }
    /// <summary>The version the depending listing's dependency string named.</summary>
    public string RequestedVersion { get; }
    /// <summary><see cref = "PackageDependencyClosure.WhyMissing"/> | <see cref = "PackageDependencyClosure.WhyPresent"/>.</summary>
    public string Why { get; }
    /// <summary><c>installed</c> | <c>loaded</c> | <c>closure</c>: the readback's <c>satisfiedBy</c>.</summary>
    public string SatisfiedBy { get; }
    /// <summary>Which version rule picked <see cref = "Version"/>, in words.</summary>
    public string VersionRule { get; }
    /// <summary>True when this member still has to be downloaded, planned and written.</summary>
    public bool IsMissing => default !;
}

/// <summary>DEPS1: the ordered closure of one listing's Thunderstore dependencies, or one named refusal.</summary>
internal sealed class DependencyClosureResult
{
    private DependencyClosureResult(bool ok, string? refusal, IReadOnlyList<ClosureMember> members)
    {
    }

    public bool Ok { get; }
    /// <summary>Why nothing was resolved. Never null when <see cref = "Ok"/> is false.</summary>
    public string? Refusal { get; }
    /// <summary>
    /// Dependencies first: a member never appears before a package it itself depends on, and the
    /// root listing is not a member of its own closure.
    /// </summary>
    public IReadOnlyList<ClosureMember> Members { get; }

    /// <summary>The members that still have to be installed, in the same order.</summary>
    public IReadOnlyList<ClosureMember> Missing
    {
        get
        {
            return default !;
        }
    }

    /// <summary>How many packages this install writes besides the root: the readback's <c>closureCount</c>.</summary>
    public int MissingCount
    {
        get
        {
            return default !;
        }
    }

    /// <summary>Every member's package name, for <see cref = "OrdinaryDependencyView.ClosurePackages"/>.</summary>
    public IReadOnlyList<string> Packages
    {
        get
        {
            return default !;
        }
    }

    public static DependencyClosureResult Resolved(IReadOnlyList<ClosureMember> members)
    {
        return default !;
    }

    public static DependencyClosureResult Refuse(string reason)
    {
        return default !;
    }
}

/// <summary>
/// DEPS1: resolve, from the loaded index alone, every Thunderstore package one listing needs before
/// it can load — recursively, dependencies first.
///
/// <para>Each <c>&lt;owner&gt;-&lt;name&gt;-&lt;version&gt;</c> dependency string is split by the
/// INSTORD1 rule (<see cref = "OrdinaryDependencies.TrySplit"/>) and looked up in the index by its
/// <c>&lt;owner&gt;-&lt;name&gt;</c> key. The version installed is the index listing's own: the
/// <see cref = "RuleListed"/> version when it equals the one the dependency string named, otherwise
/// <see cref = "RuleNewest"/> — the newest the index carries, which must still be at least the listed
/// one. An index whose newest copy is <em>older</em> than the listed version is refused rather than
/// downgraded.</para>
///
/// <para>Two kinds of package are never members. The loader pack
/// (<see cref = "LoaderPackages.IsLoaderPackage"/> / <see cref = "OrdinaryDependencies.IsBepInExPack"/>)
/// is what is already running this process and Progenitor never writes <c>BepInEx/core</c>. A
/// dependency that is already satisfied on the target — a Progenitor-ledgered install of that
/// package, or a loaded plugin whose GUID a prior inspection of that package recorded — is listed
/// as <see cref = "WhyPresent"/> and is not walked, downloaded or planned again.</para>
///
/// <para>A cycle, an unknown package, a malformed dependency string, a graph deeper than
/// <see cref = "MaxDepth"/> or wider than <see cref = "MaxMembers"/> all refuse with a named reason and
/// resolve nothing: this type never returns a partial closure.</para>
/// </summary>
internal static class PackageDependencyClosure
{
    /// <summary>How deep one closure walks before it refuses.</summary>
    public const int MaxDepth = 16;
    /// <summary>How many packages one install may place besides the root.</summary>
    public const int MaxMembers = 64;
    public const string WhyMissing = "missing";
    public const string WhyPresent = "present";
    /// <summary>Readback <c>satisfiedBy</c>: a Progenitor-ledgered install already on the target.</summary>
    public const string BySatisfiedInstalled = "installed";
    /// <summary>Readback <c>satisfiedBy</c>: a plugin the target already has loaded.</summary>
    public const string BySatisfiedLoaded = "loaded";
    /// <summary>Readback <c>satisfiedBy</c>: this install's own closure writes it.</summary>
    public const string BySatisfiedClosure = "closure";
    /// <summary>The index carries exactly the version the dependency string named.</summary>
    public const string RuleListed = "the listed version";
    /// <summary>The index's newest version, which is at least the listed one.</summary>
    public const string RuleNewest = "the newest version in the index, which is at least the listed one";
    /// <summary>This member is already on the target, so no version was chosen for it.</summary>
    public const string RuleAlreadyThere = "already on the target; no version was chosen";
    /// <summary>
    /// Resolve <paramref name = "root"/>'s closure. <paramref name = "index"/> answers with the loaded
    /// index listing for a <c>&lt;owner&gt;-&lt;name&gt;</c> key, or null when the index has none;
    /// <paramref name = "view"/> is what may be consulted about the target (INSTORD1 rules).
    /// </summary>
    public static DependencyClosureResult Resolve(CatalogEntry root, Func<string, CatalogEntry?> index, OrdinaryDependencyView? view)
    {
        return default !;
    }
}
