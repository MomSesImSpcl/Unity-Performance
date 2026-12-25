# Forward, Forward+, Deferred or Deferred+

Unity 6.7 / URP 17.7. Set on the Universal Renderer > Rendering Path. Other pipeline settings: [URP settings](../rendering-engine/urp-settings.md), [settings checklist](../rendering-engine/urp-settings-checklist.md).

| Scene | Path |
| --- | --- |
| Few lights, mobile or low-end | **Forward** |
| Many lights, more than 2 blended reflection probes, Entities, MSAA wanted | **Forward+** |
| GPU Resident Drawer | **Forward+** or **Deferred+** |
| Very many wide lights on opaque surfaces, no Rendering Layers | **Deferred+**, compared with Forward+ |
| Many small lights on opaque surfaces, no Rendering Layers | **Deferred**, compared with Forward+ |

| Path | Limits |
| --- | --- |
| Forward | Main light + up to 8 per object; more lights are dropped and the picture changes. The cheap Per Vertex light mode works only here. |
| Forward+ | No limit per object, one per camera: 256 on desktop and console, 32 on mobile, WebGL, WebGPU and OpenGL. CPU time for the light lists every frame. |
| Deferred, Deferred+ | Shader model 4.5, no OpenGL or OpenGL ES, no MSAA. Transparent objects and Overlay cameras go through a forward path. G-buffer bandwidth even with few lights; Rendering Layers add a target. |

If Deferred is not possible, URP silently uses Forward instead, Deferred+ becomes Forward+: check the pass names in the Frame Debugger on the device. With Forward the 8 lights per object are back.

**Keep Main Light and Additional Lights on Per Pixel in every path.** Disabled turns lights off and Per Vertex turns the shadows of additional lights off, in Forward+ too.

Measured (GPU ms, 1920×1080, GTX 1080 Ti, D3D12, [conditions](../../research/lighting-shadow-performance/measurements.md)):

| | Forward | Forward+ | Deferred | Deferred+ |
| --- | --- | --- | --- | --- |
| no lights | 0.55 | 0.57 | 0.61 | 0.91 |
| 64 lights, 30 m range | drops lights | 4.1 | 10.0 | 3.2 |

Compare paths only with the same visible lights: a Forward picture that drops lights is a lower quality, not a saving. Shorter ranges often gain more than another path: [light assignment](light-assignment.md). Subtractive and Shadowmask lights run best in Forward. Tile-based GPUs: [tile and VRS](../rendering-engine/urp-tile-vrs-depth-fetch.md).

Rendering Layers only skip the material calculation of a light; its list entry, shadow map and shadow read stay.

Sources: [Unity path comparison](https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/introduction/urp-concepts/rendering-paths/comparison); UniversalRenderer.cs, UniversalRenderPipeline.cs
