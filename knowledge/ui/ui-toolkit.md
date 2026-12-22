# UI Toolkit performance

## Batching and atlases

- Batches break when consecutive elements need different shader, texture or GPU state. The uber shader batches up to 8 textures at once; beyond that, a new batch starts.
- Static images: pack them into a 2D Sprite Atlas. Textures created or loaded at runtime: let the Panel Settings **dynamic atlas** take them; when it fragments, call `RuntimePanelUtils.ResetDynamicAtlas`.
- **Vertex Budget** (Panel Settings): 0 means automatic. Raise it for complex UIs that overflow it; a higher budget costs memory.

## Masks

- Prefer rectangular masks (`Overflow.Hidden` on an axis-aligned rectangle): they clip without the stencil buffer.
- Stencil masks (rounded corners, rotated or non-rectangular): at most 7 nested levels, and only one parent mask. Put the **Mask Container** usage hint on the common ancestor of nested masks (fewer batches), otherwise use it sparingly.

## Animating elements

- Animate `translate`, `scale` and `rotate` (also `color`, `background-color` and `opacity`: no geometry regeneration), never `width`, `height`, `top` or `left`: transform changes skip layout, size and position changes trigger it.
- Set `usageHints = UsageHints.DynamicTransform` on elements you animate, and `UsageHints.GroupTransform` on the parent of many moving children.
- Inline style values only for per-frame animation on large hierarchies (a class switch re-resolves styles for the whole subtree). State changes: swap classes (`AddToClassList`/`RemoveFromClassList`/`EnableInClassList`), no authored inline styles: inline beats every selector, so class changes stop working.

## Hiding elements

Hiding: `visibility: hidden` frees render commands and meshes but keeps layout; `display: none` skips the commands and removes the element from layout (can relayout others); `opacity = 0` and moving off-screen still pay for layout and rendering; `RemoveFromHierarchy()` detaches the element. Details: [hiding and pooling](ui-toolkit-hiding-pooling.md).

## Lists and per-frame work

- Long lists: `ListView` (virtualized: it recycles the visible rows) inside an `Overflow.Hidden` container, never hundreds of hand-made elements. Same principle as [UGUI scrolling lists](raycasts-scroll-lists.md).
- Don't create, restyle or query elements in `Update`; create them once at initialization and keep references (see [binding](ui-toolkit-binding.md)).
- Unregister event callbacks you no longer need; keep USS lean (fewer classes and selectors per element).

## Loading and memory

UXML and USS load every font and texture they reference immediately. Load only the documents the current screen needs. When a screen is done: `RemoveFromHierarchy()` first, then release its assets (`Addressables.Release`, or `AssetBundle.Unload(true)`).

## Unity 6

Unity 6 brings faster event dispatch, jobified geometry generation and parallel text generation.

## Panels and layout

- Give special UIs (HUD, minimap) their own Panel Settings asset when they need different settings or styles. A Panel Renderer's **Sort Order** orders siblings that share one Panel Settings; a child Panel Renderer draws on top of its parent.
- Decide the Scale Mode (**Scale With Screen Size** with a Reference Resolution for resolution-independent UI) and the highest target resolution before authoring art and layouts.
- `position: absolute` for pop-ups, decorations and elements that follow game objects (health bars): they overlay the parent, ignore grow, shrink and margins, and are anchored with left/top/right/bottom. Everything else stays relative (flexbox).
