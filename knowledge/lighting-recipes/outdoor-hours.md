# Sunrise, morning, noon, golden hour, sunset, dusk and night outside

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Turn `direction` so that the sun shines on the side the player sees; from behind a wall nothing of it is left. A day that runs by itself: [day and night](moving-lights.md).

## Morning
Pale warm sun, long soft shadows, cool shadow sides, a little haze.
```csharp
light.Sun(height: 18, direction: 20, "#FFDCAE", intensity: 2.6f);
light.Ambient("#8FA6C4", "#A8B0B8", "#5C564E");
light.Fog("#C9D3DC", 0.006f);
light.Sky(exposure: 1.2f, air: 1.1f, "#808A99", "#6B6A66");
look.Tone(Neutral, exposure: 0.3f, temperature: -2, tint: 0, contrast: 8, saturation: 6);
```
Sunrise: height 6, "#FFB878", intensity 2.4; fog "#D8C4B8", 0.012.

## Noon
High white sun, short shadows, deep blue sky. Shadow sides stay open.
```csharp
light.Sun(height: 62, direction: 30, "#FFF6E8", intensity: 3f);
light.Ambient("#A2BADC", "#A0A8B2", "#7A746A");
light.Fog("#BFD0E0", 0.003f);
light.Sky(exposure: 1.7f, air: 0.9f, "#808080", "#5E5A55");
look.Tone(Neutral, exposure: 0.2f, temperature: 0, tint: 0, contrast: 12, saturation: 10);
```
Looks hard and dull? That is noon. Height 45 gives more shape.

## Golden hour and sunset
Low orange sun, blue shadows, everything has a bright edge.
```csharp
light.Sun(height: 9, direction: 20, "#FFA858", intensity: 3.2f);
light.Ambient("#6F7FA6", "#A08A86", "#4A4038", reflections: 0.8f);
light.Fog("#E0B48C", 0.008f);
light.Sky(exposure: 1.3f, air: 1.3f, "#709080", "#6A5648");
look.Tone(Neutral, exposure: 0.2f, temperature: 8, tint: 4, contrast: 10, saturation: 8);
look.Glow(threshold: 1f, intensity: 0.4f, scatter: 0.7f, tint: "#FFE0C0");
```
Shadows are 6 times as long as things are high: set the shadow distance to 80 m or more. **Sunset** itself: height 4, "#FF7A40", 2.6; ambient "#66709C", "#8E7484", "#3C3438"; no Sky line but fog "#DC9478", 0.012, fill: true.

## Dusk, late evening
No sun. Blue-violet sky light, windows and street lamps just went on.
```csharp
light.Sun(height: 4, direction: 100, "#8FA0D8", intensity: 0.35f, shadow: 0.6f);
light.Ambient("#4A5C8C", "#6A6480", "#2C2A30", reflections: 0.45f);
light.Fog("#5C628A", 0.012f, fill: true);
foreach (Vector3 lamp in lamps) light.Lamp("Street lamp", lamp, "2700K", brightness: 0.9f, at: 4f, shadow: 0.9f);
light.Shine("#FFC27A", 3f, lampGlass);
light.Shine("#FFB060", 1.6f, windowGlass);
look.Tone(Neutral, exposure: 0.3f, temperature: -4, tint: 4, contrast: 10, saturation: 6);
look.Glow(threshold: 1f, intensity: 0.6f, scatter: 0.65f, tint: "#FFFFFF");
```
The nicest time for a town: lamps and sky are equally bright.

## Night with a moon
Dark, but blue instead of black; warm islands under the lamps.
```csharp
light.Sun(height: 35, direction: 70, "#8FB0FF", intensity: 0.22f);
light.Ambient("#26345A", "#202A48", "#12151F", reflections: 0.15f);
light.Fog("#141C30", 0.014f, fill: true);
foreach (Vector3 lamp in lamps) light.Lamp("Street lamp", lamp, "2500K", brightness: 0.9f, at: 4f, shadow: 0.95f);
light.Shine("#FFB866", 3.5f, lampGlass);
light.Shine("#FFA050", 1.2f, windowGlass);
look.Tone(Neutral, exposure: 0.4f, temperature: -6, tint: 0, contrast: 14, saturation: 4);
look.Glow(threshold: 1f, intensity: 0.7f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.25f, 0.5f);
```
Without lamps: moon 0.8, exposure 0.8, and a pale path to follow. Night is a color, not a lack of light.

`lamps`: middle of the lamp heads, 4 m above the street.
