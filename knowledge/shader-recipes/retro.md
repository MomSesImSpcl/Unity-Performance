# Pixelated, dithered and old-console looks

Unity 6.7 / URP 17.7. Open for low-resolution 3D, limited palettes, ordered dithering, vertex jitter and warped textures of early 3D consoles.

**Pick the picture height first; everything else follows from it**

| Look | Virtual size | Colors per channel |
| --- | --- | --- |
| Handheld, four greens | 160 × 144 | palette of 4 |
| 8-bit console | 256 × 240 | palette of 16 to 50 |
| Early 3D console | 320 × 240 | 32 levels + dither |
| Modern pixel art | 320 × 180 or 640 × 360, whole multiples of 1080 lines | palette |

**Start from**
- Whole 3D view: URP Asset > Quality: Scaling Mode **Upscaling**, first entry of Upscaler Priority **Nearest-Neighbor**, Render Scale = 180 / 1080 = 0.167 (minimum 0.1). Screen-space UI stays sharp. [Upscaling](../rendering-engine/urp-upscaling.md).
- 2D sprites: component **Pixel Perfect Camera** (Assets Pixels Per Unit, Reference Resolution), Filter Mode Point. [2D pipeline](../2d/2d-art-pipeline.md).
- Color step: UrpFullscreen in [templates](../shader-authoring/templates.md) with this body, injected After Rendering Post Processing:

```hlsl
static const float Bayer[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
float3 Retro(float2 uv, float2 res, float levels)                       // 320 x 240, 32; 8 makes the dither obvious
{
    float2 cell = floor(uv * res); uint2 b = (uint2)cell % 4;
    float3 c = pow(max(SampleSource((cell + 0.5) / res).rgb, 0), 0.4545);   // quantize what the eye sees
    float shift = (Bayer[b.y * 4 + b.x] + 0.5) / 16 - 0.5;
    c = floor(saturate(c + shift / (levels - 1)) * (levels - 1) + 0.5) / (levels - 1);
    return pow(c, 2.2);
}
```

The dither uses `cell`, not the screen pixel: one threshold per virtual pixel. Handheld look: brightness instead of rgb, 4 levels, then these sRGB greens: #0F380F #306230 #8BAC0F #9BBC0F. In a graph: Screen Position × size → Floor → + 0.5 → ÷ size → URP Sample Buffer; the Dither node counts screen pixels, so feed it cell ÷ screen size.

**Vertex jitter** (positions jump to whole virtual pixels)

```hlsl
float4 Snap(float4 clip, float2 res)                                     // res = 320, 240; smaller = stronger
{
    float2 grid = res * 0.5;
    if (clip.w > 0) clip.xy = floor(clip.xy / clip.w * grid + 0.5) / grid * clip.w;
    return clip;
}
```

Graph: Custom Function in the vertex stage: world position → `TransformWorldToHClip` → Snap → `mul(UNITY_MATRIX_I_VP, clip)`, xyz ÷ w → Transform World to Object → Position.

**Warped textures** (affine mapping): HLSL `noperspective float2 uv : TEXCOORD0;`. Graph: add a **Custom Interpolator** (Vector 2), Interpolation **No Perspective**, write UV0 into it, read it as sample UV. Cut floors into pieces of 1 to 2 m, large triangles bend badly.

**Rest of the early 3D look**: textures 64 to 128 pixels, Filter Mode Point, no mip maps; light per vertex; no shadows but a dark disc under figures; linear fog that starts at 10 to 15 m in the sky color.

**What goes wrong**
- Edges shimmer when the camera moves slowly: move the camera in whole virtual pixels (`round(position * ppu) / ppu`).
- Pixels of two sizes: sprites with different Pixels Per Unit.
- Dither visible as a net on flat areas: too few levels, or the scale is not a whole multiple.

[CRT and VHS on top](fullscreen-stylization.md), [palettes](../shader-techniques/color-gradients.md).

Sources: Shader Graph 17.7 `Custom-Interpolator-block-node-reference.md`, `Dither-Node.md`; URP 17.7 `UniversalRenderPipelineAsset.cs`.
