## 3. Bounds check elimination

Every index into a managed array implies a compare and a branch to a throw (on IL2CPP one unsigned compare, `(uint)i >= (uint)arr.Length`, which also catches negative indexes). CoreCLR's JIT can eliminate it in shapes it can **prove safe**; Unity's Mono and IL2CPP differ (below):

```csharp
// ✓ Eliminable on CoreCLR (RyuJIT): a forward for over 0..Length that doesn't reassign arr inside the loop
for (int i = 0; i < arr.Length; i++) sum += arr[i];

// ✗ Not eliminable (checked on every access):
for (int i = 0; i < count; i++) sum += arr[i];        // the JIT can't prove the relation between count and arr.Length
for (int i = arr.Length - 1; i >= 0; i--) …           // reverse (newer JITs handle some cases — don't bet on it)
sum += arr[i] + arr[i + 1];                            // compound indexing

// CoreCLR fix: slice a Span first to fix the range, then iterate in the standard shape (Unity: spans below)
var s = arr.AsSpan(0, count);
for (int i = 0; i < s.Length; i++) sum += s[i];
```

- The .NET JIT ✅ recognizes these shapes. IL2CPP ⚠️ generates its own checks and the C++ compiler decides: MSVC 14.52 (Windows x64 Release) removes none; in read loops it hoists the field, null test and `Length` and folds the check into the loop compare, while store loops reload a field array and `Length` every iteration. NDK clang removes the check only in simple read loops and vectorizes them only at `-O2` without LTO or with full LTO, not in Android Release (`-Os`) or Master (ThinLTO) builds. In those Android builds (6000.6.11f1, ARM64, NDK clang 18.0.3, generated code read, not timed) a store loop over an array stays scalar with its bounds check and a `Length` reload every iteration, because under `-fno-strict-aliasing` the store may change the length; a `Span<T>` store loop gets full-width stores (or a `memset` call) only in Master, Release turns every `Span<T>` and `fixed` store loop into masked per-lane scalar stores, and a `fixed` zero loop stores 8 bytes per iteration in Master. To drop the checks use the explicit stripping in [IL2CPP check stripping](il2cpp-check-stripping.md).
- **Unity's Mono (x64)** removes no bounds check: every element keeps its check, and instance fields, statics, a field-held array and its `Length` are reloaded every iteration; a `try` around the loop moves the accumulator to the stack. Only `fixed` or other pointers avoid the check: `fixed` over `int[]` beat `for` 1.4-1.5x on Mono and 1.9-2.4x on IL2CPP (6000.7.1f1, i7-5930K); a `ref` walk (`Unsafe.Add`) matched it only on IL2CPP and never paid on class arrays. Copy field-held arrays and `Length` into locals before hot loops. Jagged against flat arrays: [hotpath structure](../memory-layout/hotpath-structure.md); `List<T>` indexer cost: [collection internals](../algorithms/collection-internals.md).
- **Spans on Unity's backends**: the slice is a CoreCLR fix. On Unity's Mono it removes no check: a span index loop cost 1.38x an array loop for a 4,096-element `int` sum in a Windows x64 player (1.19-1.5x in other loop shapes), so prefer the array or pointers in Mono-only hot loops. On IL2CPP span indexing is the inline `il2cpp_span_get_item` helper (one unsigned compare), timed equal to array indexing in a Windows x64 Release build and 1.03x in a Master player. `[Il2CppSetOption(Option.ArrayBoundsChecks, false)]` does not remove it (identical Master and Release machine code), so a check-free IL2CPP loop needs the backing array under that attribute, or a pointer. Read on MSVC (Windows x64) only.
