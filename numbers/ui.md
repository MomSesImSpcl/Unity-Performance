# Numbers: uGUI, UI Toolkit bindings, Smart Strings

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. The figures of one system say nothing about the other: the two were not compared with each other.

## uGUI: hidden canvas

- While hidden, a graphic that changes still rebuilds its mesh either way. At alpha 0 the canvas also still runs `Canvas.BuildBatch` for each change (about 2 µs for 20 Images, against 20 µs visible); `canvas.enabled = false` skips it. Re-showing either costs one `BuildBatch` (6000.7.1f1 Development player, Screen Space Overlay).

## uGUI: scrolling lists

- A plain ScrollRect holding every item pays about 2-3 µs per item in every frame it scrolls, with no rebuild at all, plus a slow open: 1,000 two-graphic cells cost 1.8 ms per frame and 0.18 s to create, 10,000 cost 29 ms and 1.2 s (6000.7.1f1 IL2CPP player, i7-5930K; slower on CoreCLR).
- Fixed-height rows, hand recycler: It allocates nothing, rebuilds no layout and cost 0.04 ms per frame at 1,000 items and 0.19 ms at 10,000 in the same player.
- Elements per row: a crafting window with 400 recipes and recycled rows, one inventory change per frame, main thread, median of 5 runs, IL2CPP Master / CoreCLR (6000.7.1f1, i7-5930K). Three labels and a marker graphic per row: 81.7 / 85.5 µs. Without the marker: 77.1 / 66.6. Two labels instead of three: 75.7 / 60.9. Both: 70.1 / 54.0. While scrolling 24 px per frame: 141 / 168 µs against 113 / 121 µs with both. The CoreCLR runs spread by up to 20 %.
- The same window, the check "can this be crafted" for every visible row: reading the ingredients as `List<T>` instead of `IReadOnlyList<T>` took 70.0 instead of 81.7 µs per frame on IL2CPP Master; on CoreCLR the difference was within the spread.

## uGUI: masks, shadows, blur and particles

Measured in 6000.7.1f1 IL2CPP players (CoreCLR close), 1280x720, i7-5930K, GTX 1080 Ti.

- **Masks, holes and tints**: IL2CPP and CoreCLR players, otherwise the same setup. Frame-time differences were mostly noise, so the rows compare draws.
- **Shadow and outline**: They keep elements batching: 1,000 images with `Shadow` drew in 2 draw calls and a static frame took 0.25 ms; [UIEffect](https://github.com/mob-sakai/UIEffect) 5.15.2 (MIT) took 1,001 draws and 2.4 ms, because every `UIEffect` has its own material. Over images and text it took 1.4-2.5x as long to rebuild.
- **UIEffect blur** is one pass with 25, 81 or 169 texture samples (Fast, Medium, Detail): over the full screen it added 0.09, 0.29 and 1.04 ms of GPU time.
- **Particles: a normal ParticleSystem in a Screen Space - Camera canvas** costs less main-thread time than a UI particle package: 50 effects of 200 particles took 0.56 ms per frame, one draw call each. [ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI) 4.15.1 (MIT) simulates and bakes on the main thread (3.11 ms, or 0.82 ms with Mesh Sharing, where all copies look the same) but draws all same-material effects in one call: use it where particles need `Mask` or `RectMask2D` or must sort between elements.

## UI Toolkit bindings

- An `EveryUpdate` binding that converts to `string` allocates every frame even when the value is unchanged (an `int` bound to `Label.text`: one 24-28 B string per binding per frame on Mono and IL2CPP; a `float` bound to `Slider.value` allocates nothing): bind a cached `string` property or use `OnSourceChanged`. Measured in 6000.7.1f1 Windows x64 Development players, i7-5930K.

## Smart Strings

- Measured (6000.7.1f1, i7-5930K, IL2CPP Release): `Smart.Format` cost 11.3 µs and 850 B per call against 0.91-0.94 µs and 64 B for `string.Format` (18x the time on Mono Release); parsing once saved 10-25% of the time, `FormatInto` about 30% of the time and 55% of the bytes but still allocated 379 B per call, `AppendSmart` 441 B.

## Flying icons

Rule: [pooled Images or one graphic](../knowledge/particle-recipes/ui-collection.md#pooled-images-or-one-graphic). Icons that fly all the time over a canvas of 1280 x 720; main thread per frame above the empty canvas, median of 5 rounds in random order.

| Icons | one graphic | pooled `Image` objects, one loop | object with a coroutine, made and destroyed |
| --- | --- | --- | --- |
| 10 | 0.028 / 0.024 ms | 0.042 / 0.047 ms | 0.040 / 0.055 ms |
| 50 | 0.033 / 0.028 ms | 0.051 / 0.069 ms | 0.080 / 0.11 ms |
| 200 | 0.098 / 0.060 ms | 0.27 / 0.28 ms | 0.35 / 0.38 ms, 1,899 B per icon (CoreCLR) |

## List with rows of different height

Rule: [variable lists](../knowledge/coding/ugui-variable-lists.md). Chat lines of one to four lines in a view of 400 x 600, scrolled by 45 units per frame; main thread per frame above a scene without a list, mean over the run, median of the rounds.

| List | per frame | garbage per frame (CoreCLR) | first frame |
| --- | --- | --- | --- |
| `VariableList`, 1,000 rows | 0.11 / 0.13 ms | 0 B | 1.6 / 2.1 ms |
| `VariableList`, 10,000 rows | 0.12 / 0.15 ms | 0 B | 2.6 / 2.4 ms |
| pooled cells under a `VerticalLayoutGroup`, 1,000 rows | 0.30 / 0.41 ms | 410 B | 2.8 / 4.0 ms |
| 1,000 real rows under a `VerticalLayoutGroup` | 1.9 / 2.8 ms | 0 B | 117 / 175 ms |
