## 5. Function pointers and other C# 9+ tools

```csharp
// delegate*: no object header, no closure, a call is just a call — the ultimate form for hot callback tables
unsafe delegate*<int, int, int> op = &Add;      // only static methods can be taken
int r = op(1, 2);                                // ≈ a direct call; .NET ✅ / IL2CPP ✅ (Unity 2021.2+, with limited support for unmanaged calling conventions)
static int Add(int a, int b) => a + b;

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
