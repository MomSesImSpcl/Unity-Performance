# Nothing happens, or only somewhere: set-up faults

Unity 6.7 / URP 17.7. Test with one loud value: Saturation -100. Picture wrong instead of missing: [image faults](troubleshoot-image.md).

| Symptom | Check in this order |
| --- | --- |
| No effect at all | camera Post Processing on; Volume's layer in the camera's Volume Mask; profile assigned; value ticked; Weight above 0; Volume with higher priority overrides it |
| Everything is on, only weak | value below the [visible step](look-from-a-wish.md); grading mode Low; two Volumes fight |
| Nothing in the Scene view | Depth of Field, Motion Blur, Lens Distortion and Panini never show there; effects drop-down |
| Motion Blur missing | only in Play mode; Camera Only and the camera stands still |
| No glow | HDR off in the URP Asset; nothing brighter than the threshold; Intensity not ticked; camera draws into an 8-bit Render Texture: [camera and UI](camera-ui.md) |
| Exposure override does nothing | Use Exposure off (Project Settings > Graphics > URP > Lighting); use Post Exposure |
| LUT does nothing | size, sRGB: [LUT](lut-authoring.md) |
| Ambient occlusion missing | needs the Renderer Feature **and** the Volume override with Intensity above 0: [set-up](../authoring/post-processing-grading.md) |
| Local Volume never active | collider missing or not convex, `Collider2D`, Volume Trigger is the camera and the camera stays outside |
| Look jumps at a Volume's border | Color Curves, LUT, tone mapper cannot blend: [Volumes](volumes.md) |
| Already colored without any Volume | profile in the URP Asset or Default Volume Profile: [set-up](pipeline-setup.md) |
| Values gone after reopening the scene | assigned to `volume.profile` in an Editor script instead of `sharedProfile` with a saved asset |
| Changes stay after Play mode | code changed `sharedProfile` or a material asset |
| Works in the Editor, not in the build | effects stripped: [runtime profiles](runtime-volumes.md); shader only found by `Shader.Find`: reference it from the feature |
| Works on PC, not on the phone | that quality level uses another URP Asset or renderer without the feature |

**Own effect**

| Symptom | Cause |
| --- | --- |
| Not visible | feature on another renderer than the camera's; shader not assigned; Volume Strength 0; `_Blend` 0 in a graph |
| Gone when a UI camera is stacked | feature replaces `cameraColor`, or stops unless the camera is the last one: [template](renderer-volume.md) |
| Black screen | pass reads and writes the same texture; Fetch Color Buffer off; shader error |
| Pink | shader does not compile, or not made for URP |
| Runs twice | graph feature runs for every camera of the stack |
| Depth is empty | Inputs = Depth missing |
| UI is affected | canvas uses the game camera: [camera and UI](camera-ui.md) |
| "Create" menu entry not found | Create > **Scripting** > URP Renderer Feature Script |

**See what runs**: Window > Analysis > Render Graph Viewer (passes and textures), Frame Debugger (click through the picture), Window > Analysis > Rendering Debugger > Volume (the final value of each setting and which Volume it came from).

Deeper: [diagnosis](../post-processing/postfx-diagnosis.md), [URP order](../post-processing/urp-post-pipeline.md).
