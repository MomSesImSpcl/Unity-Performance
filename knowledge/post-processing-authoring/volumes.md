# Volumes: base look, places, smooth transitions

Unity 6.7 / URP 17.7. A Volume holds values; every camera blends the Volumes on its Volume Mask at the position of its Volume Trigger (the camera itself, if empty; for a third-person game set it to the hero).

**Good layout**

| Volume | Type | Priority |
| --- | --- | --- |
| Base look | Global | 0 |
| Cave, forest, swamp | Local with collider | 10 |
| Weather, time of day | Global, weight from code | 20 |
| Damage, slow motion, dash | Global, weight 0 until needed | 100 |
| Pause | Global, weight 0 | 200 |

**Local**: Is Global off, Box, Sphere or convex Mesh Collider (3D, Is Trigger on), Blend Distance. The fade lies **outside** the collider. It is not even: at half of the blend distance the look has already 75 %, at 0.7 of it 50 %. Make the collider smaller than the room and Blend Distance 3 to 8 m. `Collider2D` does not work; in 2D use 3D box colliders at the camera's depth.

**How they add up**: Volumes are applied by rising priority. Each ticked value moves from the result so far toward its own value, by weight × distance factor. It is not an average. An unticked value changes nothing. Two Volumes with the same priority have no defined order.

**What blends and what jumps**

| Blends | Jumps as soon as the influence is above 0 |
| --- | --- |
| numbers, colors, trackballs | **Color Curves**, LUT textures, tone mapper, grain type, all check boxes and modes |

So a local look must not contain Color Curves or its own tone mapper, or it pops at the outer edge. Use Split Toning, Shadows Midtones Highlights and Saturation there. For a LUT: fade Contribution to 0, change, fade up. Looks of the [recipes](../post-processing-recipes/INDEX.md) with `SaturateHues` or `ShiftHues` are base looks for that reason.

**Default profiles** (Project Settings, URP Asset) are read once. After changing them from code call `VolumeManager.instance.OnVolumeProfileChanged(profile)`. For animation use a Volume in the scene.

**Per player or per camera**: own layer for each player's feedback Volume, and only that layer in the player's Volume Mask. A global Volume on a shared layer hits every split-screen view.

**Teleport or cut**: the blend depends on position only, so a camera that jumps shows the new look at once. For a soft change drive the weight from code.

**Own values** that blend: a class like [PostEffectVolume.cs](../../templates/PostEffectVolume.cs). In a build only types that are in the Default Volume Profile take part; Unity adds new types when the Editor opens the project. Angles: linear blending from 350 to 10 degrees goes the long way.

Check by walking: outside, edge, half way, inside. Costs: [CPU side](../post-processing/postfx-cpu-side.md).

Sources: core 17.7 `VolumeManager.cs`, `VolumeParameter.cs`, `TextureCurve.cs`.
