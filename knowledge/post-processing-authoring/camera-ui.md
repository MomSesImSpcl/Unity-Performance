# UI, several cameras, split screen

Unity 6.7 / URP 17.7. Decide which picture an effect belongs to: the world, one player's view, or everything including the UI.

**Is the UI affected?**

| UI | Affected by post |
| --- | --- |
| Canvas Screen Space - Overlay | no: drawn at the very end |
| Canvas Screen Space - Camera, on the game camera | yes: graded, blurred, distorted |
| Canvas World Space | yes, belongs to the world |
| UI Toolkit panel, Screen Space Overlay | no |
| Anything on an Overlay camera above the game camera | no, if Post Processing is off on that camera |

**Sharp UI with a UI camera**: game camera = Base, Post Processing **on**; UI camera = Overlay in its stack, Post Processing **off**. The manual advises to switch post on only at the last camera of a stack: that is right if the UI should get the same grade, wrong if it should stay clean.

- With post on at both cameras the picture is graded twice: too dark, too colorful.
- An own effect must not run again for each Overlay camera: the [template](renderer-volume.md) runs for Base cameras only. Full Screen Pass Renderer Feature runs for all: give the UI camera another renderer without it.
- Volumes: the Overlay camera has its own Volume Mask.

**3D object in front of the grade** (weapon, hero, item): own layer, Overlay camera with post off. It then ignores the fog and light mood of the post too; tint its light to match.

**Split screen**: each player's camera gets its own layer for feedback Volumes in the Volume Mask, plus the shared layer with the base look. `Shader.SetGlobalVector` and material values are the same for all players: pass them through the Volume, or set them in `RenderPipelineManager.beginCameraRendering` for that camera. `uv` runs from 0 to 1 per view.

**Mini map, portrait, security camera** (Render Texture): own camera; Post Processing off there, or its own renderer. The Volume Mask decides whether it gets the world's look. The texture is already tone mapped if post was on; do not grade it again on screen. URP gives its color buffer the format of the target texture, whatever HDR says: in an 8-bit texture everything above 1 is cut off before bloom, so nothing glows. With bloom use R16G16B16A16_SFLOAT.

**Screenshot or frozen background**: capture at the end of the frame (`WaitForEndOfFrame`), hide the UI before. [Menu blur](../post-processing-recipes/menu-blur.md), [transitions](../post-processing-recipes/transitions.md).

**Scene view**: shows most effects if the effects drop-down has Post Processing on; Motion Blur, Depth of Field, Lens Distortion and Panini never.

Camera set-up in steps: [stacking and captures](../authoring/cameras-stacking-capture.md). UI Toolkit filters: [filters](../ui/ui-toolkit-filters-materials.md). Cost of a second camera: [URP pipeline](../post-processing/urp-post-pipeline.md).
