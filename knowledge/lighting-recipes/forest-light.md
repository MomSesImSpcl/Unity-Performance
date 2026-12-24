# Forest light: morning mist with sun, day under trees, moonlit forest

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Trees take most of the sun away. The picture lives from bright gaps: the path and the clearing are light, the trunks in front are dark.

## Morning mist, sunbeams
```csharp
light.Sun(height: 24, direction: -160, "#FFE0B0", intensity: 3f);
light.Ambient("#8C9C9E", "#8A9690", "#4A4C40", reflections: 0.6f);
light.Fog("#CFC9B6", 0.045f, fill: true);
look.Tone(Neutral, exposure: 0f, temperature: 2, tint: -3, contrast: 14, saturation: 0);
look.Glow(threshold: 0.9f, intensity: 0.5f, scatter: 0.8f, tint: "#FFF4DC");
```
Sun towards the camera (`direction` = the way the camera looks plus 180): trunks become dark layers in front of bright mist. Visible beams between the trunks (god rays): [sun beams](../post-processing-recipes/screen-space-lighting.md); fog in URP is not lit.

## Day under trees
```csharp
light.Sun(height: 52, direction: -150, "#FFF2D0", intensity: 3.5f);
light.Ambient("#839A86", "#70846A", "#4C4E3E", reflections: 0.5f);
light.Fog("#7E9280", 0.018f);
light.Sky(exposure: 1.2f, air: 1f, "#808080", "#4A5040");
look.Tone(Neutral, exposure: 0.25f, temperature: 4, tint: -4, contrast: 10, saturation: 8);
look.Glow(threshold: 1f, intensity: 0.3f, scatter: 0.7f, tint: "#FFFFFF");
```
Green comes from the ambient light, not from the sun. Light spots on the ground without real leaves: [cookie](cookies-and-fake-light.md).

## Moonlit forest
```csharp
light.Sun(height: 31, direction: -170, "#8FB3FF", intensity: 4f);
light.Ambient("#4A6088", "#3C5076", "#222A34", reflections: 0.2f);
light.Fog("#2C4066", 0.03f, fill: true);
look.Tone(Neutral, exposure: 0.6f, temperature: -6, tint: 0, contrast: 14, saturation: -4);
look.Glow(threshold: 0.9f, intensity: 0.5f, scatter: 0.75f, tint: "#CFE0FF");
look.Edges(0.3f, 0.5f);
```
Also for swamps and graveyards. The moon is far stronger than in a [street](outdoor-hours.md), because the crowns take most of it and the camera sees the dark side of the trunks. Only the color says night. A second view with the moon behind the camera looks flat: give it a `Spot` from the side. Path too dark: a paler ground texture helps more than more light.

- One figure in a color that nothing else has (red coat) is seen at once.
- Leaves let light through: material Alpha Clipping on, both sides rendered. Light from behind then makes them glow only with a shader for it: [foliage](../shader-recipes/INDEX.md).
