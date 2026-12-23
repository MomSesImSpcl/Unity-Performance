# PPA-03: Film texture, scratches, leaks and lens surfaces

Follow [conventions](conventions.md). Goal: photographic/aged presentation or deliberate story feedback. Inputs: color image, optional grain/scratch/leak/drop masks and stable lens-space UV. Grade/film response and surface contamination are distinct layers.

**Controls:** `_GrainStrength`, `_ScratchStrength`, `_LeakColor`, `_LeakEnvelope`, `_FlickerAmount`, `_Phase`, `_LensNormal`, `_BlurMask`. Artistic starts: grain 0.03, subtle exposure variation within ±0.05 stop; stronger flicker is a deliberate user-adjustable effect, not a required film look. Use supported Film Grain Type/Intensity/Response where suitable.

**Graph:** source → chosen [grade/tone path](../post-processing-authoring/tone-exposure.md); lens-fixed noise/scratches → mask × intensity → controlled blend/add; leak texture × HDR/tinted envelope → composite in the declared scene/display domain. HLSL uses sampled/independently generated fields with a stable event seed. Scratches are sparse elongated masks, not full-strength white noise across text.

**Flicker:** bounded low-frequency exposure/brightness variation with specified time base; don't randomly reroll intensity per pixel/frame. Grain is a high-frequency texture/photographic cue; it can be monochrome or colored by art direction. A display-encoded overlay and scene-radiance addition behave differently under tone mapping. Preserve original alpha.

**Condensation/droplets/frost:** lens-fixed mask/normal → local UV distortion plus masked blur/tint, with border handling and drainage/growth envelope. Use [weather lens recipe](environment-lens-weather.md) for spatial construction. A camera overlay cannot accumulate actual snow on world geometry or scatter light through physical glass.

Low route: built-in grain/vignette plus an authored leak overlay; richer: masked multi-scale texture, local blur/refraction and controlled exposure envelope. Runtime owns noise/mask assets and effect lifetime; don't regenerate textures/materials every frame just to shift phase. Film halation/diffusion is [a separate glow design](cinema-glow.md).

Verify dark/bright scenes, uniform gradients, paused/replayed clocks, text, multiple resolutions and rapid repeated events. Grain isn't a cure for upstream banding; flicker/glare can undermine readability/comfort. [Accessibility](../post-processing-authoring/accessibility.md), [existing per-pixel rules](../post-processing/per-pixel-effects.md).

Sources: [6.7 Film Grain](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/film-grain), [color/picture formation](https://chrisbrejon.com/articles/what-makes-a-good-picture-formation/).
