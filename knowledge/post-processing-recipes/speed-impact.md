# Speed, dash, impact, explosion

Unity 6.7 / URP 17.7. Speed = the borders stretch and the middle stays sharp. Impact = one bright, short moment, then silence.

| Moment | Values | Timing |
| --- | --- | --- |
| Sprint | zoom blur 0.25, field of view +6 | in 0.4 s, out 0.3 s |
| Dash, boost | zoom blur 0.8, field of view +12, fringes 0.4 | in 0.05 s, hold 0.12 s, out 0.25 s |
| Heavy hit | hit stop 0.06 s, exposure +0.6 for 0.05 s, fringes 0.7, vignette 0.3 | fringes gone after 0.25 s |
| Explosion close by | exposure +1.2, bloom +1, [shockwave](shockwave.md) | flash 0.08 s, smoke and saturation -40 for 1 to 2 s |
| Car, flight | Motion Blur Camera And Objects, intensity 0.6, clamp 0.08 | always |

Curves: fast in, slow out: `x = 1 - age / length; strength = x * x`. Two values that move together (field of view and blur) sell the speed far better than one strong one.

**Zoom blur** in the [PostEffect template](conventions.md):

```hlsl
// Before post
float3 Effect(float2 uv)
{
    float free = smoothstep(0.12, 0.75, length(Centered(uv)));    // sharp middle
    float2 reach = (0.5 - uv) * 0.18 * free * _Strength;
    float jitter = InterleavedGradientNoise(uv * _ScreenSize.xy, 0);
    float3 sum = 0;
    for (int i = 0; i < 8; i++) sum += Source(uv + reach * (i + jitter) / 8);
    return sum / 8;
}
```
- Point the center at the place you move to, not always at the screen center: replace 0.5 by a viewport position.
- Grain in the blur: temporal anti-aliasing removes it; without it use 12 samples.
- Drawn speed lines for anime and comics: [screen looks](../shader-recipes/fullscreen-stylization.md).
- URP Motion Blur works only in Play mode and not in the Scene view; Camera And Objects needs motion vectors and does nothing in the 2D Renderer.

- Nausea: field of view changes and camera shake need an off switch; keep the horizon still.
- A white flash hides the thing that hit the player: let exposure peak at +0.6 indoors and keep silhouettes.
- Hit feels weak: first the hit stop and the sound, then more post.
