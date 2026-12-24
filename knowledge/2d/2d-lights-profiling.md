# 2D light batching, shadows and profiling

Light cost basics and sprite batching: [2D rendering and lights](2d-rendering.md).

Lighting-specific geometry/attachment trade-offs: [2D lighting cost](../lighting/lighting-2d-cost.md).

- **[2D]** **Light batches**: sorting layers share one light texture and one shadow texture only when they need exactly the same lights. Align the **Target Sorting Layers** of the lights and of the Shadow Caster 2D components to merge batches; the **Light Batching Debugger** lists what differs. A light texture exists per blend style per group of sorting layers: use one or two blend styles.
- **[2D]** **Normal maps** add a depth pre-pass per layer batch into a full-size render texture, so their cost grows with the batch count.
- **[2D]** A **shadow caster** is drawn once per 2D light that lights it. **Use Rendering Layers** (URP asset) for 2D lights can slightly reduce GPU performance.
- **[2D]** **Strip 2D Unused Variants** (URP Graphics settings > Additional Shader Stripping Settings; off by default) keeps only the 2D light variants the build's scenes use: smaller build and fewer variants, not faster frames. It may strip variants a scene loaded at runtime needs: play every scene of the build.
- **[2D]** Light 2D and its shadows take custom materials from Light2D and Shadow2D Shader Graphs. Shadow materials need 2D Shadow Geometry Version Enhanced; switching it rebuilds every Shadow Caster 2D in the project. Unity states no cost for either, and their effect on light batching is unmeasured.
- **[2D]** **2D Graphics Profiler module** (URP): normal, light and shadow textures, Light Batches (lights that could not batch), shadow-caster draw calls and triangles, pass timings, and a per-object table of lights and shadow casters. Pair it with the Light Batching Debugger to find which lights split batches.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/2d-light-batching-debugger, https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/secondary-textures, https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/2d-light-properties-explained, https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/2d-graphics-profiler-module-reference, https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/2d-shadows/2d-shadow-custom-material
