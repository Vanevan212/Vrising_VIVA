using System;
using System.Collections.Generic;
using System.Diagnostics;
using Progenitor.Effects;
using Progenitor.Networking;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using ProjectM.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Progenitor.Ui;
/// <summary>Owned menu launchers; native tab state values and selection lists stay intact.</summary>
internal static partial class NativeModsEntry
{
    /// <summary>
    /// An EventTrigger grafted onto a native tab is destroyed only when this construction created
    /// it and no entries remain. A pre-existing native trigger is never destroyed.
    /// </summary>
    internal static bool ShouldDestroyOwnedTrigger(bool createdByUs, int remainingEntries)
    {
        return default !;
    }

    /// <summary>
    /// After GetComponent/AddComponent on a native tab, construction is safe against an empty
    /// owned EventTrigger leak when either this call did not add the component, or the observer
    /// lease already owns it. False is the residual window between AddComponent and
    /// <c>using ObserverLease</c>: Drop cannot see an empty trigger that was never transferred.
    /// </summary>
    internal static bool OwnedTriggerConstructionIsSafe(bool createdByUs, bool observerLeaseTaken)
    {
        return default !;
    }

    /// <summary>
    /// Holds a tab observer until it is transferred to the owner list. Dispose releases it unless
    /// <see cref = "Transfer"/> ran, so a throw after grafting onto a native object cannot leak the
    /// added EventTrigger or slot. The owner list is swept on every Uninstall reason.
    /// </summary>
    internal sealed class ObserverLease<T> : IDisposable where T : class, IDisposable
    {
        private T? _owned;
        private bool _transferred;
        private bool _disposed;
        internal ObserverLease(T owned)
        {
        }

        internal bool Transferred => default !;

        internal T Transfer()
        {
            return default !;
        }

        public void Dispose()
        {
        }
    }

    /// <summary>Owned Mods-entry facts for <c>mods_ui status</c>. No scene walk.</summary>
    internal readonly struct OwnedEntryStatus
    {
        internal string Site { get; init; }
        internal bool Curtain { get; init; }
        internal bool CurtainRaycast { get; init; }
        internal int Observers { get; init; }

        public OwnedEntryStatus()
        {
        }
    }

    /// <summary>
    /// Site, curtain handle and observer count from this entry's fields. Tests get the empty
    /// snapshot; production never enumerates GameObjects.
    /// </summary>
    internal static OwnedEntryStatus DescribeOwned()
    {
        return default !;
    }

    private static bool _lifecycleWatch;
    private static NativeTabSelection.Hold _hold;
    private static TitleViewHold _titleHold;
    private static GameObject? _heldTitleGo;
    private static readonly List<GameObject> _heldTitleContent;
    private static HostedViewHold _hostedHold;
    private static GameObject? _heldHostedGo;
    private static NativeTabSelection.Visual _visualHold;
    private static GameObject? _heldHeaderGo;
    private static bool _heldHeaderWasActive;
    private static readonly List<GameObject> _heldHighlightGos;
    private static readonly List<bool> _heldHighlightActive;
    private static readonly List<bool> _heldHighlightEnabled;
    private static readonly List<SimpleStunButton> _heldButtons;
    private static readonly List<bool> _heldButtonInteractable;
    private static readonly List<bool> _heldButtonSelectableWhenNot;
    private static readonly List<HeldPainter> _heldPainters;
    private static bool _ownedLookCaptured;
    private static Sprite? _ownedGlowSprite;
    private static Sprite? _ownedLineSprite;
    private static Image.Type _ownedGlowSpriteType;
    private static Image.Type _ownedLineSpriteType;
    private static Color _ownedGlowSelectedColor;
    private static Color _ownedLineSelectedColor;
    private static Vector2 _ownedGlowAnchorMin;
    private static Vector2 _ownedGlowAnchorMax;
    private static Vector2 _ownedGlowPivot;
    private static Vector2 _ownedGlowAnchored;
    private static Vector2 _ownedGlowSize;
    private static Vector3 _ownedGlowScale;
    private static bool _ownedGlowRectCaptured;
    private static Vector2 _ownedHighlightAnchorMin;
    private static Vector2 _ownedHighlightAnchorMax;
    private static Vector2 _ownedHighlightPivot;
    private static Vector2 _ownedHighlightAnchored;
    private static Vector2 _ownedHighlightSize;
    private static Vector3 _ownedHighlightScale;
    private static bool _ownedHighlightRectCaptured;
    private static Vector2 _ownedEntrySize;
    private static float _ownedEntryWidth;
    private static float _ownedEntryHeight;
    private static float _ownedLayoutMinWidth;
    private static float _ownedLayoutPreferredWidth;
    private static float _ownedLayoutMinHeight;
    private static float _ownedLayoutPreferredHeight;
    private static bool _ownedEntryLayoutCaptured;
    private static bool _ownedPainterLayoutPending;
    private static Image? _ownedGlowImage;
    private static Image? _ownedLineImage;
    private static TMP_FontAsset? _ownedSelectedFont;
    private static Material? _ownedSelectedMaterial;
    private static Color _ownedSelectedTmp;
    private static readonly Color OwnedUnselectedTmp;
    private struct HeldPainter
    {
        internal Graphic Graphic;
        internal string Path;
        internal Color Normal;
        internal float NormalAlpha;
        internal bool SavedEnabled;
    }

    internal static Color OwnedSelectedTmpColor => default !;
    internal static Color OwnedUnselectedTmpColor => default !;

    private static readonly List<GameObject> _heldInnerEntryGos;
    private static readonly List<bool> _heldInnerEntryActive;
    private static PlayBackdropHold _playHold;
    private static long _tabDiagHeldTickLogMs;
    internal static bool TitleViewIsHidden => default !;
    internal static bool? TitleVideoPlaying => default !;
    internal static bool HostedViewIsHidden => default !;
    internal static bool OuterTabVisualIsCleared => default !;
    internal static bool PlayBackdropIsHeld => default !;

    /// <summary>
    /// After the 30-frame settle, a native hosted-view identity change closes Mods unless
    /// the workspace is suspended — then keep it held (native
    /// selection stays captured and the curtain stays up).
    /// </summary>
    internal enum HostedViewChange
    {
        None = 0,
        Close = 1,
        Suspend = 2,
    }

    internal static HostedViewChange DecideHostedViewChange(bool settled, bool curtainPresent, bool hostedViewChanged, bool workspaceSuspended)
    {
        return default !;
    }

    /// <summary>
    /// Pointer-blocker slot of <see cref = "ModsCanvasBand"/>. Backdrop, panels and
    /// the overlay band (<see cref = "UiOwnership.OverlaySorting"/>)
    /// sit strictly above it so the prompt stays the hit-test winner.
    /// </summary>
    internal static int CurtainCanvasSortingOrder => default !;

    /// <summary>
    /// Top-bar inset while Mods is open and not suspended, so native outer tabs stay
    /// hit-testable. Zero while suspended: the curtain covers the full menu area and
    /// native <c>OnLeftClicked</c> cannot run.
    /// </summary>
    internal const float FullscreenMenuTopBarInset = -52f;
    /// <summary>
    /// Curtain stays up while the workspace is open, including consent suspend — it
    /// blocks the native hosted view. <paramref name = "suspended"/> does not hide it;
    /// it only changes <see cref = "CurtainTopOffset"/>. Color is
    /// <see cref = "CurtainLookForHost"/>, not this predicate.
    /// </summary>
    internal static bool ShouldShowCurtain(bool workspaceOpen, bool suspended)
    {
        return default !;
    }

    /// <summary>
    /// Y of <c>RectTransform.offsetMax</c> for the curtain image. Fullscreen menu leaves
    /// the native top bar exposed unless consent suspend needs the whole menu covered.
    /// </summary>
    internal static float CurtainTopOffset(bool fullscreenMenu, bool suspended)
    {
        return default !;
    }

    /// <summary>
    /// Resolved curtain <c>Image</c> color and whether it takes pointer hits.
    /// Production writes these onto the live graphic; tests assert the values.
    /// </summary>
    internal readonly record struct CurtainLook
    {
        internal float R { get; init; }
        internal float G { get; init; }
        internal float B { get; init; }
        internal float A { get; init; }
        internal bool RaycastTarget { get; init; }
    }

    /// <summary>
    /// In-game / top-tab / in-world shortcut. Native tabs (Spellbook
    /// <c>BackgroundImage</c>, Vampire Powers <c>Background</c>)
    /// put a full-bleed <c>Image</c> on the hosted view under
    /// <c>FullscreenMenu.ViewParent</c> only. <c>FullscreenMenu</c>
    /// itself has no overlay <c>Image</c>, <c>RawImage</c>, <c>CanvasGroup</c>
    /// or <c>RenderTexture</c> field. The world at the sides is the
    /// game view; there is no metadata-backed full-screen dimmer to copy. Alpha 0
    /// with <c>raycastTarget</c> on is the canonical uGUI click-blocker
    /// (<see cref = "UiInteractionReport"/>): hits still land here, pixels do not.
    /// </summary>
    internal static CurtainLook InGameCurtain { get; }
    /// <summary>
    /// Title-screen / main-menu / shortcut-at-title. The metadata reading stands:
    /// native sub-pages (<c>PlaySelectModeMenuView</c> and
    /// siblings) have no overlay <c>Image</c>, gradient, or capture field.
    /// The inference that we should therefore paint our own tinted haze does
    /// not. The smoke is the shared scene behind those sub-pages, exposed
    /// when <c>ViewManager.GoToView</c> takes <c>MainMenuNewView</c> (and its
    /// 16:9 <c>VideoImage</c>) out of view. A flat <c>Image</c> cannot
    /// reproduce a scene that animates across half its pixels, and a full-
    /// screen tint would crush it to the Options look. The curtain at this
    /// site is therefore the same shape as <see cref = "InGameCurtain"/>: alpha
    /// 0, <c>raycastTarget</c> on — it eats clicks and stretches for consent,
    /// and it does not cover the scene. The title view is hidden while the
    /// workspace is up; see <see cref = "TitleViewHold"/>.
    /// </summary>
    internal static CurtainLook MainMenuCurtain { get; }

    /// <summary>
    /// True when the main-menu curtain would paint a haze (any alpha above
    /// zero). The previous look was <c>(0.09, 0.08, 0.10, 0.58)</c>.
    /// </summary>
    internal static bool MainMenuCurtainPaintsHaze(in CurtainLook look)
    {
        return default !;
    }

    /// <summary>
    /// Host that created the curtain. Fullscreen HUD (top-tab, and shortcut
    /// once <c>GoToMenu(FullscreenMenu)</c> has attached) is the in-game look.
    /// Title canvas (main-menu, and shortcut while <c>MainMenuNewView</c> is
    /// the host) is the smokey look. Suspend does not change color — only
    /// <see cref = "CurtainTopOffset"/>.
    /// </summary>
    internal static CurtainLook CurtainLookForHost(bool fullscreenMenu, bool suspended = false)
    {
        return default !;
    }

    /// <summary>
    /// <c>site</c> as <c>mods_ui status</c> reports it. Shortcut in-world
    /// creates the curtain only after FullscreenMenu attaches (TickBody), so
    /// it shares the in-game look. Shortcut at the title uses the main-menu
    /// look via <see cref = "CurtainLookForHost"/> because that host is
    /// <c>MainMenuNewView</c>, not this string.
    /// </summary>
    internal static CurtainLook CurtainLookForSite(string site)
    {
        return default !;
    }

    /// <summary>
    /// uGUI still delivers pointer hits when <c>raycastTarget</c> is on,
    /// including at alpha 0. The curtain has no click handler — it eats
    /// clicks and does not close Mods.
    /// </summary>
    internal static bool CurtainLookBlocksPointer(in CurtainLook look)
    {
        return default !;
    }

    /// <summary>
    /// Opaque (alpha ≥ 0.99) is a blackout regardless of RGB. The previous
    /// curtain was <c>(0.018, 0.022, 0.031, 1)</c>.
    /// </summary>
    internal static bool CurtainLookBlacksOutTheWorld(in CurtainLook look)
    {
        return default !;
    }

    /// <summary>HUD None must not request FullscreenMenu solely because a suspended workspace is still <c>IsOpen</c>.</summary>
    internal static bool ShouldRequestFullscreenMenu(bool workspaceOpen, bool suspended)
    {
        return default !;
    }

    /// <summary>
    /// TABS2: the standalone window the shortcut fell back to (<see cref = "ModsShortcutRoute.SuppressMenuRequest"/>)
    /// must not have the menu raised under it - and then be closed after 120 frames when that fails.
    /// </summary>
    internal static bool ShouldRequestFullscreenMenu(bool workspaceOpen, bool suspended, bool standaloneFallback)
    {
        return default !;
    }

    /// <summary>Mods-button / native-tab toggle must not close a workspace held for consent.</summary>
    internal static bool ShouldIgnoreEntryToggle(bool suspended)
    {
        return default !;
    }

    /// <summary>
    /// Production invoker of the stored <c>_open</c> delegate: the owned Mods button.
    /// Tick, settle, hosted-view change and re-attach never call it; they close or ignore.
    /// The shortcut uses <see cref = "ModsMenu.Toggle"/>, not <c>_open</c>.
    /// </summary>
    internal const string EntryOpenUserButton = ModsMenu.ReasonUserButton;
    internal const string EntryOpenReattach = "reattach";
    internal const string EntryOpenSettle = "settle";
    internal static string FormatEntryOpenDiagnostic(string reason, string? selectedName)
    {
        return default !;
    }

    /// <summary>
    /// What the owned Mods button does on click. Open goes through the stored <c>_open</c>
    /// with <see cref = "EntryOpenUserButton"/> so the workspace log names this invoker.
    /// </summary>
    internal enum EntryClickAction
    {
        Ignore = 0,
        Close = 1,
        Open = 2,
    }

    internal static EntryClickAction DecideOwnedButtonClick(bool suspended, bool workspaceOpen)
    {
        return default !;
    }

    /// <summary>
    /// The only production caller of the stored <c>_open</c> delegate. TickBody, settle,
    /// hosted-view change and re-attach do not reach here — they close or ignore. Pass the
    /// originating source so <see cref = "ModsMenu.Open"/> logs it instead of
    /// <c>reason=unknown caller=Install</c>.
    /// </summary>
    internal static void InvokeStoredOpen(string reason)
    {
    }

    /// <summary>Captured native selection is released on close, not while the workspace is suspended.</summary>
    internal static bool ShouldReleaseParkedSelection(bool workspaceOpen, bool suspended)
    {
        return default !;
    }

    internal static string FormatCurtainDroppedLog(string reason)
    {
        return default !;
    }

    internal static string FormatCurtainSelfHealLog()
    {
        return default !;
    }

    internal static string FormatStaleOwnedRootDestroyedLog(string name)
    {
        return default !;
    }

    /// <summary>
    /// Names this file creates as overlay / entry roots. Enumerated for the
    /// once-per-install and once-per-HUD-reattach stale-root sweep — never per frame.
    /// </summary>
    internal static string[] EnumerateOwnedRootNames()
    {
        return default !;
    }

    /// <summary>
    /// A scene object with an owned root name is leftover when this generation
    /// does not hold that pointer. Same pointer is ours; do not destroy it.
    /// </summary>
    internal static bool ShouldDestroyStaleOwnedRoot(IntPtr foundPointer, IntPtr thisGenerationPointer)
    {
        return default !;
    }

    /// <summary>
    /// First closed tick with a live backdrop arms the linger; the next tick
    /// self-heals. Open or suspended resets the counter. Removal leaves the
    /// gen-34 click-blocker eating System Resume/Exit.
    /// </summary>
    internal static bool ShouldSelfHealCurtain(bool workspaceOpen, bool suspended, bool backdropAlive, int lingerTicks)
    {
        return default !;
    }

    internal static int AdvanceCurtainLinger(bool workspaceOpen, bool suspended, bool backdropAlive, int lingerTicks)
    {
        return default !;
    }

    internal static Dictionary<string, object?> DescribeCurtainStatus(bool present, bool raycastTarget)
    {
        return default !;
    }

