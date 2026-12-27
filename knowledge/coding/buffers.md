# Temporary buffers and thread stack sizes: `stackalloc`, `ArrayPool`, resident buffers, recursion

The one answer for temporary memory, for every array or buffer that a method needs only for a while. Pooled lists and the pool API: [collection pools](collection-pools.md). Bytes of messages and files: [bytes and files](bytes-files.md).

## Three tiers by size and lifetime

Split three ways by size and lifetime, written as a project-wide helper, so bare `new T[]` never appears in code again:

| Tier | Mechanism | Applies to | Watch out |
|----|------|------|------|
| 1 | `stackalloc` (Span) | ≤512 B, consumed within the current stack frame | Never `stackalloc` inside a loop body, whatever the size: the memory is freed only when the method returns (every Unity backend), so allocate once before the loop and reuse the span; async methods can't use it → hoist the synchronous core out |
| 2 | `ArrayPool<T>.Shared` rent/return, or a collection pool | KB–MB scale, spanning a few frames; not per-frame buffers on Mono, which re-allocates `Shared` arrays after every GC (6000.6 IL2CPP players a 64 KB `byte[]` after some, not in 6000.7.1f1); arrays over 1,048,576 elements are never pooled; each further array of a size held at once per thread costs two monitor pairs; `Create()` does not trim but is slower | The rented array's length is ≥ what you asked for — slice it to the real length with Span; return it in `finally` only when nothing else (job, callback, pending I/O) still holds it |
| 3 | Pre-allocated resident + reuse | Large and long-lived (frame buffers, path points, mesh data) | Pair with a double buffer to prevent read/write tearing (see [frame data structures](lookups.md#handles-double-buffers-and-reused-containers)) |

```csharp
// Template: public APIs always take a Span; internally pick storage by tier
public static int ParsePacket(ReadOnlySpan<byte> data, ref PacketBuffer outBuf) { … }
```

Limits of tier 2 in full: [`ArrayPool<T>.Shared`](garbage.md#arraypooltshared). Skipping the zeroing of a `stackalloc` buffer: [`[SkipLocalsInit]`](function-pointers.md#skip-zeroing-a-stackalloc-buffer-skiplocalsinit).

## Larger `stackalloc`, recursion and small thread stacks

Tier 1's 512 B is far below every known thread stack in Unity 6.6 and stays a sound default; larger buffers and recursion depend on the stack size. Bound `stackalloc` lengths by a small constant and recursion depth, above all on job workers, the Web and 512 KB Apple secondary threads.

- Main thread: 1 MB on Windows (every player exe and Unity.exe reserve 1 MB) and iOS, 8 MB on macOS.
- Managed threads: 1 MB on Windows and iOS IL2CPP, 2 MB on Mono macOS and Linux; IL2CPP on Android, Linux and macOS ignores `maxStackSize` and uses the OS default (bionic 1 MiB minus 32 KiB, Apple secondary threads 512 KB, glibc the stack rlimit). A `maxStackSize` below 1 MB is real only in IL2CPP Windows players (Mono and the Editor give at least 1 MB), so a small thread stack that works in the Editor can overflow in an IL2CPP player.
- Web: emscripten `STACK_SIZE` 512 KB for the whole call chain, and an overflow corrupts memory silently.
- Job workers: 1 MB on Windows x64 like every engine thread (main, workers, render thread, thread pool; Mono, IL2CPP and the Editor), unknown on other platforms.
- **Burst jobs**: In Burst jobs the limit shows only at run time: Burst 2.0.0 compiles any constant `stackalloc` size without a message and zeroes the whole block, and in the Windows x64 Editor (6000.6.11f1) a 1 MB or 2 MB block overflowed the stack on the main thread (`Run()`) and on a job worker alike: one `System.StackOverflowException` log entry, the job body skipped, and `Run()` or `Complete()` returning normally; 4 KB and 64 KB ran on both (sizes between 64 KB and 1 MB, and players, not tested).
- **No recursion guard**: `RuntimeHelpers.EnsureSufficientExecutionStack` and `TryEnsureSufficientExecutionStack` are no recursion guard: always true under IL2CPP, false at half the stack under Mono.
- The Manual's "Main Thread Block Size" (4 MB) and "Job Worker Block Size" (256 KB) are `Allocator.Temp` blocks, not stack sizes.
