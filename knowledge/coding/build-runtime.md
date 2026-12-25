# IL2CPP, Mono, CoreCLR: reflection, generics, stripping, platform limits

Read this whole page before you write the code. It applies to code that depends on the scripting backend (AOT on IL2CPP) or the platform: reflection, `dynamic`, `Reflection.Emit`, `Expression.Compile`, `Activator.CreateInstance`, `MakeGenericType`, generic virtual methods, source generators, types that only reflection or a serializer reaches, `[Preserve]` and `link.xml`, `#if ENABLE_IL2CPP`, native code that calls C# (`[MonoPInvokeCallback]`), integer division on IL2CPP, and APIs from newer .NET versions. The Editor runs Mono, so code that works in Play mode can throw, run slower or miss types in an IL2CPP player.

## Which runtime runs the code

- **IL2CPP**: ship mobile with it (AOT: no JIT warm-up, native optimization; the only backend on iOS and Android ARM64, as on tvOS, visionOS, Web, consoles, Linux ARM64, Embedded Linux and QNX), and set C++ Compiler Configuration to Master. It is not uniformly faster per operation than Mono (null checks unless stripped, interface calls that scan the receiver's interface table, a locked lookup per generic virtual call, class-init checks, shared generic code). In Unity 6.6 `sealed` does not make override calls direct on IL2CPP or Mono. In hot code call a non-virtual method, an implicit interface implementation through the class type, or a method of a struct type argument (`where T : struct, IOp`): [method calls](method-calls.md#virtual-and-interface-calls).
- **Mono**: the Editor, and the default for players where several backends exist. Mono numbers don't carry over to IL2CPP.
- **CoreCLR (Experimental, Unity 6.7)**: desktop players only, a technical preview for functional testing, not for production. `UnsafeUtility.PinGCObjectAndGetAddress` and `PinGCArrayAndGetDataAddress` throw there: [CoreCLR player](coreclr-player.md).
- **Hot-update assemblies** (HybridCLR, ILRuntime): an interpreter may run them. Within one build, AOT-compiled assemblies and interpreted assemblies can differ by an order of magnitude in the unit cost of loop iteration and allocation. When the framework's AOT metadata supplement list is empty, a new value-type generic instantiation crashes on device, even an enum as a dictionary key: [check the assembly first](runtime-compatibility.md#hot-update-assemblies).
- **Backend `#if` chains**: the CoreCLR player defines `ENABLE_CORECLR` and neither `ENABLE_MONO` nor `ENABLE_IL2CPP` (the 6.7 Manual documents none of this), so `#if ENABLE_MONO ... #elif ENABLE_IL2CPP ... #else` sends it to `#else`. Never let that `#else` throw or assume Mono or IL2CPP; branch on the capability the code needs instead.
- **Language and class library**: Unity 6.7 compiles at C# 9 against .NET Standard 2.1 or .NET Framework on every backend (CoreCLR: .NET Standard 2.1 only), so `CollectionsMarshal`, `System.Runtime.Intrinsics` and libraries built for .NET 8 or later cannot be used from scripts. Not sure whether an API or language feature exists: [what works where](runtime-compatibility.md).

## Reflection and code created at run time

- ❌ `Reflection.Emit` and expression tree `.Compile()` under IL2CPP (the `unityaot` profile): Emit code compiles for every backend, but the `DynamicMethod` constructors and `CreateDelegate` only throw `PlatformNotSupportedException`; `Expression.Compile()` works but builds a delegate on the LINQ expression interpreter (the profile has no expression compiler), which walks interpreter instructions on every call (one compiled expression delegate cost 577 ns per call in a 6000.7.1f1 Windows x64 IL2CPP Master player, 1.78 ns in the CoreCLR player; [numbers](../../numbers/coreclr.md#calls)). Branch on `RuntimeFeature.IsDynamicCodeCompiled` (constant per profile) to give IL2CPP a precomputed path.
- **Instead of code created at run time**: a **source generator** (compile-time generation, the modern standard answer for serializers and mappers).
- Source generators in Unity: a DLL targeting netstandard2.0, built against Microsoft.CodeAnalysis.CSharp 4.3 (the host compiler is Roslyn 4.10; newer APIs may load but are outside Unity's contract), labeled `RoslynAnalyzer` with all plugin platforms cleared and scoped by asmdef placement. Unity does not run MSBuild: import every dependency DLL as an extra analyzer and pass options as `build_property.*` lines in the assembly's `is_global` `.globalconfig`. Generated code must compile at C# 9.
- Reflection itself works but is slow and obstructs stripping: replace hot-path reflective access with a source generator, or cache a delegate at startup with `Delegate.CreateDelegate` (portable). A `delegate*` from `MethodInfo.MethodHandle.GetFunctionPointer()` works on IL2CPP (it returns the method's `MethodInfo*`, which a managed `delegate*` call loads); on Mono that route is unchecked.
- New generic instantiations created at runtime run IL2CPP's slower shared fallback code ([generics](#generics-on-il2cpp)); stripping and AOT limits still apply.
- **Not supported on IL2CPP**: `dynamic` (needs JIT), reflection over `MarshalAs`/`FieldOffset` at run time, `Marshal.Prelink`, `System.Diagnostics.Process`. On desktop, Mono is the fallback if you need them.

## Generics on IL2CPP

- Generic value-type arguments get specialized code only under IL2CPP Code Generation = OptimizeSpeed, up to 6 nesting levels (deeper ones silently run fully shared code: [depth limit](il2cpp-generics.md#depth-limit)); OptimizeSize shares them all, and enums share one body per underlying type. A generic method counts its own instantiation, so the terminal call of a chain whose type is 6 deep already runs shared. OptimizeSpeed is the default.
- Reference types share code whose type-dependent operations fetch type data at run time (IL2CPP RGCTX lookups; on Mono a trampoline call per use, not hoisted out of loops, and a per-site `is T` cache costing about 70 ns per check when object types alternate); neither backend inlines a callee that needs such a lookup. In hot generic code hoist type-dependent reads out of loops or use struct type arguments.
- **Fallback generic code is slower** (it cannot know the type's size or whether it is a reference or value type). It is used when an instance is not found at compile time: `Activator.CreateInstance(typeof(G<>).MakeGenericType(t))`, `GetMethod(...).Invoke` on generics, generic virtual calls past the specialized levels, generic types nested more than 6 levels deep: [generic virtual methods and depth limit](il2cpp-generics.md#depth-limit).
- **Avoid the fallback**: `where T : class` when the argument is always a reference type (the fallback then uses reference-type sharing, no slowdown). `where T : struct` enables some optimizations, but value types differ in size so code stays slower. Force generation of needed instances with a never-called method that creates `GenericType<MyStruct>` or calls the generic method.
- **Generic virtual calls**: every IL2CPP call to a generic virtual or generic interface method (a method with its own type parameters) does a hashed lookup under a shared reader lock (`GenericVirtualFuncInvoker`, `GenericInterfaceFuncInvoker`). Keep them off hot paths, above all when several threads call them: put the type parameter on the class or interface (`IHandler<T>` with a non-generic `Handle(T)`). Serializers that dispatch nested values through such a method (MemoryPack on netstandard) pay it per nested object. Cost against a plain virtual call not measured.
- **`Unsafe.Unbox<T>` over a generic T** (method, class or struct type parameter) fails IL2CPP conversion with an internal error, also in a never-called member of a used generic type, so the player build fails; Mono runs it. Use it only with a concrete value type, or unbox with a `(T)obj` copy. Seen in 6000.6.11f1, other versions not checked.
- Generics plus value types expand code size combinatorially under AOT: use them for the extremely hot paths, but sprinkling them everywhere slows compilation and grows the build. [Sizes per call site](il2cpp-generics.md#code-size).

## Types and members that only reflection reaches

- **Reflection-only code** can be stripped or missing at runtime; reflection-based serialization can fail for the same reason. Keep it with `[Preserve]` or an entry in `link.xml`; the [stripping level](build-settings.md#managed-stripping-and-linker-files) decides how much is removed.
- **Attributes named `PreserveAttribute`**: at Medium and High the linker keeps the member but drops attribute instances whose class has that name or derives from one that has, so `GetCustomAttribute` returns null in the player but works in the Editor, at Minimal and Low (IL2CPP, CoreCLR at Medium; 6000.7.1f1). Derive an attribute that is read at run time from `System.Attribute` and keep the code with a separate `[Preserve]` or `link.xml`.

## Behaves differently in a player

- **Integer division**: by default IL2CPP does not throw on a zero divisor or `int.MinValue / -1` as Mono does (undefined behaviour), and Burst never checks either. Check every run-time divisor before dividing ([details](il2cpp-checks.md#division-by-zero)).
- **Exception filters** run in a different order than on Mono (C++ exceptions simulate them). Keep filters free of side effects; move state changes into the `catch` block.
- **`EntityId` after destruction**: in Windows x64 Mono and IL2CPP Master players `GetEntityId()` returns `EntityId.None` after `DestroyImmediate`, while the Editor keeps the cached id; `GetHashCode()` stays the same. Store the id at registration and remove by the stored id (6000.6.11f1, stripping Minimal; `Destroy` and Development players not run).
- **SIMD**: on Mono and IL2CPP `Vector<T>` compiles but is not accelerated, and .NET hardware intrinsics are missing on every Unity backend: use [Burst](burst-jobs.md), which emits no SIMD on the Web.
- **Garbage collection**: Unity's web platform and the CoreCLR player have no incremental GC, and setting `GarbageCollector.GCMode` throws in the CoreCLR player: [GC modes](gc-modes.md).

## Native code that calls C#

- **Native callbacks**: a managed method called from native code must be `static` with `[MonoPInvokeCallback]`; generic ones may need one `[MonoPInvokeCallback(typeof(...))]` per specialization.
- **Callbacks from native threads**: IL2CPP attaches and detaches a native thread it does not know around every callback; Mono attaches it once. In Windows x64 players a callback from a new native thread cost about 6 µs on IL2CPP Master and about 5 ns once the thread had called the exported `il2cpp_thread_attach(il2cpp_domain_get())` once from the plug-in (through `GetProcAddress`); on Mono it cost 52 ns with no attach call ([numbers](../../numbers/il2cpp.md#callbacks-from-native-threads)). A self-declared `[UnmanagedCallersOnly]` export behaved the same. For frequent callbacks from native worker threads (audio, networking, decoders), attach each worker thread once and detach it before it exits, or queue results natively and drain them from a managed thread.
- Calling native code from C#: [P/Invoke and native calls](../compiler-runtime/function-pointers-interop.md).

## Constants and static fields in hot code

- Use `const` for numeric constants in hot IL2CPP code. A `static readonly` field gets a class-init test in IL2CPP.
- Copy static fields that a hot loop reads into locals before the loop, and give their class field initializers instead of an explicit static constructor, which costs a check at every access on Mono: [why](il2cpp-checks.md#class-init-tests-and-static-fields).

## Open only if

- you need to know whether a C# feature, .NET API, SIMD type, function pointer or pinning call works in this Unity version and backend, or the project uses a hot-update framework: [what works where](runtime-compatibility.md)
- generic types are nested deeply, a generic library or struct pipeline (LINQ replacement, serializer) is used at many places, or the build grows because of generics: [IL2CPP generics](il2cpp-generics.md)
- you want to remove null or bounds checks from a hot managed method, or a hot loop reads static fields or calls `Math.Min`/`Max`/`Abs`: [IL2CPP checks](il2cpp-checks.md)
- you choose the backend, C++ configuration, LTO or stripping level, write `link.xml` or `link.substitutions.xml`, or want shorter compile times: [build settings](build-settings.md)
- the code must run in the CoreCLR player: [CoreCLR player](coreclr-player.md)
- you set `GarbageCollector.GCMode`, turn incremental GC off, or allocate large or pinned buffers: [GC modes and the managed heap](gc-modes.md)
- you change Burst settings, read the Burst Inspector or time Burst code in the Editor: [Burst build settings](burst-build-settings.md)
- you write Burst intrinsics or need to know which SIMD level a platform gets: [Burst targets](burst-targets.md)

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/il2cpp/scripting-restrictions, https://docs.unity.com/en-us/engine/6000.7/manual/programming-environment/scripting-backends/il2cpp/il2cpp-runtime-checks
