# Repository audit and integration boundaries

Fresh main base: `35c1d38` (2.18.1). Prior shader-authoring and post-processing-authoring branch trees were inspected read-only; they have older bases and overlap with main's shader/post/GPU coverage. No pending branch is imported. The particle creation expansion is already on main. Baseline: 521 topics, 1378 preserved lines, 10 dropped navigation lines, validator errors [].

| Existing area | Keep/reuse | Expansion |
| --- | --- | --- |
| lighting: camera/light/shadow basics | Camera cost, cull distances, source conditions | Path/assignment/overlap, bounds/cookies and many-light scheduling |
| urp-shadows | Settings overview | Correct atlas shrink-only/equal-grid generalization and Forward-only mode qualification; specialized atlas/cascade/caster/bias/filter/cache topics |
| lighting-lightmaps / GI formats | Mixed modes, encoding/platform table | Memory/packing/residency and bake working-set/iteration topics; qualify unconditional mixed-cost ranking |
| light-probe-updates | Existing measured topology/runtime numbers | APV pooling/streaming/scenario/sampling cost and dynamic-lighting ownership |
| Surface Cache GI / tuning | Existing requirements and original measured GPU/memory/toggle findings, unchanged | Context in probe/GI decision guidance and source correction notes |
| shadow/reflection/Built-In basics | Existing slicing/Built-In statements | Capture completion/residency/IBL and scheduling detail |
| rendering-engine/shaders/post-processing | GPU architecture, Render Graph, AO/SSR, temporal and shader implementation rules | Link to existing algorithms; lighting-specific producer/receiver/list/atlas decisions only |
| 2d/2d-lights-profiling | Set-equivalence batching, counters and source links | Geometry rebuilds, attachments, custom-material and approximation trade-offs |
| authoring lighting setup/probes/bakers | How-to setup | Navigation to performance decisions; no second setup library |

New runtime knowledge lives inside the existing lighting category, under the same topic/index byte budgets. It covers nine required domains and ten completion examples. Routing selects small topics, avoids loading the whole category and unrelated advanced research, and retains per-session deduplication.

Evidence boundaries: source/document findings and pinned read-only implementation studies are distinct from native images/scalars, Player compilation and absent benchmark results. Generic algorithm scaling and byte arithmetic remain estimates. No verified old measurement is replaced, no model/library adopted, no external code/art/cache imported, no PR/merge.
