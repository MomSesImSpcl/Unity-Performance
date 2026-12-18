# Zero-GC architecture

Commitment tiers L1–L3, pool family, buffers, events, string system, libraries, guardrails. Open only the topics that match the task.

- [Commitment tiers L1/L2/L3](commitment-tiers.md): what each tier promises and how it is accepted
- [The pool family](pool-family.md): one entry point, leak protection
- [Three-tier buffer strategy](three-tier-buffers.md): stackalloc, pools, resident pre-allocation
- [Allocation-free events and callbacks](allocation-free-events.md): event bus, interface callbacks, no closures
- [The string system](string-system.md): often a large GC source, cached and pooled text
- [Serialization and network packets](serialization-packets.md): all-Span pipeline
- [Serialization libraries](serialization-packets-libraries.md): FlatSharp modes and `UnityNativeArray` vectors, protobuf-net on IL2CPP
- [Frame data structures](frame-data-structures.md): double buffers, generation IDs, NativeArray reuse, async boxes
- [Mopping up remaining spikes](mopping-up-spikes.md): third-party SDK allocation, deliberate GC windows, soak acceptance
- [Library adoption discipline](library-adoption.md): rules before adding a zero-alloc library
- [Library selection table](library-selection.md): UniTask, ZString, ZLinq, MemoryPack, LitMotion and others
- [Core-pick costs and limits](library-selection-costs.md): when the "0 B" of UniTask, Awaitable, ZString, ZLinq, MemoryPack, R3 and ArrayPool holds in Unity 6.6
- [Library licenses and lowest Unity versions](library-selection-adoption.md): per selection-table library, read 2026-12-18
- [More Cysharp replacements](library-selection-more.md): MessagePipe, ZLogger, MasterMemory, Ulid, compression, SoA
- [More Cysharp replacements: costs and limits](library-selection-more-costs.md): MasterMemory 4.0.0 install, IL2CPP setup and lookup cost
- [Library combinations and versions](library-combinations.md): per project profile; maintenance status
- [Guardrail: tiered Roslyn Analyzer severity](analyzer-severity.md): authoring-time checks per directory
- [Guardrail: CI allocation assertions](ci-allocation-assertions.md): commit-time regression tests that prove the path ran
- [Guardrail: PR checklist](pr-checklist.md): review-time questions for hot-path changes
- [Guardrail: production water-level monitoring](runtime-water-level.md): runtime backstop
