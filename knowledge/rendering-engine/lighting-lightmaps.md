## Lighting and lightmaps

Lights, shadows and probes: [Cameras, lights and shadows](cameras-lights-shadows.md).

- **Mixed lighting mode** (Lighting > Scene): **Subtractive** is the cheapest and suits low-end hardware, but static geometry can't shadow dynamic objects without light probes or APV, and baked and realtime shadows don't combine correctly. **Baked Indirect** bakes only bounces; direct light and shadows stay realtime, so it is expensive (**[mobile]** avoid). **Shadowmask** costs the most memory and performance (extra Shadowmask texture and probe data) for baked shadows in the distance: mid- to high-end only.
- **Lightmap resolution**: bake with the lowest Lightmap Resolution and Max Lightmap Size that still looks right. Example (XR e-book): a small scene went from three 512 lightmaps to one by lowering texel density from 40 to 20, with minimal visible loss.
- **Scale In Lightmap** (Mesh Renderer > Lightmapping): lower it for distant objects so they take less lightmap space.
- **Contribute GI off** for small or thin objects (pebbles, wires) unless they shape the lighting (bright or emissive).
- **Bicubic Lightmap Sampling** (Unity 6.1+, Project Settings > Graphics) smooths low-resolution lightmaps, so lower resolutions stay acceptable.
- **[URP]** **APV streaming** for worlds larger than memory: per quality level in the URP Asset, Enable Disk Streaming (disk to CPU) and Enable GPU Streaming (CPU to GPU; needs Disk Streaming); only cells in the camera frustum load.
- **[URP]** **APV SH Evaluation Mode**: per-vertex probe sampling for low-end devices (URP Asset > Lighting, Advanced Properties).
- **APV sky occlusion** bakes longer and uses more runtime memory; it needs the Progressive GPU lightmapper.
- **[URP]** **Realtime lights per camera**: desktop and console 1 main + 256 additional, mobile 1 + 32, OpenGL ES 3.0 and earlier 1 + 16.