    internal static Dictionary<string, object?> DescribeCurtainRect(bool present, bool active, bool raycastTarget, float alpha, int sortingOrder, int x, int y, int width, int height)
    {
        return default !;
    }

    /// <summary>
    /// Disable raycast and deactivate before (or after a failed) destroy so a
    /// leaked native GO cannot eat clicks. Not a per-frame path.
    /// </summary>
    internal static void SilenceCurtainState(ref bool active, ref bool raycastTarget)
    {
    }

    /// <summary>
    /// Same-frame drop: <c>raycastTarget=false</c>, backdrop gone, one log.
    /// Idempotent. Called from Close / lifecycle / release / Uninstall finally
    /// so a throw in hold-release cannot leave the gen-34 blocker.
    /// </summary>
    internal static void DropCurtain(string reason)
    {
    }

    /// <summary>
    /// <see cref = "ModsMenu.Close"/> and Escape-hide. Lifecycle close uses
    /// <see cref = "CurtainDropLifecycle"/>.
    /// </summary>
    internal static void DropCurtainOnWorkspaceClose(string? workspaceReason = null)
    {
    }

    internal static void TickCurtainLifetime(bool workspaceOpen, bool suspended)
    {
    }

    internal static void TickCurtainForTests()
    {
    }

    internal static Dictionary<string, object?> DescribeCurtainStatusLive()
    {
        return default !;
    }

    internal static Dictionary<string, object?> DescribeCurtainRectLive()
    {
        return default !;
    }

    /// <summary>
    /// Subscribe to <see cref = "Handshake.ServerContextCleared"/>. Closes the workspace through
    /// <see cref = "ModsMenu.CloseForLifecycle"/> and drops the HUD curtain, observers and
    /// entry so the main-menu site can re-attach.
    /// </summary>
    internal static void InstallLifecycleWatch()
    {
    }

    internal static void UninstallLifecycleWatch()
    {
    }

    private static void OnServerContextCleared(string reason)
    {
    }

    /// <summary>
    /// Frames NativeModsEntry waits after <c>HUDMenuManager.GoToMenu(FullscreenMenu)</c> for the
    /// hosted view (and the owned Mods tab) to attach. <c>mods_ui open site=top-tab</c> uses the
    /// same bound, polled across Drains.
    /// </summary>
    internal const int FullscreenMenuAttachFrames = 120;
    /// <summary>
    /// Player path for bringing up the native fullscreen HUD menu so the owned top-tab
    /// Mods button can attach. Same call this entry already uses when Mods is open with
    /// HUD <c>None</c>. False when FullscreenMenu is already current, there is no client
    /// world, or this is the test build.
    /// </summary>
    internal static bool TryRequestFullscreenMenu()
    {
        return default !;
    }

    /// <summary>
    /// Inverse of <see cref = "TryRequestFullscreenMenu"/>: the same
    /// <c>HUDMenuManager.GoToMenu</c> call, back to <c>None</c>, used when a top-tab open
    /// requested FullscreenMenu and the owned button never attached. False when FullscreenMenu
    /// is not current, there is no client world, or this is the test build.
    /// </summary>
    internal static bool TryRestoreFullscreenMenu()
    {
        return default !;
    }

    private static int? TryReadLiveView()
    {
        return default !;
    }

    private static void ReleaseNativeSelection(int? liveView)
    {
    }

    private static void CaptureOrPark(int? liveView)
    {
    }

    private static void TrySetNativeState(int state)
    {
    }

    /// <summary>
    /// Current HUD menu type for <c>mods_ui</c> failure detail. Owned bookkeeping; no scene walk.
    /// </summary>
    internal static string DescribeHudMenuType()
    {
        return default !;
    }

    /// <summary>
    /// Owned main-menu Mods GameObject. <c>mods_ui</c> finds this name; do not rename.
    /// </summary>
    internal const string MainMenuButtonName = "progenitor-ui-core-main-mods";
    /// <summary>
    /// Owned FullscreenMenu outer-tab Mods GameObject. <c>mods_ui</c> finds this name; do not rename.
    /// </summary>
    internal const string TopTabObjectName = "progenitor-ui-core-mods-tab";
    /// <summary>
    /// Owned page under <c>FullscreenMenu.ViewParent</c> on the native route (job NATIVE1):
    /// the <c>StateToView.Instance</c> the mapper activates for state 7. Swept as an owned
    /// root like the tab itself.
    /// </summary>
    internal const string NativePageObjectName = "progenitor-ui-core-mods-page";
    /// <summary>
    /// Whether the native route parents the workspace chrome root under the owned page. False
    /// since NATIVE3 §1: live, the nested mount lost the overlay's screen-space size (a nested
    /// canvas is no longer driven to the screen; its rect read 100×100) so
    /// <see cref = "ModsWorkspaceChrome.SyncFrame"/> reported <c>no-overlay</c> and laid out the
    /// fallback frame, while the panes — separate top-level <c>overlay-N</c> canvases placed
    /// from the same screen-space frame — cannot be parented under the page at all. The chrome
    /// root therefore stays a top-level <c>ScreenSpaceOverlay</c> canvas on both routes and the
    /// frame is read exactly as on the imitation route (<c>ViewParent</c> plus the footer union
    /// through <see cref = "ModsWorkspaceChrome.ReadNativeFrameExtent"/>); the workspace follows
    /// <c>CurrentView</c> through the native-route tick (close when the mapper moves off the
    /// owned page, detach when the menu goes).
    /// </summary>
    internal const bool NativeRouteMountsChrome = false;
    /// <summary><see cref = "ModsMenu.Close"/> reason when the mapper moved off the owned page.</summary>
    internal const string NativeRouteCloseReason = "native-tab";
    internal const string EntryOpenNativeSelect = "native-select";
    /// <summary>
    /// NATIVE4: the detach reason logged by the Core unload path —
    /// <c>Mods top tab detached (native route, core-unload)</c>. Its absence from a client log
    /// across a <c>Core reload gen</c> line is the signature of the regression this reason exists
    /// to make visible: the owned <c>StateToView</c> outlived the generation that made it.
    /// </summary>
    internal const string NativeRouteUnloadReason = "core-unload";
    /// <summary>
    /// <c>mods_ui status.route</c>: <c>native</c> while an owned eighth outer tab is registered
    /// with the game's mapper, <c>imitation</c> otherwise (including the test build).
    /// </summary>
    internal static NativeRouteStatus CurrentRoute()
    {
        return default !;
    }

    /// <summary><c>mods_ui status.nativeRoute</c> / <c>rects.detail.nativeRoute</c>; read by Dev through reflection (no InternalsVisibleTo).</summary>
    internal static Dictionary<string, object?> DescribeNativeRoute()
    {
        return default !;
    }

    internal static string RouteName()
    {
        return default !;
    }

    internal static bool NativeRouteActive
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// Owned click-blocker canvas. Exact name used by the install-time stale-root
    /// sweep and by <c>mods_ui hit</c>. Do not rename.
    /// </summary>
    internal const string BackdropObjectName = "progenitor-ui-core-mods-background";
    /// <summary>Child Image under <see cref = "BackdropObjectName"/> that eats clicks.</summary>
    internal const string CurtainChildName = "curtain";
    internal const string CurtainDropClose = "close";
    internal const string CurtainDropLifecycle = "lifecycle";
    internal const string CurtainDropRelease = "release";
    /// <summary>
    /// TickBody used to wait this many frames with <c>_menu</c> held and <c>_button</c> null
    /// before creating another owned tab. The rescan is skipped while the owned tab is alive.
    /// </summary>
    internal const int TopTabRescanFrames = 15;
    /// <summary>
    /// Native title-list child kinds. Mirrors <c>MenuEntryType</c>
    /// without taking a game reference into the test build.
    /// </summary>
    internal enum NativeMenuSiblingKind
    {
        Button = 0,
        Divider = 1,
        Spacing = 2,
    }

    /// <summary>
    /// Where the owned main-menu Mods entry is parented.
    /// <see cref = "NativeList"/> is <c>MainMenuNewView.MenuCollection.ButtonsParent</c>.
    /// <see cref = "ViewCorner"/> is the top-right of the
    /// view: used when that container is missing, or when the inline self-check
    /// rejects a visibly wrong row (wrong label, not interactable, wrong size,
    /// or an actual overlap). A seventh row is not a corner reason — reclaim
    /// space above CONTINUE so EXIT stays clear of <c>LinkButtonSet</c>.
    /// </summary>
    internal enum MainMenuEntryParent
    {
        NativeList = 0,
        ViewCorner = 1,
    }

    /// <summary>
    /// How the owned main-menu Mods entry is built. Cloning a live <c>MenuButton</c>
    /// is rejected: that type owns <c>LocalizationKey</c>
    /// and <c>Update</c> re-applies the donor's
    /// string every frame, so a clone of OPTIONS keeps reading OPTIONS. The inline
    /// row is hand-built to match the donor TMP; the corner button is used when the
    /// list is missing or the inline self-check fails for a visibly wrong row.
    /// </summary>
    internal enum MainMenuEntryChrome
    {
        ClonedNative = 0,
        HandBuiltInline = 1,
        HandBuiltCorner = 2,
    }

    /// <summary>
    /// Why an inline title-list entry was torn down (or never attached).
    /// <see cref = "None"/> with a corner plan means the native list was missing.
    /// </summary>
    internal enum InlineCheckFailure
    {
        None = 0,
        WrongLabel = 1,
        NotInteractable = 2,
        Dimmed = 3,
        OutsideContainer = 4,
        OverlapsFollowing = 5,
        FollowingOverlapsIcons = 6,
        /// <summary>
        /// Retained for logs and older tests. Not a corner reason: reclaim
        /// space rather than falling back.
        /// </summary>
        NoRoom = 7,
        TypographyMismatch = 8,
        NotAboveContinue = 9,
    }

    /// <summary>
    /// Layout component on <c>ButtonsParent</c>, if any. Prefab data, not in the game's metadata —
    /// production reads it and the attach log names the branch.
    /// </summary>
    internal enum NativeListLayout
    {
        VerticalGroup = 0,
        HorizontalGroup = 1,
        None = 2,
    }

    internal readonly record struct MainMenuEntryPlan
    {
        internal MainMenuEntryParent Parent { get; init; }
        internal MainMenuEntryChrome Chrome { get; init; }
        internal NativeListLayout Layout { get; init; }
        internal int SiblingIndex { get; init; }
        internal int CloneDonorIndex { get; init; }
        internal InlineCheckFailure FallbackReason { get; init; }
        internal bool ParentsToNativeList => default !;
        internal bool UsesCornerAnchors => default !;
    }

    /// <summary>
    /// Caption the title-list entry must resolve to. Native neighbors are
    /// all-caps (CONTINUE / PLAY / OPTIONS); a clone that still reads OPTIONS
    /// after <c>MenuButton.Update</c> re-applies its <c>LocalizationKey</c> fails
    /// the self-check.
    /// </summary>
    internal const string MainMenuEntryLabel = "MODS";
    /// <summary>
    /// Axis-aligned rect in Unity screen pixels. Y is the bottom edge and
    /// height extends upward (origin bottom-left), matching
    /// <c>RectTransformUtility.WorldToScreenPoint</c>. A PNG / coordinator
    /// row with Y=0 at the top of the client is <c>screenHeight - y</c>.
    /// </summary>
    internal readonly struct MenuRect
    {
        internal float X { get; init; }
        internal float Y { get; init; }
        internal float Width { get; init; }
        internal float Height { get; init; }
        internal float Left => default !;
        internal float Right => default !;
        internal float Bottom => default !;
        internal float Top => default !;

        internal bool Overlaps(MenuRect other, float epsilon = 0.5f)
        {
            return default !;
        }

        internal bool Contains(MenuRect inner, float epsilon = 0.5f)
        {
            return default !;
        }

        /// <summary>
        /// Clear space between this rect's bottom edge and <paramref name = "below"/>'s
        /// top. Positive when this rect sits fully above <paramref name = "below"/>;
        /// zero or negative when they touch or overlap. Y is Unity's (up is larger).
        /// </summary>
        internal float ClearanceAbove(MenuRect below)
        {
            return default !;
        }

        internal MenuRect Union(MenuRect other)
        {
            return default !;
        }

        /// <summary>
        /// Build from two corners already in Unity screen pixels (Y up).
        /// Production gets those from <c>WorldToScreenPoint</c> of world
        /// corners; tests pass the same space.
        /// </summary>
        internal static MenuRect FromScreenCorners(float x0, float y0, float x1, float y1)
        {
            return default !;
        }

        /// <summary>
        /// Build from a screenshot band: Y=0 at the top of the client, Y
        /// increasing downward — the quantity a PNG row scan reports.
        /// Flipped with <see cref = "ScreenshotYToUnityScreen"/>.
        /// </summary>
        internal static MenuRect FromScreenshot(float left, float screenshotTop, float width, float screenshotBottom, float screenHeight)
        {
            return default !;
        }
    }

    /// <summary>
    /// PNG / coordinator row (Y=0 at the top of the client) to Unity screen
    /// Y (origin bottom-left). The same flip
    /// <c>RectTransformUtility.WorldToScreenPoint</c> needs before it matches
    /// a screenshot scan.
    /// </summary>
    internal static float ScreenshotYToUnityScreen(float screenshotY, float screenHeight)
    {
        return default !;
    }

    /// <summary>Client size of the capture that measured the 3-pixel EXIT/icon gap.</summary>
    internal const float TitleScreenWidthPx = 3840f;
    internal const float TitleScreenHeightPx = 1080f;
    /// <summary>
    /// Coordinator PNG rows (Y=0 at the top) at <see cref = "TitleScreenHeightPx"/>.
    /// Generation 12 (six native rows, <c>41-title-gen12.png</c>) left EXIT
    /// glyphs at 947 and icons at 1000 — 53px. Generation 10 (inline seventh
    /// row, no lift) pushed EXIT to 997 — 3px: the owned row costs 50px,
    /// not <see cref = "NativeTitlePitchPx"/>. Generation 13 lifted by 74px
    /// and tucked MODS 30px under RISING. A 50px lift predicts MODS 384..406,
    /// CONTINUE 470..498, EXIT 925..947. Convert with
    /// <see cref = "ScreenshotYToUnityScreen"/>.
    /// </summary>
    internal const float TitleScreenIconTopPx = 1000f;
    internal const float TitleScreenExitBottomGen11Px = 947f;
    internal const float TitleScreenExitBottomGen10Px = 997f;
    internal const float TitleScreenRisingTopPx = 310f;
    internal const float TitleScreenRisingBottomPx = 330f;
    internal const float TitleScreenModsTopPx = 384f;
    internal const float TitleScreenModsBottomPx = 406f;
    internal const float TitleScreenContinueTopPx = 470f;
    internal const float TitleScreenContinueBottomPx = 498f;
    internal const float TitleScreenExitTopPx = 925f;
    /// <summary>
    /// Secondary-entry glyph pitch at 3840×1080 (LOAD GAME → CINEMATICS →
    /// OPTIONS). Not the owned-row cost: MODS uses the smaller secondary
    /// font, so one extra row is <see cref = "SeventhRowLiftPx"/> tall.
    /// </summary>
    internal const float NativeTitlePitchPx = 74f;
    /// <summary>
    /// Seventh-row lift at 3840×1080, and the measured height of the owned
    /// MODS row. Generation 10 (row present, no lift) put EXIT at 997;
    /// generations 11–12 (no row) put EXIT at 947 — the row costs 50px,
    /// not <see cref = "NativeTitlePitchPx"/>. Lifting by 74 tucked MODS
    /// under RISING (30px gap). Lifting by 50 restores EXIT to 947
    /// (53px above the icons) and leaves 54px below RISING.
    /// </summary>
    internal const float SeventhRowLiftPx = 50f;
    /// <summary>
    /// RISING (bottom 330) to CONTINUE (top 470) at 3840×1080. More than
    /// two native pitches of slack above the list; a seventh row consumes
    /// <see cref = "SeventhRowLiftPx"/> of it so EXIT does not move down.
    /// </summary>
    internal const float NativeRisingToContinuePx = 160f;
    /// <summary>TMP / graphic color sampled for the enabled-appearance check.</summary>
    internal readonly record struct MenuColor
    {
        internal float R { get; init; }
        internal float G { get; init; }
        internal float B { get; init; }
        internal float A { get; init; }
        /// <summary>Unselected native title caption; also the hand-built fallback.</summary>
        internal static MenuColor NativeEnabled { get; }
        /// <summary>
        /// TITLEREST — the color the native title entries actually rasterize at when they are not
        /// hovered, and the one the owned MODS entry rests at.
        ///
        /// <para>
        /// Measured, not assumed: on this build at 3840x1080, the brightest glyph pixel of PLAY,
        /// LOAD GAME, CINEMATICS, OPTIONS and EXIT is rgb(186,217,222) with the pointer away, and
        /// rgb(255,255,255) with the pointer on the entry — so the native highlight is the caption
        /// going to white from this, and this is the only value that makes an owned row read as one
        /// of the six rather than as the one disabled item in the list.
        /// </para>
        ///
        /// <para>
        /// It is a constant rather than a read of the donor because the donor does not carry it:
        /// the live OPTIONS <c>ButtonText.color</c> reads pure white at every moment this code can
        /// sample it, while the row it draws does not. <see cref = "NativeEnabled"/> stays as the
        /// enabled-appearance <b>check</b> threshold it has always been; this is the paint.
        /// </para>
        /// </summary>
        internal static MenuColor NativeTitleRest { get; }
    }

