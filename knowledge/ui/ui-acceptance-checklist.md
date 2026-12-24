## 7. Acceptance checklist (walk through it during a UI-specific review)

1. uGUI rebuild (`CanvasUpdate.Layout`, `CanvasUpdate.PostLayout`, `Graphic.OnPopulateMesh`) < 1 ms in the Profiler (mobile)
2. Dynamic elements and the static frame live on different Canvases
3. Project-wide, the number of checked Raycast Targets equals the number of genuinely interactive elements
4. No enabled Layout Group / ContentSizeFitter at runtime
5. All long lists are virtualized
6. All text updates go through SetText / a dirty check; GC Alloc in the Profiler's UI section is 0
7. Hidden views are `canvas.enabled = false`, not covered up and still rendering
8. Mask → RectMask2D (unless an irregular mask is genuinely required or [many equal masks](ui-masks.md) sit side by side)
