# Configure Particle Systems from C#

Unity 6.7. Prefer a saved prefab for static effects; runtime generation is for genuinely dynamic topology/settings. Configure while stopped, cache handles/components, share materials, and allocate curves/arrays at setup. Follow [core C# rules](../../rules/unity-csharp-core.md).

Example setup fragment; caller owns a valid `ParticleSystem ps` and pipeline-compatible `Material material`. Suggested 1 m burst, not a production preset:

```csharp
ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
var main = ps.main;
main.playOnAwake = false;
main.loop = false;
main.duration = 0.3f;
main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.6f);
main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 3f);
main.startSize = 0.15f;
main.startColor = Color.white;
main.simulationSpace = ParticleSystemSimulationSpace.World;
var emission = ps.emission;
emission.rateOverTime = 0f;
emission.rateOverDistance = 0f;
emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)12) });
var shape = ps.shape;
shape.enabled = true;
shape.shapeType = ParticleSystemShapeType.Hemisphere;
shape.radius = 0.05f;
shape.rotation = new Vector3(-90f, 0f, 0f); // Hemisphere emits along +Z; this turns it up
var size = ps.sizeOverLifetime;
size.enabled = true;
size.size = new ParticleSystem.MinMaxCurve(1f,
    AnimationCurve.Linear(0f, 1f, 1f, 0f));
var gradient = new Gradient();
gradient.SetKeys(
    new[] { new GradientColorKey(Color.white, 0f),
        new GradientColorKey(Color.gray, 1f) },
    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
var color = ps.colorOverLifetime;
color.enabled = true;
color.color = new ParticleSystem.MinMaxGradient(gradient);
ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
```

Set the root pose before `Play(true)`. `EmitParams` can supply per-event position, velocity, size and color without rebuilding modules; convert positions into the system's simulation space, and set `applyShapeToPosition` deliberately. Disable rate emission for a shared manual impact emitter.

For other modules use the handle named in its module topic; enable explicitly and set the specific properties, not raw serialized YAML. Build child references before registering [sub-emitters](modules-sub-emitters.md). Preallocate lists for particles/collisions/custom data; custom high-count motion may use [particle jobs](../vfx/particle-system-jobs-vfx-settings.md). [Replay](lifecycle.md).

Sources: [ParticleSystem](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.html), [MinMaxCurve](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.MinMaxCurve.html).
