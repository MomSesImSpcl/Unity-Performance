# SRA-39: Compute textures, paint and procedural simulations

Follow [conventions](conventions.md). Compute-supported API and writable texture/buffer formats required; WebGL does not run Unity compute shaders. Output is displayed by a separate material/graph. Start with the [complete bounds-checked texture kernel](../shader-authoring/compute.md).

**Controls/resources:** `_Size` integer dimensions, `_DeltaTime` positive seconds, `_Seed`, domain scale, distinct read/write textures, initial conditions, boundary mode and simulation-specific rates. Query kernel group sizes, ceil dispatch dimensions and guard every output index. Runtime owns allocation, bind, dispatch, swap, resize/reinitialize and release.

**Graph consumer:** Texture2D property bound to compute output → Sample Texture 2D → color/height/normal/mask blocks. Shader Graph does not schedule a compute simulation by sampling the texture. HLSL kernel uses matching integer/format/layout contracts; readback is optional and has a lifetime, not a required display step.

**Reaction-diffusion example:** store A/B concentrations in linear RG. Evaluate a normalized spatial Laplacian with declared texel/domain spacing. `dA=Da*lapA-A*B*B+feed*(1-A)`; `dB=Db*lapB+A*B*B-(kill+feed)*B`; write next=(A,B)+dt*(dA,dB). Feed/kill/diffusion/time-step/seed choices determine behavior; do not publish one tuple as universally stable. Clamp only as an explicit model/numerical policy, not a substitute for stability analysis.

**Ripples:** store current/previous height or height/velocity, integrate a discretized wave equation with a time/space step satisfying its chosen scheme, apply damping/boundaries, inject event impulses. Derive normals from output height in matching units. **Paint/footprints:** stamp masks/displacement and optional decay; use [stable interaction coordinates](../shader-techniques/interaction-fields.md). **Advection:** sample prior field at backtraced coordinates with declared velocity/dt and boundary conditions; not a full pressure solver.

Low route: CPU/generated static or animated texture; richer: bounded multi-stage solver with explicit dependencies. Global dependent phases require separate dispatches/resources; group barriers do not synchronize all groups. Buffers/indirect geometry also require [layout](../shaders/gpu-memory-layout.md), bounds/culling and a draw path. Follow existing [synchronization](../shaders/compute-sync-atomics.md).

Verify non-multiple sizes, first/last pixels, uniform/impulse state, mass/range expectations where the model has them, resize/reset, deterministic seed and unsupported-device fallback. A gradient test validates dispatch/output, not the numerical stability of a fluid or reaction simulation.

Sources: [ComputeShader](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ComputeShader.html), [existing dispatch](../shaders/compute-dispatch.md), [GPU algorithms](../shaders/gpu-parallel-algorithms.md).
