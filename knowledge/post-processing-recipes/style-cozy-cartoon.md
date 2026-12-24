# Looks: cozy, vibrant cartoon

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Cozy
Golden hour: soft light, rosy shadows, lush warm greens, gentle glow, no black corners. Also the answer to "warmer and more inviting".
```csharp
look.Scene(sun: "#FFD3A0", intensity: 1.9f, ambient: "#8C84A0", fog: "#F3D9C0", density: 0.009f, sky: 1.5f);
look.Tone(Neutral, exposure: 0.35f, temperature: 6, tint: 5, contrast: 6, saturation: 12);
look.Split("#867A88", "#9C8868");
look.Regions(("#FFF0E6", .01f), ("#FFF8EE", 0), ("#FFF2DB", 0));
look.ShiftHues((0, .5f), (.10f, .49f), (.15f, .55f), (.24f, .55f), (.33f, .52f), (.45f, .5f), (.8f, .5f));
look.SaturateHues((0, .42f), (.1f, .48f), (.25f, .56f), (.5f, .5f), (.61f, .62f), (.8f, .5f));
look.Glow(threshold: 0.8f, intensity: 0.55f, scatter: 0.72f, tint: "#FFC280");
look.Edges(0.22f, 0.6f, "#7A381A");
```
- Own trait: shadows are rosy, not gray; that is what separates cozy from a normal sunset.
- Must stay readable: blue and white things, so that the picture does not turn into one orange.
- Gray sky, brown grass: the warmth sits in the temperature; lower it and color the sun instead. Dull: sun intensity up, not saturation.
- **Cozy at night**: sun "#6F86C0" at 0.4, ambient "#4A4660", sky 0.2; the warm part comes from windows and lamps with range 4 to 8 m.

## Vibrant cartoon
Clean, bright, saturated; colors separate shapes; nothing that looks like a camera.
```csharp
look.Scene(sun: "#FFF4DC", intensity: 1.9f, ambient: "#93A6D0", fog: "#BFE0FF", density: 0.006f, sky: 1.15f);
look.Tone(Neutral, exposure: 0.45f, temperature: 2, tint: 2, contrast: 14, saturation: 34);
look.Split("#7478A0", "#8A8270");
look.SaturateHues((0, .4f), (.1f, .52f), (.25f, .62f), (.4f, .55f), (.61f, .6f), (.8f, .55f));
look.Glow(threshold: 1.1f, intensity: 0.3f, scatter: 0.6f, tint: "#FFFFFF");
```
- Own trait: colored (violet-blue) shadows, no vignette, no grain, no fringes, no blur.
- Must stay readable: player and enemy need different hues; saturation alone does not separate them.
- Neon grass: lower the .25 key to .5. Flat: contrast 20.
- The style lives in models and toon materials; the grade only cleans up.

**Pastel**: Vibrant cartoon with contrast -8, saturation 6, `Regions(("#E8E4FF", .04f), ("#FFF6F2", .02f), ("#FFFFFF", 0))`. **Anime**: Vibrant cartoon with [ink lines](screen-styles.md), a painted sky and two hard light steps in the material. **Comic**: add [halftone](screen-styles.md).

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