    /// <summary>
    /// Resolved values on the TMP (and its drawing transform) that actually
    /// rasterizes a title-list caption. Copied from a live native sibling at
    /// attach — never hard-coded — so the owned row follows the game's styling.
    /// <see cref = "FontAssetName"/> is the drawing TMP's font asset; empty when
    /// a test does not care about the face.
    /// </summary>
    internal readonly record struct MenuTypography
    {
        internal string FontAssetName { get; init; }
        internal float FontSize { get; init; }
        internal float CharacterSpacing { get; init; }
        internal float WordSpacing { get; init; }
        internal bool EnableAutoSizing { get; init; }
        internal float FontSizeMin { get; init; }
        internal float FontSizeMax { get; init; }
        internal float ScaleX { get; init; }
        internal float ScaleY { get; init; }

        public MenuTypography()
        {
        }
    }

    /// <summary>
    /// Caption interaction state. Native title rows swap
    /// <c>MenuButton._FontStandard</c> / <c>_FontHover</c> in
    /// <c>OnPointerEnter</c> / <c>OnPointerExit</c>
    /// — that font swap is the red/bright glow, not a
    /// <c>Selectable</c> color tint. A cloned <c>MenuButton</c> would
    /// receive it from the native view; a hand-built row must apply the
    /// same fonts on the same pointer edges and restore on host destroy.
    /// </summary>
    internal enum CaptionHoverState
    {
        Normal = 0,
        Highlighted = 1,
    }

    /// <summary>
    /// Resolved drawing values of a caption in one hover state. Highlighted
    /// uses the sibling's <c>_FontHover</c> (name + the sibling's size and
    /// tracking); normal uses <c>_FontStandard</c>. Color is not the glow.
    /// </summary>
    internal readonly record struct MenuHoverLook
    {
        internal string FontAssetName { get; init; }
        internal float FontSize { get; init; }
        internal float CharacterSpacing { get; init; }
        internal float WordSpacing { get; init; }
        internal float ScaleX { get; init; }
        internal float ScaleY { get; init; }

        public MenuHoverLook()
        {
        }
    }

    /// <summary>
    /// Minimum clear gap, in Unity screen pixels, between the rendered EXIT
    /// glyphs and the social-icon graphics. 40px at 3840×1080 is one icon-row
    /// height (live icons and the fixtures are ~40px tall). The gen-10 capture
    /// had 3px — a collision. Layout-slot world corners are not this quantity.
    /// Screenshot Y of EXIT's glyph bottom must stay at or above this floor
    /// (icons at 1000 → EXIT bottom ≤ 960).
    /// </summary>
    internal const float MinIconClearance = 40f;
    /// <summary>
    /// Screenshot Y (top-down) past which EXIT's glyph bottom would leave
    /// less than <see cref = "MinIconClearance"/> above the icon row at
    /// <see cref = "TitleScreenIconTopPx"/>. A lift that predicts past this
    /// must not ship.
    /// </summary>
    internal const float MaxExitScreenshotY = TitleScreenIconTopPx - MinIconClearance;
    /// <summary>
    /// Minimum clear gap, in Unity screen pixels, between the RISING
    /// wordmark glyphs and the owned MODS glyphs. 48px at 3840×1080 is
    /// enough for MODS to read as the first menu row rather than a title
    /// caption (generation 13's 74px lift left 30px — visually bound to
    /// the wordmark, and closer still to the red underline under RISING).
    /// A 50px lift predicts 54px. Must hold together with
    /// <see cref = "MinIconClearance"/>; neither bound may be met by
    /// breaking the other.
    /// </summary>
    internal const float MinRisingClearance = 48f;
    /// <summary>
    /// Preferred EXIT-to-icon gap at 3840×1080: the native six-row gap
    /// (generation 12 measured 53px, EXIT glyphs ending at 947, icons at
    /// 1000). A seventh row lifts <c>ButtonsParent</c> by
    /// <see cref = "SeventhRowLiftPx"/> into the 160px RISING–CONTINUE
    /// band so CONTINUE–EXIT stay put and this gap is restored.
    /// </summary>
    internal const float TargetIconClearance = 53f;
    /// <summary>
    /// Resolved TMP <c>fontSize</c> may differ from a sibling by this much
    /// before the inline self-check corners. Half a point: native siblings
    /// share <c>MenuButtonSettings.TextSize</c> and should match exactly;
    /// 0.5 still absorbs one auto-size rounding step.
    /// </summary>
    internal const float FontSizeTolerance = 0.5f;
    /// <summary>
    /// TMP <c>characterSpacing</c> / <c>wordSpacing</c> are in 1/100 em.
    /// One unit is a sub-pixel shift at title sizes; native siblings share
    /// the same tracking, so 1 is a tight match that still ignores noise.
    /// </summary>
    internal const float SpacingTolerance = 1f;
    /// <summary>
    /// Lossy scale on the drawing transform. 5% is well below the live
    /// "lesser item" mismatch (visibly about half size).
    /// </summary>
    internal const float ScaleTolerance = 0.05f;
    /// <summary>
    /// Geometry of the corner fallback. Matches the previous top-right inset so a
    /// missing native list still yields a clickable Mods button.
    /// </summary>
    internal readonly record struct MainMenuCornerGeometry
    {
        internal float AnchorMinX { get; init; }
        internal float AnchorMinY { get; init; }
        internal float AnchorMaxX { get; init; }
        internal float AnchorMaxY { get; init; }
        internal float PivotX { get; init; }
        internal float PivotY { get; init; }
        internal float AnchoredX { get; init; }
        internal float AnchoredY { get; init; }
        internal float Width { get; init; }
        internal float Height { get; init; }
        internal bool RaycastTarget { get; init; }
    }

    internal static MainMenuCornerGeometry CornerFallbackGeometry { get; }
    /// <summary>
    /// Stock title-screen button-type siblings: CONTINUE, PLAY, LOAD GAME,
    /// CINEMATICS, OPTIONS, EXIT. Mods inserts at index 0 (above CONTINUE).
    /// CONTINUE's subtitle (<c>MenuButton.AdditionalText</c>)
    /// is a child of that button, not a <c>ButtonsParent</c> sibling, so an
    /// insert at the first button index cannot split the pairing.
    /// </summary>
    internal static NativeMenuSiblingKind[] TypicalTitleSiblings { get; }

    internal static bool CornerFallbackIsUsable(MainMenuCornerGeometry geometry)
    {
        return default !;
    }

    /// <summary>
    /// Sibling index for Mods among the native list. Insert at the first
    /// button-type child so MODS sits above CONTINUE (or above PLAY when
    /// CONTINUE is hidden). Dividers and spacers above that first button stay
    /// put; <c>AdditionalText</c> is not a list sibling.
    /// </summary>
    internal static int ModsSiblingIndex(IReadOnlyList<NativeMenuSiblingKind> siblings)
    {
        return default !;
    }

    /// <summary>
    /// Typography / row-height donor: OPTIONS (second-to-last button), a
    /// single-line peer. CONTINUE is the first button and carries
    /// <c>AdditionalText</c>, so its row is taller than a typical caption.
    /// Falls back to the only remaining button, or -1 when the list has none.
    /// </summary>
    internal static int CloneDonorIndex(IReadOnlyList<NativeMenuSiblingKind> siblings)
    {
        return default !;
    }

    internal static MainMenuEntryPlan DecideMainMenuEntry(bool buttonsParentPresent, IReadOnlyList<NativeMenuSiblingKind> siblings, bool donorAvailable, NativeListLayout layout, bool listHasRoom = true)
    {
        return default !;
    }

    internal static MainMenuEntryPlan CornerPlan(InlineCheckFailure reason)
    {
        return default !;
    }

    /// <summary>
    /// Instantiate can still fail after a plan chose a clone. Stay in the native
    /// list with a hand-built row rather than disappearing — the post-attach
    /// self-check then corners if that row is still wrong.
    /// </summary>
    internal static MainMenuEntryPlan AfterCloneAttempt(MainMenuEntryPlan plan, bool cloneSucceeded)
    {
        return default !;
    }

    /// <summary>
    /// A cloned <c>MenuButton</c> still carries the donor <c>LocalizationKey</c>.
    /// <c>Update</c> writes that key's string
    /// onto <c>ButtonText</c> every frame; <c>LocalizedText.LateUpdate</c>
    /// does the same when the wrapper was not actually removed.
    /// The resolved caption is the key's string, not the TMP value we assigned.
    /// </summary>
    internal static string ResolveLabelAfterReapply(string assignedText, string? localizationKeyText, bool nativeReapplies)
    {
        return default !;
    }

    internal static bool LabelReadsMods(string? resolved)
    {
        return default !;
    }

    /// <summary>
    /// Dimmer-than-neighbor check: a disabled <c>Selectable</c> color (or a
    /// leftover Disabled tween after <c>SetActive(false)</c>) drops alpha or
    /// luminance below the sibling native caption.
    /// </summary>
    internal static bool AppearanceMatchesSibling(MenuColor entry, MenuColor sibling)
    {
        return default !;
    }

    /// <summary>
    /// Resolved, rendered typography on the drawing TMP must match a live
    /// sibling within <see cref = "FontSizeTolerance"/> / <see cref = "SpacingTolerance"/>
    /// / <see cref = "ScaleTolerance"/>. Comparing against the same prefab we
    /// copied from would pass while the pixels stayed wrong. Font-asset name
    /// is exact when either side names one (empty names are ignored so a test
    /// that only varies size still exercises the numeric check).
    /// </summary>
    internal static bool TypographyMatchesSibling(MenuTypography entry, MenuTypography sibling)
    {
        return default !;
    }

    /// <summary>
    /// Pointer enter lights the caption; pointer exit restores it. The native
    /// view never sees this hand-built row, so the owned EventTrigger is the
    /// only caller of these edges.
    /// </summary>
    internal static CaptionHoverState AfterPointer(CaptionHoverState _, bool enter)
    {
        return default !;
    }

    /// <summary>
    /// Destroying the main-menu view while the pointer is over MODS never
    /// delivers PointerExit. The next attach is a new GameObject in Normal.
    /// </summary>
    internal static CaptionHoverState AfterHostDestroyed(CaptionHoverState _)
    {
        return default !;
    }

    internal static MenuHoverLook ResolveCaptionLook(CaptionHoverState state, MenuHoverLook normal, MenuHoverLook highlighted)
    {
        return default !;
    }

    internal static bool HoverLookMatchesSibling(MenuHoverLook entry, MenuHoverLook sibling)
    {
        return default !;
    }

    /// <summary>
    /// Highlighted look copied from a live sibling: the hover font asset name
    /// plus that sibling's resolved size, tracking and scale. Size is not
    /// hard-coded; a game restyle of the title list follows automatically.
    /// </summary>
    internal static MenuHoverLook HighlightedLookFromSibling(string hoverFontAssetName, MenuTypography sibling)
    {
        return default !;
    }

    internal static MenuHoverLook NormalLookFromSibling(string standardFontAssetName, MenuTypography sibling)
    {
        return default !;
    }

    /// <summary>
    /// True when EXIT (or the last native row) sits on or too close to the
    /// social-icon row. Both rects must be Unity screen pixels of the things
    /// that draw (TMP <c>textBounds</c> / icon graphics), not layout slots.
    /// <see cref = "MenuRect.Overlaps"/> is a hard AABB cross (epsilon 0.5); a
    /// remaining gap smaller than <see cref = "MinIconClearance"/> is the
    /// near-collision that check misses.
    /// </summary>
    internal static bool FollowingTooCloseToIcons(MenuRect following, MenuRect icons)
    {
        return default !;
    }

    /// <summary>
    /// MODS tucked under the RISING wordmark: overlap, or a clear gap
    /// smaller than <see cref = "MinRisingClearance"/>. Same screen-space
    /// quantity as <see cref = "FollowingTooCloseToIcons"/>, at the top of
    /// the list rather than the bottom.
    /// </summary>
    internal static bool TitleEntryTooCloseToWordmark(MenuRect wordmark, MenuRect entry)
    {
        return default !;
    }

    /// <summary>
    /// Extra <c>ButtonsParent</c> lift in screen pixels so a post-insert
    /// EXIT-glyph-to-icon gap meets <see cref = "MinIconClearance"/>. The list
    /// mechanism is this lift (or a spacing shrink), not an EXIT coordinate
    /// nudge.
    /// </summary>
    internal static float ExtraLiftForIconClearance(float gapAfterInsert)
    {
        return default !;
    }

    /// <summary>
    /// Extra lift that restores <see cref = "TargetIconClearance"/> (the native
    /// six-row gap) so CONTINUE–EXIT stay put. For the measured gen-10 3px
    /// gap this is 50px — the same as <see cref = "SeventhRowLiftPx"/> because
    /// the owned row costs 50px, not <see cref = "NativeTitlePitchPx"/>.
    /// </summary>
    internal static float ExtraLiftForTargetClearance(float gapAfterInsert)
    {
        return default !;
    }

    /// <summary>
    /// Scale a 3840×1080 PNG measurement to the live client height. The title
    /// canvas is <c>ScaleWithScreenSize</c> match-height, so pitches track
    /// <c>Screen.height / 1080</c> — not a layout-slot world-corner pair.
    /// </summary>
    internal static float ScaledTitlePx(float pxAt1080, float screenHeight)
    {
        return default !;
    }

    /// <summary>
    /// Seventh-row lift in screen pixels: the measured owned-row cost
    /// (<see cref = "SeventhRowLiftPx"/>), scaled to the live height. This is
    /// the amount <c>ButtonsParent</c> moves up — not
    /// <see cref = "NativeTitlePitchPx"/>.
    /// </summary>
    internal static float PreferredSeventhRowLift(float screenHeight)
    {
        return default !;
    }

    /// <summary>
    /// Slack above CONTINUE. Ancestor measurement can read 0 when the
    /// immediate parent wraps the list; the live title still has the
    /// RISING–CONTINUE band (<see cref = "NativeRisingToContinuePx"/>).
    /// </summary>
    internal static float TitleListHeadroom(float measuredRoomAbove, float screenHeight)
    {
        return default !;
    }

    /// <summary>
    /// Screenshot Y (top-down) of EXIT's glyph bottom after inserting one
    /// row of <paramref name = "insertPitch"/> and lifting the container by
    /// <paramref name = "containerLift"/>. Native gen-12 is 947; gen-10 (no
    /// lift, 50px row) is 997. Insert 50 and lift 50 keeps EXIT at 947;
    /// assuming insert 74 was the MENU8 error that produced a 74px lift.
    /// </summary>
    internal static float PredictExitScreenshotY(float nativeExitBottomScreenshotY, float insertPitch, float containerLift)
    {
        return default !;
    }

