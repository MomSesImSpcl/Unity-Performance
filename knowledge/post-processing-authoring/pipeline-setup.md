# Switch post-processing on

Unity 6.7 / URP 17.7. Do this once, then test with one loud value (Saturation -100).

1. **Camera** > Rendering > Post Processing on. Off by default, also in the 2D template. Code: `camera.GetUniversalAdditionalCameraData().renderPostProcessing = true`.
2. **URP Asset**: HDR on; Post-processing > **Grading Mode = High Dynamic Range**. Default is Low: then the tone mapper runs first and clips, and White Balance, Contrast and curves work on a picture whose bright parts are already gone. Code: `asset.supportsHDR = true; asset.colorGradingMode = ColorGradingMode.HighDynamicRange`.
3. **Volume**: GameObject > Volume > Global Volume, New profile, Add Override, tick each value you change. Layer Default; the camera's Volume Mask sees only Default until you change it.
4. **Tonemapping** has mode None by default: set Neutral, ACES or AgX, or bright areas clip hard. [Which one](tone-exposure.md).
5. Camera > **Dithering** on: no color steps in skies and fog.

**Something is already active.** Below your Volume lie the Default Volume Profile (Project Settings > Graphics) and the profile in the URP Asset. In the URP template that one has Bloom 0.25, Vignette 0.2, Neutral and Motion Blur 0.6: the scene is not neutral when all Volumes are off. Override what you do not want.

**From an Editor script** (assign `sharedProfile`; a profile set through `.profile` is not saved with the scene):
```csharp
using UnityEditor; using UnityEditor.Rendering; using UnityEngine.Rendering; using UnityEngine.Rendering.Universal;
VolumeProfile profile = VolumeProfileFactory.CreateVolumeProfileAtPath("Assets/Looks/Base.asset");
var bloom = VolumeProfileFactory.CreateVolumeComponent<Bloom>(profile, false, false); // profile.Add alone is not saved
bloom.intensity.Override(0.4f);
AssetDatabase.SaveAssets();
volume.sharedProfile = profile;
```
[PostLook.cs](../../templates/PostLook.cs) does all of this.

**Where effects do not run**

| Effect | Not in |
| --- | --- |
| Motion Blur | Edit mode, Scene view; Camera And Objects not in the 2D Renderer |
| Depth of Field, Panini, Lens Distortion | Scene view |
| Depth of Field | orthographic cameras (blurs everything or nothing) |
| Exposure override | projects with Use Exposure off (Project Settings > Graphics > URP > Lighting; off in the templates) |

**Other pipelines**: HDRP has its own overrides with the same idea and other names and numbers (exposure, bloom); these pages do not fit it. Built-In uses the package Post Processing Stack v2; `OnRenderImage` does not exist in URP.

**Own effects**: [template with Volume](renderer-volume.md), [Shader Graph](fullscreen-graph.md). [2D](2d-orthographic.md). Nothing happens: [set-up faults](troubleshoot-setup.md).
