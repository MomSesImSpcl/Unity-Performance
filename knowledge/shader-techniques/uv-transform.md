# Translate, scale, rotate and repeat UVs

Unity 6.7, Graph/HLSL, vertex or fragment except derivative filtering. Let u be UV0, c a pivot, s a scale, o an offset. Texture wrapping/import and coordinate units are part of the technique.

**HLSL model**: `p=(u-c)*s`; rotate with `float2(cos(a)*p.x-sin(a)*p.y, sin(a)*p.x+cos(a)*p.y)`; then add c and o. Angle a is radians here. Transform order changes the result: scaling a translated coordinate also scales its offset. Use negative scale for mirroring around the chosen pivot.

**Graph flow**: UV → Subtract pivot → Multiply scale → Rotate (Center 0, explicit radians/degrees setting) → Add pivot → Add offset → texture UV. Alternatively use Tiling And Offset for scale/translation; its scale is about the UV origin unless the pivot is handled explicitly. Keep node angle units consistent with C#/material controls.

For scrolling, set `o=velocityUVPerSecond*elapsedSeconds`; use different signed vectors for layered motion. Use a normalized repeating phase when the source tiles, or an explicit one-shot progress for a reveal. Do not frac a non-repeating image unless repetition is desired. Tile noise and flow textures seamlessly; Clamp a non-repeating card/artwork as appropriate.

A repeated coordinate `cell=floor(p)`, `local=frac(p)` separates tile identity from location. A negative coordinate's frac remains in [0,1), unlike a signed remainder operation. Bound neighbor sampling to the intended atlas cell; sampler Repeat/Clamp acts on the entire texture. [Atlas coordinates](atlas-uv.md).

For aspect-correct circles/rotations, first scale the chosen coordinates into equal physical units, perform the operation, then transform back. A rotation in a non-square UV rectangle otherwise looks elliptical. [SDF shapes](sdf-shapes.md).

Controls: tiling, pivot, rotation, UV velocity and phase; default neutral scale (1,1), pivot (.5,.5), angle/offset 0. Suggested motion rates depend on texture/camera size. Avoid division by zero when constructing inverse transforms. Keep high-frequency scrolling and seam derivatives under the [existing sampling/numerical constraints](../shaders/texture-sampling.md).

Applications: conveyor belts, waterfalls, vehicle displays, spell masks, UI highlights and environmental patterns. Verify direction with a labeled arrow/grid; test arbitrary pivots, negative scale, repeated edges and pause/replay.

Sources: [Book of Shaders matrices](https://thebookofshaders.com/08/), [Tiling And Offset](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Tiling-And-Offset-Node.html).
