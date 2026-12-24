# Neon signs, night city, science fiction interior

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Quiet street at night: [night](outdoor-hours.md). Colors only: [neon looks](../post-processing-recipes/style-neon.md).

## Neon street
```csharp
light.Sun(height: 40, direction: 70, "#7088FF", intensity: 0.1f);
light.Ambient("#34386E", "#3E2E5C", "#2C2442", reflections: 0.4f);
light.Fog("#1A1430", 0.02f, fill: true);
light.Lamp("Sign pink", signs[0] + new Vector3(-2f, 0f, -0.5f), "#FF2E9A", brightness: 0.8f, at: 3f, shadow: 0.8f);
light.Lamp("Sign cyan", signs[1] + new Vector3(-1.4f, 0f, 1.2f), "#28D8FF", brightness: 0.8f, at: 3f, shadow: 0.8f);
light.Shine("#FF2E9A", 3.5f, signGlass[0]);
light.Shine("#28D8FF", 3.5f, signGlass[1]);
foreach (Vector3 lamp in lamps) light.Lamp("Street lamp", lamp, "#B8C4FF", brightness: 0.45f, at: 4f, shadow: 0.9f);
light.Shine("#C8D0FF", 2f, lampGlass);
light.Shine("#FFB070", 0.9f, windowGlass);
look.Tone(ACES, exposure: 0.8f, temperature: -6, tint: 6, contrast: 8, saturation: 10);
look.Glow(threshold: 0.9f, intensity: 0.8f, scatter: 0.7f, tint: "#FFFFFF");
look.Edges(0.25f, 0.5f);
```
`signs`: middle of the signs, `signGlass` their meshes. **A sign that glows lights nothing.** It needs a lamp of the same color 1.5 to 2 m in front of it (closer, the wall burns out to white); that one colors wall, street and people.
- Two sign colors far apart (pink and cyan), the rest dark blue. A third color makes a fairground.
- Wet street: smoothness 0.85, dark color, and a Reflection Probe or [screen space reflections](../post-processing-recipes/screen-space-lighting.md).
- Sign is white instead of colored: `Shine` strength below 4.

## Science fiction (sci-fi) interior: corridor, space station, laboratory
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#2A3A4C", "#304458", "#1C2834", reflections: 0.3f);
foreach (Vector3 lamp in tubes) light.Spot("Panel", lamp, lamp + Vector3.down * 2.6f, "#D4ECFF", brightness: 1f, angle: 75, shadow: 0.9f, edge: 0.7f);
light.Lamp("Door", exit + Vector3.back * 0.8f, "#FF7A28", brightness: 1.2f, at: 1.5f);
light.Shine("#C8ECFF", 4f, tubeGlass);
light.Shine("#FF7A28", 4f, exitGlass);
look.Tone(Neutral, exposure: 0.4f, temperature: -4, tint: 0, contrast: 12, saturation: 0);
look.Glow(threshold: 1f, intensity: 0.5f, scatter: 0.65f, tint: "#FFFFFF");
```
`tubes`: middle of the ceiling lamps. Cold pools of light with dark gaps give rhythm and depth; the orange end says where to go. Clean and friendly: ambient twice as bright, no edges, exit in white.

**Alarm**: the same corridor, but instead of the panels a `Lamp` 0.3 m below each tube, "#FF2818", brightness 0.4 at 2.2 m, shadow 0.9, glass "#FF3020"; let them [pulse](moving-lights.md).
