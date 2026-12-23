# SRA-16: Toon, cel and anime lighting

Follow [conventions](conventions.md). Forward/Forward+ supported custom-lighting target/sample; normals, shadow/light inputs and optional ramp/mask textures. Suitable for anime, cartoon, tactical minis or restrained stylization. An Unlit NdotL preview alone is not integrated lighting.

**Controls:** `_LitColor`/`_ShadowColor`, `_Threshold` [0,1], `_Feather` >0, `_SpecularWidth`, `_RimPower` >0 and `_Ramp` color texture. Suggested threshold 0.5/feather 0.02 are artistic starts. State whether ramps are colored or scalar and how shadow attenuation enters.

**Graph:** Normal World and negated URP 17.7 Main Light Direction → Dot → Saturate → Smoothstep(Threshold-Feather,Threshold+Feather) → Lerp ShadowColor/LitColor; multiply appropriate light/base color. Sample model inputs from supported custom-lighting workflow; apply shadow/attenuation by the chosen equation. Add specular band from guarded half-vector NdotH and a masked Fresnel rim. [Direction/sign contract](../shader-authoring/custom-lighting.md).

**HLSL:** `band=smoothstep(lo,hi,saturate(dot(N,light.direction)))`; combine per-light contribution, distance/shadow attenuation and defined indirect fill. Use versioned Forward/Forward+ loops/keywords, not a fixed extra-light count. Sample GI/fog and shadow coordinates if required. A face-specific shadow map may use head-local light direction and mirrored masks; document the face basis and mirrored side.

**Variations:** cel hard bands, soft cartoon broad bands, anime face masks/painted highlights, low-poly faceted normals, hand-painted diffuse with limited extra lighting, stylized highlights controlled by masks. Quantizing the final scene color also quantizes textures/UI; material lighting bands preserve more control. Outlines are [a separate choice](outlines-selection.md).

Low route: one directional band plus bounded fill; richer: authored ramps, face/hair-specific masks, additional lights and consistent shadows. Runtime animates only intended states (damage, rim, highlight), not random thresholds. Keep shader shadow silhouette/alpha consistent.

Verify the single main light first, then additional lights, shadows, Forward+, rotation and face normal maps. Shadow direction reversed suggests double negation between Graph and HLSL. Gray/washed bands often come from tone mapping, ramp import or adding ambient twice. [Existing correctness](../shaders/shader-correctness.md).

Sources: [Unity custom lighting](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/custom-lighting/introduction), [NiloCat study](https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample).
