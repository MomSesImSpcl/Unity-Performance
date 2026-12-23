# Depth comparisons and world reconstruction

Unity 6.7. Record whether each value is raw device depth, NDC depth, linear01 depth, positive eye distance or world distance. Comparing unlike representations causes inverted fades and moving bands. Reversed-Z and projection conventions are platform-dependent. [Coordinates](../shader-authoring/coordinates.md).

**Graph soft fade:** Screen Position Default XY → Scene Depth Eye → Subtract surface positive eye distance → Divide `_FadeDistance` (>0) → Saturate. Surface distance can come from negated view-position Z under Unity's usual camera convention; verify the selected graph/node path. Multiply the result by original coverage. Scene Depth must exist and contain the objects intended to occlude the effect.

**URP HLSL:** include the pipeline depth declaration, sample with `SampleSceneDepth(uv)` and use the matching linearization helpers with `_ZBufferParams`. Orthographic cameras need an orthographic-aware conversion; a perspective-only formula can be wrong. Prefer package helpers/source for the actual projection. Request Depth input via renderer settings/pass, and use scaled/stereo-safe UVs.

**World reconstruction:** use the pipeline's `ComputeWorldSpacePosition(uv,ndcDepth,UNITY_MATRIX_I_VP)` path with the API-correct NDC depth conversion. On non-reversed APIs the sample may require interpolation from `UNITY_NEAR_CLIP_VALUE` to 1; reversed depth follows the matching package example. HDRP may return camera-relative coordinates; explicitly convert if a stable absolute-world pattern is required. Do not divide already-normalized screen UV by W again.

**Thickness/contact:** `max(sceneEye-surfaceEye,0)` is a camera-ray depth interval. Useful for shoreline foam, soft particles, contact scans and water tint; it is not solid thickness for an arbitrary gem. Fade invalid/background samples and reject foreground intersections when the effect requires it. World height from reconstruction enables height fog or world-anchored grids but requires depth from the same camera/matrices.

An opaque texture copy and depth copy can occur at different events. Transparent surfaces commonly do not contribute to the sampled depth. Alpha-clipped geometry must have consistent clipping in its depth pass. Custom render textures/camera stacking can select the wrong source if ownership is implicit. [Passes](../shader-authoring/passes.md), [fullscreen integration](../shader-authoring/fullscreen.md).

Debug raw depth, linear distance and reconstructed world checker as separate views. Test near/far planes, a known-distance plane, orthographic/perspective, reversed-Z APIs, dynamic resolution and XR. If changing the far plane changes a meter-sized fade, inspect depth representation first. [Existing correctness](../shaders/shader-correctness.md).

Sources: [Scene Depth](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Scene-Depth-Node.html), [URP world reconstruction](https://docs.unity3d.com/6000.7/Documentation/Manual/urp/writing-shaders-urp-reconstruct-world-position.html).
