# ShaderLab structure and material interface

Unity 6.7. ShaderLab declares the material interface and rendering structure; HLSL performs stage calculations. [Render-state reference](../shaders/shaderlab-render-state.md), [URP template](unlit-template.md).

- `Shader "Project/Family/Name"` is the menu/lookup name. `Properties` declares serialized material values: Color, Vector, Float/Range, Integer and texture types. HLSL declaration and property reference must agree. Display labels may change while stable names such as `_BaseMap` remain the C# contract.
- A `SubShader` groups compatible passes and tags. `RenderPipeline` selects the pipeline, `RenderType` classifies the surface, and `Queue` affects scheduling. Opaque/cutout/transparent queues do not automatically configure blending, clipping or depth writes.
- A `Pass` supplies a `LightMode`, render state and programs. `HLSLPROGRAM`/`ENDHLSL` encloses stage code and pragmas; `HLSLINCLUDE` shares declarations/functions between passes. Includes are source dependencies, not runtime texture inputs.
- `#pragma vertex` and `#pragma fragment` name entry points. Attributes use mesh semantics such as POSITION, NORMAL, TANGENT, TEXCOORD0 and COLOR. Varyings carry values to the fragment stage; clip position uses SV_POSITION and fragment color SV_Target.
- Declare textures and samplers separately from numeric constant buffers in SRP HLSL. Keep all passes' `UnityPerMaterial` layout consistent. Texture scale/offset is a separate `_BaseMap_ST` value when used by `TRANSFORM_TEX`.
- Set Blend, ZWrite, ZTest, Cull, ColorMask and Stencil intentionally. Render faces change visibility, not the normal model; a double-sided lit surface may need an explicit back-face normal policy. [Transparency technique](../shader-techniques/transparency.md).
- Fallback selects an alternative shader when appropriate; it cannot provide missing scene textures or retrofit another pipeline's lighting. A CustomEditor names a ShaderGUI class, and property attributes can name drawers/decorators. [Material inspectors](shadergui.md).

Use keywords for actual compile-time alternatives and expose artist values as material properties. Runtime switching must have the needed variants included. Consult the existing [keyword/compiler contract](../shaders/unity-shader-compatibility.md), rather than generating a keyword per minor color choice.

Debug the simplest pass first: constant color → transformed geometry → UVs → texture → material layers. Add the required shadow/depth/normal/motion/Meta passes only with their correct shared surface logic. [Passes](passes.md).

Sources: [SubShader/Pass](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/reference/sl-reference/sl-sub-shader-pass), [code blocks](https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/shaders/reference/sl-reference/sl-sub-shader-pass/shader-shaderlab-code-blocks).
