# Ray marching: 3D shapes and volumes inside a box

Unity 6.7 / URP 17.7. Open for blobs, clouds in a jar, fog volumes, planets with atmosphere, impossible geometry. Setup: a **cube mesh** (size 1), material with **Cull Front** (works with the camera inside), the ray runs in object space from -0.5 to 0.5. No loop nodes exist in Shader Graph: use one Custom Function.

```hlsl
float Scene(float3 p)                                   // distance, negative inside; one shape per line
{
    float ball = length(p - float2(0.15, 0).xyy) - 0.2;
    float3 q = abs(p + float3(0.15, 0, 0)) - 0.13;
    float box = length(max(q, 0)) + min(max(q.x, max(q.y, q.z)), 0) - 0.03;
    float h = max(0.2 - abs(ball - box), 0) / 0.2;
    return min(ball, box) - 0.05 * h * h;               // soft joint of width 0.2
}
// ray through this pixel; range.x = entry, range.y = exit of the box
void BoxRay(float3 posOS, out float3 ro, out float3 rd, out float2 range)
{
    float3 forward = normalize(mul((float3x3)UNITY_MATRIX_I_M, GetViewForwardDir()));
    ro = IsPerspectiveProjection() ? TransformWorldToObject(GetCameraPositionWS()) : posOS - forward * 2;
    rd = normalize(posOS - ro) + 1e-6;
    float3 n = -ro / rd, k = abs(0.5 / rd), near = n - k, far = n + k;
    range = float2(max(max(near.x, max(near.y, near.z)), 0), min(far.x, min(far.y, far.z)));
}
float Trace(float3 ro, float3 rd, float2 range)         // distance of the hit, -1 = nothing
{
    float t = range.x;
    for (int i = 0; i < 64 && t < range.y; i++)
    {
        float d = Scene(ro + rd * t);
        if (d < 0.001) return t;
        t += d;                                         // noise or stretching in Scene: d * 0.6
    }
    return -1;
}
float3 SceneNormal(float3 p)
{
    float2 e = float2(0.001, 0);
    return normalize(float3(Scene(p + e.xyy) - Scene(p - e.xyy), Scene(p + e.yxy) - Scene(p - e.yxy),
                            Scene(p + e.yyx) - Scene(p - e.yyx)));
}
```

Fragment: `if (t < 0) discard;` then light with `TransformObjectToWorldNormal(SceneNormal(p))`. Torus: `length(float2(length(p.xz) - 0.3, p.y)) - 0.1`. Merge and repeat: [composition](sdf-composition.md).

**Fits into the scene**: opaque queue, output `SV_Depth`: `float4 c = TransformObjectToHClip(p); depth = c.z / c.w;`, on OpenGL `* 0.5 + 0.5`.

**Volume** (smoke, cloud, glow)

```hlsl
float4 March(float3 ro, float3 rd, float2 range, float2 pixel)
{
    const int STEPS = 32;
    float ds = max(range.y - range.x, 0) / STEPS, through = 1; float3 sum = 0;
    float t = range.x + ds * InterleavedGradientNoise(pixel, 0);     // hides the slices
    for (int i = 0; i < STEPS; i++, t += ds)
    {
        float a = 1 - exp(-Density(ro + rd * t) * _Thickness * ds);  // independent of the step count
        sum += through * a * _FogColor.rgb; through *= 1 - a;
    }
    return float4(sum, 1 - through);                                 // Blend One OneMinusSrcAlpha
}
```

Density example: `saturate(1 - length(p) * 2) * saturate(noise * 2 - 0.6)`, 3D noise with 4 to 6 cells moving upwards, `_Thickness` 8 to 20. Volume form comes from light: take a second density sample 0.1 towards the light and darken with `exp(-that * 3)`. Stop at solid objects: `range.y = min(range.y, length(TransformWorldToObject(SceneWorldPosition(uv)) - ro))`. [Depth](depth.md).

**What goes wrong**: holes or eaten edges (too few steps, or no true distance); rings (no jitter); effect vanishes inside the box (Cull Back); picture sticks to the screen (ray in screen instead of object space).

[Noise](noise.md), [details](../authoring/shaders-raymarch-noise.md).

Sources: [Distance functions](https://iquilezles.org/articles/distfunctions/); URP 17.7 `ShaderVariablesFunctions.hlsl`, core `Random.hlsl`.
