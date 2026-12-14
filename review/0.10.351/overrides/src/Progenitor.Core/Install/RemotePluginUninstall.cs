using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Progenitor.PluginActions;

namespace Progenitor.Install;
/// <summary>
/// SRVUNINST1: a server mod addressed by its plugin GUID instead of a Thunderstore package. The
/// remote channel's package field carries <c>plugin:&lt;guid&gt;</c> for these, in both directions: a
/// status row the server identified by plugin, and an Uninstall request for it. No field or byte of
/// the wire changes. A Thunderstore key can never contain the colon, so the two spellings cannot be
/// confused, and an older peer reads one as a package it does not know: an older client matches no
/// listing to the row, an older server refuses the request as <c>bad-package</c>.
/// </summary>
internal static class RemotePluginRef
{
    public const string Prefix = "plugin:";
    /// <summary>The longest GUID that still fits the package field with its prefix.</summary>
    public const int MaxGuidChars = RemoteInstallWire.MaxPackageChars - 7;
    // BepInEx GUIDs are reverse-domain style in practice; spaces and other punctuation are refused
    // rather than escaped, so a GUID that needs them is simply not addressable remotely.
    private static readonly Regex GuidPattern;
    public static bool IsValidGuid(string? guid)
    {
        return default !;
    }

    /// <summary><c>plugin:&lt;guid&gt;</c>, or empty when the GUID cannot be addressed.</summary>
    public static string Of(string? guid)
    {
        return default !;
    }

    public static bool IsRef(string? package)
    {
        return default !;
    }

    /// <summary>The GUID of a well-formed plugin reference.</summary>
    public static bool TryGuid(string? package, out string guid)
    {
        guid = default !;
        return default !;
    }
}

/// <summary>
/// SRVUNINST1: what the server would do with an Uninstall of one of its plugins. The order is the
/// user's rule of 2026-09-29, applied to the server's own files: the install ledger first, then a
/// top-level DLL in <c>progenitor-reload</c> that declares the plugin (FWALLOW1), then an ordinary
/// plugin in <c>BepInEx/plugins</c> through the preloader's next-start request.
/// </summary>
internal enum ServerPluginRemoval : byte
{
    /// <summary>The server cannot tell which files are the mod's (or must keep it): nothing is offered.</summary>
    None = 0,
    /// <summary>A ledgered install: the package uninstall runs (marked for the next start, or unloaded now).</summary>
    Ledger = 1,
    /// <summary>A reload-folder DLL: deleted now; the server's reloader unloads it.</summary>
    ReloadNow = 2,
    /// <summary>An ordinary plugin: the preloader moves its files to <c>progenitor-removed</c> at the next start.</summary>
    NextStart = 3,
    /// <summary>An ordinary plugin whose removal is already requested for the next start.</summary>
    RemovalPending = 4,
}

/// <summary>SRVUNINST1: one plugin the server knows of, as the server's own evidence describes it.</summary>
internal sealed class ServerPluginFact
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string Version { get; init; }
    /// <summary>The loaded assembly's full path (the chainloader's report), or empty.</summary>
    public string Location { get; init; }
    /// <summary>The one top-level DLL in <c>progenitor-reload</c> that declares it, or empty.</summary>
    public string ReloadFile { get; init; }
    /// <summary>Progenitor's own plugin (<see cref = "Ui.ModMenuInventory.IsFrameworkId"/>): never removed.</summary>
    public bool Framework { get; init; }
    /// <summary>The ordinary-plugin identification (<see cref = "PluginFileActions.Identify"/>), or null.</summary>
    public PluginIdentification? Plain { get; init; }
    /// <summary>A preloader Remove request for it is waiting for the next start.</summary>
    public bool RemovalRequested { get; init; }
    /// <summary>The plugin GUIDs this one hard-depends on (the chainloader's report; empty for a reload-only fact).</summary>
    public IReadOnlyList<string> HardDependencies { get; init; }
    /// <summary>Other plugins the same reload-folder DLL declares: deleting it would take them too.</summary>
    public IReadOnlyList<string> AlsoDeclares { get; init; }
    /// <summary>Loaded plugins that hard-depend on this one (a removal breaks them; only <c>force</c> overrides).</summary>
    public IReadOnlyList<string> NeededBy { get; init; }
    /// <summary>The chainloader loaded it from <c>BepInEx/plugins</c> (its <see cref = "Location"/> is under that folder).</summary>
    public bool LoadedFromPlugins { get; init; }
}

/// <summary>SRVUNINST1: the decision for one plugin, with the ledger package it belongs to when ledgered.</summary>
internal readonly struct ServerPluginVerdict
{
    public ServerPluginVerdict(ServerPluginRemoval removal, string why = "", string package = "", RemoteRowState ledgerState = RemoteRowState.None)
    {
    }

    public ServerPluginRemoval Removal { get; }
    /// <summary>Why nothing can be removed; empty otherwise.</summary>
    public string Why { get; }
    /// <summary>The ledger's package for <see cref = "ServerPluginRemoval.Ledger"/>.</summary>
    public string Package { get; }
    public RemoteRowState LedgerState { get; }
}

