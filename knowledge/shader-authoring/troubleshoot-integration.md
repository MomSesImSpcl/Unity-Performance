# Diagnose shader integration and platform differences

Unity 6.7. Reproduce in the actual renderer/camera/UI/Player path, then narrow the first missing contract. [Surface diagnostics](troubleshoot-surface.md), [validation](validation.md).

| Symptom | Diagnostic and corrective route |
| --- | --- |
| Editor works, Player fails | Check included shader/keyword variants, asset references and initialization order; Shader.Find success in Editor does not include that shader in a build |
| Desktop works, device fails | Check API, shader model/features, texture/render-target formats, precision and compiler messages on that device; provide a supported fallback |
| Forward works, Forward+ fails | Inspect light-loop/cluster keywords and additional-light path in the installed URP version; custom lighting needs the correct path, not a copied old keyword name |
| URP 3D works, 2D fails | Verify Sprite target, 2D light/mask/normal bindings and active renderer; 3D lighting/depth sources are not a 2D contract |
| Depth/scene color absent | Request the actual resource and check injection time/camera; transparent objects may be missing from opaque color/depth |
| Refraction samples wrong region | Display source UV/corners, check view/screen spaces, scale/bias, render-target orientation and stereo macros; [screen mapping](../shader-techniques/screen-mapping.md) |
| Shadows/depth/motion disagree | Confirm selected passes and shared cutout/deformation; external animated globals need previous state for velocity |
| UI ignores tint/fade/mask | Verify Canvas vs UI Toolkit target, vertex/render-type color/alpha, stencil/clip and material-modifier lifecycle; test a real hierarchy |
| UI Toolkit text becomes distorted | Restrict image/background math to its Render Type Branch and preserve font/default branches; element texture may be a font atlas |
| Sprite atlas leaks or animation shifts | Inspect actual packed UV/trim/rotation, filtering and changed frame metadata; a whole-texture Clamp sampler cannot isolate a sprite |
| Parameter changes have no effect | Check exact property reference/type, live assigned instance, runtime keyword variant and another system resetting it; UI may render a modified material |
| XR/dynamic resolution breaks | Check each eye, source texture/viewport size and pipeline helpers; monitor bounds/geometry and avoid mono screen assumptions |
| Buffer output corrupt | Compare CPU/HLSL layout, counts, bounds, format and synchronization; use the [existing buffer contract](../shaders/gpu-memory-layout.md) |

Use Frame Debugger for pass/resource order, shader messages for compilation and targeted intermediate outputs for data. Do not infer platform or UI acceptance from successful import, assigned properties, a nonzero mesh count or pixels changing somewhere in the frame.

Sources: [Shader feature support](../shaders/unity-shader-features.md), [UGUI samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-UGUI-Shaders.html), [UI Shader Graph](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/ui-shader-graph/introduction-to).
