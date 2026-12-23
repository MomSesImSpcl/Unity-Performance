# SRA-37: Blur, bloom, focus and reconstruction filters

Follow [conventions](conventions.md) and [fullscreen integration](../shader-authoring/fullscreen.md). Prefer supported Volume effects for production bloom, depth of field, motion blur, grading and tone mapping. This topic describes appearance/data choices; existing renderer/compute/performance topics own pass engineering.

**Inputs/controls:** owned color source/destination, `_Radius` pixels >=0, `_Strength` [0,1], positive dimensions; depth for focus, motion/depth/history for motion blur, exposure/HDR threshold for bloom. Artistic starts depend on output resolution; radius 4 pixels is an example, not a universal preset.

**Graph/HLSL sample contract:** offset normalized UV by `pixelOffset/inputSize`, sample neighbors, accumulate weighted colors, divide by the weight sum. Graph Sample Texture/URP Sample Buffer calls use explicit UVs; HLSL uses pipeline BlitSource/helper conventions. Multiple passes need distinct owned targets/dependencies. A graph with one texture sample is not a Gaussian blur merely because Radius is exposed.

| Family | Construction / expected character |
| --- | --- |
| Box | Equal-weight rectangular neighborhood; separable form or repeated boxes approximate broader smoothing |
| Gaussian | Symmetric weights proportional to `exp(-x*x/(2*sigma*sigma))`, sigma>0; normalize; horizontal/vertical passes for separable blur |
| Kawase | Repeated diagonal offset sampling through ping-pong targets; a tuned approximation, not identical to Gaussian |
| Dual filter | Downsample pyramid then upsample/combine; record level radii/weights so resize does not change the intended look |
| Bloom | Extract/soft-threshold HDR bright contribution → blur/pyramid → additive composite; not ordinary whole-screen blur |
| Sharpen | Original plus strength × (original-lowpass); control halos/negative/HDR behavior |
| Radial | Samples along center-to-pixel direction; normalize weights, clamp/fade borders |

Depth of field needs a circle-of-confusion model/foreground treatment; simply blurring distant depth creates halos at foreground silhouettes. Motion blur needs valid velocities, shutter/time convention, disocclusion and camera/object motion treatment; blending frames is a ghost trail. Edge-aware blur weights depth/normal differences when appropriate. Color grading/LUT/tone mapping needs a declared color/exposure domain, not an arbitrary RGB lookup.

Low: supported built-in effect or one bounded filter; richer: multi-resolution/edge/temporal treatment with explicit resource ownership. Runtime resize/reset/history invalidation follows pass lifecycle. Test a checker, impulse, constant color, HDR bright point, foreground edges, zero radius, camera cuts and render-scale changes. Constant-color drift means unnormalized weights. [Existing render graph](../rendering-engine/render-graph-principles.md), [sampling](../shaders/texture-sampling.md).

Sources: [existing post-processing setup](../authoring/post-processing-grading.md), [Unity fullscreen integration](../authoring/shaders-urp-features.md).
