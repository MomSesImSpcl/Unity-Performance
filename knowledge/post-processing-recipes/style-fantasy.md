# PPA-24: Dark/high fantasy, dreamlike, ethereal and magical

Follow [conventions](conventions.md). Goal: coherent mood with readable scene scale/subjects. Palette, environment silhouettes, material response, lighting, fog/particles and animation do much of the work; post adds image hierarchy and contextual magic.

**Base workflow:** choose tone mapper/output first, expose the subject correctly, balance scene light colors, then tune contrast/saturation and bloom/fog. Suggested exploration: Contrast +10, Saturation -5 for a restrained darker look; low Bloom contribution around 0.1–0.2 for magical emitters. Not a complete or universal profile.

| Variation | Scene prerequisite and grade/effect design |
| --- | --- |
| Dark fantasy | Large dark shapes with navigable midtones, motivated warm/cool lights; limited palette/controlled shadows, restrained highlight roll-off, atmospheric depth and optional mild vignette |
| High fantasy | Designed luminous focal points and rich environmental colors; preserve material/skin identity, open readable midtones and controlled bright emitters; bloom/fog/rays only where motivated |
| Dreamlike | Soft scene contrast/palette and deliberate framing; modest diffusion/soft glow, restrained saturation shift and optional slow masked distortion; keep gameplay center clear |
| Ethereal | Light/silhouette separation and airy layers; lifted but not flattened shadows, smooth pastel/bright highlights, subtle bloom/gradient fog; avoid clipping to a white sheet |
| Magical | World effect geometry/materials/particles first; a local color/pulse/scan cue or selected outline adds context without grading the whole world into one spell color |

White balance follows intended light temperature rather than a fixed green/purple fantasy slider. Exposure should protect bright spell detail while retaining navigation; tone mapping cannot restore already clipped intermediates. Use [environment fog](environment-fog.md), [glow](cinema-glow.md), [vision/scans](vision.md) and [shockwave](shockwave.md) only as the visual request needs.

Custom Graph/HLSL combines a declared [mask](../post-processing-authoring/masks-inputs.md), [color ramp](../post-processing-authoring/color-math.md) and bounded envelope. Unity built-in ordering remains fixed; magic additions before/after post affect tone/bloom differently. Runtime uses regional numeric Volumes plus a separate player-local feedback owner.

Low: coherent lights/materials + supported grade/bloom; richer: world atmosphere, motivated particles and masked custom cues. Verify dark gameplay, bright spells, semantic/UI colors, transitions and overlap. Dense colored fog plus heavy vignette can erase depth/targets. [Accessibility](../post-processing-authoring/accessibility.md), [existing bloom/lighting context](../post-processing/bloom.md).

Sources: [6.7 effects](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [picture formation](https://chrisbrejon.com/articles/what-makes-a-good-picture-formation/).
