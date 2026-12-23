# Looks: cozy, vibrant cartoon

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Cozy
Golden hour: soft light, rosy shadows, lush warm greens, gentle glow, no black corners. Also the answer to "warmer and more inviting".
```csharp
look.Scene(sun: "#FFC98C", intensity: 1.8f, ambient: "#8C7F86", fog: "#F0CFA8", density: 0.009f);
look.Tone(Neutral, exposure: 0.3f, temperature: 14, tint: 4, contrast: 6, saturation: 10);
look.Split("#917A70", "#9C856B");
look.Regions(("#FFEBDB", .01f), ("#FFF7EB", 0), ("#FFF2DB", 0));
look.ShiftHues((0, .502f), (.05f, .492f), (.10f, .487f), (.16f, .5f), (.24f, .55f), (.33f, .52f), (.45f, .5f), (.6f, .46f), (.8f, .5f));
look.Glow(threshold: 0.8f, intensity: 0.55f, scatter: 0.72f, tint: "#FFC280");
look.Edges(0.26f, 0.6f, "#7A381A");
```
- Own trait: shadows are warm too; that is what separates cozy from a normal sunset.
- Must stay readable: blue and white things, so that the picture does not turn into one orange.
- Too yellow: temperature 6. Dull: sun intensity up, not saturation.
- **Cozy at night**: sun "#6F86C0" at 0.4, ambient "#4A4660", sky 0.2; the warm part comes from windows and lamps with range 4 to 8 m.

## Vibrant cartoon
Clean, bright, saturated; colors separate shapes; nothing that looks like a camera.
```csharp
look.Scene(sun: "#FFF4DC", intensity: 1.9f, ambient: "#93A6D0", fog: "#BFE0FF", density: 0.006f, sky: 1.15f);
look.Tone(Neutral, exposure: 0.45f, temperature: 2, tint: 2, contrast: 14, saturation: 34);
look.Split("#7478A0", "#8A8270");
look.SaturateHues((0, .55f), (.1f, .6f), (.25f, .62f), (.4f, .55f), (.61f, .6f), (.8f, .55f));
look.Glow(threshold: 1.1f, intensity: 0.3f, scatter: 0.6f, tint: "#FFFFFF");
```
- Own trait: colored (violet-blue) shadows, no vignette, no grain, no fringes, no blur.
- Must stay readable: player and enemy need different hues; saturation alone does not separate them.
- Neon grass: lower the .25 key to .5. Flat: contrast 20.
- The style lives in models and toon materials; the grade only cleans up.

**Pastel**: Vibrant cartoon with contrast -8, saturation 6, `Regions(("#E8E4FF", .04f), ("#FFF6F2", .02f), ("#FFFFFF", 0))`. **Anime**: Vibrant cartoon with [ink lines](screen-styles.md), a painted sky and two hard light steps in the material. **Comic**: add [halftone](screen-styles.md).

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
