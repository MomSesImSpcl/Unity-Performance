# From a wish to values

Unity 6.7 / URP 17.7. Open when someone describes a mood and no [recipe](../post-processing-recipes/INDEX.md) fits, or a look feels flat, dirty, too weak or like every other game.

**Decide six things, in this order**, and write them down before touching a slider:
1. **Light**: where is it bright, where dark? Strong looks have one clear answer. Sun color and height, ambient light, fog. This makes half of the look; grading a badly lit scene only tints it.
2. **Brightness plan**: hero, path and danger must differ from the background in brightness, not only in color. Check in gray (Saturation -100).
3. **Two colors**: one for shadows, one for light; warm against cold is the safe pair. A third, rare color belongs to the thing that matters.
4. **One own trait** nobody expects from the standard set: a sky without blue, violet shadows, only red stays, white corners. Without it all looks end up as "teal, orange, dark corners".
5. **One lens trait** at most: glow or grain or fringes or blur.
6. **What must stay readable**: name it, and check it in every picture.

**What one step really does** (gray 128 of 255, 1080p). Below "visible" nobody sees it; a look needs two or three clear values, not ten weak ones.

| Setting | Invisible | Visible | Strong |
| --- | --- | --- | --- |
| Post Exposure | 0.1 | 0.3 | 1 = twice as bright |
| Contrast | 5 | 15 | 30; blacks sink fast: 16 becomes 1 at +15 |
| Saturation | -5 | -20 | -50 |
| Temperature | 10 | 25 | 45; **cold works twice as strongly**: -12 equals +25 |
| Vignette | 0.1 | 0.25 to 0.3 | 0.45 |
| Bloom intensity at threshold 1 | 0.1 | 0.4 | 1; only if something is brighter than 1 |
| Film Grain | 0.05 | 0.2 | 0.5 |
| Chromatic Aberration | 0.05 | 0.2, only at the border | 0.6 |
| Fog density (squared) | 0.004 | 0.015 | 0.04 |
| Depth of Field | 50 mm f/5.6 at 5 m | 85 mm f/2.8 at 4 m | 135 mm f/2.8 |

**Words into values**

| Word | Move |
| --- | --- |
| cold, lonely | temperature -15 to -30, fog in the sky color, one warm lamp |
| warm, safe | low sun, temperature 15 to 25, shadows violet instead of black |
| dirty, sick | tint -15 to -30, saturation -25, yellow-green highlights |
| dreamy | bloom threshold 0.3, contrast -15, white vignette |
| brutal, hard | contrast 25, saturation -30, no bloom |
| rich, painted | saturation 15 to 25 on two hues only (Hue vs Sat), others down |
| old | blacks lifted, whites yellow, grain, one color channel weaker |
| expensive, clean | even light, white balance neutral, bloom 0.25, nothing else |

**Correct by symptom**
- Flat: contrast between light and shadow first (sun up, ambient down), then Contrast +10.
- Muddy: too many tints; take the shadow color back halfway.
- Too dark to play: exposure in steps of 0.2; do not remove the contrast.
- Tinted like a filter: skin, white and gray all have one color. Tint only shadows or only lights ([Split Toning](builtin-color-tools.md)).
- Looks like the last one: change the light and the own trait, not the strength.

Then [run it, render it, correct it](validation.md).
