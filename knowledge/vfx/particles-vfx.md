# Particles and VFX Graph

Graph data, events and collisions: [VFX Graph data and events](particles-vfx-graph.md). Particle System module and shader cost: [Particle System cost](particle-system-cost.md). Overdraw in general: [GPU load](../rendering-engine/gpu-load.md). Particles inside uGUI: [UI cost](../coding/ugui-effects.md#particles-between-ui-elements).

## Which system

- **Particle System**: simulated on the CPU. Use it for low particle counts, for effects that must interact with physics or gameplay code, and on platforms without compute shaders (see [mobile](../platforms/mobile.md)).
- **VFX Graph**: simulated in compute shaders on the GPU, scales to millions of particles. Reading particle data back to the CPU is costly, and it cannot talk to the physics system; don't pick it for effects that gameplay must read.

## Capacity

- VFX Graph allocates particle memory for the full **Capacity** up front, alive or not. Set it to the peak alive count: read Alive/Capacity in the graph's **Particle System Info** panel, or set the Visual Effect's **VFX Control** Debug mode to Alive or Efficiency and play the effect.

## Bounds and culling

- An effect is culled when the camera cannot see its **Bounds**. Too large: the GPU keeps simulating and rendering when the particles are offscreen. Too small: the effect pops out while particles are still visible.
- **Automatic** bounds are recomputed every frame and are expensive; use them only while iterating. Ship **Manual** (or **Recorded** from the VFX Control panel, then Apply Bounds), with **Bounds Padding** for the margin.
- A culled system can still cast shadows when shadow casting is enabled on its output context.

## Rendering cost

- **Triangle** particles have half the geometry of quads: use them for fast-moving effects and large counts. **Octagon** particles crop quad corners; with textures transparent in the corners they cut overdraw. Check overdraw in the Rendering Debugger.
- Mesh outputs: low polygon counts. Set **Mesh Count** (up to four meshes per output) with **LOD** on, and the output switches to simpler meshes by screen-space percentage.
- Use simplified or unlit outputs (e.g. a stylized Shader Graph output) when the full Lit shader is not needed.
- **[HDRP]** **Low Res Transparency** renders transparent particles at lower resolution, about four times cheaper for slight blur.
- Texture size: reduce it for effects that never come close to the camera.
- Full-scene weather: spawn only in an **AABox** sized to the camera (slightly larger, to avoid popping) and wrap particles with a **Tile/Warp Positions** block tied to the camera, or enable **Frustum Culling** on the output. Capacity then drops too.

## Profiling

- VFX Graph profiling panels record timings in the Editor: compare blocks with them, don't treat them as measurements. They disable instancing for the inspected effect, and GPU timings are unavailable on Apple Silicon. Confirm on the target device with the Unity Profiler ([capture procedure](../measurement/capture-procedure.md)).
- Toggle single blocks off to A/B their cost, then re-enable them.
