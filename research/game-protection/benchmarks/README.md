# Benchmarks of the game protection module

Own synthetic projects only. State: 2026-12-25. Unity 6000.7.1f1, Windows, Player builds.

## 1. Exposure test: what do the shipped files contain?

**Question:** which names, texts and assets of a project are in the files a player receives, per backend and setting?

**Method:** a small project with marked names and texts: a used class, an unused class, a class behind a run time flag, a class behind `#if`, a log, a `[Conditional]` log, an asset that only a list refers to, an unused asset in `Resources`, a note in `StreamingAssets`, an unreferenced texture. Each configuration is built, then [scan.mjs](scan.mjs) searches every file for the markers in UTF-8 and UTF-16. No tool that opens or decompiles a build is used, so a hit means "readable by plain search", and no hit does not mean "secret".

**Result:** pending.

## 2. Cost of checking and decrypting a bundle

**Question:** what do a CRC check, a SHA-256 hash and AES decryption add to loading an LZ4 AssetBundle?

**Method:** one bundle with eight 2048 x 2048 noise textures, one case per process, several processes per case, median reported: load from file; load from file with CRC; read into memory and load; hash the file, then load from file; read, decrypt with AES-CBC, load from memory. Time to the open bundle and to all loaded assets; peak of committed memory. The file cache is warm.

**Result:** pending.

## 3. Ready to run, not measured

| Question | Baseline and variants | Measure | Notes |
| :--- | :--- | :--- | :--- |
| Cost of renaming, text encryption, control flow changes | The same commit: plain, one step at a time, then combined. One obfuscator, on one assembly and on all | Build time, size, start time, frame time (median, P95, P99, worst), garbage per frame, crash report readable | Needs a product installed. A free one is enough to test the method |
| Stripping level against size and exposure | Minimal, Low, Medium, High on a project with several packages | Size, hits in the exposure test, failing reflection tests | The synthetic project is too small for a size statement |
| Patch size with encrypted bundles | Bundle set, one texture changed: plain LZ4; AES with a new random value per build; AES only for changed files | Size of the store's patch | Needs the store's build tool, not its account |
| Loading on a slow disk and a phone | The cases of test 2 | Time, peak memory, battery | Cold file cache: restart between runs |
| Cost of an integrity service at start and purchase | None, once per session, per purchase | Added time, requests per day, share of answers without a verdict | Needs a store account |
| Visible mark in the picture | None, one text element, moving text | GPU and CPU frame time; readable after compression and cropping to half | Readability judged by three people |
| Server-side generation | On the device, on a server in the same and in another region | Waiting time, cost per 1,000 calls | Needs a backend account |

**Rules for all runs:** Player builds, never the Editor; IL2CPP and CoreCLR; the plain build of the same commit as the baseline; order of the variants mixed; at least ten processes per case for start and load times; name hardware, driver, Unity and package versions, backend, stripping and power plan. Report speed apart from protection: a slow measure is not a strong one. Do not state how long a protection holds.
