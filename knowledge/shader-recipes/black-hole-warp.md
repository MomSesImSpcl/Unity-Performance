# Black hole, gravity lens, warp speed

Unity 6.7 / URP 17.7. Open for black holes, bent space, wormholes, hyperspace jumps. Pictures, not physics. Orbiting dust: [particle cosmic](../particle-recipes/cosmic.md).

**Black hole on one camera-facing quad.** Unlit, Transparent, Alpha 1, Opaque Texture on. Black circle, bent background, bright disk, and the far side of the disk folded over the top: without that arc it is only a planet with a ring.

```hlsl
static const float R = 0.32;                                             // shadow radius, quad = -1.3 to 1.3
float3 Disk(float dr, float angle, float side, float t)                  // dr = distance on the disk
{
    float turn = angle - t * 0.9 / dr;                                   // inner parts turn faster
    float n = saturate(Fbm(float3(cos(turn) * 1.2, sin(turn) * 1.2, dr * 16), 3, 0.55) * 1.8 - 0.4);
    float heat = smoothstep(R * 1.25, R * 1.5, dr) * exp(-(dr - R * 1.4) * 3.2) * (0.35 + 1.2 * n);
    heat *= 1 - 0.75 * side;                                             // left side comes toward us: brighter
    return lerp(float3(1, 0.25, 0.04), float3(1, 0.85, 0.6), saturate(heat)) * heat * 2.4;
}
float3 BlackHole(float2 uv, float2 screenUV, float2 screenPerQuad, float t)
{
    float2 p = (uv - 0.5) * 2.6; float r = max(length(p), 1e-3), a = atan2(p.y, p.x), side = p.x / r;
    float edge = smoothstep(1.3, 0.8, r);                                // everything ends inside the quad
    float2 bend = -p * R * R * 1.6 / (r * r) * edge, disc = float2(p.x, p.y * 5.5);   // disk seen almost from the side
    float3 col = SampleSceneColor(screenUV + bend / 2.6 * screenPerQuad) * smoothstep(R, R * 1.25, r);
    if (p.y < 0 || r > R) col += edge * Disk(length(disc), atan2(disc.y, disc.x), side, t);
    if (r > R) col += edge * Disk(R * 1.35 + abs(r - R * 1.18) * 2.2, a, side, t);    // folded arc
    return col + float3(1, 0.8, 0.55) * exp(-abs(r - R * 1.06) * 90) * 2;            // thin ring of light
}
```

`screenPerQuad = float2(ddx(screenUV.x) / ddx(uv.x), ddy(screenUV.y) / ddy(uv.y))` for a quad that is not rolled. Only a [star sky](space-scenes.md) or another busy background shows the bending.

**Gravity lens alone** (time bubble, wormhole mouth): only the `bend` part and a thin rim in one color.

**Warp speed** (full-screen pass, added to the picture)

```hlsl
float3 Warp(float2 uv, float aspect, float speed, float t)               // speed 0..1
{
    float2 p = (uv - 0.5) * 2 * float2(aspect, 1); float r = max(length(p), 1e-3), a = atan2(p.y, p.x) / 6.2831853 + 0.5;
    float3 col = float3(0.3, 0.5, 1) * exp(-r * 6) * 0.8 * speed;        
    for (int i = 0; i < 3; i++)
    {
        float n = 90 + 60 * i; float3 h = HashInt2(int2((int)floor(a * n), i));       // one streak per direction
        float head = pow(frac(h.x + t * (0.6 + 0.6 * h.y)), 2.5) * 2.2;  // slow far away, then fast
        float tail = head * lerp(0.97, 0.55, speed);  // point becomes a line
        float s = smoothstep(tail, head, r) * step(r, head) * saturate(1 - abs(frac(a * n) - 0.5) * 2) * (h.z > 0.45);
        col += s * lerp(float3(0.3, 0.5, 1), 1, s) * 3 * saturate(r * 3);
    }
    return col;
}
```

The outer end is bright and sharp, the tail points to the center. **Jump**: 1. gather 0.6 s: speed 0 to 0.3, field of view 60 to 55. 2. burst 0.15 s: speed 1, field of view 85, white flash 0.05 s. 3. tunnel: speed 0.8, [radial blur](../post-processing/blur-backgrounds-ui.md) or sample DistortTunnel (URP Package Samples). 4. exit: flash, speed 0 in 0.3 s. Integrate phase in C# when the speed changes, `t * speed` jumps.

**What goes wrong**: gray hole (additive instead of alpha 1); streaks look like rain (no slow start in the center).

Code rendered outside Unity.
