# UI (UGUI / TextMeshPro)

Canvas splitting, rebuild triggers, raycasts, scroll lists, TMP, UI GPU cost. Open only the topics that match the task.

- [Canvas splitting](canvas-splitting.md): static vs dynamic canvases, the first principle
- [Rebuild trigger inventory](rebuild-triggers.md): what triggers Canvas rebuilds, checked one by one
- [Raycasting and scrolling lists](raycasts-scroll-lists.md): Raycast Target, GraphicRaycaster, virtualized lists (hand recycler, LoopScrollRect)
- [TextMeshPro](textmeshpro.md): SetText, SetCharArray, font atlases and subsetting, word wrap and Auto Size, static scale, material effects
- [UI rendering cost (GPU)](ui-gpu-cost.md): overdraw, Mask vs RectMask2D, atlases, canvas render mode, shadow, outline, blur, particles in uGUI
- [uGUI masks, holes, tints](ui-masks.md): when `Mask` batches better, dim with a hole
- [UI acceptance checklist](ui-acceptance-checklist.md): walk through it in a UI review
- [UI Toolkit performance](ui-toolkit.md): batching, atlases, Vertex Budget, masks, animating and hiding elements, ListView, asset loading
- [UI Toolkit presenters and binding](ui-toolkit-binding.md): Panel Renderer presenter, MVVM runtime data binding, converters, setup
- [UI Toolkit binding cost](ui-toolkit-binding-cost.md): property bags, paths, change-only updates, CustomBinding, converters
- [UI Toolkit custom controls and input](ui-toolkit-custom-controls.md): UxmlElement controls, lifecycle events, SetValueWithoutNotify, event propagation, manipulators
- [UI Toolkit styling and naming](ui-toolkit-styling.md): selector cost and precedence, classes vs inline styles, themes, transitions, BEM naming
- [UI Toolkit text and art](ui-toolkit-text-localization.md): font atlases, subsetting, Advanced Text Generator, fallbacks, emoji, sprite import, SVG, Render Textures
- [Localization](localization.md): built-in modules, content sources, loading, localized bindings, Smart Strings
- [UI Toolkit hiding and pooling](ui-toolkit-hiding-pooling.md): hide methods compared, element pools
- [UI Toolkit atlas, hints, profiling](ui-toolkit-runtime-atlas-profiling.md): usage hints, dynamic atlas, batch breaks
- [UI Toolkit filters and materials](ui-toolkit-filters-materials.md): custom material and filter batching, box-shadow, filter budget, world-space batches, custom geometry jobs, new USS
- [UI Toolkit lists, picking, accessibility](ui-toolkit-lists-picking.md): ListView refresh, UQuery, element lifetime, PickingMode, EventSystem bridge, screen tracking
