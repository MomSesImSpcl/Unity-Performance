# Looks: vintage film, video tape, old consoles

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Vintage film
Worn print: faded blacks, brown cast with a rest of color, grain, soft edges.
```csharp
look.Tone(Neutral, exposure: 0.35f, temperature: 6, tint: 8, contrast: 20, saturation: -6);
look.Mixer((56, 43, 7), (20, 60, 6), (15, 26, 30));
look.Regions(("#FFE6CC", .03f), ("#FFFFFF", 0), ("#FFF2D9", -.06f));
look.Glow(threshold: 0.7f, intensity: 0.4f, scatter: 0.65f, tint: "#FFC285");
look.Edges(0.45f, 0.35f, "#1A0D05");
look.Grain(FilmGrainLookup.Large01, 0.4f, 0.3f);
look.Fringes(0.18f);
```
- Own trait: blacks are brown and never fully dark (the light value of the first region).
- Must stay readable: small text; keep the UI outside of the effect.
- Only sepia: Mixer closer to neutral, for example (75, 22, 3), (12, 76, 4), (10, 20, 55). Too clean: [scratches, dust and light leaks](cinema-film.md).
- **1920s**: Film noir from [cinematic](style-cinematic.md) with `Edges(0.55f, 0.3f)` and 16 to 18 pictures per second. **1970s**: saturation 4, temperature 16, `Split("#7A7060", "#A8864E")`.

## Video tape
Weak color that bleeds sideways, lifted blacks, tracking noise. Grade first, then the [VHS and CRT recipe](screen-styles.md):
```csharp
look.Tone(Neutral, exposure: 0.2f, temperature: -4, tint: 6, contrast: -6, saturation: -18);
look.Regions(("#EAE6FF", .05f), ("#FFFFFF", 0), ("#FFF6EE", -.04f));
look.Glow(threshold: 0.7f, intensity: 0.5f, scatter: 0.7f, tint: "#FFE9F4");
look.Fringes(0.45f);
```
- Own trait: brightness stays sharp, color does not.
- Too clean: the grade alone is only half; the lines and the color bleed carry the look.

## Old consoles and pixel art
The look comes from the assets and the resolution, not from a grade.

| Wish | What makes it |
| --- | --- |
| 32-bit console, wobbling polygons | low-poly models, point-filtered 64 to 128 px textures, render height 240, vertex snapping in the material, fog that ends at 20 to 40 m, [dither to 5 bits](screen-styles.md) |
| 16-bit pixel art | one pixel grid for all sprites, a fixed palette, nearest upscaling by whole numbers |
| Handheld with four colors | [palette](screen-styles.md) with four steps by brightness |
| Old monitor on top | [CRT](screen-styles.md) at output resolution, after the upscale |

Leave out bloom, grain and tone mapping when the palette must be exact: all three create new colors.

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
