# Dark, but the player still sees enemies and the way: horror, flashlight, hidden rooms

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Quiet instead of frightening: [one lamp at night](one-lamp-at-night.md). Dark means little light in a few places, not black everywhere: people play on bright displays by day.

## Four rules
1. The floor and the edges of doors stay just visible without any lamp. That is the job of the ambient light.
2. The way out is the brightest or the only colored thing.
3. An enemy stands in front of something lighter than itself, or has a light edge.
4. Check the picture at half the display brightness, and offer a brightness setting.

## Horror corridor
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#3A4842", "#323E3A", "#1E2422", reflections: 0.1f);
light.Fog("#141C19", 0.05f, fill: true);
light.Spot("Tube that still works", tubes[2], tubes[2] + Vector3.down * 2.6f, "#D8FFE0", brightness: 1.2f, angle: 110, shadow: 1f);
light.Lamp("Exit sign", exit + Vector3.back * 0.8f, "#FF2A1A", brightness: 2f, at: 1.8f, shadow: 1f);
light.Shine("#D8FFE0", 3f, tubeGlass[2]);
light.Shine("#FF2A1A", 3f, exitGlass);
look.Tone(ACES, exposure: 1.1f, temperature: -6, tint: -10, contrast: 6, saturation: -15);
look.Glow(threshold: 1f, intensity: 0.5f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.35f, 0.5f);
```
`tubes`, `tubeGlass`: the ceiling lamps; only one still works, 8 to 10 m ahead. The dark part between it and the player is what frightens. Make it [flicker](moving-lights.md).

## Flashlight in the dark
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#38424F", "#323B48", "#1E232A", reflections: 0.08f);
light.Fog("#080A0D", 0.03f, fill: true);
light.Spot("Flashlight", hand, hand + aim * 5f, "5500K", brightness: 2.5f, angle: 50, shadow: 1f, edge: 0.3f);
light.Lamp("Light from the floor", hand + aim * 2.5f + Vector3.down * 0.3f, "5500K", brightness: 0.25f, at: 1.5f);
light.Shine("#40FF90", 1.5f, exitGlass);
look.Tone(ACES, exposure: 1f, temperature: 0, tint: 0, contrast: 4, saturation: -5);
look.Glow(threshold: 1.1f, intensity: 0.3f, scatter: 0.6f, tint: "#FFFFFF");
look.Edges(0.3f, 0.5f);
```
`hand`, `aim`: place and direction of the lamp. Put it 0.3 m to the side of the camera: a light exactly in the camera shows no shadows. The weak second lamp imitates light that comes back from the floor.

## Night in a house, stealth
```csharp
light.Sun(height: 28, direction: 78, "#9DBBFF", intensity: 4f);
light.Ambient("#38486C", "#304062", "#1E2638", reflections: 0.15f);
light.Fog("#1A2540", 0f, fill: true);
light.Lamp("Goal", goal, "2400K", brightness: 1.2f, at: 1.6f, shadow: 1f);
light.Shine("#FFB060", 3f, lanternGlass[1]);
look.Tone(Neutral, exposure: 0.8f, temperature: -6, tint: 0, contrast: 10, saturation: -6);
look.Glow(threshold: 1f, intensity: 0.4f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.25f, 0.5f);
```
`goal`: the one warm lamp where the player should go. The moon draws the windows on the floor: lit patches are dangerous, dark ones are safe.

- Too dark: exposure +0.3 first, then the ambient light by a third. Not the lamp.
- Too gray, no longer dark: contrast +6, not less light.
