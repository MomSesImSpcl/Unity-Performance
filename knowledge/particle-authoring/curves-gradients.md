# Curves, gradients and units

Unity 6.7. A curve's horizontal axis depends on its property: Over Lifetime uses normalized particle age; emission rate curves use system time; By Speed maps a speed range. Read the property's reference before reusing a curve.

`ParticleSystem.MinMaxCurve`: Constant, Curve (multiplier × AnimationCurve), TwoConstants, TwoCurves. Two-curve randomization selects between curves; it is not automatically fresh noise every frame. Force Randomize has its own behavior. `MinMaxGradient`: Color, Gradient, TwoColors, TwoGradients, RandomColor. Random Color samples the gradient as a birth color rather than traversing it over age.

Suggested reusable profiles, `(normalized time, multiplier/alpha)`:

- **PuffSize**: (0,0.2), (0.15,0.65), (0.65,0.9), (1,1). Multiply Start Size; expands rather than inflating from nothing.
- **PulseSize**: (0,0.15), (0.15,1), (0.65,0.75), (1,0).
- **Fade** alpha: (0,0), (0.08,1), (0.55,0.8), (1,0).
- **Flash** alpha: (0,1), (0.15,0.7), (1,0).
- **TrailWidth**: head (0,1), tail (1,0); confirm which end of the renderer's UV/curve is the head.

These are author suggestions, not source-extracted presets. Use linear segments for reproducible examples; `AnimationCurve.Linear` builds a two-key linear segment. Set key tangents explicitly for multi-key linear curves (slope to adjacent key); default `Keyframe(time,value)` tangents are zero and give eased segments. For stepped pixel animation choose constant tangents through Editor curve tools or discrete frames. Smooth auto tangents can overshoot negative size/alpha; inspect interpolation, not just keys.

Gradient color keys and alpha keys have independent times. Set Start Color white when demonstrating Color over Lifetime so multiplication does not unintentionally tint it. Shader must consume vertex color and alpha. HDR material emission and exposure are separate from particle alpha; emission does not illuminate geometry without a lighting solution.

Rotation units differ in C#: module curves use radians, per-particle and emit values use degrees ([axes and units](axes-units-defaults.md)). A Gradient holds at most 8 color and 8 alpha keys. Lifetime in seconds, speed in world units/second; record scale, camera and duration with numerical recipes. [Runtime construction](runtime-generation.md).

Sources: [MinMaxCurve](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.MinMaxCurve.html), [MinMaxGradient](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.MinMaxGradient.html), [AnimationCurve](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AnimationCurve.html).
