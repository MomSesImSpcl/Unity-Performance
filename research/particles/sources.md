# Particle sources and extraction limits

Inspected on 2026-12-22. [Machine-readable inventory](source-inventory.json) keeps all 126 unique URLs from the brief plus 86 discovered/version-specific locators. Counts describe URL entries, including 6.6 comparison pages and package source files, not 212 independent tutorials.

Status: **85 inspected relevant sections**, 10 retrieved-only, 2 partial landing pages, 1 repository-tree-only, 3 failed obsolete/guessed paths, 111 catalog entries not inspected. A successful HTTP response alone is not extraction evidence. Uninspected videos, paid material and sample implementations supply no invented settings. This is a broad authoring expansion, not completion of the entire recursive research catalog.

## Official documentation

All 24 Shuriken module references (including Renderer), Force Fields and vertex streams were consulted for property behavior/interactions. Cached 6.7/6.6 property text matched for 23 original module URL pairs after normalizing the version heading; Inherit Velocity was resolved separately as `PartSysInheritVelocity.html` after two obsolete names returned 404. API compilation against both editor versions supports the documented setup subset; it does not prove all renderer/platform behavior is identical.

Unity C# reference tag **6000.7.1f1**, revision `ad217d703412b7fc341f2eba4d91c89ccfc923e2`: ParticleSystemModules bindings establish API declarations and overloads, not native simulation semantics. Reference-only license; no engine implementation is redistributed.

Graphics **6000.7/staging**, revision `6de268e9fa9bf600de3ffa992d780c231f32915e`: `Packages/com.unity.visualeffectgraph/package.json` identifies **17.7.0** and matching Shader Graph/Core dependencies. Package documentation consulted: requirements, getting started, samples, Main Camera, camera-buffer sample/load operators. URP support is a platform subset, linear-only, with compute/SSBO requirements and no OpenGL ES. Main Camera buffers require SRP integration; HDRP is officially documented.

Original text is rewritten as facts/guidance; Unity documentation and source licenses do not become MIT by being publicly accessible. Links in knowledge topics point to the relevant official pages; this inventory preserves retrieval/version context.

## Written artistic and implementation references

- VFX Apprentice timing and style-guide articles: block timing before detail, impulse/rhythm, shape/value hierarchy, controlled palette. Project-specific stylistic choices are guidance, not universal rules.
- Daniel Ilett rain (2020), portal (2020), bomb (2022): combined surface shader + secondary particles, inward motion, layered shader/graph explosions. Older node names/packages/counts are not promoted to 17.7 defaults. The rain article demonstrates a 3×3 ripple atlas; the portal's high particle counts/FPS are its hardware demonstration only.
- The Book of Shaders, Shapes: radial distance, masks and smooth thresholds translated into original Unity-compatible formulas. No GLSL tutorial block is copied.
- Real Time VFX waterfall and sword-slash discussions: written posts inspected (including Discourse JSON); limited technique discussion, not downloadable production presets. No configuration is invented from embedded videos.
- Unity Learn: course outline only. Catlike Coding: series landing text only. Cyanilux guessed soft-particle URL: 404; official URP shader guidance used instead. Other creator catalogs remain explicit follow-up entries.

## Sample/source inspection

### ParticleFeatures_2018.3

Revision `5b597f3f9a536f50189e8045e0b85ec4abde6366`, project **2018.3.0b11**. Read `ParticleFeatures_2018.3_Project/Assets/EffectExamples/FireExplosionEffects/Prefabs/TorchEffect.prefab`, relevant material `.meta`/`.mat` files and `Textures/FlameRoundParticleSheet.tif.meta`.

Extracted facts, **not suggested new presets**: hierarchy names include Fire, FireEmbers and Light; three serialized ParticleSystem blocks have durations 2/5/3 s. Constant scalar lifetimes were 1.5 s and 3 s in two blocks; a third uses a two-curve mode, so its scalar alone is not its complete lifetime.

Renderer material GUID `d7f098ed9997e714193be5e86df013f4` resolves to FlameRoundYellowParticle; that material's texture GUID `408718fd5f763de42b12f849570ddf58` resolves to FlameRoundParticleSheet. Its importer records mipmaps on, sRGB on, Read/Write off and Alpha Is Transparency off. Ember material GUID `776677ab3818fb249adaca05f4e04545` resolves to EmbersParticle with a built-in texture reference. These old serialized values illustrate relationships, not modern recommended imports. No textures/prefabs were copied or opened in Unity. Repo-level license was not declared by metadata; asset `.meta` contains Store license markers, so no redistribution assumption is made.

### VisualEffectGraph-Samples

Revision `bcd800405c1b019654a0af3b4b8bd68fec590b4b`, project **6000.0.23f1**. Inspected `Assets/Samples/BonFire/VFX/BonFire.vfx`: distinct flame, smoke and ember labels support layered organization. Did not reconstruct every graph connection/texture or execute it. Unity Companion License; no sample assets redistributed.

### ParticleEffectForUGUI

Revision `d3d52f0ba9eff5e170cbea967154709965d1d61e`. Inspected `Runtime/UIParticleRenderer.cs`: MaskableGraphic, ParticleSystemRenderer BakeMesh/BakeTrailsMesh and CanvasRenderer.SetMesh establish an explicit Canvas bridge. MIT license inspected. No dependency added; advice distinguishes this from ordinary ParticleSystemRenderer behavior.

### BasicFire

Revision `c23cc5ba43a5f1c80228d1bd5246400423ce3038`: repository tree inspected; source effect is a binary unitypackage, not unpacked/imported. No settings extracted from the preview or README. Other sample projects in the brief remain uninspected, as recorded individually.

## Verification classification

Recipe numbers: original suggestions with scale/camera/duration assumptions. Equations: explicitly derived. Source-extracted asset values: confined to the scoped notes above. Tutorial-demonstrated values: named/versioned. Three original simplified blockouts were rendered/inspected; **visually verified production presets: zero**. See [coverage and checks](coverage.md), [Editor probe](editor-probe.md) and [API check record](api-checks.json).
