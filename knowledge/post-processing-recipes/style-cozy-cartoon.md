# PPA-25: Cozy, pastel, vibrant cartoon, anime and comic

Follow [conventions](conventions.md). Goal: clean stylization with readable silhouettes/text. Asset palette, shape language, material/toon lighting and scene composition are prerequisites; a final image filter cannot replace them.

**Artistic start:** stable Neutral/AgX/selected tone response, small exposure adjustment only after lighting, White Balance within ±10, Contrast 0–10 and restrained Bloom. Pastel usually reduces selected saturation/contrast; vibrant cartoon preserves intentional color separation, not a universal +100 Saturation. These are exploration suggestions.

| Variation | Palette / tone / recommended cues |
| --- | --- |
| Cozy | Warm motivated lighting/materials, soft yet distinct values; readable shadows and gentle highlights; mild warm grade/glow, little or no blur/aberration |
| Pastel | Authored lower-chroma palette and light value design; avoid merely lifting blacks until forms disappear; smooth roll-off, restrained saturation/curves and subtle paper/diffusion if requested |
| Vibrant cartoon | Broad designed colors and clean shapes; preserve saturated highlight behavior and neutral outlines; selective grade, optional bloom, no compulsory film damage |
| Anime | Material/face/hair shadow/highlight control, deliberate line/sky palettes; limited additional grade, stable highlights; selective ink/color steps rather than global posterization of every texture/UI |
| Comic/manga | Authored lighting/value blocks and inks; halftone/hatching/paper/outline by style, coherent cell/stroke scale; grayscale channel mix for manga if intended |

For illustration use [halftone/hatching/filter construction](illustration.md); material-aligned strokes require UV/direction data rather than screen anchoring. Pixel art is [another camera/palette contract](pixel-palette.md). Sharpening is not a substitute for correct line/filter resolution.

Use a supported numeric grade before adding optional custom styles. Graph/HLSL follows the same mask/ramp/edge blocks, with source scale/alpha and fixed built-in ordering respected. Runtime animates profile blends/envelopes, not frame-random palette values. Keep UI sharp or intentionally included according to art direction.

Low: authored palette/toon materials + simple grade; richer: directional illustration, explicit semantic masks and style-specific compositing. Verify small characters, outlines at distance, bright UI/emissives, grayscale readability and camera pans. Oversaturated flats or unstable ink often indicate tone/domain/grid problems, not too little effect strength. [Existing per-pixel/screen-space guidance](../post-processing/per-pixel-effects.md).

Sources: [Ilett hatching study](https://danielilett.com/2020-10-09-tut5-11-urp-mystery-dungeon/), [Unity grade tools](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list).
