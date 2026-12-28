# GF-D17: Overwatch, play by sound: importance mixing, Lawlor and Neumann (Blizzard), 2016

- Source: https://pcgamer.com/how-overwatch-uses-sound-to-pinpoint-threats-you-cant-see ; https://pcgamesn.com/overwatch/overwatch-devs-on-creating-a-game-you-can-play-by-sound-and-announcing-dolby-atmos-support ; talk https://gdcvault.com/play/1023010/Overwatch-The-Elusive-Goal-Play
- Read: press reports (first one partly); talk abstract only; Audiokinetic write-up refused the fetch
- Kind: first-party developer, via press
- Checked against the original: no

## Findings
### GF-D17-F01: Mix by threat to the listener, not by loudness
- Evidence: practice
- Says: Each enemy gets an importance value from whether they look at, shoot at or engage you and how near they are by walking path; the dangerous ones, footsteps included, are raised and the rest lowered. Plain HDR audio was not enough.
- When: Competitive team game with many sources.
- Where: press reports
- For: audio, orchestration, multiplayer

### GF-D17-F02: Use distinct footsteps per character and muffle occluded sources
- Evidence: practice
- Says: Footsteps identify who approaches; walls and space muffle and lower perceived danger.
- When: Where sound carries information.
- Where: press reports
- For: audio, environment, accessibility

### GF-D17-F03: Mixing alone did not signal player danger clearly
- Evidence: practice
- Says: The team still struggled to convey that the player was in danger through dynamic mixing only.
- When: Keep a second channel for self-danger.
- Where: PC Gamer
- For: audio, ui

## Conflicts
- None found.

## Follow up
- https://www.audiokinetic.com/en/blog/overwatch-game-audio-using-wwise-part-2/ (not fetched: 403)
