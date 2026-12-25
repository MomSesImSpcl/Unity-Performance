# Lighting recipes: how the pages were made

Unity 6000.7.1f1, URP 17.7, Windows, Direct3D 12. Pages: [lighting recipes](../../knowledge/lighting-recipes/INDEX.md).

## What was rendered and looked at
- Every code block of the pages, and the variants named with numbers in the text: 52 looks at 1280 × 720 with one to three cameras each, corrected in up to five rounds until the picture fitted its name.
- Test levels made from code, no foreign assets: a village street, a fir forest, an inn, a shop, a corridor, a studio with a stage and an arena, a 2D pixel-art dungeon. Stone rooms were judged in the corridor and in the inn, not in real stone rooms.
- Start of every scene: a new URP scene with the settings of Unity's PC template (Forward+, soft shadows, lamp shadows and HDR on), real-time light only. Four rooms (tavern, shop, room by day, library at night) were rendered with `LightLook.Bounce` (Unity Compute Light Baker, lightmaps, light probes, one box-projected reflection probe) and without it.
- `LightLook.Save` was checked with its before and after picture in the same runs.
- `Area` lights: five sizes and distances were baked and measured with light probes against a baked sun of intensity 1. Intensity × area / (π × distance²) was met within 5 %; 4 × 1.75 m at 5 m gave 10 % less.
- `LightMotion` and `DayNight` ran in Play mode at 30 frames per second: flicker range, one-shot flash, rotation, clock speed, eleven hours as pictures, and that all values come back when they are switched off.

## What the pictures changed
- Interiors with a lamp of brightness 1 and dark ambient looked black: the ambient values are now three to four times the first guess, and dark scenes use exposure +0.5 to +1.1.
- A lamp 1.4 m from a neon wall burned the color out to white; 2 m keeps it.
- With baked light the ambient color comes in only through the windows, so a room needs its own values. The first ones (bounce strength 2 to 4, exposure up to 1.3) looked flat and lost a blind comparison. The present ones follow real light: strength 1 to 1.6, `Area` lights in windows and below ceiling panels.
- A reflection probe exactly as large as the room, with the default Blend Distance of 1 m, fades into the sky at floor and walls: blue floor and shelves in a lamp-lit library. 0.2 m beyond the walls and Blend Distance 0 cured it.
- Progressive GPU baked a room in 4 to 16 s, the Unity Compute Light Baker in 20 to 82 s (GTX 1080 Ti, whole set-up of the scene); the pictures look the same.
- Unity's procedural sky turns olive below a sun height of about 5°. Sunset therefore uses a plain fog color as background.
- 2D: a lamp inside a shadow caster lights only that caster. With normal maps a large lamp needs a Normal Map Distance of about a third of its radius, else it only grazes the floor and its shadows vanish.

## Blind comparisons
AI agents worked as lighting artists: same level, same cameras, same rules, one correction after their first pictures. Two other agents judged the pictures without knowing their origin, 1 to 10 points for request, mood, readability and technical faults. The table shows the average of both judges. **One try per artist and room: differences below about half a point mean nothing.**

| Room | With the pages as they stood then | Without pages | Earlier draft of the pages |
| --- | --- | --- | --- |
| Round 1: forest | **8.7** | 6.5 | 7.5 |
| Round 1: 2D dungeon | **8.7** | 6.9 | 7.9 |
| Round 1: tavern | 7.5 | 6.9 | **7.8** |
| Round 1: shop | 7.0 | 7.8 | **7.9** |
| Round 1: library, on no page | 7.2 (2 artists) | **8.1** (2 artists) | |
| Round 2: tavern | 6.6 | 6.9 | **7.8** |
| Round 2: shop | 6.9 | 8.0 | **8.5** |
| Round 2: library, on no page | 6.9 (2 artists) | **8.2** (2 artists) | |
| Last round: car workshop at dawn, on no page | **7.4** (7.8 and 7.0) | 5.3 (6.1 and 4.5) | |

- Forest and 2D: the pages helped clearly. Not repeated.
- Rooms: both rounds were lost. In round 2 the pages already had a bake, but with the exaggerated values named above and a Spot beside the moon in the window, which drew the window twice on the floor. All artists without pages had baked too, with bounce 1 to 1.7. The pictures of round 1 were judged again beside them: tavern 8.0, shop 7.0.
- After that the room pages were rewritten. The same recipe with and without the bake, two new judges: tavern 7.9 to 6.3, shop 7.9 to 5.7, library 7.1 to 6.7, room by day 7.3 to 6.8; the bake won all eight verdicts (before the reflection above was cured and the library got more exposure). This shows only that the bake is better, not that the pages help: the new values come from the best artists of these rooms.
- Last round, planned as the final one before it began: a new room that no page names, two artists with the rewritten pages, two without, two new judges. Both judges put the two artists with pages first and second. The artists without pages lost points for light leaks and a floor that was too bright. Therefore the values for rooms stayed; a worse result would have removed them.
- Added afterwards from this round, seen in its pictures but not tested again: the gate value, mist only outside, the mask against rows of light dots, the shadow of a lamp grip, the burnt highlight on paint.

## What was not checked
- Other graphics APIs, phones, consoles, XR; Forward and Deferred; baked light outside, in stone rooms, living room, hospital and candle light, and with Adaptive Probe Volumes.
- Moving light on film: flicker was checked as numbers per frame, not by eye.
- Speed. Costs and limits are in [lighting](../../knowledge/lighting/INDEX.md).
- Values are starting points of one pair of eyes, not engine facts. Facts about URP (falloff, range, shadow slots, 2D shadows) come from the URP 17.7 source.
