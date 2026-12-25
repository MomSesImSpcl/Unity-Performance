# Castle hall, church, dungeon, cave: stone rooms with torches, high windows or little light

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Wood and fireplace: [tavern](firelight-rooms.md). Make the flames move: [flicker](moving-lights.md).

## Castle hall, corridor, dungeon with torches
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#3A3C48", "#3C3838", "#2A2624", reflections: 0.15f);
light.Fog("#14141A", 0.02f, fill: true);
foreach (Vector3 lamp in torches) light.Lamp("Torch", lamp, "2100K", brightness: 0.35f, at: 2.5f, shadow: 0.9f);
look.Tone(Neutral, exposure: 0.5f, temperature: -14, tint: 0, contrast: 8, saturation: -5);
look.Glow(threshold: 1f, intensity: 0.45f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.25f, 0.5f);
```
`torches`: the light 2 m high, every 6 m on changing sides, and 0.7 m off the wall even if the torch hangs closer: at 0.4 m the wall behind it burns out to white. Dark gaps between them give depth. Long hall: shadows only for the nearest three.

## Cave, mine, crypt
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#364254", "#323C4A", "#1E232A", reflections: 0.1f);
light.Fog("#0E1218", 0.035f, fill: true);
light.Lamp("Torch", torches[0], "2000K", brightness: 0.35f, at: 2.5f, shadow: 1f);
light.Spot("Daylight at the exit", exit + new Vector3(0f, 0.2f, -0.6f), exit + new Vector3(0f, -2.2f, -3f), "#A8CCFF", brightness: 2f, angle: 90);
look.Tone(Neutral, exposure: 0.8f, temperature: -8, tint: 0, contrast: 8, saturation: -5);
look.Glow(threshold: 1f, intensity: 0.45f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.3f, 0.5f);
```
One torch near the player, the only cold light at the exit: people walk towards it. A mine lamp on the head: [flashlight](dark-but-playable.md).

## Church, throne room
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#646C80", "#62626E", "#443E3A", reflections: 0.25f);
light.Fog("#A8BCD8", 0f, fill: true);
foreach ((Vector3 window, Vector3 floor) in windows) light.Spot("Window", window + (window - floor) * 0.4f, floor, "#C8DAFF", brightness: 1.8f, angle: 40, edge: 0.8f);
foreach (Vector3 lamp in candles) light.Lamp("Candle", lamp + Vector3.up * 0.15f, "2000K", brightness: 1.2f, at: 0.8f);
light.Shine("#FFB060", 3f, candleGlass);
look.Tone(Neutral, exposure: 0.5f, temperature: -4, tint: 0, contrast: 10, saturation: -6);
look.Glow(threshold: 1f, intensity: 0.45f, scatter: 0.7f, tint: "#FFFFFF");
```
`windows`: for each window its middle and the point on the floor it lights. Cold beams from above, small warm flames below. Colored glass: a [pattern](cookies-and-fake-light.md) or one color per window. Visible beams in the air: [sun beams](../post-processing-recipes/screen-space-lighting.md).

- Stone looks like plastic: smoothness 0.1 to 0.3, and a normal map; torches from the side show it.
- Everything brown: keep one cold place, such as a window or the way out.
- Too dark to play: ambient light up by a third, torches stay.
