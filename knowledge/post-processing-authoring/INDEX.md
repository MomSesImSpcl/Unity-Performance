# Create and set up post-processing: grading, glow, blur, own screen effects

Unity 6.7 / URP 17.7. Ready looks and effects: [recipes](../post-processing-recipes/INDEX.md). Slow frame: [performance](../post-processing/INDEX.md).

**Make it look good**
- [Steps from wish to finished picture](workflow.md)
- [A mood without a recipe; which values are visible](look-from-a-wish.md)
- [Take a picture, look, correct](validation.md)

**Built-in effects**
- [Switch it on, camera, HDR, Editor script](pipeline-setup.md)
- [Base look, places, blending](volumes.md); [change from code, missing in the build](runtime-volumes.md)
- [Color, warm and cold, black and white, one color](builtin-color-tools.md); [LUT from Photoshop](lut-authoring.md)
- [Too dark, too bright, tone mapper, HDR](tone-exposure.md)
- [Bloom, lens flare](builtin-bloom-flares.md)
- [Vignette, grain, fringes, distortion](builtin-lens.md)
- [Blurry background, motion blur](builtin-dof-motion.md)

**Own effects**
- [Shader, Volume and feature to copy](renderer-volume.md); [with Shader Graph](fullscreen-graph.md)
- [Only a part of the picture](masks-inputs.md); [distance, height, fog](depth-world.md)
- [Color formulas](color-math.md); [blur, sharpen, edges](spatial-filters.md)
- [Bend the picture](distortion.md)
- [Previous frame](temporal-history.md); [compute shader](compute.md)

**In the game**
- [UI stays sharp, several cameras, split screen](camera-ui.md); [2D games](2d-orthographic.md)
- [Start, overlap, clean end](effect-lifecycles.md); [options, sickness, color blindness](accessibility.md)

**Something is wrong**
- [Nothing happens](troubleshoot-setup.md); [picture looks wrong](troubleshoot-image.md)
