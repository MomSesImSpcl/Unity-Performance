# PPA-15: Underwater absorption, distortion and caustics

Follow [conventions](conventions.md). Goal: a coherent submerged view, distinct from water-surface shading. Inputs: scene color/depth, camera/water volume/surface state, numeric absorption and optional noise/caustic maps. UI inclusion is deliberate.

**Controls:** `_Absorption` nonnegative Vector3 inverse meters, `_ScatterColor`, `_DistortionPixels`, `_CausticScale` world meters/repeat, `_CausticStrength`, membership blend [0,1]. Artistic start: 1–2 pixel distortion; absorption comes from desired visibility and scene units, not an arbitrary blue alpha.

**Graph:** depth/world reconstruction → camera-ray segment length **inside water** → `exp(-Absorption*waterDistance)` T; combine attenuated scene and chosen scattering tint. Sample source at masked, bounded normal/noise UV offset for distortion. HLSL equivalent follows [depth](../post-processing-authoring/depth-world.md) and [distortion](../post-processing-authoring/distortion.md). A uniform blue screen is the low route, not a physical water model.

**Partial submersion:** compute ray/surface/volume intersections with a valid horizon/sky policy. Camera-height boolean alone fails when near plane straddles the surface or the scene point exits water. Orthographic rays have varying origins. Transparent content missing from depth needs a separate integration strategy.

**Caustics:** reconstructed/actual receiver world plane → two flowing caustic samples → designed combination → mask by water footprint, depth, normal/light-facing and visibility as required. An added projected emission pattern is an artistic cue; physically focused light and shadows require a richer scene/light solution. Surface foam/ripples/reflection belong to water material/geometry, not a global grade.

Combine a restrained local grade/contrast shift with absorption and optional particles/bubbles; keep scene readability and UI text. Low: membership grade plus mild distortion; richer: volume-ray attenuation, coherent surface crossing and receiver-aware caustics or supported water system. Runtime owns membership smoothing, water bounds and per-camera data.

Verify entering/leaving water, partial screen, above-water objects, sky, transparent glass/sprites, scene depth, camera tilt and reset. Blue objects above water suggest an incorrect segment length. Swimming caustics suggest screen/object projection where world anchoring was intended. [Existing screen-space limits](../post-processing/screen-space-effects.md), [water material overview](../authoring/shaders-water-refraction.md).

Sources: [depth/fog construction](environment-fog.md), [Catlike HDR/scene processing](https://catlikecoding.com/unity/tutorials/custom-srp/hdr/), installed Production Ready Underwater sample (scoped study).
