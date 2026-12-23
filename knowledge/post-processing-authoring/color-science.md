# Color domains, exposure and display intent

Unity 6.7. State working primaries/white point, transfer function, scene/display reference and numeric range. “Linear” describes a transfer relationship; it does not identify a complete color space. HDR rendering and HDR display output are different settings.

**Scene-referred:** lighting/material radiance may exceed 1. Exposure multiplication is `color*exp2(stops)`. A +1 stop multiplies linear radiance by 2, not by an additive RGB offset. Decode color art once; normal/depth/mask/flow/index textures are data. Numeric masks must not receive accidental sRGB decoding.

**Picture formation:** a display/view transform maps scene values into the destination range/gamut and forms highlight/shadow appearance. Merely applying inverse gamma is not a full scene-to-display transform. Tone mapping, gamut handling and output encoding have distinct roles. Unity's ACES option is its implementation/approximation, not proof of an entire ACES/OCIO production pipeline. [Tone mapping](tone-exposure.md).

**Art direction:** palette harmony, warm/cool separation, luminance hierarchy and skin/subject readability depend on lighting/materials as well as grade. White balance can neutralize an unwanted cast or deliberately warm/cool the picture. Do not repair every scene-lighting error with a global tint that also recolors UI, neutrals and highlights.

**Contrast:** compare subject/background luminance and tonal shapes at gameplay size; saturation alone cannot preserve a silhouette. Check grayscale, dark adaptation and bright emitters. Deliberate crushed blacks can suit a scene but should not erase navigation, enemies or text. [Grading workflow](grading-workflow.md), [accessibility](accessibility.md).

**Domain choices:** light scattering/bloom generally belongs before display formation; a display-overlay graphic may belong later. Color Lookup has its own URP transform/encoding contract, not arbitrary HDR log data in any PNG. [LUT authoring](lut-authoring.md). Do not apply a second tone mapper or gamma conversion because a custom pass “looks wrong.” Inspect the input/output domain first.

For SDR inspect neutral ramps, saturated emissive ramps and near-black detail; for HDR also paper white, display peak/black, UI brightness and actual HDR-output path. A screenshot on an SDR viewer does not validate PQ/scRGB presentation. Grade through the selected view transform throughout development, with a neutral reference and fixed exposure for comparisons.

Sources: [Brejon color management](https://chrisbrejon.com/cg-cinematography/chapter-1-color-management/), [picture formation](https://chrisbrejon.com/articles/what-makes-a-good-picture-formation/), [existing Unity color pipeline](../post-processing/color-grading-tonemapping.md).
