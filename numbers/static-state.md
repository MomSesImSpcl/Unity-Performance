# Numbers: static state

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Windows x64 players; Unity version and CPU where stated.

## First use of an annotated type

Rule: [static state in players](../knowledge/coding/static-state.md#in-players). "It" is the reset registration that the `[AutoStaticsCleanup]` generator adds.

- It runs in each annotated type's static constructor at the type's first use, not at player start-up: each annotated type's first touch cost about 46 µs more on Mono (JIT included) and 1.4 µs more on IL2CPP Master (wide run-to-run spread) than the same plain type, plus about 320 B, once per process, whatever the number of annotated fields (Windows x64 players, Unity 6.6, i7-5930K).

## Module initializers

Rule: [setup at start-up](../knowledge/coding/static-state.md#setup-at-start-up-not-in-a-module-initializer).

- In Windows x64 players IL2CPP Master (Release not run) ran every module initializer, of assemblies used or not, inside runtime start-up, 88-95 ms before the first `[RuntimeInitializeOnLoadMethod]` callback (`SubsystemRegistration`); Mono ran an assembly's initializer right before its first `SubsystemRegistration` callback, and that of an assembly without callbacks only at its first called method, after the first frame (same order in 5 of 5 runs; on Mono a small static method the JIT inlined into another assembly does not trigger it).
