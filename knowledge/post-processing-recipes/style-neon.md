# Looks: cyberpunk, clean science fiction

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Cyberpunk
Night. Teal shadows, hot pink and cyan light, haze that catches the color.
```csharp
look.Scene(sun: "#6A7CFF", intensity: 0.5f, ambient: "#453B82", fog: "#3A2A6E", density: 0.025f, sky: 0.15f);
look.Tone(ACES, exposure: 0.45f, temperature: -14, tint: 10, contrast: 20, saturation: 18);
look.Split("#3873B8", "#C780AD", -6);
look.Regions(("#CCEBFF", 0), ("#FFE6FF", 0), ("#FFB4FF", 0));
look.ShiftHues((0, .44f), (.07f, .36f), (.17f, .33f), (.23f, .68f), (.35f, .66f), (.5f, .5f), (.58f, .47f), (.66f, .41f), (.75f, .46f), (.83f, .5f));
look.Glow(threshold: 0.9f, intensity: 1, scatter: 0.72f, tint: "#E09EFF");
look.Edges(0.36f, 0.45f, "#0D001F");
look.Fringes(0.3f);
```
- Own trait: warm lights turn pink. Remove `ShiftHues` when the scene already has pink and cyan lamps.
- Needs small, strong emitters (colored tubes 1.5 to 2, white lamps 5) and wet, smooth ground that mirrors them. Without lamps the picture is only dark violet.
- Must stay readable: skin, and red against pink. Rings in the sky: keep dithering on, and fog instead of a smooth empty sky.
- Too much of one color: saturation 8, fog closer to gray.

**Rain on the street**: smoothness 0.9 on the ground, [drops on the lens](environment-lens-weather.md).

## Clean science fiction
White rooms, cool gray, one cyan accent, no dirt.
```csharp
look.Scene(sun: "#EAF4FF", intensity: 1.9f, ambient: "#8E9DAE", fog: "#C9D8E6", density: 0.008f);
look.Tone(AgX, exposure: 0.55f, temperature: -14, tint: 0, contrast: 22, saturation: -22);
look.SaturateHues((0, .35f), (.12f, .25f), (.33f, .2f), (.5f, 1), (.58f, .85f), (.7f, .4f));
look.Glow(threshold: 1, intensity: 0.4f, scatter: 0.6f, tint: "#C8F2FF");
look.Edges(0.18f, 0.6f, "#0A1A2A");
```
- Own trait: cyan is the only strong color; use it for everything that can be used.
- Must stay readable: white objects on white walls; they need shadows, so keep the sun.
- Looks like winter: temperature -4. Milky: contrast 30.
- Displays and holograms are materials, not post: [scanner and vision modes](vision.md) are the full-screen part.

**Retro future**: Clean science fiction with temperature 14, `Split("#7A6E8C", "#B08A5A")`, saturation 6; screens get [CRT lines](screen-styles.md).

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
