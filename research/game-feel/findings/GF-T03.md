# GF-T03: Math for Game Programmers: Juicing Your Cameras With Math, Squirrel Eiserloh, 2016

- Source: https://gdcvault.com/play/1023146/Math-for-Game-Programmers-Juicing ; slides http://www.mathforgameprogrammers.com/gdc2016/GDC2016_Eiserloh_Squirrel_JuicingYourCameras.pdf
- Read: whole (automatic transcript)
- Kind: talk
- Checked against the original: machine-extracted text of the published slides (copy at archive.org/details/GDC2016Eiserloh), read through a summarising fetch: trauma, exponent 2 or 3, per-frame offset, Perlin noise with one seed per channel, 2D/3D rules, asymptotic formulas and weights, interest-point feathering. Split-screen steps rest on the transcript. Year and title from search results of the GDC Vault listing and slides.

## Findings
### GF-T03-F01: Drive shake from a decaying trauma value, raised to a power
- Evidence: practice
- Says: Keep trauma in 0..1. Events add to it (about 0.2 light, 0.5 heavy); it falls linearly over time. Shake strength = trauma^2 or trauma^3, so 0.3, 0.6, 0.9 give about 3 %, 22 %, 73 % with the cube. Repeated small hits build up more than linearly.
- When: Any camera shake. Linear mapping makes heavy shakes end abruptly and feel little different from medium ones.
- Where: camera shake section; slides
- For: camera, combat

### GF-T03-F02: Shake a copy of the camera, never the camera itself
- Evidence: practice
- Says: angle = maxAngle * shake * r1; offsetX = maxOffset * shake * r2; offsetY = maxOffset * shake * r3, with r in -1..1. Each frame start from the unshaken camera and add these.
- When: Always. 10 degrees is the talk's example for maxAngle.
- Where: code slides
- For: camera

### GF-T03-F03: Use smooth noise over time, not a new random number per frame
- Evidence: practice
- Says: Sample Perlin or fractal noise with time as input, one seed per channel (seed, seed+1, ...). It moves coherently, follows slow motion and pause, does not change character with frame rate, has a tunable frequency, and replays identically. At low frequency it reads as a handheld camera.
- When: Shake and handheld sway. The same seed on two channels makes them move together.
- Where: noise section
- For: camera

### GF-T03-F04: Which axes to shake depends on 2D or 3D
- Evidence: practice
- Says: 2D: translation plus rotation feels best; translation alone is good, rotation alone weak. 3D: rotate only (yaw, pitch, roll, separate maxima); translation reads badly because of parallax and can push the camera into walls.
- When: As stated. In VR avoid camera shake: it is forced, fast, unpredictable motion, the three things VR comfort rules forbid.
- Where: comparison demos
- For: camera, accessibility

### GF-T03-F05: Follow lazily with an asymptotic average
- Evidence: start value
- Says: x += (target - x) * w each frame. w at 60 FPS: 0.01 slow, 0.1 fairly fast, 0.5 very fast; near 1 it snaps. It filters jerky target motion such as stairs.
- When: Camera follow. It never reaches the target exactly.
- Where: smooth motion section
- For: camera

### GF-T03-F06: Make the follow weight depend on direction and time
- Evidence: practice
- Says: Use separate weights per axis and for up and down, for example fast when the target falls, slow when it rises, or follow height only after landing. Scale the weight by the time step; the talk calls w * timeScale a rough linear approximation with some error.
- When: Platformers especially. For frame-rate independence use w' = 1 - (1 - w)^(dt * 60); this formula is not from the talk.
- Where: smooth motion section
- For: camera, movement

### GF-T03-F07: Rank what the camera must show, and blend interest points by distance
- Evidence: practice
- Says: The controlled player never leaves view; a locked target stays if possible, else it is dropped first; loot, levers, traps and designer markers only bias the frame. Each interest point gets weight = importance * proximity, where proximity ramps from 0 at an outer radius to 1 at an inner one (example 10 and 5 tiles); take the weighted average.
- When: Without the ramp the camera jumps and feels heavy-handed.
- Where: framing section
- For: camera, environment

### GF-T03-F08: Co-op without stuck or lost players: split the screen only when needed
- Evidence: practice
- Says: Share one view while players fit at the intended zoom; otherwise split along the perpendicular bisector of the line between them, so moving toward the split line leads to the partner, render both views and composite with a stencil. Feather the views into the shared one as players approach, or the merge snaps. Voronoi regions extend this to more players.
- When: Local co-op. Alternatives (locked screen edge, teleport, forced drag, zoom out) each intrude on play; split screen costs screen area and extra rendering.
- Where: Voronoi split-screen section
- For: camera, multiplayer

## Conflicts
- "Translate and rotate" (2D) conflicts with cautious advice in GF-T05 to reduce or disable shake; both can hold with a strength setting.
- Unity's Mathf.PerlinNoise returns about 0..1, so remap to -1..1 (engine knowledge, not from the talk).

## Follow up
- Math for Game Programmers tutorials, 2012 talk on interpolation and splines (mathforgameprogrammers.com).
- GF-T01, GF-T02.
