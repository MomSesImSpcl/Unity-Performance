# Orbit, spiral, helix, vortex and suction

Unity 6.7. Choose Local for a host-attached orbit, World for a detached vortex. Keep its axis and center explicit.

**Module route**: Circle/Donut birth positions, low or zero Start Speed, Velocity over Lifetime Orbital around one axis (Z for a Circle, which lies in local XY), Offset center, negative Radial for suction or positive for expansion. Add linear velocity along the axis for a helix. A Force Field with rotation+attraction+axial direction produces a less rigid vortex; enable/filter External Forces. Test with one particle and no noise first.

**Derived parametric route** for exact paths: `p(t)=center + r(t)*(cos(theta)*right + sin(theta)*up) + h(t)*axis`, `theta=theta0+omega*t`. Units: omega radians/second, r/h world units, basis orthonormal. Radius decreasing makes an inward spiral; rising h makes a helix. Apply this through a suitable particle job, VFX Graph operators or a few explicitly animated meshes. Do not mix absolute position control with an independently integrated velocity unless intended.

Keep particles away from singular attraction: clamp inverse-distance denominators and remove/fade inside a capture radius. A spring-like attraction with drag can overshoot; cosmetic orbit is separate from target tracking or gameplay capture. For morphing a moving center, decide whether old particles follow it or retain the original world center.

Suggested 2 m portal: radius 0.9 m toward 0.1 m in about one turn, narrow tail. Orbital is radians/second and Radial m/s, so for lifetime T use Orbital = 2π/T and Radial = -(0.8 m)/T: T 1.2 s gives 5.2 and -0.67. Orbital 1 turns only 64° in that time (measured). One value pair fits one lifetime: keep T constant. Give each particle a phase offset and gentle size/alpha taper. Low quality uses a scrolling ring mesh instead of dense orbit particles. [Portal](../particle-recipes/portal.md), [quality](../particle-authoring/quality.md).

Sources: [Velocity](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysVelOverLifeModule.html), [Force Fields](https://docs.unity3d.com/6000.7/Documentation/Manual/class-ParticleSystemForceField.html), [portal tutorial](https://danielilett.com/2020-06-14-tut5-8-urp-vfx-portal/).