    /// <summary>
    /// Translate both vertical offsets up by <paramref name = "localLift"/>.
    /// <c>offsetMin.y</c> / <c>offsetMax.y</c> is the property that moves a
    /// stretched <c>ButtonsParent</c>; a lone <c>anchoredPosition</c> write
    /// does not. Point anchors update <c>anchoredPosition</c> as a
    /// consequence. Both edges move so a ContentSizeFitter that already grew
    /// the list downward is canceled and EXIT stays put.
    /// </summary>
    internal static void TranslateOffsetsUp(ref float offsetMinY, ref float offsetMaxY, float localLift)
    {
    }

    /// <summary>
    /// Both attach conditions together: MODS at sibling 0 (above CONTINUE)
    /// and EXIT glyphs at least <see cref = "MinIconClearance"/> Unity screen
    /// pixels above the icon graphics. Either failing fails the check.
    /// Rects are resolved screen space (Y up), not layout slots.
    /// </summary>
    internal static bool MeetsInlineAndClearance(int siblingIndex, MenuRect exit, MenuRect icons)
    {
        return default !;
    }

    /// <summary>
    /// Two-sided list bounds: <see cref = "MeetsInlineAndClearance"/> plus a
    /// minimum gap between RISING and MODS. A lift that restores the icon
    /// gap by tucking MODS under the wordmark fails, and a lift that frees
    /// MODS by pushing EXIT past <see cref = "MaxExitScreenshotY"/> fails.
    /// Neither bound may be met at the other's expense.
    /// </summary>
    internal static bool MeetsInlineAndClearance(int siblingIndex, MenuRect exit, MenuRect icons, MenuRect mods, MenuRect rising)
    {
        return default !;
    }

    /// <summary>
    /// Slack above the list among ancestor rects. The immediate parent often
    /// wraps <c>ButtonsParent</c> tightly (zero local headroom) while the
    /// view still has hundreds of pixels between the title and CONTINUE.
    /// </summary>
    internal static float RoomAboveFromAncestors(IReadOnlyList<MenuRect> ancestors, MenuRect container)
    {
        return default !;
    }

    /// <summary>
    /// Layout-system plan that restores icon clearance after a seventh row
    /// consumes the native gap: lift the list into <paramref name = "roomAbove"/>
    /// first (keeps native spacing, <see cref = "SeventhRowLiftPx"/> so
    /// CONTINUE–EXIT stay put), else shrink <c>VerticalLayoutGroup.spacing</c>
    /// across <paramref name = "gapCount"/> gaps.
    /// <see cref = "ListRoomPlan.HasRoom"/> is false only when the min gap
    /// cannot be reached; that is not a corner reason.
    /// </summary>
    internal static ListRoomPlan PlanClearanceRoom(float gapAfterInsert, float roomAbove, float spacing, int gapCount, float preferredLift = SeventhRowLiftPx)
    {
        return default !;
    }

    /// <summary>
    /// Clearance is the quantity that matters for the icon row. A stack that
    /// cannot fit the clearance-reserved box must not veto a lift that
    /// restores the EXIT-to-icon gap from view headroom. A failed stack plan
    /// must not zero a lift the clearance plan already computed.
    /// </summary>
    internal static ListRoomPlan CombineRoomPlans(ListRoomPlan stack, ListRoomPlan clearance)
    {
        return default !;
    }

    internal static InlineCheckFailure EvaluateInlineEntry(string resolvedLabel, bool interactable, MenuColor entryColor, MenuColor siblingColor, MenuRect entry, MenuRect container, MenuRect following, MenuRect? iconRow, MenuTypography? entryTypography = null, MenuTypography? siblingTypography = null, MenuRect? lastEntry = null, int siblingIndex = 0)
    {
        return default !;
    }

    internal static MainMenuEntryPlan AfterInlineCheck(MainMenuEntryPlan plan, InlineCheckFailure failure)
    {
        return default !;
    }

    internal static float StackHeight(int count, float rowHeight, float spacing, float padding)
    {
        return default !;
    }

    internal static bool NativeListHasRoom(float availableHeight, int countAfterInsert, float rowHeight, float spacing, float padding)
    {
        return default !;
    }

    /// <summary>
    /// Reduced <c>VerticalLayoutGroup.spacing</c> that lets <paramref name = "countAfterInsert"/>
    /// rows fit in <paramref name = "availableHeight"/>, or null when even spacing 0 overflows.
    /// Shrinking spacing is the layout-system way to make room; it is not a coordinate nudge.
    /// </summary>
    internal static float? SpacingThatFits(float availableHeight, int countAfterInsert, float rowHeight, float padding, float currentSpacing)
    {
        return default !;
    }

    /// <summary>
    /// How tall the title list may grow before EXIT meets the social-icon row
    /// (<c>MainMenuNewView.LinkButtonSet</c>). Both rects are
    /// Unity screen pixels (Y up). Icons sit below the list (smaller Y); the
    /// room is from the list top down to the icon-graphic top, minus
    /// <see cref = "MinIconClearance"/> so a seventh row cannot spend the last
    /// of that gap. A stack that still cannot fit is lifted from view
    /// headroom rather than cornered.
    /// </summary>
    internal static float AvailableListHeight(MenuRect container, MenuRect? iconRow)
    {
        return default !;
    }

    /// <summary>
    /// Slack above the list inside its immediate parent. Used to lift the
    /// container rect (not EXIT) so a seventh row keeps native spacing.
    /// </summary>
    internal static float RoomAboveContainer(MenuRect parent, MenuRect container)
    {
        return default !;
    }

    /// <summary>
    /// Layout-system plan for inserting one more native-height row: keep the
    /// current spacing if it already fits under <paramref name = "availableHeight"/>
    /// (which already reserves <see cref = "MinIconClearance"/>); otherwise lift
    /// the container into <paramref name = "roomAbove"/> (capped at one extra
    /// row) so native spacing stays; otherwise shrink
    /// <c>VerticalLayoutGroup.spacing</c>. A null-room plan is not a corner
    /// reason — the attach path still inserts and reclaims from view headroom.
    /// </summary>
    internal readonly record struct ListRoomPlan
    {
        internal bool HasRoom { get; init; }
        internal float Spacing { get; init; }
        internal float ContainerLift { get; init; }
    }

    internal static ListRoomPlan PlanListRoom(float availableHeight, float roomAbove, int countAfterInsert, float rowHeight, float spacing, float padding)
    {
        return default !;
    }

    /// <summary>
    /// Same as <see cref = "PlanListRoom"/> but the stack height is measured from
    /// the live children plus one extra native-height row. CONTINUE's
    /// <c>AdditionalText</c> makes that first native row taller than OPTIONS;
    /// a uniform <c>count × rowHeight</c> undercounts and spends the icon gap.
    /// </summary>
    internal static ListRoomPlan PlanInsertRoom(float availableHeight, float roomAbove, float stackAfterInsert, float addedRowHeight, float spacing, int gapCount)
    {
        return default !;
    }

    /// <summary>
    /// Content height of the live children, or a uniform fallback when the
    /// rects cannot be read. Does not include the owned Mods row.
    /// </summary>
    internal static float StackHeightFromRows(IReadOnlyList<float> heights, float spacing, float padding)
    {
        return default !;
    }

    internal static string FormatInlineFailure(InlineCheckFailure failure)
    {
        return default !;
    }

    internal static string FormatMainMenuAttachLog(MainMenuEntryPlan plan)
    {
        return default !;
    }

    /// <summary>
    /// The main-menu view is created and destroyed as the player moves between
    /// screens. Drop the owned entry with the old view so it cannot leak, then
    /// the existing 30-frame scan re-attaches on the next one. An inactive
    /// host we hid ourselves is not a drop — that is the title-view hold.
    /// </summary>
    internal static bool ShouldDropMainMenuHost(bool hostReported, bool hostAlive, bool hostActiveInHierarchy, bool clientWorldPresent, bool titleViewHeldByUs = false)
    {
        return default !;
    }

    /// <summary>
    /// Hide/restore of <c>MainMenuNewView</c> chrome while the Mods workspace
    /// is up at the title. Do not <c>SetActive(false)</c> the view root: that
    /// stops <c>VideoPlayer</c> and reactivation does not Play (live gen6:
    /// <c>isPlaying</c> false, center-band black until a native Play→Back).
    /// Hide direct children except <c>BackgroundImage</c> (metadata
    /// <c>VideoImage</c> / <c>StunVideoPlayer</c> on
    /// <c>BackgroundImage/RawImage</c>). <c>Content</c> holds
    /// <c>SideBar/HomeViewInteractables</c> (owned MODS entry), the news/DLC
    /// carousel, and <c>LinkButtonSet</c>; <c>SLS logo</c> is a sibling.
    /// The Play-fog clone at band 4998 covers the running video. Restore
    /// re-shows the hidden children on close, Escape, every unload reason,
    /// host destroy, and an exception mid-open. Never <c>GoToView</c>.
    /// </summary>
    internal readonly struct TitleViewHold
    {
        internal const string BackgroundChildName = "BackgroundImage";
        internal const string ContentChildName = "Content";
        internal const string LogoChildName = "SLS logo";
        internal const string ModsEntryParentName = "HomeViewInteractables";
        internal bool Held { get; init; }
        internal bool RestoreActive { get; init; }
        internal bool ContentHidden { get; init; }
        internal bool BackgroundKept { get; init; }
        internal bool VideoKeptPlaying { get; init; }
        internal bool RootKeptActive { get; init; }

        internal static TitleViewHold Hide(TitleViewHold current, bool viewPresent, bool viewActive)
        {
            return default !;
        }

        internal static TitleViewHold Restore(TitleViewHold current)
        {
            return default !;
        }

        internal static TitleViewHold AfterExceptionDuringOpen(TitleViewHold current)
        {
            return default !;
        }

        internal static TitleViewHold AfterUnload(TitleViewHold current, Progenitor.Plugins.PluginUnloadReason _)
        {
            return default !;
        }

        internal static TitleViewHold AfterEscape(TitleViewHold current)
        {
            return default !;
        }

        internal static TitleViewHold AfterClose(TitleViewHold current)
        {
            return default !;
        }

        /// <summary>Caller should hide content children (not the view root).</summary>
        internal static bool ShouldDeactivate(TitleViewHold previous, TitleViewHold next)
        {
            return default !;
        }

        /// <summary>Caller should re-show the hidden content children.</summary>
        internal static bool ShouldReactivate(TitleViewHold previous, TitleViewHold next)
        {
            return default !;
        }

        /// <summary>
        /// Never deactivate <c>MainMenu_V2</c>: that stops the castle video.
        /// </summary>
        internal static bool ShouldDeactivateRoot(TitleViewHold previous, TitleViewHold next)
        {
            return default !;
        }

        internal static bool KeepTitleBackgroundChild(string? name, bool hostsVideoImage, bool hostsVideoPlayer)
        {
            return default !;
        }

        internal static bool HideTitleContentChild(string? name, bool hostsVideoImage, bool hostsVideoPlayer)
        {
            return default !;
        }
    }

    /// <summary>
    /// Full-bleed clone of Play's <c>MenuBackgroundImage</c> while Mods is up at the
    /// title. Prefab first: <c>MainMenuCanvasBase.MenuViews</c>
    /// <c>ViewLocation.PlaySelect = 17</c> → <c>WeakAssetReference.GetAssetGuid</c>
    /// → <c>UIAssetSubSceneLoader_DefaultWorld.TryGetAsset&lt;GameObject&gt;</c>,
    /// the same call <c>ViewLocationSystem.OnUpdate</c> (native) uses
    /// for <c>CurrentViewGUID</c>. Instantiates only that child, never
    /// <c>PlaySelectMenuView_V2</c> and never <c>GoToView</c> / <c>SetState</c>.
    /// Live-clone is the fallback after one Play visit. Restoration matches
    /// <see cref = "TitleViewHold"/>.
    /// </summary>
    internal readonly struct PlayBackdropHold
    {
        internal const string SourcePrefab = "prefab";
        internal const string SourceLiveClone = "live-clone";
        internal const string SourceNone = "none";
        internal const string NativeObjectName = "MenuBackgroundImage";
        internal const string OwnedObjectName = "progenitor-ui-core-play-backdrop";
        internal const string TemplateObjectName = "progenitor-ui-core-play-backdrop-template";
        internal bool Held { get; init; }
        internal string Source { get; init; }
        internal string Sprite { get; init; }
        internal string Material { get; init; }
        internal string Shader { get; init; }

        internal static string NormalizeSource(string? source)
        {
            return default !;
        }

        /// <summary>
        /// Prefab without navigating, then a live Play instance / cached clone.
        /// <paramref name = "prefabReachable"/> is MenuViews+TryGetAsset or an
        /// unloaded-prefab <c>PlaySelectMenuView</c>. Live is a scene instance
        /// or a generation-scoped template cloned from one.
        /// </summary>
        internal static string Decide(bool prefabReachable, bool liveInstanceReachable)
        {
            return default !;
        }

        internal static bool Present(string? source)
        {
            return default !;
        }

        /// <summary>
        /// Backdrop canvas (4998) is strictly below panels (4999). Equal orders
        /// have no defined winner — the live 5000/5000 miss.
        /// </summary>
        internal static bool SitsBelowPanels(int cloneSorting, int panelsSorting)
        {
            return default !;
        }

        /// <summary>First sibling under the backdrop canvas, workspace art after it.</summary>
        internal static bool SitsBelowWorkspaceArt(int cloneSibling, int artSibling)
        {
            return default !;
        }

        internal static PlayBackdropHold Hide(PlayBackdropHold current, bool siteIsMainMenu, string? source)
        {
            return default !;
        }

        internal PlayBackdropHold WithAssets(string? sprite, string? material, string? shader)
        {
            return default !;
        }

        internal static PlayBackdropHold Restore(PlayBackdropHold current)
        {
            return default !;
        }

        internal static PlayBackdropHold AfterExceptionDuringOpen(PlayBackdropHold current)
        {
            return default !;
        }

        internal static PlayBackdropHold AfterUnload(PlayBackdropHold current, Progenitor.Plugins.PluginUnloadReason _)
        {
            return default !;
        }

        internal static PlayBackdropHold AfterEscape(PlayBackdropHold current)
        {
            return default !;
        }

        internal static PlayBackdropHold AfterClose(PlayBackdropHold current)
        {
            return default !;
        }

        /// <summary>Caller should destroy the displayed clone when this is true.</summary>
        internal static bool ShouldDestroy(PlayBackdropHold previous, PlayBackdropHold next)
        {
            return default !;
        }

        internal static Dictionary<string, object?> Describe(in PlayBackdropHold hold)
        {
            return default !;
        }
    }

    /// <summary>
    /// Play-view <c>MenuBackgroundImage</c> clone behind the title-site workspace.
    /// <c>mods_ui rects</c> / <c>scene</c> <c>playBackdrop</c> object.
    /// </summary>
    internal static Dictionary<string, object?> DescribePlayBackdrop()
    {
        return default !;
    }

