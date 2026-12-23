# SRA-04: Cloth, leather and directional fabric

Follow [conventions](conventions.md). Lit opaque/cutout mesh; stable UV/tangent direction, weave/normal/roughness maps. Curtains, characters, upholstery and illustrated fabric share the construction but differ in scale/style.

**Properties:** `_BaseMap`, `_WeaveNormal`, `_Roughness` [0,1], `_WeaveScale` Vector2, optional `_SheenColor` and `_Anisotropy` supported by the selected target. Artistic starts: roughness 0.65, normal strength 0.3; adjust to asset units. Numeric weave masks are linear; normal maps are imported/decoded as normals.

**Graph:** UV0 × weave scale → sample weave normal → appropriate normal blend with macro folds → Normal Tangent Space. Base map/color → Base Color; Metallic 0; One Minus roughness → Smoothness. Leather uses irregular grain/micro-creases, polished wear and roughness contrast; its stitch/holes may need geometry or alpha clip.

**HLSL:** equivalent Lit surface setup with reoriented detail normals. For a stylized sheen use `pow(1-saturate(dot(N,V)),p)*sheenColor*mask` as a deliberately artistic layer; feeding it to emission bypasses lighting. A physical velvet/fabric lobe needs a supported cloth/Charlie-type material response, not an ordinary Fresnel effect renamed cloth. HDRP fabric/silk options require their specific target/settings.

**Variations:** denim uses diagonal weave and dyed/underdyed color variation; silk needs directional highlights aligned with fibers; velvet uses broad grazing sheen; leather needs grain and wear, usually no woven checker. Do not mark silk/leather metallic just to brighten highlights. For stylized games simplify weave into hand-painted bands while retaining fold readability.

Wind/deformation is [shared vertex work](../shader-techniques/vertex-deformation.md): anchor cloth seams, recalculate normals and expand bounds. A shader-only cloth flutter is not cloth collision. Low route: authored base/normal/roughness; richer: target-supported directional/sheen lobes and resolved weave detail.

Check close and distant weave, tangent rotation, grazing camera, front/back faces and moving folds. Moire often means weave exceeds pixel resolution; sheen fixed to the camera may be an intentional matcap or a space bug. Match alpha clipping in shadow/depth passes for lace/frayed edges.

Sources: [Filament cloth](https://google.github.io/filament/main/materials.html), [Unity production Lit samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Production-Ready-Lit.html). [Sampling](../shaders/texture-sampling.md).
