# Zero-GC architecture

Commitment tiers L1–L3, pool family, buffers, events, string system, libraries, guardrails. Open only the topics that match the task.

- [Commitment tiers L1/L2/L3](commitment-tiers.md): what each tier promises, how it is accepted
- [The pool family](pool-family.md): one entry point, leak protection
- [Three-tier buffer strategy](three-tier-buffers.md): stackalloc, pools, resident buffers
- [Allocation-free events and callbacks](allocation-free-events.md): event bus, interface callbacks, no closures
- [Event costs](event-costs.md): measured pick (cached Action, interface list, R3), UnityEvent, deferred calls, command routers
- [The string system](string-system.md): cached and pooled text, a large GC source
- [Serialization and network packets](serialization-packets.md): all-Span pipeline
- [Serialization libraries](serialization-packets-libraries.md): JSON (System.Text.Json), YAML (VYaml), FlatSharp modes, `UnityNativeArray` vectors, protobuf-net on IL2CPP
- [Frame data structures](frame-data-structures.md): double buffers, generation IDs, NativeArray reuse, async boxes
- [Mopping up remaining spikes](mopping-up-spikes.md): third-party SDKs, deliberate GC windows, soak acceptance
- [Library adoption discipline](library-adoption.md): rules before adopting a zero-alloc library
- [Library selection table](library-selection.md): one measured pick per job: UniTask, TMP SetText, LinqGen, MemoryPack, R3 and others
- [Tweens](library-selection-tweens.md): PrimeTween (pool capacity, callbacks), hand easing loop for hot paths, measured costs
- [DI](library-selection-di.md): VContainer with its source generator: resolve cost, stripping, version floor, CoreCLR
- [Core-pick costs](library-selection-costs.md): when UniTask, ZString, LinqGen, MemoryPack, R3, ArrayPool are 0 B
- [Library licenses and lowest Unity versions](library-selection-adoption.md): per selection-table library (2026-12-18)
- [More Cysharp replacements](library-selection-more.md): ZLogger, MasterMemory, Ulid, compression, SoA
- [More Cysharp costs: messaging, data](library-selection-more-costs.md): MasterMemory, ObservableCollections and its R3 bridge, Ulid, UnitGenerator
- [Logging, CSV, file reads, memory](library-selection-more-io-costs.md): ZLogger, CsvHelper, Unio, Utf8StreamReader, NativeMemoryArray, SoA generator, compression
- [Library combinations and versions](library-combinations.md): per project profile; maintenance status
- [Guardrail: tiered Roslyn Analyzer severity](analyzer-severity.md): authoring-time checks per directory
- [Guardrail: CI allocation assertions](ci-allocation-assertions.md): commit-time regression tests, warm-up, thresholds
- [CI check validity](ci-allocation-validity.md): path ran, canary, invalid recorders, IL2CPP Development target
- [Guardrail: PR checklist](pr-checklist.md): review-time questions for hot-path changes
- [Guardrail: production water-level monitoring](runtime-water-level.md): runtime backstop
