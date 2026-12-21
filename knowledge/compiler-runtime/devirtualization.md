## 2. Devirtualization

Virtual and interface calls can't be inlined and add an indirect jump. CoreCLR devirtualizes from the receiver's type; Unity 6.6 Mono and IL2CPP keep a virtual call even when the exact type is known (`new C().M()` included; IL2CPP interface calls go through `InterfaceFuncInvoker`). Calls become direct only for non-virtual methods, implicit interface implementations called through the class type and constrained calls on a struct type argument. Burst has no managed virtual calls or managed function pointers: technique 2 is its pattern.

```csharp
// Techniques in order of strength:
// 1. Non-virtual targets: in Unity 6.6 `sealed` does not make override calls direct on IL2CPP or Mono (Roslyn
//    emits the base method's token and both backends decide from it; MSVC /LTCG in Windows Master builds does
//    not devirtualize either); it turns an IL2CPP type test against the class into one pointer compare, and
//    IL2CPP emits no store check for reference stores into an array of a sealed class: 0.63 against 4.6 ns per
//    store (8.7 ns for a derived instance) with Incremental GC off, 9.5 against 12.7 ns with it on (the write
//    barrier comes on top), in a Windows x64 IL2CPP Master player. On Mono sealing makes the store check
//    cheaper (2.9 against 3.7 ns), not free.
//    For a direct call make the hot method non-virtual, or call an implicit interface implementation through
//    the class type:
public sealed class FastPath : IHandler { … }

// 2. Generics + a constraint instead of an interface parameter — a value-type argument
//    generates specialized code and the interface call disappears entirely:
static int Sum<T>(ReadOnlySpan<int> data, T op) where T : struct, IOp
    => … op.Apply(…) …;   // when T is a struct: zero virtual calls, inlinable, no boxing
// This is the core pattern of the BCL and high-performance libraries (the "strategy struct");
// .NET ✅ / IL2CPP ✅ (AOT specialization) only under Code Generation = OptimizeSpeed (the default), for
// instantiations known at build time and a generic depth of at most 6 (see below)

// 3. Do the type test once outside the hot loop and take a concrete-type branch inside it
//    (manual devirtualization; the branch's call is direct only when the method is non-virtual
//    or an implicit interface implementation):
//    if Handle overrides a virtual method, Mono and IL2CPP keep the vtable call after the test;
//    it pays only when one receiver type dominates the call site.
if (handler is FastPath fp) { for (…) fp.Handle(x); }
else                        { for (…) handler.Handle(x); }
```

IL2CPP specialization limits: past a generic depth of 6 a struct type argument silently compiles as fully shared code, and each shared level added about 10-15 ns per element in a Windows x64 IL2CPP Release player (i7-5930K), with no warning ([depth limit](il2cpp-generic-virtual-depth.md)); under OptimizeSize every value-type instantiation shares one body and the constrained call becomes a runtime lookup plus an indirect call.
