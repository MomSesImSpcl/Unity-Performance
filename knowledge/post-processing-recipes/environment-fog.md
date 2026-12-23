# PPA-14: Distance, height and gradient atmosphere

Follow [conventions](conventions.md). Goal: depth/scale/mood while preserving readable silhouettes. Use supported scene fog/volumetric systems when they meet the goal; a fullscreen depth tint is an approximation, not volumetric light transport.

**Inputs/controls:** camera source/depth/matrices, `_Density` >=0 inverse meters, `_FogColor`/`_FogRamp`, `_ReferenceHeight` meters, `_HeightFalloff` inverse meters, `_Strength` [0,1]. Artistic start: density 0.01 inverse meters for a suitably scaled outdoor scene; scene range determines useful values.

**Graph:** reconstruct world/view position → chosen ray distance L or eye-distance by declared convention → `T=exp(-density*L)` → Lerp fog color/source by T. HLSL same bounded extinction/transmittance formula. Gradient fog maps distance/height to an authored ramp; numeric masks and color ramps have different import encoding. [Depth/world](../post-processing-authoring/depth-world.md).

**Height integration:** for density rho(y)=rho0*exp(-k*(y-reference)), integrate along the camera ray segment. With endpoint height difference dy, optical depth is `rho(y0)*L*(1-exp(-k*dy))/(k*dy)`; use its limit `rho(y0)*L` near k*dy=0 and keep exponent/range finite. A midpoint density sample is a simpler labeled approximation. T=exp(-opticalDepth). Separate atmospheric scattering color/light from pure absorption.

Sky/background, transparent objects and camera-relative positions require explicit policy. Depth-only fog can miss glass/sprites or fog an entire sky incorrectly. Genuine fog volumes, light shafts and shadowed scattering need volumetric scene data, lights and occlusion; prefer the matching supported pipeline system/feature rather than claiming a radial blur is physical atmosphere.

Variations: atmospheric perspective lowers distant contrast/shifts palette; toxic/dust/sand/smoke can use a designed tint/height mask plus particles/volume density; screen-space clouds are a camera layer and not a complete traversable cloud volume. Weather transitions blend numeric density/colors with local/global Volume ownership.

Low: depth/gradient fog; richer: integrated height profile, world volumes and supported volumetric lighting. Runtime keeps units/world origin stable and camera membership correct. Verify known distances, horizontal/vertical rays, ortho/perspective, near/far changes, sky/transparent policy and smooth region boundaries. [Existing fog/screen-space authority](../post-processing/screen-space-effects.md).

Sources: [Unity Gradient Fog study](https://github.com/Unity-Technologies/UniversalRenderingExamples/wiki/Gradient-Fog) (legacy host), [depth/correctness](../shaders/shader-correctness.md).
