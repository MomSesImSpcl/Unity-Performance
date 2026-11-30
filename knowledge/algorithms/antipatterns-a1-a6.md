# Baseline anti-pattern checklist (review safety net — a floor, not a ceiling)

This checklist is a **fallback comparison table** for reviews: it guarantees you don't miss these deterministic problems, and you can cite its numbers directly in your output (e.g. #8, A3). It does **not** restrict you from producing findings and better solutions beyond the list — especially at the algorithmic layer, where your algorithmic repertoire far exceeds group A's table. Whenever you meet heavy computation, you must model it yourself (see [review-method.md](../workflows/perf-review-method.md)).

## Group A: algorithmic and redundant-computation anti-patterns (largest order-of-magnitude payoff — look here first)

| # | Anti-pattern | Problem | Fix |
|---|--------|------|------|
| A1 | Nested-loop pairing/lookup (iterating all of b for each a) | O(n²) — collapses as soon as the scale grows | Build a Dictionary/HashSet index on one side, dropping to O(n); pre-allocate and reuse the index container — don't introduce per-frame allocation for the sake of an algorithm |
| A2 | `List.Contains` / `Find` / `IndexOf` as a membership test on a hot path | An O(n) linear scan × the number of calls | Switch to HashSet/Dictionary above n ≈ 16; or maintain sorted order and binary-search |
| A3 | Recomputing an invariant result every frame (paths, stat totals, strings, layout) | Burning CPU for nothing | **Cache + dirty flag**: if the inputs haven't changed, use last time's result. Invalidate on events; don't poll and compare |
| A4 | Calling the same expensive function repeatedly within one frame (repeated GetComponent, repeated sorting, repeated distance computation) | In-frame redundancy | Cache within the frame (a local variable or a frame-number stamp); pass the result down the call chain instead of each site computing its own |
| A5 | A small change triggering full processing (one item changes, the whole inventory refreshes) | Solving an incremental problem in full | Incremental update: process only what changed (a dirty list, or events carrying the change set) |
| A6 | Sorting everything every frame, or a full sort just to get the max or top K | Sorting abuse | Top-1 is a linear scan; top-K uses a heap; nearly-sorted data is maintained by insertion |
