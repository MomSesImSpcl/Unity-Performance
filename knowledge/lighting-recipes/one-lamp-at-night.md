# At home in the evening and at night: living room, or one lamp and the moon (study, library, bedroom)

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). Hidden enemies: [dark but playable](dark-but-playable.md).

## One lamp on, the moon in the window
The lamp is the brightest place, the moon only shows the window and who stands there.
```csharp
light.Sun(height: 31, direction: 104, "#8ABDFF", intensity: 2.6f);
light.Ambient("#303C4D", "#303C4D", "#15181E", reflections: 1f);
light.Fog("#303C4D", 0f, fill: true);
light.Area("Window", window, new Vector3(floor.x, window.y, window.z), "#80ADFF", intensity: 0.55f, new Vector2(2f, 2.7f));
light.Lamp("Desk lamp", desk, "2900K", brightness: 1.05f, at: 1f, shadow: 1f).range = 9f;
light.Spot("Pool on the desk", desk, desk + Vector3.down, "2900K", brightness: 0.7f, angle: 140, shadow: 1f, edge: 0.6f).range = 5f;
light.Spot("Thrown back by the papers", desk + new Vector3(0.6f, 1.5f, -0.3f), desk + new Vector3(0.6f, -1.2f, -0.3f), "2900K", brightness: 0.1f, angle: 150, shadow: 1f).range = 7f;
light.Lamp("Floor lamp", corner, "2400K", brightness: 0.5f, at: 1f, shadow: 1f).range = 9f;
light.Shine("#FFBF75", 2.4f, deskGlass);
light.Shine("#FFBF75", 0.7f, cornerGlass);
light.Bounce(new Bounds(roomCenter, roomSize), 1.5f);
look.Tone(Neutral, exposure: 1f, temperature: 0, tint: 0, contrast: 10, saturation: 0);
look.Glow(threshold: 1f, intensity: 0.45f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.3f, 0.5f);
```
`desk`, `corner`: middle of the two lampshades. Set **Cast Shadows Off** on the shades, else they shut the light in. `window`: its middle, `floor`: a point on the floor 3 m inside. `Area` and `Bounce` belong to the [bake](baked-room.md): do its step 1 first; `roomCenter`, `roomSize` = inside of the room.

- **The eye goes to the moonlight on the floor:** less moon (1.3), not a brighter lamp.
- **Two lampshades look equally important:** glow (`Shine`) of the second one a quarter, its light half.
- **No bake possible:** leave out `Area` and `Bounce`; ambient "#564A46", "#4C403A", "#362C28", reflections 0.3, exposure 0.8, contrast 8. The walls stay grayer.
- **The room is only brown:** no cooler white balance; the blue must come from the window.

## Living room, evening
```csharp
light.Sun(height: 25, direction: 78, "#7F98E0", intensity: 0.25f);
light.Ambient("#6A6060", "#746860", "#54483E", reflections: 0.3f);
light.Fog("#28304A", 0f, fill: true);
foreach (Vector3 lamp in lanterns) light.Lamp("Ceiling lamp", lamp, "3000K", brightness: 1.4f, at: 2f, shadow: 0.8f);
foreach (Vector3 lamp in candles) light.Lamp("Table lamp", lamp + Vector3.up * 0.25f, "2700K", brightness: 1.2f, at: 0.8f);
light.Shine("#FFC88A", 3f, lanternGlass);
light.Shine("#FFC88A", 3f, candleGlass);
look.Tone(Neutral, exposure: 0.5f, temperature: -12, tint: 0, contrast: 6, saturation: -4);
look.Glow(threshold: 1f, intensity: 0.4f, scatter: 0.65f, tint: "#FFFFFF");
```
No bake in it. Several small lamps at different heights, not one in the middle of the ceiling.
