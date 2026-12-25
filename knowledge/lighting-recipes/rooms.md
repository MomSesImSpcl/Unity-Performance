# Light rooms: day through windows, shop, hospital, office

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). `Area` and `Bounce` belong to the [bake](baked-room.md): do its step 1 first; `roomCenter`, `roomSize` = inside of the room. Evening: [living room, one lamp](one-lamp-at-night.md). With fire: [tavern](firelight-rooms.md).

## Room by day
```csharp
light.Sun(height: 30, direction: 78, "#FFE8C8", intensity: 4f);
light.Ambient("#A8B0B8", "#B4ACA0", "#8C7C68", reflections: 0.5f);
light.Sky(exposure: 1.3f, air: 1f, "#808080", "#5E5A55");
foreach ((Vector3 window, Vector3 floor) in windows) light.Area("Window", window, new Vector3(floor.x, window.y, floor.z), "#CFE0FF", intensity: 40f, new Vector2(1.2f, 1.2f));
light.Bounce(new Bounds(roomCenter, roomSize), 1.2f);
look.Tone(Neutral, exposure: 1f, temperature: 8, tint: 0, contrast: 8, saturation: 5);
look.Glow(threshold: 1.2f, intensity: 0.3f, scatter: 0.7f, tint: "#FFFFFF");
```
`windows`: for each window its middle and a point on the floor 3 m inside. **No bake possible:** in place of `Area` `light.Spot("Window", window, floor, "#CFE0FF", brightness: 0.8f, angle: 130, shadow: 0.8f)`, exposure 0.5, temperature 0.

## Shop, showroom
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#303C54", "#303C54", "#20242C", reflections: 0.8f);
foreach (Renderer panel in panelGlass) light.Area("Panel", panel.bounds.center + Vector3.down * 0.05f, panel.bounds.center + Vector3.down * 3f, "6400K", intensity: 34f, new Vector2(1.2f, 0.3f));
foreach ((Vector3 lamp, Vector3 goods) in track) light.Spot("Track spot", lamp, goods, "4800K", brightness: 3f, angle: 58, shadow: 0.9f, edge: 0.45f);
light.Shine("#FFFFFF", 7f, panelGlass);
light.Shine("#FFF0DC", 12f, spotGlass);
light.Shine("#FFE8D0", 0.9f, signGlass);
light.Bounce(new Bounds(roomCenter, roomSize), 1f);
look.Tone(Neutral, exposure: 0.35f, temperature: 0, tint: 0, contrast: 12, saturation: 6);
look.Glow(threshold: 2f, intensity: 0.25f, scatter: 0.6f, tint: "#FFFFFF");
```
`track`: for each lamp its place and the goods it points at. Goods clearly brighter than the rest: customers look at the brightest thing. **No bake possible:** ambient "#B6B8BC", "#B0B2B6", "#A09A92", track 4000K 2.4, panels glow 1.4, exposure 0.2, temperature -4; metal then mirrors the sky.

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
`tubes`: middle of the ceiling lamps. Unfriendly: ambient down by half, every second tube off. **Office**: tubes 4000K, 0.8; ambient "#8A8884", "#888480", "#787068"; tint 0, saturation 0.
