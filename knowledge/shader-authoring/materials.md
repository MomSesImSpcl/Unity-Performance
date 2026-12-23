# Material inputs, and setting up a URP Lit material from code

Unity 6.7 / URP 17.7. Open for a realistic surface with URP/Lit or a Lit graph, or when a material made by script looks wrong. First ask whether URP/Lit with good textures is enough: then no shader is needed.

| Input | What to give it |
| --- | --- |
| Base Color | color without light or shadow. Dielectrics: no pure black or white. Metals: the color of the reflection |
| Metallic | 0 or 1. Values between only at a border, such as paint worn off metal |
| Smoothness | decides most of the look. Vary it with a mask by 0.1 to 0.3; one constant value looks like plastic. `smoothness = 1 - roughness` |
| Normal | fine relief; strength 0.3 to 1. Texture Type **Normal map** |
| Occlusion | only dark cracks, no baked shadow |
| Emission | HDR color. It lights neither the room nor the neighbor; the halo comes from Bloom |
| Specular | dielectrics about 0.04. From the refraction index: `F0 = ((ior - 1) / (ior + 1))^2`, glass 1.5 gives 0.04, diamond 2.42 gives 0.17 |

A shiny or metallic surface shows its surroundings. Without a Reflection Probe or skybox it is gray or black, whatever the shader does.

**Texture import**: sRGB on for Base Color and Emission; off for metallic, smoothness, occlusion, height and masks. A mask read as sRGB turns 0.5 into 0.21.

**Packing**: URP/Lit reads metallic from R and smoothness from A of `_MetallicGlossMap` (or smoothness from the Base Map alpha), occlusion from G of `_OcclusionMap`. One texture with metallic R, occlusion G, smoothness A fits both slots. HDRP's Mask Map adds a detail mask in B.

**URP/Lit from an Editor script.** Setting a texture or `_Surface` alone changes nothing visible: keywords, blend state and queue must follow. One call does that:

```csharp
var material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
material.SetFloat("_Surface", 1);                       // 0 opaque, 1 transparent
material.SetFloat("_Blend", 0);                         // 0 alpha, 1 premultiply, 2 additive, 3 multiply
material.SetTexture("_BumpMap", normalMap);
material.SetColor("_EmissionColor", new Color(2f, 1f, 0.2f));
material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission; // needed for _EMISSION
UnityEditor.BaseShaderGUI.SetMaterialKeywords(material,
    UnityEditor.Rendering.Universal.ShaderGUI.LitGUI.SetMaterialKeywords);
```

Other names: `_BaseMap`, `_BaseColor`, `_Metallic`, `_Smoothness`, `_MetallicGlossMap`, `_BumpScale`, `_OcclusionMap`, `_OcclusionStrength`, `_ParallaxMap`, `_Parallax`, `_EmissionMap`, `_AlphaClip`, `_Cutoff`, `_Cull` (0 both sides, 2 front), `_WorkflowMode` (1 metallic).

**In a Player** that call does not exist. Prepare one material asset per kind (opaque, cutout, transparent) in the Editor, copy it with `new Material(asset)` and change only colors, numbers and textures. This also keeps the needed variants in the build.

**What goes wrong**
- Normal map without effect: `_NORMALMAP` not enabled, or the texture is not imported as Normal map.
- Emission without effect: the flags above are missing.
- Everything looks like plastic: constant smoothness, no reflection probe.

[Normals](../shader-techniques/normals.md), [layer masks](../shader-techniques/masks.md), [own lighting](custom-lighting.md), recipes for [metals](../shader-recipes/metals.md) and [coated materials](../shader-recipes/coated-materials.md).

Sources: URP `Lit.shader`, `LitInput.hlsl`, `BaseShaderGUI.cs`, `LitGUI.cs`; [Filament materials](https://google.github.io/filament/main/materials.html).
