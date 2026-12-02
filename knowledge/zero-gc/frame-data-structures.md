## §6 Frame data structures (the skeleton for L3)

- **Double buffer**: read last frame's results while writing this frame's, then swap references — zero copy, zero allocation. This eliminates the temporary collections spawned by "modifying while iterating."
- **SoA struct arrays + generation IDs**: replace object references to entities with `(index, generation)` — this avoids lifetime entanglement (a dangling reference becomes an invalid ID) and keeps data contiguous so it can go into Job/Burst (the same source as the L2 layout gains in the [optimization ladder](../compiler-runtime/optimization-ladder.md)).
- **NativeArray/NativeList reuse**: data at the Job boundary is allocated once as Persistent and reused after Clear; TempJob is strictly disposed within 4 frames.
- **Async**: an async method allocates its state-machine box only when it genuinely suspends (awaiting an incomplete task) — a synchronously completing path with `ValueTask`/UniTask allocates nothing. The rule: hot-path async must complete synchronously most of the time; otherwise switch to polling or callbacks.