    /// <summary>
    /// Hide/restore of <c>FullscreenMenu.CurrentView.Instance</c> while Mods is
    /// open from the top tab. Same first half as native <c>SetState</c>
    /// (SetState.c:118 <c>UIHelper.SetActive(Instance, false)</c>) without
    /// calling SetState: an unmatched state would destroy the view entity and
    /// still leave <c>_SelectedOuterTab</c> on Spellbook. Restoration is
    /// mandatory on close, Escape, every unload reason, host destroy, and an
    /// exception mid-open. A native tab click closes Mods then runs native
    /// <c>OnLeftClicked</c>, which SetState-replaces the instance.
    /// </summary>
    internal readonly struct HostedViewHold
    {
        internal bool Held { get; init; }
        internal bool RestoreActive { get; init; }

        internal static HostedViewHold Hide(HostedViewHold current, bool viewPresent, bool viewActive)
        {
            return default !;
        }

        internal static HostedViewHold Restore(HostedViewHold current)
        {
            return default !;
        }

        internal static HostedViewHold AfterExceptionDuringOpen(HostedViewHold current)
        {
            return default !;
        }

        internal static HostedViewHold AfterUnload(HostedViewHold current, Progenitor.Plugins.PluginUnloadReason _)
        {
            return default !;
        }

        internal static HostedViewHold AfterEscape(HostedViewHold current)
        {
            return default !;
        }

        internal static HostedViewHold AfterClose(HostedViewHold current)
        {
            return default !;
        }

        internal static bool ShouldDeactivate(HostedViewHold previous, HostedViewHold next)
        {
            return default !;
        }

        internal static bool ShouldReactivate(HostedViewHold previous, HostedViewHold next)
        {
            return default !;
        }

        internal static bool ShouldClearNativeHighlight(HostedViewHold hold)
        {
            return default !;
        }

        /// <summary>
        /// The hold deactivates only the hosted page instance
        /// (<c>_heldHostedGo</c>) and the header strip (InnerTabGroup). Footer
        /// chrome of the menu root — <c>EscapeMenuView.ConnectionInfo*</c> /
        /// <c>ReportABugButton</c> / <c>FAQButton</c> when those live on the
        /// hosted System page, or unnamed FullscreenMenu children — is not a
        /// separate deactivation target. HUD
        /// <c>BottomBarParent</c> is never held.
        /// </summary>
        internal static bool IsDeactivationTarget(bool isHostedInstance, bool isHeaderStrip)
        {
            return default !;
        }
    }

    /// <summary>
    /// Previously selected native outer tab and whether its selected visual
    /// (HighlightImage / ForceSelect / ForceHighlight / IsSelected) is cleared,
    /// read back from the drawing objects. <see cref = "NativeTabsLit"/> is the
    /// count of native tabs that currently draw selected. One <c>mods_ui rects</c>
    /// key plus <c>nativeTabsLit</c>.
    /// </summary>
    internal readonly struct OuterTabVisualStatus
    {
        internal string? SavedTab { get; init; }
        internal bool Cleared { get; init; }
        internal int NativeTabsLit { get; init; }
        internal string Detail => default !;
    }

    /// <summary>
    /// Native outer tabs whose drawing state is selected/highlighted, read from
    /// the objects (HighlightImage enabled+active, ForceSelect, ForceHighlight,
    /// IsSelected). 0 while Mods is held and the hold is actually driving those
    /// objects off; the prior count after close.
    /// </summary>
    internal static int NativeTabsLit
    {
        get
        {
            return default !;
        }
    }

    internal static OuterTabVisualStatus DescribeOuterTabVisual()
    {
        return default !;
    }

    /// <summary>
    /// Read-only native outer-tab drawing state for <c>mods_ui tabs</c>. Does
    /// not drive HighlightImage / ForceSelect. Tests use the last
    /// <see cref = "TickHeldDrawForTests"/> snapshot.
    /// </summary>
    internal static Dictionary<string, object?> DescribeOuterTabs()
    {
        return default !;
    }

    internal static bool ShouldDiscoverMainMenu(bool hostAlive, int scanCount, int interval = 30)
    {
        return default !;
    }

    /// <summary>
    /// TickBody's top-tab attach gate. Pass the host handle from <em>before</em> this
    /// tick's <c>_menu = found</c> so first discovery still attaches immediately
    /// (<c>!menuHeld</c>). False while the owned tab is alive and tracked.
    /// </summary>
    internal static bool ShouldAttachTopTab(bool menuHeld, bool buttonHeld, bool ownedTabAlive, bool ownedTabTracked, int scanCount, int scanThreshold = TopTabRescanFrames)
    {
        return default !;
    }

    /// <summary>
    /// One TickBody pass over the top-tab attach gate, including the scan counter.
    /// Increments only while the host was already held, no button, no owned tab.
    /// Does not zero the counter on the gate-false wait path — only on attach or
    /// while a live tracked tab is held. Host drop zeros it separately.
    /// </summary>
    internal static bool AdvanceTopTabAttachScan(ref int scan, bool menuHeldBeforeAssign, bool buttonHeld, bool ownedTabAlive, bool ownedTabTracked, int scanThreshold = TopTabRescanFrames)
    {
        return default !;
    }

    /// <summary>
    /// Whether TickBody should Drop the current top-tab host. A new C# wrapper for the
    /// same FullscreenMenu, or a replacement host that still has our owned tab, is not
    /// a destroy — Drop+Attach is what leaked one MODS entry per swap.
    /// </summary>
    internal static bool ShouldDropTopTabHost(bool menuHeld, bool foundAlive, bool sameHost, bool ownedTabAliveUnderFound)
    {
        return default !;
    }

    internal enum TopTabAttachKind
    {
        None = 0,
        Reuse = 1,
        Replace = 2,
        Create = 3,
    }

    /// <summary>
    /// Per-host attach is idempotent: reuse a live tracked tab, destroy an untracked
    /// leftover (or extras) then create exactly one, otherwise create. Two owned
    /// entries in one tab group are impossible.
    /// </summary>
    internal static TopTabAttachKind DecideTopTabAttach(bool ownedTabAlive, bool ownedTabTracked, int aliveByNameCount)
    {
        return default !;
    }

    /// <summary>
    /// Game-free host of owned top-tab GameObjects. Two <see cref = "Attach"/> calls
    /// yield one alive tab; <see cref = "Drop"/> / <see cref = "Uninstall"/> leave zero.
    /// Removing <see cref = "TopTabAttachKind.Reuse"/> makes the second Attach increment
    /// the count; removing Drop's zeroing leaves a leftover across Uninstall.
    /// </summary>
    internal readonly struct OwnedTopTabState
    {
        internal int AliveCount { get; init; }
        internal bool HandleHeld { get; init; }
        internal bool MenuHeld { get; init; }
        internal bool Tracked { get; init; }
        internal static OwnedTopTabState Empty => default !;

        internal static OwnedTopTabState UntrackedLeftover(int count)
        {
            return default !;
        }

        internal static OwnedTopTabState Attach(OwnedTopTabState current)
        {
            return default !;
        }

        internal static OwnedTopTabState Drop(OwnedTopTabState current)
        {
            return default !;
        }

        internal static OwnedTopTabState Uninstall(OwnedTopTabState current)
        {
            return default !;
        }
    }

    /// <summary>
    /// Per-host scene-walk cache. Same host pointer and cheap fingerprint
    /// (childCount) reuse the last walk; a host change, fingerprint change, or
    /// dead cached object walks once. Removal of the host-equality short-circuit
    /// walks every tick — the FindFont stall.
    /// </summary>
    internal sealed class HostWalkCache
    {
        private IntPtr _host;
        private int _fingerprint;
        private int _value;
        private bool _has;
        internal int Resolve(IntPtr host, int fingerprint, bool cachedAlive, Func<int> walk)
        {
            return default !;
        }

        internal void Invalidate()
        {
        }
    }

    internal static readonly HostWalkCache OwnedTopTabCache;
    /// <summary>
    /// Play-backdrop live-clone cache. A per-frame consult while in world runs
    /// <c>Resources.FindObjectsOfTypeAll</c> (the FindFont stall). Removal of
    /// this gate is that miss.
    /// </summary>
    internal static bool ShouldConsultPlayBackdropCache(bool playViewCurrent)
    {
        return default !;
    }

    /// <summary>
    /// Walk Play views at most once per Play visit, and never when a template
    /// is already held. Removal of <paramref name = "attemptedThisView"/> scans
    /// every Play frame after a miss.
    /// </summary>
    internal static bool ShouldWalkPlayBackdrop(bool playViewCurrent, bool templateAlive, bool attemptedThisView)
    {
        return default !;
    }

    /// <summary>
    /// Reuse a cached <c>FullscreenMenu</c> wrapper when <c>CurrentMenu</c>'s
    /// pointer is unchanged and the wrapper is still alive. Recast on a pointer
    /// change or a dead object. Removal of this check TryCasts every tick.
    /// </summary>
    internal static bool ShouldReuseHudMenu(IntPtr lastPointer, IntPtr currentPointer, bool cachedAlive)
    {
        return default !;
    }

    /// <summary>
    /// Alive <c>progenitor-ui-core-mods-tab</c> objects in the native tab group.
    /// Tests set the count; production caches per host and refreshes on
    /// attach/drop, childCount change, or a dead object.
    /// </summary>
    internal static int OwnedTopTabCount
    {
        get
        {
            return default !;
        }
    }

    /// <summary>
    /// Highest native canvas sorting order strictly below consent. Test build
    /// has no scene; production enumerates live canvases.
    /// </summary>
    internal static int NativeCanvasMaxBelowConsent()
    {
        return default !;
    }

    private static readonly object Owner;
    private static Action<string>? _open;
    private static bool _installed;
    private static UiButtonHandle? _button;
    private static MenuButtonWidget? _widget;
    private static FullscreenMenu? _menu;
    /// <summary>KEYS7: the HUD's FullscreenMenu as this frame's tick found it (null while it is not the current menu).</summary>
    internal static FullscreenMenu? GameMenuFound { get; private set; }
    /// <summary>KEYS7: its <c>CurrentView.State</c> this frame, or null.</summary>
    internal static int? GameMenuView { get; private set; }

    private static IntPtr _hudMenuPtr;
    private static FullscreenMenu? _hudMenu;
    private static GameObject? _ownedTabProbe;
    private static IntPtr _outerTabHostPtr;
    private static int _outerTabChildCount;
    private static FullscreenMenu_OuterTabEntry[]? _outerTabs;
    private static MainMenuNewView? _main;
    private static GameObject? _backdrop;
    private static IntPtr _hostedView;
    private static int _settle;
    private static int _curtainLinger;
    private static IntPtr _staleSweptHost;
    private static int _scan;
    private static int _opening;
    private static string? _lastError;
    private static string? _leaveReason;
    private static readonly List<TabObserver> TabObservers;
    private static VerticalLayoutGroup? _nativeListGroup;
    private static float? _nativeListSpacing;
    private static RectTransform? _nativeListRect;
    private static Vector2? _nativeListAnchored;
    private static Vector2? _nativeListOffsetMin;
    private static Vector2? _nativeListOffsetMax;
    private static NativeOuterTabRegistration? _native;
    private static string? _nativeReason;
    private static string? _nativeReasonLogged;
    private static bool _nativeSelectedByUs;
    private static int? _nativeReturnState;
    private static bool _nativeReturnFailed;
    private static bool _nativeReturnFailedLogged;
    private static int _nativeReconcileTick;
    // NATIVE2: attach attempts on the current host and the retry counter for a retryable refusal.
    private static int _nativeAttempts;
    private static int _nativeRetryFrames;
    private static bool _nativeRetryArmed;
    private static bool _nativeRetrying;
    // NATIVE5: prune counters that survive a refused registration (the transaction throws the
    // registration away, so the live client lost them), and the smaller budget for the
    // shape/count refusals this job made retryable.
    private static int _nativePruned;
    private static string _nativeStaleReason;
    private static int _nativeShapeAttempts;
    internal static void Install(Action<string> open)
    {
    }

    internal static void Uninstall()
    {
    }

    private static void Tick()
    {
    }

    private static bool _diagWasOpen;
    private static int _diagFrames;
    /// <summary>
    /// TABS2 diagnostic, every in-world open (click or shortcut): 2 and 10 frames after the workspace
    /// opens over a FullscreenMenu, log the menu's current view, the mapper's own current view and
    /// selected outer index, the route and the imitation hold. Read-only.
    /// </summary>
    private static void TickOpenStateDiag()
    {
    }

    internal static string DescribeOuterTabState()
    {
        return default !;
    }

    /// <summary>TABS2: the shortcut route has its own try, so a throw in the entry body cannot freeze it.</summary>
    private static void TickShortcutRoute()
    {
    }

    /// <summary>
    /// LateFrame slot body. Effects' hybrid writes first, then the outer-tab
    /// hold so <c>FullscreenMenuMapper.OnUpdate</c> and EventSystem hover in
    /// this frame cannot leave a native red/underline.
    /// </summary>
    private static void OnLateFrame()
    {
    }

    private static void LateFrameBody()
    {
    }

    private static void ReapplyHeldOuterTabVisualAfterMapper()
    {
    }

    /// <summary>
    /// NATIVEHL1 (user report 1, "Mods no longer highlights on the title page"): drive the owned
    /// entry's hover from the pointer's position, not from its <c>EventTrigger</c>.
    ///
    /// <para>The trigger route is built and wired — <c>AttachHoverTrigger</c> adds PointerEnter and
    /// PointerExit entries, and <c>TryWire</c> returns true for both (gen 56: no
    /// "hover not wired" warning) — and it still never fires. The diagnostic line put that beyond
    /// doubt: with the entry attached and the cursor moved onto it, <c>hover=on</c> was never
    /// logged, only the <c>hover=off</c> from the attach itself, while the native CONTINUE button
    /// beside it brightened under the same cursor move. An <c>EventTrigger.Entry</c> added to the
    /// component's Il2Cpp list is not necessarily the instance whose callback we kept a reference
    /// to, so the wire can succeed against an object the component never invokes.</para>
    ///
    /// <para>So the fact is read instead of awaited: one rect-contains-point test per frame, and
    /// no scene walk and no disk. The trigger wiring is left in place: where it does deliver, it
    /// simply sets the same state first and this tick agrees with it.</para>
    ///
    /// <para>R-M8, two corrections to what this summary used to claim. The
    /// <c>RectTransform</c> is <b>not</b> cached — it is a <c>GetComponent</c> inside the body
    /// below, which is also why "no allocation" was wrong. And <see cref = "MenuButtonWidget.SetHovered"/>
    /// is <b>not</b> called only on a change: the early return is <c>!changed &amp; &amp; !inside</c>,
    /// so it runs every frame the pointer is on the entry. That repetition is deliberate, but not
    /// for the reason the old comment below gave — the owned title entry is hand-built and carries
    /// no <c>MenuButton</c>, so <c>MenuButton.Update</c> cannot repaint it. The
    /// real repainter is this file's own per-frame <c>_widget?.SetSelected(false)</c> on the curtain
    /// tick, which is why the two are ordered the way they are in <c>SetSelected</c>.</para>
    /// </summary>
    private static void TickOwnedEntryHover()
    {
    }

    /// <inheritdoc cref = "TickOwnedEntryHover"/>
    private static bool _entryHovered;
    private static bool _loggedHoverProbe;
    private static bool _loggedHoverThrow;
    /// <inheritdoc cref = "TickOwnedEntryHover"/>
    private static float _probeMouseX, _probeMouseY;
    private static bool _probeInside, _probeEverRead;
    /// <summary>
    /// TITLEHL1: whether the MOST RECENT tick could read the pointer at all. Distinct from
    /// <see cref = "_probeEverRead"/> (reviewer finding): reporting a stale reading as fresh is the
    /// one failure mode a diagnostic whose job is "did the pointer reach the game" must not have.
    /// </summary>
    private static bool _probeReadThisTick;
    /// <summary>TITLEHL1: the containment probe's last reading, for the owned-entry readback.</summary>
    internal static Dictionary<string, object?> DescribeHoverProbe()
    {
        return default !;
    }

    private static void TickBody()
    {
    }

    internal static FullscreenMenu? TryResolveFullscreenMenu(OpenHUDMenuSystem? hud)
    {
        return default !;
    }

    private static bool HasLiveMenuButton(MenuCollection? collection)
    {
        return default !;
    }

    private static NativeListLayout ReadListLayout(RectTransform parent)
    {
        return default !;
    }

    private static NativeMenuSiblingKind KindOf(MenuButton button)
    {
        return default !;
    }

    private static List<NativeMenuSiblingKind> ReadNativeSiblings(RectTransform parent)
    {
        return default !;
    }

    /// <summary>
    /// R-M10: the donor for the hover halo, which — unlike the typography donor — must be a live
    /// instanced row. Returns null when <see cref = "FindCloneDonor"/> could only offer
    /// <c>MenuCollection.MenuButtonPrefab</c>, because a halo cloned from the unstyled prefab is
    /// drawn at constants calibrated against the live row and is either invisible or the wrong
    /// intensity, with the log line claiming success either way.
    /// </summary>
    private static MenuButton? LiveGlowDonor(MenuCollection? collection, MenuButton? donorButton)
    {
        return default !;
    }

