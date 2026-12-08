# Handoff

Read this first when resuming. Updated after every batch.

## State

- Branch: `research/dotnet-perf` in `C:\Unity Projects\Unity-Performance` (cloned from `origin/main` at `3a16532`).
- Phase: 2–3 (inventory done, research batches running). No `knowledge/` file changed yet.
- Audit: running (results go to `audit.md`).
- Batch A (compatibility baseline, A01–A19): running.

## How to resume

1. `git pull` on this branch, read `README.md`, this file and `sources.md` (status column).
2. Check usage (`get_usage`); stop at about 85% of the 5-hour window.
3. Run the next batch: Workflow with `scriptPath` = `research/batch-workflow.js`, `args` = `{ hint, sources: [{id, title, url, focus?}] }` for the next `todo` rows.
4. After each batch: set each row's status and note in `sources.md`, add discovered sources as `Z` rows, update this file, commit and push.

## Local resources

- Unity 6000.6.11f1 editor data: `C:\Program Files\Unity\Hub\Editor\6000.6.11f1\Editor\Data` (reference assemblies, libil2cpp, offline Manual).
- Unity 6.6 package sources in `C:\Unity Projects\Retro Store\Library\PackageCache`: Burst 2.0.0, Collections 6.6.0, Test Framework Performance 6.6.0.

## Next batches (planned order)

A → B (Burst) → C (runtime guidelines) → D (MS docs) → N (analyzers) → E (Toub series) → K, L (Unity perf, GC) → I (algorithms, SIMD) → H (compilers) → G (CPU) → F (source code targets) → J (C# libraries) → M (experts) → O (benchmarking) → X/Z leftovers.

## Open decisions

- None yet.
