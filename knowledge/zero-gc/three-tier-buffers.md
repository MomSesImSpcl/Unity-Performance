## §2 The three-tier buffer strategy (the uniform answer for temporary memory)

Split three ways by size and lifetime, written as a project-wide helper, so bare `new T[]` never appears in code again:

| Tier | Mechanism | Applies to | Watch out |
|----|------|------|------|
| 1 | `stackalloc` (Span) | ≤512 B, consumed within the current stack frame | Don't repeatedly stackalloc large amounts inside a loop; async methods can't use it → hoist the synchronous core out |
| 2 | `ArrayPool<T>.Shared` rent/return, or a collection pool | KB–MB scale, spanning a few frames; not per-frame buffers on Mono, which re-allocates `Shared` arrays after every GC (IL2CPP players a 64 KB `byte[]` after some); arrays over 1,048,576 elements are never pooled | The rented array's length is ≥ what you asked for — slice it to the real length with Span; return it in `finally` only when nothing else (job, callback, pending I/O) still holds it |
| 3 | Pre-allocated resident + reuse | Large and long-lived (frame buffers, path points, mesh data) | Pair with a double buffer to prevent read/write tearing (see [frame data structures](frame-data-structures.md)) |

```csharp
// Template: public APIs always take a Span; internally pick storage by tier
public static int ParsePacket(ReadOnlySpan<byte> data, ref PacketBuffer outBuf) { … }
```
