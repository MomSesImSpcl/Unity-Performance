# Trails, echoes, long exposure, feedback

Unity 6.7 / URP 17.7. The last picture stays and fades. Good for drugs, dreams, ghosts, speed, light painting. It needs a picture that survives the frame; the template needs these additions.

**1. Fields in `EffectPass`** of [PostEffectFeature](conventions.md)

```csharp
RTHandle history;
static readonly int HistoryId = Shader.PropertyToID("_History"), KeepId = Shader.PropertyToID("_Keep");
/// <summary>Set to true after a camera cut, teleport or scene change, or the old picture shines through.</summary>
public bool cut = true;
/// <summary>Frees the stored picture; call it in Dispose of the feature.</summary>
public void Release() => history?.Release();
```

**2. At the end of `RecordRenderGraph`**

```csharp
RenderTextureDescriptor size = frameData.Get<UniversalCameraData>().cameraTargetDescriptor;
size.depthStencilFormat = UnityEngine.Experimental.Rendering.GraphicsFormat.None;
size.msaaSamples = 1;
cut |= RenderingUtils.ReAllocateHandleIfNeeded(ref history, size, FilterMode.Bilinear, TextureWrapMode.Clamp, name: "_History");
block.SetTexture(HistoryId, history);
block.SetFloat(KeepId, cut ? 0f : Mathf.Exp(-Time.unscaledDeltaTime / 0.35f)); // 0.35 s at every frame rate, also while the game is paused
cut = false;
graph.AddBlitPass(color, graph.ImportTexture(history), Vector2.one, Vector2.zero, passName: "Post Effect Keep");
```

**3. Shader**

```hlsl
// Before post, needs the history above
TEXTURE2D_X(_History);
float _Keep;
float3 Effect(float2 uv)
{
    float2 from = (uv - 0.5) * 0.995 + 0.5;                 // the echo grows outward a little
    float3 old = SAMPLE_TEXTURE2D_X_LOD(_History, sampler_LinearClamp, from, 0).rgb;
    return lerp(Source(uv), old, _Keep * _Strength);
}
```

| Wish | Last line, time in step 2 |
| --- | --- |
| Drunk, dreamy smear | as above, 0.2 to 0.4 s |
| Light painting, long exposure | `return max(Source(uv), old * lerp(1, _Keep, 0.8));` 1.5 s, no zoom |
| Echo that shifts color | `old * float3(0.97, 0.99, 1)` |
| Datamosh | sample old at `uv - motion`, `motion` from `_MotionVectorTexture`, Inputs: Motion; new picture only in some blocks |

- **One camera only**: Game and Scene view share this one texture. Return early in `AddRenderPasses` unless `cameraType` is Game, or keep one texture per camera.
- Only the hero leaves a trail: do not smear the screen. Spawn fading copies of the mesh, or use the sample **KeepFrame** (URP Package Samples), which draws chosen things over a kept picture.
- Whole picture smears when the camera turns: that is what it does. Lower the strength while the camera turns, or use it with a still camera.
- Need the previous picture before any effect instead of feedback: `frameData.Get<UniversalCameraData>().historyManager`: `RequestAccess<RawColorHistory>()` each frame, then `GetHistoryForRead<RawColorHistory>()?.GetPreviousTexture()`.
- Rules of history textures: [temporal history](../post-processing-authoring/temporal-history.md).
