# Distance, height and world position in an effect

Unity 6.7 / URP 17.7. Needs Inputs = Depth on the feature (Requirements in the Full Screen Pass).

```hlsl
float3 position;
bool surface = WorldPosition(uv, position);                 // from PostEffect.shader; false = sky
float meters = distance(position, GetCameraPositionWS());   // for fog, scanner, water
float forward = LinearEyeDepth(SampleSceneDepth(uv), _ZBufferParams); // along the view direction, for outlines, focus
float height = position.y;
```
- `meters` and `forward` differ at the screen border by up to 40 %: fog with `forward` moves when the camera turns. Use `meters`.
- The sky has a value too (the far plane). Decide what it gets: fog as 150 m, scanner nothing.
- In a graph: Position node (World) of a Fullscreen graph is this position. Do not rebuild it by hand.

**Typical uses**

| Effect | Formula |
| --- | --- |
| Distance fog | `1 - exp(-density * meters)` |
| Ground fog, valley mist | [height fog](../post-processing-recipes/environment-fog.md) |
| Ring that runs over the ground | `abs(distance(position, center) - radius)`: [scanner](../post-processing-recipes/vision.md) |
| Everything beyond a wall of time | `step(radius, distance(position, center))`: [time stop](../post-processing-recipes/gameplay-time.md) |
| Water: only the part of the view inside the water | [underwater](../shader-recipes/underwater-caustics.md) |
| Pattern that sticks to the world | `frac(position.xz)`; on the screen it would slide |
| Soft contact where two surfaces are near | `saturate((sceneForward - ownForward) / width)`, in the material of the glass or water |

**Wrong picture?** Show the value: `return frac(position);` gives a colored grid of 1 m that must stay fixed while the camera moves.

| You see | Cause |
| --- | --- |
| Grid moves with the camera | wrong matrix, or the effect runs in another camera than the depth |
| All white or black | Depth missing in Inputs; or MSAA depth not copied: turn on Depth Texture in the URP Asset |
| Upside down | uv flipped by hand; the template does not need that |
| Glass has the fog of the wall behind it | transparent things write no depth; fog in their material |
| Bands far away | near clip plane too small: 0.1 to 0.3 instead of 0.01 |

**Orthographic cameras**: `ComputeWorldSpacePosition` works, `LinearEyeDepth` and the Position node do not. Depth there: `lerp(_ProjectionParams.y, _ProjectionParams.z, raw)`, with `1 - raw` for reversed depth. View rays are parallel, so fog by distance from the camera makes no sense; use height.

HDRP positions are relative to the camera: add `_WorldSpaceCameraPos`.

More on screen-space limits: [screen-space effects](../post-processing/screen-space-effects.md), [correctness](../shaders/shader-correctness.md).