    private static MenuButton? FindCloneDonor(MenuCollection collection)
    {
        return default !;
    }

    private static void AttachMainMenu(MainMenuNewView view, MenuCollection? collection, TextMeshProUGUI? donor)
    {
    }

    private static void ReadNativeCaptionFonts(MenuButton? donorButton, TextMeshProUGUI? caption, out TMP_FontAsset? standard, out TMP_FontAsset? hover)
    {
        standard = default !;
        hover = default !;
    }

    private readonly struct BuiltMainMenuButton
    {
        internal GameObject? Go { get; init; }
        internal object? ClickEvent { get; init; }
        internal TextMeshProUGUI? Text { get; init; }
        internal MainMenuEntryPlan Plan { get; init; }
        internal InlineCheckFailure Failure { get; init; }
    }

    private static BuiltMainMenuButton BuildAndValidateMainMenuButton(Transform parent, TextMeshProUGUI fontDonor, MainMenuEntryPlan plan, RectTransform? buttonsParent, MainMenuNewView view)
    {
        return default !;
    }

    /// <summary>
    /// TITLEREST — the color the title list's native captions rest at.
    ///
    /// <para>R-M6: this is <see cref = "MenuColor.NativeTitleRest"/>, a measured constant, and it is
    /// deliberately <b>not</b> a read of the donor — the live OPTIONS <c>ButtonText.color</c> reads
    /// pure white at every moment this code can sample it, while the row it draws does not. There
    /// is no clamp on this path either; <see cref = "ApplyEnabledCaption"/> clamps the donor's color
    /// at build, and the entry is therefore BUILT white and repainted to this by the first
    /// <c>SetSelected(false)</c>. An earlier version of this comment claimed all three of the
    /// opposite things and would have sent a reader hunting for a donor read that is not here.</para>
    /// </summary>
    private static Color TitleRestColor()
    {
        return default !;
    }

    /// <summary>
    /// TITLEREST — the other half of the native title highlight, copied rather than imitated.
    ///
    /// <para>
    /// A hovered native entry is not just a brighter caption. Captured under a real pointer on this
    /// build, PLAY goes from pale blue-white glyphs on black to <b>white glyphs inside a dark red
    /// halo</b>, and the band mean more than doubles (13.486 → 28.914) — far more than the caption
    /// color alone accounts for. That halo is <c>MenuButton.SelectedGameObjects</c>,
    /// the objects the native row enables in <c>OnPointerEnter</c>.
    /// </para>
    ///
    /// <para>
    /// So they are cloned into the owned row. Copies, into our own subtree, with every inherited
    /// behavior switched off: the donor is read, never modified, never registered with, and never
    /// left holding one of our callbacks. A donor with no such objects (or a clone that throws)
    /// simply leaves the caption color as the highlight.
    /// </para>
    ///
    /// <para>
    /// The native <c>Hover</c> image is always active; the row's <c>SimpleStunButton</c> fades it
    /// through a <c>ButtonTarget</c> ColorTint (<c>TargetSettings</c>). When that
    /// tint is found the copy keeps the donor's own rect and color and replays the same
    /// normal/highlighted colors and fade on its <c>CanvasRenderer</c>. Only when no tint is found
    /// does it fall back to the stretched, pre-scaled copy toggled on the pointer edges.
    /// </para>
    /// </summary>
    private static TitleGlowCopy[] CloneSelectedGlow(GameObject owned, MenuButton? donorButton)
    {
        return default !;
    }

    /// <summary>
    /// Place the copied halo with the size and row-center offset the native halo has in its own
    /// row. Our row is sized from the donor row and our caption is placed like the donor caption,
    /// so measuring against the row center puts the halo where the native one is relative to its
    /// text. The donor's own anchors are not reused: they resolved differently on our row.
    /// </summary>
    private static string PlaceHaloLikeDonor(GameObject clone, GameObject source, MenuButton donorButton)
    {
        return default !;
    }

    private static string ColourText(Color c)
    {
        return default !;
    }

    /// <summary>The donor's ColorTint for one hover graphic, premultiplied as Selectable does.</summary>
    private readonly struct TitleGlowTint
    {
        internal bool Found { get; init; }
        internal Color Rest { get; init; }
        internal Color Lit { get; init; }
        internal float Fade { get; init; }
        /// <summary>Path of the tinted graphic below the hover source; "" is the source itself.</summary>
        internal string GraphicPath { get; init; }
    }

    /// <summary>
    /// Find the ColorTint that drives <paramref name = "source"/> (or a graphic under it) on the donor
    /// row's <c>StunButton</c>: first its <c>ButtonTarget</c> list, then the plain Selectable
    /// transition. <c>StartColorTween</c> multiplies by <c>colorMultiplier</c>, so this does too.
    /// </summary>
    private static TitleGlowTint ReadTitleGlowTint(MenuButton donorButton, GameObject source)
    {
        return default !;
    }

    private static TitleGlowTint TintFrom(ColorBlock colors, string path)
    {
        return default !;
    }

    /// <summary>True when <paramref name = "node"/> is <paramref name = "root"/> or below it.</summary>
    private static bool TryPathUnder(Transform root, Transform node, out string path)
    {
        path = default !;
        return default !;
    }

    private static Graphic? FindClonedGraphic(GameObject clone, string path)
    {
        return default !;
    }

    /// <summary>
    /// One copied hover graphic. Tinted copies stay active and fade their CanvasRenderer between
    /// the donor's normal and highlighted colors; untinted copies are toggled. Only an edge acts,
    /// because the hover tick re-asserts every frame and a restarted fade would never finish.
    /// </summary>
    private sealed class TitleGlowCopy
    {
        private readonly GameObject _go;
        private readonly Graphic? _graphic;
        private readonly TitleGlowTint _tint;
        private bool? _lit;
        internal TitleGlowCopy(GameObject go, Graphic? graphic, TitleGlowTint tint)
        {
        }

        internal void Show(bool lit, bool instant = false)
        {
        }
    }

    /// <summary>
    /// Where a native title row keeps its hover halo. <c>SelectedGameObjects</c> is the declared
    /// field and is tried first; on this build it comes back empty and the halo is
    /// the row's own <c>Hover</c> child, which every live <c>MenuButton_new(Clone)</c> carries
    /// beside <c>Text (TMP)</c>, <c>Divider</c> and <c>AdditionalText</c> (read from the live
    /// hierarchy, <c>mods_ui scene</c>). Both are read, neither is modified.
    /// </summary>
    private static IEnumerable<GameObject> TitleGlowSources(MenuButton donorButton)
    {
        return default !;
    }

    internal const string TitleHoverChildName = "Hover";
    /// <summary>
    /// Prepare a copied halo to draw. Every graphic is kept enabled and non-raycasting.
    ///
    /// <para>
    /// With <paramref name = "stretchAndScale"/> (fallback: no donor ColorTint was found) the copy is
    /// stretched to the owned row and drawn at <see cref = "TitleGlowAlpha"/> / <see cref = "TitleGlowScale"/>,
    /// the values that put its peak near the native's (hovered PLAY rgb(165,1,7); an opaque copy
    /// peaked at rgb(216,36,77)). A tinted copy keeps the donor's own rect and color, because the
    /// native look is that color times the tint the copy replays.
    /// </para>
    /// </summary>
    private static void RevealTitleGlowClone(GameObject clone, bool stretchAndScale)
    {
    }

    private const float TitleGlowAlpha = 0.75f;
    private const float TitleGlowScale = 0.75f;
    /// <summary>At most this many halo objects are copied from one donor row.</summary>
    private const int TitleGlowCap = 4;
    internal const string TitleGlowChildName = "title-glow-";
    /// <summary>
    /// Switch off every inherited behavior in a copied halo except the graphics that draw it. The
    /// same rule <c>UnityUiRuntime.DisableForeignBehaviours</c> applies to button clones, for the
    /// same reason: <c>Instantiate</c> remaps only what is inside the copied subtree, so anything
    /// the donor's scripts were wired to would still be driven from our row.
    /// </summary>
    private static void SilenceTitleGlowClone(GameObject clone)
    {
    }

    private static void ApplyEnabledCaption(TextMeshProUGUI text, TextMeshProUGUI donor)
    {
    }

    /// <summary>
    /// Copy the live sibling's drawing TMP: font asset, resolved font size,
    /// character/word spacing, auto-size min/max, and local scale on the
    /// caption (and, for an inline row, the donor button's local scale).
    /// Values are read off the native entry, not hard-coded.
    /// </summary>
    private static void ApplySiblingTypography(TextMeshProUGUI text, TextMeshProUGUI donor, RectTransform? row)
    {
    }

    private static MenuTypography ReadTypography(TextMeshProUGUI tmp)
    {
        return default !;
    }

    private static InlineCheckFailure EvaluateBuiltInline(GameObject go, Button button, TextMeshProUGUI text, TextMeshProUGUI donor, RectTransform? buttonsParent, MainMenuNewView view)
    {
        return default !;
    }

    private static MenuRect ReadDrawingRect(Transform root, TextMeshProUGUI? caption)
    {
        return default !;
    }

    private static string DescribeRect(MenuRect? rect)
    {
        return default !;
    }

    private static MenuColor ReadColor(Color c)
    {
        return default !;
    }

    private static VerticalLayoutGroup? TryReadVerticalGroup(RectTransform parent)
    {
        return default !;
    }

    /// <summary>
    /// Visual slack above the list: the view (title to CONTINUE) plus any
    /// larger ancestor. The immediate parent is often a tight wrapper.
    /// </summary>
    private static float MeasureRoomAbove(MainMenuNewView view, RectTransform buttonsParent, MenuRect container)
    {
        return default !;
    }

    /// <summary>
    /// After the seventh row is in the layout, measure the real EXIT-to-icon
    /// gap in screen pixels and lift (preferred) or shrink spacing so both
    /// inline placement and icon clearance hold.
    /// </summary>
    private static void ReclaimIconClearance(RectTransform? buttonsParent, MainMenuNewView view)
    {
    }

    private static ListRoomPlan? TryMeasureListRoom(MainMenuNewView view, RectTransform buttonsParent, VerticalLayoutGroup? vlg, int siblingCount, TextMeshProUGUI? fontDonor, MenuButton? donorButton)
    {
        return default !;
    }

    private static List<float> TryReadChildHeights(RectTransform parent)
    {
        return default !;
    }

    private static void ApplyListRoomPlan(RectTransform? buttonsParent, VerticalLayoutGroup? vlg, ListRoomPlan room)
    {
    }

    private static float MeasureRowHeight(RectTransform buttonsParent, TextMeshProUGUI? fontDonor, MenuButton? donorButton)
    {
        return default !;
    }

    private static MenuRect? TryReadIconRow(MainMenuNewView view)
    {
        return default !;
    }

    private static MenuRect? TryReadFollowingRect(Transform entry)
    {
        return default !;
    }

    private static MenuRect? TryReadDrawnGlyphUnion(Transform row)
    {
        return default !;
    }

    private static MenuRect? TryReadLastEntryRect(RectTransform? parent, Transform? skip)
    {
        return default !;
    }

    /// <summary>
    /// A child the list's VerticalLayoutGroup actually stacks. ButtonsParent
    /// also holds inactive list-sized decoration (MenuBorders, MenuBG) that
    /// must not count as a row or as the row after the entry.
    /// </summary>
    private static bool IsLayoutRow(Transform? t)
    {
        return default !;
    }

    /// <summary>
    /// Native-class downcast of a <c>Transform</c> wrapper. Interop returns
    /// the declared wrapper type, so C# <c>as RectTransform</c> is null even
    /// when the IL2CPP object is a RectTransform.
    /// </summary>
    private static RectTransform? AsRect(Transform? t)
    {
        return default !;
    }

    /// <summary>
    /// Unity screen pixels of a RectTransform. Local rect corners go through
    /// <c>TransformPoint</c> (applies the CanvasScaler localScale) then
    /// <c>RectTransformUtility.WorldToScreenPoint</c> with the canvas event
    /// camera — null for ScreenSpaceOverlay, <c>canvas.worldCamera</c>
    /// otherwise. Y is up. Storing GetWorldCorners without that projection
    /// is the unit error that read a 3-pixel glyph/icon gap as 40 layout
    /// units: overlay world happens to be pixels, a camera canvas is not,
    /// and a caption RectTransform is not the glyph mesh.
    /// </summary>
    private static MenuRect ReadScreenRect(RectTransform? rt)
    {
        return default !;
    }

    /// <summary>
    /// Screen-space AABB of the TMP mesh (<c>textBounds</c>), not the caption
    /// RectTransform. Title rows pad above and below the glyphs; measuring the
    /// slot is how a 40-unit layout gap passed while EXIT ink sat 3px above
    /// the icons.
    /// </summary>
    private static MenuRect ReadGlyphScreenRect(TextMeshProUGUI tmp)
    {
        return default !;
    }

    private static Camera? CanvasEventCamera(RectTransform rt)
    {
        return default !;
    }

    private static float ScreenPixelsPerLocal(RectTransform rt)
    {
        return default !;
    }

    private static void RestoreNativeListSpacing()
    {
    }

    /// <summary>
    /// The native row's <c>Text (TMP)</c> does not fill its <c>MenuButton_new</c> row, so a caption
    /// stretched over our row drew higher than the siblings' captions. Our row is sized from the
    /// donor row, so the donor caption's own anchors, pivot and offsets place ours the same way.
    /// </summary>
    private static void PlaceCaptionLikeDonor(RectTransform caption, TextMeshProUGUI donor, RectTransform row)
    {
    }

    private static GameObject? BuildHandBuiltButton(Transform parent, TextMeshProUGUI donor, MainMenuEntryPlan plan)
    {
        return default !;
    }

    /// <summary>
    /// Bootstrap <c>ClickSlot</c> target for the owned main-menu and top-tab
    /// buttons. While the workspace is open this is a no-op (stay open, same
    /// tab); Close Mods, Escape, or a native tab click still close.
    /// </summary>
    private static void OnOwnedButtonClicked()
    {
    }

    private static void Attach(Transform parent, TextMeshProUGUI donor, bool tab)
    {
    }

    /// <summary>
    /// Copy the captured native selected ColorTint onto the owned MODS tab:
    /// Glow04 clone named <see cref = "NativeTabSelection.OwnedGlowChildName"/> at
    /// selected alpha (native Glow RectTransform relative to the entry),
    /// <c>Name/Line</c> (OuterTab_UnderLine) clone named
    /// <see cref = "NativeTabSelection.OwnedHighlightChildName"/> at selected
    /// alpha parented under the caption with native Line's local RectTransform,
    /// caption TMP white with the native font/material. Never copies
    /// <c>NewUnlock_Simple</c> / <c>Stunlock_Icon_NewStar</c>. Unselected:
    /// Glow 0, Line 0, caption 0.604 gray. The owned entry is a layout-group
    /// child: last sibling, <c>LayoutElement</c> sizes only — never a copied
    /// <c>anchoredPosition</c>.
    /// </summary>
    private static void ApplyOwnedNativeSelectedLook(GameObject go, TextMeshProUGUI text)
    {
    }

    /// <summary>
    /// Layout-group child: <c>LayoutElement</c> sizes plus <c>sizeDelta</c>
    /// height only. Writing anchors / pivot / <c>anchoredPosition</c> is the
    /// gen-24 Emotes overlap.
    /// </summary>
    private static void ApplyOwnedEntryLayout(GameObject go)
    {
    }

    private static void CopyNativeEntryLayout(GameObject owned, Transform parent)
    {
    }

    private static void OrderOwnedPainterSiblings(GameObject go)
    {
    }

    private static void RebuildOwnedTabLayout(GameObject go, Transform parent, bool scheduleAgain = true)
    {
    }

    private static void TryReapplyOwnedPainterLayoutOnce()
    {
    }

    private static Transform? FindOwnedPainterChild(Transform parent, string childName)
    {
        return default !;
    }

