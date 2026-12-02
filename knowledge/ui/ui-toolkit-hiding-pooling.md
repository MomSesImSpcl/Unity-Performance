## UI Toolkit hiding and pooling

Refines the short hiding rule in [UI Toolkit performance](ui-toolkit.md): each way to hide an element trades CPU, GPU and memory differently.

### Hiding: what each approach keeps

| Approach | Styles/layout | Render commands + meshes (CPU/GPU) | Per-frame cost while hidden |
| --- | --- | --- | --- |
| `visibility: hidden` | kept | freed | styles evaluated, layout updated; no draws except stencil mask meshes |
| `opacity: 0` | kept | kept | vertex shader still runs on all vertices (no fragment cost) |
| `display: none` | kept | kept | commands skipped (cheap, scales with command count) |
| `translate: -5000px -5000px` + `DynamicTransform` | kept | kept | vertices still shaded, draw calls still issued |
| `RemoveFromHierarchy()` | styles freed; layout memory reserved until GC | freed | none |

- **Pick by usage.** Removing frees the most memory and costs nothing per frame, but re-adding updates styles, recomputes layout (subtree, possibly other elements) and regenerates render commands and meshes. Pre-created hidden elements show faster and keep more memory; creating many at once raises memory use.
- **`visibility: hidden`**: descendants can override it. Showing re-tessellates meshes and recreates render commands, with no layout cost.
- **`opacity: 0`**: the first non-1 opacity makes the renderer modify vertices once; usually negligible, noticeable with many descendants. It can hurt GPU-bound projects with many vertices.
- **`display: none`** removes the element from layout, so hiding or showing can relayout other elements and regenerate their commands and meshes.
- **Off-screen translate**: showing again is cheap on CPU, but the GPU keeps processing the vertices.

### Pooling elements

- UI Toolkit has no built-in `VisualElement` pool (it pools internal events such as `EventBase.GetPooled`). Write your own for recurring elements.
- **Reset each element before it returns to the pool**, and unregister its event callbacks first. A leftover callback can cause unexpected behavior and leaks when the element is reused.
- Keep the number of visible elements low. Prefer `ListView`; a hand-made recycler should mirror it: observe container size with `GeometryChangedEvent`, compute child size from `VisualElement.layout`.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/uitoolkits/uielements/uie-structure-ui/uie-best-practices-for-managing-elements
