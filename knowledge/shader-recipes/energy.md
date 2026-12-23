# SRA-21: Shields, force fields and enchantment

Follow [conventions](conventions.md). Transparent/additive Unlit or Lit mesh; source coverage, two-sided normal policy, depth fade, sorting and optional scene-color/depth inputs. Suitable for sci-fi shields, fantasy buffs, glowing weapons or stylized interactables.

**Properties:** `_EnergyColor` HDR, `_RimPower` >0, `_PatternScale`, `_Phase`, `_ImpactCenter` local Vector3, `_ImpactRadius`/`_ImpactWidth` >0 local units, `_ImpactAge` seconds and `_Strength` >=0. Artistic start: rim power 3, impact lifetime 0.5 s; scale for actual mesh.

**Graph:** Normal/View same space → Fresnel Effect → rim; world/object mapped hex/grid/noise → pattern; local Position distance to impact center minus radius → Absolute → smooth ring; sum masked rim/pattern/impact × HDR color → Emission/unlit color. Original coverage × opacity/envelope → Alpha. Optional depth interval → contact band. [Patterns](../shader-techniques/patterns.md), [impact fields](../shader-techniques/interaction-fields.md).

**HLSL:** `impact=(1-smoothstep(0,width,abs(length(p-hit)-radius)))*ageEnvelope`; combine with `pow(1-saturate(dot(N,V)),power)` and patterned field. A Euclidean local distance on a sphere is not geodesic distance; use angular/UV propagation when required. For multiple hits use bounded buffers/texture stamps with explicit ownership/layout. Scene distortion follows [refraction](../shader-techniques/reflection-refraction.md).

**Variations:** force field broad rim + hex grid; shield impacts localized waves/cracks; enchantment flows along weapon UVs and masks the edge; healing uses upward gradient/pulse; energy orb adds internal scrolling layers; legendary item combines gold reflection with a restrained emissive accent. [Glowing trails/slashes](particle-trails.md) need geometry/particle support. Emission does not itself illuminate nearby objects or guarantee bloom.

Runtime sends hit positions transformed into the host basis, age/radius and amplitude, then expires them; a moving shield should carry old impacts with it. Low route: rim/pattern; richer: bounded multi-hit field, distortion and supporting particles. Keep glow away from UI/gameplay readability regions.

Verify front/back views, moving/scaled host, impact reset/overlap, depth intersections, bright/dark backgrounds and shader alpha. Fixed-world impacts on a moving shield suggest missing local conversion. Visible sphere rectangles suggest coverage/blend errors. [Existing GPU ladder](../shaders/gpu-optimization-ladder.md).

Sources: [Fresnel node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Fresnel-Effect-Node.html), [Unity VFX study](https://danielilett.com/2022-03-05-tut5-23-botw-bomb/).
