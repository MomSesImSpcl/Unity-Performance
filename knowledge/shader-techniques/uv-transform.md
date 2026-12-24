# Translate, scale, rotate and repeat UVs

Unity 6.7. Open to scroll, tile, mirror, spin or swirl a texture or mask. **Sign rule: the picture does the opposite of what you do to the UV.** Adding an offset moves it back, a larger scale makes it smaller.

```hlsl
float2 TransformUV(float2 uv, float2 pivot, float2 tiling, float angle, float2 scroll)
{
    float s, c; sincos(angle, s, c);                   // radians
    float2 p = (uv - pivot) * tiling;
    p = float2(c * p.x + s * p.y, c * p.y - s * p.x);  // picture turns counter-clockwise
    return p + pivot - scroll;                         // picture moves along +scroll, in repeats
}
// scrolling: TransformUV(uv, 0.5, 2, 0, frac(_Speed.xy * _Time.y))
```

`frac` on the offset is safe because it is the same for all pixels, provided the texture repeats. The scroll follows the turned axes; to move along the surface axes, subtract it from `uv` before the call.

**Graph**
- **Rotate** (Center 0.5, Unit Radians or Degrees) computes exactly the rotation above. The textbook form `(c*x - s*y, s*x + c*y)` turns the picture the other way; do not mix the two in one effect.
- **Tiling And Offset** is `uv * Tiling + Offset`. It scales around UV (0,0), not the center, and a growing Offset moves the picture left and down: Time × speed → Negate → Offset.
- **Twirl** turns by `Strength * distance from Center` radians: Strength 3 to 6 for a vortex, animate it for a portal that opens.

**Non-square surfaces**: multiply `p.x` by width/height before the rotation and divide after it, otherwise a spinning picture shears. The same correction keeps [shapes](sdf-shapes.md) round.

**Repeat and mirror**: `cell = floor(p)` identifies the tile, `local = frac(p)` is the position in it, also for negative p. Mirrored repeat: `abs(frac(p * 0.5) * 2 - 1)`. Give each cell its own rotation or brightness with a hash of `cell`. [Patterns](patterns.md).

| Motion | Start value |
| --- | --- |
| Drifting fog, energy, magic | 0.03 to 0.05 repeats/s; a second layer at 1.5 times the tiling in another direction |
| Conveyor, stream, waterfall | 0.3 to 1 repeats/s |
| Rune ring | 0.2 rad/s, an inner ring at -0.13 |
| Shine over a button | one pass in 0.6 s, then 3 to 5 s pause: `t = saturate(frac(time / 4) * 4 / 0.6)` |

Two multiplied copies of one texture with different scale and speed hide the repetition; one scrolling copy always looks like a sliding picture.

**What goes wrong**
- Moves or turns the wrong way: sign rule.
- Thin line at every repeat: `frac` applied to the UV of a texture with mip maps. Leave the repetition to Wrap Mode Repeat.
- Jump once per cycle: the phase is not a whole number of repeats, or the texture does not tile.
- Streaks at the border: Wrap Mode Clamp with UV outside 0 to 1.
- Motion turns jerky after hours: wrap the time in C#. [Long-running time](../shaders/hlsl-procedural-math.md).
- A sprite in an atlas shows its neighbors: [atlas UV](atlas-uv.md).

Sources: Shader Graph 17.7 `RotateNode.cs`, `TwirlNode.cs`; [Tiling And Offset](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Tiling-And-Offset-Node.html).
