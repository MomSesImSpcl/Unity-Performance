# SRA-01: Metals and brushed conductors

Follow [recipe conventions](conventions.md). Result: reflective conductors for props, vehicles, architecture or stylized collectibles. Metallic Lit target; opaque mesh with reflection environment, UV/tangent orientation and matching shadow/depth passes.

**Controls/assets:** `_BaseMap` color, `_MetalColor` Color, `_Roughness` Float [0,1], `_BrushNormal` Normal, `_BrushScale` Vector2 and optional linear metallic/roughness masks. Suggested start: metallic 1, perceptual roughness 0.3; values are artistic. Gold/copper use colored conductor reflectance; silver/platinum/chrome/aluminum are near-neutral but differ in roughness/finish. Do not prescribe one RGB as universal measured metal identity.

**Graph:** UV0 → Tiling And Offset → Sample BaseMap RGB × MetalColor → Base Color; constant/mask → Metallic; One Minus Roughness → Smoothness. Sample brush normal Type Normal → Normal Tangent Space. Use a linear roughness texture to vary highlight width. The [material channel contract](../shader-authoring/materials.md) depends on the selected target, not a generic mask name.

**HLSL:** sample the same maps, set surface albedo/metallic/smoothness/normal in the supported Lit lighting path; `smoothness=1-saturate(roughness)`. A directional micro-normal texture suggests brushing, but a true anisotropic lobe requires a supported anisotropic model/tangent input. URP ordinary Lit with scratches is an approximation, not physical brushed steel. HDRP anisotropy has its own tangent/model configuration.

**Variations:** stainless/brushed steel uses aligned detail and broad directional highlights; chrome smoother neutral reflection; titanium can have a film/coating; anodized aluminum uses a colored oxide over a conductor, not arbitrary fully metallic paint. Gold/silver foil may use view-dependent [card foil](card-foil.md). Coat, rust, carbon fiber and paint are [separate layers](coated-materials.md).

Runtime usually changes finish/tint/variant, not a moving noise phase. Low route: uniform conductor plus reflection probe; richer: authored roughness, anisotropy and wear. Verify a neutral environment, bright/dark reflected objects, grazing angle and rotated tangent orientation. Black metal often means no reflected environment; a plastic look can mean metallic=0, wrong mask channel or baked highlights in base color.

Sources: [Filament materials](https://google.github.io/filament/main/materials.html), [PBR theory](https://learnopengl.com/PBR/Theory). [Existing shader verification](../shaders/shader-verification.md).
