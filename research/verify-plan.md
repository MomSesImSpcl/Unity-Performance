# Verify step plan (TASK.md Phase 4)

Status: approved by Mark 2026-12-13; pilot (unity-compat) done 2026-12-13, see Pilot result.

## Scope

- Input: every open `- Verify:` line in `research/merged/*.md`, skipping lines that start with `Verify: none` (474 on 2026-12-13, counted with `Select-String '^- Verify:'`). Some lines are already partly answered by the "Phase 2 (2026-12-13)" lines under them.
- Phase 4's eleven checks (language features, .NET and Unity APIs, backend, architecture, platform, AOT, portability, guaranteed or observed, source reliability, tests) are already fields of every candidate (Rule, Backends, Mechanism, Evidence levels, Unity 6.6). The verify step does not redo them for every candidate. It works only on the open Verify lines, and a check is redone only where a Verify line questions it.

## Method: triage each line into one class, then close it

| Class | Meaning | How it is closed | Cost |
| --- | --- | --- | --- |
| A answered | A later finding, Phase 2 line or another topic's candidate already answers it | cite the finding IDs | reading only |
| B source | Settled by reading: Unity Manual 6.6, package source in `Library/PackageCache`, libil2cpp or Mono source, generated C++ or Burst asm without running | read and cite (E1 or E4) | reading, sometimes a compile without a run |
| C probe | Needs a player built and run (Mono, IL2CPP, Burst; Windows x64 Release) | queued into a probe batch (below) | build plus runs |
| D hardware-limited | Needs ARM64, Apple, Android, Linux, Web timing or newer x86 (Mark's 2026-12-12 decision) | marked hardware-limited; the rule states the limit | none |
| E Mark | Needs a decision, an account, an agreement or a bug report | moved to HANDOFF Open decisions | none |

A line can split: for example its x64 half is C and its ARM64 half is D.

## Where results go

- In place, under the Verify line, the original text kept: `- Verify result (YYYY-MM-DD, class X): <answer> (<finding IDs or source>, <evidence level>).` A line with no result line is still open; the count is the same `Select-String` with a check for the next line.
- New probe results go in new findings files `research/findings/V01.md`, `V02.md`, ... in the usual finding format (Claim, Mechanism, Conditions, Evidence with E levels, i7-5930K named with every number), so the rules phase cites them like any other finding.
- Knowledge errors a result turns up go to the HANDOFF error list and `fixes.md`, as for the earlier passes.

## Batching and order

1. Triage pass, one topic file per agent, one agent at a time: classes A, B, D, E are closed in that pass; C lines are only listed with what a probe must build. Smallest files first after the pilot.
2. Probe batches: C lines grouped across topics by project setup (managed Mono plus IL2CPP player; Burst job; Editor-only), one agent per batch, quiet machine, Release players only, warm-up plus repeated runs with medians and spread, `GC.GetTotalMemory` deltas for allocations, findings file saved after every measurement block, all of `Library/Bee` and `Library/BurstCache` deleted in copied projects, not only `Library/Bee/Player*.dag*` (stale paths from the source project made the first V03 Mono player ship without Burst, `findings/V03.md` Resume notes).
3. Probe filter (Mark agreed 2026-12-13): a C line gets a probe only if either result could change the rule: its text, a condition, the class, the Backends line or a number it cites. Otherwise the result line says `class C, deferred: no rule change` and the rule keeps its "not verified" wording. Example: unity-compat line 52 (C# 10-12 IL) matters only if a project adopts a language override, so it is deferred. The triage agent applies the filter and names, for each probe kept, which rule text the result would change.
4. After each agent: commit and push its files; `merge-coverage.cjs` and `merge-cites.cjs` rerun on any merged file it touched.

## Pilot: merged/unity-compat.md (18 open lines)

- Triage all 18 lines and close classes A, B, D and E. Measure the cost per line to estimate the rest of the step.
- First reading: about half are C (record `init` in players, module initializer timing, `GetEntityId()` on a destroyed object, IL2CPP startup at Minimal against High stripping, the `ENABLE_SCRIPTING_GC_WBARRIERS` setting, `Mono.Simd` reference in IL2CPP). The pilot only lists them; they run in the first probe batch, after the quota reset, unless Mark wants them run in the pilot.

## Pilot result (2026-12-13)

- Open lines: 21, not 18. The count above skipped lines that start `Verify: none for ...` but hold an open part (7 such lines across `merged/`), so the step has about 481 open lines.
- Cost: one Sonnet agent, 46 tool calls, about 144k tokens, about 6 minutes; 5-hour window +5%, weekly under 1%. About 7k tokens per line, so the triage pass for all files is about 3.3M agent tokens, roughly two 5-hour windows.
- Classes: one line closed by reading (164, class A); A or B settled a part of 5 more (85, 107, 118, 198, 300). 19 lines have a C part, 2 a D part (63, 300), 4 an E part (Rider or ReSharper for 265 and 276, a newer 6.6 patch for 107 and 322); 221's C part also needs a project from an older 6000.x version. The probe list by setup is in the agent's Verify result lines.
- Lesson: for unity-compat the triage pass mostly turns Verify lines into probe descriptions; the work and the quota go into class C probes.
