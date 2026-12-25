# Light a character or an item: portrait, selection screen, weapon, reward

Unity 6.7 / URP 17.7. How to run the lines: [step by step](light-from-a-wish.md). In these lines the camera looks along +Z.

## Character, portrait, selection screen
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#363B46", "#30343E", "#202228", reflections: 0.3f);
light.Fog("#0C0E12", 0f, fill: true);
light.Spot("Key", face + new Vector3(-1.4f, 0.9f, -1.5f), face + Vector3.down * 0.2f, "4300K", brightness: 2f, angle: 50);
light.Spot("Fill", face + new Vector3(1.8f, 0.1f, -1.4f), face + Vector3.down * 0.2f, "#9DB8FF", brightness: 0.4f, angle: 60, shadow: 0f);
light.Spot("Rim", face + new Vector3(0.9f, 1.1f, 1.8f), face + Vector3.down * 0.2f, "#BFD4FF", brightness: 5f, angle: 50);
light.Spot("Backdrop", face + new Vector3(0f, -0.6f, 1.5f), face + new Vector3(0f, 0f, 4.9f), "#4A6890", brightness: 1f, angle: 80, shadow: 0f);
look.Tone(Neutral, exposure: 0.4f, temperature: 0, tint: 0, contrast: 10, saturation: 4);
look.Glow(threshold: 1.1f, intensity: 0.3f, scatter: 0.65f, tint: "#FFFFFF");
```
`face`: middle of the head.

| Light | Place | Job | Wrong when |
| --- | --- | --- | --- |
| Key | 30 to 60° to the side, a bit above the eyes | form, main shadow | flat (too frontal), eyes dark (too high) |
| Fill | other side, a fifth of the key | opens the shadow | a second shadow, no form left |
| Rim | behind, to the side | cuts the figure from the background | outline all around |
| Backdrop | on the wall behind | figure stands in front of something lighter | brighter than the face |

Heroic: key lower, rim stronger. Villain: key from below or no fill. Friendly: fill at half the key.

## Item, weapon, reward
```csharp
light.Sun(height: 40, direction: 30, "#FFFFFF", intensity: 0f); // no sun
light.Ambient("#1C1A20", "#1A181E", "#100E12", reflections: 1f);
light.Fog("#0A090C", 0f, fill: true);
light.Spot("From above", item + new Vector3(0f, 2.2f, -0.8f), item, "3200K", brightness: 3f, angle: 40);
light.Spot("Rim left", item + new Vector3(-1.3f, 0.5f, 1.4f), item, "#8FC0FF", brightness: 2.5f, angle: 35, shadow: 0f);
light.Spot("Rim right", item + new Vector3(1.3f, 0.5f, 1.4f), item, "#FFB870", brightness: 2f, angle: 35, shadow: 0f);
light.Spot("Backdrop", item + new Vector3(0f, -0.6f, 1.5f), item + new Vector3(0f, 0f, 4.9f), "#6A4A80", brightness: 0.8f, angle: 70, shadow: 0f);
look.Tone(Neutral, exposure: 0.5f, temperature: 0, tint: 0, contrast: 12, saturation: 6);
look.Glow(threshold: 1f, intensity: 0.5f, scatter: 0.65f, tint: "#FFFFFF");
```
`item`: middle of the item. Metal shows only what it reflects: two rims from behind draw its edges, and it needs a Reflection Probe or a bright sky. Common, rare, epic: color of the backdrop.
