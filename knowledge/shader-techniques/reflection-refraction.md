# Reflections, transmission and screen refraction

Unity 6.7. A surface can combine reflection and transmission, but a distorted background lookup does not simulate a complete transparent volume.

**Environment reflection:** world `R=reflect(-V,N)` → cubemap/probe lookup at a roughness-appropriate mip. Graph Reflection/Reflection Probe nodes have target-specific integration; a raw Sample Cubemap is a chosen environment, not automatic local probe blending/box projection. Lit targets supply their reflection pipeline. Use probes or planar captures before inventing a scene-copy path.

**Refraction direction:** HLSL `refract(-V,N,eta)` for eta=nIncident/nTransmitted with oriented N; a zero vector can indicate total internal reflection. Exit refraction needs the second interface and thickness/geometry. Do not use the single result as a guaranteed screen lookup coordinate.

**Practical screen Graph:** Screen Position Default XY → add view/screen-oriented normal XY × distortion × mask → Scene Color.UV; combine with tint and Fresnel reflection. In URP request Opaque Texture and use a transparent surface rendered after that copy. Offset units are normalized screen UV or pixels converted using actual texture dimensions. Fade/clamp near invalid screen boundaries; do not sample unrelated edge pixels.

**HLSL equivalent:** use versioned pipeline scene-color sampling helpers and stereo/scaled UV conventions. Request input through the owning renderer pass/asset; there is no universal Built-In GrabPass replacement. Distortion may sample foreground geometry incorrectly because the copy is not a ray-traced behind-surface image. Optional depth tests/rejection reduce this but do not recover offscreen/occluded information.

**Absorption:** `T=exp(-absorption*distance)` for nonnegative absorption in inverse length units and a nonnegative path length in matching units. Mix transmitted background with scattering/tint deliberately. A depth difference estimates a camera-ray water column, not arbitrary solid glass thickness. Colored stained glass needs a thickness model or artist mask; alpha is not absorption coefficient.

Dispersion: sample slightly different offsets/directions for RGB and label it an artistic approximation. Frosting: prefiltered background/rough transmission or a bounded blur; decreasing alpha alone does not blur. [Glass](../shader-recipes/glass.md), [gems/ice](../shader-recipes/gems-ice.md), [water](../shader-recipes/water.md).

Verify foreground crossings, nested transparencies, screen edges, camera stacking, dynamic resolution and both XR eyes. A transparent object absent from the source copy cannot appear in its refraction. HDRP refraction has its own material/volume settings; do not transplant URP scene-copy assumptions. [Existing sampling rules](../shaders/texture-sampling.md).

Sources: [Scene Color](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Scene-Color-Node.html), [existing water integration](../authoring/shaders-water-refraction.md).
