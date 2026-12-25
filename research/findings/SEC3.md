# SEC3: Data from outside: serializers, readers, numbers, memory

- URL: per finding
- Retrieved: 2026-12-25; version/revision: per finding
- License: MIT (MemoryPack, MessagePack for C#); described in own words
- Status: partial (OWASP input, deserialization; .NET; decompression follow below)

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
