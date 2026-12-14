using System;
using System.Collections.Generic;
using Progenitor.Dev;

namespace Progenitor.Ui;
/// <summary>
/// KEYS1 (docs/mods-menu.md#keybinds-tab): the Keybinds tab's place in the workspace — its pane, its
/// tab memory, and the two-way links with the Mods tab. Both directions go through
/// <see cref = "JumpWorkspace"/>: select the tab (the ordinary <see cref = "SelectWorkspaceTab"/> path, so
/// back and tab memory behave as a strip click does), then scroll to the target once the new build is
/// placed.
/// </summary>
public static partial class ModsMenu
{
    private static KeybindsPane? _keybindsPane;
    /// <summary>The jump the next Keybinds build performs (<c>game</c>, <c>mods</c>, <c>mod:&lt;id&gt;</c>), or empty.</summary>
    private static string _keybindsJump;
    /// <summary>The next Mods-tab build scrolls its page to the Keys section.</summary>
    private static bool _modsKeysJump;
    /// <summary>What the last Mods-page Keys jump measured (readback <c>page-keys-jump</c>).</summary>
    private static Dictionary<string, object?>? _modsKeysJumped;
    internal const string RowPageKeysJump = "page-keys-jump";
    internal static KeybindsPane? KeybindsPane => default !;

    /// <summary>KEYS3: the description column's panel title (not drawn: the pane has no title band).</summary>
    internal const string KeybindsDescriptionTitle = "Key details";
    /// <summary>
    /// Switch to <paramref name = "tab"/> and scroll to <paramref name = "target"/> there: on the Keybinds
    /// tab a section (<c>game</c>, <c>mods</c>, <c>mod:&lt;id&gt;</c>); on the Mods tab the selected
    /// mod's Keys section (<paramref name = "pluginId"/> is selected first).
    /// </summary>
    internal static void JumpWorkspace(ModsTab tab, string? pluginId, string target)
    {
    }

    /// <summary>KEYS4: the open reason when a key-conflict dialog's <b>Choose new keys</b> opens the workspace.</summary>
    internal const string ReasonKeyConflict = "key-conflict";
    /// <summary>
    /// KEYS4: open the workspace for a key-conflict dialog's <b>Choose new keys</b>, the way the Open Mods
    /// menu key does: in a world through the game's menu (the route finishes on a later frame), else the
    /// window at once. <see cref = "KeybindConflictPrompt"/> waits for it to open.
    /// </summary>
    internal static void OpenForKeyConflict()
    {
    }

    /// <summary>
    /// KEYS4: with the workspace open, select the Keybinds tab on <paramref name = "pluginId"/>'s section and
    /// start the edit (the capture) of <paramref name = "rowId"/>. False while the tab is not built yet (the
    /// caller tries again on the next frame); true when done, with <paramref name = "started"/> false when the
    /// row could not be edited (gone, or not editable).
    /// </summary>
    internal static bool TryBeginConflictEdit(string pluginId, string rowId, out bool started)
    {
        started = default !;
        return default !;
    }

    /// <summary>
    /// KEYS4 (bug found live 2026-09-30): <c>keys op=capture</c> needs a key. With no chord it used to
    /// parse as None and a following save unbound the key; unbinding has its own op.
    /// </summary>
    internal static KeyChord CaptureChordOrThrow(string? chord)
    {
        return default !;
    }

    /// <summary>
    /// KEYS4: the key-conflict ops, which work with the workspace open or closed (the dialog can be over
    /// the HUD): <c>conflict</c> (read), <c>conflict-choose</c> (<paramref name = "target"/>: edit, give,
    /// leave or later). Null when <paramref name = "op"/> is not one of them.
    /// </summary>
    internal static object? KeyConflictOp(string op, string target)
    {
        return default !;
    }

    /// <summary>Mods page → Keybinds: the Keys section's <b>Open in Keybinds</b>.</summary>
    internal static void OpenInKeybinds(string pluginId)
    {
    }

    /// <summary>Keybinds → Mods page: a mod section's heading or <b>Open mod page</b>.</summary>
    internal static void OpenModPageKeys(string pluginId)
    {
    }

