# Zero-GC engineering plan, inventory or remediation

Every step is mandatory once this workflow applies. Narrow code fixes still require applicable evidence and guardrails.

1. Read the [commitment tiers](../zero-gc/commitment-tiers.md) and the rollout below before choosing a scope. Declare L1, L2 or L3 and its acceptance boundary.
2. For an allocation inventory or remediation, read the [allocation inventory](allocation-inventory.md) and the [execution strategy](zero-gc-execution.md). Follow the committed call chain and classify every allocation site.
3. Read only the [zero-gc](../zero-gc/INDEX.md) and [gc-allocation](../gc-allocation/INDEX.md) topics needed for the current patterns, library choices or regression guards.
4. Before reporting findings, read [finding validation](finding-validation.md) (shared with unity-performance) and the [output requirements](zero-gc-reporting.md).
5. Before delivering an engineering plan, read and execute the [independent adversarial review](zero-gc-independent-review.md). Preserve its required independent reviewer and the explicit rough-lead-list exception. Guardrails and acceptance measurements remain part of delivery.

A rough lead list follows the inventory and validation requirements; the independent review defines its limited exception.

## 2. The five-step rollout

This is a fallback skeleton, not a process straitjacket. If you judge that a better path exists (upgrade libraries before stopping the bleeding, drive vertically through one subsystem at a time, or a route you designed yourself), you may reorder, merge, add, or drop steps — just state why. Only two things are non-negotiable: the acceptance definition for the declared tier must be met, and the guardrails must land.

1. **Measure the baseline.** With the Profiler (on-device Development Build), sort by GC Alloc to capture the top 20 allocation sites and the per-frame allocation curve, then define the hot-path list — which systems commit to L2, which to L3.
2. **Stop the bleeding at the top.** The top 20 is usually saturated by five categories: strings, LINQ, closures, Instantiate, and missing NonAlloc overloads. Zero them out one by one, prioritizing functions that are both time-expensive and allocation-heavy. This step alone often removes most of the allocation volume.
3. **Structural replacement.** Point fixes rebound. Promote high-frequency allocation shapes into architectural patterns (a unified pool-family entry point, a tiered buffer strategy, allocation-free events and messages, a string system, frame data structures). Which patterns you use is your call; for the accumulated standard implementations see [zero-GC architecture](../zero-gc/INDEX.md) — use them directly or propose something better.
4. **Library upgrades.** Swap heavy-allocating subsystems wholesale for allocation-free implementations. For validated choices (UniTask and Awaitable, ZString, ZLinq, MemoryPack, LitMotion) see [library selection table](../zero-gc/library-selection.md). If you know a better or newer library, propose it proactively; just give the selection rationale (magnitude of the problem solved, AOT and IL2CPP compatibility, maintenance status).
5. **Solidify the guardrails.** A Roslyn Analyzer with per-directory severity tiers + CI allocation assertions + a PR review checklist; see [analyzer severity](../zero-gc/analyzer-severity.md), [CI allocation assertions](../zero-gc/ci-allocation-assertions.md) and [PR checklist](../zero-gc/pr-checklist.md). **Without step 5, the zero-GC plan is not complete.**

When the target project won't run (read-only repo, no runtime, no Profiler), step 1 is not a gate — switch criteria and keep going, and don't report less because of it. Rank allocation sites using a statically verifiable triple: frequency (follow the call chain to confirm whether it's per frame, per refresh, per tap, or one-time init — dirty-flag coalescing is not per frame), multiplier (is it inside a loop, multiplied by N — and get evidence bounding N), and per-occurrence allocation shape (how many `object[]`, how many boxes, how many new strings, how many new collections). With the triple in hand the item goes on the list as usual, marked "pending on-device Profiler confirmation." Lacking baseline data is not grounds for omitting anything; the acceptance trio in [reporting](zero-gc-reporting.md) simply moves to post-implementation measurement instead of being a precondition for producing the list.
