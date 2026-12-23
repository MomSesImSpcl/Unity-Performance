# PPA-18: Night, thermal, sonar and detective vision

Follow [conventions](conventions.md). Goal: a clear alternative information mode. Define what the mode is allowed to reveal and which data it actually has. Final color alone cannot classify enemies or measure temperature.

**Inputs/controls:** source color, declared luminance/depth/normals, optional object ID/classification/temperature-like mask, `_Strength` [0,1], `_Palette`, `_ScanOrigin` world position, `_Radius` meters and `_BandWidth` >0. Artistic start: restrained noise/edge contrast and an explicit on/off blend; palette choice is art direction.

**Graph night vision:** luminance → designed green/monochrome ramp → optional bounded gain/grain/vignette → Lerp original/mode by Strength. Low-light sensor noise/adaptation requires its own calibrated model; ordinary false-color grading is “night-vision-inspired.” Thermal/infrared palettes map a supplied temperature/material value or, if using luminance, must be labeled luminance false color. [Color math](../post-processing-authoring/color-math.md).

**Sonar/echolocation/scanner:** reconstruct world position → distance to world origin → narrow expanding distance band × decay; use band to reveal outlines/palette/classification. Radar sweep uses a declared world plane/angle mask with wrapped-angle/endpoints. These are visualizations, not acoustic/radar propagation simulations. HLSL uses the same [depth/world](../post-processing-authoring/depth-world.md) and mask equations.

**Detective/magical/target modes:** object ID/selection masks choose palette/outline and selective desaturation elsewhere; normals/depth can provide readable surface shape. Enemy detection/object classification needs gameplay-authored/rendered semantic data. Occluded highlighting requires [an extra selected-object path](selection-occlusion.md); it cannot be inferred from the visible scene depth.

**Debug modes:** show decoded depth, world normals, silhouettes and IDs separately before styling. Keep backgrounds/sky and missing depth explicit. Camera/output basis, event origin and radius units must remain stable in orthographic/perspective views.

Low route: supported monochrome/color grade and explicit visible-object highlight; richer: owned IDs/depth/semantic buffers and world scan. Runtime isolates per-player state, smooth transition/envelopes and history resets. Verify known classifications, behind-wall policy, source missing/background, camera cuts, overlap and UI/readability. [Existing screen-space/per-pixel guidance](../post-processing/screen-space-effects.md).

Sources: [6.7 renderer inputs](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass), [mask source contract](../post-processing-authoring/masks-inputs.md).