    private static void ConsumeModsKeysJump()
    {
    }

    private static IUiHandle? LastPageHandle(ModSettingsView view)
    {
        return default !;
    }

    private static void PostKeybindsStep(Action step)
    {
    }

    /// <summary>KEYS4: what the Keybinds tab was last drawn from (binds, cfg keys, settings sources).</summary>
    private static (int Binds, int Keys, int Sources) _keybindsStamp;
    private static (int, int, int) KeybindsStampNow()
    {
        return default !;
    }

    /// <summary>
    /// KEYS4 (found live 2026-09-30): from the keybind pump, once a frame. While the Keybinds tab is shown
    /// and a bind was registered, removed or changed (a mod's hot reload, a conflict dialog's answer), the
    /// rows follow: in place when they are the same rows (a capture in progress and the scroll stay), else a
    /// rebuild that keeps the scroll, held back while a row is being edited so its capture is not lost.
    /// </summary>
    internal static void TickKeybindsTab()
    {
    }

    private static void BuildKeybindsPanes()
    {
    }

    /// <summary>
    /// Requested 2026-09-30: opening the tab lands on the Mod keys group (a link that names a mod still
    /// jumps to that mod). Only a rebuild after a save keeps the scroll position; switching tabs and coming
    /// back starts at Mod keys again, so a remembered scroll never fights the default.
    /// </summary>
    private static bool _keybindsKeepScroll;
    private static void RebuildKeybindsKeepingScroll()
    {
    }

    private static void RememberKeybindsTab()
    {
    }

    private static void RestoreKeybindsMemory()
    {
    }

    private static void ReleaseKeybindsPane()
    {
    }

    private static float KeybindsRowWidth()
    {
        return default !;
    }

    /// <summary>The Mods list's order, for the Keybinds tab's sections.</summary>
    private static IReadOnlyList<(string Id, string Name)> KeybindsModOrder()
    {
        return default !;
    }

    private static bool KeybindsHasModPage(string pluginId)
    {
        return default !;
    }

    /// <summary>
    /// <c>mods_ui keys</c>: drive the Keybinds tab from the bridge. <paramref name = "op"/> is
    /// <c>read</c>, <c>jump</c> (<paramref name = "target"/>: game, mods, mod:&lt;id&gt;, or a plugin id),
    /// <c>filter</c> (all / conflicts / changed), <c>search</c>, <c>edit</c> (<paramref name = "target"/>:
    /// a row id), <c>capture</c> (<paramref name = "target"/> row id and <paramref name = "chord"/>),
    /// <c>save</c>, <c>unbind</c>, <c>cancel</c>, <c>reset</c> / <c>clear</c> (row id), <c>swap</c> (KEYS2: the
    /// edit bar's Swap, after a key another Progenitor bind has was refused), <c>reset-all</c>,
    /// <c>open-page</c> (plugin id) and <c>open-keybinds</c> (plugin id, from the Mods tab). KEYS4:
    /// <c>capture</c> requires a chord that names a key; <c>conflict</c> reads and <c>conflict-choose</c>
    /// (<paramref name = "target"/>: edit, give, leave, later) answers the key-conflict dialog, with the
    /// workspace open or closed.
    /// </summary>
    public static object KeysOp(string? op, string? target, string? chord)
    {
        return default !;
    }

    /// <summary>KEYS5: invoke the shown mod page's Keys heading button, as a click does. False when it is not shown.</summary>
    private static bool ClickOpenInKeybinds(string pluginId)
    {
        return default !;
    }

    /// <summary>KEYS5: invoke the shown Keybinds tab's mod heading (a row click), as a click does. False when it is not shown.</summary>
    private static bool ClickModHeading(string pluginId)
    {
        return default !;
    }

    private static string RowIdOrThrow(KeybindsPane pane, string rowId)
    {
        return default !;
    }

    private static string NormalizeJumpTarget(string t)
    {
        return default !;
    }

    /// <summary>The Mods-page Keys jump readback, or null before one.</summary>
    internal static Dictionary<string, object?>? ModsKeysJumpReadback => default !;
}
