## 6. UI rendering cost (GPU side)

- **Overdraw is the UI's main GPU cost**: layers of full-screen semi-transparent backdrops (fake blur, vignettes, masks) are very expensive on mobile. Check with the Overdraw view; use opaque where you can; and set `canvas.enabled = false` on views that are hidden behind others instead of continuing to draw them.
- For click regions, use an overridden `Rectangle` / empty Graphic (participates in raycasting, emits no vertices) rather than laying down a transparent Image.
- Use **RectMask2D** for list clipping (pure shader clipping, no extra draw). `Mask` works through the stencil buffer and adds draws, but many equal ones side by side batch: [masks, holes and tints](ui-masks.md).
- UI atlases: put the small sprites of one view into the same SpriteAtlas to reduce texture switches; use 9-slice instead of stretching a large image.
- A camera-space Canvas costs extra matrix work compared to Overlay; if you don't need to interleave 3D, use Screen Space - Overlay.
- **World Space and Screen Space - Camera canvases: always assign the Event Camera / Render Camera.** Left blank, Unity falls back to `Camera.main`, which is an unnecessary lookup.
- **Fullscreen UI hides everything else**: when a pause or start screen covers the whole scene, disable the camera rendering the 3D scene and disable background canvases hidden behind the top one. **[mobile]** Also lower `Application.targetFrameRate` while the fullscreen UI is up; a static menu doesn't need 60 fps.
- Stacked elements (cards piled up in a card game) create overdraw: merge layered elements at runtime into fewer elements and batches.

### Shadows, outlines, blur and particles in uGUI

Measured in 6000.7.1f1 IL2CPP players (CoreCLR close), 1280x720, i7-5930K, GTX 1080 Ti.

- **Shadow and outline: the built-in `Shadow` and `Outline` components.** They keep elements batching: 1,000 images with `Shadow` drew in 2 draw calls and a static frame took 0.25 ms; [UIEffect](https://github.com/mob-sakai/UIEffect) 5.15.2 (MIT) took 1,001 draws and 2.4 ms, because every `UIEffect` has its own material. Over images and text it took 1.4-2.5x as long to rebuild. `Shadow` doubles an element's vertices, `Outline` makes them 5x.
- **What uGUI lacks (tone and colour filters, transitions, blur): UIEffect**, one `UIEffect` as the source and `UIEffectReplica` on every other element. Replicas batch again (2 draws) but rebuild no faster.
- **UIEffect blur** is one pass with 25, 81 or 169 texture samples (Fast, Medium, Detail): over the full screen it added 0.09, 0.29 and 1.04 ms of GPU time. It blurs the element's own texture, not what lies behind it.
- **Particles: a normal ParticleSystem in a Screen Space - Camera canvas** costs less main-thread time than a UI particle package: 50 effects of 200 particles took 0.56 ms per frame, one draw call each. [ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI) 4.15.1 (MIT) simulates and bakes on the main thread (3.11 ms, or 0.82 ms with Mesh Sharing, where all copies look the same) but draws all same-material effects in one call: use it where particles need `Mask` or `RectMask2D` or must sort between elements. Keep each effect below 16,384 billboard particles: at 65,536 vertices it draws nothing and logs an error every frame.
