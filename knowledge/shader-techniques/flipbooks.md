# Flipbook frames and particle texture contracts

Unity 6.7. Define columns C, rows R (positive integers), frame order, row origin and whether blending wraps the last frame. Let local UV be [0,1] inside a frame. Import numeric motion/normal sheets as data and color sheets with intended color decoding.

**HLSL:** `f=clamp(frame,0,C*R-1)` for a one-shot; i=floor(f), j=min(i+1,C*R-1), blend=frac(f). Cell `(i%C,floor(i/C))`; sample at `(uvLocal+cell)/float2(C,R)`, reversing row index if the export starts at the top. Repeat the next-frame sample and Lerp by blend. A looping animation uses modulo deliberately. Do not repeat a one-shot explosion's last frame into its first by accident.

**Graph:** Flipbook node UV/Width/Height/Tile with explicit Invert X/Y settings, then Sample Texture 2D; for frame interpolation evaluate both cells and Lerp. Particle System texture-sheet animation may already supply current/next UV and animation blend. Match the renderer's enabled vertex streams; do not apply cell remapping a second time. [Particle integration](../shader-authoring/particles-vfx.md).

Lifetime can drive `frame=normalizedAge*(frameCount-1)`; random start and playback speed come from explicit streams/custom data. Shader Time makes every particle share the same clock unless an offset is supplied. Distinguish per-particle age, global time and per-system phase.

Pad/dilate each cell and preserve mip gutters or neighboring frames bleed at distance. Clamp within a frame when filtering requires it; a simple half-texel inset is not enough for every mip/aniso footprint. Flipbook normals require the same frame and correct decode/blend. Motion-vector blending uses an exporter-specific vector/scale convention; interpolating two color frames is not optical-flow interpolation.

For UI/card animated art use a material/controller frame property and preserve text as a separate layer. For sprites inspect the renderer/atlas UV contract first: a sprite atlas and an animation sheet can be two independent remaps. [Atlas UV](atlas-uv.md).

Verification: numbered checker frames, first/last endpoints, fractional frames, wrap/no-wrap, upside-down export, mips, particle random phases and lifetime alpha. Visible rectangles usually indicate coverage/stream blending, not frame indexing alone. Use a single static texture as the simplest fallback and blended frames or volume textures as explicit alternatives. [Existing sampling guidance](../shaders/texture-sampling.md).

Sources: [Flipbook node](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Flipbook-Node.html), [Particle Shader samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Particle-Shaders.html).
