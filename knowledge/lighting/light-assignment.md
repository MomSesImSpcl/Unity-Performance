# What a realtime light costs: range, overlap, layers, cookies

Unity 6.7 / URP 17.7. Open when a light, a second directional light or large light ranges make the GPU slow, for a high `Forward+ Setup` time, missing lights, or light cookies. How many lights at all: [many lights](many-lights.md). Which path: [rendering path](rendering-path-selection.md).

**Range and overlap decide, not the count.** Every pixel shades each light whose range covers it: with 225 lights of 8 m the GPU frame took 1.7 ms, with 64 of 30 m 4.1 ms, with none 0.6 ([conditions](../../research/lighting-shadow-performance/measurements.md)). Rendering Debugger > Lighting > **Lighting Complexity** shows the overlap.

| Change | How | Risk |
| --- | --- | --- |
| Shorter range, narrower spot | `Light.range`, `Light.spotAngle`; raise the intensity a little | a visible edge if the range is tiny and the light strong |
| Fewer extra **directional** lights | every pixel shades them, they are in no list | |
| Lights off when nobody sees their light | `Light.enabled = false`; intensity 0 is not a safe switch | a hidden lamp can still light a visible wall: test the lit area, not the lamp |
| Forward only: fewer lights per object | URP Asset > Per Object Limit (`maxAdditionalLightsCount`, 0–8, default 4) | lights drop out on big meshes |

**Limits per camera**: 256 on desktop and console, 32 on mobile, WebGL, WebGPU and OpenGL, 16 with OpenGL ES 3.0 as minimum. In Forward+ and Deferred+ the main light counts inside. To change them, embed the package `com.unity.render-pipelines.universal-config`. Lights above the limit are gone without an error.

**Forward+ on the CPU**: jobs sort all visible lights into tiles and depth slices each frame and for each camera. Markers: `Inl_Forward+ Setup`, `Inl_Forward+ Complete`, `Inl_Forward+ Upload` (a `ProfilerRecorder` needs the `Inl_`). More visible lights and probes, a higher resolution or a very long far plane make the tiles coarser, and each pixel then tests more lights. Minimaps and mirrors pay it again.

**Rendering Layers** skip only the material calculation of a light; its list entry, shadow map and shadow read stay. In Deferred they add a render target.

**Light cookies** are cheaper than shadows for a fixed pattern (window bars, lamp grid) and do not follow moving objects.
- All cookies share one atlas (URP Asset > Lighting, default 2048, Color High). When it is too full, URP shrinks **all** cookies and then drops some with a warning. Use Color Low and the smallest good size.
- The atlas has no mips: small far cookies flicker. A point light needs a cube cookie, which takes 2 × 2 faces of space.

**Own shader**: loop, keywords and why lights are missing in Forward+: [custom lighting](../shader-authoring/custom-lighting.md). Use URP's attenuation; a plain `1/d` changes the picture.

Sources: ForwardLights.cs, UniversalRenderPipeline.cs, LightCookieManager.cs; [light limits](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/light-limits-in-urp); [findings](../../research/lighting-shadow-performance/findings.md)
