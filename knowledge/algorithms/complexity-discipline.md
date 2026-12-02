# Algorithmic efficiency and space discipline

Principle: **measure before you optimize, but don't take on debt in your choices** — picking the right data structure and complexity the first time is free; fixing a wrong one later costs ten times as much. On cold paths, write whatever is clearest. Every clause in this topic and the other algorithms topics targets hot paths (frame loop, combat resolution, network send/receive, high-QPS endpoints, bulk data processing).

## §1 Complexity discipline

1. **[HARD RULE] Compute complexity × frequency together**: an O(N) call inside a per-frame path is O(N×60)/second. What a review looks at is the triple product "per-call complexity × call frequency × upper bound of N." If any of the three is unclear, ask before merging.
2. **[HARD RULE] No hidden O(N) inside loops**: `list.Contains` / `Remove(item)`, string `Find`, `table.remove(t,1)` (Lua head removal), `vector::erase` in the middle — inside a loop these are O(N²). Fixes: switch to a hash/set, mark in bulk then compact once, or swap-remove (when order doesn't matter).
3. **[HARD RULE] No recomputing invariants on hot paths**: hoist calls whose result doesn't change (`GetComponent`, config table lookups, `strlen`-style length queries) out of the loop; for values invariant across frames, use a cache plus a dirty flag ([architecture-level patterns](../design/patterns-architecture.md), dirty flag).
4. **[DEFAULT] Sorting on a hot path with growable N must be justified**: full per-frame sorting is rejected; switch to incremental maintenance (insertion sort is O(N) on nearly-sorted data; bucket/radix by key distribution; or maintain only a top-K heap).
5. **[DEFAULT] Design early-outs and pruning explicitly**: break as soon as you find it; spatial queries do a coarse pass first (grid / bounding box / squared distance) then the precise computation; compare distances squared — no `sqrt` on hot paths.
6. **[DEFAULT] Think in amortized terms**: a one-time large cost can be amortized (pre-sort to enable binary search, pre-build an index to enable O(1) lookup); write the amortized cost into a comment (when it's rebuilt, who triggers it).
