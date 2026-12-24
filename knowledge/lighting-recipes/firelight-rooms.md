# Tavern, castle hall, church, cellar: rooms lit by fire, torches, lanterns and candles

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Make the flames move: [flicker](moving-lights.md).

## Tavern, inn, cozy fire
```csharp
light.Sun(height: 30, direction: 78, "#99BDFF", intensity: 1.5f);
light.Ambient("#444452", "#4A403C", "#322824", reflections: 0.25f);
light.Fog("#141A2A", 0f, fill: true);
light.Lamp("Fire", fire, "2200K", brightness: 1.5f, at: 2.6f, shadow: 1f);
foreach (Vector3 lamp in lanterns) light.Lamp("Lantern", lamp, "2500K", brightness: 0.7f, at: 2f, shadow: 0.9f);
foreach (Vector3 lamp in candles) light.Lamp("Candle", lamp + Vector3.up * 0.15f, "2200K", brightness: 1.2f, at: 0.7f);
light.Shine("#FF8A30", 4f, fireGlass);
light.Shine("#FFB060", 3f, lanternGlass);
light.Shine("#FFB060", 3f, candleGlass);
look.Tone(Neutral, exposure: 0.5f, temperature: -14, tint: 0, contrast: 8, saturation: -4);
look.Glow(threshold: 1f, intensity: 0.45f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.2f, 0.5f);
```
`fire`: 0.4 m in front of and above the logs, not inside the chimney. `lanterns`, `candles`: middle of the flames. The fire is the main light, lanterns only fill, each candle lights just its own table. The blue window shows how warm the room is.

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

## Other rooms from these two
| Room | Take | Change |
| --- | --- | --- |
| Castle hall, corridor with torches | Tavern | no fire; torch every 6 to 8 m, 2 m high, 0.4 m off the wall, brightness 1.2 at 3 m, shadow on every second; ambient "#30323E" |
| Church | Tavern | colder ambient "#4A5060"; one bright Spot through a high window, "#DCE6FF", brightness 2; candles only at the altar |
| Dungeon, cave | Candles | torches as above, 10 m apart; ambient "#262C38"; the exit gets the only cold light |
| Forge | Tavern | fire "1900K", brightness 3, shadow 1; no candles |

The changes in this table are derived, not rendered.

- Everything is orange? The lamps are right, the balance is not: temperature -14 to -20, saturation -5, and keep one blue place.
- The corners are black? Raise the ambient light by a third. Never the fire: it burns out first.
