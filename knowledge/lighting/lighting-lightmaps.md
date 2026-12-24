## Lighting and lightmaps

Lights, shadows and probes: [Cameras, lights and shadows](cameras-lights-shadows.md).

- **Mixed lighting mode** (Lighting > Scene): Unity's cost order: Distance Shadowmask highest, Shadowmask lower, Subtractive low; it names none for Baked Indirect. **Subtractive** suits low-end hardware, but static geometry can't shadow dynamic objects without light probes or APV, and baked and realtime shadows don't combine correctly. **Baked Indirect** bakes only bounces; direct light and shadows stay realtime. **Shadowmask** needs an extra texture and probe data, but static casters then leave the realtime shadow map: with many static casters, measure it against Baked Indirect. [Paths](rendering-path-selection.md), [memory](lightmap-memory.md).
- **Shadowmask limits**: at most four Mixed lights may overlap in one area (one RGBA channel each); Unity demotes the extra lights to Baked (Rendering Debugger > Lighting Complexity shows overlap). Unity's tiering: Quality > Shadowmask Mode **Shadowmask** (static GI contributors use baked shadows at every distance) for low and mid mobile, **Distance Shadowmask** for high-end mobile, PC and console.
- **Lightmap resolution**: bake with the lowest Lightmap Resolution and Max Lightmap Size that still looks right. Example (XR e-book): a small scene went from three 512 lightmaps to one by lowering texel density from 40 to 20, with minimal visible loss.
- **Scale In Lightmap** (Mesh Renderer > Lightmapping): lower it for distant objects so they take less lightmap space.
- **Contribute GI off** for small or thin objects (pebbles, wires) unless they shape the lighting (bright or emissive).
- **Bicubic Lightmap Sampling** (Unity 6.1+, Project Settings > Graphics) smooths low-resolution lightmaps, so lower resolutions stay acceptable.
- **[URP]** **APV streaming** for worlds larger than memory: per quality level in the URP Asset, Enable GPU Streaming (CPU to GPU) and Enable Disk Streaming (disk to CPU; does nothing without GPU Streaming); only cells in the camera frustum load.
- **[URP]** **APV SH Evaluation Mode**: per-vertex probe sampling for low-end devices (URP Asset > Lighting, Advanced Properties).
- **APV Leak Reduction Mode** (Probe Volumes Options override): **Performance** samples APV once (cheap, simple cases only); **Quality** samples one to three times (as cheap in simple cases, more in complex ones); **None** skips it. Lower probe density in empty areas: density drives bake time and disk size. Scenario blending: set the cells blended per frame to spread the work.
- **APV sky occlusion** bakes longer and uses more runtime memory; the deprecated Progressive CPU backend counts bounced sky light twice, so bake it with another backend.
- **[URP]** **Realtime lights per camera**: desktop and console 1 main + 256 additional; mobile, WebGL, WebGPU and desktop OpenGL Core 1 + 32; OpenGL ES 3.0 and earlier 1 + 16.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-limits-in-urp, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/probevolumes/options-override-reference
