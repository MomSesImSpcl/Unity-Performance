# Erosion, dissolve, heat distortion and refraction

Unity 6.7. Erosion removes parts of a mask over time; distortion displaces the background or texture sampling. They solve different visual problems.

**Erosion**: sample linear noise n, animate threshold k over age and compute `smoothstep(k-w,k+w,n)` for soft erosion (w>0). Run k from -w to 1+w, or the card starts partly eroded and never disappears. Multiply by silhouette and particle alpha. For a hard cut use a step/clip threshold and test aliasing. A narrow edge band can drive emission. Supply k per particle through Custom Data/vertex streams or VFX attributes so all cards do not dissolve together.

**UV distortion**: sample a linear 2-channel vector, decode to signed values, offset UV by vector × bounded strength, then sample the mask. Clamp/feather card edges to avoid sampling outside the intended atlas cell. Animate strength, not only scroll speed; turbulent smoke often needs stronger breakup late in life.

**Burning mesh overlay**: duplicate the visible surface, displace along an authored direction with an upward-facing normal mask, then scroll and erode a world-space fire texture. Transform normals consistently; Unity normally uses Y-up, unlike some source tools. World projection avoids stretched original UVs but can swim on moving hosts: choose world or host coordinates intentionally. Pad bounds for displacement; inspect hard-edged meshes for detached triangles. Extra geometry/overdraw makes this a conditional alternative to particle flames.

**Scene distortion**: offset pipeline scene-color sampling with a noise/normal vector, optionally multiplied by depth fade and alpha. URP's Opaque Texture excludes later transparent draws; depth textures omit many transparent surfaces. Use screen-space/XR helpers and test render scale/stereo. Distortion is not supported identically in all pipelines/renderers; [water/refraction](../authoring/shaders-water-refraction.md) gives integration details.

Applications: heat above fire, expanding shockwave shell, poison dissolve, shield hit ripple, hologram glitches. A low-tier version omits scene refraction and uses an animated ring/alpha mask; preserve timing and silhouette. Full-screen high-amplitude distortion can harm readability and comfort. [Custom Data](../particle-authoring/modules-renderer-data.md), [materials](../particle-authoring/materials.md).

Sources: [shader shapes](https://thebookofshaders.com/07/), [URP refraction example](https://danielilett.com/2022-03-05-tut5-23-botw-bomb/), [streams](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVertexStreams.html), [Divine Fire breakdown](https://simonschreibt.de/gat/divine-fire/).
