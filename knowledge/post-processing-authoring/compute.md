# Compute-generated post images and metering

Unity 6.7. Compute is an implementation route, not a requirement for a simple color effect. Reuse [compute/fragment choice](../post-processing/postfx-compute.md), [dispatch](../shaders/compute-dispatch.md), [layout](../shaders/gpu-memory-layout.md) and [synchronization](../shaders/compute-sync-atomics.md).

**Minimal color kernel:** Texture2D<float4> input, RWTexture2D<float4> output, uint2 size and float blend. For each SV_DispatchThreadID, return if id.xy>=size; load input at integer id; compute dot RGB with the declared luminance coefficients; write Lerp(original,gray,blend), preserving alpha. Use a known input image and non-multiple size (e.g. 19×13 for 8×8 groups) to check edges. The [original finite example](../../research/post-processing-authoring/validation/README.md) is not a full pipeline replacement.

Runtime create output with supported writable format and enableRandomWrite **before Create**. Query kernel thread sizes, ceil dispatch dimensions and bind exact sizes/resources. For camera integration use a Render Graph compute pass, declare reads/writes, bind through the pass's command interface and hand output to the intended consumer. Kernel dispatch alone does not display an image.

Integer loads need the actual resolved source dimensions/domain. MSAA input, RTHandle scaling, dynamic-resolution viewports and XR 2D-array slices are additional contracts; normalize/resolve or implement the correct dimension-specific path. A 2D kernel doesn't support XR arrays merely because the source came from a camera.

**Metering/reduction:** histogram/luminance reduction can drive custom exposure, but bins/range/masks, percentile/mean policy, outliers, time adaptation and synchronization must be explicit. Dependent global phases need appropriate separate dispatches/resources; a group barrier doesn't synchronize all groups. Use [existing GPU algorithms](../shaders/gpu-parallel-algorithms.md), not a newly invented shortcut.

Multipass blur/pyramids need normalized filters and boundary handling; temporal denoising needs valid [history](temporal-history.md). Own resources per relevant camera, handle resize/reset/cancellation and release on teardown. Avoid a CPU readback when the next consumer is a GPU material; async readback callbacks still need lifetime checks.

Verify finite numeric output, all edge pixels, identity blend, alpha, constant/impulse images, format support and fallback. WebGL doesn't run Unity compute; mobile/Metal/Vulkan/WebGPU/XR need their own acceptance. Static textures or fragment filters can be suitable fallbacks with the same intended appearance.

Sources: installed URP/core 17.7 Render Graph compute examples; [ComputeShader](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ComputeShader.html), [scoped compute study](https://github.com/8izips/PostProcessingURP).
