# Glow, halos, streaks, light that looks bright

Unity 6.7 / URP 17.7. A screen cannot show "very bright"; the glow around a light tells the eye. The light itself should be nearly white, the glow carries its color.

**Why a flame or a neon tube looks gray or pale**

| Emission (brightest channel) | What the camera sees |
| --- | --- |
| 1 | a painted surface, no glow |
| 2 to 3 | keeps its color, soft glow: crystals, screens, neon |
| 5 to 8 | center turns white: right for flames and lamps, wrong for colored neon |
| 20 and more | sun, welding, lightning |

A white center without colored glow looks gray. So for flames: Bloom **Tint** in the light's color, threshold 1, intensity 0.6 to 1, scatter 0.7, plus a real light next to the flame that colors the wall. A flame that is one bright ellipse stays a bright ellipse: give it a [flame particle](../particle-recipes/INDEX.md).

| Look | Bloom: threshold / intensity / scatter |
| --- | --- |
| Clean, modern | 1.1 / 0.25 / 0.55 |
| Film | 1 / 0.4 / 0.65 |
| Fantasy, neon | 0.9 / 0.8 to 1 / 0.72 |
| Dream, haze | 0.3 / 0.6 / 0.8, contrast -16 |
| Holy light, heat stroke | 0.6 / 1.5 / 0.85, one to two seconds only |

- HDR must be on in the URP Asset, or nothing is above 1.
- Everything glows, picture milky: threshold up first, then intensity down.
- White walls glow: exposure of the scene too high; lower the sun, not the bloom.

**Streaks** (anamorphic): Volume override **Screen Space Lens Flare**, Intensity 0.3, the four flare intensities 0.2, **Streaks Intensity 0.6** (starts at 0), Streaks Length 0.7, Threshold 0.5. It uses the bloom picture: with Bloom at 0 it still runs, but then shows glow at the flare's intensity.

**Sun or lamp with ghosts**: component Lens Flare (SRP) on the light: [set-up](../authoring/post-processing-grading.md). One flare per picture; it says "camera", so not in first person without a helmet.

**Halation** (film: red halo around bright edges): Bloom Tint `#FF8A5A`, threshold 1.2, scatter 0.5, intensity 0.5. It replaces the normal glow; Unity has one bloom.

**Only some objects glow**: emission above the threshold for them, everything else below 1. If white clouds or snow glow too, raise the threshold to 1.5 and the emission with it.

**Pulse**: `1 + 0.25 * sin(t * 2)` on the emission of the object, never on the bloom: the whole scene would pulse.
