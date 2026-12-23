# Screen coordinates, camera color and screen-anchored patterns

Unity 6.7 / URP 17.7. Open for refraction, screen-space hatching or halftone, pixel-wide effects and full-screen passes. [Full-screen integration](../shader-authoring/fullscreen.md).

**On a mesh** (Opaque Texture enabled in the URP asset, material in the Transparent queue)

```hlsl
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

float3 SceneBehind(float4 positionCS, float2 offsetPixels)  // positionCS = SV_POSITION, already in pixels
{
    float2 uv = GetNormalizedScreenSpaceUV(positionCS);      // no divide by w
    float2 pixel = GetScaledScreenParams().zw - 1;           // size of one pixel
    return SampleSceneColor(uv + offsetPixels * pixel);
}
```

**In a full-screen pass** the source is `_BlitTexture`, not the opaque texture:

```hlsl
#include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"   // supplies Vert, Varyings
float4 Frag(Varyings input) : SV_Target
{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
    float2 uv = input.texcoord + _Offset.xy * _BlitTexture_TexelSize.xy;
    return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
}
```

**Pattern that stays on the object** (halftone, hatching): with pure screen UV the dots swim when the object moves. Subtract the projected pivot and correct the aspect:

```hlsl
float4 o = GetVertexPositionInputs(float3(0, 0, 0)).positionNDC;
float2 q = (GetNormalizedScreenSpaceUV(positionCS) - o.xy / o.w)
         * float2(_ScreenParams.x / _ScreenParams.y, 1) * o.w;   // * o.w: dots shrink with distance
```

Without `* o.w` the dots keep their screen size: 60 to 120 per screen height for halftone.

**Graph**
- **Screen Position**: Default = 0 to 1. Center = -1 to 1, not aspect-corrected. Tiled = aspect-corrected, already repeated. Pixel = pixels. Raw needs a divide by its W.
- Scene behind a mesh: Scene Color with UV = Screen Position Default + offset.
- Full-screen graph: **URP Sample Buffer**, Source Buffer **BlitSource**. Scene Color there shows the opaque copy without transparents and effects.

**What the copy contains**: the opaque texture is taken before transparent objects, so other glass, particles and sprites are missing. The 2D Renderer never fills it: set Foremost Sorting Layer under Camera Sorting Layer Texture in its asset and sample `_CameraSortingLayerTexture` with the same screen UV. [2D Renderer asset](../2d/2d-renderer-asset-atlases.md).

**What goes wrong**
- Gray or black instead of the scene: Opaque Texture off, or the material is in the opaque queue.
- Upside down or offset: hand-made UV from `_ScreenParams`; the helper handles render scale and flips.
- Streaks at the screen border: the offset leaves 0 to 1. Fade it with `saturate(min(uv, 1 - uv) * 20)` per axis.
- Ellipses instead of circles: missing aspect correction.
- Outline width changes with the resolution: scale pixels by `_ScreenParams.y / 1080`.
- XR: only one eye is right: use the macros above. [XR](../platforms/xr-shaders.md).

[Refraction](reflection-refraction.md), [depth](depth.md).

Sources: URP 17.7 `ShaderVariablesFunctions.hlsl`, `DeclareOpaqueTexture.hlsl`; core `Blit.hlsl`; [URP Sample Buffer](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/URP-Sample-Buffer-Node.html).
