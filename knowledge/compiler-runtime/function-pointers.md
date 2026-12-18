## 5. Function pointers and other C# 9+ tools

```csharp
// delegate*: no object header, no closure; an indirect call whose target is never inlined — for hot callback tables
unsafe {                                         // an unsafe block or method; needs Allow 'unsafe' Code or the asmdef's allowUnsafeCode
    delegate*<int, int, int> op = &Add;          // only static methods can be taken
    int r = op(1, 2);                            // Mono and IL2CPP (Unity 2021.2+): ≈ a direct call with the pointer taken once
}
static int Add(int a, int b) => a + b;
// Default on both backends: take &M once, after the target has run, into a static readonly field or startup table (costs nothing).
// Mono: each &M evaluation is a runtime helper call (43 ns per loop iteration in a Windows x64 player); a pointer taken before
// the target's first call keeps a jump trampoline and differs from a later one: never compare pointers for identity there.
// IL2CPP: taking &M is free and pointers taken before and after the first call are equal (Windows x64 Master player).
// Unmanaged calling conventions: managed and explicit Cdecl/Stdcall/Thiscall/Fastcall compile; extensible ones are not
// supported (6000.6 Manual). [UnmanagedCallersOnly] needs a self-declared attribute type; verified in Windows x64 Mono and
// IL2CPP players only (Android ARM64, iOS, Web and Mono ARM64 unverified): native code calls it through the pointer from &M,
// managed code only through a delegate* unmanaged[Cdecl]; never call it directly: IL2CPP throws ExecutionEngineException,
// also through MethodInfo.Invoke and Delegate.CreateDelegate. A native loop calling it cost 4.58 ns per call on IL2CPP and
// 10.4 ns on Mono, 6% and 13% less than a [MonoPInvokeCallback] delegate pointer.

// [SkipLocalsInit]: skips zeroing a large stackalloc (initlocals memsets it by default)
// Available only on .NET 5+ (System.Runtime.CompilerServices); Unity managed code has no such attribute,
// and inside Burst code you use the equivalent Unity.Burst.CompilerServices.SkipLocalsInitAttribute
[SkipLocalsInit]
static void Parse() { Span<byte> buf = stackalloc byte[512]; /* the stackalloc tier cap is 512 B; never read before being fully overwritten */ }

// ref returns / ref locals: access large structs through without copying
ref var slot = ref grid[Index(x, y)];  slot.hp -= dmg;   // no 24 B+ copy in and out
// readonly struct + in parameters: eliminates defensive copies
// (note that `in` on a non-readonly struct is actually slower)
```

P/Invoke marshaling and native call costs per backend: [P/Invoke and native calls](function-pointers-interop.md).
