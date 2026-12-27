# User interface (UI) code in uGUI or UI Toolkit: HUD, menus, health bars, lists, popups, labels

Read this whole page before you write the code, then the page of the UI system the screen is built with:

- **[uGUI](ugui.md)**: `Canvas`, `Image`, `Button`, `ScrollRect`, layout groups, TextMeshPro
- **[UI Toolkit](ui-toolkit.md)**: `VisualElement`, UXML, USS, `PanelRenderer`, `UIDocument`

These pages rank neither system: the project's existing choice wins, and for a new project both are fine. The order of the links is alphabetical. Hiding, lists, masks, text and animation follow different rules in each, so apply only the rules of the system you work in. What stands on this page holds for both.

## Write only when a value changes

- **Redraw on change, not every frame**: the view updates when the model raises its event, or compares with the last value first (`if (v == _last) return;`).
- **Several values change in one frame**: mark the view dirty and refresh it once at the end of the frame: [dirty flag](timers-events.md#dirty-flag-recompute-once-after-many-changes).
- **A list after one change**: refresh only the rows whose values changed. A shop that writes name, price and state of every row after each purchase makes two or three strings per row.
- **Look up components and elements once** and keep the references: no `transform.Find`, `GetComponent` or `Q<T>()` per refresh or per list row.
- **Unsubscribe** views from the model when they are disabled or destroyed, and refresh them once when they are enabled again: [lifecycle](lifecycle.md#undo-everything-you-start).
- **Large or long-lived UI: logic apart from the view**; a small screen or simple script stays a plain component: [MVC, MVP, MVVM](design-patterns.md#plain-component-or-mvc-mvp-mvvm-for-ui).

## Text, fonts and languages

- **Setting text**: [uGUI](ugui.md#set-text-without-garbage), [UI Toolkit](ui-toolkit.md#set-text-and-values). Building the text itself without garbage (scores, timers, names with numbers): [text](text.md).
- **Font assets, atlases, large character sets**: [TextMeshPro](textmeshpro.md), [UI Toolkit fonts](ui-toolkit-text.md).
- **Several languages**: [localization](localization.md).

## Long lists: inventory, leaderboard, chat, shop

Long lists **must be virtualized (recycled)** in both systems: only the visible rows plus a small buffer exist, and a row that scrolls out is bound to new data. How to build one: [uGUI](ugui-lists.md), [UI Toolkit](ui-toolkit-lists.md).

A short chat or combat log: one label per line from a fixed set, and the oldest label takes the newest line. Joining all lines into one string builds the whole history again for every message.

## Full-screen UI and overdraw

- **Overdraw is the UI's main GPU cost**: layers of full-screen semi-transparent backdrops (fake blur, vignettes, masks) are very expensive on mobile. Use opaque where you can, and check with the Overdraw view.
- **Fullscreen UI hides everything else**: when a pause or start screen covers the whole scene, disable the camera rendering the 3D scene, and hide the UI behind the top screen (how: [uGUI](ugui.md#hide-a-view), [UI Toolkit](ui-toolkit.md#show-and-hide)). **[mobile]** Also lower `Application.targetFrameRate` while the fullscreen UI is up; a static menu doesn't need 60 fps.
- **Blurred background behind a menu over a paused scene**: [blur once](../post-processing/blur-backgrounds-ui.md). Over a scene that keeps moving: [menu blur](../post-processing-recipes/menu-blur.md).
- **Render Textures shown in UI** (mini-maps, character previews) are expensive: use sparingly.
- Author raster art at the highest target resolution and scale down, never up.

## Popups, damage numbers and other elements that come and go

Pool them instead of creating and destroying them: [uGUI](ugui.md#hide-a-view), [UI Toolkit](ui-toolkit-lists.md#pooling-elements).

## Both systems in one project

- With a uGUI `EventSystem` active, UI Toolkit's own input processing turns off and panels compete with canvases by sorting order.
- uGUI (TextMeshPro) and UI Toolkit use separate font assets.
