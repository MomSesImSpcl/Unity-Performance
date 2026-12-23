# Surface, edge and volume emission; attachment and morphs

Unity 6.7. Choose Shape mesh/sprite sampling for birth locations; choose simulation space independently for what happens after birth. Emitting from a moving character does not automatically attach every living particle to the deformed surface.

Mesh surface sampling spreads particles by area; vertex sampling follows topology density. Edge emission makes wire outlines; normal offsets avoid self-intersection. Texture masks/color sampling can localize burning/dissolving areas; CPU texture sampling requires readable data. Inspect source mesh/sprite references and coordinate transforms when the effect seems offset.

Attachment: Local simulation follows the emitter transform, not every skinned vertex. Persistent skinned attachment requires storing a surface association and sampling it each update (supported VFX sampling/binders or a deliberate custom implementation). Detached ash or sparks should leave in World space.

Morphs: sample source and destination point sets once with stable indices; interpolate `lerp(source[i], destination[i], progress)` plus bounded noise. Match point counts/distribution and transforms; random resampling per frame shimmers. Point caches can preserve a stable cloud; mesh/skinned sampling gives a dynamic source. Blend alpha/size to hide newly introduced or removed points.

Disintegration combines a material erosion front with particles sampled near that front. A shader alone cannot hand its arbitrary fragment positions to a CPU emitter: use a shared mask/threshold, mesh sampling or GPU data route. Reserve texture/GraphicsBuffer/point-cache memory explicitly; do not read back a dense GPU cloud just to locate decorative particles. [VFX data](../vfx/vfx-data-assets-hlsl.md), [VFX authoring](../particle-authoring/vfx-graph.md).

Sources: [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [VFX sampling](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html).
