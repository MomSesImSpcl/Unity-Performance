## Algorithms first (largest payoff)

- Think in complexity × call frequency × max N. An O(N) call per frame is O(60N) per second. [HARD RULE]
- No hidden O(N) inside loops: `List.Contains`/`Remove(item)`/`IndexOf` → HashSet/Dictionary, mark-then-compact, or swap-remove. [HARD RULE]
- Hoist invariants out of loops (`GetComponent`, config lookups); across frames use a cache plus a dirty flag. [HARD RULE]
- Precompute what you can, update incrementally instead of in full, react to events instead of polling.
- No full per-frame sort of a growable list; maintain order incrementally or keep a top-K heap. Early-out on success; coarse spatial pass first; compare `sqrMagnitude`, never `sqrt`/`magnitude`, on hot paths.
