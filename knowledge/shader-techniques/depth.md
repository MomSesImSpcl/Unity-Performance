# Depth: soft edges, contact lines and world position

Unity 6.7 / URP 17.7. Open for soft particles, shoreline foam, shield contact glow, water depth, height fog, scans. Needs **Depth Texture** on in the URP Asset, **Depth Texture Mode: After Opaques** in the Universal Renderer, a transparent material. [Coordinates](../shader-authoring/coordinates.md).

```hlsl
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

float SceneEye(float2 uv)                       // meters along the view axis
{
    float raw = SampleSceneDepth(uv);
    return IsPerspectiveProjection() ? LinearEyeDepth(raw, _ZBufferParams)
                                     : LinearEyeDepthOrtho(raw, _ProjectionParams.y, _ProjectionParams.z);
}
float Behind(float4 positionCS, float3 posWS)   // free distance behind this surface
{
    return SceneEye(GetNormalizedScreenSpaceUV(positionCS)) - LinearEyeDepth(posWS, UNITY_MATRIX_V);
}
float3 SceneWorldPosition(float2 uv)            // point of the scene under this pixel
{
    float raw = SampleSceneDepth(uv);
    #if !UNITY_REVERSED_Z
        raw = lerp(UNITY_NEAR_CLIP_VALUE, 1, raw);
    #endif
    return ComputeWorldSpacePosition(uv, raw, UNITY_MATRIX_I_VP);
}
```

With `b = Behind(...)`:

| Effect | Expression | Start |
| --- | --- | --- |
| Soft particle, soft water edge | `alpha *= saturate(b / _Fade)` | 0.3 to 1 m |
| Glowing contact line, foam | `line = 1 - saturate(b / _Width)` | 0.2 to 0.5 m; `step` with noise for foam |
| Water color | `exp(-density * b)` | [absorption](reflection-refraction.md) |
| Ground fog | `saturate((_Top - SceneWorldPosition(uv).y) / _Range)` | range 2 to 5 m |
| Scan wave | `d = distance(SceneWorldPosition(uv), _Origin)`; ring `saturate(1 - abs(d - radius) / 0.5)` | 15 to 30 m/s |

Force field cut by a wall, with a line there: `ZTest LEqual`, `Cull Off`, line × HDR color + rim.

**b is a distance along the view, not the depth of the water.** It grows at a flat angle. True depth: `posWS.y - SceneWorldPosition(uv).y`.

**Graph**: Scene Depth (Sampling **Eye**, works for both projections) minus own depth. Own depth: Position, Space View → Split → B → **Negate**; or Screen Position Raw → W in perspective. Not the node **Scene Depth Difference** in mode Eye: it subtracts the straight distance to the camera, wrong towards the screen edges, and changes its sign on OpenGL. Linear01 fails in orthographic.

**Sky**: empty pixels return the far plane. Exclude them: `SceneEye(uv) < 0.99 * _ProjectionParams.z`.

**What goes wrong**
- **No foam, no soft edge, no error**: Depth Texture off, or Depth Texture Mode After Transparents, the default of a newly created Universal Renderer. A full-screen pass must request Depth in its Requirements.
- **An object is missing in the depth**: its shader has no DepthOnly and DepthNormals pass. No foam around it with a depth prepass; with Depth Priming it can disappear. [Passes](../shader-authoring/passes.md), [templates](../shader-authoring/templates.md).
- The surface finds itself (b = 0): material in the opaque queue.
- Transparent objects, particles and sprites never appear in it.
- Pattern swims in HDRP: the position is camera-relative; convert to absolute.

[Transparency](transparency.md), [full-screen](../shader-authoring/fullscreen.md).

Sources: URP 17.7 `DeclareDepthTexture.hlsl`, `UniversalRendererData.cs`; Shader Graph 17.7 `SceneDepthDifferenceNode.cs`; [world position](https://docs.unity3d.com/6000.7/Documentation/Manual/urp/writing-shaders-urp-reconstruct-world-position.html).
