# Screen-space warps and projected shockwaves

Unity 6.7. UV distortion changes where the image is sampled; it cannot reveal offscreen/occluded content. Declare normalized source UV, pixel offsets, viewport scale/bias, aspect ratio and stereo conventions. [Inputs](masks-inputs.md).

**Basic Graph:** normalized UV → add decoded linear noise/flow RG in [-1,1] × strength × mask → URP Sample Buffer.UV. For pixel strength divide offset by actual input width/height. HLSL uses the same sampling path. A neutral encoded vector (0.5,0.5) gives zero offset; sRGB-decoding a flow texture corrupts it.

**Aspect-correct radial:** `p=(uv-center)*float2(width/height,1)`; r=length(p). Guard r=0 before normalizing. A ring mask is `1-smoothstep(0,width,abs(r-radius))` for positive width; optional derivative smoothing filters its edge. Offset along radial/tangential direction, convert the X unit back by aspect, then sample. Animate radius and a decaying envelope separately. [Shockwave recipe](../post-processing-recipes/shockwave.md).

**World center:** project event position through the current camera to the correct viewport; reject/fade points behind the camera and outside the intended range. A world-space wavefront instead compares reconstructed world distance to radius, so it wraps scene surfaces differently from a screen ring. Screen pixels and world meters are not interchangeable.

**Lens/polar:** centered radius polynomial warps can suggest barrel/pincushion; angle/radius offsets create vortices/portals; row/cell offsets create glitches. A bounded periodic seed produces deliberate events rather than whole-frame random jitter. Angular seams/center singularities need a policy. [Existing procedural math](../shaders/hlsl-procedural-math.md).

**Edges/foreground:** choose border clamp, fade, overscan/crop or fallback color. Clamping can stretch border pixels; no policy recovers missing data. Depth-aware rejection can reduce foreground pulling but cannot invent the correct hidden background. Distortion on glass/heat objects may be a material/local vector buffer rather than a full-screen effect. Scene Opaque Texture excludes later transparents; current color includes only already-rendered layers.

Artistic start: 1–2 pixel displacement and a broad soft mask; larger deliberate effects need user-adjustable motion intensity. Test zero strength, center, corners, aspect changes, transparent foreground, camera shake, render scale and eye alignment. A full-screen shift often means offset not multiplied by its mask. [Existing haze/blur integration](../post-processing/blur-backgrounds-ui.md), [accessibility](accessibility.md).

Sources: [Lettier chromatic offsets](https://lettier.github.io/3d-game-shaders-for-beginners/chromatic-aberration.html), [6.7 input contract](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass).
