# Lighting and shadow performance research

Brief: `Lighting & Shadow Performance.txt` (research input), Unity 6000.7.1f1 / URP 17.7.0. Generally applicable across game genres. One branch `knowledge/lighting-shadow-performance`, based on freshly fetched main `35c1d38`; commit/push allowed, no PR or merge.

## Completed coverage

Version 2.21.0 adds **26 topics** to the existing [lighting category](../../knowledge/lighting/INDEX.md), under unchanged size/context budgets. [Audit](audit.md) identifies reused material and precise changes to existing atlas/mixed-mode rules. Main includes particle knowledge; the pending shader/post-authoring branches were inspected separately and are not imported. Existing Surface Cache GI and probe measurements remain unchanged with their original hardware/backend qualifications.

| Brief domain | Integration |
| --- | --- |
| Lighting architecture | Four-path selection, CPU assignment, limits/overlap, attenuation/cookies/layers |
| Shadow maps | Atlas allocation, cascades/stability, precision/bias, caster proxies/LOD, caching boundaries |
| Advanced filtering | PCF, PCSS, moment methods, temporal/contact/screen shadows, custom architectures |
| Low-cost alternatives | Source/receiver/shadow/reflection cues and their approximation limits |
| Baking/lightmaps | Runtime memory/packing/residency and development-time working set/iteration |
| GI/probes | APV/scenarios/streaming, diffuse representations, custom GI and reflection scheduling |
| Many-light scenes | Bounded candidate/pool/shadow budgets, hysteresis, scene patterns and custom algorithms |
| 2D | Existing batch/counter rules plus geometry/attachment/material cost conditions |
| Diagnostics | Symptom-to-counter/pass/topic mapping and device-specific verification |

[Coverage](coverage.md) maps **224 explicit Phase 3–5/completion bullets**; mapping isn't native execution. [Source inventory](sources.md) catalogs all **82 brief URLs**, 26 additional entries (one duplicate reference) and 18 pinned repository files. [Findings](findings.md), [installed hashes](source-code.json) and [six scoped code studies](repositories.md) separate actual review from retrieval, access shells, failed extraction and uninspected material. No complete reading of every linked book/site/repository is claimed. External code/assets/caches/raw logs are excluded.

## Validation and limits

- `node scripts/validate-skills.cjs`: **547 topics, 1378 preserved lines, 10 existing dropped navigation lines, errors []**. Topic/category/top/skill budgets unchanged. The ten completion prompts, unrelated programming/color cases, narrow disclosure and session deduplication pass.
- `claude plugin validate . --strict`: passed; pre-existing missing-icon advisory remains.
- `node research/lighting-shadow-performance/validation/check-evidence.cjs`: **224 mappings, 8 captures, 22 checksummed files**, original HLSL block and arithmetic checks pass.
- Native preparation and four-path Windows CoreCLR Development player build passed. Explicit D3D12 off-screen main/point/spot image differences, eight inspected captures and eight original scalar GPU results passed. [Evidence, fixture, procedures and rejection reason](benchmarks.md) retain the exact scope.
- **New Player performance results remain unmeasured**: hidden batch/windowed runs returned zero GPU/render time and no captures, so no frame-time ratios/rankings are accepted. The 37-case/two-repeat matrix and screen-shadow/reflection/2D/proxy procedures are supplied for an actively rendering target.

No universal best path, fixed safe light count, exact six-times point-shadow frame cost, mobile/XR/thermal/bandwidth acceptance, measured residency from byte arithmetic, production PCSS/moment/cache/ReSTIR/GI implementation, or new speedup inferred from third-party demos is asserted. Player image acceptance, other devices/APIs, baking/APV transitions and complete production temporal/custom-renderer integration remain open validation work. These limits don't replace the repository's existing measured findings.

All changes stay on `knowledge/lighting-shadow-performance`; no PR or merge is part of this task. Git records publication state.
