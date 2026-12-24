# Particle System jobs and VFX Graph settings

System choice, capacity, bounds: [Particles and VFX](particles-vfx.md). Jobs and Burst in general: [Job System](../jobs-burst-dots/job-system.md).

## Particle System jobs (CPU system, custom per-particle code)

- `ParticleSystem.GetParticles()` / `SetParticles()` run on the main thread and cannot use Burst. For custom per-particle behavior over many particles, a particle job spreads the work over worker threads and can be Burst compiled.
- By default, a job reads and writes only the particles of its own Particle System, passed in a `ParticleSystemJobData` struct. Anything else it needs goes in as extra job fields.
- Pick the interface by how the work splits:
  - `IJobParticleSystem`: one job, one worker thread, all particles of the system.
  - `IJobParticleSystemParallelFor`: many jobs on many threads, each sees only the particle at the index given to `Execute()`.
  - `IJobParticleSystemParallelForBatch`: many jobs on many threads, each sees the range of particles given to `Execute()`.
- Source gives no batch-size numbers: measure on the target device.

## System choice facts

- Particle System works in Built-in, URP and HDRP. VFX Graph: **URP and HDRP only**; collides with graph-defined elements, not the physics world. Main Camera depth and color: HDRP, and in URP 17.7 the Universal Renderer, which hands them over when a graph needs them (from its source; the manual still names only HDRP). In URP they come from the previous frame, without a normal buffer, and not with the 2D Renderer.
- On platforms with compute shaders both systems can be used together.

## VFX Graph project settings (Project Settings > VFX)

- **Max Capacity**: Unity skips any system that asks for more capacity than this.
- **Max Delta Time**: maximum time step allowed for simulation: `deltaTime = min(deltaTime, MaxDeltaTime)`. In Fixed Delta Time mode `deltaTime = N * FixedTimeStep` (N depends on frame rate) and can be 0 on some frames.
- **Fixed Time Step**: delay before simulation steps for effects set to Fixed Delta Time.
- **Batch Empty Lifetime**: keeps an emptied batch alive for N frames after its last instance goes. If no instance is created in that time, the empty batch is deleted.
- **Allow instancing** (Visual Effect component, default on): groups this instance with others of the same graph into one batch.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/particle-system-job-system-integration, https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/choosing-your-particle-system, https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.0/manual/VisualEffectProjectSettings.html, https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.0/manual/VisualEffectComponent.html, https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/Operator-MainCamera.html
