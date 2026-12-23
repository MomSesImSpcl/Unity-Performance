# Vertex deformation: wind, bend, twist, billboard

Unity 6.7. Open for swaying plants, flags, tentacles, wobble, squash, camera-facing quads. The mesh needs enough vertices along the bend; a fragment shader cannot change the outline.

```hlsl
// wind: weight 0 at the root, 1 at the tip (vertex color R or height), windDir horizontal, length 1
float phase = TWO_PI * (dot(posWS.xz, windDir.xz) / _WaveLength - frac(_Time.y / _Period));
posWS += windDir * weight * _Amplitude * (0.4 + 0.6 * sin(phase));

// twist around Y, _Twist in radians per unit of height; turn the normal by the same angle
float s, c; sincos(posOS.y * _Twist, s, c);
posOS.xz = float2(c * posOS.x + s * posOS.z, c * posOS.z - s * posOS.x);

// bend a blade of height _Height towards +x without stretching it; _Bend = angle at the tip, not 0
float a = _Bend * posOS.y / _Height, r = _Height / _Bend;
posOS = float3(posOS.x * cos(a) + (1 - cos(a)) * r, sin(a) * (r - posOS.x), posOS.z);

// squash and stretch, volume kept: _Stretch 1.2 long, 0.8 flat
posOS *= float3(1 / sqrt(_Stretch), _Stretch, 1 / sqrt(_Stretch));
```

**Sign**: `position - time` moves the wave along windDir; with `+ time` gusts run into the wind.

```hlsl
// billboard; for upright trees and flames: up = float3(0, 1, 0)
float3 center = TransformObjectToWorld(float3(0, 0, 0));
float3 up = UNITY_MATRIX_V[1].xyz;
float3 right = normalize(cross(GetCameraPositionWS() - center, up));
posWS = center + (right * posOS.x + up * posOS.y) * _Scale;

// normal after any deformation: deform two neighbors as well
float3 B = cross(N, T);
float3 p0 = Deform(p), pt = Deform(p + T * 0.01), pb = Deform(p + B * 0.01);
N = normalize(cross(pt - p0, pb - p0));
```

Start values: plant 1 m high: amplitude 0.1 m, period 3 s, wave length 5 to 8 m, plus a flutter of a tenth of the amplitude at 4 times the speed on leaf edges. Grass bend 0.4 to 0.9 rad. Tentacle or tail: amplitude grows with the square of the distance from the root and the phase is delayed along it. Idle squash 0.97 to 1.03. Give every copy its own phase, for example from its world position.

**Graph**: Position World → displacement → Transform (World to Object, Type Position) → Vertex Position block. A world offset added to an object position turns with the object. **Rotate About Axis** turns a position or a normal around an axis through the origin: subtract the pivot first, add it after. Shipped sub graphs (sample Common): FoliageWind, BendDeformer, Billboard, BillboardCylindrical, GerstnerWave.

**Textures in the vertex stage** need an explicit mip: `SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, uv, 0)`, Graph Sample Texture 2D LOD. Vertex animation textures: column = vertex index, row = frame, sampled at texel centers. [VAT](../vfx/compute-particles-baked-vertex-animation.md).

**What goes wrong**
- Shadow, outline or soft-particle edge stays still: the depth, normals and shadow passes need the same function. [Passes](../shader-authoring/passes.md).
- Object vanishes near the screen edge: enlarge `Renderer.localBounds` by the amplitude.
- Lighting does not follow the bend: turn or rebuild the normal.
- Mesh tears open: neighboring vertices have different weights or split normals (inflate along a smooth normal stored in a vertex channel).
- Trail or smear with TAA: Graph Settings, Additional Motion Vectors, Time Based; in HLSL evaluate the previous frame's time.

[Vegetation](../shader-recipes/vegetation.md), [actor influence](interaction-fields.md).

Sources: Shader Graph 17.7 `RotateAboutAxisNode.cs`, sample sub graphs; URP `UniversalTarget.cs`; [stage inputs](../shaders/shader-stages-interpolators.md).
