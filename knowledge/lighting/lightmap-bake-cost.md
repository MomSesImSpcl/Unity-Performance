# Bake iteration time and memory are separate budgets

Unity 6.7. Use when iteration/bakes are slow or exceed memory; runtime lightmap savings alone don't justify a costly authoring workflow. Setup/backend requirements stay in [bake backends](../authoring/lighting-bake-backends.md).

Start with low-density preview bakes and bounded samples, then raise only the quality term causing the remaining noise. Sample count often scales tracing work approximately linearly with other settings fixed, but acceleration structures, denoising, scheduling and memory pressure can dominate; don't promise linear wall-clock speedups. Keep settings, backend, hardware, scene revision and cold/warm cache state in bake comparisons.

Packing is a constrained allocation problem: chart area, atlas dimensions, padding and UV waste drive texel count. Exclude tiny/thin low-value GI contributors and adjust Scale In Lightmap by visible lighting importance; avoid destroying important contact/shadow detail. Denoising trades samples for filter work, blur and potential leaks; inspect unfiltered output before increasing samples indiscriminately.

Unity Compute Light Baker is URP/HDRP, opt-in, with hardware RT where available or compute emulation. The 6.7 manual notes lower performance than Progressive GPU on the emulated path and no GPU selection/interactive preview. Progressive backends' deprecation does not make an unsupported backend available in Built-In. Don't translate a bake result from one backend into another's speed claim.

Large scenes: group spatially related data, plan multi-scene bake participation and load required geometry/lights consistently. Batching separate regions can lower peak working set but alter boundary bounce/visibility unless the bake strategy preserves context. Check GPU mesh/acceleration/texel/filter memory and CPU staging/denoiser usage; paging or out-of-core behavior can dominate. Light baking memory is not identical to runtime texture memory.

Reuse the GI cache for similar content/backend; record cache invalidation when changing geometry/settings. Do not clear it as a routine optimization or run competing bakes on the same machine. Incremental previews speed feedback, but final baked results still need consistent inputs and seam checks. Keep release-quality baking outside measured runtime comparisons.

Verify final atlas count, chart utilization, bake stages/elapsed time, peak CPU/GPU memory, output noise/leaks and runtime residency separately.

Sources: [Compute Light Baker](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/direct-and-indirect-lighting/lightmapping/baking-before-runtime/configure/unity-compute-light-baker), [lightmap memory](lightmap-memory.md).
