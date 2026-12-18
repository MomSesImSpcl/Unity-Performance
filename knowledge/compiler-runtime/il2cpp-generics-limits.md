## IL2CPP generics, restrictions and check defaults

Compile settings: [IL2CPP and compile time](il2cpp-compile-time.md). Check stripping: [IL2CPP check stripping](il2cpp-check-stripping.md).

- **Fallback generic code is slower** (it cannot know the type's size or whether it is a reference or value type). It is used when an instance is not found at compile time: `Activator.CreateInstance(typeof(G<>).MakeGenericType(t))`, `GetMethod(...).Invoke` on generics, generic virtual calls past the specialized levels, generic types nested more than 6 levels deep: [generic virtual methods and depth limit](il2cpp-generic-virtual-depth.md).
- **Mitigations**: `where T : class` when the argument is always a reference type (the fallback then uses reference-type sharing, no slowdown). `where T : struct` enables some optimizations, but value types differ in size so code stays slower. Force generation of needed instances with a never-called method that creates `GenericType<MyStruct>` or calls the generic method.
- **IL2CPP Code Generation** = Optimize for code size and build time: generates only the fully shareable version. Smaller build and faster compile, slower runtime.
- **Exception filters** run in a different order than on Mono (C++ exceptions simulate them). Keep filters free of side effects; move state changes into the `catch` block.
- **Not supported**: `dynamic` (needs JIT), reflection over `MarshalAs`/`FieldOffset` at run time, `Marshal.Prelink`, `System.Diagnostics.Process`. On desktop, Mono is the fallback if you need them.
- **Reflection-only code** can be stripped or missing at runtime; reflection-based serialization can fail for the same reason. See managed code stripping.
- **Native callbacks**: a managed method called from native code must be `static` with `[MonoPInvokeCallback]`; generic ones may need one `[MonoPInvokeCallback(typeof(...))]` per specialization.
- **Il2CppSetOption defaults**: NullChecks and ArrayBoundsChecks default enabled and the manual recommends keeping them; DivideByZeroChecks defaults disabled (enabling adds cost). Scope is assembly, type, method or property (accessors too); the most local scope wins.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/il2cpp/scripting-restrictions, https://docs.unity.com/en-us/engine/6000.6/manual/programming-environment/scripting-backends/il2cpp/il2cpp-runtime-checks
