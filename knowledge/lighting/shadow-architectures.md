# Advanced shadow architectures and their adoption cost

Research/custom renderer guidance. These are not URP toggles or established wins for every Unity project. Start with [caster reduction](shadow-casters.md), [cascades](shadow-cascades.md), and [fixed PCF](shadow-filtering-pcf.md).

- **SDSM** analyzes receiver depth/distribution to fit cascades. Reductions, conservative bounds, camera-change handling and synchronization/indirect submission must be budgeted. Immediate GPU-to-CPU readback can erase the benefit; stale bounds can clip shadows.
- **Irregular Z-buffer shadows** place samples according to visible receivers rather than a uniform light image. They address perspective aliasing but need irregular data structures, scatter/visibility construction and bounded storage. Primitive/sample distribution and contention determine cost. This is a different renderer, not a texture-resolution setting.
- **Virtual shadow maps** allocate small pages of very high virtual-resolution maps where needed; page tables, request generation, physical pool management, invalidation and filtering across page boundaries replace a simple atlas. Static residency can save redraws, while moving lights/casters, foliage/deformation, camera cuts and overflow can thrash the cache. Unreal's implementation is an example, not a Unity package or comparable benchmark.
- **Ray-traced shadows** trace visibility to sampled area-light positions; samples × rays, acceleration-structure build/update, alpha-tested traversal, denoising and histories all contribute. Hardware RT and pipeline/API support are required for practical paths; compute emulation is a distinct workload. More accurate occlusion does not guarantee low noise or low latency. Stock URP raster shadows do not gain this by enabling a shader keyword.
- **Hybrid shadows** retain raster/cached distant visibility and trace important near/contact regions. Define transition ownership, matching light sizes, bias, temporal validity and fallback where RT is absent. Avoid double-darkening visibility at the seam.

Adopt only after a target capture shows the current map architecture cannot meet the required visual/budget constraints. Prototype one light/view, then pressure-test dynamic content and capacity. Include engineering cost, memory peak and worst-frame behavior in the decision, not just average receiver time.

Verification: compare silhouettes/contact, moving geometry, off-screen occlusion, cuts and worst-case residency; report source review, compile, visual and performance evidence separately. No production implementation or new native performance claim is supplied for these architectures.

Sources: [MJP/SDSM](https://therealmjp.github.io/posts/shadow-maps/), [virtual shadow maps](https://docs.unrealengine.com/5.6/en-US/virtual-shadow-maps-in-unreal-engine/), [source/research limits](../../research/lighting-shadow-performance/findings.md).
