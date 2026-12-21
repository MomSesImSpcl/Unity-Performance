## 2. Controlling struct layout

```csharp
// ✗ Unordered fields: wasted padding (structs are Sequential by default and neither Mono nor IL2CPP reorders them)
struct Bad  { byte a; double b; byte c; int d; }   // 24 B (7 B after a, 3 B after c)
// ✓ Ordered by size, descending
struct Good { double b; int d; byte a; byte c; }   // 16 B — 33% less memory; saves bandwidth only when a loop streams
                                                   //   whole elements and is bandwidth-bound

[StructLayout(LayoutKind.Sequential, Pack = 4)]     // explicit control; mandatory for network/file binary layouts
                                                    // Pack below natural alignment creates unaligned fields: keep
                                                    //   Interlocked and wide atomic fields naturally aligned (misaligned atomics fault on ARM64)
struct Packet { /* ... */ }

// Verification tools: Unsafe.SizeOf<T>() (the true managed size) / sizeof(T) (in an unsafe context)
// UnsafeUtility.SizeOf<T>() also gives the managed size; Marshal.SizeOf gives the marshalled one (bool: 4 B)
```

Key points:

- For structs held in arrays (millions of them), every byte saved is a megabyte of bandwidth saved — layout optimization pays off most here.
- `bool` occupies 1 B in managed memory (4 B, a Win32 `BOOL`, under default marshalling on both backends, so it is not blittable) but often induces padding; for large-scale data, merge them into bit flags (`byte flags`).
- **Struct fields keep declaration order** (C# emits structs as Sequential and neither backend reorders them); **auto-layout classes differ by backend**: IL2CPP keeps declaration order, Mono puts reference fields first (each group in declaration order) — anything depending on class layout (interop, unsafe offsets, serialization, overlap) must use `LayoutKind.Sequential` (which also turns Mono's grouping off) or `Explicit`.
- `LayoutKind.Explicit` + `FieldOffset` can build a union (for example reinterpreting float/int bits; the more modern route is `BitConverter.SingleToInt32Bits` / `Unsafe.As`). **Never overlap a reference field with a value field**: the spec forbids it, yet neither Unity backend rejects it (Unity's Mono checks only that references are pointer-aligned; IL2CPP emits a C++ `union` with no diagnostic). In Windows x64 Mono and IL2CPP Master players such a type loads, the GC keeps objects referenced through that field alive, and one value write leaves a forged reference that the GC scans and later reads would follow. Keep explicit-layout fields naturally aligned when the struct is shared between threads or used with `Interlocked`: misaligned offsets are accepted (IL2CPP included) and lose the atomicity guarantee.
- **Reading network/file binary layouts per backend** (Windows x64 players): `BinaryPrimitives.ReadInt32LittleEndian` cost 15.8 ns per read on Mono against 0.86 ns for `Unsafe.As<byte, int>` after one record check, and 0.68 against 0.55 ns on IL2CPP Master: keep it out of Mono hot loops ([serialization and packets](../zero-gc/serialization-packets.md)).
