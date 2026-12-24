# Fake a light or a shadow: cheaper than a realtime lamp

Unity 6.7 / URP. When a lamp or its shadow may be simpler than the real thing. Decide which part the player needs: the bright source, the light on the ground, the shadow or the reflection. Replace only the others.

| Wanted | Cheap replacement | How | What it can't do |
| --- | --- | --- | --- |
| Bright bulb, sign, window | emissive material | `_EMISSION` on, HDR color; bloom for the glow | lights nothing around it |
| Glow around a far lamp | additive card facing the camera | fade by distance and when hidden | overdraw near the camera |
| Pool of light on the ground | baked light, or a decal with emission | Light Mode Baked; URP Decal Projector | moving objects stay dark without probes |
| Shadow pattern of a fixed object | light cookie | [light cookies](light-assignment.md) | does not react to moving things |
| Contact under a character | blob: dark, soft quad or decal | follow the feet, fade with height | no shape, no shadow on the character itself |
| Shadow of a complex object | simple mesh with Cast Shadows > **Shadows Only** | [casters](shadow-casters.md) | must follow motion and outline |
| Bounce light | small light without shadow, or probes | keep it few: many fills are many lights again | |
| Static shading of props | vertex colors or a baked occlusion map | occlusion on indirect light only | wrong when the object moves |
| Stylized light without lights | gradient over the normal, MatCap | [own lighting](../shader-authoring/custom-lighting.md), Unlit | ignores the real lights; MatCap sticks to the view |
| Reflection of a room | baked probe, 128 or 256 | [reflections](reflection-performance.md) | mirrors need more |
| Far lit building | impostor or baked texture | | visible change when close |

- Compare with a small light without shadow first: 64 of them with 8 m range cost about 0.3 ms on the test PC. A decal or a large transparent card can cost more.
- Change between real and fake by distance with a fade and two different distances for on and off, and never show both at full strength.
- Use shared materials; one material per lamp breaks batching.
- A shader that skips lighting must keep fog, instancing and stereo.

Check contact, outline, brightness on the ground, and an object that moves through the faked light. The table is experience and not measured here.

Sources: [Unity shadow and cookie guidance](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization)
