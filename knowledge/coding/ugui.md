# uGUI code: Canvas, Image, Button, TextMeshPro, layout groups, raycast targets

Read this whole page before you write the code, and the short [rules for every UI](ui.md) if you have not yet. It applies to everything on a `Canvas`: HUD, menus, settings screens, health bars, inventory, cards, popups, damage numbers; `Graphic`, `Image`, `RawImage`, `Button`, `CanvasGroup`, `ScrollRect`, `LayoutGroup`, `ContentSizeFitter`, `TMP_Text`, `TextMeshProUGUI`. Code with `VisualElement`, UXML or `UIDocument` follows other rules: [UI Toolkit](ui-toolkit.md).

UI stutter has essentially one root cause: **Canvas rebuilds.** When any Graphic goes dirty (position, size, color, text, or enabled state changes), the entire Canvas it belongs to must re-merge its mesh.

## Split canvases by rate of change

**Split Canvases by rate of change, isolating the moving from the static:**

```
HUD Canvas (static frame: backdrop, borders — almost never changes)
├─ Child Canvas: health/mana bars (change every frame)
├─ Child Canvas: floating text / damage numbers (created and destroyed frequently)
└─ Child Canvas: minimap (changes at a fixed rate)
```

- A nested Canvas cuts off dirty propagation: changes inside a child Canvas no longer trigger a rebuild of the parent.
- Don't take it to an extreme: each Canvas is an independent batch and draw, so splitting too finely raises DrawCalls instead. Rule of thumb: 2–4 tiers by rate of change.

## Hide a view

