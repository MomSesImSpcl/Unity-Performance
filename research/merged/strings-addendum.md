# Merged findings: strings-serialization addendum

Status: done (ID check passed: 2 of 2 homed IDs placed exactly once, both in candidate Evidence lines; none missing, none duplicated, no other ID homed here)
Inputs: research/findings at commit 76e4fcb ("research: frozen merge input set"; E08.md unchanged at HEAD); research/merged/allocation-gc.md Re-home (E08-F20, E08-F21 to strings-serialization); 2 homed findings read in full; candidates read in research/merged/strings-serialization.md (STR-01 to STR-04, STR-12, STR-15 to STR-18, STR-28, STR-33), research/merged/algorithms-collections.md (ALGO-11, ALGO-12) and research/merged/numerics.md (NUMERICS-45); research/fixes.md; 2026-12-12.

Reading notes: each input finding ID has exactly one home, either in one candidate's Evidence line, in Dropped or in Re-home. Rule, Conflicts and Verify lines may mention IDs homed elsewhere. Knowledge line numbers refer to origin/main. strings-serialization.md is not edited: "Extends" entries add Evidence and conditions to an STR candidate for the rules phase to fold in; new candidates continue the STR numbering. .NET 10 APIs absent from Unity's .NET Standard 2.1 surface appear only as "not available" facts, never as a rule to use them.

## Candidates

### STR-36: Feed cryptographic hashes from one reused `byte[]` through the array overloads; Unity's span hashing overloads copy, and every finalization allocates the digest
- Class: default (Mono and IL2CPP class library)
- Rule: In Unity 6.6 the 2.1 span overloads of `IncrementalHash` and `HashAlgorithm` (the MD5, SHA-1 and SHA-256/384/512 providers) are fallbacks that no Unity hash class overrides: `IncrementalHash.AppendData(ReadOnlySpan<byte>)` is `ToArray()` plus the array overload, a copy of the input per call; `TryComputeHash` rents from `ArrayPool<byte>.Shared`, copies, hashes the array, clears and returns it (the base-span pattern of STR-33); `TryGetHashAndReset(Span<byte>, out int)` calls `GetHashAndReset()` and copies. Finalization allocates whatever API is used: `GetHashAndReset()` three digest-sized arrays, `ComputeHash(byte[])` two, `TryComputeHash` one (plus the pooled input copy). So keep one `byte[]` per hasher; copy a string's UTF-16 bytes into it with `MemoryMarshal.AsBytes(s.AsSpan()).CopyTo(...)` (no encoding pass; never `Encoding.X.GetBytes(string)` per call, STR-17); write scalar fields into the same buffer; call `AppendData(buffer, 0, n)`; expect at least one digest array per hash. Where the hash is not a security boundary (change detection, cache keys, deduplication), use a non-cryptographic hash chosen per backend by ALGO-12, not `System.IO.Hashing` on Mono (see Conflicts). A struct's bytes go in without a temporary through `MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref value, 1))` (both in 2.1), only for unmanaged structs without padding; otherwise write the fields explicitly. UTF-16 and UTF-8 bytes of the same text hash differently: fix one form per persisted format (persisted hashes: ALGO-11; Unity targets are little-endian, STR-28). The .NET 10 shape (span `AppendData`, digest into `stackalloc`) is CoreCLR evidence only and saves nothing in Unity.
- Do not apply when: hashing runs once per load or per user action (a few small arrays per hash); a struct has padding or reference fields (write fields instead of reinterpreting).
- Backends: Mono and IL2CPP (same unityaot 6000.6.11f1 class library, read from IL, not timed); Burst only through the non-cryptographic route (ALGO-12).
- Mechanism: the base `HashCore(ReadOnlySpan<byte>)` and `TryHashFinal` copy to and from arrays; `HashFinal` allocates the digest, and `CaptureHashCodeAndReinitialize` (reached through `TransformFinalBlock`) and the `Hash` getter clone it.
- Evidence: class library IL E4 with CoreCLR E1 E08-F20 (E1: dotnet/runtime PR 116175 diff of `PollingWildCardChangeToken.cs`; E4: ikdasm of unityaot 6000.6.11f1 `System.Core.dll` `IncrementalHash` and `mscorlib.dll` `HashAlgorithm`, `System.IO.Hashing.dll` members, `MemoryMarshal.CreateReadOnlySpan` in the 2.1 reference; E1: Collections 6.6.0 `xxHash3` source; hashing speed not measured).
- Also relevant: A13-F09 (homed in STR-33) for base span overloads as pooled copies; J15-F04 (homed in ALGO-12) for non-cryptographic hash speed.
- Conflicts: E08-F20 recommends `System.IO.Hashing` `XxHash3` for non-security hashes on allocation grounds; J15-F04 measured it 8-22x slower than XXH64 on Mono. Settled by J15-F04 (E5); see Conflicts.
- Knowledge target: missing: no knowledge line covers cryptographic hashing, its span overloads or feeding string bytes to a hash (no hits for `IncrementalHash`, `HashAlgorithm`, `ComputeHash`, SHA or MD5 in knowledge/; none in fixes.md); new file knowledge/algorithms/hashing.md (proposed by ALGO-11 and ALGO-12) is the natural place; knowledge/zero-gc/serialization-packets.md:3 (agrees on the padding condition for raw struct bytes; fixes.md: knowledge/zero-gc/serialization-packets.md L3).
- Verify: allocation and timing probe in Mono and IL2CPP players of `AppendData(ReadOnlySpan<byte>)` against `AppendData(byte[], 0, n)`, and of `TryComputeHash` against `ComputeHash` at small and large inputs (all costs here are read from IL).

