# PPA-23: Photorealistic, cinematic, warm/cold and noir looks

Follow [conventions](conventions.md) and [grading workflow](../post-processing-authoring/grading-workflow.md). Goal: readable scene hierarchy and controlled photographic presentation. Lighting, reflectance/material scale, composition and motivated light sources establish realism before grading.

Use a stable project tonemapper (Neutral/ACES/AgX by intended highlight/color response), fixed reference exposure, neutral white balance and no decorative blur to begin. Artistic exploratory starts: Post Exposure within ±0.5 EV, Contrast +5–15, Saturation -5–10, then tune. These are not universal presets or guarantees of “cinematic.”

| Variation | Palette / shadows and highlights / stack |
| --- | --- |
| Photorealistic | Plausible light/material colors, recover shadow navigation, smooth bright-color roll-off; neutral balance/grade, restrained bloom, lens effects only if motivated |
| Cinematic | Designed subject/background contrast and palette; controlled black level, highlights with detail; grade/tone + restrained bloom + optional shot-specific DoF/grain |
| Warm cinematic | Warm key/practicals in scene, coherent warmer mid/high tones; retain neutral references/skin and cooler contrast only where intended; modest White Balance/Split Toning |
| Cold cinematic | Cool environment light/grade with readable midtones; protect warm subjects/practicals; avoid blue shadows plus blue fog erasing material identity |
| Teal and orange | Intentional scene/costume/light separation first; selective cool shadow/warm highlight grade, not a global two-color wash on every skin/object |
| Noir/monochrome | Strong scene luminance shapes and motivated highlights; controlled monochrome channel mix/ramp, preserve useful blacks; optional mild grain/vignette, not gray fog everywhere |

Unity built-in pass order is fixed; this is a tuning/effect selection order. Custom diffusion/halation goes into an explicitly chosen scene/display path. [Glow](cinema-glow.md), [optics](cinema-optics.md), [film](cinema-film.md), [tone/exposure](../post-processing-authoring/tone-exposure.md).

Use numeric Volume parameters for smooth regional/shot blends; don't switch a LUT/enum and expect continuous interpolation. Runtime keeps base, shot and feedback ownership separate. Low: supported grade/tone; richer: motivated scene lighting, calibrated display and per-shot lens choices. Post alone cannot repair missing reflections, poor composition or incorrect albedo.

Verify multiple interior/exterior scenes, skin/semantic colors, near-black/primary/HDR ramps, bright practicals, grayscale silhouette and sharp UI. Orange skin/flat neon can come from grade/tone response; crushed threats need lighting/black-level redesign. [Existing grading/performance](../post-processing/color-grading-tonemapping.md).

Sources: [Brejon color management](https://chrisbrejon.com/cg-cinematography/chapter-1-color-management/), [6.7 grading reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list).
