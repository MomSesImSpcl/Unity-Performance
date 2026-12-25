# Lamp shadows get blocky, blurry or vanish: the shadow atlas

Unity 6.7 / URP 17.7. Open when shadows of torches, lamps or spotlights are pixelated, missing on some objects, or change while walking. All shadows of additional lights share one square texture; the sun has its own. A spot light takes 1 tile, a point light 6.

**The usual cause**: every light starts on tier High (1024) and the atlas is 2048, so **one** point light already shrinks to 512 per face.

| Atlas | 1024 tiles | 512 tiles | 256 tiles |
| --- | --- | --- | --- |
| 2048 | 4 | 16 (2 point lights) | 64 (10) |
| 4096 | 16 (2 point lights) | 64 (10) | 256 (42) |

For equal tiers only. With mixed tiers read the console instead.

**When it does not fit** URP halves the tiles of **all** lights until they fit. At 8 px (hard) or 16 px (soft) it removes lights, first the lowest **requested** tier, then soft before hard, then the farthest. So a near, important lamp on Low loses its shadow first. The number of tiles is limited too: 256 on desktop, 32 on mobile, WebGPU and OpenGL (5 point lights).

| Console | Meaning |
| --- | --- |
| "Reduced additional punctual light shadows resolution by N …" (plain log, easy to miss) | all lamp shadows are N times coarser |
| "Too many additional punctual lights shadows to look good, URP removed N shadow maps …" | lamps lost their shadow |

Each is printed once per configuration.

**Fix, in this order:**

1. Fewer shadows: Shadow Type None on lamps whose shadow nobody notices. Strength 0 also frees the tiles; a lamp without casters in range still takes them.
2. Spot instead of point.
3. Tier Low or Medium for small or far lamps, High for the important ones (Light > Shadows > Resolution, or `additionalLightsShadowResolutionTier`, which throws outside Play mode).
4. A larger atlas (`additionalLightsShadowmapResolution`). It costs memory, not draws: 2048 is 8 MiB, 4096 32 MiB at 16 bit; URP trims the texture to what is used.

Shadows that change while walking: the set of visible lights changes and with it the shared factor. Choose tiers and atlas for the worst view, and keep the order of priority stable.

If the draws are the problem and not the sharpness, see [casters](shadow-casters.md). Detached or striped shadows: [bias](shadow-bias-precision.md).

Sources: AdditionalLightsShadowAtlasLayout.cs, AdditionalLightsShadowCasterPass.cs, ShadowUtils.cs; [Unity resolution](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadow-resolution-urp)
