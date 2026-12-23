# Depth, projection and world-space reconstruction

Unity 6.7 / URP 17.7. Specify raw device depth, NDC depth, normalized linear depth, positive eye distance or metric world distance. Comparing unlike values creates inverted fog, moving bands and projection-dependent thickness.

**Source:** request Depth for the chosen pass and sample through matching pipeline helpers (e.g. DeclareDepthTexture/SampleSceneDepth). Normals/motion require their own inputs/decoders. Source depth and color must come from the same camera/event/matrices, with correct stereo/scaled UV. [Input contract](masks-inputs.md).

**Reconstruction HLSL:** normalized source UV, raw sampled depth converted to the API's NDC convention → `ComputeWorldSpacePosition(uv,ndcDepth,UNITY_MATRIX_I_VP)`. Follow the installed package's UNITY_REVERSED_Z and UNITY_NEAR_CLIP_VALUE convention; don't apply a hard-coded 1-depth inversion everywhere. HDRP camera-relative coordinates need the appropriate absolute-world conversion for anchored masks.

**Graph:** Screen Position Default XY → Scene Depth Raw plus inverse view-projection Custom Function/reconstruction node supported by the target; or use Scene Depth Eye for compatible distance comparisons. Perspective-only reciprocal-depth formulas need an orthographic-aware branch/helper. Orthographic rays have varying origins and parallel directions. Never divide Default screen UV by W a second time.

**Fog/scan distances:** reconstruct world position then use camera-to-point ray length or world height according to the effect. Positive eye Z distance is not Euclidean ray length at wide angles; choose deliberately. Water absorption needs the portion of the camera ray inside water, not all scene depth just because the camera is wet. [Environment recipes](../post-processing-recipes/environment-fog.md).

**Depth interval:** `max(sceneEye-surfaceEye,0)` estimates a camera-ray separation for soft contacts/water. It is not arbitrary solid thickness. Background/sky samples need an explicit valid-depth policy. Transparent sprites/glass absent from depth cannot be reconstructed by wishing the same formula into a later pass.

Check known-distance planes, near/far changes, perspective/orthographic, reversed-Z APIs, camera translation, RT orientation, dynamic resolution and both eyes. Debug raw depth, linear distance and a reconstructed world checker separately. Correct rendering on a single perspective camera is insufficient evidence for orthographic/XR.

Use [existing shader correctness](../shaders/shader-correctness.md), [screen-space constraints](../post-processing/screen-space-effects.md) and [camera setup](camera-ui.md). World scanners need a declared world origin/radius, while UI radial masks belong in aspect-correct screen units.

Sources: URP 17.7 depth helpers/core Common.hlsl; [existing renderer inputs](../authoring/shaders-urp-features.md).
