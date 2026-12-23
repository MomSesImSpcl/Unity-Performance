# SRA-03: Plastic, rubber, ceramic and wax

Follow [conventions](conventions.md). Opaque Lit target, metallic 0; dielectric reflection needs an environment/light. Suitable for stylized toys, machinery, interiors and natural objects.

**Inputs:** `_BaseMap`/`_BaseColor`, `_Roughness` Float [0,1], `_NormalMap`, optional `_Thickness` linear R and `_SubsurfaceColor`. Suggested artistic roughness: polished plastic/porcelain 0.15–0.35, rubber 0.6–0.9. These overlap in real materials and are not identity tests. Texture scale, imperfections and geometry provide additional cues.

**Graph:** Sample BaseMap × BaseColor → Base Color; constant 0 → Metallic; One Minus Roughness/map → Smoothness; decoded NormalMap → Normal Tangent Space. A ceramic glaze may use supported clear-coat inputs. For wax/translucent polymer choose a supported subsurface/transmission material mode; supply thickness/profile data as that target requires.

**HLSL:** set Lit surface metallic=0 and smoothness=1-roughness; retain the pipeline's dielectric specular model. If using a specular workflow, derive/select reflectance explicitly rather than enabling both workflows. `F0=((ior-1)/(ior+1))²` is the derived normal reflectance for an air/dielectric boundary, not a universal artist roughness value.

**Variations:** plastic combines color, smoothness and molded microdetail; rubber broad highlights and subtle surface relief; ceramic/porcelain separates glaze from body; wax soft transmission and warm thickness variation. A wrapped-light term multiplied by thickness can approximate wax backlighting, but is not physical subsurface diffusion. [Lighting models](../shader-techniques/lighting-models.md).

Low route: uniform color/roughness; richer: glaze/coat, material-specific normals and supported subsurface. Runtime animates wetness/tint or material state through [owned properties](../shader-authoring/runtime-control.md). Avoid a screen-space color copy for an ordinary opaque plastic merely to make it shiny.

Verify front/back lighting, a neutral white light, roughness extremes and reflected surroundings. Black diffuse/albedo textures can still show dielectric highlights. Chalky polished plastic can indicate absent reflections or reversed smoothness. Overbright wax may be unbounded fake backlight/emission. Check the physical target before compensating with arbitrary color multipliers.

Sources: [PBR theory](https://learnopengl.com/PBR/Theory), [Filament materials](https://google.github.io/filament/main/materials.html). [Existing material/correctness context](../shaders/shader-correctness.md).
