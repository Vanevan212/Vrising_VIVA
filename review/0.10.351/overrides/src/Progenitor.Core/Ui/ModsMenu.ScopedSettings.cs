using System;
using System.Text;
using Progenitor.Networking;

namespace Progenitor.Ui;
public static partial class ModsMenu
{
    private static int _scopedSettingsRevision;
    private static bool _scopedSettingsReady;
    private static bool _scopedSettingsAdmin;
    private static string _scopedSettingsShape;
    private static long _scopedSettingsRefreshAt;
    private static bool _scopedValuesDirty;
    private static void OnScopedSettingValue(string id, string value)
    {
    }

    /// <summary>The server's mod list arrived or changed (Core's feature-table hook): rules that ask <c>ServerHasMod</c> are evaluated again.</summary>
    internal static void MarkScopedValuesDirty()
    {
    }

    /// <summary>
    /// What a page draws from the received catalog, values left out: a re-sent catalog with the same rows only refreshes
    /// values in place, so an open item-list editor or picker stays open.
    /// </summary>
    internal static string ScopedShape(System.Collections.Generic.IReadOnlyList<ScopedSettingRecord> rows)
    {
        return default !;
    }

    private static void TickScopedSettings()
    {
    }
}
