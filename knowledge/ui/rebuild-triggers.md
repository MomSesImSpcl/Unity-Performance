## 2. Rebuild trigger inventory (check them one by one)

| Trigger | Explanation | Fix |
|--------|------|------|
| Modifying Text/Image every frame | Goes dirty → whole Canvas rebuilds | Dirty check: don't write when the value is unchanged (`if (v == _last) return;`) |
| Moving UI element positions every frame via animation or code | Transform changes trigger layout | Isolate moving elements into a child Canvas; for pure translation animation, move the whole Canvas's RectTransform where possible |
| Layout Group (V/H/Grid) + ContentSizeFitter | Any child change recomputes the whole group's layout; nested, the cost is exponential | Disable layout components on runtime views: position them, then disable — or hard-code the anchors when authoring the view. Dynamic lists compute their own coordinates |
| Abusing `LayoutRebuilder.ForceRebuildLayoutImmediate` | Forces a synchronous rebuild | Call it once on the single frame that genuinely needs it |
| Toggling elements with `SetActive` every frame | Rebuild + lifecycle callbacks | Use `enabled` / alpha / scale = 0 instead |
| Runtime `SetParent` to change depth or move containers (highlighting a card, or reparenting an avatar to the top layer and back during a results sequence) | The Canvases of **both** the old and new subtrees go dirty and rebuild in cascade — and this usually happens on the frame with the heaviest effects. A per-player serial sequence means two full rebuilds per player | Raise the depth in place with a child Canvas's `overrideSorting + sortingOrder`; or move only a proxy highlight frame, leaving the element's own depth alone |
| Using a transparent color as "hidden" per Image (setting color alpha = 0 / a hide color — especially on large state-switching elements) | A transparent Graphic is still in the registry, the raycast list, and the rebuild (cullTransparentMesh saves only mesh rendering, not these); it still goes dirty and rebuilds on state change | Express hiding with `image.enabled = false` (component-level, with no OnEnable/OnDisable lifecycle chain); use color/alpha only for elements that genuinely tween a fade; hide whole groups with a CanvasGroup |
| Animator attached to UI | The Animator writes properties every frame even when values don't change → dirty every frame | Replace UI animation with a tween library (DOTween and similar, which write only while animating) |
