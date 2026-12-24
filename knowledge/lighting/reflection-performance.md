# Reflection capture, filtering and sampling budgets

Unity 6.7 / URP first. Apply when reflections spike or consume memory; separate probe *capture*, cubemap filtering and receiver sampling. [Existing probe rules](shadows-reflections-birp-lights.md) retain their documented slicing behavior.

Prefer baked captures when the reflected world is static. For realtime probes, reduce resolution, useful culling mask/far distance and update frequency, then inspect the materials that expose error. Six faces can repeat culling/geometry/shadow work; filtering to roughness mips adds work beyond six scene renders. A probe that excludes important geometry may be fast but wrong.

Schedule On Awake/Via Scripting (URP) or supported HDRP On Demand modes from dirty events and reflected importance. Round-robin updates need maximum staleness and bounded simultaneous captures; don't start a new RenderProbe while its previous time-sliced result is incomplete. Use the returned render ID and IsFinishedRendering before releasing/switching resources. Time slicing spreads work; it doesn't remove it, and can mix times across faces. Abrupt light changes expose seams/latency.

Arithmetic: an uncompressed RGBA16F cubemap with edge R and full mips uses roughly `6*R²*8*4/3` bytes: R=256 about 4 MiB, R=512 about 16 MiB. Double buffering, filtering temporaries and capture depth add to the peak. Actual formats/compression/pool allocation must be inspected; baked compressed cubes can differ greatly.

Probe blending and box projection improve spatial continuity/parallax but add samples/math and cannot represent arbitrary occlusion. Forward blends at most 2 probes per object. Clustered paths blend more only with **Probe Blending** on (off by default) and then copy every visible probe **uncompressed** into an atlas, about 85 × R² bytes: R=128 1.3 MiB, 256 5.3, 512 21. Compressing the cubemap does not help there; lower resolution or fewer visible probes does. Rough surfaces can tolerate lower capture resolution, but a distant small mirror may remain sensitive. IBL split-sum/prefiltering reduces runtime integration by moving work into the bake/capture; it doesn't make filtering free.

Do not treat diffuse AO as a universal multiplier for specular or substitute SSR for off-screen reflections. Specular occlusion and SSR fallback require separate quality checks; reuse [AO/SSR guidance](../rendering-engine/urp-ao-ssr.md).

Verify steady-state sampling and capture spikes independently; log resolution, faces/updates, slicing mode, render IDs, peak memory and visible latency. Test multiple dirty probes, fast lighting changes, room crossings, mirror views and camera cuts.

Sources: [Unity probe performance](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/reflections/ref-probe-performance), [IBL](https://google.github.io/filament/main/filament.html).
