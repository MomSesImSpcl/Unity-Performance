# Overcast, rain, thunderstorm, snow and fog: the light of bad weather

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Clouds take the sun away: light comes evenly from above, shadows nearly vanish, color fades with distance. Falling drops and flakes: [weather particles](../particle-recipes/INDEX.md). Wet lens: [lens](../post-processing-recipes/environment-lens-weather.md).

## Overcast
```csharp
light.Sun(height: 55, direction: 40, "#E4E9F0", intensity: 0.5f, shadow: 0.35f);
light.Ambient("#AEB8C4", "#9CA4AC", "#5E5E5C", reflections: 0.6f);
light.Fog("#B4BCC4", 0.01f, fill: true);
look.Tone(Neutral, exposure: 0.25f, temperature: -5, tint: 0, contrast: 6, saturation: -12);
```
Too flat? Thin clouds: sun height 45, "#F4F0E8", intensity 1.4, shadow 0.55.

## Rain
```csharp
light.Sun(height: 60, direction: 40, "#C8D2DC", intensity: 0.25f, shadow: 0.25f);
light.Ambient("#75828F", "#69747F", "#3C3E40", reflections: 0.8f);
light.Fog("#77828D", 0.025f, fill: true);
look.Tone(Neutral, exposure: 0.1f, temperature: -10, tint: 0, contrast: 12, saturation: -20);
```
Rain is seen on the ground: raise the smoothness of streets to 0.8 and darken them by a third.

## Thunderstorm
```csharp
light.Sun(height: 50, direction: -30, "#A8B8D0", intensity: 0.12f, shadow: 0.4f);
light.Ambient("#3C4756", "#343D49", "#1C1E22", reflections: 0.4f);
light.Fog("#39434F", 0.03f, fill: true);
foreach (Vector3 lamp in lamps) light.Lamp("Street lamp", lamp, "2700K", brightness: 0.6f, at: 4f, shadow: 0.9f);
light.Shine("#FFC27A", 3f, lampGlass);
look.Tone(Neutral, exposure: 0.35f, temperature: -12, tint: 0, contrast: 16, saturation: -15);
look.Glow(threshold: 1f, intensity: 0.5f, scatter: 0.7f, tint: "#FFFFFF");
```
Lightning: a second look for a moment, see [flash](moving-lights.md). The street lamps give the warm contrast.

## Snow, winter day
```csharp
light.Sun(height: 22, direction: 55, "#FFF0DC", intensity: 0.8f, shadow: 0.6f);
light.Ambient("#B4C6E0", "#B0BCCC", "#A4AEBC");
light.Fog("#C8D4E2", 0.018f, fill: true);
look.Tone(Neutral, exposure: 0.1f, temperature: -8, tint: 0, contrast: 6, saturation: -8);
```
Snow throws light back up: the ground color of the ambient light is nearly as bright as the sky. White snow must stay at 90 % at most, else its shape is lost.

## Fog
Take Rain without its cold tone and set the density by distance: half of the scene is hidden at 10 m with 0.083, 20 m 0.042, 50 m 0.017, 100 m 0.008, 200 m 0.004. Always with `fill: true`, because fog does not touch a skybox. Fog in URP is not lit: lamps get no beams from it. [Beams, ground fog](../post-processing-recipes/environment-fog.md).
