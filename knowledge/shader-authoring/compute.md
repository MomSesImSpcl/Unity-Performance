# Compute shader that fills a texture

Unity 6.7. Open for simulations (ripples, reaction-diffusion, paint, footprints) or a texture that is expensive to compute every frame. For a static pattern bake a texture; for a picture filter use [full screen](fullscreen.md).

```hlsl
#pragma kernel Fill
RWTexture2D<float4> _Output;
uint2 _Size;

[numthreads(8, 8, 1)]
void Fill(uint3 id : SV_DispatchThreadID)
{
    if (any(id.xy >= _Size)) return; // the last group reaches past the border
    float2 uv = (float2(id.xy) + 0.5) / float2(_Size);
    _Output[id.xy] = float4(uv, 0, 1);
}
```

```csharp
using UnityEngine;

public sealed class FillTexture : MonoBehaviour
{
    [SerializeField] ComputeShader shader;
    [SerializeField] Renderer target;
    RenderTexture output;
    Material material;

    void Start()
    {
        output = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGBHalf) { enableRandomWrite = true };
        output.Create(); // enableRandomWrite must be set before
        target.sharedMaterial = material = new Material(target.sharedMaterial);
        material.SetTexture("_BaseMap", output);
        Dispatch();
    }

    void Dispatch()
    {
        int kernel = shader.FindKernel("Fill");
        shader.GetKernelThreadGroupSizes(kernel, out uint x, out uint y, out _);
        shader.SetInts("_Size", output.width, output.height);
        shader.SetTexture(kernel, "_Output", output);
        shader.Dispatch(kernel, Mathf.CeilToInt(output.width / (float)x), Mathf.CeilToInt(output.height / (float)y), 1);
    }

    void OnDestroy()
    {
        output.Release();
        Destroy(output);
        Destroy(material);
    }
}
```

**Simulation**: two textures, `_Previous` (`Texture2D<float4>`, read) and `_Output` (write). Dispatch, then swap them in C#; reading and writing the same texture gives results that depend on the thread order. Step with a fixed time (`FixedUpdate` or an accumulator), clear both textures at the start, and decide the border: clamp the index or treat outside as 0. Models and stable constants: [simulations](../shader-recipes/compute-simulations.md).

- `ARGBHalf` for heights, velocity and negative values; 8-bit formats round slow changes away.
- Textures belong to one kernel (`SetTexture(kernel, …)`), numbers to the whole shader.
- Use the result like any texture; in a graph as Texture2D property with that Reference.
- Reading back to the CPU: `AsyncGPUReadback.Request`, the answer arrives some frames later.
- Check `SystemInfo.supportsComputeShaders`; WebGL 2 has no compute shaders. Show a baked texture there.

**What goes wrong**
- Texture stays black: `Create()` before `enableRandomWrite`, or `SetTexture` on another kernel index.
- Right and bottom edge empty: group count rounded down.
- Simulation explodes: time step too large, or frame time used as step.

Limits and cost: [dispatch](../shaders/compute-dispatch.md), [synchronization](../shaders/compute-sync-atomics.md), [buffer layout](../shaders/gpu-memory-layout.md).

Sources: Scripting Reference `ComputeShader`, `RenderTexture.enableRandomWrite`, `AsyncGPUReadback`.
