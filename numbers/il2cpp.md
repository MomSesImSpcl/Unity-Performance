# Numbers: IL2CPP code size, stripping, static fields, native callbacks

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Each entry names its setup.

## Static fields in loops

Rule: [class-init tests and static fields](../knowledge/coding/il2cpp-checks.md#class-init-tests-and-static-fields).

- **Static fields in loops**: il2cpp 6000.6.11f1 runs the class-init test and call at most once per method call, but MSVC (Windows x64 Master and Release) reloads the static-fields pointer and the fields on every iteration, and `[Il2CppEagerStaticClassConstruction]` removes only the init test, not the reloads. A 4,096-element loop `s += a[i] * X.A + X.B` in a Windows x64 Master player cost 0.945 ns per element (field initializers or an explicit static constructor), 0.859 ns (eager) and 0.883 ns (fields copied into locals before the loop): copy hot statics into locals. On Mono a class with an explicit static constructor keeps an init check and an init-trampoline call at every access (1.57 against 1.13 ns per element with field initializers, 0.895 ns with locals), so use field initializers there ([Mono `static readonly` folding](../knowledge/coding/method-calls.md#static-fields-on-mono)).

## Callbacks from native threads

Rule: [native code that calls C#](../knowledge/coding/build-runtime.md#native-code-that-calls-c).

- In Windows x64 players a callback from a new native thread cost 5,949 ns on IL2CPP Master against 4.63 ns on the managed main thread, and 4.76 ns after the thread called the exported `il2cpp_thread_attach(il2cpp_domain_get())` once from the plug-in (through `GetProcAddress`); Mono cost 52 ns from a native thread with no attach call.

## Generic code size

Rule: [code size](../knowledge/coding/il2cpp-generics.md#code-size).

- **Code-size cross product**: IL2CPP emits every instantiation of a generic method declared on an interface for every type that implements it, so a library whose interfaces declare generic methods and are implemented by many structs grows `GameAssembly.dll` with the square of its call sites: Cistern.ValueLinq 0.0.11 measured 6.1 MB at 8 sites and 17.1 MB (2.2 GB of C++) at 40, while `--generics-option=EnableFullSharing` (OptimizeSize) made it linear at 2,176 B per site (run-time cost not measured).
- Added `GameAssembly.dll` bytes per `Where`/`Select`/`Sum` site over its own struct, linear from 8 to 40 sites (6.6 IL2CPP Release, Windows x64 MSVC): hand loop 864, LinqFaster 1,984, LinqAF 3,856, System.Linq 12,912 (Low stripping, the program as only root); in player builds with Minimal stripping System.Linq cost 13,936-14,224 B per site with an `int` result and 27,904-28,304 B with a distinct struct result type per site (`Select` into the struct, then `Sum` with a selector, one operator more), ZLinq 1.6.1 6,096 and 16,448 B. IL2CPP Master adds 0.8-2.5 KB per site (System.Linq 15,072 and 30,704 B, ZLinq 8,560 and 18,816 B): ZLinq took 0.43-0.61 times System.Linq's bytes, the saving shrinking with struct results and in Master.

## Stripping level High

Rule: [managed stripping](../knowledge/coding/build-settings.md#managed-stripping-and-linker-files).

- In a small project (one scene with Burst, Collections and Mathematics code; 6000.7.1f1, Windows x64, i7-5930K) High against Minimal cut the IL2CPP Release player by 2.4% (`GameAssembly.dll` -13.3%, `global-metadata.dat` -16.4%) and the Mono player by 0.77% (`Managed/` -7.1%), every other shipped file unchanged, and shortened a clean IL2CPP Release build from a median 110.1 to 103.9 s, about 6% (3 builds per level; IL2CPP Master, incremental builds and larger projects not measured), although the Manual says High builds longest. It gave no measurable start-up gain in a smaller 6000.6.11f1 project's IL2CPP Master player: process start to the end of the first frame took 1,106 against 1,114 ms cold and 211 against 200 ms warm in batch mode, and 4,236 against 4,275 ms cold and 3,369 against 3,351 ms warm windowed (Fullscreen Window, Direct3D 12; medians of 20-22 launches, differences on both sides of zero; i7-5930K; larger projects and devices not measured).
