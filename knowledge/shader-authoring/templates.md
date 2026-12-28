# Ready files to copy: which one, and what to change

Unity 6.7 / URP 17.7. The files lie in the folder `templates/shaders/` of **this plugin**, not in the user's project: `../../templates/shaders/` seen from this topic. Copy the needed file into `Assets/`, rename file and shader (`Shader "Templates/…"`), replace the marked effect function, keep the passes and the rest.

| Task | File | Replace | A script or the material must set |
| --- | --- | --- | --- |
| Own colors, glow; opaque or transparent | [UrpUnlit.shader](../../templates/shaders/UrpUnlit.shader) | `EffectColor(uv, positionWS, N, V)` | Transparent: Surface, Write depth off, queue 3000 |
| 3D object with light; dissolve, waves, cutout | [UrpLit.shader](../../templates/shaders/UrpLit.shader) + noise | `EffectVertex`, `EffectClip`, lines marked EFFECT | `_Dissolve` 0 to 1; maps as in URP/Lit |
| Toon with rim and outline | [UrpToon.shader](../../templates/shaders/UrpToon.shader) | `SurfaceColor`, `Tone` | `_ShadeColor`, `_OutlineWidth` pixels; Depth Priming off |
| Sprite: flash, outline, dissolve | [UrpSprite.shader](../../templates/shaders/UrpSprite.shader) + noise | `EffectColor(uv, local, tint)` | `_FlashAmount`, `_Dissolve`; Mesh Type Full Rect |
| Particle: smoke to glow, soft fade | [UrpParticle.shader](../../templates/shaders/UrpParticle.shader) | `EffectColor(input)` | `_Additive` 0 smoke, 1 glow; `_SoftDistance` needs the [scene depth](../shader-techniques/depth.md) |
| uGUI Image: button, bar, panel | [UguiEffect.shader](../../templates/shaders/UguiEffect.shader) + noise + `UiEffectSize.cs` | `EffectColor(local, image)` | `_Fill` 0 to 1, `_Radius`, `_BorderWidth` in UI units |
| 2D character or tree as a card in a 3D scene | [UprightSprite.shader](../../templates/shaders/UprightSprite.shader) + [UprightSprite.cs](../../templates/UprightSprite.cs) | `SpriteColor(uv)`, `CardRightWS()` | quad with the pivot at the feet |
| Plants in a side view | [PlantStrip.shader](../../templates/shaders/PlantStrip.shader) + [PlantField.cs](../../templates/PlantField.cs), [PlantStrip.cs](../../templates/PlantStrip.cs) | `Frag`, wind in `Vert` | draws without light in both renderers |
| Whole screen | [UrpFullscreen.shader](../../templates/shaders/UrpFullscreen.shader) | `EffectColor(uv)`, read with `SampleSource(uv)` | Full Screen Pass Renderer Feature, Fetch Color Buffer on |

**Helpers**

| File | Use |
| --- | --- |
| [ShaderNoise.hlsl](../../templates/shaders/ShaderNoise.hlsl) | copy next to the shader. `ValueNoise`, `GradientNoise`, `Voronoi`, `Fbm`, `SdCircle`, `SdRoundedBox`, `SdSegment`, `SdStar`, `SdSmoothUnion`, `SdfFill`. `Fbm` stays near 0.5; spread it: `saturate(Fbm(p, 4, 0.5) * 1.8 - 0.4)` |
| [UiEffectSize.cs](../../templates/shaders/UiEffectSize.cs) | on the Image; writes `_RectSize`, `_SpriteRect`. Animate with `SetFloat(id, value)`, never through the material asset |
| [SpriteUvRect.cs](../../templates/shaders/SpriteUvRect.cs) | on the SpriteRenderer when the sprite comes from a sheet or atlas; writes `_SpriteRect` |
| [CardTilt.cs](../../templates/shaders/CardTilt.cs) | on a card. Call `SetPointer(Vector2)` with -1 to 1, zero when the pointer leaves. Writes `_Tilt`, the view slope (0.21 at 12 degrees), called `s` in [card foil](../shader-recipes/card-foil.md) |
| [ShaderPreview.cs](../../templates/shaders/ShaderPreview.cs) | in an Editor folder; [renders the result](validation.md) |

**Change first**: 1. the effect function. 2. Delete unused example properties in all places (`Properties`, `CBUFFER`, code). 3. Colors and sizes after the first render.

**Limits**
- Moved or clipped 3D surface: start from `UrpLit`; the shadow and depth passes of `UrpUnlit` and `UrpToon` know only the original mesh.
- `UrpLit`: no lightmaps, decals, motion vectors or GPU Resident Drawer.
- `UrpSprite`: no 2D lights. `UguiEffect`: Image Type Simple, not for TextMeshPro.
- A graph is wanted: use Unity's [graph templates](shader-graph.md) and include `ShaderNoise.hlsl` in your Custom Function file.

Why each pass: [complete URP shader](unlit-template.md).
