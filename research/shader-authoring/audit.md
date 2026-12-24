# Shader authoring audit

Baseline: fresh `origin/main` **60ebb85**, plugin **2.17.13**, target Unity **6000.7.1f1**. Clean checkout; validator passed with **433 topics, 1378 preserved lines, 10 dropped navigation lines, no errors**. Existing particle work remains on its separate published branch; it is not silently included in this branch.

## Existing coverage and boundaries

| Area | Reuse and gap |
| --- | --- |
| Seven `authoring/shaders-*` topics | Overview routes for Graph/HLSL, outlines/toon/rim/dissolve/wind, water/refraction/flow/noise, raymarching, decals/materials and renderer features. Keep these links working; detailed construction and compositional recipes are missing |
| `knowledge/shaders/` | Existing correctness, numerics, render state, sampling, compute, architecture, optimization ladder and verification. Cross-reference these; add no competing performance rules |
| Lighting, 2D, UI, VFX, platform topics | Reuse engine integration and target constraints; add shader-specific texture/coordinate/pass/node contracts and visual troubleshooting |
| Indexes/hooks/skills | Shared progressive-disclosure routing already exists. Top index 2693 B / 3072; authoring index 2557 / 2560; shader performance index 2556 / 2560. Reuse routing machinery, shorten navigation where needed; preserve budgets and content records |
| Official Shader Graph 17.7 samples | All eleven requested directories are installed, including UGUI, UITK, CustomLighting, ParticleShaders, Terrain, Common and property drawers. Inspect scoped assets and dependencies instead of inventing a graph serialization API |

## Active branch review (read only)

- `shader-gpu-knowledge` at `f926306`: optimization research and PRB2 probes; its main knowledge is already squash-merged through #103. Preserve the authoritative performance topics and pending measurements.
- `kn67-followup` at `f799a25`: measured engine/platform follow-ups; do not reproduce those rules.
- `claude/postfx-knowledge-92874d` at `90866e5`: active post-processing algorithms, resource/pass engineering and profiling, version 2.17.14. Leave its proposed category and renderer-feature rewrites alone. New creation recipes can describe appearance/composition and link existing public integration topics without copying the branch's implementation.
- Particle branch has reserved version 2.18.0. Proposed shader-authoring version: **2.19.0**, subject to a final remote refresh.

Final refresh: origin/main stayed at 60ebb85; postfx advanced to 2f1fca0 with manifest 2.17.14. Shader-authoring uses 2.19.0. Neither branch's unmerged implementation was copied or merged here.

## Integration plan

Use three flat selective categories: shader authoring foundations/integration, composable shader techniques, and consolidated shader families. Group related metals, gems, sprite effects and card variants; do not create one file per color/material name. Each recipe states its appearance, target/pipeline/stage/assets/space/pass contract, parameter assumptions, reconstructible Graph flow and HLSL expression or shared template, animation, troubleshooting and verification. Shared conventions carry repeated fields; explicit exceptions stay in the family.

Primary emphasis: material construction, mathematical building blocks, cards, sprites, UI and practical artistic controls. Performance is linked context only. A compact original Unity render/import suite will test representative mechanisms; it will not claim that every family is a production preset or that desktop results establish mobile/XR compatibility.
