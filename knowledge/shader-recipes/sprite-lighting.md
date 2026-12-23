# Sprites in 2D light: normals, masks, emission, light bands

These targets belong to the URP **2D Renderer** and Light 2D. Main Light Direction and 3D lights do not reach them.

| Look | Shader Graph target | Blocks beside Base Color and Alpha |
| --- | --- | --- |
| No light | Sprite Unlit | none |
| Normal 2D light | Sprite Lit | Sprite Mask, Normal (Tangent Space) |
| Bands, rim, emission | Sprite Custom Lit | the same; you add the light yourself |

No sprite target has an **Emission** block. The target multiplies the result by the SpriteRenderer color itself, do not tint again: [sprite color](sprite-color.md).

**Sprite Lit**: `_MainTex` → Base Color and Alpha; `_NormalMap` → Sample Texture 2D (Type Normal) → Normal Strength 1 → Normal; `_MaskTex` RGBA → Sprite Mask. Assign both maps in the Sprite Editor > Secondary Textures under exactly these names. Turn on Normal Maps on the Light 2D, else the normal changes nothing. A flat normal is RGB (127, 127, 255).

**Two masks with similar names**
- **Sprite Mask block** (`_MaskTex`): which areas a light reaches. Each channel serves the Light Blend Style that reads it (Mask Texture Channel in the 2D Renderer asset).
- **Sprite Mask component**: which pixels are visible. Set Mask Interaction on the SpriteRenderer; it uses the stencil buffer, needs nothing in the graph and has a hard edge (Alpha Cutoff). For a soft edge multiply Alpha by your own mask texture.

**Sprite Custom Lit: light, bands, emission.** One Sample Light Texture node per blend style (Input > 2D; default styles: 0 Multiply, 1 Additive, 2 Multiply with Mask, 3 Additive with Mask).
```hlsl
float3 lit = art * light0.rgb + light1.rgb;                  // what Sprite Lit does for styles 0 and 1
float  l   = max(light0.r, max(light0.g, light0.b));
float  b   = floor(saturate(l) * 3 + 0.5) / 3;               // three steps
float3 toon = art * light0.rgb / max(l, 0.001) * lerp(0.2, 1.1, b);
baseColor = toon + emissionMask * _EmissionColor.rgb;        // HDR 1.5 to 3, stays bright in the dark
```
The nodes return white in the graph preview; judge it in the Game view.

**Emission routes**
1. Sprite Custom Lit as above: one draw.
2. Child SpriteRenderer with a Sprite Unlit graph, Blending Mode **Additive**, showing only the glowing parts, one higher Order in Layer.
3. A glow that lights neighbors needs a Light 2D (Sprite or Spot type) in the same color, intensity 0.5 to 1. Emission alone lights nothing.

Emission in Base Color of **Sprite Lit** goes black at night, because the lights multiply it. Bloom needs HDR on the URP asset, Post Processing on the camera and a Bloom override.

**Rim light by the lights**: a mask map with white edges and a second blend style: [2D lights](../2d/2d-animation-lights.md).

**Fault table**
| Symptom | Cause |
| --- | --- |
| All sprites black | no Light 2D reaches the Sorting Layer: add a Global light |
| Light comes from the wrong side | normal map green channel inverted, or the art already has painted light |
| Normals shifted | secondary texture has another rect or atlas packing than the sprite |

Looks through or below a sprite (water, glass, heat): [sprite surface](sprite-surface.md). Hand-written: [sprite host](../shader-authoring/sprites-atlases.md).

Sources: Unity 6.7 Manual, Sprite Custom Lit and Sprite Lit shader graph reference, 2D Renderer asset; `LightTextureNode.cs`, `CombinedShapeLightShared.hlsl` in URP 17.7.
