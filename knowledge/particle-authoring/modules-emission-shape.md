# Emission and Shape combinations

Unity 6.7. `ps.emission`, `ps.shape`. Emission decides when/how many; Shape decides initial positions/directions; Main Start Speed decides initial speed.

**Emission**: Rate over Time is particles/second; Rate over Distance is particles/world unit travelled, useful for evenly spaced movement trails. It needs World simulation space and is not a timer for a stationary emitter. Bursts have Time (system seconds), Count, Cycles, Interval, Probability. Set rates to zero for a burst-only hit. Probability 1 and fixed seed make comparisons reproducible. Multiple burst cycles can accumulate while previous particles remain alive.

**Shape controls**: position, rotation and scale transform the emission geometry; alignToDirection sets the initial orientation and needs Local or World render alignment. Randomize Direction changes motion directions, Randomize Position scatters birth locations; Spherize Direction blends toward outward radial motion. None of these substitutes for time-varying Noise.

| Shape / properties | Useful result and failure to avoid |
| --- | --- |
| Sphere / Hemisphere, Radius Thickness | Volume vs shell explosion/debris; hemisphere sprays around local +Z ([axes](axes-units-defaults.md)) |
| Cone, Angle, Radius, length, emit-from mode | Flame/jet/spray; verify its local forward axis before adding gravity |
| Circle / Donut, Radius, thickness, arc | Rings/portal rim in the local XY plane; Arc Mode Random, Loop, Ping-Pong or Burst Spread controls distribution; Spread quantizes positions |
| Box edge/shell/volume, Rectangle, Edge | Weather volumes, screens, ribbons; spawn shape is not the eventual particle renderer |
| Mesh / MeshRenderer / SkinnedMeshRenderer | Surface/edge/vertex emission; normal offset lifts particles from the surface; select submeshes intentionally |
| Sprite / SpriteRenderer | 2D body emission; verify actual sprite area and source color/mask |

Mesh shape texture sampling can discard particles or tint them; texture Read/Write is required for CPU sampling. It increases memory; do not enable readability on every texture. A mesh assigned from script to Shape or to Mesh render mode also needs Read/Write; the Editor handles it for meshes assigned by hand. Sampling vertices favors dense topology; choose surface distribution when density should track area.

Example: impact dust = Hemisphere, burst, world space, bounded outward speed, low bounce and gravity. Spell charge = Circle rim, low start speed, inward radial velocity plus orbital motion. [Motion](modules-motion.md), [count budget](quality.md).

Sources: [Emission](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysEmissionModule.html), [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html).
