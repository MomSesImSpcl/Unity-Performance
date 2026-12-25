# Tavern, inn, cellar, forge: rooms lit by a fireplace, lanterns and candles

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Make the flames move: [flicker](moving-lights.md). `Bounce` is the [bake](baked-room.md): do its step 1 first; `roomCenter`, `roomSize` = inside of the room.

## Tavern, inn, cozy fire
```csharp
light.Sun(height: 30, direction: 78, "#99BDFF", intensity: 0.8f);
light.Ambient("#303F62", "#263250", "#15171E", reflections: 0.25f);
light.Fog("#151E34", 0f, fill: true);
light.Lamp("Fire", fire, "2300K", brightness: 1.65f, at: 2.6f, shadow: 1f).bounceIntensity = 0.6f;
foreach (Vector3 lamp in lanterns) light.Lamp("Lantern", lamp, "2800K", brightness: 0.65f, at: 2f, shadow: 0.7f).range = 8f;
foreach (Vector3 lamp in candles) light.Lamp("Candle", lamp + Vector3.up * 0.15f, "2600K", brightness: 1.3f, at: 0.7f, shadow: 0.9f).range = 3f;
light.Shine("#FF7A20", 1.5f, fireGlass);
light.Shine("#FFB060", 6f, lanternGlass);
light.Shine("#FFB060", 8f, candleGlass);
light.Bounce(new Bounds(roomCenter, roomSize), 1.6f);
look.Tone(Neutral, exposure: 0.75f, temperature: -26, tint: 0, contrast: 8, saturation: -5);
look.Glow(threshold: 1f, intensity: 0.55f, scatter: 0.68f, tint: "#FFD2A0");
look.Edges(0.22f, 0.5f);
```
`fire`: 0.4 m in front of and above the logs, not inside the chimney. `lanterns`, `candles`: middle of the flames. The fire is the main light, lanterns only fill, each candle lights just its own table. The blue window shows how warm the room is.
- Black plates on the ceiling above the lanterns: Cast Shadows Off on their caps and frames.
- **No bake possible:** ambient "#444452", "#4A403C", "#322824", fire 1.5, exposure 0.5, temperature -14. The walls stay grayer.
- The cool white balance is for a room full of warm lamps. With a single lamp: 0.
- White spikes instead of flames: glow of hard flame meshes (`Shine`) 2 or less.
- Burnt stone around the fire: the lamp farther out of the niche, a second weak one (0.15) low behind the flames.

## Only candles: cellar, crypt, ritual
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#32303A", "#382E2A", "#221C18", reflections: 0.1f);
light.Fog("#07080C", 0f, fill: true);
foreach (Vector3 lamp in candles) light.Lamp("Candle", lamp + Vector3.up * 0.15f, "2000K", brightness: 1.8f, at: 1.2f, shadow: 0.9f);
light.Shine("#FFB060", 4f, candleGlass);
look.Tone(Neutral, exposure: 0.8f, temperature: -10, tint: 0, contrast: 8, saturation: 0);
look.Glow(threshold: 1f, intensity: 0.5f, scatter: 0.6f, tint: "#FFFFFF");
look.Edges(0.3f, 0.5f);
```
Each candle reaches 1 to 1.5 m, people at the table are visible, the rest is a guess. More than eight candles: shadows only for the nearest two or three.

**Forge**: Tavern with fire "1900K", brightness 3, no lanterns and candles. Castle hall, church, dungeon, cave: [stone rooms](castle-church-dungeon.md).

- Everything is orange? The lamps are right, the balance is not: temperature -14 to -20, saturation -5, and keep one blue place.
- Black corners without a bake: raise the ambient light by a third. Never the fire: it burns out first.
