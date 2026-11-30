## 2. Devirtualization

Virtual and interface calls can't be inlined and add an indirect jump:

```csharp
// Techniques in order of strength:
// 1. sealed: write classes sealed by default (both the JIT and IL2CPP can turn a virtual call into a direct one)
public sealed class FastPath : IHandler { … }

// 2. Generics + a constraint instead of an interface parameter — a value-type argument
//    generates specialized code and the interface call disappears entirely:
static int Sum<T>(ReadOnlySpan<int> data, T op) where T : struct, IOp
    => … op.Apply(…) …;   // when T is a struct: zero virtual calls, inlinable, no boxing
// This is the core pattern of the BCL and high-performance libraries (the "strategy struct");
// .NET ✅ / IL2CPP ✅ (AOT specialization)

// 3. Do the type test once outside the hot loop and take a concrete-type branch inside it
//    (manual devirtualization):
if (handler is FastPath fp) { for (…) fp.Handle(x); }
else                        { for (…) handler.Handle(x); }
```
