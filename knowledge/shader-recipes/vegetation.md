# SRA-14: Grass, leaves, trees and interaction

Follow [conventions](conventions.md). Lit/cutout mesh target; two-sided foliage normals, root anchors, alpha texture, wind scale and shared silhouette passes. Trees need separate trunk/branch/leaf masks; grass needs anchored roots. This transfers from realistic worlds to simplified puzzle/strategy art.

**Properties:** `_WindDirection` normalized world vector, `_WindAmplitude` meters, `_WindFrequency` world inverse length, `_Phase`, `_RootMask` vertex-color channel and optional interaction texture/center/radius. Suggested 0.1 m tip offset/3 s period suits only a roughly meter-sized plant. Stable per-instance seed varies phase.

**Graph:** Position World XZ → Dot(wave vector) + phase → Sine → multiply amplitude and root weight → world direction → add to world position → Transform World→Object → Vertex Position. Add a smaller higher-frequency leaf flutter, separately masked. Normal output must follow the chosen deformation; a moving silhouette with static normals looks rigid. [Vertex deformation](../shader-techniques/vertex-deformation.md).

**HLSL:** the same shared displacement function in color, shadow, depth and motion passes; evaluate previous motion with previous phase/matrices. Sample [interaction field](../shader-techniques/interaction-fields.md) or an actor radial influence, then add a root-weighted bend. Expand CPU bounds. Material shading samples base/normal/coverage, clips consistently and uses supported foliage/backlighting or a labeled wrapped-light approximation.

**Variations:** grass broad bend plus tip flutter; leaves pivot around attachment; trees use hierarchical branch weights; wind gust field changes amplitude coherently; interactive grass bends away from actor/stamps. GPU vertex animation does not update colliders, navigation or harvest state. Billboards need explicit camera-facing basis and multi-camera policy.

Low route: anchored sinusoid and ordinary Lit; richer: hierarchical pivot data, correct analytic normals, interactions and target-supported transmission. Avoid making a geometry-shader fur/grass source a general platform recommendation. SpeedTree/VAT assets have their own encoding and shaders.

Verify roots stay fixed, wind direction under object rotation, non-uniform/negative scales, bounds at maximum gust, contact footprints, shadows and temporal motion. Whole plants sliding suggests missing anchor weights; disappearing tips suggest bounds; inverted backlighting suggests normal orientation. [Existing stage constraints](../shaders/shader-stages-interpolators.md).

Sources: [Cyanilux soft foliage](https://www.cyanilux.com/tutorials/soft-foliage-shader-breakdown/), [Unity production samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready.html).
