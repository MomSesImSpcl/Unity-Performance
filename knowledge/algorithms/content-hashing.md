## Content hashing per backend

Hashes of byte buffers: asset or save checksums, cache keys, message IDs. None of these hashes is cryptographic: do not use them where an attacker picks the input. Not worth tuning for a hash computed once per load that does not show in a profile.

- **`UnityEngine.Hash128`** (SpookyHash V2): every buffer overload of `Compute`/`Append` is a native engine call, so call it once over a contiguous buffer, through the pointer overload. In Windows x64 players (Mono and IL2CPP Master) one `Compute(void*, 4096)` took 0.33 µs; the same 4 KB in 16-256-byte `Append` chunks took 2.5-19x as long, per `int` 33-160x, and `Compute(byte[])` 1.6-1.8x the pointer form. Only the `int` and `float` overloads run managed. A persisted `Hash128` ties the data to Unity keeping SpookyHash V2 and the same input encoding.
- **Managed code** (Mono x64 and IL2CPP x64 on Windows, timed outside a player): XXH64 over a pointer (the K4os.Hash.xxHash package, suggested before adding, or a hand C# 9 port) was the fastest stable choice on both backends. The auto-referenced `System.IO.Hashing` was 8-22x slower on Mono and 1.7-8x on IL2CPP for inputs of 64 bytes or more; Collections `xxHash3` called from managed code cost 20 ns (IL2CPP) and 57-82 ns (Mono) per call before hashing anything.
- **Inside Burst jobs** (Windows x64 players, AVX2): Collections `xxHash3.Hash64` was 1.4-1.6x faster than an XXH64 pointer port for 64-byte and 4 KB keys, 6-10% slower for 4- and 16-byte keys and 7% slower at 256 bytes; for short keys either is fine.
- ARM64 and 32-bit targets: not measured.
