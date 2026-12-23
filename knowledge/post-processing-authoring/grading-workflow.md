# Build a readable grade before adding lens effects

Unity 6.7. Establish the project's [color/output transform](color-science.md), light/material ranges and reference shots before tuning. Evaluate several scenes, not just one attractive screenshot.

1. Neutralize: disable decorative feedback/lens effects; choose a tone mapper and stable exposure. Include gray/white/dark references, skin/important art colors and bright emissive surfaces. Fix missing illumination/reflections in the scene.
2. Set brightness and dynamic range: adjust lighting/physical exposure as intended; use Post Exposure for the grading stage. Keep subject/navigation detail and highlight shape. Exposure, contrast and bloom threshold interact at different points in the pipeline.
3. Balance temperature/tint: use White Balance for a coherent neutral reference or deliberate warm/cool intent. The URP temperature slider is an artistic adjustment, not a Kelvin light-temperature input.
4. Shape tones: modest Contrast or curves; Lift/Gamma/Gain for broad tonal shifts; Shadows/Midtones/Highlights for controllable region limits. Avoid several tools fighting the same shadow range. [Color tools](builtin-color-tools.md).
5. Shape palette: Color Filter/Hue/Saturation, hue curves, Channel Mixer or a validated LUT. Complementary hues are a choice; preserve luminance/semantic colors. Teal/orange is not a required cinematic formula.
6. Add restrained bloom, lens/film texture and context-specific feedback. Compare toggled A/B and final UI. [Glow](builtin-bloom-flares.md), [lens](builtin-lens.md), [composition](composition.md).

**Artistic starting sweep:** Contrast +5 to +15, Saturation -10 to +10, Post Exposure within ±0.5 EV and White Balance Temperature within ±10 can be useful exploratory ranges. They are **suggestions**, not pipeline defaults or acceptance thresholds. Tune a neutral control first; do not copy all values simultaneously as a preset.

Use a project/base profile for consistent display intent; regional profiles vary weather/biome/camera mood; temporary feedback stays separate. Numeric Volume parameters interpolate, but enum/texture choices can switch. Lock tone mapper while walking between environments unless the transition deliberately manages that switch. [Volumes](volumes.md).

LUTs encode pointwise color transforms, not blur, grain, vignette or local painted edits. Preserve a neutral LUT and test it first. [LUT workflow](lut-authoring.md). HDRP exposure/adaptation and grading controls differ from URP; Built-In PPv2 is another system.

Verification: grayscale readability, saturated lights, near-black ramp, pale/skin colors, day/night, camera cuts and accessibility intensity. Washed-out output can mean double conversion, wrong output domain or inappropriate tone/exposure, not too little Saturation. [Troubleshooting](troubleshoot-image.md), [existing grading authority](../post-processing/color-grading-tonemapping.md).

Sources: [6.7 effect reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [Brejon](https://chrisbrejon.com/cg-cinematography/chapter-1-color-management/).
