# Own effect with a shader and a Volume

Unity 6.7 / URP 17.7. Open when the built-in overrides cannot do it. Three files to copy, tested in 3D, in 2D and with a stacked UI camera:

| File | Contents |
| --- | --- |
| [PostEffect.shader](../../templates/PostEffect.shader) | `Effect(uv)` between EFFECT START and END: write only this part |
| [PostEffectVolume.cs](../../templates/PostEffectVolume.cs) | override Post-processing Custom > Post Effect with Strength 0 to 1 |
| [PostEffectFeature.cs](../../templates/PostEffectFeature.cs) | Renderer Feature that draws it |

**Connect it**
1. Universal Renderer Data (or 2D Renderer Data) that the camera uses > Add Renderer Feature > Post Effect Feature. Assign the shader: without that reference a build does not contain it.
2. Injection Point: Before Rendering Post Processing for light, fog, distortion; After for palettes, lines, wipes.
3. Inputs: Depth, Normal or Motion only if the shader reads them.
4. Camera: Post Processing on. Volume: Post Effect, tick Strength, set 1.

**In the shader you have** `Source(uv)` (filtered, clamped at the border), `Centered(uv)` (round circles), `Hash`, `Noise`, `WorldPosition(uv, out position)`, `Luminance(color)`, `_ScreenSize.xy`, `_Time.y`, `_Strength`, `_Event`. More than one value: add a parameter to the Volume, `block.SetFloat` in `Set`, a `float` in the shader.

```hlsl
float3 Effect(float2 uv)
{
    float3 color = Source(uv);
    float3 changed = color * float3(1.1, 0.95, 0.8);
    return lerp(color, changed, _Strength);   // 0 must give the source
}
```

**Why the feature is written like this** (keep it when you change it)
- It copies the camera color and draws back into it. `resources.cameraColor = newTexture`, seen in many examples, loses the picture as soon as an Overlay camera is stacked.
- `ProceduralTriangle`: the default geometry of `BlitMaterialParameters` is a quad, and together with `Vert` from Blit.hlsl it shades half of the screen twice.
- One property block per pass and frame; do not change the material between two passes: both would draw with the last value.
- No pass at Strength 0: the effect then costs nothing.

**Several steps (blur, then combine)**: more textures with `graph.CreateTexture`, one `AddBlitPass` per step, and one property block each. Filters: [neighbors](spatial-filters.md). Something must survive the frame: [trails](../post-processing-recipes/temporal-art.md).

**Quick test without C#**: Full Screen Pass Renderer Feature with a material; it cannot blend through Volumes and runs in every camera: [graph](fullscreen-graph.md).

**Unity's own starting points**: Create > Scripting > URP Post-process Volume Scripts (its strength is `_Intensity` and starts at 1); Create > Shader > SRP Blit Shader; samples URP Package Samples and URP RenderGraph Samples (BlitWithMaterial) in the Package Manager.

Performance, merging, formats: [custom passes](../post-processing/custom-postfx-render-graph.md). Checklist: [render, look, correct](validation.md).
