## 3. Bounds check elimination

Every index into a managed array implies `if (i >= arr.Length) throw`. The JIT can eliminate it in shapes it can **prove safe**:

```csharp
// ✓ Eliminable: a forward for over 0..Length that doesn't reassign arr inside the loop
for (int i = 0; i < arr.Length; i++) sum += arr[i];

// ✗ Not eliminable (checked on every access):
for (int i = 0; i < count; i++) sum += arr[i];        // the JIT can't prove the relation between count and arr.Length
for (int i = arr.Length - 1; i >= 0; i--) …           // reverse (newer JITs handle some cases — don't bet on it)
sum += arr[i] + arr[i + 1];                            // compound indexing

// Fix: slice a Span first to fix the range, then iterate in the standard shape
var s = arr.AsSpan(0, count);
for (int i = 0; i < s.Length; i++) sum += s[i];
```

- The .NET JIT ✅ recognizes these shapes; IL2CPP ⚠️ generates its own checks, and relying on shape-based elimination is unreliable there → use the explicit stripping in [IL2CPP check stripping](il2cpp-check-stripping.md).
