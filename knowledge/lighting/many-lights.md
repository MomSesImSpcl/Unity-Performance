# Budget and schedule many lights

Apply to hundreds of authored lights when few need full realtime treatment. Unity 6.7 / URP first. [Assignment](light-assignment.md) owns renderer limits.

Keep authored emitters separate from a bounded active Light pool. Query spatial cells/rooms near relevant views, then score conservative receiver coverage, gameplay importance, luminance, range and movement. Reserve slots for headlights/player threats. Select the best K candidates with a bounded heap rather than sorting the entire world every frame; expected work is O(C log K), C = candidates, K = active budget. Use cached arrays/IDs, no per-frame Instantiate, LINQ or temporary lists. A scan can be simpler for small C; profile selection overhead.

Use separate budgets for lit emitters, shadow-casting lights, shadow faces/texels, and updates. Point shadows require six faces; a count-only budget treats points and spots incorrectly. Quality tiers can reduce shadow resolution/distance/filtering before disabling all light. Preserve emissive sources when direct lights are simplified.

Stability is part of the algorithm: separate enter/exit distances, a minimum dwell time, and an incumbent bonus prevent thrashing near thresholds. Retain ownership until fade-out completes; blend intensities over elapsed time, not frame count. A hard pool ceiling requires reserved transition capacity or coordinated crossfades. A light at intensity zero is not proof that its renderer work stops; disable it or its shadows when the transition is complete and verify passes.

Do not periodically toggle an ordinary URP shadow light expecting its previous map to remain sampleable: [shadow caching](shadow-caching.md) needs persistent storage and invalidation. Stagger *selection* or reflection updates where valid, not required realtime shadow maps. Dynamic quality tiers need hysteresis and sustained overload detection rather than reacting to one spike.

Verify a recorded traversal, threshold oscillation, camera cuts, rapid emitter spawns and multiplayer arrivals. Log active count/face/texel budgets, transitions, CPU selection time, GPU lighting and p95/p99 frame times. Inspect flicker and missing gameplay cues as well as mean cost. No fixed active-light count is a hardware-independent safe limit.

Sources: [Unity optimization](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/lighting/shadows-in-urp/shadows-optimization), [scene cases](many-light-scenes.md), [benchmark limits](../../research/lighting-shadow-performance/benchmarks.md).
