# Axes, units and defaults

Unity 6.7. Open when: writing particle modules from C#. Most of these go wrong without an error message. "Measured" means checked in 6000.7.1f1 ([checks](../../research/particles/coverage.md)).

## Which way a shape emits

| Shape | Start Speed moves particles along |
| --- | --- |
| Cone, Hemisphere, Box | the emitter's local **+Z**, not +Y (measured) |
| Circle, Donut | outward in the local XY plane |
| Edge | local +Y |

- Up (fire, smoke, splashes): rotate the emitter, or `shape.rotation`, by (-90, 0, 0). A Circle rotated this way lies flat on the ground.
- Away from a hit surface: `transform.rotation = Quaternion.LookRotation(hit.normal)`.
- Upright ring or portal facing Z: no rotation; orbit with `orbitalZ`.
- Straight up or down without rotating: `startSpeed = 0` and `velocityOverLifetime.y` with `space = World`.

## Units in C#

| Value | Unit |
| --- | --- |
| `main.startRotation`, `rotationOverLifetime`, `rotationBySpeed` | radians (the Inspector shows degrees) |
| `Particle.rotation`, `Particle.angularVelocity`, `EmitParams.rotation`, `shape.rotation`, `shape.angle`, `shape.arc` | degrees |
| `velocityOverLifetime.orbitalX/Y/Z` | radians/second (measured: 1 turned a particle 57.3° in 1 s) |
| `velocityOverLifetime.radial`, `x/y/z`, `startSpeed` | meters/second |
| Noise `strength` | no documented unit; tune by eye |

One turn in T seconds: orbital = 2π/T. A curve over lifetime scales with each particle's own lifetime, so distance and angle only match a design when the lifetime is constant.

## Easy to miss

- Velocity `x`, `y`, `z` must all use the same curve mode, and so must the three orbital axes; otherwise the Console shows "Particle Velocity curves must all be in the same mode". With `y = new MinMaxCurve(1f, 2f)`, also set `x` and `z` to `new MinMaxCurve(0f, 0f)`.
- `duration` and `randomSeed` can only be set while the system is stopped.
- Inherit Velocity and Rate over Distance only work in World simulation space.
- A Gradient holds at most 8 color and 8 alpha keys.
- Set Start Color white before using Color over Lifetime: the two multiply.
- `shape.radiusThickness = 0` emits from the rim or surface only.

## Renderer defaults

`maxParticleSize` is 0.5 (measured): a billboard never grows beyond half the viewport, so close flashes, smoke and shockwave cards stop growing. Raise it for those. `lengthScale` is 2, `velocityScale` 0, render mode Billboard, alignment View, culling Automatic (measured).

Stretched Billboard (measured): the particle position is the head, and the card trails behind it. Texture **U** runs along the motion, 0 at the head and 1 at the tail; V runs across. Draw streak masks lying down, bright end at U 0.

[Modules](modules-emission-shape.md), [motion](modules-motion.md), [vertex streams](vertex-streams.md).

Sources: [Shape module](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html), [Particle.rotation](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Particle-rotation.html), [startRotation](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.MainModule-startRotation.html), [Gradient.SetKeys](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Gradient.SetKeys.html).
