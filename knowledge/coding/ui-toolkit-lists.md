# UI Toolkit lists (`ListView`), hiding and pooling many elements

For screens with many rows or elements that come and go: inventory, leaderboard, chat, shop, damage numbers, tabs. General rules: [UI Toolkit](ui-toolkit.md); lists on a `Canvas`: [uGUI lists](ugui-lists.md).

## ListView

- **Long vertical lists**: a `ListView` inside an `Overflow.Hidden` container ([rule](ui-toolkit.md#long-lists)). Horizontal lists: your own recycler ([pooling](#pooling-elements)).
- **ListView**: `RefreshItems`/`RefreshItem` refresh only the view; `Rebuild` rebuilds the whole collection view, needed only after changing `makeItem` or `destroyItem`. `VirtualizationMethod.FixedHeight` (default, set `fixedItemHeight`) is faster than `DynamicHeight`. Use `selectedIndicesChanged`, not `selectionChanged` (a list of objects, boxing value-type items). There is no horizontal virtualization.
- **Items from a data source**: [bind `itemsSource`](ui-toolkit-binding.md#sources-in-uxml-and-lists).

## Hiding: what each approach keeps

Each way to hide an element trades CPU, GPU and memory differently.

| Approach | Styles/layout data in memory | Render commands + meshes in memory (CPU/GPU) | Per-frame cost while hidden |
| --- | --- | --- | --- |
| `visibility: hidden` | kept, still takes space | freed | styles evaluated, layout updated; no draws except stencil mask meshes |
| `opacity: 0` | kept | kept | vertex shader still runs on all vertices (no fragment cost) |
| `display: none` | kept, but the element takes no space and its layout is not updated | kept, but not updated | commands skipped (cheap, scales with command count); no GPU cost |
| `translate: -5000px -5000px` + `DynamicTransform` | kept | kept | vertices still shaded, draw calls still issued |
| `RemoveFromHierarchy()` | styles freed; layout memory reserved until GC | freed | none |

- **Pick by usage.** Removing frees the most memory and costs nothing per frame, but re-adding updates styles, recomputes layout (subtree, possibly other elements) and regenerates render commands and meshes. Pre-created hidden elements show faster and keep more memory; creating many at once raises memory use.
- **`visibility: hidden`**: descendants can override it. Showing re-tessellates meshes and recreates render commands, with no layout cost.
- **`opacity: 0`**: the first non-1 opacity makes the renderer modify vertices once; usually negligible, noticeable with many descendants. It can hurt GPU-bound projects with many vertices.
- **`display: none`** removes the element from layout, so hiding or showing can relayout other elements and regenerate their commands and meshes.
- **Off-screen translate**: showing again is cheap on CPU, but the GPU keeps processing the vertices.

## Pooling elements

- UI Toolkit has no built-in `VisualElement` pool (it pools internal events such as `EventBase.GetPooled`). Write your own for recurring elements.
- **Reset each element before it returns to the pool**, and unregister its event callbacks first. A leftover callback can cause unexpected behavior and leaks when the element is reused.
- Keep the number of visible elements low. Prefer `ListView`; a hand-made recycler should mirror it: observe container size with `GeometryChangedEvent`, compute child size from `VisualElement.layout`.
- Turn on incremental GC when creating or releasing many elements.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-structure-ui/uie-best-practices-for-managing-elements
