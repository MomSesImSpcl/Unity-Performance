# Diagnose a shader's visible surface

Unity 6.7. Isolate geometry/coordinates, sampling, masks and shading using temporary debug outputs. Keep a known-good material and a controlled camera/light alongside the effect. [Integration failures](troubleshoot-integration.md).

| Symptom | Cause → diagnostic → correction |
| --- | --- |
| Pink | Unsupported target/pass or compile/import failure → inspect actual pipeline and shader messages → choose compatible target/includes; do not treat material reimport as a universal repair |
| Black | Zero alpha/color, absent reflection/light, reversed normal, missing texture or invalid math → output constant color, then normals/masks → fix the first broken layer; metal needs reflected surroundings |
| White | Saturation, wrong data/color import, emission/exposure or default texture → view unclamped intermediate and neutralize post effects → correct range/color space before reducing every value |
| Stretched/swimming pattern | Wrong coordinates, aspect or transform → output UV/local/world grids while moving host/camera → choose stable space and explicit mapping |
| Reversed highlights | Mixed spaces, normal convention, mirrored tangent basis or light sign → debug normals and a single known light → use matching normal/direction transforms and tangent handedness |
| Hard-edge outline cracks | Split normals, insufficient geometry or varying scale → inspect mesh/normal extrusion → use authored smooth extrusion data or a screen-space method |
| Outline disappears at sprite edge | Geometry/atlas region clips samples → use a contrasting neighboring sprite and show UV bounds → provide valid padding/geometry and sprite-local sample guards |
| Dissolve flicker | Hard threshold, noisy mip/derivative discontinuity or depth disagreement → show mask/distance and inspect companion passes → antialias the threshold and share clipping logic |
| Transparent sorting/intersection | Queue, depth write, multi-shell sorting or missing scene data → isolate draw order/depth → change representation/compositing contract rather than blindly adding passes |
| Procedural shimmer | Subpixel frequencies, discontinuous UV derivatives or long/large float coordinates → change distance/time and inspect grid → filter/bake where appropriate and use stable coordinates |
| Flat vertex-deformed lighting | Old normals/tangents remain after displacement → compare normal debug before/after → derive/update a consistent normal model and shadow/motion data |
| Shape changes on resize | UV-based radius/width lacks aspect/unit contract → compare wide/tall UI rects → supply current dimensions and distinguish local units from pixels |

For numeric artifacts follow the existing [numerics](../shaders/shader-numerics.md) rather than inventing platform-independent NaN behavior. For unusual sampled textures follow [sampling](../shaders/texture-sampling.md). A masking or normal debug view often reveals more than tweaking final colors.

Sources: [17.7 Node Reference](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Node-Reference.html), [sprite UV study](https://www.cyanilux.com/tutorials/sprite-local-uv/).
