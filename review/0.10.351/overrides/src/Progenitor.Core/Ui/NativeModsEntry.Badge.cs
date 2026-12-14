using System;
using System.Collections.Generic;
using Progenitor.Install;
using ProjectM.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Progenitor.Ui;
/// <summary>
/// AUTOUPDATE2 (decided 2026-10-09): the title screen's update line is a subtitle under MODS made exactly like the
/// game's own subtitle under CONTINUE (<c>MenuButton.AdditionalText</c>, the last server or save): a clone of that
/// element, so the font, size, color, letter spacing and centering are the game's. It reads <c>1 MOD UPDATE AVAILABLE</c>
/// / <c>N MOD UPDATES AVAILABLE</c>, or the automatic update notice (<see cref = "ClientAutoUpdate.Notice"/>), and is absent
/// when there is nothing to say. While it shows, the MODS row takes CONTINUE's row height and caption placement, so the
/// title list's own <c>VerticalLayoutGroup</c> balances the column as it does for CONTINUE; hidden, the row is exactly as
/// attached. The in-game MODS tab has no subtitle; the Install tab's update list says the same there.
/// </summary>
internal static partial class NativeModsEntry
{
    internal const string BadgeObjectName = "progenitor-mods-subtitle";
    private const float BadgeCheckSeconds = 0.5f;
    private const double PrimeAfterSeconds = 3.0;
    /// <summary>A small dot before the line in the game's accent red (a user choice to make from captures; off by default).</summary>
    internal static bool SubtitleDot { get; set; }

    /// <summary>The game's accent red (the section header rule) for the optional dot.</summary>
    internal const string AccentRedHex = "#B6302A";
    /// <summary>The share of the subtitle's extra height the list moves up (the rest moves CONTINUE through EXIT down).</summary>
    internal const float SubtitleLiftShare = 1f / 3f;
    private static TextMeshProUGUI? _badge;
    private static string _badgeShown;
    private static float _badgeNextCheck;
    private static bool _updatesPrimed;
    private static double _badgeFirstTick;
    private static RowBaseline? _rowBase;
    private static string _subtitleSource;
    private static string _lastAuto;
    /// <summary>The MODS row as attached: restored exactly when the subtitle hides.</summary>
    private sealed class RowBaseline
    {
        public GameObject Row;
        public float MinHeight;
        public float PreferredHeight;
        public Vector2 SizeDelta;
        public Vector2 CapAnchorMin, CapAnchorMax, CapPivot, CapPos, CapSize;
        public bool Grown;
    }

    /// <summary>AUTOUPDATE2: the title screen's main menu is up (the apply window's "at the title screen").</summary>
    internal static bool AtTitleScreen => default !;

    private static void TickUpdateBadge()
    {
    }

    /// <summary>The line under MODS now: updates waiting, else mods updated, else a failure; empty when there is nothing to say.</summary>
    internal static string SubtitleText()
    {
        return default !;
    }

    private static void ApplyBadge()
    {
    }

    /// <summary>The game's case for that line (upper case, unless the TMP style already makes it so), and the optional dot.</summary>
    private static string Styled(string text, TextMeshProUGUI source)
    {
        return default !;
    }

    /// <summary>
    /// CONTINUE's subtitle, live (its row is the layout reference), else the menu's button prefab's (CONTINUE is hidden
    /// when there is nothing to continue).
    /// </summary>
    private static TextMeshProUGUI? SubtitleSource(out MenuButton? continueButton)
    {
        continueButton = default !;
        return default !;
    }

    private static TextMeshProUGUI? CloneSubtitle(TextMeshProUGUI source, GameObject row)
    {
        return default !;
    }

    private static void CopyRect(RectTransform from, RectTransform to)
    {
    }

    /// <summary>
    /// The MODS row takes CONTINUE's height and caption placement while the subtitle shows, so the list's layout group
    /// spaces and centers the column as it does for CONTINUE. The row as attached is remembered first.
    /// </summary>
    private static void GrowRow(GameObject row, MenuButton? continueButton, TextMeshProUGUI source)
    {
    }

    // Review L2: the list's offsets as attached (the baseline every lift is computed from), kept apart from the row so a
    // row that died still gets its list back, and the offsets this badge set (so a list someone else moved meanwhile, such
    // as the entry's own restore on a drop, is left alone).
    private static RectTransform? _liftList;
    private static Vector2 _liftBaseMin, _liftBaseMax, _liftSetMin, _liftSetMax;
    private static float _liftApplied;
    /// <summary>Lift the list by <paramref name = "lift"/> from its baseline (absolute, never stacked on an earlier lift).</summary>
    private static void LiftList(RectTransform list, float lift)
    {
    }

    /// <summary>The list back at its baseline, when it is still where this badge put it.</summary>
    private static void RestoreList()
    {
    }

    /// <summary>The row exactly as attached (the game's own layout with no subtitle).</summary>
    private static void RestoreRow()
    {
    }

    private static void RebuildList(GameObject row)
    {
    }

    private static void HideBadge()
    {
    }

    private static void DestroyBadge()
    {
    }

    private static Dictionary<string, object?>? RectOf(RectTransform? r)
    {
        return default !;
    }

    private static string AnchorsOf(RectTransform r)
    {
        return default !;
    }

    private static string LayoutOf(GameObject go)
    {
        return default !;
    }

    private static string Hex(Color c)
    {
        return default !;
    }

    /// <summary>Bridge readback: the subtitle as drawn, its source, and the rows around it (screen rects).</summary>
    internal static Dictionary<string, object?> DescribeBadge()
    {
        return default !;
    }
}
