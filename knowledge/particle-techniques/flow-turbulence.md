# Drift, turbulence, buoyancy and directional flow

Unity 6.7. Establish the main trajectory before random detail: upward for hot smoke, downward for rain, along a channel for water, around an axis for a vortex.

Start Speed sets initial impulse; Velocity over Lifetime supplies persistent flow; Force/Gravity supplies acceleration; Limit Velocity/Drag reduces motion. Noise should perturb that story. Use low-frequency, low-octave Noise for heavy smoke; finer small-amplitude variation for embers. Separate Axes keeps rain primarily vertical and underwater sediment primarily drifting. Wind/Force Field filters coordinate multiple emitters without making every particle identical.

Suggested smoke blockout, 1 m source: upward velocity 0.5–1 m/s, lifetime 1.5–3 s, low-frequency sideways noise, PuffSize and Fade profiles. Values are starting suggestions. If it looks like insects, lower frequency/strength; if the whole plume moves in lockstep, vary birth lifetime/size and field phase, not fresh random jumps every frame.

For shader flow, pan UVs along the texture's intended axis; a two-phase flow-map blend can hide reset seams. Decode vector maps consistently (e.g. `[0,1]` to `[-1,1]`) and import as linear data. A UV animation changes surface detail, not particle positions or collision. [Textures](../particle-authoring/textures.md), [water shader](../authoring/shaders-water-refraction.md).

Advanced GPU fields use curl noise/vector fields; scalar noise gradients are not automatically divergence-free curl noise. Use a documented node/field implementation instead of relabeling arbitrary noise. [Fields](../particle-authoring/modules-noise-fields.md), [quality](../particle-authoring/quality.md).

Sources: [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html), [Force](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysForceOverLifeModule.html).
