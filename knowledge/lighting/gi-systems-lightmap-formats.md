## GI systems and lightmap formats

Mixed modes and lightmap size: [Lighting and lightmaps](lighting-lightmaps.md). Bake workflow: [Lighting bake backends](../authoring/lighting-bake-backends.md).

- **Pick one GI system.** Baked GI (lightmaps, Light Probes, Reflection Probes) and Enlighten Realtime GI share no data, so enabling both greatly raises bake time and runtime memory. Using both is rarely recommended: limit it to high-end platforms and/or tightly controlled scenes with predictable costs.
- **Baked GI**: usually better quality than Enlighten. **Enlighten**: indirect light updates when lights change (Editor or runtime), but often runs at a significantly different resolution than the bakers and gives no GI from realtime shadows.
- **Experimenting**: disable both GI systems for faster lighting updates; SSAO partly stands in for the missing indirect light.
- **Light Mode runtime cost**: Baked none (slowest iteration, no specular highlights); Mixed high (indirect baked, slow iteration); Realtime highest (fast iteration, no indirect light unless Enlighten). Beyond Shadow Distance: Realtime casts no static shadows, Mixed none unless baked with Shadowmask Lighting Mode, Baked keeps them.
- **Lightmap Encoding** (Player Settings > Other Settings): High Quality = HDR, which skips the decode so shaders are a few ALU instructions shorter; Normal = RGBM; Low = dLDR on mobile (clamps baked intensities above 2), same as Normal elsewhere.
- **Lightmap Compression** (Lighting window) on: desktop and console lightmaps use BC6H: same GPU memory as DXT5 (8 bpp on Standalone), better quality than DXT5 + RGBM, no RGBM banding.
- **Memory per pixel**: **[mobile]** Android ASTC 3.56 bpp for dLDR, RGBM and HDR (so HDR adds no memory there); Android ETC2 RGBA RGBM 8 bpp vs ETC2 RGB dLDR 4 bpp; iOS/tvOS ASTC 3.56 bpp for dLDR and RGBM, but HDR is RGB9E5 at 32 bpp (about 9x the memory).

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/choose-a-lighting-setup, https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/lighting-light-sources/components/configuring/light-modes/choose, https://docs.unity.com/en-us/engine/6000.6/manual/lighting-overview/direct-and-indirect-lighting/lightmap-data/lightmaps-technical-information
