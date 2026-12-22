# Unity 6.7 Editor probe and licensing

2026-12-22, Unity **6000.7.1f1**, temporary Built-in RP project, C# 9-compatible code, no external art assets. The initial Codex sandbox process could not obtain the user's existing license. Starting the same editor under the **normal Windows user account outside the sandbox** worked. No Hub activation, license-file copying, credential editing or broad permission changes were required.

For future Unity commands in this chat, use that normal-user execution context with the approved shell escalation. Keep the explicit editor/project/log paths; background launches use `Start-Process -WindowStyle Hidden`. This is a process context workaround, not a permanent change to the sandbox or Unity's licensing service.

## Executed checks

- Compiled and ran the exact `particle-authoring/runtime-generation.md` setup fragment.
- Fixed seed 41, simulate 0.1 s: **12 live particles**, as authored by the burst.
- Stop/clear then restart simulation with the same seed: first particle position matched within squared tolerance 0.000001.
- Stop emission then manually simulate 2 s: **0 live particles**. `time=0.3`, `IsAlive(true)=true`, `isEmitting=false`, `isPaused=true`: preview simulation must not be used as evidence for runtime pool completion. The first probe's overstrong `IsAlive=false` assertion was corrected to test manual drain only; runtime completion remains open.
- Saved a prefab with persisted original texture/material references and loaded it from AssetDatabase.
- Configured motion, inherit, emitter-speed lifetime, force, noise, external forces, collision/trigger, custom data, flipbook, trail and sub-emitter public APIs. This establishes setup success, not collision/trigger/descendant visual correctness.
- Rendered three simplified layer blockouts at 768×512, orthographic size 2.2, camera at (0,1,-8) looking toward (0,1,0), original 64×64 radial alpha texture and Built-in Sprites/Default material.
- Exit code **0**, completion marker `PARTICLE_PROBE_PASSED 6000.7.1f1`. [Result record](evidence/results.json).

## Images actually inspected

Campfire at 1.5 s: warm soft-disc flame layer, grey upward puffs, sparse tiny embers. It lacks tapered flame art/realistic internal detail.

![Campfire blockout](evidence/campfire.png)

Explosion at 0.2 s: radially spread orange cards, grey smoke and small yellow sparks. No ring, debris mesh, distortion or delayed-layer acceptance was tested.

![Explosion blockout](evidence/explosion.png)

Healing at 1.5 s: a sparse upward green mote layer. No moving character, attached ring or orbit was tested.

![Healing mote blockout](evidence/healing.png)

These are basic implementation checks, not completed recipes or production-quality effects. URP/HDRP/VFX Graph, target Players, UI/2D integration, runtime trail/pool completion, quality tiers and artistic acceptance remain in the [coverage gaps](coverage.md).
