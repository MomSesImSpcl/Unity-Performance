# Numbers: messages, serializers, spans, hashes, unsafe code

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64 players, i7-5930K.

## Reading one value

Rules: [read messages and binary files](../knowledge/coding/bytes-files.md#read-messages-and-binary-files).

- **Read cost per backend** (ns per 4-byte read, Windows x64 players, Mono / IL2CPP Master): `BinaryPrimitives.ReadInt32LittleEndian` 15.8 / 0.68, `MemoryMarshal.Read<int>` 14.2 / 0.68, `Unsafe.As<byte, int>` 0.86 / 0.55, a `fixed` pointer 0.84 / 0.25.
- On IL2CPP slice the span once: a write through `AsSpan(offset)` rebuilt per value cost 7.9 ns.
- **`decimal`**: `decimal.GetBits` allocates an `int[4]` per call (124 ns and 47.5 B on Mono, 106 ns and 63.5 B on IL2CPP); read with the constructor `decimal(int lo, int mid, int hi, bool isNegative, byte scale)` and keep `GetBits` out of hot write loops. `MemoryMarshal.Cast<decimal, int>` over a one-element span reads the 16 bytes as `flags, hi, lo, mid` without allocating on both backends (27.9 ns on Mono, 0.84 ns on IL2CPP), but that order is a class-library detail, not an API promise.

## A `bool` with another byte value

- A byte of 2 reads differently per backend and site (Windows x64 players): true for `if (b)` but unequal to `true` on Mono and in IL2CPP fields and array elements, `b ? 1 : 0` = 2 for an IL2CPP `bool` parameter (MSVC; other C++ compilers may differ), `false` for a `NativeArray<bool>` element in Burst.

## Hand-written code and MemoryPack

- "Above" are the rules in [bytes and files](../knowledge/coding/bytes-files.md). **Hot paths**: the hand reader and writer above (1.2-1.8x faster than MemoryPack on IL2CPP Master, 0 B). Elsewhere MemoryPack, the fastest library both ways on Mono, IL2CPP and CoreCLR (64-entity message on IL2CPP Master: write 8.5 µs, 0 B into an `IBufferWriter`; read into existing objects 17.5 µs; [library selection table](../knowledge/coding/data-libraries.md#memorypack)).

## JSON

- **JSON** (off hot paths; System.Text.Json 10.0.8 ships with 6000.7.1f1): the pick is STJ with `[JsonSerializable]` generated contexts, the `JsonTypeInfo<T>` overloads, a reused `Utf8JsonWriter` and cached `JsonSerializerOptions` (a new options object per call was slower and allocated more). It writes fastest (one small object: 1,039 ns and 96 B on IL2CPP Master) and on CoreCLR also reads fastest (3.1x). `JsonUtility.FromJsonOverwrite` reads faster on Mono and IL2CPP (1,770 against 1,895-2,125 ns, 112 against 905 B): use it only for flat Unity-serializable types read into an existing object.

## YAML

- VYaml 1.6.2: Against YamlDotNet it parsed 13-14x and wrote 31-39x faster on IL2CPP (CoreCLR 4.6-5x and 12-15x), and it passed Managed Stripping High without a `link.xml` (6000.7.1f1, i7-5930K).

## FlatSharp reads

- Modes, measured in Windows x64 players: for one pass over every field Lazy was fastest; Progressive beat Lazy on repeated reads of part of a message only on Mono (on IL2CPP Lazy stayed faster); Greedy paid off only from about the second full read of the same parsed message (a Lazy scalar read cost 66 ns on Mono and 7.6 ns on IL2CPP, a field Progressive or Greedy has cached 1.7-3.0 ns).

## Text through spans

```csharp
// InvariantCulture for protocol text: correctness, not speed. From UTF-8 bytes, Utf8Parser.TryParse was 1.9x (Mono) and
// 1.3x (IL2CPP) faster than int.TryParse(chars, NumberStyles.Integer, InvariantCulture) per 8-digit field (Windows x64 players)
// TryFormat into a Span<char>:
// int: 46 / 22 ns (Mono / IL2CPP, Windows x64 players) against 172 / 95 ns and 39 / 44 B for ToString(), with or
// without InvariantCulture; float measured with "G9" and InvariantCulture on Mono x64 only (0 B, 0.57 µs)
// string.Create: text with
// numbers is where it is fast: a log line with 4 ints took 171 / 52 ns (IL2CPP / CoreCLR, 6000.7.1f1 players), a cached
// StringBuilder 434 / 70. Joining strings on Mono x64 it was not faster than string.Join or a cached StringBuilder.
// Key of 5 parts of 10 chars: string.Create 328 ns, Join 241, cached builder 254; 100 parts: 4,672 against
// 3,420 and 3,439 (Unity 6.6 Mono x64 runtime outside a player, i7-5930K, one quiet run; four loaded reruns reordered the three).
```

- Cost per backend (Unity 6.6, x64): in a linked IL2CPP build span indexing timed equal to array indexing; on Mono a span index loop is about 1.5x an array loop, and slicing removes no check.

## Hashes

- In Windows x64 players (Mono and IL2CPP Master) one `Compute(void*, 4096)` took 0.33 µs; the same 4 KB in 16-256-byte `Append` chunks took 2.5-19x as long, per `int` 33-160x, and `Compute(byte[])` 1.6-1.8x the pointer form.
- **Managed code** (Mono x64 and IL2CPP x64 on Windows, timed outside a player): XXH64 over a pointer (the K4os.Hash.xxHash package, suggested before adding, or a hand C# 9 port) was the fastest stable choice on both backends. The auto-referenced `System.IO.Hashing` was 8-22x slower on Mono and 1.7-8x on IL2CPP for inputs of 64 bytes or more; Collections `xxHash3` called from managed code cost 20 ns (IL2CPP) and 57-82 ns (Mono) per call before hashing anything.

## Cryptographic hashes

- `AppendData(ReadOnlySpan<byte>)` allocated the input's size per call (48 / 64 B at 16 B, 69,632 B at 64 KB, Mono / IL2CPP, Windows x64 players), so feed one reused `byte[]` through `AppendData(buffer, 0, n)`.
- Every finalization allocates more than the digest: per 16-byte SHA-256 hash 390-496 B with `GetHashAndReset`, 204-257 B with `ComputeHash` and 140-176 B with `TryComputeHash` (Mono, IL2CPP Master and Release), whose pooled input copy is re-allocated after collections. The bytes do not follow the digest size: against SHA-256, SHA-1 allocated 0.35-0.62x, SHA-384 and SHA-512 1.3-1.7x, MD5 0.5-0.6x with `GetHashAndReset` and 0.9-1.0x with the other two.

## Pinning inside a loop

```csharp
// pin once outside the loop: a pin per iteration cost up to 2.1 ns more on Mono and 0.65 ns on IL2CPP (Windows x64 players).
```

## Read-only data written through a pointer

- After `Unsafe.AsRef(in V) = 7` on `static readonly int V = 42` (Windows x64 players), Mono returned 42 from a method compiled before the write and 7 from one first compiled after it, IL2CPP 7 from both, and a Burst job 42; an element of a `static readonly` array written at run time was seen by Mono and IL2CPP, not by Burst.
