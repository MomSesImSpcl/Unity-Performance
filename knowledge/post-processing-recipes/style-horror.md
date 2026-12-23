# Looks: horror, wasteland

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Horror
Sick green gloom in which only blood red keeps its color. Light exists only around lamps.
```csharp
look.Scene(sun: "#9DB8AE", intensity: 0.45f, ambient: "#2C3833", fog: "#2F3D38", density: 0.035f, sky: 0.2f);
look.Tone(ACES, exposure: 0.35f, temperature: -8, tint: -28, contrast: 20, saturation: -12);
look.Mixer((92, 5, -6), (20, 82, -4), (16, 40, 24));
look.Split("#5C8773", "#7D9166", -10);
look.SaturateHues((0, 1), (.05f, .75f), (.12f, .35f), (.33f, .36f), (.48f, .16f), (.65f, .12f), (.9f, .7f));
look.Glow(threshold: 1.1f, intensity: 0.5f, scatter: 0.65f, tint: "#E2FFB8");
look.Edges(0.42f, 0.5f);
look.Grain(FilmGrainLookup.Medium3, 0.3f, 0.5f);
look.Fringes(0.2f);
```
- Own trait: red is the only color; use it for things that matter.
- Must stay readable: the way out, the enemy's shape, anything the player can pick up. Light them; do not raise the exposure for them.
- Too dark on a normal monitor: ambient "#3A4842" first, then exposure +0.2. Not scary, only green: tint -14 and a darker sun.
- Rules of taste: fear comes from what is hidden and from sound; keep strong changes ([glitch](glitch.md), [status](gameplay-status.md)) for single moments.

## Wasteland
Bleached, dusty, exhausted: hard contrast, little color, hot pale sky. Also for dystopian cities.
```csharp
look.Scene(sun: "#FFF0CF", intensity: 2.2f, ambient: "#6E6A5C", fog: "#B5A98A", density: 0.02f, sky: 1.15f);
look.Tone(ACES, exposure: 0.2f, temperature: 10, tint: -4, contrast: 26, saturation: -42);
look.Mixer((90, 12, -2), (12, 86, 2), (10, 40, 44));
look.Split("#6E7A72", "#A08F66", 10);
look.Glow(threshold: 0.9f, intensity: 0.35f, scatter: 0.75f, tint: "#FFF0C8");
look.Edges(0.32f, 0.45f, "#1E1810");
look.Grain(FilmGrainLookup.Thin2, 0.3f, 0.7f);
```
- Own trait: silver-like contrast with almost no color (bleach bypass).
- Must stay readable: warning colors; keep one hue with `SaturateHues` when signs need it.
- Too brown: temperature 0. Sky a white hole: sky 0.9.

**Abandoned place**: Wasteland with ambient "#5C6A66", temperature -6, saturation -28 and light shafts through openings. **Paranoia**: a normal look for most of the time; change one thing for a few seconds, for example `Fringes(0.6f)` with a slow vignette pulse.

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
