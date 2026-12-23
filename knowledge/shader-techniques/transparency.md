# Coverage, blending and transparent depth

Unity 6.7. Choose what alpha means before connecting it. Coverage, transmission, particle lifetime and an artistic fade are different quantities. A transparent surface is not automatically physically refractive.

| Contract | Typical ShaderLab state / output |
| --- | --- |
| Straight alpha | `Blend SrcAlpha OneMinusSrcAlpha`; unmultiplied RGB and alpha |
| Premultiplied | `Blend One OneMinusSrcAlpha`; RGB already multiplied by coverage exactly once |
| Additive | Often `Blend SrcAlpha One` or `One One`; match whether RGB carries alpha |
| Multiplicative | Often `Blend DstColor Zero`; identity RGB=1 outside the effect; define alpha-channel writes separately |
| Cutout | Opaque depth writing plus `clip(coverage-cutoff)`; no soft coverage without another mechanism |
| Ordered dither | Compare coverage to a screen/object anchored threshold pattern and clip; visible stipple, temporal AA changes the result |

Graph surface/blend settings may perform premultiplication inside generated code. Follow that target's input contract; multiplying twice darkens edges. Use the supported target, then inspect generated output when debugging. Transparent objects usually use ZWrite Off and depth testing, but queues/sort order must match the intended composite. See [authoritative render state](../shaders/shaderlab-render-state.md).

**Graph:** sampled alpha × vertex/renderer tint alpha × lifetime/fade × shape coverage → Alpha. For clipping also connect Alpha Clip Threshold. In HLSL do the same arithmetic and configure the wrapper states; blend factors alone do not compute coverage. A fragment returning zero alpha can still write depth if that pass enables it.

Soft intersections: sample valid scene depth, linearize scene and surface depth into the same positive eye-distance units, then `fade=saturate((sceneEye-surfaceEye)/max(distance,epsilon))`. Multiply coverage. This fades contact with participating depth geometry, not transparent objects absent from that depth texture. [Depth](depth.md).

Dither example uses a small ordered threshold table with `(rank+0.5)/count`; coverage 0 must discard all, coverage 1 retain all. A fixed pixel pattern may shimmer under motion; a temporal pattern requires history/reconstruction, not just random noise. Alpha-to-coverage requires MSAA and supported rendering paths; it is not a universal substitute.

Check alpha over black/white/checker backgrounds, overlapping cards/particles, front/back faces, shadows, fog and sorting at intersections. Black fringes often mean incorrect premultiplication or unpadded RGB; opaque rectangles often mean missing alpha/lifetime. Colored transmission needs a [glass model](../shader-recipes/glass.md), not a new blend mode alone.

Sources: [ShaderLab Blend](https://docs.unity3d.com/6000.7/Documentation/Manual/SL-Blend.html), [17.7 Graph settings](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Graph-Settings-Menu.html).
