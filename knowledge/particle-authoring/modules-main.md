# Main module: initial state, space and time

Unity 6.7; APIs under `var main = ps.main`. Module structs are handles to their system: assign properties on the local handle, not a copied replacement system. Configuration allocates at authoring/setup time, not per frame.

- **Duration / Looping / Prewarm / Start Delay**: Duration controls the emission cycle, not the last particle's death. Prewarm requires Looping. One-shot bursts use Looping off, Play On Awake off, delay specified by the coordinator. Stop before changing settings that require a stopped system.
- **Start Lifetime / Speed / Size / Rotation / Color**: birth values. Enable 3D Size/Rotation for independent axes; Flip Rotation varies spin sign. Color/size lifetime modules multiply initial values. Shape supplies initial direction. Gravity Modifier scales project gravity; use zero for intentional hovering.
- **Simulation Space**: World for smoke, shell casings, rain and detached trails; Local for attached aura rings or nozzle cores; Custom follows a chosen transform. Space changes already-alive behavior; it is separate from Velocity module Space and Trails World Space.
- **Scaling Mode**: Hierarchy includes parent scale; Local ignores parents; Shape scales spawn positions without particle size. Keep roots uniformly scaled and test at 0.25×, 1× and 4×. World-space particles already emitted do not simply follow later root scaling.
- **Simulation Speed / Delta Time**: system clock rate, scaled/unscaled time. Keep UI effects alive during pause only intentionally. Slow motion must agree across particles, animation, audio and trails.
- **Emitter Velocity**: Rigidbody or Transform source feeds inherit/emission behavior. Teleporting is not physical motion; clear or rebase trails when moving pooled instances.
- **Max Particles / seed**: cap measured peak, not an arbitrary global count. Set `useAutoRandomSeed=false` and explicit `randomSeed` on each child for comparable previews; different children need distinct seeds. `randomSeed` and `duration` can only be set while the system is stopped.
- **Stop Action / Culling / Ring Buffer**: Callback can notify pooling, but root completion must include children and trails. Ring Buffer retains/recycles old particles and is unsuitable for normal natural completion. Culling Automatic pauses only looping systems offscreen. [Lifecycle](lifecycle.md), [cost](../vfx/particle-system-cost.md).

Applications: choose continuous cycles for ambience, finite emission plus tails for hits. Most initial properties do not retroactively rewrite live particles; clear/replay to compare settings.

Sources: [Main reference](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html), [ParticleSystem](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.html).
