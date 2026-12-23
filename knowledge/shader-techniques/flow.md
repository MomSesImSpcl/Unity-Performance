# UV distortion, flow maps and advection

Unity 6.7. UV displacement changes where a surface samples; it does not move geometry or simulate fluid conservation. Declare the input space and whether speed is repeats/second, texels/second or meters/second.

**Simple distortion Graph:** Sample linear flow/noise texture → Remap RG [0,1] to [-1,1] → Multiply strength → Add original UV → Sample color/normal. HLSL: `uvDistorted=uv+(flow.rg*2-1)*strength`. A neutral RG=(0.5,0.5) gives zero displacement. An imported sRGB flow map corrupts that neutral value.

**Scrolling:** `uv'=uv+velocity*time`. Use repeat textures, bounded phase and a defined wrap policy. Fraction on the final UV can break derivatives; repeat sampling is usually preferable for continuous tiled coordinates. A long-running float clock eventually loses precision. [UV transforms](uv-transform.md).

**Two-phase flow:** `p0=frac(phase)`, `p1=frac(phase+0.5)`. Sample each advected UV `uv-flow*p`; weight each with `1-abs(2*p-1)` and normalize the sum if the weight construction changes. As one phase resets its weight reaches zero; the other hides the reset. Use the same phases for color and normal layers so highlights follow visible flow. Distortion length depends on phase duration and speed; increasing it stretches details.

Graph uses two Multiply→Subtract UV branches, two samples, triangular weights (Fraction→Multiply 2→Subtract 1→Absolute→One Minus), weighted Add. Store phase offsets separately from absolute time. Blend decoded normals using an appropriate normal blend, not raw RGB.

**Simulation advection:** read previous field at `uv-velocity*dt/domainSize`; write a separate target and swap. This is semi-Lagrangian transport with numerical diffusion/boundary requirements, not a complete incompressible solver. Never read and write the same texture without an algorithm that proves safety. [Compute recipes](../shader-recipes/compute-simulations.md).

Applications: rivers, lava, magical liquids, hologram interference, heat haze and animated card backgrounds. A baked directional map gives art control; procedural velocity fields remove an asset but require stable derivatives/seams. Curl fields can create swirling motion but need a correctly differentiated potential. [Noise](noise.md).

Artistic starts: strength 0.02 UV, phase duration 2 s for a one-repeat tile; tune against actual texel scale. Check neutral flow, seams, reverse directions, phase reset in slow motion and normal/color alignment. [Existing sample/precision constraints](../shaders/texture-sampling.md).

Sources: [Catlike flow](https://catlikecoding.com/unity/tutorials/flow/texture-distortion/), [existing water overview](../authoring/shaders-water-refraction.md).
