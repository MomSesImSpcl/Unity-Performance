# Light rooms: day through windows, living room in the evening, shop, hospital, office

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). With fire: [tavern and candles](firelight-rooms.md). Lamps do not bounce: without [baked or real-time GI](../authoring/lighting-probes-gi.md) the ambient light has to replace the light from walls and floor.

## Room by day
```csharp
light.Sun(height: 30, direction: 78, "#FFE8C8", intensity: 4f);
light.Ambient("#A8B0B8", "#B4ACA0", "#8C7C68", reflections: 0.5f);
light.Sky(exposure: 1.3f, air: 1f, "#808080", "#5E5A55");
foreach ((Vector3 window, Vector3 floor) in windows) light.Spot("Window", window, floor, "#CFE0FF", brightness: 0.8f, angle: 130, shadow: 0.8f);
look.Tone(Neutral, exposure: 0.5f, temperature: 0, tint: 0, contrast: 8, saturation: 5);
look.Glow(threshold: 1.2f, intensity: 0.3f, scatter: 0.7f, tint: "#FFFFFF");
```
`windows`: for each window its middle and a point on the floor 3 m inside. The sun makes the spots on the floor, the window lamps make the soft light around them.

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
Several small lamps at different heights, none in the middle of the ceiling alone. Wood and skin turn orange at 2700 K; the cooler white balance takes that back.

## Shop, showroom
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#B6B8BC", "#B0B2B6", "#A09A92", reflections: 0.8f);
foreach ((Vector3 lamp, Vector3 goods) in track) light.Spot("Track spot", lamp, goods, "4000K", brightness: 2.4f, angle: 55, shadow: 0.9f, edge: 0.45f);
light.Shine("#FFFFFF", 1.4f, panelGlass);
light.Shine("#FFF0DC", 5f, spotGlass);
light.Shine("#FFFFFF", 1.6f, signGlass);
look.Tone(Neutral, exposure: 0.2f, temperature: -4, tint: 0, contrast: 8, saturation: 6);
look.Glow(threshold: 1.2f, intensity: 0.25f, scatter: 0.6f, tint: "#FFFFFF");
```
`track`: for each lamp its place and the goods it points at. Goods twice as bright as the rest: customers look at the brightest thing. Light the back wall too. Jewels and metal need a Reflection Probe, else they are dull.

## Hospital, office, school
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#7E8886", "#7C8684", "#6C7270", reflections: 0.5f);
foreach (Vector3 lamp in tubes) light.Spot("Tube", lamp, lamp + Vector3.down * 2.6f, "5000K", brightness: 0.7f, angle: 140, shadow: 0.5f);
light.Shine("#F4FFFA", 2.5f, tubeGlass);
light.Shine("#40FF90", 1.5f, exitGlass);
look.Tone(Neutral, exposure: 0.35f, temperature: -6, tint: -6, contrast: 6, saturation: -10);
look.Glow(threshold: 1.1f, intensity: 0.35f, scatter: 0.65f, tint: "#FFFFFF");
```
`tubes`: middle of the ceiling lamps. Even, a bit green, nearly no shadows. Unfriendly: ambient down by half, every second tube off. **Office**: tubes 4000K, 0.8; ambient "#8A8884", "#888480", "#787068"; tint 0, saturation 0.
