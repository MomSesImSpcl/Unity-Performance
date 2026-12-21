# UI Toolkit lists, queries, picking and accessibility

Virtualized lists in general: [UI Toolkit performance](ui-toolkit.md). Element pools: [hiding and pooling](ui-toolkit-hiding-pooling.md).

- **ListView**: `RefreshItems`/`RefreshItem` refresh only the view; `Rebuild` rebuilds the whole collection view, needed only after changing `makeItem` or `destroyItem`. `VirtualizationMethod.FixedHeight` (default, set `fixedItemHeight`) is faster than `DynamicHeight`. Use `selectedIndicesChanged`, not `selectionChanged` (a list of objects, boxing value-type items). There is no horizontal virtualization.
- **UQuery** walks the tree on each call: cache results at initialization, enumerate the `QueryState` struct from `element.Query()` instead of building lists, and build a query once to run on several roots.
- Elements are garbage-collected, not destroyed: a reference from a longer-lived object keeps the whole subtree alive. Turn on incremental GC when creating or releasing many elements.
- **Picking**: `PickingMode.Ignore` on elements that never need pointer events (decorations, labels on moving name tags); picking runs as `UIElements.PickAll` when the pointer moves. World Space panels: limit **Interaction Layers** and **Max Interaction Distance** (default infinite). With a uGUI `EventSystem` active, UI Toolkit's own input processing turns off and panels compete with canvases by sorting order.
- `resolvedStyle` can be NaN until layout runs: read it in a `GeometryChangedEvent` callback instead of polling.
- **Track Screen Space Position** (6.7, Screen Space Overlay Panel Renderer) moves the root to a GameObject's screen position each frame through the MainCamera-tagged camera and hides it off screen; its cost per tracked object is undocumented.
- **Accessibility**: no platform work unless a screen reader is active. Create nodes only for key on-screen elements; never update the hierarchy or send notifications every frame. The 6.7 automatic hierarchy for runtime panels (`PanelRenderer.generateAccessibilityHierarchy`) is experimental; its cost is undocumented.
