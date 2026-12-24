# Shadow cascades, stable projections and distribution

Unity 6.7 URP controls: cascade count/splits, maximum distance, last-border fade and main-light atlas resolution. Projection algorithms below are custom-renderer research unless the target implementation exposes them.

Apply cascades to perspective aliasing: nearby receivers need denser shadow texels than far ones. First reduce shadow distance to meaningful receivers, then distribute splits around gameplay detail. More cascades repeat caster culling/draws and partition a finite atlas; a nearer cascade can improve while each tile gets smaller. One/two/four is a test matrix, not a universal recommendation. Shadow fade should hide the range boundary, not erase contact unexpectedly.

A common custom PSSM split is `d_i = λ*n*(f/n)^(i/C) + (1-λ)*(n+(f-n)*i/C)`, for near n>0, far f, C cascades. λ blends logarithmic and uniform spacing; URP split controls are normalized settings, not this automatic algorithm. Keep intervals stable for a scenario. A very wide field of view, low sun, dueling light/view frusta and camera cuts expose overlap/wasted coverage.

For stable custom CSM, bound each frustum slice with a rotation-stable extent (often a sphere), fit the light projection, then snap its light-space origin to a texel grid: `worldTexel = extent/usableResolution`, `snapped = round(center/worldTexel)*worldTexel`. Stabilizing only translation while extent changes still shimmers. Allow guard bands for filter footprints and off-screen casters; aggressive cropping can clip shadows cast into the camera view. Floating-origin shifts must move shadow transforms coherently.

SDSM uses the visible sample/depth distribution to tighten partitions. Depth reduction and GPU/CPU synchronization can cost more than saved resolution; immediate readback stalls, delayed bounds risk missed newly visible receivers. Conservative prediction/reset and a GPU-driven submission design are required. It is not a drop-in URP split toggle. [Alternative architectures](shadow-architectures.md).

Verify slow sub-texel translation, rotation, changing FOV, low sun, distant motion, cascade boundaries and camera cuts. Compare GPU caster/receiver time, actual tile resolution and temporal stability at equivalent visual targets.

Sources: [Microsoft CSM](https://learn.microsoft.com/en-us/windows/win32/dxtecharts/cascaded-shadow-maps), [PSSM](https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-10-parallel-split-shadow-maps-programmable-gpus), [findings](../../research/lighting-shadow-performance/findings.md).
