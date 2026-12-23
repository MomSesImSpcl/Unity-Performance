# Post-processing in 2D games

Unity 6.7 / URP 17.7, 2D Renderer. Grading, bloom, vignette, grain, fringes and lens distortion work as in 3D.

**Set-up**: camera Post Processing on (off in the 2D template), HDR on in the URP Asset, Global Volume. A Renderer 2D Data asset made by code has no post data: create it in the Editor (Create > Rendering > URP 2D Renderer), or set `m_PostProcessData` through `SerializedObject`.

| Not available in the 2D Renderer | Instead |
| --- | --- |
| Depth of Field (orthographic: wrong result) | blur the background sprites beforehand, or a parallax layer with less contrast and lighter color |
| Motion Blur Camera And Objects, TAA | stretched sprites, trails |
| Opaque Texture, Scene Color | Renderer 2D Data > **Camera Sorting Layer Texture**: choose the last layer it contains; in shaders `_CameraSortingLayerTexture` |
| Normal, Motion inputs | normal maps of the sprites for 2D lights |
| Depth input | only with Depth/Stencil Buffer on, and sprites normally write none: use screen position masks |

**Depth without depth**: far layers brighter, bluer, less saturated, less contrast (set as sprite color or per layer material); near layers dark. This does more than any fog effect.

**Glow**: sprites reach at most 1. For glow use an Emission in the sprite shader or a 2D light with intensity above 1, HDR on, bloom threshold 1. Threshold below 0.9 makes white clothes glow.

**Own effects**: the [PostEffect template](renderer-volume.md) works in the 2D Renderer. Injection: Before or After Rendering Post Processing. Earlier points run before anything is drawn, and the sprites cover the result. `WorldPosition` needs depth; use `Centered(uv)` or convert: world x = camera x + (uv.x - 0.5) × 2 × orthographicSize × aspect.

**Pixel art**
- Order: game in small resolution, palette or dither, enlargement with nearest neighbor, then CRT lines at screen resolution. [Pixel Perfect Camera, sizes](../shader-recipes/retro.md).
- Bloom, vignette and fringes at full resolution destroy the pixel look. Either let them run at the small resolution, or keep them very weak.
- Grain finer than a pixel of the art looks like dirt.

**Local Volumes** need 3D box colliders that reach the camera's z position; `Collider2D` does nothing. Set the camera's Volume Trigger to the player and give the collider enough depth.

**UI**: canvas Screen Space - Overlay stays untouched. Sprites as UI: own Overlay camera: [camera and UI](camera-ui.md).

Looks that fit 2D: [cozy, cartoon](../post-processing-recipes/style-cozy-cartoon.md), [palette and print](../post-processing-recipes/screen-styles.md), [old consoles](../post-processing-recipes/style-retro.md). Leave out their `Scene` line and tint 2D Global Light instead. Art set-up: [2D pipeline](../2d/2d-art-pipeline.md).
