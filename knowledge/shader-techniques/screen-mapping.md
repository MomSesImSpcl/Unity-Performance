# Sample the correct screen or camera-buffer region

Unity 6.7. Screen position, normalized viewport UV, raster pixel coordinates and a source texture's UV are distinct. [Coordinate conventions](../shader-authoring/coordinates.md), [full-screen integration](../shader-authoring/fullscreen.md).

For a homogeneous clip point, perspective division gives NDC XY = clip.xy/clip.w; the pipeline then maps conventions to normalized screen UV. A fragment SV_POSITION is already raster-space data and must not be divided again as though it were the vertex clip output. Orthographic and perspective paths should both use the target helpers.

**Graph**: Screen Position with its chosen mode supplies the expected UV/position form. Connect normalized screen coordinates to Scene Color/Scene Depth only in their supported stage/target. Fullscreen URP Sample Buffer, Source = Blit Source, instead reads the pass's actual image source. Screen Position Raw.w is not a universal eye-depth expression for every camera mode.

**HLSL**: use version-matched full-screen/blit vertex, screen-coordinate and sampling helpers. Apply source scale/bias, viewport scale and Y orientation exactly once. Use the actual source texel size for pixel offsets; Screen dimensions can differ from a scaled/intermediate render target. Stereo/texture-array sampling needs the pipeline's eye-aware texture/matrix path.

For a pixel-width effect use `offsetUV=offsetPixels*sourceTexelSize`. Depth-based offsets additionally need compatible depth units and projection. If the screen sample crosses a boundary, choose clamp, fallback or fade intentionally; avoid sampling arbitrary adjacent regions of an atlas/render target.

Scene-color capture time limits what exists in the source. URP's opaque texture excludes later transparent draws. A refraction effect cannot recover an off-screen object or hidden background that was never captured. A source containing an already-composited background also needs a deliberate alpha policy when drawn over that background again.

Verify with four colored corners, asymmetric text/arrows and a center grid, then resize/render-scale/stereo/camera-stack cases. A uniform image can hide Y flips, wrong eye, wrong viewport and double scale/bias. [Refraction](reflection-refraction.md), [depth](depth.md), [existing XR contract](../platforms/xr-shaders.md).

Sources: [Scene Color](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Scene-Color-Node.html), [URP Sample Buffer](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/URP-Sample-Buffer-Node.html).
