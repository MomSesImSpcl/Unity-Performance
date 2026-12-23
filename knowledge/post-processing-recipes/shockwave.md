# Shockwave, ripple, gravity lens

Unity 6.7 / URP 17.7. A ring that bends the picture. It needs something to bend: over an empty sky it is invisible, so pair it with dust, light or debris.

| Use | Radius (screen heights) | Width | Push | Duration |
| --- | --- | --- | --- | --- |
| Explosion | 1.2 | 0.09 | 0.035 | 0.6 s |
| Spell, landing | 0.4 | 0.05 | 0.018 | 0.35 s |
| Slow magic pulse | 0.8 | 0.15 | 0.02 | 1.2 s |
| Black hole, gravity | fixed 0.15 | 0.25 | -0.08 | stays |

**Push must stay below width / 1.5**, or the picture folds over itself. Positive push moves the picture outward; the minus in the code is right, because shifting the sample inward moves the picture outward.

[PostEffect template](conventions.md):

```hlsl
// Before post. _Event.xy = center in the viewport, w = seconds
float3 Effect(float2 uv)
{
    const float reach = 1.2, width = 0.09, push = 0.035;
    float2 p = Centered(uv) - Centered(_Event.xy);
    float r = length(p), radius = reach * (1 - exp(-_Event.w * 3));
    float ring = 1 - smoothstep(0, width, abs(r - radius));
    float fade = exp(-_Event.w * 2.5) * _Strength;
    float2 bend = p / max(r, 1e-4) * float2(_ScreenSize.y / _ScreenSize.x, 1) * ring * push * fade;
    float3 color = float3(Source(uv - bend * 1.2).r, Source(uv - bend).g, Source(uv - bend * 0.8).b);
    return color * (1 + 0.35 * ring * fade);
}
```
```csharp
static readonly int EventId = Shader.PropertyToID("_Event");
Vector3 view = camera.WorldToViewportPoint(hitPoint);
if (view.z > 0) Shader.SetGlobalVector(EventId, new Vector4(view.x, view.y, 0, Time.time - startTime));
else volume.weight = 0; // behind the camera
```
Size by distance: multiply reach, width and push by `Mathf.Clamp(8 / view.z, 0.2f, 1)`.

**On the ground or through the room** (a wave that hugs walls): use the world distance from [time stop](gameplay-time.md) instead of the screen ring.

- Looks like a glass bubble: ring too wide or too slow; the first third of the way must take a tenth of a second.
- Blocky steps in Shader Graph: the URP Sample Buffer node does not filter: [full-screen graph](../post-processing-authoring/fullscreen-graph.md).
- UI bends too: draw it with an Overlay canvas or an Overlay camera.
- Only one object should shimmer (hot engine, portal): a material with [distortion on particles](../particle-techniques/erosion-distortion.md), not the whole screen.
