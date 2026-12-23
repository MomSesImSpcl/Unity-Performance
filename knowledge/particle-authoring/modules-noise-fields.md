# Noise, External Forces and Particle System Force Fields

Unity 6.7; `ps.noise`, `ps.externalForces`, `ParticleSystemForceField`. Use coherent variation to suggest turbulence, not a different random displacement each frame.

**Noise**: Strength controls displacement/motion, Separate Axes isolates drift; Frequency controls detail scale, Scroll Speed advects the noise field. Damping links strength and frequency so field scale changes preserve behavior. Octaves add overlapping noise; Octave Multiplier reduces successive strength and Octave Scale changes successive frequency. Quality changes detail and cost. Remap/Remap Curve reshape the output. Position/Rotation/Size Amount choose affected properties. Begin with one low-quality octave; add complexity only when visible. Too much high-frequency position noise makes heavy smoke look like insects.

**External Forces**: Multiplier scales wind/field influence. Influence Filter chooses a Layer Mask or explicit force-field List; use that to prevent a healing field influencing unrelated sparks. WindZone influence is a cosmetic force, not Rigidbody physics.

**Force Field**: Shape and Start/End Range define its volume. Direction XYZ supplies a linear force. Gravity Strength and Focus attract toward center/outer region. Rotation Speed, Attraction and Randomness create a vortex. Drag Strength, Multiply Drag by Size/Velocity slows particles. Vector Field accepts a 3D field with Speed/Attraction controls. Enable External Forces on the affected Particle System; moving a field GameObject alone does not affect systems that ignore it.

Applications: wind-driven snow (world direction + low noise), tornado (rotation+attraction+updraft), energy collection (bounded attraction), cloth-like spark ribbons (small rotation influence). A vector field is a sampled flow field; an SDF represents distance to a surface and serves a different purpose.

Common failures: Local/World mismatches, missing layer/list entries, strength small relative to initial velocity, noise hiding the intended silhouette. Isolate modules and use fixed seeds to diagnose. Cost and octaves: [Particle System cost](../vfx/particle-system-cost.md). [Orbit and vortex](../particle-techniques/orbit-vortex.md).

Sources: [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html), [External Forces](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysExtForceModule.html), [Force Fields](https://docs.unity3d.com/6000.7/Documentation/Manual/class-ParticleSystemForceField.html).
