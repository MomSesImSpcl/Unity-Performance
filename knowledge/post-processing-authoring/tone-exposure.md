# Tone mapper, physical exposure and HDR presentation

Unity 6.7 / URP 17.7. Pick display intent early; compare scene-linear light values, formed display image and final output encoding separately. [Color domain](color-science.md).

| URP mode | Intended choice |
| --- | --- |
| None | Deliberate no-tonemap path; values beyond display range still need valid presentation handling |
| Neutral | Range reduction with relatively restrained hue/saturation change; useful starting point for custom grading |
| ACES | Unity's filmic ACES approximation and its grading-space behavior; more contrast and possible hue/saturation shifts, not a whole external ACES pipeline |
| AgX | Filmic bright-color handling with highlight desaturation/roll-off; Contrast and Mid Grey controls. Source defaults 1.193 and 0.18 are **engine defaults**, not recommended artistic presets |

URP 6.7 AgX Contrast range 0.5–3, Mid Grey 0.1–0.3; its saturation is adjusted with grading tools, not an invented AgX saturation property. Tone mapper choice changes how every bright material/light looks; don't tune all materials under one and swap it casually later.

**Exposure paths:** URP's physical ExposureVolume supports Fixed exposure; Color Adjustments.Post Exposure is a grading-stage EV multiplier. It does not retroactively change earlier bloom/focus stages like changing the scene's radiance/camera exposure. Auto-adaptation is not a stock URP histogram override just because HDRP has one. Use HDRP Exposure where appropriate or implement a custom metering/adaptation pipeline with declared units/range/time constants.

**Custom adaptation:** meter scene luminance with exclusions/percentile policy, derive a bounded target exposure and smoothly adapt using `1-exp(-dt/tau)` for positive tau. Separate brighten/darken speeds if desired; reset/hold on cuts and menu states. A mean of final tonemapped RGB is not a physically defined exposure meter. [Compute](compute.md), [temporal state](temporal-history.md).

**HDR output:** paper white, display peak/black, gamut mapping and PQ/scRGB conversion belong to the selected output path. Test actual display calibration; do not infer HDR correctness from an SDR PNG. URP custom passes at/after post need the versioned HDR-output conversion contract; prefer pre-post insertion for scene effects. [Existing output rules](../post-processing/custom-postfx-render-graph.md).

Artistic starts: fixed exposure under a known neutral reference, then ±0.5 EV exploratory adjustments and measured display calibration where relevant. Check bright saturated ramps for smooth roll-off, shadow detail and UI brightness. A harsh flat highlight may be clipping/format/domain error; increasing bloom only spreads that damaged signal.

Sources: [Tonemapping](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list/tonemapping), installed 17.7 Tonemapping.cs/ExposureVolume.cs, [existing grading authority](../post-processing/color-grading-tonemapping.md).
