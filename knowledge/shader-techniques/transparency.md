# Transparency, blending, cutout and dither

Unity 6.7. Decide first what alpha means: how much of the surface covers the background. Fade, shape, vertex color and lifetime are multiplied into it.

| Look | ShaderLab | Graph Blending Mode | Color to output |
| --- | --- | --- | --- |
| Paint, smoke, UI | `Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha` | Alpha | unchanged |
| Fire with smoke, glass, glowing panel | `Blend One OneMinusSrcAlpha` | Premultiply | `color * a + glow` |
| Beam, spark, hologram | `Blend SrcAlpha One` | Additive | unchanged, fades to black |
| Shadow blob, stain, tinted film | `Blend DstColor Zero` | Multiply | white = invisible |
| Leaves, fences, hair cards | opaque, `clip(a - 0.5)` | Alpha Clipping | hard edge, writes depth |

Transparent passes: `Tags { "Queue"="Transparent" }`, `ZWrite Off`. [Render state](../shaders/shaderlab-render-state.md).

**Premultiplied mixes both worlds**: with a = 0 the glow is purely added, with a = 1 it covers. One material can show dark smoke and bright flame. An Unlit graph with Premultiply does **not** multiply for you: Base Color = color × alpha + glow. Multiplying twice gives dark fringes.

**Dither**: looks half transparent, but stays opaque (no sorting problems, casts shadows). For fading walls in front of the camera and LOD changes.

```hlsl
float Bayer4(uint2 pixel)                    // threshold between 0 and 1
{
    const float m[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
    return (m[(pixel.y & 3) * 4 + (pixel.x & 3)] + 0.5) / 16;
}
float FadeOut(float alpha, float4 positionCS)
{
    clip(alpha - Bayer4(uint2(positionCS.xy)));  // 0 removes all, 1 keeps all
    return 1;
}
```

Graph: Dither node (In = fade, Screen Position Default) → Alpha, **Alpha Clip Threshold 0**. The node already returns fade minus threshold; with 0.5 half of the picture is missing.

**Soft edges**
- Particle or water against the ground: `a *= saturate((sceneEye - surfaceEye) / 0.5)`. [Depth](depth.md).
- Fade near the camera: `a *= saturate((surfaceEye - 0.5) / 1.5)`.
- Leaf edges smoother: MSAA with `AlphaToMask On` and `a = saturate((a - 0.5) / fwidth(a) + 0.5)`.

**Order problems**

| Problem | Remedy |
| --- | --- |
| Closed body shows its back faces in random order | two passes or materials: Cull Front first, Cull Back second |
| Ghost shows arms and teeth inside the body | extra pass before it: `ZWrite On`, `ColorMask 0`, then the color with `ZTest LEqual` |
| Two intersecting glass objects | sorted by object center only; set Sorting Priority, or cut the meshes |
| Water in front of glass flips with the camera | Sorting Priority or a higher queue for one of them |

**What goes wrong**
- Dark or white fringe on cut-out artwork: colors under transparent pixels; enable Alpha Is Transparency on import.
- Visible rectangle: alpha never reaches 0, or it was not connected.
- Additive effect invisible on a white background: use Premultiply with some alpha.
- Object keeps its shadow while fading: fade the shadow with the same dither in the shadow pass.
- Object vanishes at alpha 0 but still hides others: ZWrite is on; disable the renderer.

[Dissolve](erosion.md), [masks](masks.md), [glass](../shader-recipes/glass.md).

Sources: URP 17.7 `UniversalTarget.cs`, `UnlitPass.hlsl`; Shader Graph 17.7 `DitherNode.cs`; [ShaderLab Blend](https://docs.unity3d.com/6000.7/Documentation/Manual/SL-Blend.html), [Graph settings](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Graph-Settings-Tab.html).
