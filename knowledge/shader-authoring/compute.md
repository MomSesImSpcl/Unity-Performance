# Create a compute-generated texture or simulation

Unity 6.7. A .compute asset contains kernels; it produces textures/buffers consumed by a material, graph or later kernel. Verify supported compute/API/format features on the target. [Existing dispatch contract](../shaders/compute-dispatch.md), [synchronization](../shaders/compute-sync-atomics.md).

Start with an independently testable 2D kernel:

```hlsl
#pragma kernel Fill
RWTexture2D<float4> _Output;
uint2 _Size;
// Writes a deterministic UV gradient with an explicit bounds guard.
[numthreads(8, 8, 1)]
void Fill(uint3 id : SV_DispatchThreadID)
{
    if (any(id.xy >= _Size)) return;
    float2 uv = (float2(id.xy) + 0.5) / float2(_Size);
    _Output[id.xy] = float4(uv, 0, 1);
}
```

Create an appropriate RenderTexture with enableRandomWrite **before Create()**, dimensions and a supported writable graphics format. Find the kernel, query its thread-group sizes, bind output and size, then dispatch ceil(width/threadsX), ceil(height/threadsY), 1. Dispatch a non-multiple size in testing to exercise the guard. Match the size property's HLSL/C# integer contract; do not assume dimensions are inferred from an unrelated texture.

Bind the resulting texture to a material/Graph Texture2D property or consume it in another kernel. Kernel dispatch alone does not display an image. Use readback only when CPU data is actually needed; a readback callback must respect the owning object's/resource lifetime.

For simulation, use distinct read/write resources and swap them per step. Reaction-diffusion, water ripples, paint/footprint fields and wind fields need declared time step, boundary conditions, initial state and stable units. Synchronizing threads inside one group does not synchronize all groups; dependent global phases usually need separate dispatches/resources. [Simulation family](../shader-recipes/compute-simulations.md).

For buffers, match structure layout/stride/count with C# and include a draw/culling path if generating geometry. Prefer a versioned engine sample for indirect rendering rather than assuming a data buffer can be assigned to any renderer. [Existing layout rules](../shaders/gpu-memory-layout.md).

Record resource ownership, resize/reinitialization and shutdown behavior. Validate first/last pixels, orientation, linear numeric values, edge conditions, repeated updates and unsupported-device fallback. An Editor compile is not proof of Metal/Vulkan/WebGPU/mobile support.

Sources: [ComputeShader](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ComputeShader.html), [enableRandomWrite](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RenderTexture-enableRandomWrite.html).
