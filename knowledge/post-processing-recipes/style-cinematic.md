# Looks: natural cinematic, teal and orange, film noir

Unity 6.7 / URP 17.7. How to run the code, and the Inspector names: [conventions](conventions.md). `Scene` changes light and fog; leave it out when the light must stay.

## Natural cinematic
Believable light, warm highlights, slightly cool shadows, soft background behind the subject.
```csharp
look.Scene(sun: "#FFDDB0", intensity: 1.9f, ambient: "#56657C", fog: "#A9B8C8", density: 0.007f, sky: 0.85f);
look.Tone(ACES, exposure: 0.25f, temperature: 5, tint: 0, contrast: 8, saturation: -4);
look.Split("#6F7F92", "#93846F");
look.Glow(threshold: 1, intensity: 0.35f, scatter: 0.65f, tint: "#FFE0BC");
look.Edges(0.26f, 0.45f);
look.Focus(4.6f, 85, 2.8f);
```
- Own trait: focus on the subject. Set the distance to your subject; in gameplay leave the Focus line out.
- Must stay readable: skin, and detail in the darkest quarter.
- Looks untouched: split colors further from #808080. Looks like a filter: temperature 0.

## Teal and orange
Sky, plants and shadows drift to teal; fire, skin and sunlit stone stay orange.
```csharp
look.Scene(sun: "#FFC98A", intensity: 2, ambient: "#4A6472", fog: "#7FA3AD", density: 0.01f, sky: 0.7f);
look.Tone(ACES, exposure: 0.25f, temperature: 0, tint: 0, contrast: 16, saturation: 6);
look.Split("#3E7F8E", "#B98552", -10);
look.ShiftHues((0, .52f), (.08f, .5f), (.17f, .47f), (.3f, .62f), (.42f, .56f), (.5f, .5f), (.61f, .44f), (.75f, .4f), (.9f, .5f));
look.SaturateHues((0, .55f), (.08f, .62f), (.2f, .4f), (.33f, .35f), (.5f, .5f), (.61f, .5f), (.75f, .4f));
look.Glow(threshold: 1, intensity: 0.45f, scatter: 0.65f, tint: "#FFC890");
look.Edges(0.3f, 0.45f);
```
- Own trait: only two hue families are left.
- Must stay readable: skin; if it turns teal, move the balance to -30.
- Needs a warm light or object in the scene: a grade cannot invent the orange half.

## Film noir
Black and white behind an orange filter: dark sky, bright stone, hard light, grain.
```csharp
look.Scene(sun: "#FFFFFF", intensity: 2.6f, ambient: "#2B2E34", fog: "#3A3D42", density: 0.012f, sky: 0.5f);
look.Tone(ACES, exposure: 0.3f, temperature: 0, tint: 0, contrast: 34, saturation: -100);
look.Mixer((80, 32, -6), (80, 32, -6), (80, 32, -6));
look.Glow(threshold: 1.1f, intensity: 0.5f, scatter: 0.66f, tint: "#FFFFFF");
look.Edges(0.42f, 0.45f);
look.Grain(FilmGrainLookup.Medium3, 0.35f, 0.6f);
```
- Own trait: the Mixer decides which colors turn bright; swap the first two numbers for dark skin and light plants.
- Must stay readable: enemies need a bright edge or a bright background. Move lights, not sliders.
- Gray soup: ambient darker, contrast stays. Faces black: ambient "#40444C".

Values are artistic starts, rendered on one test courtyard; [what was checked](../../research/post-processing-authoring/coverage.md).
