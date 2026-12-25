# Boss arena: light a fight so that boss, attacks and floor stay readable

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). In these lines the camera looks along +Z and the boss is 4 m high.
```csharp
light.Sun(height: 35, direction: 200, "#7F9CFF", intensity: 1.5f);
light.Ambient("#343E5C", "#38344C", "#201E28", reflections: 0.2f);
light.Fog("#1C2238", 0.02f, fill: true);
light.Spot("Key on the boss", boss + new Vector3(-4.5f, 1f, -4f), boss + Vector3.up * 2.4f, "#FF6A38", brightness: 5f, angle: 50);
light.Spot("Pool of the fight", arena + new Vector3(-3f, 11f, -9f), arena + new Vector3(0f, 0f, -3f), "#C8D8FF", brightness: 2f, angle: 55);
light.Spot("Rim behind the boss", boss + new Vector3(3f, 5f, 4f), boss + Vector3.up * 2.6f, "#8FB0FF", brightness: 12f, angle: 50);
foreach (Vector3 lamp in braziers) light.Lamp("Brazier", lamp, "2000K", brightness: 2f, at: 3.5f, shadow: 0.9f);
light.Shine("#FF8A30", 4f, brazierGlass);
look.Tone(ACES, exposure: 0.6f, temperature: 0, tint: 0, contrast: 12, saturation: 4);
look.Glow(threshold: 1f, intensity: 0.5f, scatter: 0.65f, tint: "#FFFFFF");
look.Edges(0.25f, 0.5f);
```
`boss`, `arena`: places on the floor. `braziers`: middle of the fires.
- The player must see the attack before it comes: arms and weapon of the boss get the rim, the floor of the fight is the brightest area.
- Cold floor, warm boss: two colors keep both apart at any distance.
- Second phase: change the color of rim and fires, not the brightness of the floor.
- Boss disappears in front of the background: more key on it, then a lighter background behind its head. Not more light everywhere.
