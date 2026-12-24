# Shadow cascades, stable projections and distribution

Unity 6.7 URP controls: cascade count/splits, maximum distance, last-border fade and main-light atlas resolution. Projection algorithms below are custom-renderer research unless the target implementation exposes them.

Apply cascades to perspective aliasing: nearby receivers need denser shadow texels than far ones. First reduce shadow distance to meaningful receivers, then distribute splits around gameplay detail. Each cascade draws its casters again. One cascade uses the full map; 2, 3 and 4 all give tiles of half the edge, so 4 costs no resolution over 2, only more caster draws (1 → 4 in a test: casters 369 → 719, GPU +0.13 ms). Shadow fade should hide the range boundary, not erase contact unexpectedly.

A common custom PSSM split is `d_i = λ*n*(f/n)^(i/C) + (1-λ)*(n+(f-n)*i/C)`, for near n>0, far f, C cascades. λ blends logarithmic and uniform spacing; URP split controls are normalized settings, not this automatic algorithm. Keep intervals stable for a scenario. A very wide field of view, low sun, dueling light/view frusta and camera cuts expose overlap/wasted coverage.

URP already fits each cascade to a sphere, so the size does not change when the camera turns: look for shimmer first, and check **Conservative Enclosing Sphere** (URP Asset > Shadows; on in new assets, may be off in old ones), which draws fewer casters twice. For stable custom CSM, bound each frustum slice with a rotation-stable extent (often a sphere), fit the light projection, then snap its light-space origin to a texel grid: `worldTexel = extent/usableResolution`, `snapped = round(center/worldTexel)*worldTexel`. Stabilizing only translation while extent changes still shimmers. Allow guard bands for filter footprints and off-screen casters; aggressive cropping can clip shadows cast into the camera view. Floating-origin shifts must move shadow transforms coherently.

SDSM uses the visible sample/depth distribution to tighten partitions. Depth reduction and GPU/CPU synchronization can cost more than saved resolution; immediate readback stalls, delayed bounds risk missed newly visible receivers. Conservative prediction/reset and a GPU-driven submission design are required. It is not a drop-in URP split toggle. [Alternative architectures](shadow-architectures.md).

Verify slow sub-texel translation, rotation, changing FOV, low sun, distant motion, cascade boundaries and camera cuts. Compare GPU caster/receiver time, actual tile resolution and temporal stability at equivalent visual targets.

Sources: [Microsoft CSM](https://learn.microsoft.com/en-us/windows/win32/dxtecharts/cascaded-shadow-maps), [PSSM](https://developer.nvidia.com/gpugems/gpugems3/part-ii-light-and-shadows/chapter-10-parallel-split-shadow-maps-programmable-gpus), [findings](../../research/lighting-shadow-performance/findings.md).
