# Lighting models as deliberate artistic choices

Unity 6.7. Normalize N, L (surface toward light) and V (surface toward camera) in one space. URP HLSL `Light.direction` is L; URP 17.7 Graph Main Light Direction has the opposite convention. [Custom lighting](../shader-authoring/custom-lighting.md) owns light loops, shadows and pipeline contracts.

| Model | Core expression / use |
| --- | --- |
| Lambert | `max(dot(N,L),0)`; diffuse factor, with /pi for a radiometric BRDF |
| Half-Lambert | `saturate(dot(N,L)*0.5+0.5)`; artistic fill across the terminator |
| Wrapped | `saturate((dot(N,L)+wrap)/(1+wrap))`, wrap>=0; foliage/wax approximation |
| Blinn-Phong | `pow(saturate(dot(N,normalize(L+V))),exponent)`; guard degenerate L+V |
| Phong | `pow(saturate(dot(reflect(-L,N),V)),exponent)` |
| Toon | Sample a ramp or smooth band thresholds from NdotL; decide where shadow attenuation enters |
| GGX/PBR | Use the pipeline's supported Lit/physical material implementation for distribution, masking, Fresnel and energy handling |
| Backlight / fake SSS | Thickness mask × view/light facing lobe with bounded strength; an artistic approximation, not volumetric transport |

**Graph toon:** Normal Vector World and **negated** Main Light Direction → Dot Product → Saturate → Smoothstep(threshold-feather,threshold+feather) or ramp lookup → Lerp shadow/lit colors. Use the supported custom-lighting target/sample to obtain light color, shadow and attenuation. An Unlit graph with only this expression does not automatically receive lights/shadows or additional lights.

**HLSL toon:** obtain main Light with appropriate shadow coordinates/keywords; `band=smoothstep(lo,hi,saturate(dot(N,light.direction)))`; combine band, distance/shadow attenuation and artist colors according to a documented model. Main-only formulas omit additional lights, cookies, GI, fog and light layers unless explicitly integrated. Forward and Forward+ loops differ. Do not port a Built-In loop verbatim.

For PBR base color/metal/smoothness feed target material blocks; GGX's internal roughness alpha is not the same input as Unity smoothness. Anisotropy, coat, hair and subsurface modes are pipeline-specific. [Materials](../shader-authoring/materials.md), [metal recipes](../shader-recipes/metals.md).

Expose threshold, feather, shadow tint, specular width and indirect floor separately. A fixed ambient minimum may be desired in illustration but prevents physically black shadowing. Verify one white directional light first, then shadow reception, additional lights, probes, fog and the intended Forward/Forward+ renderer. [Existing lighting verification](../shaders/shader-correctness.md).

Sources: [Unity custom lighting](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/custom-lighting/introduction), [NiloCat study](https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample).
