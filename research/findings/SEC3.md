# SEC3: Data from outside: serializers, readers, numbers, memory

- URL: per finding
- Retrieved: 2026-12-25; version/revision: per finding
- License: MIT (MemoryPack, MessagePack for C#); described in own words
- Status: done (IL2CPP players and image decoding: not run)

## Findings

### SEC3-F01: MemoryPack's own README limits it to trusted data since 1.22.0
- Claim: the notice (2026-11-11) says the format is for data that is produced and read by code you control over channels you trust, and no longer recommends it for public network endpoints or user-supplied files; it names MessagePack for C# v4 for those. Advisory GHSA-4pfq-6gc2-qch5 (high, 2026-12-23): negative sizes lead to reads outside the buffer in every version before 1.22.0.
- Applies to: messages that a server or host reads from clients, clients that read from a player's host, files that players share. Not affected: config built with the game, caches, a server's own files.
- Evidence: E1 (README at 239ffa0, tag 1.22.0; advisory list of the repository)
- Overlaps: `coding/bytes-files.md`, `coding/save-formats.md` and `zero-gc/library-selection.md` recommend it for rare messages and saves

### SEC3-F02: MessagePack for C# v4 treats data as untrusted by default
- Claim: defaults in 4.1.2 (2026-12-22): nesting up to 500, 64 MB per buffered message, 64 MB decompressed, length headers above the remaining data rejected, collections hashed so that chosen keys cannot collide. Not covered: dictionary keys of own types and tuples, types named in the data (`Typeless`; only with `AllowedTypes`), trailing bytes (`RejectTrailingData`). The README asks for an own message size limit on top.
- Conditions: older lines (2.x, 3.x) default to trusted data and need `MessagePackSecurity.UntrustedData`; eleven advisories in 2026 were fixed in 2.5.315 and 3.1.13 or earlier patch releases.
- Unity: supported (README "Unity support"); compression through native libraries only on their platforms.
- Evidence: E1 (README at 687aad2, lines 653-690; advisory list)

### SEC3-F03: A comparison lets NaN through; only the form "not inside" rejects it
- Claim: `value > max` and `value < min` are both false for NaN, so `if (dist > range) return;` accepts it; `if (!(dist <= range)) return;` rejects it. `Math.Min(NaN, 5)` is NaN. `float.IsFinite` is available in .NET Standard 2.1.
- Conditions: inside Burst with `FloatMode.Fast`, `math.isfinite` and `math.isinf` are folded to a constant (existing finding, `coding/burst-compiler.md`); there test the exponent bits: `(math.asuint(x) & 0x7F800000) != 0x7F800000`.
- Evidence: E4 for Unity's Mono class library of 6000.7.1f1 and .NET 11 (own console run, 2026-12-25); the language rule holds everywhere

### SEC3-F04: A cast from NaN or a huge float to `int` gives different numbers per backend
- Claim: `(int)NaN` is -2147483648 on Mono x64 and 0 on CoreCLR; `(int)1e20f` is -2147483648 and 2147483647.
- Use: check the float before the cast; an index check after it still protects the array, but the two sides of a game disagree.
- Evidence: E4 (same run). IL2CPP: not run

### SEC3-F05: Products of counts from outside overflow before the check
- Claim: `100000 * 50000` in `int` is 705032704 without an error; `checked` throws. A length test on the product passes then. Unity compiles unchecked by default (A03).
- Use: compare the count with the remaining bytes divided by the element size, not the product with the remaining bytes.
- Evidence: E4 (same run)

### SEC3-F06: 200 MB of zeros packs into 37,726 bytes (Brotli) or 203,842 bytes (Deflate on Mono)
- Claim: a size limit on the packed bytes says nothing about the unpacked size; limit the bytes written while unpacking and stop above the limit.
- Evidence: E4 (same run, `CompressionLevel.Fastest`; .NET's Deflate: 2,026,530 bytes)

### SEC3-F07: `Path.Combine` drops the first part when the second is rooted
- Claim: `Path.Combine(mods, "C:\\other\\x.txt")` returns the second path, `/x.txt` too; `..` stays until `GetFullPath`. Device names and trailing dots are treated differently: `GetFullPath("...\\CON")` is a normal path on Mono and `\\\\.\\CON` on CoreCLR, `a.txt. . ` keeps its dots only on Mono; `b.txt:hidden` writes a hidden stream on CoreCLR and fails on Mono.
- Use: names from outside are matched against an allow-list of characters, or replaced by an own name; where folders are allowed, compare `GetFullPath` with the root plus separator.
- Evidence: E4 (same run, Windows)

### SEC3-F08: `ZipFile.ExtractToDirectory` refuses entries outside the target, but knows no size limit
- Claim: entries with `../` throw `IOException` on Mono and CoreCLR; an entry with a drive letter throws on Mono and lands inside the target on CoreCLR. Code that joins `entry.FullName` itself has no such check. Nothing limits number or unpacked size of the entries.
- Evidence: E4 (same run)

### SEC3-F09: A loaded `ScriptableObject` runs `OnEnable` at once; a `UnityEvent` carries target, method and values set by its author
- Claim: `OnEnable` of a `ScriptableObject` is called whenever an instance is loaded into memory, runtime loading of the asset included, so a check after loading comes too late for it. Static calls of a `UnityEvent` are configured completely when the content is made, with target and parameter values.
- Use: own derivation for bundles from strangers; loading a hostile bundle was not tried.
- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ScriptableObject.OnEnable.html, https://docs.unity3d.com/6000.7/Documentation/Manual/unity-events.html. Evidence: E1
