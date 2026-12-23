# Recipe contract and evidence labels

Unity 6.7 / Shader Graph 17.7. IDs `SRA-*` are stable family identifiers. Recipes describe reconstructible starting designs across genres/styles, not production presets. Follow the family plus its linked technique; do not load this entire library for one effect.

**Shared baseline:** select the project's actual URP/HDRP Lit or Unlit Graph target. Unless a family overrides it: object mesh with UV0, normals/tangents for normal mapping; fragment surface math; float coordinates, target-appropriate color precision; opaque, backface culling, depth write/test and target-generated passes. Built-In uses its own shader/includes; it is not supported by an SRP HLSL wrapper merely because the math transfers. No geometry/tessellation requirement is implied. [Pipeline/API limits](../shader-authoring/pipelines.md).

**Graph/HLSL:** arrows are connections into named operations/ports, ending at Master Stack blocks. Exposed `_Names` are reference names, with type/range stated. Scalar math can use equivalent nodes or a named Custom Function with explicit inputs/outputs. Handwritten unlit starts from the [complete URP template](../shader-authoring/unlit-template.md); add properties to Properties and UnityPerMaterial, textures/samplers outside it and needed attributes/varyings. Lit recipes feed a supported physical/custom lighting path rather than returning raw albedo as if it were lit. [URP HLSL](../shader-authoring/urp-hlsl.md).

**Passes:** keep deformation, alpha and normal conventions identical in color/depth/shadow/motion paths as applicable. Transparent recipes declare [blending](../shader-techniques/transparency.md); alpha clip needs matching silhouette passes. UI, sprites, particles, decals, fullscreen and compute have distinct targets and vertex/resource contracts. [Pass checklist](../shader-authoring/passes.md).

**Assets/integration:** color art/ramp uses intended sRGB import; numeric masks/heights/flow are linear; actual normal maps use Normal Map import. State channel packing. Runtime caches property IDs and animates owned material/per-object data through the [correct lifecycle](../shader-authoring/runtime-control.md); Editor generation follows [Undo/asset rules](../shader-authoring/editor-assets.md).

**Values:** numeric starts in recipes are **suggested artistic values**, not measured defaults, physical constants or copied sample settings unless explicitly labeled. Scales, domains and ranges must fit the asset. Formulas marked approximations must not be marketed as physical transport. Research [evidence](../../research/shader-authoring/validation.md) separates structure, compile, output and visual checks.

Each family includes a simpler/richer route and failure checks. Use [existing GPU ladder](../shaders/gpu-optimization-ladder.md), [sampling](../shaders/texture-sampling.md) and [verification](../shader-authoring/validation.md) for target decisions; these recipes add no competing performance rules.
