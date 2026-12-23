# Focus, depth of field, miniature look

Unity 6.7 / URP 17.7. Blur says "look here". In play, blur only what the player does not need; strong focus belongs to cutscenes, dialogs, aiming and photo mode.

**Depth of Field, mode Bokeh**: radius of the background blur in pixels at 1080p; below 3 nobody sees it, 14 is the maximum.

| Focus distance | 50 mm f/5.6 | 50 mm f/2 | 85 mm f/2.8 | 135 mm f/2.8 |
| --- | --- | --- | --- | --- |
| 1 m | 7 | 14 | 14 | 14 |
| 3 m | 2 | 6 | 12 | 14 |
| 5 m | 1 | 4 | 7 | 14 |
| 10 m | 1 | 2 | 4 | 9 |

- Third person, hero at 4 to 5 m: 85 mm, f/2.8. Close dialog at 1.5 m: 50 mm, f/2.8. Wide landscape: none.
- More blur: smaller f-number, longer focal length, nearer focus. The focal length of the override is independent of the camera's field of view.
- **Mode Gaussian**: only the far side blurs, from Start to End in meters: Start 25, End 80, Max Radius 1.5. Cheap, safe for gameplay.
- Not visible in the Scene view, wrong with orthographic cameras. Transparent objects take the blur of what is behind them.

**Moving the focus**
```csharp
[SerializeField] Transform target; [SerializeField] Volume volume; [SerializeField] Camera view;
DepthOfField focus; float speed;
void Start() => volume.profile.TryGet(out focus);
void LateUpdate()
{
    float wanted = Vector3.Dot(target.position - view.transform.position, view.transform.forward);
    focus.focusDistance.value = Mathf.SmoothDamp(focus.focusDistance.value, Mathf.Max(wanted, 0.1f), ref speed, 0.25f);
}
```
Distance along the view direction, to the eyes and not to the feet. 0.25 s feels like a hand on the lens; a cut needs a jump.

**Miniature (tilt shift)** in the [PostEffect template](conventions.md); camera high, 35 to 50 degrees down, saturation +25:

```hlsl
// Before post
float3 Effect(float2 uv)
{
    float radius = smoothstep(0.08, 0.42, abs(uv.y - 0.45)) * 0.018 * _Strength;   // sharp band at 45 % height
    float turn = InterleavedGradientNoise(uv * _ScreenSize.xy, 0) * TWO_PI;
    float2 round = float2(_ScreenSize.y / _ScreenSize.x, 1);
    float3 sum = 0;
    for (int i = 0; i < 20; i++)
    {
        float angle = turn + i * 2.4;
        sum += Source(uv + float2(cos(angle), sin(angle)) * round * sqrt((i + 0.5) / 20) * radius);
    }
    return sum / 20;
}
```
Bars for widescreen: two black UI images, height `(1 - 1.7778 / 2.39) / 2` = 12.8 % each on a 16:9 screen; no shader needed.
