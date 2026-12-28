# GF-D11: Attack rationing and telegraphs: Marvel's Spider-Man AI, The Last of Us Part II melee, Ghost of Tsushima combat, 2019-2021

- Source: https://www.gamedeveloper.com/programming/designing-ai-to-do-anything-a-spider-can-in-i-marvel-s-spider-man-i- ; https://www.gamedeveloper.com/design/how-naughty-dog-defined-melee-attacks-and-behaviors-in-i-the-last-of-us-part-ii-i- ; https://blog.playstation.com/?p=344024
- Read: whole (through a summarizing fetch)
- Kind: first-party developer (two are press reports of developer talks)
- Checked against the original: no

## Findings
### GF-D11-F01: Pass an attacker token so enemies neither swarm nor idle
- Evidence: practice
- Says: One token is shared by the melee group and moves to another ready enemy if the holder is too far. After a dodge, enemies idle briefly so the player can punish.
- When: Group melee, Spider-Man. No counts or times given.
- Where: Spider-Man report
- For: combat, orchestration

### GF-D11-F02: Off-screen attackers get lower priority and longer wind-up
- Evidence: practice
- Says: On-screen ranged attackers go first; off-screen ones take longer to fire so the warning arrives in time.
- When: Third-person or any camera that hides threats.
- Where: Spider-Man report
- For: combat, camera, accessibility

### GF-D11-F03: If the player is meant to dodge, lengthen the wind-up and exaggerate the tell
- Evidence: practice
- Says: Earlier games had near-instant enemy hits, fine when the only answer was to strike first; adding a dodge required longer, clearer tells.
- When: Defensive options drive the wind-up length.
- Where: TLOU2 report
- For: combat, animation

### GF-D11-F04: Stagger length sets when other enemies may strike; ration parries and do not add health first
- Evidence: practice
- Says: Ghost of Tsushima capped hits-to-kill for every enemy and never raised enemy health for difficulty; too frequent enemy parrying made them feel impenetrable.
- When: Lethal-feeling melee.
- Where: Sucker Punch blog
- For: combat, genre

## Conflicts
- None found.

## Follow up
- GDC 2021, Theodore Fishman, Honoring the Blade (abstract not read), https://gdcvault.com/play/1027184/Honoring-the-Blade-Lethality-and
- Enemy Attacks and Telegraphing, Mike Stout, 2015 (no numbers)
