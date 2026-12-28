# GF-T06: Scroll Back: The Theory and Practice of Cameras in Side-Scrollers, Itay Keren, 2015

- Source: https://www.gamedeveloper.com/design/scroll-back-the-theory-and-practice-of-cameras-in-side-scrollers
- Read: whole (automatic transcript of the talk); written version consulted through a summarising fetch, not read line by line
- Kind: talk
- Checked against the original: GDC Vault listing (GDC 2015, Independent Games Summit, title, speaker); written version of May 2015 for term names, games, recommendations and the figures 25 % and half speed. Term names below are the written version's.

## Findings
### GF-T06-F01: Three goals: see what matters, keep scrolling predictable, keep it comfortable
- Evidence: practice
- Says: Attention (needed elements in frame), interaction (camera motion clearly tied to input) and comfort (no sudden speed changes). Conflicts between what the eyes and balance sense report can nauseate, in 2D as well.
- When: Every scrolling camera.
- Where: opening section
- For: camera, accessibility

### GF-T06-F02: Basic follow: position-locking and edge-snapping
- Evidence: practice
- Says: Lock the camera to the character and clamp at level bounds. Good when the character is small or not very fast and all directions matter (Terraria).
- When: Jittery or fast characters need a window or smoothing.
- Where: first games section
- For: camera

### GF-T06-F03: Camera window, with re-centring or platform snapping
- Evidence: practice
- Says: camera-window: scroll only when the character pushes its edge; it damps small movements but cuts the view ahead, worst above and below. An off-centre window favours the main direction. position-snapping drifts the character back to centre (Shinobi, tall window for high jumps). platform-snapping moves vertically only after landing; needs platforms, so hovering characters need another rule.
- When: Keep windows narrow and short for very fast characters.
- Where: window and snapping section
- For: camera, movement

### GF-T06-F04: Catch up gradually, not from zero to full speed
- Evidence: practice
- Says: speedup-push-zone (Super Mario Bros., about 25 % off centre): the camera accelerates as the character approaches the anchor, so it is up to speed before the edge. speedup-pull-zone (Metroid): the character may leave the window, then the camera catches up. Sonic 2 replaced Sonic 1's hard edges with push zones on both axes.
- When: Windows with fast characters or frequent reversals.
- Where: smoothing and examples
- For: camera

### GF-T06-F05: lerp-smoothing against physics-smoothing
- Evidence: practice
- Says: Lerp only eases out, is common and suits slow or fast characters; a large, very fast one can reach the screen edge before the camera. physics-smoothing (for example SmoothDamp) also eases in, using velocity; it feels organic but can overshoot and reacts less to quick moves.
- When: Lerp for responsiveness, spring-like for narrative smoothness.
- Where: smoothing section
- For: camera

### GF-T06-F06: Forward focus toward the facing direction, without flip-flopping
- Evidence: practice
- Says: static-forward-focus keeps extra room in the main direction. dual-forward-focus has an anchor per direction: switching instantly (Defender) is abrupt; better move at a speed tied to walking speed (Bonanza Bros., about twice the player's; Cave Story), or switch only after the player has walked past a threshold back (Super Mario World), which suits games with much back-and-forth.
- When: Threats or goals arrive from ahead.
- Where: framing section
- For: camera, combat

### GF-T06-F07: Follow intent: target-focus or projected-focus
- Evidence: practice
- Says: target-focus moves toward where input points (look up or down, mouse or right stick aim, average of character and cursor). projected-focus aims where velocity will take the character; good for flying, poor for platformers because jumps and landings do not extrapolate. Luftrausers blends both.
- When: target-focus needs a spare input or an aim.
- Where: target focus section
- For: camera, input

### GF-T06-F08: Level-directed framing: regions, cues, paths, zoom-to-fit
- Evidence: practice
- Says: region-based-anchors change anchors per level area; camera-path frames or foreshadows; cue-focus uses attractors with an outer ring that blends by distance and an inner ring that locks, and overlapping rings average; region-focus frames a room or arena but lets player motion shift the view slightly, so it is never still and the next transition is expected; zoom-to-fit keeps a boss visible; gesture-focus reacts to actions such as climbing; cinematic-paths tell story without a cutscene.
- When: The designer, not only the player, decides what matters.
- Where: cue focus and cinematic sections
- For: camera, environment

### GF-T06-F09: Scale smoothing and focus to speed
- Evidence: start value
- Says: In Mushroom 11 smoothing time is about 0.5 s when pieces move very fast and up to 2.5 to 3 s when exploring slowly (spoken; unsure against the article). It tracks the most advanced piece in linear regions and the average in others.
- When: Speed range of the character is wide.
- Where: last section
- For: camera

### GF-T06-F10: Several characters in one screen
- Evidence: practice
- Says: position-averaging alone lets one player block progress (Gauntlet) and jumps when players die or respawn. Alternatives: a window that drags the other player (Street Fighter), average plus smoothing plus zoom-to-fit (Super Smash Bros.), limited zoom that rewards staying close, or follow one player and hand over on death (Spelunky). Weights need not be equal.
- When: Shared-screen multiplayer.
- Where: multiplayer section
- For: camera, multiplayer

### GF-T06-F11: Shake deliberately breaks the camera-to-control link
- Evidence: practice
- Says: Use shake, or a freeze, for events meant to feel bigger than the player's control.
- When: Not for routine actions.
- Where: camera shake section
- For: camera

## Conflicts
- The source's account of the retina (peripheral vision said to rest on cones) is wrong as transcribed; do not cite its neuroscience.
- Its rule "return toward centre" agrees with GF-T05-F07; forward focus keeps the character off centre on purpose.

## Follow up
- The written article's animations; the Insanely Twisted Shadow Planet developer blog post on its camera.
