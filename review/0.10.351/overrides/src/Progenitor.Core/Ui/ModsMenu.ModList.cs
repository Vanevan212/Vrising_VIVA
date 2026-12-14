using System;
using System.Collections.Generic;
using System.Globalization;
using Progenitor.Install;
using Progenitor.Networking;
using Progenitor.PluginActions;
using Progenitor.Plugins;
using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace Progenitor.Ui;
/// <summary>
/// SETTINGS1 stage 3 and MODLIST1: the on/off switch, mod problems, counterparts and the Mods list
/// redesign, as the Mods workspace wires them. The decisions are in <see cref = "ModSwitch"/>,
/// <see cref = "ModProblems"/>, <see cref = "ModFrameworkLine"/> and <see cref = "ModsListLayout"/>; this
/// file only gathers their evidence and binds their buttons.
/// </summary>
public static partial class ModsMenu
{
    /// <summary>The chosen filter chip of the Mods list (remembered while the workspace is open).</summary>
    private static ModsListFilter _listFilter;
    /// <summary>The <c>widget_read</c> extras of the list's own rows (entries, headings, summary, chips).</summary>
    private static readonly List<(IUiHandle Handle, string Key, Func<object?> Value)> _listExtras;
    /// <summary>The tag of the switch's confirmation.</summary>
    internal const string SwitchDialogTag = "modSwitch";
    /// <summary>The tag of the plain-plugin uninstall confirmation.</summary>
    internal const string PlainUninstallDialogTag = "modPlainUninstall";
    /// <summary>The tag of the <c>Show all</c> notice.</summary>
    internal const string ProblemsDialogTag = "modProblems";
    private static string _switchDialogPlugin;
    private static bool _stage3Hooks;
    private static bool _startResultsReconciled;
    /// <summary>
    /// SETTINGS1 stage 3 seam: plugin id → the identification of an ordinary BepInEx plugin's files.
    /// Production asks the chainloader (location, hard dependencies) and
    /// <see cref = "PluginFileActions.Identify"/>; tests supply their own.
    /// </summary>
    internal static Func<string, PluginIdentification?>? PlainIdentityProbe { get; set; }
    /// <summary>The Mods list's filter (readback and tests).</summary>
    internal static ModsListFilter ListFilter => default !;

    // ---- hooks --------------------------------------------------------------------------------
    /// <summary>Once per Core generation: the switch's BepInEx root, the problem names, the refreshes.</summary>
    private static void EnsureStage3Hooks()
    {
    }

    /// <summary>
    /// Reviewer caveat (after a Core swap): the chainloader's Progenitor plugins (restart-only mods in
    /// <c>BepInEx/plugins</c>) are not loaded again, so this Core generation's <see cref = "ModRegistry"/>
    /// never saw them and they would read as ordinary plugins. Each one the chainloader holds whose type
    /// derives from <c>ProgenitorPlugin&lt;T&gt;</c> (matched by name: the old Core's type is not this
    /// Core's) is recorded from what is left in memory: running when its context is attached, skipped
    /// when the player has it off, dormant for a side it does not run on, else failed. Strings only.
    /// </summary>
    private static void RehydrateChainloaderPlugins()
    {
    }

    /// <summary>
    /// What a Core swap left of a chainloader plugin, as a load outcome: running with a context;
    /// skipped when the player has it off, or (review of 5a6e40f8, finding 10) when a hard dependency
    /// is off — kept as that, not read as a failure; dormant for a side it does not run on; else failed.
    /// </summary>
    internal static ModLoadOutcome RehydratedOutcome(bool hasContext, bool disabled, bool runsHere, string? blockingDependency, out string offDependency)
    {
        offDependency = default !;
        return default !;
    }

    /// <summary><c>[ProgenitorSide]</c> read by name (the attribute type may be the old Core's).</summary>
    private static bool RunsOnThisSide(System.Type type)
    {
        return default !;
    }

    /// <summary><c>[Counterpart]</c> read by name, as plain data.</summary>
    private static CounterpartDeclaration? CounterpartByName(System.Type type)
    {
        return default !;
    }

    /// <summary>The chainloader's ordinary plugins (not Progenitor's) that hard-depend on <paramref name = "id"/>.</summary>
    private static IReadOnlyList<(string Id, string Name)> PlainDependantsOfChainloader(string id)
    {
        return default !;
    }

    private static void ReleaseStage3Hooks()
    {
    }

    private static void OnStage3Changed()
    {
    }

    private static void OnStage3SwitchChanged(string id)
    {
    }

    private static void OnStage3RegistryChanged(string id)
    {
    }

