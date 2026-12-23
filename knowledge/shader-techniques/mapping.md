# Planar, polar, cylindrical, spherical and triplanar mapping

Unity 6.7. Open when a mesh has no useful UVs or a pattern has to run around something. Object-space position sticks to the object; world-space position keeps the same texel size on every object but slides over moving ones. HDRP: Position node, Space Absolute World.

```hlsl
// polar: turns 0..1 counter-clockwise from +U, radius 0.5 at the edge of the quad
float2 p = uv - 0.5;
float2 polar = float2(frac(atan2(p.y, p.x) / TWO_PI), length(p));
// cylinder around Y: u once around, v along the height
float2 cyl = float2(atan2(posOS.z, posOS.x) / TWO_PI, posOS.y / _Height + 0.5);
// globe seen from outside: v = 1 at the north pole
float3 d = normalize(posOS);
float2 globe = float2(atan2(d.z, d.x) / TWO_PI, 1 - acos(clamp(d.y, -1, 1)) / PI);
// sky seen from inside, lat-long picture; V points to the camera
float2 sky = DirectionToLatLongCoordinate(-V);
```

`acos(y)/PI` without the `1 -` puts the picture upside down. The globe line mirrors a sky left to right. Multiply u only by whole numbers, otherwise a cut shows. Rings from the radius, spokes from `turns * count`, spirals from their sum. [Patterns](patterns.md).

**Seam**: u jumps from 1 to 0 on one line and the mip level collapses there to a thin wrong-colored line. With Wrap Mode Repeat take the version that does not jump: `u = fwidth(t) <= fwidth(frac(t)) ? t : frac(t);` with t = atan2 turns. Graph: Sample Texture 2D, Mip Sampling Mode Gradient with DDX and DDY of a continuous coordinate. Poles and the polar center converge to a point: cover or fade them.

**Triplanar**

```hlsl
float3 q = posWS * _TilesPerMeter;
float3 w = pow(abs(N), 4); w /= w.x + w.y + w.z;       // 4 soft, 8 tight
float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, q.zy) * w.x
           + SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, q.xz) * w.y
           + SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, q.xy) * w.z;
```

The X projection is `zy`, not `yz`: with `yz` bricks and wood grain lie on their side. Lettering is mirrored on the back faces: `u *= sign(N.x)` for zy, `u *= -sign(N.z)` for xy.

**Graph nodes and their differences**
- **Polar Coordinates**: Out.x = distance × **2** × Radial Scale, Out.y = angle -0.5 to 0.5 × Length Scale, 0 at **+V**, running **clockwise**. Radius first, angle second.
- **Triplanar**: Blend starts at 1, which looks washed out; use 4 to 8. Set Input Space; for normal maps set Type Normal, never blend the encoded colors. [Normals](normals.md).
- Shipped sub graphs (sample Feature Examples, folder Common): UVLatLong, UVTriplanar with UVTriplanarNormalTransform, UVSphereMap.

Start values: rock and ground 0.3 to 1 tile per meter, a rune circle 6 to 12 symbols around.

**What goes wrong**: texture swims over a moving object (world space, use object space); long streaks on slopes (planar, use triplanar); blurry mix everywhere (blend too low); texel size changes with the object scale (object space, multiply by the scale).

Sources: Shader Graph 17.7 `PolarCoordinatesNode.cs`, `TriplanarNode.cs`, `UVLatLong.shadersubgraph`; core `Common.hlsl`; [Triplanar node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Triplanar-Node.html).
