# Brief for one merge agent

You merge the research findings homed in one topic into rule candidates. Your prompt names the topic, its candidate ID prefix, your output file and your two input lists. Input set: `research/findings/` at commit 76e4fcb ("research: frozen merge input set"); findings written later wait for the next merge.

## Read first

1. `research/README.md`: findings format, topic tags, evidence levels, rules.
2. `research/merged/loops.md`, the pilot: copy its structure, candidate fields and tone. Read its header, four or five candidates, and the Conflicts and Dropped sections.
3. `research/HANDOFF.md`, section "Merge phase format": the ten changes to the pilot format, applied below.
4. `research/merged/homes.md`, header only.

## Inputs

- Homed list `<topic>.homed.tsv` (id, file, title): place every one of these exactly once. Read each in full in `research/findings/<file>` (search for `### <id>`).
- Tagged list `<topic>.tagged.tsv` (id, home topic, title): findings that also carry your tag but are homed in another topic. Do not place them. Cite one only when it adds evidence to a candidate, as `<id> (homed in <topic>)`; open it only when its title suggests it changes a candidate.
- `research/fixes.md`: the fix list for existing knowledge files. For each candidate's knowledge target, check the entries for that file and cite them (`fixes.md: <file> L<n>`) instead of re-deriving them.
- `knowledge/` (identical to origin/main 3a16532): grep for the file and line each candidate agrees with, contradicts or extends.
- Pilot candidates in `merged/loops.md` (LOOPS-nn) and `merged/numerics.md` (NUMERICS-nn): cite them where your candidate depends on one; do not restate them.

## Output file

1. Header: title `# Merged findings: <topic>`, a Status line (done or partial, with the ID check result), an Inputs line (commit 76e4fcb, homes.md, how many homed IDs read), and the reading notes line from the pilot.
2. `## Candidates`, each `### <PREFIX>-nn: <rule as a title>` with the pilot's fields: Class, Rule, Do not apply when, Backends, Mechanism, Evidence, Conflicts, Knowledge target, Verify.
   - Class may hold two values (for example backend-specific, benchmark-dependent).
   - Evidence: each homed ID appears as home in exactly one candidate's Evidence line, or in Dropped or Re-home. Cite IDs homed elsewhere (another of your candidates, a pilot candidate, another topic) as `<id> (homed in <X>)`. When a candidate has evidence for three or more backends, give it as a compact table: backend | level | IDs | what it shows.
   - Optional `Also relevant:` line for IDs cited in several candidates; it is outside the exactly-once check.
   - Knowledge target: `knowledge/<path>:<line> (agrees | contradicts | extends | missing: <what>)`, or `new file knowledge/<path>` for a proposed new file.
3. `## Conflicts`: finding-against-finding disagreements, each with the probe or reading that settles it; mark settled ones and say how.
4. `## Dropped`: `- <id>: <reason>`.
5. `## Re-home` (rare): homed IDs that clearly belong in another topic's rules: `- <id> | <target topic> | <reason>`. They count as placed.
6. `## New errors`: contradictions with existing knowledge lines or between findings that `fixes.md` does not list yet: knowledge file and line, what is wrong, finding IDs.
7. No Coverage section: the coordinator appends it from homes.md.

## Rules

- Own words; no copied code block longer than 3 lines.
- CoreCLR, RyuJIT and modern .NET behaviour is evidence, never a Unity rule by itself. A CoreCLR-only finding is dropped as a duplicate when the Unity hand form is already a candidate; otherwise it stays as CoreCLR E2 evidence.
- Never raise an evidence level; copy each finding's level.
- No universal cost rankings: every rule states its conditions and trade-offs.
- Never guess: what the findings do not settle goes into Verify or Conflicts.
- Mark's decisions in HANDOFF Decisions apply (for example `[SkipLocalsInit]`: use where it helps and say the Unity Manual calls it unsupported; one test machine, so rules name the hardware of their timings).

## Saving and stopping

Save the file after each finished group of candidates, at least every 25 placed IDs, with Status partial naming what is left, so nothing is lost if you are stopped. If you get a message telling you to save now, write what you have, set Status partial with the IDs not yet placed, and finish.

## Before finishing

Check with a short script that every ID in your homed list appears exactly once as home (in an Evidence line without "(homed in", in Dropped or in Re-home) and that no other ID is homed in your file. Put the result in the Status line.

Edit no file other than your output file. Final reply: topic, status, candidates (how many hard rules), conflicts (how many unresolved), dropped, re-home (ID and target), new errors (file:line, what), proposed new knowledge files, one-line note.
