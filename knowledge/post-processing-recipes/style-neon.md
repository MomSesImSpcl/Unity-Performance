# PPA-27: Neon, cyberpunk, science fiction and retro futurism

Follow [conventions](conventions.md). Goal: strong luminous palette and material/lighting contrast without flat clipped colors. Scene emitters, actual light influence, reflected environment and readable forms establish the look; bloom alone doesn't illuminate a street/character.

**Artistic start:** choose ACES/AgX/Neutral by tested highlight hue/roll-off, stable exposure, moderate contrast, Bloom contribution around 0.1–0.3. Protect bright colored ramps; increasing Saturation after clipping cannot recover them. White balance follows intended source separation, not a mandatory magenta/cyan pair.

| Variation | Palette / shadow-highlight / stack |
| --- | --- |
| Neon | Designed emissive sources and reflections; dark supporting shapes with useful midtones, smooth saturated-light roll-off; restrained bloom/streak/dirt if requested |
| Cyberpunk | Environment/costume/prop storytelling and motivated mixed light; selected complementary hues, readable skin/UI; grade, weather/reflection cues and bounded local interference |
| Science fiction | Choose clean, industrial, clinical or alien art direction first; coherent palette/material response and display readability; optional scanner/vision/local lens cues |
| Retro futurism | Authored era-specific palette/geometry/display design; warm/limited accents or graphic screens; [CRT/film treatment](style-retro.md) only where it serves the display/presentation |

Use [glow/flares](cinema-glow.md), [vision](vision.md), [screen-space reflections](screen-space-lighting.md), [rain lens](environment-lens-weather.md) or [glitch](glitch.md) as separate requested cues. Actual holographic objects, energy beams and world fog need materials/geometry/particles; full-screen tint is only image treatment.

Custom Graph/HLSL composes emission/ID masks, bounded distortion and declared output-domain math. Scene HDR operations before tone mapping behave differently from a display-space UI overlay. Runtime keeps base grade, weather and player-local feedback independent; no shared global history for multiple viewpoints.

Low: scene lighting/emitters + supported grade/bloom; richer: physical reflections/volumes and masked art effects. Verify emissive reds/blues, highlight shape, dark gameplay, transparent surfaces, UI and camera pans. Uniform colored fog/bloom often erases the contrast that makes neon convincing. [Existing bloom/color authority](../post-processing/bloom.md), [HDR domain](../post-processing-authoring/tone-exposure.md).

Sources: [6.7 Tonemapping](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/tonemapping), [Brejon picture formation](https://chrisbrejon.com/articles/what-makes-a-good-picture-formation/).