    /// <summary>A plugin id's display name, for the problem sentences (another mod's name, never its GUID when a name is known).</summary>
    private static string? DisplayNameOf(string id)
    {
        return default !;
    }

    /// <summary>The preloader's failed results become problems once per workspace open.</summary>
    private static void ReconcileStartResultsOnce()
    {
    }

    // ---- evidence -----------------------------------------------------------------------------
    /// <summary>Who owns <paramref name = "id"/>'s files, as the switch needs to know it.</summary>
    internal static ModOwner OwnerOf(string id, ModsSidebarRow? row)
    {
        return default !;
    }

    private static bool Contains(IReadOnlyList<string> list, string id)
    {
        return default !;
    }

    /// <summary>The identification of an ordinary plugin's files, or null when it cannot be made.</summary>
    internal static PluginIdentification? PlainIdentityOf(string id)
    {
        return default !;
    }

    /// <summary>
    /// The joined server's full handshake request did not name <paramref name = "row"/>'s mod: its
    /// server part is known to be missing (a request that filled every slot proves nothing).
    /// </summary>
    private static bool ServerPartKnownAbsent(ModsSidebarRow? row)
    {
        return default !;
    }

    /// <summary>
    /// COUNTERPART-SAMPLES: the server-part cell and the limited word for <paramref name = "pluginId"/>
    /// with sides <paramref name = "sides"/>, read now from the same evidence as
    /// <see cref = "FrameworkFactsFor"/>, so an open page can rewrite them in place.
    /// </summary>
    internal static (ServerPartState Part, bool Limited) ServerPartNow(string pluginId, ModSides sides)
    {
        return default !;
    }

    /// <summary>
    /// The framework line's evidence, in one place, for the page's status bar and every list entry,
    /// so the two cannot say different things. <paramref name = "plain"/> is only computed for a page.
    /// </summary>
    internal static ModFrameworkFacts FrameworkFactsFor(string pluginId, ModsSidebarRow? row, ModPageState pageState, PackageSide listingSide, bool requiresBoth, string version, string? actionCaption, LabelTone actionTone, bool settingsPendingRestart, PluginIdentification? plain = null, bool plainKnown = false)
    {
        return default !;
    }

    /// <summary>
    /// The caption of the action that cancels a waiting next-start request. INSTALLCOLS1: it says what
    /// it cancels, the same words as the Install tab's button, never a bare "Cancel".
    /// </summary>
    internal const string PlainCancelCaption = InstallModsCopy.CancelUninstall;
    /// <summary>One list entry, decided from the same facts as the page.</summary>
    private static ModsListEntry ListEntryOf(ModsSidebarRow row)
    {
        return default !;
    }

    // ---- the list's rows ----------------------------------------------------------------------
    /// <summary>One entry row: diamond, name over the second line, Update tag. Selected: accent bar and soft fill.</summary>
    private static IUiHandle AddListEntryRow(IUiPanel panel, ModsSidebarRow row, ModsListEntry entry, float rowWidth)
    {
        return default !;
    }

    /// <summary>
    /// C5: the pointer entered or left a list entry's Works across versions icon. The workspace's hover text goes in the
    /// description column (the page's Details rows, the Keybinds tab), so the open mod page's column reads
    /// <see cref = "ModAcrossVersions.Words"/> over <see cref = "ModAcrossVersions.Help"/> while the pointer is on the icon,
    /// and returns to its rest text when it leaves. Nothing is shown when no mod page is open.
    /// </summary>
    internal static void HoverAcrossIcon(bool entered)
    {
    }

    private static string ToneName(CellTone tone)
    {
        return default !;
    }

    private static IUiCellRow AddListGroupRow(IUiPanel panel, ModsListGroup group, int count, bool collapsible, bool expanded, Action? toggle)
    {
        return default !;
    }

    private static void AddListTop(IUiPanel panel, int mods, int attention)
    {
    }

    /// <summary>A chip was pressed: the list shows only the entries that pass it.</summary>
    internal static void OnListFilter(ModsListFilter filter)
    {
    }

    /// <summary>The extras of a list row the sidebar drew, or null.</summary>
    private static Dictionary<string, object?>? DescribeListRow(IUiHandle handle)
    {
        return default !;
    }

    // ---- the switch -----------------------------------------------------------------------------
    /// <summary>The switch was pressed. Turning off a mod others need asks first, naming them.</summary>
    private static void OnModsSwitchClick(string pluginId)
    {
    }

    internal static string SwitchOffHeading(string name)
    {
        return default !;
    }

