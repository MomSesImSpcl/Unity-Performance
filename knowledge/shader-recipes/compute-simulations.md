# Simulations in a texture: patterns, ripples, paint, smoke flow

Unity 6.7. Open for reaction-diffusion skins, water ripples, painting on surfaces, flowing ink, cellular automata. Two textures, dispatch, swap, C#: [compute texture](../shader-authoring/compute.md). Not on WebGL 2; there use a double-buffered **Custom Render Texture** (own Shader Graph type) or a baked texture.

**Rules for all**: fixed steps (loop N dispatches per frame, never the frame time), RGHalf or ARGBHalf, clear at the start, wrap or clamp the neighbor index:
`float4 At(int2 p) { return _Previous[(uint2)(p + (int2)_Size) % _Size]; }` // wraps around

**Reaction-diffusion** (coral, zebra, brain, spots): x = A starts at 1 everywhere, y = B starts at 0 with squares of 1 (9 × 9 texels, one per 45 × 45)

```hlsl
float2 s = At(id.xy).xy;
float2 lap = -s + 0.2 * (At(id.xy + int2(1, 0)).xy + At(id.xy - int2(1, 0)).xy + At(id.xy + int2(0, 1)).xy + At(id.xy - int2(0, 1)).xy)
           + 0.05 * (At(id.xy + 1).xy + At(id.xy - 1).xy + At(id.xy + int2(1, -1)).xy + At(id.xy + int2(-1, 1)).xy);
float r = s.x * s.y * s.y;
s += float2(1.0 * lap.x - r + _Feed * (1 - s.x), 0.5 * lap.y + r - (_Kill + _Feed) * s.y);    // time step 1
_Output[id.xy] = float4(saturate(s), 0, 1);
```

| Look | Feed | Kill |
| --- | --- | --- |
| Coral lines that grow | 0.055 | 0.062 |
| Spots that divide | 0.0367 | 0.0649 |
| Maze, brain | 0.029 | 0.057 |

These stayed stable over 3500 steps (B between 0 and 0.43); feed 0.026 with kill 0.051 washes out to nothing. Coral and maze fill the area after about 3500 steps, spots need several times that; 10 to 20 steps per frame. Lines are about 16 texels apart. Show it with `smoothstep(0.15, 0.25, B)` as mask, B also as height for the [normal](../shader-techniques/normals.md). Vary feed with a painted map: spots turn into stripes.

**Ripples** (water, cloth hit, shield): x = height, y = height of the step before

```hlsl
float2 s = At(id.xy).xy;
float sum = At(id.xy + int2(1, 0)).x + At(id.xy - int2(1, 0)).x + At(id.xy + int2(0, 1)).x + At(id.xy - int2(0, 1)).x;
float next = s.x + (s.x - s.y) * 0.985 + 0.25 * (sum - 4 * s.x);        // 0.985 damping, 0.25 speed squared
next += _Drop.w * exp(-dot(id.xy - _Drop.xy, id.xy - _Drop.xy) / (_Drop.z * _Drop.z));    // one step only
_Output[id.xy] = float4(next, s.x, 0, 1);
```

The wave runs half a texel per step. Up to 0.5 it is stable, at 0.55 it explodes to NaN. Drop radius 4 texels, strength 0.5; 60 to 120 steps per second. Normal: `normalize(float3(hLeft - hRight, 2 / strength, hDown - hUp))`, strength 5. Walls: treat outside as 0 (reflects) or multiply the outer 16 texels by 0.95 (swallows).

**Paint and footprints**: `max(old, stamp)` with a decay in seconds, moving area: [interaction](../shader-techniques/interaction-fields.md). On a mesh: pass `RaycastHit.textureCoord`, brush in texels, needs UV without overlap.

**Flowing ink, smoke**: carry the color along a velocity: `next = _Previous.SampleLevel(sampler_LinearClamp, uv - velocity * dt / size, 0) * 0.995`. Velocity that never bunches up: turned gradient of a noise, `float2(dn/dy, -dn/dx)`. Looks like fluid without a pressure solver.

**Game of life**: alive with 3 neighbors, or with 2 if already alive; point filter, 8 steps per second.

**What goes wrong**: nothing grows (B never seeded, or 8-bit texture); pattern depends on the frame rate (one step per frame); lines at the border (index not wrapped).

[Synchronization](../shaders/compute-sync-atomics.md). Constants computed with a CPU version of both formulas, 128 × 128.
