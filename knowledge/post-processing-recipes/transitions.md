# Transitions: fade, iris, wipe, burn

Unity 6.7 / URP 17.7. Out 0.35 s, hold until the scene is ready but at least 0.1 s, in 0.5 s. Out accelerates (`t * t`), in slows down (`1 - (1 - t) * (1 - t)`).

| Wish | Use |
| --- | --- |
| Plain fade | a black UI Image over everything, alpha 0 to 1: no post needed, covers the UI too |
| Fade that feels like film | Post Exposure to -10 on a Volume: lamps go last |
| Fade to white, memory | Post Exposure +4 with bloom +1, then a white UI Image |
| Iris, wipe, burn | code below |
| From one picture to the next | `ScreenCapture.CaptureScreenshotIntoRenderTexture` at the end of the frame, show it as a UI RawImage above the new scene, fade its alpha |

[PostEffect template](conventions.md); `_Strength` 0 = open, 1 = covered. Both ends are exact, no pixel is left over.

```hlsl
// After post
float3 Effect(float2 uv)
{
    const float soft = 0.03;
    float iris = 1 - length(Centered(uv)) / length(Centered(1));   // closes from the border to the middle
    float wipe = uv.x;                                             // from left to right
    float burn = Noise(uv * 7) * 0.7 + Noise(uv * 23) * 0.3;       // eats holes
    float field = iris;                                            // choose one of the three
    float edge = lerp(-soft, 1, _Strength);
    float open = smoothstep(edge, edge + soft, field);
    float rim = open * (1 - open) * 4;                             // glowing border for burn
    return lerp(float3(0, 0, 0), Source(uv), open) + rim * float3(1.6, 0.4, 0.05) * step(0.5, field == burn);
}
```
- Iris on the hero: use `Centered(uv) - Centered(_Event.xy)` and divide by the longest distance to a corner.
- Slanted wipe: `field = saturate((uv.x + uv.y * 0.3) / 1.3)`. Blinds: `frac(uv.x * 12) * 0.3 + uv.x * 0.7`.
- UI must be covered as well: this pass does not reach an Overlay canvas. Fade the UI with a CanvasGroup at the same time.
- Load the scene while covered, and wait one extra frame: the first frame of a new scene often stutters.
- Clock: unscaled time, or a paused game never opens again. On a cancel, continue from the current strength.
