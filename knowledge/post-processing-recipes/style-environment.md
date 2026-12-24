# Looks: desert, arctic, toxic

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay. Underwater has [its own page](environment-underwater.md).

## Desert
Scorching sun through dust: everything drifts to sand and ochre, far shapes dissolve.
```csharp
look.Scene(sun: "#FFE3B0", intensity: 2.6f, ambient: "#A39A96", fog: "#EBD3AA", density: 0.014f, sky: 1.6f);
look.Tone(Neutral, exposure: 0.25f, temperature: 12, tint: 2, contrast: 18, saturation: 8);
look.Split("#8A7A76", "#A38F62");
look.ShiftHues((0, .52f), (.09f, .49f), (.15f, .44f), (.22f, .38f), (.32f, .31f), (.45f, .47f), (.61f, .47f), (.8f, .5f));
look.SaturateHues((0, .42f), (.08f, .5f), (.16f, .42f), (.3f, .3f), (.5f, .4f), (.61f, .48f), (.8f, .4f));
look.Glow(threshold: 0.8f, intensity: 0.4f, scatter: 0.8f, tint: "#FFD9A0");
look.Edges(0.22f, 0.5f, "#8C5A2A");
```
- Own trait: a pale turquoise sky over sand; every green turns to ochre.
- Must stay readable: water, plants and other goals; they are the only cool spots.
- One yellow wash, gray sky: temperature lower, not higher; the sand color comes from sun and fog. Heat haze: [distortion](../post-processing-authoring/distortion.md) near the ground only.

## Arctic
Ice light: greens bleached to frost, blue shadows, corners bright as snow glare.
```csharp
look.Scene(sun: "#F2F8FF", intensity: 1.7f, ambient: "#93AAC8", fog: "#DCEBF8", density: 0.018f, sky: 1.15f);
look.Tone(Neutral, exposure: 0.35f, temperature: -36, tint: -2, contrast: 14, saturation: -24);
look.Mixer((84, 20, -2), (4, 92, 4), (5, 32, 66));
look.Regions(("#CCEBFF", .02f), ("#EDFAFF", .02f), ("#FFFFFF", .02f));
look.SaturateHues((0, .56f), (.06f, .30f), (.15f, .04f), (.45f, .08f), (.52f, .35f), (.6f, .46f), (.75f, .4f));
look.Glow(threshold: 0.7f, intensity: 0.4f, scatter: 0.75f, tint: "#CCEBFF");
look.Edges(0.3f, 0.5f, "#AAD5FF", light: 2);
```
- Own trait: snow itself. A grade cannot add it: white ground and falling flakes do most of the work.
- Must stay readable: white on white. If shapes vanish, exposure -0.3 and contrast 24.
- Only a blue filter: temperature -20, keep the pale highlights.

## Toxic
Yellow-green air, dirty shadows, a warning color that glows.
```csharp
look.Scene(sun: "#D8E07A", intensity: 1.1f, ambient: "#4C5638", fog: "#7E8A48", density: 0.032f, sky: 0);
look.Tone(ACES, exposure: 0.3f, temperature: 12, tint: -20, contrast: 18, saturation: 0);
look.Split("#6A6480", "#94A04C", -10);
look.SaturateHues((0, .5f), (.1f, .5f), (.22f, .45f), (.33f, .4f), (.5f, .35f), (.61f, .25f), (.8f, .5f));
look.Glow(threshold: 0.9f, intensity: 0.6f, scatter: 0.75f, tint: "#D6FF6A");
look.Edges(0.34f, 0.5f, "#1C2208");
```
- Own trait: violet in the shadows makes the green look poisonous instead of leafy.
- Must stay readable: safe ground against poison; use a shape or a sign as well as the color.
- Looks like horror: more fog light, less contrast. As a zone, use a local Volume and [local fog](environment-fog.md).

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
