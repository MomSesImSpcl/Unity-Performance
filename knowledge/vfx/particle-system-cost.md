# Particle System module and shader cost

System choice and VFX Graph: [Particles and VFX](particles-vfx.md). Particle jobs: [Particle jobs, VFX settings](particle-system-jobs-vfx-settings.md).

Unity's pages give no timings: measure in the Profiler (ParticleSystem markers) on the target.

## Modules (CPU simulation)

- **Noise**: each extra **Octave** adds significant cost; lower **Quality** cuts it significantly. Use the lowest quality that still looks right.
- **Collision**: **High** quality queries the physics system for every test. **Medium** and **Low** (static colliders) cache earlier collisions in a voxel grid: smaller Voxel Size is more accurate but uses more memory and runs less efficiently; lower quality lets some particles pass through colliders. **Max Collision Shapes** caps candidate shapes (extra ones are ignored, terrains first); **Enable Dynamic Colliders** off limits tests to static colliders; **Collides With** limits layers.
- **Culling Mode** (Main module): pausing offscreen is the most efficient. **Pause And Catch-up** simulates one large step when the system re-enters view and can spike in complex systems. **Max Particles** caps the count.
- **Lights**: cap **Ratio** and **Maximum Lights**; each lit particle is a realtime light, and an uncapped count can make the application run very slowly.
- **Mesh particles**: a shader with GPU instancing (Renderer > Enable Mesh GPU Instancing) gives a large boost over CPU-built mesh particles.

## Hundreds of small hits, bullet impacts: one shared Particle System per layer

Every enabled Particle System costs main thread time of its own, however few particles it holds. For small hits of one kind (sparks, dust, blood of many units) keep **one looping system per layer** in the scene and let it emit at the place of each hit: 600 hits per second with three layers cost 0.18 / 0.17 ms on the main thread instead of 2.0 / 2.2 ms with pooled effects, 100 per second 0.14 / 0.13 instead of 0.32 / 0.36 ms (IL2CPP / CoreCLR) ([numbers](../../numbers/particles.md#many-small-hits)).

```csharp
/// One shared system per layer for all small hits of one kind.
/// Every system is a child of this object, or its hits appear at its own place: Looping, no Emission module, Simulation Space World, Culling Mode Always Simulate, Max Particles for all hits at a time.
public sealed class SharedImpacts : MonoBehaviour
{
    [SerializeField] ParticleSystem[] layers;
    [SerializeField] int[] counts;

    void Awake() { foreach (var layer in layers) layer.Play(false); }

    public void Play(Vector3 point, Quaternion rotation)
    {
        transform.SetPositionAndRotation(point, rotation);
        for (int i = 0; i < layers.Length; i++) layers[i].Emit(counts[i]);
    }
}
```

- `Emit` ignores bursts and their delays: a layer that starts later gets its delay from Start Lifetime with an invisible first part, or stays out.
- All hits share one bounding box: the systems are drawn while one hit is visible, and sort as one object.
- Not for effects that follow an object, are stopped one by one, or need their own scale, color curve or sub-emitter: [pooled](../particle-authoring/lifecycle.md).

## URP particle shaders

- **Soft Particles** and **Camera Fading** work only with Depth Texture on in the URP Asset, so one such material keeps that texture's cost alive (turn it off when unused: [URP settings](../rendering-engine/urp-settings.md)).
- **Flip-Book Blending** may reduce performance.
- Each material feature (surface type, alpha clipping, receive shadows, smoothness source, emission, specular highlights) is a shader variant and needs its own SRP Batcher batch: turn off unused ones. Specular Highlights off renders faster.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/particle-system-modules/part-sys-noise-module, https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/particle-system-modules/part-sys-collision-module, https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module, https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/particle-system-modules/part-sys-lights-module, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shader-built-in-birp/shader-standard-particle-shaders/particle-system-optimization/part-sys-instancing, https://docs.unity.com/en-us/engine/6000.7/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/particles-lit-shader
