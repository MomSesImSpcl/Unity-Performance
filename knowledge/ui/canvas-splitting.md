# UGUI / TextMeshPro specific optimization

UI stutter has essentially one root cause: **Canvas rebuilds.** When any Graphic goes dirty (position, size, color, text, or enabled state changes), the entire Canvas it belongs to must re-merge its mesh. The smoking gun in the Profiler: high cost in `Canvas.SendWillRenderCanvases` (layout + vertex rebuild) and `Canvas.BuildBatch` (batching).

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
- **Hide UI with `canvas.enabled = false` or CanvasGroup.alpha = 0 (+ blocksRaycasts = false), not SetActive(false)**: reactivating via SetActive triggers a full-tree rebuild plus Awake/OnEnable, and is one of the main causes of "the view hitches when it opens." Only use SetActive or destruction for views you're truly done with.
