# Procedural discs, rings, streaks, stars and noise

Derived math, usable in Unity 6.7 Shader Graph, HLSL or Editor Texture2D generation. UV spans [0,1]; let `p=2*uv-1`, `r=length(p)`. Use positive feather w and aspect-correct coordinates. Numerical resolutions are art/target choices, not universal presets.

- **Soft disc/glow**: `1-smoothstep(radius-w,radius,r)`; gamma/power changes falloff. Keep the final texture edge transparent.
- **Ring/halo**: `1-smoothstep(h,h+w,abs(r-ringRadius))`; `h` is half the visible width. Animate radius in geometry/shader without moving the UV pivot.
- **Streak**: multiply a narrow cross-axis falloff by a tapered length-axis envelope. A Stretched Billboard runs U along the motion: long taper in U, narrow falloff in V ([check](../particle-authoring/axes-units-defaults.md)). Rotate UV around 0.5 for diagonal sparks; clamping can clip ends, so leave margin.
- **Star**: combine a few rotated narrow streak masks using max for a silhouette; add a small core disc. Do not sum enough lobes to saturate the whole card.
- **Polar pattern**: angle from `atan2(p.y,p.x)`, radial distance r; map angle to U and radius to V. Handle the angular seam with a repeating texture and fade the singular center.
- **Erosion/noise**: combine a few coherent frequency bands with decreasing amplitude, then normalize/clamp. More octaves cost samples; a baked small tile often suffices. Periodic lattice/noise construction is needed for seamless tiling; arbitrary edge wrapping alone cannot repair a seam.
- **Smoke/flame**: combine silhouette, vertical falloff and low-frequency warped density. Texture math is a starting mask, not a physically simulated volume; painted/baked flipbooks give better evolving detail for close-up realism.

On CPU, sample texel centers, fill one reused color buffer, `SetPixels` and `Apply` once; save/import at Editor time. On GPU, derivatives (`fwidth`) can anti-alias thresholds in supported fragment stages; do not assume fragment derivatives exist in compute. Linear import for numeric masks, color import for painted albedo. [Texture production](../particle-authoring/textures.md), [erosion](erosion-distortion.md).

For periodic lattice noise, wrap lattice coordinates with positive modulo before choosing corner values/gradients; preserve the fractional interpolation position. Scale the period with each octave's frequency so all octaves share the intended tile. Check both edge values and slope continuity; matching only opposite border pixels can still leave a visible join.

Sources: [Book of Shaders: shapes](https://thebookofshaders.com/07/), [Texture2D.SetPixels](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Texture2D.SetPixels.html), [Ronja tiling noise](https://www.ronja-tutorials.com/post/029-tiling-noise/), [Catlike interpolation](https://catlikecoding.com/unity/tutorials/pseudorandom-noise/value-noise/).
