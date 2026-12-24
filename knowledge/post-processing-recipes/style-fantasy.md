# Looks: dark fantasy, high fantasy, dreamlike

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Dark fantasy
Cold steel shadows against amber fire, muted greens, heavy sky, far shapes lost in mist.
```csharp
look.Scene(sun: "#A9BCD6", intensity: 0.9f, ambient: "#46536A", fog: "#56657A", density: 0.022f, sky: 0.45f);
look.Tone(ACES, exposure: 0.1f, temperature: -12, tint: 0, contrast: 14, saturation: -8);
look.Mixer((92, 10, -2), (10, 88, 2), (4, 40, 52));
look.Split("#617D99", "#A3855C");
look.SaturateHues((0, .62f), (.08f, .72f), (.17f, .42f), (.30f, .22f), (.5f, .35f), (.61f, .34f), (.75f, .4f));
look.Glow(threshold: 1, intensity: 0.8f, scatter: 0.7f, tint: "#FFB36B");
look.Edges(0.36f, 0.45f);
```
- Own trait: fire is the only warm thing. The Mixer line takes blue out of the sky.
- Must stay readable: path, enemy outline against the mist, faces near the fire.
- Too dark: exposure up in steps of 0.2, not contrast down. Muddy: contrast +6. Looks like horror: more amber in the highlights, less green.

## High fantasy
Golden light, violet-blue shadows, rich greens, a sky that glows at the horizon.
```csharp
look.Scene(sun: "#FFE2A6", intensity: 2, ambient: "#7484B4", fog: "#C4D4F0", density: 0.008f);
look.Tone(Neutral, exposure: 0.3f, temperature: 6, tint: 3, contrast: 12, saturation: 20);
look.Split("#7074A6", "#A68F63", -10);
look.SaturateHues((0, .42f), (.12f, .55f), (.3f, .58f), (.61f, .62f), (.8f, .55f));
look.Glow(threshold: 0.9f, intensity: 0.7f, scatter: 0.75f, tint: "#FFE3A8");
look.Edges(0.2f, 0.6f, "#2A2050");
```
- Own trait: shadows are violet, never gray.
- Must stay readable: skin and signs; check that grass is not neon.
- Too sweet: saturation 10. Washed out: glow threshold 1.1.

## Dreamlike
Pastel air, mint grass, lavender shadows, glow over everything, corners dissolving into light.
```csharp
look.Scene(sun: "#FFE9F2", intensity: 1.5f, ambient: "#9C94B8", fog: "#E4D8F2", density: 0.02f, sky: 1.1f);
look.Tone(Neutral, exposure: 0.2f, temperature: 2, tint: 6, contrast: -16, saturation: 14);
look.Regions(("#EDDEFF", .05f), ("#FFF2FA", .02f), ("#FFF7F2", .03f));
look.ShiftHues((0, .485f), (.09f, .49f), (.12f, .52f), (.17f, .64f), (.32f, .67f), (.5f, .55f), (.61f, .57f), (.75f, .53f));
look.Glow(threshold: 0.3f, intensity: 0.6f, scatter: 0.8f, tint: "#FFDEEB");
look.Edges(0.3f, 0.55f, "#E9D4FF", light: 1.7f);
```
- Own trait: bright corners (vignette color above 1) instead of dark ones.
- Must stay readable: the hero. Blur only what is far: `look.Focus(5.5f, 70, 2.2f)`.
- White sheet: threshold 0.6 or fog 0.01. Gray instead of pastel: saturation +10.

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