- **Hide UI with `canvas.enabled = false` or CanvasGroup.alpha = 0 (+ blocksRaycasts = false), not SetActive(false)**: both issue none of the hidden graphics' draw calls; reactivating via SetActive rebuilds every graphic and runs `OnEnable` again (`Awake` only on the first activation), and is one of the main causes of "the view hitches when it opens." Only use SetActive or destruction for views you're truly done with.
- **A hidden view still costs when it changes**: with `canvas.enabled = false` and with alpha 0 alike, a graphic that changes still rebuilds its mesh, so skip updates of a hidden view and refresh it once when it is shown again. At alpha 0 the canvas also still runs `Canvas.BuildBatch` for each change; `canvas.enabled = false` skips it. Showing the view again costs one `BuildBatch` with either ([numbers](../../numbers/ui.md#ugui-hidden-canvas)).
- **Elements toggled often**: toggling elements with `SetActive` every frame means a rebuild plus lifecycle callbacks. Use `enabled` / alpha (of a `CanvasGroup`) / scale = 0 instead.
- **Single images**: don't use a transparent color as "hidden" per Image (setting color alpha = 0 / a hide color — especially on large state-switching elements). A transparent Graphic is still in the registry, the raycast list, and the rebuild (cullTransparentMesh saves only mesh rendering, not these); it still goes dirty and rebuilds on state change. Express hiding with `image.enabled = false` (component-level, with no OnEnable/OnDisable lifecycle chain); use color/alpha only for elements that genuinely tween a fade; hide whole groups with a CanvasGroup.
- **Views hidden behind others**, also background canvases below a full-screen view: set `canvas.enabled = false` on them instead of continuing to draw them.
- **Popups and damage numbers that come and go**: pool them ([object pool](spawning.md)) on a child Canvas that holds only them. Hide a released one with `CanvasGroup.alpha = 0` and `blocksRaycasts = false`, or with `canvas.enabled = false` if it has a Canvas of its own, not with the `SetActive` calls of the pool example.

## What rebuilds a Canvas

| Trigger | Explanation | Fix |
|--------|------|------|
| Modifying Text/Image every frame | Goes dirty → whole Canvas rebuilds | Dirty check: don't write when the value is unchanged (`if (v == _last) return;`) |
| Moving UI element positions every frame via animation or code | Transform changes trigger layout | Isolate moving elements into a child Canvas; for pure translation animation, move the whole Canvas's RectTransform where possible |
| Layout Group (V/H/Grid) + ContentSizeFitter | Any child change recomputes the whole group's layout; nested, the cost is exponential | Disable layout components on runtime views: position them, then disable — or hard-code the anchors when authoring the view. Dynamic lists compute their own coordinates |
| Abusing `LayoutRebuilder.ForceRebuildLayoutImmediate` | Forces a synchronous rebuild | To read sizes after layout, `await layoutGroup.WaitForLayoutAsync()` (completes at once when no rebuild is queued) or check `LayoutRebuilder.IsLayoutRebuildPending(transform)`; both walk up to the layout root per call, so not per frame over many elements. Otherwise force it once on the single frame that genuinely needs it |
| Runtime `SetParent` to change depth or move containers (highlighting a card, or reparenting an avatar to the top layer and back during a results sequence) | The Canvases of **both** the old and new subtrees go dirty and rebuild in cascade — and this usually happens on the frame with the heaviest effects. A per-player serial sequence means two full rebuilds per player | Raise the depth in place with a child Canvas's `overrideSorting + sortingOrder`; or move only a proxy highlight frame, leaving the element's own depth alone |
| Animator attached to UI | The Animator writes properties every frame even when values don't change → dirty every frame | Replace UI animation with code that writes only while animating: a hand-written easing loop in `Update` or an `Awaitable` (0 B without a closure), or for sequences [PrimeTween](../zero-gc/library-selection-tweens.md) (0 B starts; fastest library updates at 1,000-10,000 tweens in an IL2CPP player, i7-5930K) |

Toggling elements with `SetActive` or a transparent color: [hide a view](#hide-a-view). To see rebuilds in the Profiler: high cost in `CanvasUpdate.Layout`, `CanvasUpdate.PostLayout` and `Graphic.OnPopulateMesh` (layout + vertex rebuild; a 6.7 player has no `Canvas.SendWillRenderCanvases` marker) and `Canvas.BuildBatch` (batching).

## Set text without garbage

- **Allocation-free text updates**: `tmp.SetText("HP {0}/{1}", hp, maxHp)` (TMP's built-in formatting produces no string); never use `"" + n` for numbers-only changes. The arguments are `float`, so integers above 16,777,216 lose precision: write those digits into a `char[]`.
- For rapidly changing numbers (damage, gold counters), maintain a `char[]` and use `SetCharArray`, or add a dirty check with rate limiting (refreshing every 0.1 s is visually indistinguishable). On 6.6 and newer `SetText(ReadOnlySpan<char>)` with digits written into a cached `char[]` is the fastest way ([text](text.md#show-numbers-and-composed-text)).
- Word wrapping and Auto Size add layout cost; turn them off in list cells wherever you can (`textWrappingMode = TextWrappingModes.NoWrap`; `enableWordWrapping` no longer compiles. Auto Size binary-searches the font size and is especially expensive).
- **Outline, Underlay and other material effects**: many small texts share one material preset; changing material properties per text instantiates a material and breaks batching ([TextMeshPro](textmeshpro.md)).

## Clicks: raycast targets

- **Turn Raycast Target off by default**: Image/Text/RawImage have it checked on creation, yet 95% of elements never need to receive clicks. Audit the whole project (an editor script can batch-disable them) — GraphicRaycaster's traversal cost is proportional to the number checked.
- Set `CanvasGroup.blocksRaycasts = false` wholesale on decorative full-screen UI layers.
- Delete redundant GraphicRaycaster components (each raycast traverses every Raycast Target under its own Canvas).
- For click regions, use an empty Graphic (your own class deriving from `Graphic` that emits no vertices but participates in raycasting) rather than laying down a transparent Image.
- GraphicRaycaster **Ignore Reversed Graphics** (on by default): leave it on so the raycaster skips graphics facing away from the camera.

## Draw calls and render mode

- UI atlases: put the small sprites of one view into the same SpriteAtlas to reduce texture switches; use 9-slice instead of stretching a large image.
- Use **RectMask2D** for list clipping (pure shader clipping, no extra draw). `Mask` works through the stencil buffer and adds draws, but many equal ones side by side batch: [masks, holes and tints](ugui-effects.md#masks).
- A camera-space Canvas costs extra matrix work compared to Overlay; if you don't need to interleave 3D, use Screen Space - Overlay.
- **World Space and Screen Space - Camera canvases: always assign the Event Camera / Render Camera.** Left blank, Unity falls back to `Camera.main`, which is an unnecessary lookup.
- Stacked elements (cards piled up in a card game) create overdraw: merge layered elements at runtime into fewer elements and batches.
- **Shadow and outline of images**: the built-in `Shadow` and `Outline` components keep elements batching, but `Shadow` doubles an element's vertices and `Outline` makes them 5x. Blur, filters and particles: [effects](ugui-effects.md).

## Long lists

A `ScrollRect` that holds every item pays for all of them in every frame it scrolls. Inventory, leaderboard, chat, shop: read [scrolling lists](ugui-lists.md) before you write one.

## Open only if

- you build a scrolling list with more rows than fit on the screen: [scrolling lists](ugui-lists.md)
- you add masks, a dimmed screen with a hole, tints per element, shadows, blur or particles between UI elements: [effects](ugui-effects.md)
- you create or choose font assets, need Chinese or another large character set, use outlines on text, or have many texts whose scale never changes (`isTextObjectScaleStatic`): [TextMeshPro](textmeshpro.md)
- you animate UI from code: [tweens](../zero-gc/library-selection-tweens.md)
- you write a shader for a Canvas: [Canvas shaders](../shader-authoring/ui-canvas.md)
