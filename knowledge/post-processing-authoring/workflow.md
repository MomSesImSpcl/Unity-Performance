# Translate a visual request into a post-processing stack

Unity 6.7 / URP 17.7. Generally applicable across genres, camera styles and art directions. Start with the desired visual cue and viewing conditions; performance measurement is a separate task using the existing [post-processing library](../post-processing/INDEX.md).

1. Establish pipeline/renderer, 2D/3D, perspective/orthographic, target display/API, camera stack, UI and accessibility options. Choose a neutral reference scene and gameplay viewing size.
2. Decompose the request into **scene prerequisites**, **persistent look**, **lens treatment**, **temporary feedback** and **presentation/UI**. Dark fantasy needs lighting/material contrast and readable composition before a cool grade or vignette.
3. Use supported built-in overrides for ordinary bloom, grading, lens and focus. Use a Fullscreen Graph/HLSL pass for image math the overrides cannot express. Geometry/materials/particles supply silhouettes, hidden objects, local lighting and world volumes that an image alone does not contain.
4. Define each custom effect's input, units, coordinate space, mask, injection point, alpha/output domain, parameters and neutral endpoint. [Pipeline setup](pipeline-setup.md), [composition](composition.md).
5. Add one cue at a time: neutral exposure/white balance → tonal separation → palette → restrained glow/lens → contextual feedback. This is a tuning workflow; Unity's actual pass order is [fixed by the pipeline](../post-processing/urp-post-pipeline.md), not by the order of override entries in a profile.
6. Expose bounded artist controls and gameplay envelopes. Separate base/environment/feedback profiles so temporary effects can restore cleanly. [Volumes](volumes.md), [runtime](runtime-volumes.md).
7. Check gameplay readability, UI, bright/dark scenes, transitions, pause/retrigger and neutral/full endpoints. Compile, render and inspect the actual camera path; document device gaps. [Validation](validation.md).

Use only a matching [recipe family](../post-processing-recipes/INDEX.md), then its required blocks. Do not start every authoring task with the entire performance checklist or load unrelated styles. Suggested values are artistic starts, not universal presets or measured acceptance.

Examples: damage = timed vignette + directional mask + tint; underwater = water-ray absorption + subtle distortion + local grade; shockwave = projected center + expanding ring + masked UV offset. The same blocks can form new effects. [Masks](masks-inputs.md), [distortion](distortion.md), [effect lifetime](effect-lifecycles.md).

Sources: [6.7 add post-processing](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/add-post-processing), [existing pipeline](../post-processing/urp-post-pipeline.md).
