# Lighting recipes: how the pages were made

Unity 6000.7.1f1, URP 17.7, Windows, Direct3D 12. Pages: [lighting recipes](../../knowledge/lighting-recipes/INDEX.md).

## What was rendered and looked at
- Every code block of the pages, and the variants named with numbers in the text: 47 looks at 1280 × 720 with one to three cameras each, corrected in up to five rounds until the picture fitted its name.
- Test levels made from code, no foreign assets: a village street, a fir forest, an inn, a shop, a corridor, a studio with a stage and an arena, a 2D pixel-art dungeon. Stone rooms were judged in the corridor and in the inn, not in real stone rooms.
- Start of every scene: a new URP scene with the settings of Unity's PC template (Forward+, soft shadows, lamp shadows and HDR on), real-time light only. Six rooms were rendered a second time with `LightLook.Bounce` (Unity Compute Light Baker, lightmaps, light probes, one box-projected reflection probe); their values are on the page [baked room](../../knowledge/lighting-recipes/baked-room.md).
- `LightLook.Save` was checked with its before and after picture in the same runs.
- `LightMotion` and `DayNight` ran in Play mode at 30 frames per second: flicker range, one-shot flash, rotation, clock speed, eleven hours as pictures, and that all values come back when they are switched off.

## What the pictures changed
- Interiors with a lamp of brightness 1 and dark ambient looked black: the ambient values are now three to four times the first guess, and dark scenes use exposure +0.5 to +1.1.
- A lamp 1.4 m from a neon wall burned the color out to white; 2 m keeps it.
- The same values with baked light are far too dark: a room by day was nearly black, because ambient light then comes in only through the windows. Each room got its own exposure and bounce strength. An evenly lit corridor gained nothing.
- Progressive GPU baked a room in 4 to 16 s, the Unity Compute Light Baker in 20 to 82 s (GTX 1080 Ti, whole set-up of the scene); the pictures look the same.
- Unity's procedural sky turns olive below a sun height of about 5°. Sunset therefore uses a plain fog color as background.
- 2D: a lamp inside a shadow caster lights only that caster. With normal maps a large lamp needs a Normal Map Distance of about a third of its radius, else it only grazes the floor and its shadows vanish.

## What was not checked
- Other graphics APIs, phones, consoles, XR; Forward and Deferred; baked light outside, in stone rooms and with Adaptive Probe Volumes.
- Moving light on film: flicker was checked as numbers per frame, not by eye.
- Speed. Costs and limits are in [lighting](../../knowledge/lighting/INDEX.md).
- Values are starting points of one pair of eyes, not engine facts. Facts about URP (falloff, range, shadow slots, 2D shadows) come from the URP 17.7 source.
