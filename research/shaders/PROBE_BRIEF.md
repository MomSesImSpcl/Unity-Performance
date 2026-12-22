# Brief for the compile-only shader probe agent (PRB)

Goal: E4 evidence (Unity 6.7 generated shader code) for the claims below. Compile only: no GPU timing, no
player builds unless a claim needs one. Write `research/shaders/findings/PRB.md` in the findings format of
`research/shaders/README.md`, one finding per claim (confirmed, refuted or inconclusive, with the evidence).

## Shared machine rules (mandatory)

- Unity slot: add your line to `C:\Users\herdt\AppData\Local\Temp\claude\s\570657354667\scratchpad\probes67\slots.md`
  (`- shader session: PRB compile-only probes (since <UTC>)`) only when fewer than 3 lines are there;
  remove it when done or stopped.
- CPU lock: take `...\570657354667\scratchpad\probes67\cpu.lock` for each compile block, following
  `...\570657354667\scratchpad\checkpoint-rules.md` including "Lock fairness" (release after each block,
  wait 20 s, never chain blocks).
- Never touch `C:\Unity Projects\6.7Test` or `...\scratchpad\probes67\v4*`.
- Your project: a new folder `C:\Users\herdt\AppData\Local\Temp\claude\s\891347701769\scratchpad\prb\Project`
  created with Unity 6000.7.1f1 (`-batchmode -createProject`), URP and Shader Graph 17.7.0 from the
  Editor's built-in packages. No downloads, no Asset Store, no sign-ins.
- Check `mcp__ccd_session_mgmt__get_usage` before each compile block; at 95% of the 5-hour window save,
  commit your findings file, release the lock, remove your slot line, stop.
- Commit only your findings file (`git commit -q -m "research(shaders): PRB progress" -- research/shaders/findings/PRB.md`,
  retry on index.lock); never push.

## Method

Write small original test shaders (and one Shader Graph where a claim is about Shader Graph). Get the
compiled output per platform with the Editor's own compiler, from a batch-mode Editor script: for example
the Shader Inspector's "Compile and show code" path (internal `ShaderUtil.OpenCompiledShader` via
reflection) or `ShaderData.Pass.CompileVariant`, whichever works in 6.7; name the API you used. Record
Unity version, compiler (FXC, DXC, HLSLcc), target platform, keywords, and quote only short excerpts of
the generated code of your own test shaders.

## Claims

1. `half` compiles to 32-bit float on D3D11/D3D12 and Vulkan desktop by default, and to min16float or
   mediump with Player > Shader Precision Model = Unified; check GLES/Vulkan Android and Metal iOS output.
2. Shader Graph Branch node: both inputs are computed in the generated code.
3. Shader Graph keyword with "Allow Definition Override" (the default for new keywords) generates a
   ternary rather than `#if`, so both sides stay in every variant.
4. `[branch]` and `[flatten]` hints: kept or ignored by FXC (DXBC) and by DXC (D3D12 with `#pragma use_dxc`).
5. `UNITY_OUT_OF_BOUNDS_BRANCH`: what it expands to on Metal and D3D, and whether a guarded read stays a
   real branch in the Metal output.
6. A `UNITY_DEVICE_SUPPORTS_WAVE_ANY` (or `_NATIVE_16BIT`) keyword forces DXC and builds both variants.
7. StructuredBuffer of a struct with `float3` followed by `float`: stride and offsets on D3D vs Vulkan
   (SPIR-V or HLSLcc output) vs Metal.
8. Core RP `GPUSort` with a non-power-of-two count gives a wrong order (source reading, ALG): needs a run,
   so only if a compute dispatch in batch mode with a GPU device is possible; otherwise mark inconclusive.
9. GPU Resident Drawer depth-pyramid kernel on WebGPU: the groupshared barriers are removed in the
   generated code (UGS open question). Compile for WebGPU if the Editor supports it; otherwise inconclusive.

Report in at most 200 words: per claim confirmed/refuted/inconclusive, and your last commit hash.
