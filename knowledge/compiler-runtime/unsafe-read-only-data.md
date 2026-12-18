## Writing read-only data through unsafe code

Part of [unsafe: the last resort (L5)](unsafe.md).

**Never write read-only data through unsafe code** (`static readonly` fields, string literals, RVA static data): the result differs per backend. After `Unsafe.AsRef(in V) = 7` on `static readonly int V = 42` (Windows x64 players), Mono returned 42 from a method compiled before the write and 7 from one first compiled after it, IL2CPP 7 from both, and a Burst job 42; an element of a `static readonly` array written at run time was seen by Mono and IL2CPP, not by Burst. Data that changes after initialization is plain `static`, `SharedStatic<T>` for Burst, or a `NativeArray`.
