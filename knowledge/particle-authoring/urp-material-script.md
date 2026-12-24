# URP particle material from code

Unity 6.7, URP 17.7. Open when: a script creates the material for a particle effect. Both snippets were compiled and rendered in 6000.7.1f1.

**A new URP particle material is opaque**: soft masks show up as solid squares until it is made transparent. The texture property is `_BaseMap`, the tint `_BaseColor`.

In the Editor, set the two choices and let URP's own helper derive blend states, keywords and queue:

```csharp
using UnityEditor;
using UnityEditor.Rendering.Universal.ShaderGUI;
using UnityEngine;

static Material CreateParticleMaterial(Texture2D mask, bool additive)
{
    var material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
    material.SetTexture("_BaseMap", mask);
    material.SetFloat("_Surface", 1f);               // 0 opaque (default), 1 transparent
    material.SetFloat("_Blend", additive ? 2f : 0f); // 0 alpha, 1 premultiply, 2 additive, 3 multiply
    BaseShaderGUI.SetMaterialKeywords(material, null, ParticleGUI.SetMaterialKeywords);
    return material;
}
```

Save it with `AssetDatabase.CreateAsset`, or the prefab loses it. At run time prefer such a saved material: a variant that only code enables is stripped from a Player build. If it must be built there, set by hand what the helper does:

| | Alpha | Additive |
| --- | --- | --- |
| `_SrcBlend`, `_DstBlend` | SrcAlpha 5, OneMinusSrcAlpha 10 | SrcAlpha 5, One 1 |
| `_SrcBlendAlpha`, `_DstBlendAlpha` | One 1, OneMinusSrcAlpha 10 | One 1, One 1 |

plus `_ZWrite` 0, `EnableKeyword("_SURFACE_TYPE_TRANSPARENT")`, `SetOverrideTag("RenderType", "Transparent")` and `renderQueue = 3000`.

## Brightness above 1 (for bloom)

Start Color and Color over Lifetime are clamped to 1 (measured: 4 rendered as 1), so glow must come from the material. The URP asset and the camera need HDR.

- **Glow in each particle's own color**: raise `_BaseColor`. It is converted from sRGB, so in a Linear project undo that first; a plain 4 rendered as 21.

```csharp
Color glow = (tint.linear * 4f).gamma; // renders as 4 times the tint
glow.a = 1f;
material.SetColor("_BaseColor", glow);
```

- **The same glow for all particles**: `_EmissionColor` with `EnableKeyword("_EMISSION")`. It is linear (4 adds 4) and ignores the particle's color; alpha still fades it.
- How much: enough to pass the bloom threshold, little enough that the core keeps its color. Suggested start with a threshold of 1: 2–4 for thin or single cards (cores, sparks, rings, a flash), but 1 for flames and fireballs. Their overlapping additive cards add up on their own; at 4 they rendered as a white area. Decide by [looking](render-check.md).

## Fading

- Alpha and additive fade with vertex alpha.
- **Premultiply does not** (measured): at alpha 0 the particle stays as a bright additive card. Fade its color to black together with alpha, or use alpha blending.

Extras: `_Cull` 0 shows both sides. Soft particles, flipbook blending and distortion each need their own toggle, keyword and pipeline setting; switch them on in the Inspector of the saved material. [Blend choice](materials.md), [masks](../particle-techniques/procedural-masks.md), [render check](render-check.md).

Sources: [URP Particles Unlit](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.7/manual/particles-unlit-shader.html); URP 17.7 source: `BaseShaderGUI`, `ParticleGUI`.
