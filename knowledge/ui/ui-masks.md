## uGUI masks, holes and per-element colour

Part of [UI rendering cost](ui-gpu-cost.md). Measured in 6000.7.1f1 IL2CPP and CoreCLR players, 1280x720, i7-5930K, GTX 1080 Ti. Frame-time differences were mostly noise, so the rows compare draws.

- **One mask**: `RectMask2D` and `Mask` cost the same within noise; `RectMask2D` adds no draw.
- **Many equal masks that do not overlap**: `Mask` batches, `RectMask2D` does not: 20 `Mask`s with one sprite added 2 draws in all, 20 `RectMask2D`s 19. Not measured: masks with different sprites or overlapping content (expect worse batching) and the stencil shape's overdraw on mobile GPUs.
- **Hole in a full-screen dim**: one rectangular hole is cheapest as four plain images around it (1 draw against 5). Round or many holes: [UnmaskForUGUI](https://github.com/mob-sakai/UnmaskForUGUI) 1.4.2 (MIT), 5 draws for 1, 10 or 50 holes of one sprite.
- **Per-element colour or shader value**: put it into the vertex colour while values change rarely: 100 images stayed in one draw, one material per image took about 100 draws. When every value changes every frame the two cost about the same.
