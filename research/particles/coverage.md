# Particle authoring coverage and validation

Target: Unity 6.7 / VFX Graph 17.7. Status: authoring expansion structurally validated, basic Editor probe passed and three blockouts visually inspected; full recipe/platform verification remains open. The entire recursive research catalog is not exhausted.

## Deliverable map

| Brief area | Authoritative additions |
| --- | --- |
| All Shuriken modules and Force Fields | particle-authoring/modules-* (10 grouped topics); every group links its specific references |
| Artistic design, timing, style adaptation | composition, art-styles, curves-gradients |
| Textures, shaders, meshes, flipbooks | textures, materials, meshes, modules-flipbooks; procedural-masks and erosion-distortion |
| Runtime/Editor creation, prefab, Undo | runtime-generation, editor-generation; public APIs, ownership and replay |
| GPU authoring and alternatives | implementation, vfx-graph; existing graph/data/strip topics reused |
| Reusable techniques | 10 topics in particle-techniques |
| Effect families A–K | 25 recipe-family topics, grouped variations, not a file per minor effect |
| Troubleshooting | appearance and runtime symptom tables, plus recipe-specific repairs |
| Performance and tiers | quality, authoritative cross-links, pooling/lifecycle |
| Retrieval | three small indexes, explicit IDs/family/keywords, existing knowledge-index-compatible Markdown headings, selective natural-language routes |

## Validation status

- Baseline repository validator: passed before changes.
- Initial sandbox invocation failed licensing (log exit 198). **Resolved by running Unity under the normal Windows account outside the sandbox**, using the existing license. No activation/credential/ACL changes were needed.
- Unity **6000.7.1f1 Editor probe passed, exit 0**: exact documented setup, 12-particle emission, seeded replay, manual particle drain, prefab save, module API setup and three offscreen renders. [Probe details and inspected images](editor-probe.md). This is Editor simulation, not a full gameplay/Player suite.
- **Three simplified blockouts visually inspected** (campfire, explosion, healing motes); **zero complete recipes visually validated**. Disc textures demonstrate basic layering/motion, not finished realistic/stylized art. Runtime pool completion and trails remain untested.
- API compilation: **passed** with C# 9 against **6000.7.1f1** assemblies and also **6000.6.11f1** references as a compatibility comparison. Those compile-only checks did not execute engine calls; the separate 6.7 Editor probe did. [Machine-readable check record](api-checks.json).
- Repository validator: **459 topics, 1380 preserved lines, 10 dropped navigation lines, no errors**. Existing budgets and preservation records unchanged.
- Helper CI checks: `npm ci --ignore-scripts`, `npm run build`, unchanged `dist/` check, and **7/7 Node tests passed**. esbuild needed execution outside the sandbox because an ancestor directory was inaccessible; no repository workaround or dependency change was added.
- Retrieval: 24 positive creation prompts (covering every recipe family), 5 unrelated programming prompts, once-per-session announcement, asset routing and required recipe identity/conventions/source fields pass through the existing validator. This checks discoverability/structure, not artistic quality or semantic search recall.
- `git diff --check`: passed. Existing knowledge-index/skill architecture retained; Markdown IDs, family/keywords, headings and links require no custom retrieval server/schema.

## Counts and provenance

- 60 new topic files: 24 authoring, 10 techniques, 25 effect-family recipes + 1 convention topic; three category indexes.
- Existing knowledge navigation improved in four indexes/entry points; two existing technical topics corrected for 17.7 camera-buffer integration. `unity-authoring`, hooks, README, migration notes and three version manifests updated (2.18.0).
- 212 inventory URL entries: 85 relevant sections inspected, 10 fetched-only, 2 partial, 1 tree-only, 3 failed obsolete/guessed paths, 111 catalog entries not inspected. 86 additional/version-specific locators discovered beyond the brief; 75 of those inspected. Counts include version comparisons and source files, not unique complete projects.
- Three sample/source projects partially inspected: ParticleFeatures (prefab/material/texture GUID chain), BonFire VFX graph (labels/version/license), ParticleEffectForUGUI (Canvas bridge implementation). BasicFire tree only. Details and pinned revisions: [sources](sources.md).
- Unity verification: setup/burst/replay/manual-drain/prefab/module API checks passed; three blockouts rendered and inspected. Complete recipe visual acceptance: **0**. Appearance settings remain suggestions pending full visual review.

## Representative creation review

Each row has an implementation/layer/asset/configuration route. Shared conventions supply curves, material, scale, lifecycle, quality and failure handling. These are document reviews, not effect playback tests.

| Creation request | Relevant route and remaining execution need |
| --- | --- |
| Realistic campfire + smoke/embers | campfire + puffs; needs suitable painted/baked art and lighting review |
| Stylized rain + ground splashes | rain + collision/secondary emission; test roofs, ground normal and masks |
| Healing around moving host | healing + Main/lifecycle; verify attached/detached spaces and reset |
| Electricity between moving targets | lightning + ribbon; validate endpoint degeneracy, liveness and cadence |
| Inward spiral portal | portal + orbit; verify axis, capture radius and surface readability |
| Reusable explosion/debris/smoke | explosion + composition/lifecycle; test delayed tails and pool completion |
| Pixel landing dust | pixel-2d + ground-contact; test PPU, camera snapping and 2D renderer material |
| Mobile waterfall | waterfall + flow/quality; profile mesh coverage and optional depth features |
| Magical card reveal | card-reveal + erosion/UI; check rounded mask, Canvas mode and text visibility |
| Reward chest opening | rewards + composition; test one-shot event/cancellation and animation sync |
| Coins to UI counter | ui-collection; test coordinate conversion, Canvas/layout change and exactly-once visual release |
| Speed/throttle exhaust | smoke-exhaust + motion; test inheritance, tail length and stop/teleport |
| Multiple quality tiers | quality + each recipe's low/high alternatives; verify identity/timing preserved |
| No external textures | procedural-masks, meshes, confetti; test generated imports/material references |
| Repeated pooling/replay | lifecycle + runtime/editor generation; test clear/reset/child/trail drain |

## Remaining verification

Full Unity playback/screenshots for all representative recipes; URP/HDRP/VFX 17.7 graph execution and supported target Players; 2D Renderer and Canvas adapter integration; Android/XR/mobile profiling; prefab rerun/Undo behavior; scaling, offscreen pause, delayed sub-emitters and trail drain in actual gameplay; style review with project-owned art.

Older samples and tutorial settings are reference evidence, not imported Unity 6.7 presets. Video-only tutorials, paid courses and inaccessible pages supply no invented settings. Optional source/sample follow-up remains explicit in the inventory. No measured performance numbers or production-quality visual claims are made for the suggested recipe configurations.
