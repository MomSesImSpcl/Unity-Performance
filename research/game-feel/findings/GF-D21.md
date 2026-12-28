# GF-D21: GGPO developer guide and rollback notes, Tony Cannon (GGPO) with Infil and Jacob Bell, n.d.

- Source: https://github.com/pond3r/ggpo/blob/master/doc/DeveloperGuide.md ; https://words.infil.net/w02-netcode-p5.html ; https://mysteriousj.github.io/rollback_friendly_audio.html
- Read: whole (through a summarizing fetch)
- Kind: official docs (GGPO); survey (the two others)
- Checked against the original: no

## Findings
### GF-D21-F01: Defer effects and sounds created during resimulation until rollback ends
- Evidence: practice
- Says: Replayed frames are not rendered; effects are emitted from the settled state. Effects that change outcomes are game state (saved, deterministic); purely cosmetic ones are not.
- When: Rollback netcode.
- Where: DeveloperGuide
- For: multiplayer, particles, audio

### GF-D21-F02: An effect shorter than the rollback can be skipped entirely
- Evidence: practice
- Says: A 2-frame flash may never be seen remotely; hold it in the renderer or add input delay. Fighting games may tolerate about 1 frame of delay, slower genres several.
- When: Important cues must outlast the usual rollback depth.
- Where: DeveloperGuide
- For: multiplayer, combat

### GF-D21-F03: Treat the set of playing sounds as state: stop the mispredicted, start the missed part way in
- Evidence: practice
- Says: Store each sound with start time and volume per frame; after rollback, reconcile. Keeping destroyed objects for a few frames allows revival.
- When: Where a wrong sound misleads (KO, block).
- Where: rollback audio post, Infil
- For: multiplayer, audio

## Conflicts
- GGPO: defer; Bell: restart at the correct sample offset.

## Follow up
- Tony Cannon, Game Developer Magazine article on GGPO