/// <summary>SRVUNINST1: one ledgered file on the server, by absolute path.</summary>
internal readonly struct ServerLedgerFile
{
    public ServerLedgerFile(string absolutePath, string package, RemoteRowState state)
    {
    }

    public string AbsolutePath { get; }
    public string Package { get; }
    public RemoteRowState State { get; }
}

/// <summary>SRVUNINST1: the server's identification of its plugins, game-free.</summary>
internal static class ServerPluginRemovals
{
    public const string WhyFramework = "Progenitor needs it to run";
    public const string WhyNoFiles = "the server cannot tell which files are this mod's";
    public static string WhyAlsoDeclares(IReadOnlyList<string> others)
    {
        return default !;
    }

    public const string WhyTwoCopies = "it has a copy in progenitor-reload and another in BepInEx/plugins";
    /// <summary>
    /// The decision for one plugin. Progenitor's own plugins are never offered; a file the install
    /// ledger names takes the package uninstall; then the reload-folder file; then a waiting
    /// preloader request; then an ordinary plugin the identification is certain about. Anything else
    /// is managed elsewhere, with the identification's own reason.
    /// </summary>
    public static ServerPluginVerdict Decide(ServerPluginFact fact, IReadOnlyList<ServerLedgerFile>? ledger)
    {
        return default !;
    }

    /// <summary>
    /// The status row's state for a verdict: a ledgered plugin reports its package's state; a reload
    /// file is <see cref = "RemoteRowState.Hot"/> (removed now); an ordinary plugin is
    /// <see cref = "RemoteRowState.Loaded"/> (removed at the next start); a waiting request is
    /// <see cref = "RemoteRowState.UninstallPending"/>; nothing removable is <see cref = "RemoteRowState.None"/>.
    /// </summary>
    public static RemoteRowState RowState(in ServerPluginVerdict verdict)
    {
        return default !;
    }

    /// <summary>
    /// The plugin rows the status carries after the ledger rows: one per non-framework plugin whose
    /// GUID can be addressed, so a client that has no listing for the mod can still find it.
    /// </summary>
    public static List<RemoteServerRow> Rows(IReadOnlyList<ServerPluginFact>? facts, IReadOnlyList<ServerLedgerFile>? ledger)
    {
        return default !;
    }

    /// <summary>
    /// The preloader request for an ordinary plugin's removal at the next start — the same request
    /// the client's own Mods page writes (<c>ModSwitch.RequestRemove</c>) — or null without a certain
    /// identification.
    /// </summary>
    public static PluginFileRequest? RemoveRequest(ServerPluginFact fact, DateTime nowUtc)
    {
        return default !;
    }

    private static string Clip(string? version)
    {
        return default !;
    }

    private static bool SamePath(string a, string? b)
    {
        return default !;
    }
}

/// <summary>
/// SRVUNINST1: the remote uninstall refusals the admin may override. The server refuses an uninstall
/// whose dependency check could not run (its package index could not be loaded) or found other
/// installed mods that need it; the request's <c>force</c> flag skips that check. The client offers
/// that as <c>Uninstall anyway</c> with its own confirmation, never silently.
/// </summary>
internal static class RemoteUninstallForce
{
    public const string IndexUnreadablePrefix = "the server could not load Thunderstore's package index: ";
    /// <summary>An older server's wording of the same refusal.</summary>
    private const string OlderServerHint = "uninstall again with force";
    public const string AnywayCaption = "Uninstall anyway";
    /// <summary>The cell's short word for a refused uninstall.</summary>
    public const string RefusedWord = "Uninstall refused";
    public static bool Offers(RemoteInstallProgress? progress)
    {
        return default !;
    }

    /// <summary>The <c>Uninstall anyway</c> confirmation's body: what the skipped check would have said.</summary>
    public static string ConfirmBody(RemoteInstallProgress? progress)
    {
        return default !;
    }
}

/// <summary>
/// F16 (live 2026-10-07): a listing the connected server's own local test index (<c>[Install] LocalIndexPath</c> on the
/// server) offers, told to an allowed admin as a status row whose package is <c>local:&lt;key&gt;</c> and whose version is the
/// version that index has. No field or byte of the wire changes; an older client matches no listing to the row. Bounded by
/// <see cref = "MaxOffers"/> and by the status's row cap (ledger rows first).
/// </summary>
internal static class RemoteLocalOffer
{
    public const string Prefix = "local:";
    public const int MaxOffers = 32;
    public static string Of(string? key)
    {
        return default !;
    }

    public static bool IsOffer(string? package)
    {
        return default !;
    }

    public static string KeyOf(string? package)
    {
        return default !;
    }
}
