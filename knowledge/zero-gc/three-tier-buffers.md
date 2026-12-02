## §2 The three-tier buffer strategy (the uniform answer for temporary memory)

Split three ways by size and lifetime, written as a project-wide helper, so bare `new T[]` never appears in code again:

| Tier | Mechanism | Applies to | Watch out |
|----|------|------|------|
| 1 | `stackalloc` (Span) | ≤512 B, consumed within the current stack frame | Don't repeatedly stackalloc large amounts inside a loop; async methods can't use it → hoist the synchronous core out |
| 2 | `ArrayPool<T>.Shared` rent/return, or a collection pool | KB–MB scale, spanning a few frames | The rented array's length is ≥ what you asked for — slice it to the real length with Span; `finally` must return it |
| 3 | Pre-allocated resident + reuse | Large and long-lived (frame buffers, path points, mesh data) | Pair with a double buffer to prevent read/write tearing (see [frame data structures](frame-data-structures.md)) |

```csharp
// Template: public APIs always take a Span; internally pick storage by tier
public static int ParsePacket(ReadOnlySpan<byte> data, ref PacketBuffer outBuf) { … }
```
