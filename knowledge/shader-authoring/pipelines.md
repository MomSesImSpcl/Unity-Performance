# Select the shader target and renderer

Unity 6.7. Inspect Graphics/Quality pipeline assets, camera renderer, package lockfile and target graphics APIs before implementation.

| Environment | Creation route and boundary |
| --- | --- |
| Built-in | Built-In Lit/Unlit Graph target or ShaderLab with Built-in includes. Surface Shader generation belongs to this pipeline |
| URP 17.7 3D | Lit/Unlit Graph or [URP HLSL](urp-hlsl.md); Forward, Forward+, Deferred and Deferred+ have different lighting/pass contracts |
| URP 2D Renderer | Sprite Lit/Unlit/Custom Lit targets for sprite rendering; 2D lights and secondary textures differ from 3D lights |
| HDRP 17.7 | Start with the matching Graph material model or versioned HDRP template. Lit/StackLit and specialized surface models supply different inputs; a URP Lighting.hlsl function is not an HDRP lighting implementation |
| uGUI | Canvas Graph or a compatible UI shader preserving vertex tint, clipping, stencil and alpha conventions |
| UI Toolkit | UI Shader Graph and MaterialDefinition; use Filter Shader Graph separately for subtree image filters |
| Fullscreen | Pipeline-specific fullscreen pass/material and explicit source/depth/normal requirements |
| Compute | .compute kernel plus owned buffers/textures and a graphics consumer; verify device/API support |

ShaderLab chooses a compatible SubShader, then the renderer selects supported passes. URP uses `"RenderPipeline"="UniversalPipeline"`; HDRP uses `"HDRenderPipeline"`. A matching tag alone does not port transforms, lighting, depth conventions or render states. Some effects need renderer features, scene textures or a different geometry path as well as a shader.

Use the project's package version. Built-in `UnityCG.cginc`, URP `Core.hlsl`, and HDRP shader libraries have distinct contracts. Prefer generated/versioned HDRP passes over reconstructing its light loop from a small unlit example.

For portability, write an explicit fallback: cubemap instead of scene refraction, alpha card instead of volume, mesh/sprite instead of unsupported compute/geometry stages. A shader model number is only one part of feature support. [Existing compatibility table](../shaders/unity-shader-features.md), [XR contracts](../platforms/xr-shaders.md).

Sources: [Unity shader creation](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders), [SG custom lighting limits](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Custom-Lighting-Introduction.html).
