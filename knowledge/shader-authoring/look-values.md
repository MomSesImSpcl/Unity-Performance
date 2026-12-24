# Start values for a good look

Unity 6.7, linear color space, HDR, tone mapping on. These are artistic starts for the first render, not measured constants. Render, look, then change one value at a time: [render, look, fix](validation.md).

**Order of decisions**: silhouette → light and dark areas → main color → detail → motion → glow. If the picture does not read as a small gray thumbnail, more effects will not repair it.

**Subject against effect**
- Keep the subject and the effect apart in at least two of brightness, hue and pattern size. A brown figure on a busy red and green pattern disappears.
- Pattern behind the subject: full strength. Over the subject: 0.15 to 0.25. Over text: 0.
- One accent brighter than everything else. Two equal accents compete.
- A flat layer with hard edges (foam, sparks, joints) looks pasted on: soft edge, brightness varied by 20 % inside, lit like its surroundings. What shines also lights its neighbors and has a soft halo.

**Brightness (HDR multiplier on the color)**

| Use | Start |
| --- | --- |
| Flat UI and comic colors, UI highlights | at most 1; a white of 1.8 at panel alpha 0.5 still shows as almost white |
| Rim, veins, soft inner light | 1 to 2 |
| Thin hot line: burn edge, laser core | 3 to 6, a few pixels wide |
| Light that moves over bright metal | head 12 to 16, tail 2 to 3; a head of 4 passes for a reflection |
| White in the scene (fur, foam, letters) | 2 to 3 under Neutral tone mapping: 1 is shown as 0.82 (sRGB), 2 as 0.93, 3 as 0.97. Bloom threshold above that value |
| Large area | at most 1.5; higher values lose the color and turn white under bloom |

Hot things go from dark red over orange to pale yellow, only the core near white. A glow keeps its hue when the core is pale and the falloff is saturated: `color = lerp(hue, 1, core) * intensity`. A moving light needs a head and a tail: `exp(-distanceBehind * 8)` behind it, a short falloff in front, not a round dot.

**Metal base colors** (Metallic 1, linear, from the Metal Reflectance node): gold 1.000 0.766 0.336; copper 0.955 0.637 0.538; silver 0.972 0.960 0.915; aluminium 0.913 0.921 0.925; chromium 0.550 0.556 0.554. Smoothness: polished 0.9, brushed 0.6 to 0.7, worn 0.4. Rust and paint are Metallic 0. Metal shows its surroundings: without a reflection probe or sky it looks black.

**Pattern sizes on an object one unit wide**: 1 to 3 large shapes at full contrast, 6 to 12 medium shapes at half, 30 to 60 fine details at 0.1 to 0.2. Three layers of the same size look like noise. Fade a layer when one feature is smaller than about two pixels: `strength *= saturate(1 - fwidth(uv.x * frequency) * 2)`.

**Translucent shells** (jelly, bubble, ghost): thin where you look straight at it, dense at the edge: `alpha = lerp(0.12, 0.8, pow(1 - saturate(dot(N, V)), 2))`. Draw back faces first, then what is inside, then front faces.

**Motion**
- Idle pulse 0.3 to 0.6 per second with an uneven curve, for example a quick rise and a slow fall. A plain sine looks mechanical.
- Two scrolling layers with different direction, speed (0.03 and 0.05 UV per second) and scale hide the repetition.
- Hit flash 0.06 to 0.1 s. Shine sweep over a button 0.6 s, then 3 to 5 s pause. Dissolve 0.6 to 1.2 s.
- Give copies a random phase.

Sources: `com.unity.shadergraph` 17.7 `Metal-Reflectance-Node.md`; Core `Color.hlsl` (`NeutralTonemap`); render comparisons of twelve effects in 6000.7.1f1 with URP, bloom threshold 1 and Neutral tone mapping (subject contrast, white, moving light, translucent shell).
