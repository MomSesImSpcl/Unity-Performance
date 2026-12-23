# Volume blending and environment ownership

Unity 6.7. A Volume supplies parameter overrides; a camera evaluates only Volumes on its Volume Mask, around its Volume Trigger (normally camera transform). Rendering layers, camera Culling Mask and Volume Mask serve different purposes.

**Baseline:** project Default Volume Profile, active URP-quality profile, then scene Volumes. Defaults are cached; animate scene/runtime profiles rather than mutating cached default settings and expecting per-frame refresh. Use a global base Volume at a deliberate low scene priority.

**Local:** disable Is Global; supply a supported 3D Box/Sphere/convex collider. Blend Distance fades influence **outside** the collider, reaching full spatial influence inside. Weight [0,1] scales contribution; it is not a radius. A camera/trigger outside the blend region gets no contribution. A Collider2D is not a substitute for the Volume framework's 3D collider query.

**Blending:** higher priority applies later; explicitly overridden parameters interpolate from the accumulated lower-priority result by influence. It is not a normalized weighted average of all profiles. Avoid depending on unspecified same-priority ties. Component active, parameter overrideState and parameter value are distinct gates.

**Interpolation types:** float/color/vector parameters have their class's interpolation; discrete enums/bools/textures can switch as soon as influence is nonzero. A Color Lookup texture is not smoothly crossfaded by Volume weight; only Contribution blends. Use parametric grading or two explicit sampled LUTs when a real crossfade is required. [LUT workflow](lut-authoring.md).

**Custom parameter:** subclass the appropriate VolumeParameter type and override Interp only with a defined unit/domain and endpoint behavior. Linear interpolation of a wrapped angle crosses the long way; normalized directions need a guarded normalization/spherical policy. Use NoInterp parameters for intentionally discrete data. Don't write an entire new manager to animate one float.

Practical layout: BaseLook (global), RegionLook (local, higher priority), PlayerFeedback (dedicated layer/Volume, controlled weight), Presentation/UI separately. For split screen assign per-camera masks/triggers and effects; a global feedback Volume visible to every player's mask affects all of them. Shared profile data still means shared values.

Tune a walk-through at known points: outside, blend boundary, halfway, inside; compare the effective camera stack, not only the Inspector's asset values. Teleports and scripted Volume update modes need explicit refresh. [Runtime](runtime-volumes.md), [camera ownership](camera-ui.md), [existing CPU/lifecycle context](../post-processing/postfx-cpu-side.md).

Sources: [6.7 Volumes](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/volumes-landing-page/volumes), core 17.7 VolumeManager/VolumeParameter implementation.
