## URP settings

Render path choice: [Cameras, lights and shadows](../lighting/cameras-lights-shadows.md). Post-processing: [Post-processing](post-processing.md).

- **Forward+** overrides URP Asset lighting: main and additional lights become Per Pixel, Additional Lights Per Object Limit is ignored and reflection probe blending is always on.
- **Additional Lights Per Vertex** is the cheap mode, but works on Forward only and casts no shadows.
- **Deferred G-buffer normals**: Quantized is cheaper but less accurate; Octahedron is accurate but can cost a lot on mobile GPUs. GPU Resident Drawer does not run on Deferred (Unity 6.0).
- **HDR**: the 64-bit HDR format (Quality panel) costs performance and memory; avoid it on low-end hardware.
- **Shader choice**: Simple Lit (Blinn-Phong) for low-end mobile, though unlike legacy mobile shaders it still evaluates every light the URP Asset allows; Baked Lit for objects that need no realtime lighting (realtime variants stripped); Lit is the default but avoid it on low-end mobile; Complex Lit calculates specular twice (clear coat).
- **[mobile]** **Render scale from DPI**: about 96 DPI is enough for most games, so `renderScale = 96f / Screen.dpi` (at 300 DPI a 2400×1200 screen renders 768×384, about a tenth of the pixels). Set it in the URP Asset or at runtime; `Screen.dpi` is 0 when unknown, so guard it.
- **[mobile]** **Render Graph pass merging**: turn Depth Texture and Opaque Texture off when unused. If Opaque Texture is needed, Opaque Downsampling defaults to 4x Bilinear ([checklist](urp-settings-checklist.md)); where pass merging matters, None keeps passes merged (downsampling changes the intermediate resolution and blocks merging): profile both. If Depth Texture is needed, set Depth Texture Mode to After Transparents (no CopyDepth pass between Opaque, Sky and Transparents).
- **Framebuffer fetch** in custom renderer features: read the previous pass with `builder.SetInputAttachment(texture, 0)` instead of `UseTexture` and draw a full-screen triangle with `DrawProcedural` (3 indices, 1 instance); Render Graph then merges the passes and saves bandwidth. Vulkan, Metal and DirectX 12 only; elsewhere it falls back to texture sampling.
- **Decals**: **[mobile]** Technique Automatic switches to Screen Space on GPUs with hidden surface removal, avoiding a depth prepass. Set each Decal Projector's Draw Distance and Start Fade (fraction of Draw Distance where fading begins); give a projector its own material instance only when it needs its own values.
