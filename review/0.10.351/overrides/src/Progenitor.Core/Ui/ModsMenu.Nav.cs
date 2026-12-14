using System;
using System.Collections.Generic;

namespace Progenitor.Ui;
/// <summary>
/// NAV1: the Mods workspace as a controller sees it (<see cref = "UiNav"/>): two panes, the left list and the page.
/// A in the list opens the row's page and the focus follows; B on the page goes back to the list, and B in the list
/// is Escape. The triggers step through the tabs in strip order.
/// </summary>
public static partial class ModsMenu
{
    /// <summary>The open reason of a tab a controller's trigger selected (the transition log names it).</summary>
    internal const string ReasonNavTab = "nav-tab";
    /// <summary>The workspace as a navigation surface, or null when it is not open.</summary>
    internal static NavSurface? NavSurface()
    {
        return default !;
    }

    /// <summary>Whether <paramref name = "panel"/> is one of the workspace's own panels (the strip, the list, the page).</summary>
    internal static bool IsWorkspacePanel(IUiPanel? panel)
    {
        return default !;
    }

    /// <summary>The previous (-1) or next (+1) tab in strip order; nothing past either end. True when the tab moved.</summary>
    internal static bool NavTab(int delta)
    {
        return default !;
    }

    private static void AddNavChildren(List<UiHandle> list, IUiPanel? panel)
    {
    }
}
