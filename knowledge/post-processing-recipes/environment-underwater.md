# Underwater: grade and crossing the surface

Unity 6.7 / URP 17.7. The picture needs three things: red disappears with distance, light comes from above and moves, everything is slower. Color loss per meter, caustics and shafts with code: [underwater and caustics](../shader-recipes/underwater-caustics.md). This page covers the grade and the switch.

## Underwater
```csharp
look.Scene(sun: "#8FE0E0", intensity: 1.1f, ambient: "#1F5A68", fog: "#0F5566", density: 0.055f, sky: 0.35f);
look.Tone(ACES, exposure: 0.3f, temperature: -22, tint: -8, contrast: 8, saturation: -6);
look.Mixer((45, 12, 0), (6, 92, 8), (0, 22, 88));
look.Split("#3E6A86", "#7A9C90");
look.Glow(threshold: 0.8f, intensity: 0.6f, scatter: 0.8f, tint: "#A8F0F0");
look.Edges(0.38f, 0.55f, "#021A24");
```
- Own trait: the Mixer takes red away, so that warm colors turn brown, as in real water. Red things near the camera should stay red: raise the first number to 70 in clear shallow water.
- Must stay readable: the way up. Keep the surface brighter than everything else.
- Only a blue filter: add distance fog and moving light; those two carry the effect.

| Water | Fog color | Density | Temperature |
| --- | --- | --- | --- |
| Tropical | `#1E8FA0` | 0.025 | -14 |
| Lake | `#2A5A48` | 0.07 | -8, tint -16 |
| Deep sea | `#041420` | 0.09 | -30, exposure -0.8 |

**Crossing the surface**
- The camera is under water when its position is below the water height at that place, waves included. Use a band of 0.1 m and a time of 0.15 s, or the grade flickers in the waves.
- Diving in: weight to 1 in 0.15 s, white foam for 0.1 s, [screen waves](../post-processing-authoring/distortion.md) 0.012 that calm down to 0.003 in 1 s.
- Coming up: weight to 0 in 0.25 s, [drops on the lens](environment-lens-weather.md) for 2 to 3 s.
- Water in a tank or a river has borders: use a local Volume with a box collider and Blend Distance 0.2.

- Scene fog tints things above the water too when the camera looks out of it: then use the shader with the length of the ray inside the water.
- Transparent water surface seen from below stays unfogged: fog it in its own material.
