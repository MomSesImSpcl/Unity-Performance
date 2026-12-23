# Vignette, grain, color fringes, lens distortion

Unity 6.7 / URP 17.7. Small cues that hold a look together. One or two of them, never all.

| Override | Start | What it says | Watch out |
| --- | --- | --- | --- |
| **Vignette** | Intensity 0.3, Smoothness 0.45 | attention to the middle, night, danger | below 0.2 invisible; graded afterwards, so its color changes with saturation |
| **Film Grain** | Medium or Thin type, 0.2 to 0.3, Response 0.8 | film, age, unrest; hides color steps | 0.03 is invisible; Response 0.8 keeps bright areas clean |
| **Chromatic Aberration** | 0.2; events 0.5 to 1 | cheap lens, dizzy, hit, digital | nothing in the middle, 20 pixels at the border at 0.2; colored lines on text |
| **Lens Distortion** | -0.2 to -0.3 (barrel), Scale 1.05 | helmet, camera, drunk | shows black or stretched borders without Scale |
| **Panini Projection** | Distance 0.5, Crop To Fit 1 | straightens people at the border of wide views | only above 70 degrees field of view, perspective |

**Vignette that is not a black ring**
- Color of the shadows (dark violet, blue-green) instead of black: the border sinks into the scene.
- White corners for dreams: color above 1 (`look.Edges(0.3f, 0.6f, "#FFF2E0", 1.6f)`).
- Center on the hero: `center.Override(viewport position)`; Rounded for a scope.
- The Edges are where enemies come from: keep it under 0.35 in play.

**Grain that looks like film**: moves by itself; more in dark areas; at 4K a bigger type (Medium instead of Thin), or it disappears. Custom type: texture without sRGB, value in alpha, 0.5 = no change.

**Fringes** split the scene, not the bloom. For a hit: 0.7 down to 0 in 0.25 s. As a permanent value above 0.25 players think their screen is broken.

**Distortion as an event**: Lens Distortion as a slow sine of ±0.12 for poison, 0.4 for 0.1 s for an impact. X and Y Multiplier 0 switches an axis off. The UI on an Overlay canvas stays straight, so a crosshair no longer points exactly where the shot goes at the border; in the middle it still does.

**Not visible in the Scene view**: Lens Distortion and Panini. **Dithering** on the camera is no lens effect, but do it always: it removes rings in skies and vignettes.

Scratches, dust, light leaks: [film](../post-processing-recipes/cinema-film.md). Drops and dirt: [lens weather](../post-processing-recipes/environment-lens-weather.md). CRT and tape: [screen styles](../post-processing-recipes/screen-styles.md). Offer players a switch for fringes, distortion and grain: [comfort](accessibility.md).

Sources: URP 17.7 `UberPost.shader`, `UberPostProcessPass.cs`; core `Color.hlsl`.
