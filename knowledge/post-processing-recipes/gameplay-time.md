# Slow motion, time stop, rewind, focus mode

Unity 6.7 / URP 17.7. The effect must say "time changed" at the first frame, then get out of the way.

| Mode | Look | Timing (unscaled time) |
| --- | --- | --- |
| Slow motion, bullet time | saturation -30, contrast 12, temperature -10, fringes 0.35, vignette 0.3 | in 0.12 s, out 0.35 s |
| Time stop | world loses color behind a growing front (below) | front reaches everything in 1 to 1.5 s, back in 0.4 s |
| Rewind | [video tape look](style-retro.md), [glitch rows](glitch.md) 0.3 | hard cut in, 0.2 s out |
| Hit stop, not for every hit | nothing while the time stands; then the [impact](speed-impact.md) | [which hits, how long](../game-feel/hit-stop-time.md) |
| Focus, aim | background blur 0.5, saturation -20 except targets | in 0.2 s |

- Drive every value with `Time.unscaledDeltaTime`; with a scaled clock the effect freezes together with the game. Skip the step while the game is [paused](../post-processing-authoring/effect-lifecycles.md).
- URP's Motion Blur gets weaker in slow motion on its own because things move less per frame. That is right; do not add a fake one.
- Rewind and time stop need stored game state. Post only shows them.

**Time stop** in the [PostEffect template](conventions.md). Set `_Event` = hero position, w = seconds since the start; run w backwards to end it.

```hlsl
// Before post, Inputs: Depth
float3 Effect(float2 uv)
{
    float3 color = Source(uv), position;
    bool surface = WorldPosition(uv, position);
    float radius = 80 * (1 - exp(-1.3 * _Event.w * _Event.w));
    float d = surface ? distance(position, _Event.xyz) : 70;      // the sky turns last
    float inside = smoothstep(radius, radius - 0.6, d);
    float front = exp(-abs(d - radius) * 2.2);
    float3 frozen = Luminance(color) * float3(0.72, 0.9, 1.2);
    return lerp(color, frozen, inside * 0.92 * _Strength) + front * float3(0.25, 0.7, 1.4) * _Strength;
}
```
0.92 keeps a rest of color, so that red enemies stay different from green plants. The front color is above 1 and blooms.

- Only some things stay colored (hero, clues): draw them later with an Overlay camera, or give them a [mask](../post-processing-authoring/masks-inputs.md).
- Front invisible outdoors: raise 2.2 to 0.8 (wider). Depth-less objects such as glass and particles take the color of what is behind them.
- 2D or orthographic: use a circle on the screen, `length(Centered(uv) - Centered(_Event.xy))`, instead of the depth.
