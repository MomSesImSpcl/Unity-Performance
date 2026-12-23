// Procedural noise and 2D shapes. Put this file next to the shader and write: #include "ShaderNoise.hlsl"
// Noise takes a position measured in cells (uv * cells) and returns 0..1. Shapes take a centered position and return
// a signed distance in the same unit, negative inside. Needs no texture and no Unity include; works in every pipeline.
// SdfFill uses fwidth: fragment stage only, and not inside a loop or a branch.
#ifndef SHADER_NOISE_INCLUDED
#define SHADER_NOISE_INCLUDED

// ---------------------------------------------------------------------------------------------------------------- hash
// Integer hash (pcg3d): the same numbers on every GPU, unlike frac(sin()).
// Returns three independent values, each 0 <= value < 1. Use .x when one is enough.
float3 HashInt3(int3 p)
{
    uint3 v = uint3(p) * 1664525u + 1013904223u;
    v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
    v ^= v >> 16u;
    v.x += v.y * v.z; v.y += v.z * v.x; v.z += v.x * v.y;
    return float3(v >> 8u) * (1.0 / 16777216.0);
}

float3 HashInt2(int2 p) { return HashInt3(int3(p, 0)); }

float3 HashInt1(int p) { return HashInt3(int3(p, 0, 0)); }

// --------------------------------------------------------------------------------------------------------------- noise
float3 NoiseFade(float3 t) { return t * t * t * (t * (t * 6.0 - 15.0) + 10.0); }

float ValueNoiseSlice(int3 cell, float2 blend)
{
    float2 left = float2(HashInt3(cell).x, HashInt3(cell + int3(0, 1, 0)).x);
    float2 right = float2(HashInt3(cell + int3(1, 0, 0)).x, HashInt3(cell + int3(1, 1, 0)).x);
    float2 row = lerp(left, right, blend.x);
    return lerp(row.x, row.y, blend.y);
}

// Value noise: soft blobs. Range 0..1, mean 0.5.
float ValueNoise(float2 p)
{
    float2 cell = floor(p);
    return ValueNoiseSlice(int3(cell, 0), NoiseFade(float3(p - cell, 0.0)).xy);
}

// The same in 3D: for object space (no UV seams), or a 2D pattern that changes in place with p = float3(uv * cells, time).
float ValueNoise(float3 p)
{
    float3 cell = floor(p);
    float3 blend = NoiseFade(p - cell);
    int3 i = int3(cell);
    return lerp(ValueNoiseSlice(i, blend.xy), ValueNoiseSlice(i + int3(0, 0, 1), blend.xy), blend.z);
}

float GradientNoiseCorner(int2 cell, float2 offset)
{
    float angle = HashInt2(cell).x * 6.28318531;
    return dot(float2(cos(angle), sin(angle)), offset);
}

// Gradient (Perlin) noise: smoother and less blocky than value noise. Its signed range is +-sqrt(0.5), remapped here.
// Range 0..1, mean 0.5; 98 percent of the values lie in 0.17..0.83.
float GradientNoise(float2 p)
{
    float2 cell = floor(p);
    float2 f = p - cell;
    float2 blend = NoiseFade(float3(f, 0.0)).xy;
    int2 i = int2(cell);
    float low = lerp(GradientNoiseCorner(i, f), GradientNoiseCorner(i + int2(1, 0), f - float2(1, 0)), blend.x);
    float high = lerp(GradientNoiseCorner(i + int2(0, 1), f - float2(0, 1)),
                      GradientNoiseCorner(i + int2(1, 1), f - float2(1, 1)), blend.x);
    return 0.5 + 0.70710678 * lerp(low, high, blend.y);
}