    private static void EnsureOwnedPainterChild(Transform parent, string childName, Sprite? sprite, Image.Type spriteType, Color color, bool rectCaptured, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchored, Vector2 size, Vector3 scale, float fallbackHeight)
    {
    }

    internal static void SetOwnedHighlightVisible(GameObject? go, bool selected)
    {
    }

    private static void SetOwnedPainterVisible(GameObject go, string childName, bool selected, float selectedAlpha)
    {
    }

    private static Image? CachedOwnedPainter(string childName)
    {
        return default !;
    }

    private static void CacheOwnedPainterImage(string childName, Image image)
    {
    }

    /// <summary>
    /// ColorTint paints through CanvasRenderer. <c>Graphic.color</c> stays
    /// opaque white; renderer alpha is the selected Glow 0.502 / Line 1
    /// (or 0 on hide). Instant <c>CrossFadeAlpha</c> kills a leftover tween.
    /// </summary>
    private static void ApplyOwnedPainterCanvas(Image image, float a)
    {
    }

    /// <summary>
    /// Late pass while held: two cached Images only. Mapper ColorTint does
    /// not target the owned clones; FIX8 layout may have re-cloned with
    /// inherited idle renderer alpha 0. No child walk.
    /// </summary>
    private static void ReapplyOwnedPaintersFromCache()
    {
    }

    private static void ReapplyOneCachedOwnedPainter(ref Image? image, bool isGlow, float capturedAlpha)
    {
    }

    private static void FinishAttach(GameObject go, object clickEvent, TextMeshProUGUI text, string logLine, bool wireHover = false, TMP_FontAsset? standardFont = null, TMP_FontAsset? hoverFont = null, Color? titleRestColor = null, TitleGlowCopy[]? titleGlow = null)
    {
    }

    private static void AttachHoverTrigger(GameObject go, out object? enterEvent, out object? exitEvent)
    {
        enterEvent = default !;
        exitEvent = default !;
    }

    private static void UpdateHost(RectTransform? parent, IntPtr selectedView, int? liveView)
    {
    }

    internal static void HoldTitleViewIfMainMenu()
    {
    }

    internal static void HoldHostedViewIfTopTab()
    {
    }

    internal static void RestoreTitleView()
    {
    }

    private static bool? ReadTitleVideoPlaying()
    {
        return default !;
    }

    /// <summary>TITLEVIDEO1: the title view the Mods entry holds, else the first live one in the scene; null off the title.</summary>
    internal static MainMenuNewView? LiveTitleView()
    {
        return default !;
    }

    private static MainMenuNewView? TryFindTitleView()
    {
        return default !;
    }

    private static void HideTitleContentChildren(GameObject? root)
    {
    }

    private static bool TitleChildHosts(GameObject child, GameObject? videoHost)
    {
        return default !;
    }

    private static bool TitleContentAlreadyHeld(GameObject go)
    {
        return default !;
    }

    private static void RestoreTitleContentChildren()
    {
    }

    private static void AttachPlayBackdrop()
    {
    }

    private static void ReleaseDisplayedPlayBackdrop()
    {
    }

    internal static void RestoreHostedView()
    {
    }

    private static Dictionary<string, object?> DescribeOuterTabsLive()
    {
        return default !;
    }

    /// <summary>
    /// TABS2 probe (live 2026-09-29: SPELLBOOK drawn bright while its own entry reads Normal at the
    /// CanvasRenderer). Every visible Image/TMP in the loaded scenes whose screen rect overlaps the
    /// outer tab bar and that is NOT a descendant of an outer-tab entry: full path, canvas and
    /// sorting order, colors, sprite or text. Read-only, on demand, capped at 60 rows.
    /// </summary>
    private static Dictionary<string, object?> DescribeGraphicsOverOuterBar()
    {
        return default !;
    }

    internal static Rect GraphicScreenRectOf(RectTransform rt)
    {
        return default !;
    }

    private static string FullPath(Transform t)
    {
        return default !;
    }

    private static Dictionary<string, object?> DescribeOneOuterTab(FullscreenMenu_OuterTabEntry tab, bool holdHeld, bool holdCleared, string? selectedOuterTab)
    {
        return default !;
    }

    private static Dictionary<string, object?>? DescribeOwnedModsTab(bool holdHeld, bool holdCleared)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadHighlight(FullscreenMenu_OuterTabEntry tab)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadHighlightFromGo(GameObject? go)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadHighlightGraphic(Image highlight)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadStunButton(FullscreenMenu_OuterTabEntry tab)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadStunButtonFromGo(GameObject? go)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadStunButtonObject(SimpleStunButton button)
    {
        return default !;
    }

    private static Dictionary<string, object?> ReadTmp(GameObject? go)
    {
        return default !;
    }

    /// <summary>
    /// On-demand <c>mods_ui tabs</c> <c>graphics</c> walk. Never called from
    /// Tick / LateFrame — <c>GetComponentsInChildren&lt;Graphic&gt;</c> is a
    /// bridge-op read only.
    /// </summary>
    private static List<Dictionary<string, object?>> DescribeGraphics(GameObject? go)
    {
        return default !;
    }

    private static Dictionary<string, object?> DescribeOneGraphic(Transform root, Graphic graphic)
    {
        return default !;
    }

    private static Dictionary<string, object?> GraphicScreenRect(Graphic graphic)
    {
        return default !;
    }

    private static string GraphicPath(Transform root, Transform t)
    {
        return default !;
    }

    /// <summary>
    /// Capture the opening tab's selected visual and InnerTabGroup (school strip),
    /// then drive the same state native <c>Refresh(isSelected:false)</c> is supposed
    /// to: HighlightImage off, ForceSelect/ForceHighlight off, IsSelected false,
    /// header hidden. Re-applied while held because mapper OnUpdate re-lights from
    /// <c>_SelectedOuterTab</c>. Never SetState.
    /// </summary>
    private static void HoldOuterTabVisual()
    {
    }

    private static void RestoreOuterTabVisual()
    {
    }

    /// <summary>
    /// Remove only this integration's overrides, then hand each native entry
    /// back through typed <c>Refresh</c>. Never <c>ApplyOneOuterTab</c>, never
    /// <c>InitInstantHighlight</c>, never HighlightImage from the page bit.
    /// </summary>
    private static (int idle, int litAfter, int forceSelectCleared) ReleaseNativeOverridesThenRefresh(string? currentPage)
    {
        return default !;
    }

    private static int IndexOfHeldButton(SimpleStunButton button)
    {
        return default !;
    }

    private static void RemoveHeldButton(SimpleStunButton button)
    {
    }

    private static void RestoreCapturedBaseGraphics()
    {
    }

    private static void RestoreCapturedHighlightEnabled()
    {
    }

    /// <summary>
    /// Live <c>FullscreenMenu.CurrentView.State</c> — the mapper's selection
    /// input. Null when the current model is unreadable (dead host / no view).
    /// </summary>
    private static string? TryReadCurrentViewState()
    {
        return default !;
    }

    /// <summary>
    /// Selected native page for <c>mods_ui tabs</c>. Current view first; the
    /// saved opening tab is only a fallback when the current model is unreadable.
    /// Entry <c>IsSelected</c> is not used — live gen 28 read false on every tab.
    /// </summary>
    private static string? TryReadSelectedOuterTabName()
    {
        return default !;
    }

    private static string? TryReadActuallySelectedOuterTabName()
    {
        return default !;
    }

    private static bool OuterTabLooksSelected(FullscreenMenu_OuterTabEntry tab)
    {
        return default !;
    }

    private static void LogHeldTickDrive(int cleared)
    {
    }

    private static void LogReleaseDrive(string? selected, int idle, int litAfter, int forceSelectCleared)
    {
    }

    private static void LogReleaseFailed(string reason)
    {
    }

    private static bool OuterTabIsSelectedPage(FullscreenMenu_OuterTabEntry tab, string? selectedTab)
    {
        return default !;
    }

    private static int CountNativeOuterTabs()
    {
        return default !;
    }

    private static int CountLitNativeOuterTabs()
    {
        return default !;
    }

    private static int CountNativeFrom(FullscreenMenu_OuterTabEntry[]? tabs)
    {
        return default !;
    }

    private static int CountLitFrom(FullscreenMenu_OuterTabEntry[]? tabs)
    {
        return default !;
    }

    private static FullscreenMenu_OuterTabEntry[]? CachedOuterTabs()
    {
        return default !;
    }

    private static string? TryOuterTabStateName(FullscreenMenu_OuterTabEntry tab)
    {
        return default !;
    }

    private static string? TryOuterTabCaption(FullscreenMenu_OuterTabEntry tab)
    {
        return default !;
    }

    private static void ApplyNativeOuterTabVisual(bool selected, string? savedTab = null, FullscreenMenu_OuterTabEntry[]? tabs = null)
    {
    }

    private static void ApplyOneOuterTab(FullscreenMenu_OuterTabEntry tab, bool isSelected, bool capture)
    {
    }

    private static void DeselectIfThisTab(FullscreenMenu_OuterTabEntry tab)
    {
    }

    /// <summary>
    /// Instant Normal on Glow / Name / Name/Line only. <c>DoStateTransition</c>
    /// ColorTint / SpriteSwap / FontSwap the <c>ButtonTarget</c>
    /// GraphicTargets; ColorTint alone left gen-18 System red (font atlas +
    /// highlighted sprite) after HighlightImage was already off. The sprite-less
    /// root Graphic is not in this set — FIX6 wrote <c>Colors.normalColor</c>
    /// (opaque white) into its CanvasRenderer. Cached paths — no per-frame child
    /// walk. Idle is Glow/Line renderer alpha 0 and Name 0.604 gray, not
    /// <c>Colors.normalColor</c> when that differs.
    /// </summary>
    private static void ApplyNormalGraphicTargets(SimpleStunButton button, Transform? root)
    {
    }

    private static Color IdleColorForPainterPath(string path)
    {
        return default !;
    }

    private static void ApplyNormalOneGraphic(Graphic graphic, Color normal, TMP_FontAsset? normalFont)
    {
    }

    private static void CaptureHeldButton(SimpleStunButton button, string tabName)
    {
    }

    private static void ApplyHoverLock(FullscreenMenu_OuterTabEntry tab, SimpleStunButton button, bool locked)
    {
    }

    private static void RestoreOneHeldButton(SimpleStunButton button)
    {
    }

    private static void RestoreHeldButtonLocks()
    {
    }

    private static void CaptureNativeSelectedLook(FullscreenMenu_OuterTabEntry[]? tabs)
    {
    }

    private static void CaptureOwnedPainterFromChild(Transform root, string path, ref Sprite? sprite, ref Image.Type spriteType, ref Color selectedColor, float fallbackAlpha, ref Vector2 anchorMin, ref Vector2 anchorMax, ref Vector2 pivot, ref Vector2 anchored, ref Vector2 size, ref Vector3 scale, ref bool rectCaptured)
    {
    }

    private static void CaptureOwnedEntryLayout(Transform root)
    {
    }

    private static void RecaptureOwnedPainterRects(FullscreenMenu_OuterTabEntry[]? tabs)
    {
    }

    private static void CaptureHeldPainters(FullscreenMenu_OuterTabEntry[]? tabs)
    {
    }

    /// <summary>
    /// One-shot repair for a client already in the gen-22 state: FIX6 wrote
    /// <c>Colors.normalColor</c> (opaque white) into the sprite-less root
    /// Graphic's CanvasRenderer. Pre-FIX6 / Glow-Line idle is
    /// <c>graphic.color</c> rgba 1,1,1,1 with renderer alpha 0 and
    /// <c>crossFadeAlpha</c> 0. Not on the per-frame painter path.
    /// </summary>
    private static void RepairGen22RootIfPainted(FullscreenMenu_OuterTabEntry tab)
    {
    }

    private static void RepairDamagedNativeBase(FullscreenMenu_OuterTabEntry tab, Transform? root)
    {
    }

    private static void RepairOneNativeBase(Transform? root, string path)
    {
    }

    private static void RepairOneNativeBase(Graphic? graphic, string path)
    {
    }

    private static string TryGraphicSpriteName(Graphic graphic)
    {
        return default !;
    }

    private static void CapturePainterByPath(Transform? root, string path)
    {
    }

    private static void CaptureOneHeldPainter(Graphic? graphic, string path)
    {
    }

    private static void ApplyHeldPainters()
    {
    }

    private static bool HeldPaintersAreStale()
    {
        return default !;
    }

    private static void NoteLiveHoldCapture()
    {
    }

    private static void ClearOwnedSelectedLookCapture()
    {
    }

    private static GameObject? HeaderStripRoot(FullscreenMenu? menu)
    {
        return default !;
    }

    private static void HideAllInnerEntries()
    {
    }

    private static void RestoreInnerEntries()
    {
    }

    private static void ApplyCurtainCoverage(bool suspended)
    {
    }

    private static void DropBackdrop(string? reason = null)
    {
    }

    private static bool ReadCurtainRaycast()
    {
        return default !;
    }

    private static Dictionary<string, object?> DescribeCurtainRectLiveProduction()
    {
        return default !;
    }

    private static void SweepStaleOwnedRootsIfHostChanged(IntPtr host)
    {
    }

    private static void SweepStaleOwnedRoots()
    {
    }

    private static void SweepOneStaleOwnedRoot(string name)
    {
    }

    private static void SweepHudCanvasOwnedRoots()
    {
    }

    private static void SweepNamedChildrenOnce(Transform parent, int depth)
    {
    }

    private static bool IsOwnedRootName(string? name)
    {
        return default !;
    }

    private static void DestroyStaleOwnedRootIfForeign(GameObject? found, string name)
    {
    }

    private static IntPtr OwnedPointerForName(string name)
    {
        return default !;
    }

    private static void SilenceOwnedRaycast(GameObject? go)
    {
    }

    private static void Drop()
    {
    }

    private static bool Alive(UnityEngine.Object? value)
    {
        return default !;
    }

    private static void DestroyOwned(GameObject? go)
    {
    }

    private static bool TrackedTopTabIsAlive()
    {
        return default !;
    }

    private static int CountOwnedTopTabsIn(Transform? parent)
    {
        return default !;
    }

    private static int WalkOwnedTopTabs(Transform parent)
    {
        return default !;
    }

    /// <summary>NATIVE5: the attempt budget left for the current refusal reason.</summary>
    private static bool NativeRetryBudgetLeft(string? reason)
    {
        return default !;
    }

    /// <summary>Carry what the last attach attempt pruned onto the entry's own status counters.</summary>
    private static void HarvestNativePrune()
    {
    }

    /// <summary>
    /// NATIVE5 deliverable 2: remove the owned top-tab object from the mapper's <c>_OuterTabs</c>
    /// when the unload/Drop path destroys it, so the next generation validates against the seven
    /// native entries. The imitation clone is created as a plain owned <c>GameObject</c> under
    /// <c>OuterTabGroup</c> and is never added to the list by this build; the mapper collects it
    /// on its own menu init, which is why both ends are swept.
    /// </summary>
    private static void RemoveOwnedEntriesFromMapperList()
    {
    }

    private static void DestroyOwnedTopTabsIn(Transform? parent)
    {
    }

    private static void DestroyOwnedTopTabsByName()
    {
    }

    private static TextMeshProUGUI? FindTopTabDonor(Transform? group)
    {
        return default !;
    }

    private static bool IsUnderOwnedTopTab(Transform? t)
    {
        return default !;
    }

    private static void RebindOwnedTopTab(GameObject go, TextMeshProUGUI donor)
    {
    }

    /// <summary>
    /// Try the native route on this host: an owned eighth outer tab registered with the game's
    /// mapper through <see cref = "NativeOuterTabRegistration.TryAttach"/>. False with the reason
    /// recorded when any invariant failed; the caller then runs the imitation attach unchanged.
    /// </summary>
    private static bool TryAttachNativeRoute(FullscreenMenu found)
    {
        return default !;
    }

