# Create a custom lighting model

Unity 6.7 / URP 17.7. Open for toon bands, wrapped light, stylized highlights or other deliberate light-response changes. Ordinary PBR should start with the target's Lit model; [material inputs](materials.md) remain meaningful there.

**Single-light reconstruction**: obtain normalized normal N and direction-to-light L in the same space. Lambert is `saturate(dot(N,L))`. A stylized band can be `smoothstep(mid-softness,mid+softness,dot(N,L))`; mix shadow/lit colors with it, then apply the intended light color, distance and shadow attenuation. Expose midpoint/softness and palette separately. This is an artistic lighting response, not automatically energy-conserving PBR.

**Graph route**: import the installed Custom Lighting sample (and needed Common dependencies). Choose a template or inspect its components. The 17.7 Toon template routes base/normal/metallic-smoothness/emission samples into **Lit Toon**, then its result into Base Color of an Unlit target. Additional-light iteration lives in HLSL-backed subgraphs; Graph has no general For-loop node.

For a minimal directional-only graph: Normal Vector (World), normalized and optionally normal-mapped → Dot Product with **Negate(Main Light Direction)** → band/ramp → Multiply base color and light color → Unlit Base Color. In inspected URP 17.7, the Graph node returns `-GetMainLight().direction`; handwritten HLSL using `Light.direction` does **not** add that negation. A constant light vector is useful for art direction but does not track the scene light.

**HLSL route**: use version-matched Lighting.hlsl helpers and the appropriate main-light shadow coordinates. For additional lights, follow the current URP light-loop/cluster path and required keywords. Include cookies, rendering layers, baked GI/shadowmask and fog only through their real target contracts; adding direct light alone does not recreate the full URP Lit implementation.

Graph custom lighting targets Forward/Forward+. Deferred lighting is evaluated later, so writing an Unlit output or changing one object's fragment equation does not replace the deferred light loop. Test both 3D rendering paths when claimed; Sprite Custom Lit has a separate 2D light-buffer contract.

Provide a preview fallback under SHADERGRAPH_PREVIEW without masking runtime errors. Compare unshadowed, shadowed, colored, additional and absent lights. Check the sign using a sphere and a known light direction. [Pass consistency](passes.md), [existing feature/keyword contract](../shaders/unity-shader-compatibility.md).

Sources: [17.7 Custom Lighting](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Custom-Lighting-Introduction.html), [Cyanilux 6000.1+ source study](https://github.com/Cyanilux/URP_ShaderGraphCustomLighting), [NiloCat artistic model](https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample).
