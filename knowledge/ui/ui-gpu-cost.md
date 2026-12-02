## 6. UI rendering cost (GPU side)

- **Overdraw is the UI's main GPU cost**: layers of full-screen semi-transparent backdrops (fake blur, vignettes, masks) are very expensive on mobile. Check with the Overdraw view; use opaque where you can; and set `canvas.enabled = false` on views that are hidden behind others instead of continuing to draw them.
- For click regions, use an overridden `Rectangle` / empty Graphic (participates in raycasting, emits no vertices) rather than laying down a transparent Image.
- The `Mask` component is based on the stencil buffer: each Mask costs two DrawCalls and breaks batching. Use **RectMask2D** for list clipping (pure shader clipping, cheap).
- UI atlases: put the small sprites of one view into the same SpriteAtlas to reduce texture switches; use 9-slice instead of stretching a large image.
- A camera-space Canvas costs extra matrix work compared to Overlay; if you don't need to interleave 3D, use Screen Space - Overlay.
- **World Space and Screen Space - Camera canvases: always assign the Event Camera / Render Camera.** Left blank, Unity falls back to `Camera.main`, which is an unnecessary lookup.
- **Fullscreen UI hides everything else**: when a pause or start screen covers the whole scene, disable the camera rendering the 3D scene and disable background canvases hidden behind the top one. **[mobile]** Also lower `Application.targetFrameRate` while the fullscreen UI is up; a static menu doesn't need 60 fps.
- Stacked elements (cards piled up in a card game) create overdraw: merge layered elements at runtime into fewer elements and batches.