// Voronoi cells. jitter 0 is a square grid, 1 is fully random.
// x: distance to the nearest point, 0..1.42 (mean 0.43). y: distance to the second nearest; y - x is 0 on a cell border.
// z: random id of the cell, 0..1, constant inside it: use it for a color or a time offset per cell.
float3 Voronoi(float2 p, float jitter)
{
    float2 cell = floor(p);
    float2 f = p - cell;
    float3 best = float3(8.0, 8.0, 0.0);
    [unroll]
    for (int y = -1; y <= 1; y++)
    {
        [unroll]
        for (int x = -1; x <= 1; x++)
        {
            float3 random = HashInt2(int2(cell) + int2(x, y));
            float2 offset = float2(x, y) + 0.5 + (random.xy - 0.5) * jitter - f;
            float square = dot(offset, offset);
            if (square < best.x)
                best = float3(square, best.x, random.z);
            else
                best.y = min(best.y, square);
        }
    }
    return float3(sqrt(best.xy), best.z);
}

// Fractal noise: each octave has twice the frequency and `gain` times the weight (0.5 is a good start, octaves 1..6).
// Divided by the sum of the weights, so the range stays 0..1 for every octave count.
// Octaves average out: with 4 octaves 98 percent of the values lie in 0.29..0.71. Stretch before a threshold, for
// example saturate(Fbm(p, 4, 0.5) * 1.8 - 0.4).
float Fbm(float2 p, int octaves, float gain)
{
    float sum = 0.0;
    float weight = 1.0;
    float total = 0.0;
    for (int i = 0; i < octaves; i++)
    {
        sum += weight * GradientNoise(p);
        total += weight;
        weight *= gain;
        // Doubles the frequency and turns by 37 degrees, which hides the grid.
        p = float2(1.6 * p.x - 1.2 * p.y, 1.2 * p.x + 1.6 * p.y) + 17.3;
    }
    return sum / max(total, 1e-5);
}

// The same with 3D value noise.
float Fbm(float3 p, int octaves, float gain)
{
    float sum = 0.0;
    float weight = 1.0;
    float total = 0.0;
    for (int i = 0; i < octaves; i++)
    {
        sum += weight * ValueNoise(p);
        total += weight;
        weight *= gain;
        p = p.yzx * 2.0 + 17.3;
    }
    return sum / max(total, 1e-5);
}

// ------------------------------------------------------------------------------------------------ 2D signed distances
float SdCircle(float2 p, float radius) { return length(p) - radius; }

// halfSize includes the corners. radius is clamped to the shorter half side.
float SdRoundedBox(float2 p, float2 halfSize, float radius)
{
    radius = clamp(radius, 0.0, min(halfSize.x, halfSize.y));
    float2 q = abs(p) - (halfSize - radius);
    return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - radius;
}

// Line from a to b with round ends.
float SdSegment(float2 p, float2 a, float2 b, float radius)
{
    float2 pa = p - a;
    float2 ba = b - a;
    return length(pa - ba * saturate(dot(pa, ba) / max(dot(ba, ba), 1e-8))) - radius;
}

// Star with its first tip up. points: 3 or more. inner: radius of the notches, between 0 and outer.
// inner = outer * cos(PI / points) gives a regular polygon.
float SdStar(float2 p, float outer, float inner, float points)
{
    float sector = 3.14159265 / points;
    // Angle to the nearest tip: every sector folds onto one edge.
    float angle = abs(frac(atan2(p.x, p.y) / (2.0 * sector) + 0.5) - 0.5) * 2.0 * sector;
    float2 q = length(p) * float2(sin(angle), cos(angle)) - float2(0.0, outer);
    float2 edge = inner * float2(sin(sector), cos(sector)) - float2(0.0, outer);
    float toEdge = length(q - edge * saturate(dot(q, edge) / dot(edge, edge)));
    return q.y * edge.x - q.x * edge.y > 0.0 ? toEdge : -toEdge;
}

// Joins two shapes; blend is the width of the soft joint, in the unit of the distances. Never larger than min(a, b).
float SdSmoothUnion(float a, float b, float blend)
{
    blend = max(blend, 1e-5);
    float h = max(blend - abs(a - b), 0.0) / blend;
    return min(a, b) - 0.25 * blend * h * h;
}

// Antialiased coverage of a shape: 1 inside, 0 outside, one screen pixel of transition. Range 0..1.
// Outline of width w: SdfFill(abs(d) - 0.5 * w).
float SdfFill(float d) { return saturate(0.5 - d / max(fwidth(d), 1e-5)); }

#endif
