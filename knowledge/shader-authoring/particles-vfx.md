# Particle shader data and VFX Graph outputs

Unity 6.7 / Shader Graph and VFX Graph 17.7. The shader describes appearance; emission, simulation and gameplay events remain separate systems. [Existing VFX authoring](../authoring/vfx-authoring.md).

**Shuriken contract**: preserve particle vertex color and alpha so lifetime color/fade works. Multiply texture mask, material tint and particle color intentionally. Choose straight alpha, premultiplied or additive output together with its blend state; additive smoke loses density, while an opaque card exposes its rectangle.

Inspect the ParticleSystemRenderer's active vertex streams and shader declarations together. UV/UV2, animation blend and Custom1/Custom2 packing depends on the selected stream layout; a custom value is not universally at one fixed TEXCOORD component. Define meanings such as erosion threshold, distortion strength or flipbook phase and ensure Custom Data actually writes them.

**Graph route**: begin with the installed Particle Shaders examples, inspect texture/color/custom-stream inputs, then layer [erosion](../shader-techniques/erosion.md), UV distortion or [flipbook sampling](../shader-techniques/flipbooks.md). Feed alpha to the target's Alpha input and emission/color according to the chosen Lit/Unlit model. VFX Graph outputs need their compatible Shader Graph target/support setting and attribute bindings; Shuriken streams are not automatically VFX attributes.

**Soft intersection**: multiply alpha by `saturate((sceneEyeDepth-particleEyeDepth)/max(softDistance,epsilon))`, using depths in the same camera-space units. Require an actual scene depth texture and handle orthographic/reversed-Z through the target helpers. Transparent objects usually are absent from that depth. [Depth](../shader-techniques/depth.md).

Flipbook interpolation requires both frames' UVs and the blend value; gutters must survive filtering/mips. Trails/ribbons need coherent length/width UVs and their own material. Stretching a particle's geometry does not create missing texture detail. Distortion sampling scene color additionally depends on pipeline capture timing; opaque color omits later transparent draws.

For VFX Graph Main Camera buffers, the 17.7 contract requires SRP integration (`VFXManager.SetCameraBuffer`); HDRP is officially documented. Verify URP binding rather than assuming automatic color/depth access. [Existing graph data contracts](../vfx/vfx-data-assets-hlsl.md), [graphics feature support](../shaders/unity-shader-features.md).

Test real particles at birth/midlife/death, changed custom values, two flipbook frames, near geometry, overlapping smoke and trails. A material on a static quad verifies only a subset of this contract.

Sources: [17.7 Particle Shader samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Particle-Shaders.html), [Main Camera operator](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/Operator-MainCamera.html).
