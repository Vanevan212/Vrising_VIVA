using System;
using System.Collections.Generic;

namespace Progenitor.Install;
/// <summary>DEPS1: the readback's target word for one install half.</summary>
internal static class InstallTargetNames
{
    public static string Of(InstallTarget target)
    {
        return default !;
    }

    /// <summary>The half a narrowed dependency lands on, in words, for the plan reason.</summary>
    public static string Half(InstallTarget target)
    {
        return default !;
    }
}

/// <summary>
/// DEPS1: one package of an ordered install — a closure dependency, or the root listing the player
/// clicked. Each member carries its own plan, which was decided for its own target: a dependency
/// whose <c>[BepInProcess]</c> does not run on the chosen target is planned for the half it does run
/// on, and <see cref = "TargetReason"/> says so.
/// </summary>
internal sealed class InstallPlanMember
{
    public InstallPlanMember(string package, string version, InstallPlan plan, bool isRoot, string satisfiedBy, string versionRule, string targetReason)
    {
    }

    public string Package { get; }
    public string Version { get; }
    public InstallPlan Plan { get; }
    public bool IsRoot { get; }
    /// <summary><c>closure</c> for a member this install writes; the root's is <c>root</c>.</summary>
    public string SatisfiedBy { get; }
    public string VersionRule { get; }
    /// <summary>Empty unless this member was planned for a different half than the request asked for.</summary>
    public string TargetReason { get; }
    public InstallTarget Target => default !;
}

/// <summary>
/// DEPS1: one listing's plan together with the plans of every package it needs, in the order they
/// have to be written (dependencies first, the root last). Refused as a whole: if any member is
/// refused, <see cref = "Ok"/> is false and nothing is executed.
/// </summary>
internal sealed class InstallPlanSet
{
    private InstallPlanSet(bool ok, string? error, InstallPlan? root, IReadOnlyList<InstallPlanMember> members, IReadOnlyList<ClosureMember> closure, InstallTarget target)
    {
    }

    public bool Ok { get; }
    /// <summary>The one refusal sentence the confirmation shows. Never null when <see cref = "Ok"/> is false.</summary>
    public string? Error { get; }
    /// <summary>The root listing's plan, built with its closure members counted as satisfied.</summary>
    public InstallPlan? Root { get; }
    /// <summary>Dependencies first, then the root: the order <see cref = "InstallCatalogService.ExecuteWithDependencies"/> writes.</summary>
    public IReadOnlyList<InstallPlanMember> Members { get; }
    /// <summary>Every dependency the closure found, including the ones already on the target.</summary>
    public IReadOnlyList<ClosureMember> Closure { get; }
    /// <summary>The target the player chose for the root package.</summary>
    public InstallTarget Target { get; }

    /// <summary>How many packages besides the root this install writes: the readback's <c>closureCount</c>.</summary>
    public int ClosureCount
    {
        get
        {
            return default !;
        }
    }

    public static InstallPlanSet Refuse(string reason)
    {
        return default !;
    }

    public static InstallPlanSet Planned(InstallPlan root, IReadOnlyList<InstallPlanMember> members, IReadOnlyList<ClosureMember> closure, InstallTarget target)
    {
        return default !;
    }

    /// <summary>
    /// The readback rows for <c>plan.dependencies[{package, version, satisfiedBy, decision, reason}]</c>.
    /// One row per closure member, in closure order: a member already on the target has no plan, so
    /// its decision is null and its reason says why it was not planned again.
    /// </summary>
    public List<Dictionary<string, object?>> DependencyRows()
    {
        return default !;
    }

    /// <summary>The member plan for one package, or null when that package is not being written.</summary>
    public InstallPlanMember? PlannedMember(string package)
    {
        return default !;
    }
}

/// <summary>DEPS1: one member of an executed set and the file it wrote.</summary>
internal sealed class ExecuteMemberResult
{
    public ExecuteMemberResult(string package, string version, string? path, bool hotLoaded, string? serverPendingPath, bool isRoot)
    {
    }

    public string Package { get; }
    public string Version { get; }
    public string? Path { get; }
    public bool HotLoaded { get; }
    public string? ServerPendingPath { get; }
    public bool IsRoot { get; }

    public Dictionary<string, object?> ToRow()
    {
        return default !;
    }
}

/// <summary>
/// DEPS1: the result of writing one ordered install. A failure stops the set at the member that
/// failed and names it; every member <em>before</em> it is a real install that stays on disk and in
/// the root's ledger, so <see cref = "Members"/> is what was written, not what was intended.
/// </summary>
internal sealed class ExecuteSetResult
{
    private ExecuteSetResult(bool ok, string? error, string? failedPackage, IReadOnlyList<ExecuteMemberResult> members)
    {
    }

    public bool Ok { get; }
    public string? Error { get; }
    /// <summary>The package the set stopped at, or null when every member was written.</summary>
    public string? FailedPackage { get; }
    /// <summary>The members that were written, in the order they were written.</summary>
    public IReadOnlyList<ExecuteMemberResult> Members { get; }

    public static ExecuteSetResult Refuse(string reason)
    {
        return default !;
    }

    public static ExecuteSetResult Failed(string package, string reason, IReadOnlyList<ExecuteMemberResult> written)
    {
        return default !;
    }

    public static ExecuteSetResult Written(IReadOnlyList<ExecuteMemberResult> written)
    {
        return default !;
    }

    /// <summary>The readback rows for <c>result.members[{package, version, path, hotLoaded, serverPendingPath}]</c>.</summary>
    public List<Dictionary<string, object?>> MemberRows()
    {
        return default !;
    }
}
