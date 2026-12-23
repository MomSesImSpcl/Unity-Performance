# PPA-17: AO, reflections, contact shadows and light shafts

Follow [conventions](conventions.md). These effects enhance scene lighting cues using incomplete screen data. Use supported renderer features/Volume settings first; don't promise offscreen/hidden geometry reconstruction from one depth image. [Existing algorithms/limits](../post-processing/screen-space-effects.md).

**AO:** choose the required URP renderer feature and matching Volume controls (17.7 GTAO/SSAO), then tune visible contact scale/intensity against world units. AO darkens indirect/contact impression; avoid baking the same darkening into albedo/AO repeatedly or using huge radius to hide lighting faults. Inspect thin geometry, sky and depth/normal inputs. [Existing setup](../authoring/post-processing-grading.md).

**SSR:** supported URP/HDRP configuration depends on renderer/path/input availability. It traces/reprojects current screen information; roughness/step/refinement/edge fade/history change its look. Offscreen rays/disocclusion need a reflection-probe/cubemap/planar/ray-traced fallback as appropriate. Transparent surfaces and identical depth boundaries are separate integration concerns. [URP AO/SSR authority](../rendering-engine/urp-ao-ssr.md).

**Refraction:** offset current/opaque scene UV by oriented normal/vector and a mask; choose source event, thickness and foreground rejection. Colored absorption is `exp(-coefficient*distance)` in matching units. A screen offset is not a complete volume refraction/dispersion model. [Underwater](environment-underwater.md), [material refraction](../authoring/shaders-water-refraction.md).

**Contact shadows:** short screen-space ray visibility can reinforce small contacts, but cannot replace complete shadow maps or find absent occluders. Use the supported pipeline feature where available; keep distance/normal bias meaningful. **Sun/god rays:** low route extracts a light/occlusion mask and radially filters it toward a projected light center. This gives screen shafts; genuine volumetric light integrates density, phase/light and occlusion in a world volume.

Graph/HLSL construction uses [mask/depth inputs](../post-processing-authoring/masks-inputs.md), [world reconstruction](../post-processing-authoring/depth-world.md) and declared multipass/history resources. Do not copy a tutorial's entire old renderer host. Controls/starting scales come from the scene's contact sizes/visibility and must be labeled artistic, not universal.

Low: probes/baked AO/scene fog/artist shaft meshes; richer: supported screen algorithms with fallback/temporal rejection or actual volumetric/ray-traced systems. Verify camera pan/cut, missing offscreen data, screen edges, thin/transparent geometry and changed projection. [Existing diagnosis](../post-processing/postfx-diagnosis.md).

Sources: [LearnOpenGL SSAO](https://learnopengl.com/Advanced-Lighting/SSAO), [existing renderer knowledge](../rendering-engine/urp-ao-ssr.md).
