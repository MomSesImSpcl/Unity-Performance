# GF-D05: Scroll Back, a design guide to cameras in side-scrollers, Itay Keren, 2015

- Source: https://docs.google.com/document/d/1iNSQIyNpVGHeak6isbP6AHdHD50gs8MNXF1GCf08efg/pub
- Read: whole (through a summarizing fetch)
- Kind: first-party developer
- Checked against the original: no

## Findings
### GF-D05-F01: Do not move the camera for every step: use a window and re-center on landing
- Evidence: practice
- Says: A dead-zone window stops jitter; platform snapping re-centers vertically only when the player lands. A bare window gives little look-ahead and can hide threats.
- When: Platformers; snapping needs ground to land on.
- Where: camera window, platform snapping
- For: camera

### GF-D05-F02: Give more view in the direction of travel
- Evidence: practice
- Says: Options: fixed forward offset (one main direction), dual forward focus that switches with direction, velocity projection, aim-target blend. Defender leads by about a quarter of screen width. Projection behaves badly with jumps and landings.
- When: Fast movement or shooting ahead.
- Where: focus techniques
- For: camera

### GF-D05-F03: Speed up the camera before the window edge, not at it
- Evidence: practice
- Says: A push zone (Super Mario Bros., starting about 25 percent off center) avoids the jump from zero to full camera speed.
- When: Window cameras.
- Where: speedup push zone
- For: camera

### GF-D05-F04: Lerp smoothing lets very fast or large characters reach the screen edge
- Evidence: practice
- Says: Closing a fraction of the gap each frame is smooth but lags; match smoothing to character speed.
- When: Make the fraction frame-rate independent in Unity (general advice, not from the source).
- Where: lerp and physics smoothing
- For: camera

### GF-D05-F05: Designers steer attention with areas and attractors
- Evidence: practice
- Says: Per-region anchors and zoom, and attractor or repulsor objects with weighted blending, show threats, goals or secrets without taking control away.
- When: Authored levels; overuse feels manipulative.
- Where: region and cue focus
- For: camera, environment

## Conflicts
- None found.

## Follow up
- GDC 2014, John Nesky, 50 Camera Mistakes, https://gdcvault.com/play/1020460/50-Camera : abstract only (disorientation, bad distance judgment, broken line of sight, motion sickness, unhelpfulness); no slides seen
- GDC 2016, Squirrel Eiserloh, Juicing Your Cameras With Math, https://gdcvault.com/play/1023146/Math-for-Game-Programmers-Juicing : abstract only