    /// <summary>
    /// NATIVE2 retry: while the imitation route is attached after a retryable refusal, rehearse
    /// the native validation every <see cref = "NativeRouteRetry.IntervalFrames"/> frames (read-only
    /// <see cref = "NativeOuterTabRegistration.Probe"/>); when it passes, drop the imitation entry
    /// first (one MODS entry at a time), then attach the native route the way the attach gate
    /// does and take its tick sequence from here. Bounded by <see cref = "NativeRouteRetry.MaxAttempts"/>.
    /// </summary>
    private static void NativeRouteRetryTick(FullscreenMenu found)
    {
    }

    /// <summary>
    /// Detach the native registration in the verified order. Returns false only when the
    /// mapper still selects the owned page after a failed return transition; the registration
    /// then stays whole and <c>status.nativeRoute.callback</c> reads <c>held</c>.
    /// </summary>
    private static bool DetachNativeRoute(string why)
    {
        return default !;
    }

    /// <param name = "coreUnload">
    /// NATIVE4: the Core unload path (<see cref = "Uninstall"/>). The detach then always completes:
    /// the return transition still runs while the menu is up and the mapper holds the owned page,
    /// but a failure no longer holds the registration, and the <c>Views</c> record and owned objects
    /// go even when the menu is closed or only the owned page died with a HUD rebuild. A held
    /// registration here is what left state 7 occupied for every later generation.
    /// </param>
    private static bool DetachNativeRoute(string why, bool coreUnload)
    {
        return default !;
    }

    /// <summary>
    /// Bootstrap <c>UiActionSlot</c> target for the owned native tab: typed <c>SetState(7)</c>,
    /// readback of both <c>CurrentView</c> pointers, then the stored open. A click while the
    /// workspace is open or suspended is a no-op like the imitation button.
    /// </summary>
    private static void OnNativeTabClicked()
    {
    }

    /// <summary>
    /// The HUD's current menu is the FullscreenMenu (typed <c>OpenHUDMenuSystem.CurrentMenuType</c>
    /// read; no scene walk). False while the menu is closing or down — the menu-closing rule's input.
    /// </summary>
    private static bool HudMenuIsFullscreen()
    {
        return default !;
    }

    /// <summary>
    /// NATIVE3 §2: the native-route open path shared by the tab click and
    /// <c>mods_ui open site=top-tab</c> — <see cref = "NativeRouteOps.Open"/> over the live
    /// registration: typed <c>SetState(7)</c> with readback (<c>TrySelectOwned</c>), then the
    /// stored open with <see cref = "EntryOpenUserButton"/>. False with <paramref name = "why"/> when
    /// no registration is live, the workspace is already open/suspended, or the select refused.
    /// </summary>
    internal static bool TryOpenViaNativeRoute(out string why, out string steps)
    {
        why = default !;
        steps = default !;
        return default !;
    }

    /// <summary>
    /// NATIVE3 §2: the native-route close path for <c>mods_ui close</c> —
    /// <see cref = "NativeRouteOps.Close"/>: the owned <see cref = "ModsMenu.Close"/>, then the typed
    /// return transition (<c>ReturnSelection</c>) while the mapper still selects the owned page,
    /// so the readback on the next Drain already shows the saved native page. A failed return is
    /// reported in <paramref name = "why"/> and retried by the tick. False only without a registration.
    /// </summary>
    internal static bool TryCloseViaNativeRoute(out string why, out string steps)
    {
        why = default !;
        steps = default !;
        return default !;
    }

    /// <summary>
    /// TABS2: the live side of <see cref = "ModsShortcutRoute"/>. Every member reuses a path this entry
    /// already runs: the HUD menu-type read, <see cref = "TryRequestFullscreenMenu"/> /
    /// <see cref = "TryRestoreFullscreenMenu"/> (<c>HUDMenuManager.GoToMenu</c>), the owned native tab's
    /// click path (<see cref = "TryOpenViaNativeRoute"/>) and the imitation button's stored open.
    /// </summary>
    private sealed class LiveShortcutHost : IModsShortcutHost
    {
        public bool InWorld
        {
            get
            {
                return default !;
            }
        }

        public bool MenuUp => default !;
        public bool PrimaryPointerHeld => default !;

        private static float ReadGlowAlpha(FullscreenMenu_OuterTabEntry tab)
        {
            return default !;
        }

        public bool MenuReady
        {
            get
            {
                return default !;
            }
        }

        public void RepaintUnselectedOuterTabs()
        {
        }

        public bool OtherMenuUp
        {
            get
            {
                return default !;
            }
        }

        public bool NativeRouteActive => default !;
        public bool NativeRoutePending => default !;
        public bool ImitationTabAttached => default !;
        public bool WorkspaceOpen => default !;
        public bool NativeReturnPending => default !;
        public string LastCloseReason => default !;

        public bool RequestMenu()
        {
            return default !;
        }

        public bool DismissMenu()
        {
            return default !;
        }

        public bool OpenNative(out string why)
        {
            why = default !;
            return default !;
        }

        public bool OpenImitation(string reason, out string why)
        {
            why = default !;
            return default !;
        }

        public void OpenStandalone(string reason)
        {
        }

        public void Log(string line)
        {
        }
    }

    /// <summary>The live registration behind <see cref = "NativeRouteOps"/>; keeps the entry's return-state bookkeeping.</summary>
    private sealed class LiveNativeRouteHost : INativeRouteHost
    {
        private readonly NativeOuterTabRegistration _reg;
        internal LiveNativeRouteHost(NativeOuterTabRegistration reg)
        {
        }

        public bool WorkspaceOpen => default !;
        public bool WorkspaceSuspended => default !;
        public bool OwnedIsCurrent => default !;
        public int? CurrentNativeState => default !;

        public bool SelectOwned(out string why)
        {
            why = default !;
            return default !;
        }

        public void OpenWorkspace()
        {
        }

        public void CloseWorkspace()
        {
        }

        public bool ReturnSelection(out string why)
        {
            why = default !;
            return default !;
        }
    }

    private static void MountChrome(NativeOuterTabRegistration reg)
    {
    }

    /// <summary>
    /// Per-frame native-route body: bounded reconcile against the live lists every
    /// <see cref = "TopTabRescanFrames"/> frames, then the selection/workspace coupling from
    /// <see cref = "NativeRouteSelection.DecideTick"/>. Cached references only; no scene walk.
    /// </summary>
    private static void NativeRouteTick()
    {
    }

    private static void ObserveNativeTabs(GameObject group)
    {
    }

    private sealed class TabObserver : IDisposable
    {
        private readonly EventTrigger _trigger;
        private readonly EventTrigger.Entry _entry;
        private ushort _id;
        private readonly bool _created;
        private bool _disposed;
        internal ushort Id => default !;

        internal TabObserver(EventTrigger trigger, EventTrigger.Entry entry, bool created)
        {
        }

        internal void Bind(object owner, Action closeIfOpen)
        {
        }

        public void Dispose()
        {
        }
    }

    private sealed class MenuButtonWidget : IRuntimeWidget
    {
        private GameObject? _go;
        private readonly object _clickEvent;
        private readonly object? _enterEvent;
        private readonly object? _exitEvent;
        private readonly TextMeshProUGUI _text;
        /// <summary>AUTOUPDATE1: the caption, for the update badge placed beside it.</summary>
        internal TextMeshProUGUI? Caption => default !;
        /// <summary>AUTOUPDATE2: the entry's own row, for the subtitle under MODS.</summary>
        internal GameObject? Root => default !;

        private readonly TMP_FontAsset? _standardFont;
        private readonly TMP_FontAsset? _hoverFont;
        /// <summary>
        /// NATIVEHL1 (user report 1, "Mods no longer highlights on the title page"): the caption
        /// color this entry sits at when it is not hovered, captured once at construction so the
        /// fallback highlight below has something exact to return to.
        /// </summary>
        private readonly Color _normalColor;
        private readonly bool _normalColorCaptured;
        /// <summary>
        /// TITLEREST — the resting caption color of the native siblings this entry sits among
        /// (<see cref = "MenuColor.NativeTitleRest"/>). Set only for the title-list site.
        ///
        /// <para>
        /// TITLEHL1 painted this entry's rest state with
        /// <c>NativeTabSelection.NativeUnselectedTmp*</c> (0.604 gray). That pair is the
        /// <b>fullscreen inner tab</b> palette, and it is correct there: an unselected inner tab is
        /// gray beside a white selected one. The title list is not that control. Its six native
        /// entries all rest at the same near-white and none of them is "unselected", so an entry
        /// painted 0.604 reads as the one disabled row in the list — which is what a screenshot of
        /// this build shows: measured glyph peak 154 for MODS against 208 for CONTINUE, PLAY, LOAD
        /// GAME, CINEMATICS, OPTIONS and EXIT in the same frame (154 = 0.604 x 255 exactly).
        /// </para>
        ///
        /// <para>
        /// So the title site rests at the measured sibling color and highlights to white; the
        /// donor's <c>ButtonText.color</c> reads pure white and cannot supply the rest value.
        /// The in-game MODS <b>tab</b> is a different control
        /// on a different screen and keeps the inner-tab pair unchanged.
        /// </para>
        /// </summary>
        private readonly Color _titleRest;
        private readonly bool _titleEntry;
        /// <summary>Highlighted title caption. Pure white over the ~0.82 resting gray-white.</summary>
        private static readonly Color TitleHighlight;
        internal MenuButtonWidget(GameObject go, object clickEvent, TextMeshProUGUI text, object? enterEvent = null, object? exitEvent = null, TMP_FontAsset? standardFont = null, TMP_FontAsset? hoverFont = null, Color? titleRestColor = null, TitleGlowCopy[]? titleGlow = null)
        {
        }

        /// <summary>
        /// Copies of the donor row's hover halo — the red glow a native title row shows under the
        /// pointer. Owned children of this row, faded or toggled, never re-parented.
        /// </summary>
        private readonly TitleGlowCopy[] _titleGlow;
        private void ShowTitleGlow(bool lit)
        {
        }

        /// <summary>
        /// The native row's hover is <c>ButtonText.font = _FontHover</c> (MenuButton.OnPointerEnter);
        /// that font's material draws the red glyphs. The material that belongs to
        /// the font is assigned with it, because TMP keeps the material it already carries. Both
        /// setters return early on the same reference, so the per-frame callers cost nothing.
        /// </summary>
        private void ApplyCaptionFont(bool lit)
        {
        }

        /// <summary>Caption color for this site in the given state.</summary>
        private Color CaptionColor(bool lit)
        {
            return default !;
        }

        public string Text
        {
            get
            {
                return default !;
            }

            set
            {
            }
        }

        public bool Visible
        {
            get
            {
                return default !;
            }

            set
            {
            }
        }

        public bool BoolValue { get; set; }
        public float FloatValue { get; set; }
        public string StringValue { get; set; }
        public bool Alive => default !;
        internal GameObject? Object => default !;

        internal bool Owns(GameObject go)
        {
            return default !;
        }

        public object? ClickEvent => default !;
        public object? FloatEvent => default !;
        public object? BoolEvent => default !;
        public object? TextEvent => default !;
        public object? PointerEnterEvent => default !;
        public object? PointerExitEvent => default !;

        internal void SetHovered(bool hovered)
        {
        }

        private bool _loggedHover;
        private bool _loggedUnhover;
        /// <summary>
        /// TITLEHL1: the hover state as this widget last set it. The one-shot log lines above say
        /// "a hover happened at least once"; this says what the entry is doing right now, which is
        /// what a readback needs — <c>isHovered</c> was reported as <c>null</c> until this existed,
        /// so "the entry does not highlight" could not be told apart from "the pointer never
        /// arrived" without reading the log.
        /// </summary>
        internal bool Hovered => default !;

        /// <summary>
        /// TITLEHL1: drop the hover flag without touching the caption, for an entry that has just
        /// gone inactive or is being dropped. Writing the color there would be a write to an
        /// object on its way out; leaving the flag set makes the readback claim a hover that
        /// nothing is drawing.
        /// </summary>
        internal void NoteNotHovered()
        {
        }

        private bool _hovered;
        private bool _selected;
        private static string ColourWord(Color c)
        {
            return default !;
        }

        internal void SetSelected(bool selected)
        {
        }

        public void Release()
        {
        }
    }
}

/// <summary>
/// Per-step TickBody stopwatch. Off until <see cref = "UiTickTiming.Enabled"/>;
/// logs at most one <c>Ui: tick-breakdown</c> line per second so a live reader
/// can see which named step is the stall. Removal of a named bucket folds that
/// cost into <c>other</c>.
/// </summary>
internal static class UiTickBreakdown
{
    internal const int RateLimitMs = 1000;
    internal static Func<long> NowMs = () => Environment.TickCount64;
    internal static Action<string>? LogSink;
    internal static long HudLookup;
    internal static long OwnedTabCount;
    internal static long TabVisualRead;
    internal static long PlayBackdropCache;
    internal static long ReadNative;
    internal static long HoldRestore;
    internal static long Other;
    private static long _tickStart;
    private static long _pendingReadNative;
    private static long _lastLogMs = long.MinValue;
    internal static bool ShouldLog(bool enabled, long nowMs, long lastLogMs) => enabled && (lastLogMs == long.MinValue || nowMs - lastLogMs >= RateLimitMs);
    internal static string Format(long hudLookup, long ownedTabCount, long tabVisualRead, long playBackdropCache, long readNative, long holdRestore, long other) => "Ui: tick-breakdown hudLookup=" + hudLookup + " ownedTabCount=" + ownedTabCount + " tabVisualRead=" + tabVisualRead + " playBackdropCache=" + playBackdropCache + " readNative=" + readNative + " hold/restore=" + holdRestore + " other=" + other;
    internal static long Mark() => UiTickTiming.Enabled ? Stopwatch.GetTimestamp() : 0;
    internal static void Begin()
    {
        if (!UiTickTiming.Enabled)
            return;
        _tickStart = Stopwatch.GetTimestamp();
        HudLookup = 0;
        OwnedTabCount = 0;
        TabVisualRead = 0;
        PlayBackdropCache = 0;
        HoldRestore = 0;
        Other = 0;
        ReadNative = _pendingReadNative;
        _pendingReadNative = 0;
    }

    internal static void AddHudLookup(long start) => Add(ref HudLookup, start);
    internal static void AddOwnedTabCount(long start) => Add(ref OwnedTabCount, start);
    internal static void AddTabVisualRead(long start) => Add(ref TabVisualRead, start);
    internal static void AddPlayBackdropCache(long start) => Add(ref PlayBackdropCache, start);
    internal static void AddHoldRestore(long start) => Add(ref HoldRestore, start);
    internal static void AddReadNative(long start)
    {
        if (!UiTickTiming.Enabled || start == 0)
            return;
        _pendingReadNative += ElapsedMs(start);
    }

    internal static void Finish()
    {
        if (!UiTickTiming.Enabled)
            return;
        long total = ElapsedMs(_tickStart);
        long named = HudLookup + OwnedTabCount + TabVisualRead + PlayBackdropCache + ReadNative + HoldRestore;
        Other = total > named ? total - named : 0;
        long now = NowMs();
        if (!ShouldLog(true, now, _lastLogMs))
            return;
        _lastLogMs = now;
        string line = Format(HudLookup, OwnedTabCount, TabVisualRead, PlayBackdropCache, ReadNative, HoldRestore, Other);
        try
        {
            LogSink?.Invoke(line);
        }
        catch
        {
        }

        try
        {
            Plugin.Logger?.LogInfo(line);
        }
        catch
        {
        }
    }

    internal static void ResetForTests()
    {
        HudLookup = OwnedTabCount = TabVisualRead = PlayBackdropCache = 0;
        ReadNative = HoldRestore = Other = 0;
        _tickStart = 0;
        _pendingReadNative = 0;
        _lastLogMs = long.MinValue;
        NowMs = () => Environment.TickCount64;
        LogSink = null;
    }

    private static void Add(ref long bucket, long start)
    {
        if (!UiTickTiming.Enabled || start == 0)
            return;
        bucket += ElapsedMs(start);
    }

    private static long ElapsedMs(long start)
    {
        if (start == 0)
            return 0;
        long ms = (Stopwatch.GetTimestamp() - start) * 1000 / Stopwatch.Frequency;
        return ms < 0 ? 0 : ms;
    }
}
