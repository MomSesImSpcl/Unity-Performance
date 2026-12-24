# Temporal, contact and screen-space shadows

Separate three techniques before choosing one. Unity 6.7 / URP first; histories reuse [existing temporal contracts](../post-processing/temporal-aa-upscaling.md) rather than inventing another temporal framework.

**URP Screen Space Shadows Renderer Feature** resolves the main directional light's shadow-map visibility to a screen texture for opaque receivers. It still renders the main shadow map. It requires depth (can add a prepass), a resolve pass and another texture; savings depend on repeated receiver sampling versus those costs. Transparent receivers still sample maps. It is neither ray-marched contact shadows nor a universal improvement. In a desktop test it cost 0.24 ms more than it saved; on tile GPUs its pass cannot merge with others.

**Screen-space contact shadows** march a short ray from receiver toward the light through camera depth; they recover small contact detail missed by a coarse map. Depth/normal inputs, thickness tolerance, step count and ray length bound work and failure. Off-screen/hidden geometry is missing; thin surfaces, silhouettes and depth discontinuities cause leaks/false occlusion. Use as a short-range supplement with a fade, not authoritative long-range visibility. URP has none; HDRP cost and an open implementation: [screen-space effects](../post-processing/screen-space-effects.md).

**Temporal filtering** reduces stochastic sample noise by reprojecting previous visibility and accumulating valid history. Use motion/depth/normal/light identity checks, neighborhood clipping, and resets on camera cuts, light/projection/atlas changes or resolution changes. Moving casters can invalidate shadows even with unchanged receiver motion/depth; include shadow-change handling. Low sample counts with long history blur moving shadows and lag abrupt lighting.

Poisson disks, blue noise and interleaved gradient noise change error distribution; animated sequences require stable reconstruction and per-view ownership. Don't assume TAA fixes every shadow history or that shared camera buffers are safe in XR. Keep masks in the intended color/visibility domain and account for added memory bandwidth.

Verify static camera/moving caster, moving camera/static caster, disocclusion, screen edges, thin geometry, abrupt light toggles and stereo views. Capture GPU map, resolve/march, temporal and composite times separately; choose cheaper fixed PCF or blob/contact cues when input coverage is inadequate.

Sources: [URP screen shadows](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/renderer-feature-screen-space-shadows), [research scope](../../research/lighting-shadow-performance/findings.md).
