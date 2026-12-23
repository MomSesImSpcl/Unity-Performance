# Use bloom, dirt and lens flares with visual intent

Unity 6.7 / URP 17.7. Enable camera/renderer post, compatible HDR setup and a visible Volume. Bloom spreads bright image energy; it does not light surrounding geometry. Scene emission, lighting and exposure establish the source first.

**Bloom:** Threshold is specified in gamma-space brightness by the Inspector; Intensity controls contribution; Scatter changes spread; Tint colors it; Clamp bounds input used for the bloom calculation. High Quality Filtering, Filter (Gaussian/Dual/Kawase), Downscale and Max Iterations alter its shape/stability. Judge tiny bright objects in motion, not only a still glow. Algorithms/cost stay in [existing bloom guidance](../post-processing/bloom.md).

Artistic start: Threshold around 1, Intensity 0.1–0.3, Scatter 0.5–0.7, then tune against actual scene values/tonemapper. These are suggestions. Installed Bloom.intensity is **MinFloatParameter >=0**, although the manual describes a 0–1 range; do not invent a hard maximum. A threshold of 0 can soften the whole image; this may suit diffusion but can reduce readability.

**Dirt:** supply a lens-fixed dirt texture and intensity to modulate bloom. It should respond to bright content, not look like mud painted onto every object. Keep text/reticles readable. Anamorphic streaks/halation require extra shape/color design; ordinary isotropic bloom is not automatically a lens/film simulation. [Cinematic glow recipe](../post-processing-recipes/cinema-glow.md).

**Two flare systems:** Lens Flare (SRP) component/data asset places designed elements relative to a specific source; Screen Space Lens Flare derives ghosts/streaks/warps from bright image areas and bloom filtering. Choose visibility/occlusion deliberately. Bloom settings affect the screen-space flare source. Some manual text demands nonzero Bloom intensity, but the 17.7 source/previous research schedules its pyramid for active screen-space flares even with bloom contribution zero; inspect effective state instead of relying on that sentence.

Use a designed bright source, small restrained ghost/streak strengths, then expose source/tint/envelope controls. Selective bloom needs identity/emission masks or a separate render path when luminance alone cannot isolate objects. Runtime animate a dedicated profile/flare state; fade to exact neutral and preserve build references.

Verify dark/bright backgrounds, offscreen/occluded source, emissive textures, exposure changes, camera motion and UI. Huge haze often means global brightness/threshold mismatch; no glow can mean absent HDR source, inactive override or unsupported active camera/renderer. [Setup](pipeline-setup.md), [existing flare/pipeline contract](../post-processing/urp-post-pipeline.md).

Sources: [Bloom reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/bloom), [screen-space flares](https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/lens-flares/lens-flare/post-processing-screen-space).
