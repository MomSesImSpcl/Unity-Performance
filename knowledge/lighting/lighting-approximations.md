# Replace expensive lights while retaining their cues

Apply when the artistic/gameplay cue can survive reduced physical accuracy. Compare the whole replacement: extra geometry, overdraw, texture memory and maintenance can exceed one small unshadowed light. [Additional cues](approximation-cues.md).

| Replacement | Work avoided / implementation | Cue and limitation |
| --- | --- | --- |
| Cookie | Modulate an existing point/spot light with a texture instead of rendering static occlusion | Preserve beam shape and direction; still evaluates a light, cannot react to moving blockers |
| Emissive surface | Draw bright source without local lighting | Preserves source color/shape, but adds no direct diffuse/specular illumination by itself |
| Baked emissive GI | Bake source contribution into lightmaps/probes | Static bounce/spill retained; runtime emissive animation doesn't update baked indirect |
| Blob shadow | Receiver-aligned textured quad/simple shader | Cheap ground contact; no self-shadow/complex receiver conformance; avoid transparent overdraw/z-fighting |
| Projected shadow/decal | Project a simplified silhouette onto selected receivers | Better conformance, but projection/decals cost passes and can leak through surfaces |
| Vertex colors | Bake diffuse gradients/AO into mesh vertices | No light loop/extra texture; needs enough vertices and fails on moving lighting |
| Vertex lighting | Evaluate at vertices and interpolate | Broad diffuse cues; misses small lights/specular and normal detail on coarse triangles |
| Directional gradient | Dot a normal/position with an authored axis and ramp | Stable stylized form; doesn't produce dynamic occlusion or full view-dependent response |
| MatCap | Lookup a view-space normal into an authored lighting texture | Compact stylized highlights; reflections stick to view and ignore world lighting |
| Rim light | View/normal edge term | Silhouette separation, not a physical replacement for local light or shadow |

Use a shared, pipeline-compatible material/shader, retain batching and cull bounds, and restrict projected receivers. Fade representations with stable thresholds rather than doubling brightness through transitions. For moved objects, do not apply static baked occlusion in a world-inconsistent way. Keep color space/exposure consistent with the lighting stack; bloom is a separate screen effect, not evidence that a source lights its environment.

URP/Built-In/HDRP differ in decal/projector support, lighting modes and shader integration. A custom shader that skips lighting must explicitly retain required fog, instancing, stereo and visibility behavior. Compare against an unshadowed real light before building a bespoke renderer feature.

Verify a reference camera path and displaced objects: contact, silhouette, diffuse spill, specular, source identity and low/high exposure. Measure the replacement's CPU submissions, GPU overdraw and resident memory on target; don't assign a universal speed ranking.

Sources: [Unity shadow/cookie guidance](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization), [research findings](../../research/lighting-shadow-performance/findings.md).
