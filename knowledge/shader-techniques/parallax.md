# Layer parallax, height tracing and interior mapping

Unity 6.7. Open for cards with depth, windows with rooms behind them, deep cracks, ice, embossed signs. The surface looks deep while the outline of the mesh stays the same.

**View direction in tangent space** (surface to camera; x = +U, y = +V, z = out of the surface): `viewTS = float3(dot(V, T), dot(V, B), dot(V, N))`; Graph: View Direction, Space Tangent.

```hlsl
// depth and size in the same unit, for example a card of 2 x 2.8 with a layer 0.3 behind it
float2 ParallaxUV(float2 uv, float3 viewTS, float depth, float2 size)
{
    return uv - viewTS.xy / max(viewTS.z, 0.25) * depth / size;
}
```

**Sign: minus for depth behind the surface**, a negative depth floats in front. With plus the background pops out of the card. Start: background 0.15 to 0.3 of the card width behind, figure 0, sparks 0.05 in front. At 20 degrees tilt a depth of 0.1 widths shifts the layer by 3.6 % of the width; 0.02 is invisible. Draw layers larger than the frame (`(uv - 0.5) * 0.85 + 0.5`) so that the shift never shows their border. Compose from back to front with each layer's alpha; frame and text use the plain UV.

**Height map tracing** (1 = surface, 0 = deepest)

```hlsl
float2 TraceHeight(float2 uv, float3 viewTS, float depth)        // depth in UV units, 0.03 to 0.1
{
    const int N = 24;
    float2 dx = ddx(uv), dy = ddy(uv), stepUV = -viewTS.xy / max(viewTS.z, 0.2) * depth / N;
    float ray = 1, h = SAMPLE_TEXTURE2D_GRAD(_HeightMap, sampler_HeightMap, uv, dx, dy).r, last = h;
    for (int i = 0; i < N && h < ray; i++)
    {
        last = h; ray -= 1.0 / N; uv += stepUV;
        h = SAMPLE_TEXTURE2D_GRAD(_HeightMap, sampler_HeightMap, uv, dx, dy).r;
    }
    float over = h - ray, before = ray + 1.0 / N - last;
    return uv - stepUV * over / max(over + before, 1e-5);        // point between the last two steps
}
```

Use the returned UV for **all** maps. Visible slices: more steps or less depth. Graph: **Parallax Occlusion Mapping** (Amplitude in centimeters, Steps 16 to 32, Primitive Size = object size of the UV square) or the one-step **Parallax Mapping**, which reads the **Green** channel unless changed.

**Interior mapping**: a room behind every window, one quad, no extra geometry

```hlsl
float3 InteriorDir(float2 roomUV, float3 viewTS, float roomDepth)  // roomUV = uv * rooms; depth 1 = as deep as wide
{
    float3 pos = float3(frac(roomUV) * 2 - 1, 1);                   // window plane of a box -1..1
    float3 ray = -viewTS + 1e-5; ray.z /= roomDepth;
    float3 k = abs(1 / ray) - pos / ray;                            // distance to the three exit walls
    float3 hit = pos + ray * min(min(k.x, k.y), k.z);
    return float3(hit.xy, -hit.z);
}
```

Sample a room cubemap with it, or paint the walls: the component that is ±1 names the wall (z = 1 back, y = -1 floor), the other two are its UV; darken with `lerp(1, 0.4, dir.z * 0.5 + 0.5)`. Light on or off per room: hash of `floor(roomUV)`. The window frame uses the plain UV. Shipped: sub graph UVInteriorCubemap (Room Count, output Dir), graph InteriorCubemapping.

**What goes wrong**: layer moves the wrong way (sign, or tangents missing on the mesh); smearing at flat angles (raise the 0.25).

[Card depth](../shader-recipes/card-depth.md).

Sources: core 17.7 `PerPixelDisplacement.hlsl`, `ParallaxMapping.hlsl`; Shader Graph `UVInteriorCubemap.shadersubgraph`; [POM node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Parallax-Occlusion-Mapping-Node.html).
