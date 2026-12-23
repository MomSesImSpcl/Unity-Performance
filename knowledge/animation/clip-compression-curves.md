# Animation clip compression and curves

Scale curves, constant curves, culling: [Animator cost](animator-cost.md).

## Anim. Compression (clip import settings)

- **Off**: highest precision, but slower, with larger file and runtime memory. The manual calls it generally not advisable. For more precision, use Keyframe Reduction with lower error values.
- **Keyframe Reduction**: drops redundant keys on import; cuts runtime memory; changes curve evaluation. Legacy, Generic and Humanoid.
- **Keyframe Reduction and Compression**: also compresses keys in the file; affects file size only, runtime memory equals Keyframe Reduction. Legacy only.
- **Optimal**: Unity picks keyframe reduction or the dense format per curve. Generic and Humanoid only.
- Error values show only for Keyframe Reduction or Optimal. A rotation key is removed when its angle error is below Rotation Error (degrees). Position and Scale Error are percentages of the original value, so large absolute values (animation far from the origin) lose more keys: at 1011.2 with 10% the margin is about 101.
- **Resample Curves** (default on, only shown when the file has Euler curves): converts Euler to Quaternion with a key on every frame, which adds keys. Turn it off only if resampled animation shows interpolation problems.
- Extrapolation: only Constant is supported; other modes convert to Constant.
- **Mask** (clip import settings): masked curves are removed from the build, so file size and memory drop and less data is blended at runtime; an Animator layer mask applies only at runtime. An import mask fixes the clip for every user: use a layer mask when the same clip needs different masks.

## Check curves in the Animator Inspector

- Watch the **Curves (Pos, Rot & Scale)** count. On a humanoid it counts non-muscle bones (tail, cloth, pendant); unexpected ones may be unnecessary curves in the animation files.
- **Dense / Stream** split: Stream curves use significantly more memory than Dense. Anim. Compression Optimal lets Unity choose per curve.

## Update and layers

- **Update Mode**: Normal updates with `Update` and follows timescale. Animate Physics updates with `FixedUpdate`, in step with physics: for animated objects with physics interactions, such as characters pushing Rigidbodies. Unscaled Time updates with `Update` but ignores timescale, e.g. GUI at normal speed while gameplay is slowed or paused.
- A layer with weight 0 is skipped entirely. Layer and state machine overhead is small; an added layer costs what the clips and blend trees it plays cost.
- With no Controller assigned the Animator does no processing.
- A single clip with no blending can cost more in the Animator than in the legacy Animation component, because the Animator samples into temporary blend buffers and copies the curve data.

## Sampling poses in jobs

Without an Animator: AclUnity (Latios Framework 0.16.8, Unity Companion License, usable alone) decoded a 64-bone pose in 2.9 µs in a Burst job; `AnimationClip.SampleAnimation` took 26 µs, Transform writes included. Animator not measured (6000.7.1f1, i7-5930K).

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/assets-and-media/asset-types/models/importing/class-animation-clip, https://docs.unity.com/en-us/engine/6000.7/manual/animation-section/animation-mecanim/class-animator, https://docs.unity.com/en-us/engine/6000.7/manual/animation-section/animation-mecanim/mecanim-peformanceand-optimization, https://docs.unity.com/en-us/engine/6000.7/manual/animation-section/animation-mecanim/animation-clips/animation-mask-on-imported-clips
