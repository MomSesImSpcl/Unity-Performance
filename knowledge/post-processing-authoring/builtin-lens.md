# Vignette, chromatic fringes, grain and lens geometry

Unity 6.7 / URP 17.7. Use matching Volume overrides with changed parameters enabled. These effects change the image globally unless masked/customized; keep semantic colors, text and camera comfort in view. [Camera/UI ownership](camera-ui.md).

| Override | Artist controls / use |
| --- | --- |
| Vignette | Color, Center (0.5,0.5 default center), Intensity, Smoothness and Rounded. Draw attention or indicate low health; off-center effects need a meaningful target |
| Chromatic Aberration | Intensity [0,1]. Simulates colored fringes; subtle peripheral use for lens flavor, short stronger envelope for deliberate feedback |
| Film Grain | Type/preset or Custom Texture, Intensity, Response. Higher Response reduces grain in bright regions. Choose grain scale/contrast at final output size |
| Lens Distortion | Signed Intensity, X/Y multipliers, Center, Scale. Barrel/pincushion-like warps; Scale crops invalid edges. Zero axis multiplier disables that axis |
| Panini Projection | Distance and Crop To Fit; intended for wide perspective fields of view, preserving selected line behavior. It is not orthographic correction or a general fisheye lens |

Suggested artistic starts: Vignette intensity 0.1/smoothness 0.4; grain 0.03; chromatic aberration 0.02; distortion 0 unless a deliberate lens cue is required. These are not measured defaults, comfort guarantees or a required cinematic stack. Increase one at a time.

**Interactions:** vignette can hide navigation/dark enemies; chromatic fringes alter UI/outline color; grain can mask slight final-output banding but cannot repair low-precision damage upstream; distortion and Panini crop the image and affect apparent UI alignment if UI is inside the pass. Cropping cannot recover offscreen data. [Existing per-pixel guidance](../post-processing/per-pixel-effects.md).

Animate feedback through bounded envelopes with exact neutral endpoints; film grain uses a defined temporal seed/phase, not an unconstrained intensity flicker. A stable display CRT mask and moving film grain are different texture meanings. [Film recipe](../post-processing-recipes/cinema-film.md), [CRT/VHS](../post-processing-recipes/crt-vhs.md).

Use custom masks when a direction/region should be affected, or a sharp UI/presentation layer later. HDRP/Built-In controls and injection order differ; do not copy override types across pipelines. Verify edges, aspect ratios, output resolutions, bright/dark content, moving text and accessibility intensity/off options. XR lens distortion is owned by the XR presentation system; arbitrary extra camera warps need deliberate device validation.

Sources: [effect reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [Vignette](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/vignette), [Panini](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/panini-projection).
