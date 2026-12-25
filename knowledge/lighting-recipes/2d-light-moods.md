# 2D light moods: torches, cave, night, evening, day, haunted, alarm

Unity 6.7 / URP 17.7, 2D Renderer. First: [2D light set-up](2d-light-setup.md); how to run the lines: [step by step](light-from-a-wish.md). Values for a view of 13 units height. Walls and crates carry a Shadow Caster 2D.

## 2D dungeon, cave or tavern with torches, lantern or candles
```csharp
light.Global2D("#7088D0", 0.4f);
foreach (Vector2 lamp in flames) light.Lamp2D("Torch", lamp, "#FFA458", intensity: 1.8f, radius: 7f);
light.Lamp2D("Crystal", crystal, "#58C8FF", intensity: 1f, radius: 3.5f, shadow: 0f);
light.Lamp2D("Around the hero", hero, "#FFE6C8", intensity: 0.5f, radius: 2.5f, shadow: 0f);
look.Tone(Neutral, exposure: 0f, temperature: 0, tint: 0, contrast: 8, saturation: 6);
look.Glow(threshold: 0.9f, intensity: 0.5f, scatter: 0.6f, tint: "#FFFFFF");
```
`flames`: on the floor in front of each torch, not inside the wall; `hero`: the player (put this lamp below the player object). Cold and dim everywhere, warm where people were. Cave with only a lantern: leave out `flames`.

## Night outside
```csharp
light.Global2D("#7C9AE6", 0.5f);
light.Lamp2D("Moon", new Vector2(-9f, 9f), "#C4D6FF", intensity: 0.7f, radius: 26f, shadow: 0.7f, falloff: 0.2f);
look.Tone(Neutral, exposure: 0f, temperature: -6, tint: 0, contrast: 10, saturation: -6);
```
One very large lamp outside the picture acts as the moon: all shadows point the same way.

## Evening
```csharp
light.Global2D("#C08FA8", 0.6f);
light.Lamp2D("Low sun", new Vector2(-15f, 3f), "#FFA858", intensity: 0.9f, radius: 34f, shadow: 0.75f, falloff: 0.2f);
look.Tone(Neutral, exposure: 0f, temperature: 6, tint: 4, contrast: 8, saturation: 8);
```

## Day
```csharp
light.Global2D("#D8E4FF", 0.75f);
light.Lamp2D("Sun", new Vector2(-8f, 14f), "#FFF0D0", intensity: 0.5f, radius: 34f, shadow: 0.6f, falloff: 0.1f);
look.Tone(Neutral, exposure: 0f, temperature: 0, tint: 0, contrast: 6, saturation: 8);
```

## Haunted, poisoned
```csharp
light.Global2D("#6AAAA4", 0.5f);
foreach (Vector2 lamp in flames) light.Lamp2D("Ghost light", lamp, "#70FFC0", intensity: 1.1f, radius: 6f);
light.Lamp2D("Around the hero", hero, "#E0F0FF", intensity: 0.5f, radius: 2.5f, shadow: 0f);
look.Tone(Neutral, exposure: 0f, temperature: -8, tint: -10, contrast: 12, saturation: -10);
look.Glow(threshold: 0.9f, intensity: 0.6f, scatter: 0.7f, tint: "#FFFFFF");
look.Edges(0.22f, 0.5f);
```

## Alarm, boss, danger
```csharp
light.Global2D("#8A7AAE", 0.4f);
foreach (Vector2 lamp in flames) light.Lamp2D("Alarm", lamp, "#FF3020", intensity: 1.3f, radius: 7f);
light.Lamp2D("Around the hero", hero, "#FFE6D8", intensity: 0.6f, radius: 3f, shadow: 0f);
look.Tone(Neutral, exposure: 0f, temperature: 0, tint: 0, contrast: 10, saturation: 0);
look.Glow(threshold: 0.9f, intensity: 0.5f, scatter: 0.6f, tint: "#FFFFFF");
```
Let the red lamps [pulse](moving-lights.md).

- Player hard to see: raise the lamp around the player, or a second `light.Global2D("#FFFFFF", 0.6f, "Characters")` only for that sorting layer.
- Everything flat: the sprites have no normal maps, or the light around is above 0.7.
- Colors burn out near a lamp: global plus lamp should stay below 1.8.
