# uGUI effects: masks, holes, tints, shadow, outline, blur and particles on a Canvas

For elements on a `Canvas`; the general rules are in [uGUI](ugui.md). UI Toolkit: [filters, shadows and materials](ui-toolkit-effects.md). Test setup and full figures: [numbers](../../numbers/ui.md#ugui-masks-shadows-blur-and-particles).

## Masks

The figures for masks, holes and tints compare draws; frame-time differences were mostly noise.

- **One mask**: `RectMask2D` and `Mask` cost the same within noise; `RectMask2D` adds no draw.
- **Many equal masks that do not overlap**: `Mask` batches, `RectMask2D` does not: 20 `Mask`s with one sprite added 2 draws in all, 20 `RectMask2D`s 19. Not measured: masks with different sprites or overlapping content (expect worse batching) and the stencil shape's overdraw on mobile GPUs.

## Holes in a dimmed screen (tutorial highlight)

- **Hole in a full-screen dim**: one rectangular hole is cheapest as four plain images around it (1 draw against 5). Round or many holes: [UnmaskForUGUI](https://github.com/mob-sakai/UnmaskForUGUI) 1.4.2 (MIT), 5 draws for 1, 10 or 50 holes of one sprite.

## Colour or shader value per element

- **Per-element colour or shader value**: put it into the vertex colour while values change rarely: 100 images stayed in one draw, one material per image took about 100 draws. When every value changes every frame the two cost about the same.

## Shadow and outline

- **Use the built-in `Shadow` and `Outline` components.** They keep elements batching: 1,000 images with `Shadow` drew in 2 draw calls. [UIEffect](https://github.com/mob-sakai/UIEffect) 5.15.2 (MIT) took 1,001 draws, because every `UIEffect` has its own material, and 1.4-2.5x as long to rebuild over images and text. `Shadow` doubles an element's vertices, `Outline` makes them 5x.

## Filters, transitions and blur

- **Tone and colour filters, transitions, blur** (not built in): UIEffect, one `UIEffect` as the source and `UIEffectReplica` on every other element. Replicas batch again (2 draws) but rebuild no faster.
- **UIEffect blur** is one pass with 25, 81 or 169 texture samples (Fast, Medium, Detail): over the full screen Medium added about 3x and Detail over 11x the GPU time of Fast. It blurs the element's own texture, not what lies behind it.

## Particles between UI elements

- **Particles: a normal ParticleSystem in a Screen Space - Camera canvas** costs less main-thread time than a UI particle package, but one draw call per effect. [ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI) 4.15.1 (MIT) simulates and bakes on the main thread (over 5x the time at 50 effects of 200 particles, or about 1.5x with Mesh Sharing, where all copies look the same) but draws all same-material effects in one call: use it where particles need `Mask` or `RectMask2D` or must sort between elements. Keep each effect below 16,384 billboard particles: at 65,536 vertices it draws nothing and logs an error every frame.
