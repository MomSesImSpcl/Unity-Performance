# GF-D25: Ghost of Tsushima effects, and God of War wind and vegetation, Matt Vainio (Sucker Punch) 2021; Sean Feeley (Santa Monica) 2019

- Source: https://blog.playstation.com/2021/01/12/how-stunning-visual-effects-bring-ghost-of-tsushima-to-life/ ; https://gdcvault.com/play/1026036/Interactive-Wind-and-Vegetation-in
- Read: blog whole (summarizing fetch); talk abstract only
- Kind: first-party developer
- Checked against the original: no

## Findings
### GF-D25-F01: Grass bent by the player should recover with a damped wave, not snap back
- Evidence: practice
- Says: Player and horse push grass, which swings back and settles.
- When: Reactive foliage.
- Where: blog
- For: environment, animation

### GF-D25-F02: One wind drives particles, plants, cloth and smoke, and can replace a HUD arrow
- Evidence: practice
- Says: Guidance particles point straight at the objective and leave routing to the player.
- When: Open world where the player should look at the world.
- Where: blog
- For: environment, particles, ui

### GF-D25-F03: One camera-following biome-driven emitter replaced hundreds of placed emitters
- Evidence: practice
- Says: Ambient particles picked by a real-time biome map; budgets shaped the design.
- When: Large worlds, small VFX team.
- Where: blog
- For: particles, environment

## Conflicts
- None found.

## Follow up
- Feeley's GDC 2019 slides (not read)