    internal const string SwitchOffYes = "Turn off";
    internal static string PlainAlsoOffNote(List<string> names)
    {
        return default !;
    }

    internal static string SwitchOffBody(IReadOnlyList<string> also, ModSwitchMode mode)
    {
        return default !;
    }

    private static void ApplySwitch(string pluginId, string name, ModOwner owner, bool turnOn, PluginIdentification? plain, ModSwitchMode mode)
    {
    }

    private static void NoteAndReopen(string pluginId, string note)
    {
    }

    /// <summary>Close the switch or uninstall confirmation if it is the one open.</summary>
    internal static void CloseSwitchDialog()
    {
    }

    /// <summary>KEYS2: <b>Dismiss</b> on a dismissible problem line (a reserved key already replaced); the page redraws.</summary>
    internal static void OnModsDismissProblem(string pluginId, ModProblem problem)
    {
    }

    /// <summary>Retry: load a hot-loadable mod whose <c>OnLoad</c> threw again.</summary>
    private static void OnModsRetryClick(string pluginId)
    {
    }

    /// <summary>
    /// <c>Show all</c>: every problem in a notice, with the report for the mod author. <b>Copy
    /// report</b> puts it on the clipboard; where this runtime has no clipboard the report is shown in
    /// the notice instead, and the notice says so.
    /// </summary>
    private static void OnModsShowAllProblems(string pluginId)
    {
    }

    internal const string CopyReportCaption = "Copy report";
    /// <summary>The last report <c>Show all</c> built (readback and tests).</summary>
    internal static string LastProblemReport { get; private set; }

    private static string Cap(string text, int max)
    {
        return default !;
    }

    // ---- an ordinary plugin's uninstall --------------------------------------------------------
    /// <summary>
    /// The Install tab's row for a mod another tool installed: what the preloader can do for it —
    /// Uninstall when its files are known with certainty, Cancel while a removal waits, else why not.
    /// </summary>
    internal static InstallModsPane.PlainOffer? PlainOfferOf(string pluginId)
    {
        return default !;
    }

    /// <summary>The Install tab's Uninstall / Cancel on such a row: the same flow as the mod's page.</summary>
    private static void OnInstallPlainAction(string pluginId, string name, bool cancel)
    {
    }

    /// <summary>Uninstall (asks first) or Cancel a waiting request, for an ordinary plugin.</summary>
    private static void OnPlainActionClick(string pluginId)
    {
    }

    /// <summary>The framework confirmation of a next-start uninstall, in the danger tone.</summary>
    private static void OpenPlainUninstallDialog(string pluginId, string name)
    {
    }

    internal const string PlainUninstallYes = "Yes, uninstall";
    /// <summary>The uninstall dialogs' combined answer: mark the removal, then ask for the restart.</summary>
    internal const string YesRestartKey = "yes-restart";
    internal const string YesRestartCaption = "Yes, uninstall and restart";
    internal const string PlainUninstallBody = "Progenitor moves it to BepInEx/progenitor-removed the next time the game starts. You can restore it " + "from there by moving it back into BepInEx/plugins. It stays loaded until then.";
    /// <summary>
    /// The provenance note of an ordinary plugin: what Progenitor can do for it, or why not. One the
    /// preloader turned off is not loaded (so its file cannot be judged from the loaded plugin), but
    /// Progenitor manages it: the note says so rather than "Managed elsewhere".
    /// </summary>
    internal static string PlainNoteOf(PluginIdentification? plain, bool offByProgenitor = false)
    {
        return default !;
    }

    /// <summary>
    /// Live F24 (2026-10-07): the readback's <c>removable</c> and <c>provenanceLine</c> for a row, decided the
    /// way its page decides them. The row's own pair (<see cref = "ModsSidebarRow.Removable"/>,
    /// <see cref = "ModsSidebarRow.PageNote"/>) knows only its provenance, so for a hand-installed loose DLL
    /// it said <c>removable: false</c> and "Installed by another tool — remove it with that tool." while
    /// the page offered Uninstall. An ordinary plugin's row is judged from its identification instead:
    /// removable when its files are certain, and otherwise <c>Managed elsewhere: &lt;why&gt;</c>.
    /// </summary>
    internal static (bool Removable, string Line) ReadbackProvenanceOf(ModsSidebarRow row)
    {
        return default !;
    }

    internal const string PlainOffByProgenitorNote = "Installed by another tool. Turned off by Progenitor; turn it on to load it at the next start.";
    // ---- teardown ---------------------------------------------------------------------------------
    private static void ResetStage3()
    {
    }
}
