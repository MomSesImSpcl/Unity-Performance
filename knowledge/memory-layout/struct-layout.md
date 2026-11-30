## 2. Controlling struct layout

```csharp
// ✗ Auto layout + unordered fields: wasted padding
struct Bad  { byte a; double b; byte c; int d; }   // 24 B (7 B after a, 3 B after c)
// ✓ Ordered by size, descending
struct Good { double b; int d; byte a; byte c; }   // 16 B — saves 33% of memory bandwidth in array scenarios

[StructLayout(LayoutKind.Sequential, Pack = 4)]     // explicit control; mandatory for network/file binary layouts
struct Packet { /* ... */ }

// Verification tools: Unsafe.SizeOf<T>() (the true managed size) / sizeof(T) (in an unsafe context)
```

Key points:

- For structs held in arrays (millions of them), every byte saved is a megabyte of bandwidth saved — layout optimization pays off most here.
- `bool` occupies 1 B but often induces padding; for large-scale data, merge them into bit flags (`byte flags`).
- **Auto layout (classes, and structs by default) may be reordered by the runtime** — anything depending on memory layout (interop, serialization, overlap) must use `LayoutKind.Sequential` or `Explicit`.
- `LayoutKind.Explicit` + `FieldOffset` can build a union (for example reinterpreting float/int bits; the more modern route is `BitConverter.SingleToInt32Bits` / `Unsafe.As`).
