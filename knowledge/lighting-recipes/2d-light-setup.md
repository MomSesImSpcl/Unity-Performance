# 2D light: set up a lit 2D scene, and why 2D lights or shadows do not work

Unity 6.7 / URP 17.7. Needs a **2D Renderer** in the URP asset and sprites with the material Sprite-Lit-Default. Moods with values: [2D light moods](2d-light-moods.md). Cost: [2D lights](../2d/2d-lights-profiling.md).

## First steps
1. GameObject > Light > **Global Light 2D**. Without any 2D light sprites show at full brightness; after the first torch every sorting layer that no light reaches is black. The Global light is the ambient light.
2. Set its intensity to the darkness you want, between 0.15 (dungeon) and 1 (day). Light 1 = the colors of the sprite.
3. GameObject > Light > **Spot Light 2D** for each lamp. Radius Outer starts at **1 unit**: set 5 to 9 for a room.
4. Give characters their own sorting layer and a brighter Global light only for it, so that they stay readable.
5. Bloom: a Volume, and Post Processing on the camera.

| Setting | Default | Torch |
| --- | --- | --- |
| Radius inner / outer | 0 / 1 | 0 to 0.5 / 5 to 9 |
| Falloff Strength | 0.5 | 0.6 |
| Shadows: Strength, Softness | 0.75, 0.3 | 0.85 to 0.95, 0.15 to 0.3 |
| Normal Map Quality | Disabled | Fast, if the sprites have normal maps |
| Target Sorting Layers | all layers that existed when the light was made | all |

In code `Light2D.color` takes linear values: use `color.linear` for a color you picked by eye.

## 2D lights do nothing
- The menu entries are gray, or nothing changes: the URP asset uses a 3D renderer.
- The sprite has an unlit material.
- The sprite's sorting layer is not in Target Sorting Layers. A layer that was added later is missing in all older lights.
- 3D meshes: a 2D light reaches them only with the shader **Mesh2D-Lit-Default**, not with URP Lit.

## The whole 2D scene is too dark or black
No Global light, or one that does not target every layer. Raise it before you raise the torches.

## No 2D shadow
1. Component **Shadow Caster 2D** on the wall, crate or character.
2. The sorting layer of the **floor** is ticked in the light **and** in the caster.
3. The light is not Global (these never cast shadows) and its radius reaches the object.
4. Tilemap: `TilemapCollider2D` and `CompositeCollider2D` on the object **before** you add the caster; otherwise it is one big rectangle.
5. Many blocks side by side: one `CompositeShadowCaster2D` on the parent.
6. A caster added by code in a build is only a rectangle: put it into the prefab.

2D shadows always run away from the light to the edge of its circle. Short or fixed sun shadows need a second, darkened sprite or a Shadow2D Shader Graph.