### Extends STR-28: A `decimal`'s bits exist in 6.6 only as an `int[]`: read with the scalar constructor, keep `GetBits` out of hot loops
- Class: default (API surface, Mono and IL2CPP)
- Adds to the rule: the netstandard 2.1 reference has only array forms for a `decimal`'s bits: `decimal(int[] bits)` needs a caller-built 4-element `int[]`, and `decimal.GetBits(decimal)` allocates a new 4-element `int[]` per call. Read a `decimal` from a binary format with the scalar constructor `decimal(int lo, int mid, int hi, bool isNegative, byte scale)`, which needs no array; keep `GetBits` out of hot write loops. A C# 12 collection expression or `params` span for the bits would still build a heap array on Unity's references (ALLOC-25). The .NET 10 change behind this item (NRBF decoding builds the bits in a stack span) is CoreCLR evidence only. Decimal arithmetic stays out of hot code (NUMERICS-45).
- Do not apply when: decimals are serialized rarely (load, save on user action).
- Backends: Mono and IL2CPP (reference signatures read; allocation not measured).
- Mechanism: the 2.1 surface offers an array as the only container for the four bit words, so every `GetBits` call allocates one.
- Evidence: reference assembly E4 with CoreCLR E2 E08-F21 (E4: ikdasm of the 6000.6.11f1 `NetStandard/ref/2.1.0/netstandard.dll` `System.Decimal` members; E2: .NET 10 post items and timings; E1/E4 via the findings it names per item, not re-checked; E0 for Unity speedups).
- Also relevant: E08-F21's other items add only CoreCLR E2 to rules that already hold, and none of their .NET 10 APIs is in Unity 6.6: `DefaultInterpolatedStringHandler.Text` and fewer interpolation null checks (STR-01: no handler type at C# 9); span `MemoryExtensions.Split` in converters (STR-15, STR-16: tokenize with `IndexOf` and `Slice`); UTF-8 hex overloads (STR-18: no `Convert` hex methods in 2.1); the `ThrowIfNull` polyfill (C02-F01 (homed in compiler), C06-F10 (homed in csharp-general): non-inlined throw helpers called from an `if`); typed `GCHandle<T>` and a native buffer instead of a pinned array (D04-F01, D04-F02, D04-F04, C11-F09 (homed in interop-unsafe)); A17-F07 and E08-F01 (homed in allocation-gc) for the collection-expression fallback.
- Conflicts: none; each item agrees with the Unity rule it maps to.
- Knowledge target: knowledge/zero-gc/serialization-packets.md:3 (missing: `decimal` has no allocation-free bits API in 6.6; fixes.md: knowledge/zero-gc/serialization-packets.md L3 covers struct mapping only).
- Verify: whether a 6.6 `decimal` can be written as bits without allocation (reinterpreting its 16 bytes depends on the runtime's field order: not checked); an allocation probe of `GetBits` in a player.

## Conflicts

- `System.IO.Hashing` for non-security hashes (STR-36, ALGO-12): E08-F20 recommends `XxHash3.HashToUInt64` (no allocation in its IL) and Collections `xxHash3` in Burst or unsafe code, with speed unmeasured; J15-F04 (homed in ALGO-12) measured `System.IO.Hashing` 8-22x slower than XXH64 on Mono and 1.7-8x on IL2CPP, and managed Collections `xxHash3` at 20-80 ns per call even for 4-byte keys. Settled by J15-F04 (E5): allocation-free is not the deciding property; pick by ALGO-12.

## Dropped

- none

## Re-home

- none

## New errors

- Finding conflict not in fixes.md, settled here: `System.IO.Hashing` as the non-cryptographic hash (E08-F20 against J15-F04); see Conflicts. No knowledge line covers either finding's subject, so no knowledge line is contradicted.
