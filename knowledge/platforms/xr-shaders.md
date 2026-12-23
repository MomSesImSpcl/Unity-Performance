# XR shaders: single pass instanced, foveated rendering [XR]

Open when: writing or porting custom HLSL or Shader Graph effects for VR/MR (Asset Store shaders, screen-space effects, post-processing, procedural draws). Settings and budgets: [XR platform rules](xr.md), [resolution and foveation](xr-resolution-foveation.md).

## Single pass instanced (SPI)
- URP, HDRP, Shader Graph (not in the Built-In Render Pipeline), Surface shaders and built-in shaders already support it; custom and third-party shaders may need updates. Shader Graph adds the macros itself.
- Custom vertex/fragment shaders: `UNITY_VERTEX_INPUT_INSTANCE_ID` in the input struct, `UNITY_VERTEX_OUTPUT_STEREO` in the output struct. In `vert`, in order: `UNITY_SETUP_INSTANCE_ID(v)`, `UNITY_INITIALIZE_OUTPUT(v2f, o)`, `UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o)`. Clip position: `UnityObjectToClipPos` (Built-In) or `TransformObjectToHClip` (URP).
- Read the eye with `unity_StereoEyeIndex`; call `UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i)` at the start of `frag` first.
- Screen-space and post-processing textures are texture arrays: declare with `UNITY_DECLARE_SCREENSPACE_TEXTURE`, sample with `UNITY_SAMPLE_SCREENSPACE_TEXTURE`. A plain 2D sample renders wrong. Depth and screen-space shadow maps have similar macros.
- URP doubles the instance count of normal instanced draws itself. `DrawProceduralIndirect` (Graphics and CommandBuffer) is not doubled: double the instance count in your args buffer.
- Debug: output `lerp(_LeftEyeColor, _RightEyeColor, unity_StereoEyeIndex)` to see which eye draws what.
- Android multiview (OpenGL ES) uses `GL_OVR_multiview2` and `GL_OVR_multiview_multisampled_render_to_texture`; eye textures are a 2-slice array.

## Foveated rendering
- Variable rate shading (OpenXR, Quest) changes how many pixels a fragment shades: existing shaders keep working.
- Variable rate rasterization (visionOS, Metal only) makes the pixel grid non-uniform. Custom screen-space code that assumes a uniform grid then gives wrong results and needs remapping.
- Include `FoveatedRenderingKeywords.hlsl` (with `#include_with_pragmas`) and `FoveatedRendering.hlsl` from the Core RP Library. Convert with `FoveatedRemapLinearToNonUniform` and `FoveatedRemapNonUniformToLinear`; they return the input unchanged when not needed, so one shader serves all platforms.
- Coordinate rule: linear texture takes linear UVs; non-uniform texture (Unity's depth buffer, G-buffers) takes non-uniform ones. Interpolated vertex-to-fragment values are linear except `SV_POSITION` (non-uniform). Sampling a linear texture with `SV_POSITION` needs `FoveatedRemapNonUniformToLinear`.
- Fixed texel offsets (blur kernels): divide by `FoveatedRemapDensity(uvLinear)`. Metal has no density functions, so this does not work on visionOS.
- Shader Graph: under VRR, Screen Position modes other than Raw are non-uniform; Raw is linear: divide xy by w, then remap with `FoveatedRemapLinearToNonUniform` in a Custom Function node that references a file.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/stereo-rendering/single-pass-instancing, https://docs.unity.com/en-us/engine/6000.7/manual/platform-specific/android/developing/graphics/single-pass-stereo-rendering, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/foveated-rendering/introduction, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/foveated-rendering/custom-shaders, https://docs.unity.com/en-us/engine/6000.7/manual/xr/graphics/foveated-rendering/shader-graph
