# Compute shader for picture effects

Unity 6.7 / URP 17.7. Rarely needed. Take the [PostEffect template](renderer-volume.md) for everything that calculates one pixel from a few others. Compute pays off for: brightness of the whole picture (eye adaptation, histogram), wide blurs with shared memory, simulations (fluid, ripples), sorting.

**Before you start**: [fragment or compute](../post-processing/postfx-compute.md), [dispatch](../shaders/compute-dispatch.md), [groups](../shaders/compute-groupshared.md). WebGL has no compute.

**Smallest kernel**
```hlsl
#pragma kernel Main
Texture2D<float4> _Input;
RWTexture2D<float4> _Output;
uint2 _Size;
float _Strength;
[numthreads(8, 8, 1)]
void Main(uint3 id : SV_DispatchThreadID)
{
    if (any(id.xy >= _Size)) return;                       // the last groups reach over the border
    float4 color = _Input[id.xy];
    float gray = dot(color.rgb, float3(0.2126, 0.7152, 0.0722));
    _Output[id.xy] = float4(lerp(color.rgb, gray.xxx, _Strength), color.a);
}
```
- Groups: `(width + 7) / 8` × `(height + 7) / 8`.
- Output texture: `enableRandomWrite = true` in the `TextureDesc`; formats without sRGB.
- In URP: `graph.AddComputePass`, `builder.UseTexture(input)`, `builder.UseTexture(output, AccessFlags.Write)`, then a blit of the output into the camera color. Full example: sample **URP RenderGraph Samples > Compute** in the Package Manager.
- Camera color with MSAA or in VR (texture arrays) needs its own kernel; the blit copy of the template removes MSAA.

**Eye adaptation**: average of `log2(luminance)` over a 64 × 64 copy of the picture, without the darkest 40 % and brightest 5 %; target exposure = `log2(0.18) - average`, limited to ±2; move there with the formula in [brightness](tone-exposure.md). Do not read it back to the CPU each frame; keep it in a 1 × 1 texture or buffer and multiply in the shader.

**Ripples on water, paint, fluids**: two textures that swap each step, fixed time step, own size (256 to 512), result used as a normal or color map: [algorithms](../shaders/gpu-parallel-algorithms.md).

**What goes wrong**: black border = rounding down the group count; nothing visible = output never blitted to the camera; flicker = reading and writing the same texture without a barrier: [synchronization](../shaders/compute-sync-atomics.md).
