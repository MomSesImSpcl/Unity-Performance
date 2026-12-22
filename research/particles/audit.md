# Existing coverage audit

Baseline: main `83f18860cca33ac17e12a333f2eed846c2fd8fea`, plugin 2.17.9, Unity 6000.7 target. Clean checkout; `node scripts/validate-skills.cjs` returned 399 topics, 1380 preserved lines, 10 dropped navigation lines, no errors.

| Existing area inspected | Reuse / missing creation knowledge |
| --- | --- |
| authoring/vfx-authoring, vfx-gameplay-urp, vfx-graph-techniques | Good creation overview, event APIs, graph strips/sampling; little module interaction detail or effect-family configuration |
| vfx/* | Authoritative CPU/GPU cost, bounds, capacity, jobs, data assets, Custom HLSL, line/trail cost; retain instead of duplicating performance policy |
| authoring/shaders-water-refraction and shader topics | Reuse pipeline integration; add particle color/stream/blend contracts and original procedural masks |
| rendering-engine/GPU, shader build and URP topics | Reuse profiling, overdraw and shader inclusion; particle recipes link these rather than create competing rules |
| lighting/*, 2d/*, platforms/* | Existing light/platform/2D policy; new recipes need explicit 2D and target-device material decisions |
| gc-allocation/pooling, jobs-burst-dots, measurement | Existing pooling/jobs/measurement policy; new authoring lifecycle explains tails, reset and child completion |
| knowledge/INDEX, authoring/INDEX, skills/unity-authoring | Two-level discovery; authoring index is nearly full (2557 B), so do not dump recipes there |
| hooks/authoring-areas, prompt-route, asset-route | Shared per-area routing and once-per-session announcement; extend the table, preserve hook implementation |
| scripts/validate-skills, evals/content-preservation, CI | Preserve budgets, line hashes, links, manifests, routing, helper build and tests |

Architecture: 24 authoring topics (including all module groups), 10 composable techniques, 25 recipe-family topics plus one shared recipe convention topic. Three flat categories keep all indexes below 2560 B and all topics below 3584 B. Existing indexes/entry points gain short links; unrelated tasks receive no new particle context.

Creation examples are guidance/suggestions. Existing performance hard rules remain binding. No third-party assets are distributed. No helper-index server, framework, new dependency or automatic full-library loading is introduced. One authoritative performance location remains intact; recipe variants cross-reference shared curves, materials, pooling and techniques.

Corrected contradiction: `vfx/particle-system-jobs-vfx-settings.md` called color/depth graph buffers HDRP-only while `authoring/vfx-gameplay-urp.md` implied automatic URP access. The pinned 17.7 `Operator-MainCamera.md` says buffers need SRP `VFXManager.SetCameraBuffer` integration and officially documents HDRP support. Both existing topics now state that precise condition. URP execution still needs verification; exposed/custom camera data must not be conflated with automatic Main Camera buffers.
