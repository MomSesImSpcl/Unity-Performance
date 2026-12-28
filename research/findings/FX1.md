# FX1: Shared particle systems, end of an effect, damage numbers, coroutine runner, size of finished effects

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage; main thread time above the same scene without the effect, median of 5 rounds in random order. Tables: `numbers/particles.md`, `numbers/timers.md`.

## Findings

### FX1-F01: Many small hits: one looping system per layer that emits at the place of each hit costs less than half of pooled effects at 100 hits per second and about a tenth at 600
- Conditions: three layers per hit, 100 and 600 hits per second. The systems share one bounding box and one place in the sorting.
- Evidence: `numbers/particles.md`, "Many small hits".

### FX1-F02: `ParticleSystem.Emit(int)` uses the shape and the place of the Transform at the time of the call
- Claim: moved between two calls, a system in world space emits at both places in one frame; bursts of the Emission module are not used.
- Evidence: particle positions in the player probe; [ParticleSystem.Emit](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ParticleSystem.Emit.html).

### FX1-F03: Asking `IsAlive(true)` for every running effect costs, a stored end time does not
- Evidence: `numbers/particles.md`, "Is the effect over".

### FX1-F04: One particle can show a whole number
- Claim: the 24 bits of the particle color hold the value, the shader cuts it into digits of a sheet. Color over Lifetime and Apply Active Color Space must be off, else other digits appear.
- Conditions: Linear color space, value up to 16,777,215.
- Evidence: picture of the player probe with twelve values, among them 0, 7, 65,535, 65,536, 1,234,567 and 16,777,215; times in `numbers/particles.md`, "Damage numbers".

### FX1-F05: Coroutines cost by step, not by waiting
- Claim: 10,000 coroutines in `WaitForSeconds` cost little per frame, 10,000 with a step in each frame cost milliseconds; iterators run by one loop cost a small part of that, and starting one needs less time and garbage.
- Evidence: `numbers/timers.md`. The order of the steps, `Stop` from inside a step and a start from inside a step: player test.

### FX1-F06: Size of finished effects
- Claim: median 3 systems and 25 particles alive, one-shots 0.4 to 0.5 s; nine of ten systems use Size and Color over Lifetime and no sorting; Max Particles is mostly left at 1000.
- Conditions: own count over about 2,000 stylized effects made for games, read from the settings of the systems, not from running them. It shows what is usual, not what is best.
- Evidence: own count.
