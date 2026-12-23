# PPA-01: Cinematic bloom, diffusion, halation and streaks

Follow [conventions](conventions.md). Goal: bright-light spread and lens/film character while retaining subject contrast. Needs HDR scene radiance, a defined tone/exposure path, optional dirt/mask and separate normalized filter targets. Use [built-in bloom/flares](../post-processing-authoring/builtin-bloom-flares.md) before writing a replacement.

**Controls:** `_GlowStrength` >=0, `_RadiusPixels` >=0, `_Threshold` in declared domain, `_HalationColor`, `_DirtTexture`, `_StreakAxis` and aspect/width. Artistic start: glow 0.1–0.3, moderate spread; optional halation much lower than base bloom. Real scene highlights/emission supply the input; glow doesn't illuminate nearby geometry.

**Graph/custom flow:** scene color → declared bright/luminance soft-threshold → normalized downsample/blur → add scaled glow to original **before tone mapping**. For diffusion blend a broadly filtered image rather than only bright extraction; contrast reduces unless the composition compensates deliberately. HLSL sampling/weights follow [spatial filters](../post-processing-authoring/spatial-filters.md) and [existing bloom algorithms](../post-processing/bloom.md).

**Anamorphic/streak:** directional blur/anisotropic pyramid with explicit axis and source dimensions; the same isotropic kernel at a different intensity is not an anamorphic simulation. Screen-space flare/streak source can reuse supported flare controls. Lens dirt modulates the glow in lens-fixed coordinates. Halation adds a masked warm/red halo around high-exposure boundaries; distinguish this art approximation from a measured film-stock spectral model.

**Selective bloom:** identity/emission mask → bright-source branch → blur; preserve the full original image for composite. A brightness threshold alone cannot exclude another equally bright object/UI. Move sharp UI later or use an owned source/mask path. [Camera/UI](../post-processing-authoring/camera-ui.md).

Low route: built-in Bloom plus restrained dirt; richer: designed directional/halation layers and explicit masks. Runtime drives a dedicated strength/envelope rather than changing the project's base grade on each event. Avoid multiple glows washing out the same text/highlight.

Verify a constant/impulse source, tiny bright points in motion, saturated lights, edge-of-screen highlights, exposure changes and UI. Huge haze suggests threshold/source brightness or repeated processing; hard cut highlights need domain/format fixes before more glow. [Existing filters](../post-processing/downsample-upsample-filters.md).

Sources: [6.7 Bloom](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom), [physically based bloom study](https://learnopengl.com/Guest-Articles/2022/Phys.-Based-Bloom) (technique reference, not a Unity API).
