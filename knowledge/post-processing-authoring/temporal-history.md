# Use the previous frame

Unity 6.7 / URP 17.7. Ready code for trails: [trails and echoes](../post-processing-recipes/temporal-art.md). This page: which history, and the rules.

| You need | Take |
| --- | --- |
| Previous scene color or depth, before post | URP's own history, below |
| Result of your own effect again (feedback, trails, fluid) | own texture that survives the frame |
| Per-camera buffers in a reusable feature | subclass `CameraHistoryItem`; URP creates, swaps, resizes and frees it per camera |
| Smoother picture | not this: use TAA or STP: [temporal upscaling](../post-processing/temporal-aa-upscaling.md) |

**URP's history** in a render pass:
```csharp
UniversalCameraData camera = frameData.Get<UniversalCameraData>();
camera.historyManager.RequestAccess<RawColorHistory>();                      // every frame
RTHandle last = camera.historyManager.GetHistoryForRead<RawColorHistory>()?.GetPreviousTexture();
if (last == null) return;                                                    // first frames
TextureHandle history = graph.ImportTexture(last);
```
`RawDepthHistory` works the same way. It is the camera picture before post, not your own result.

**Own texture**: `RenderingUtils.ReAllocateHandleIfNeeded` each frame (returns true when it is new), `graph.ImportTexture`, write the new picture into it as the last step, `Release()` in Dispose. `TextureHandle`s from `graph.CreateTexture` die with the frame: never store them.

**Rules**
1. **Start valid**: first frame, new size, new format: use the current picture, not the empty texture (black flash).
2. **Cut**: after teleports, camera cuts, scene changes and when the effect starts again, drop the history once.
3. **One per camera**: Game view, Scene view and each split-screen player need their own, or they shine into each other.
4. **Time, not frames**: keep = `exp(-deltaTime / seconds)`. A fixed 0.9 is a trail of 0.15 s at 60 fps and 0.3 s at 30 fps. In pause deltaTime is 0 and the picture freezes: use unscaled time if it should fade.
5. **Never read and write the same texture in one pass.**
6. Keep below 1: exactly 1 never forgets.

**Move the old picture with the scene** (reprojection): Inputs Motion, `uv - SAMPLE_TEXTURE2D_X(_MotionVectorTexture, sampler_LinearClamp, uv).xy`. Drop pixels that come from outside the screen or whose old color is far from all current neighbors, or ghosts remain behind moving things. Glass and particles usually have no motion vectors.

**What goes wrong**: old scene shines through after loading = rule 2; double picture in the Scene view = rule 3; trail longer on slow PCs = rule 4; growing black squares = one NaN that never leaves: `max(color, 0)` and clamp before storing.
