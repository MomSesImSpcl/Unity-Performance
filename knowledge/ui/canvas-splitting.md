# UGUI / TextMeshPro specific optimization

UI stutter has essentially one root cause: **Canvas rebuilds.** When any Graphic goes dirty (position, size, color, text, or enabled state changes), the entire Canvas it belongs to must re-merge its mesh. The smoking gun in the Profiler: high cost in `CanvasUpdate.Layout`, `CanvasUpdate.PostLayout` and `Graphic.OnPopulateMesh` (layout + vertex rebuild; a 6.7 player has no `Canvas.SendWillRenderCanvases` marker) and `Canvas.BuildBatch` (batching).

## 1. Canvas splitting (the first principle)

**Split Canvases by rate of change, isolating the moving from the static:**

```
HUD Canvas (static frame: backdrop, borders — almost never changes)
├─ Child Canvas: health/mana bars (change every frame)
├─ Child Canvas: floating text / damage numbers (created and destroyed frequently)
└─ Child Canvas: minimap (changes at a fixed rate)
```

- A nested Canvas cuts off dirty propagation: changes inside a child Canvas no longer trigger a rebuild of the parent.
- Don't take it to an extreme: each Canvas is an independent batch and draw, so splitting too finely raises DrawCalls instead. Rule of thumb: 2–4 tiers by rate of change.
- **Hide UI with `canvas.enabled = false` or CanvasGroup.alpha = 0 (+ blocksRaycasts = false), not SetActive(false)**: both issue none of the hidden graphics' draw calls; reactivating via SetActive rebuilds every graphic plus Awake/OnEnable, and is one of the main causes of "the view hitches when it opens." Only use SetActive or destruction for views you're truly done with.
- While hidden, a graphic that changes still rebuilds its mesh either way. At alpha 0 the canvas also still runs `Canvas.BuildBatch` for each change (about 2 µs for 20 Images, against 20 µs visible); `canvas.enabled = false` skips it. Re-showing either costs one `BuildBatch` (6000.7.1f1 Development player, Screen Space Overlay).
