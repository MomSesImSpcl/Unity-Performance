## 2. Devirtualization

Virtual and interface calls can't be inlined and add an indirect jump:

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
// .NET ✅ / IL2CPP ✅ (AOT specialization)

// 3. Do the type test once outside the hot loop and take a concrete-type branch inside it
//    (manual devirtualization; the branch's call is direct only when the method is non-virtual
//    or an implicit interface implementation):
if (handler is FastPath fp) { for (…) fp.Handle(x); }
else                        { for (…) handler.Handle(x); }
```
