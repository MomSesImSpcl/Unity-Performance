# GF-D04: Material Design motion (M1 pages and the M3 motion tokens), Google, n.d.

- Source: https://m1.material.io/motion/material-motion.html ; https://m1.material.io/motion/duration-easing.html ; https://github.com/material-components/material-components-android/blob/master/docs/theming/Motion.md
- Read: whole (through a summarizing fetch). The M3 site page (m3.material.io/styles/motion/overview) renders by script and was not readable
- Kind: guideline
- Checked against the original: no. M1 is marked as no longer maintained

## Findings
### GF-D04-F01: UI durations depend on size, distance and direction
- Evidence: start value
- Says: M1 mobile: about 300 ms standard, up to 375 ms full screen, 225 ms entering, 195 ms leaving, above 400 ms feels slow. Tablet about 30 percent longer, wearable 30 percent shorter, desktop 150 to 200 ms.
- When: Application UI. Gameplay HUD reacting to combat usually needs shorter.
- Where: M1 duration and easing
- For: ui, animation

### GF-D04-F02: Ease out on entry, ease in on exit, ease in-out while staying
- Evidence: start value
- Says: M1 cubic beziers: standard (0.4,0,0.2,1), enter (0,0,0.2,1), leave (0.4,0,1,1), sharp (0.4,0,0.6,1) for things that may come back. M3 tokens: standard (0.2,0,0,1), decelerate (0,0,0,1), accelerate (0.3,0,1,1); emphasized decelerate (0.05,0.7,0.1,1), accelerate (0.3,0,0.8,0.15).
- When: M3 standard for utility motion, emphasized for expressive moments.
- Where: easing tables
- For: ui, animation

### GF-D04-F03: Springs: position may overshoot slightly, color and opacity must not
- Evidence: start value
- Says: M3 spring tokens (damping ratio, stiffness): spatial fast 0.9/1400, default 0.9/700, slow 0.9/300; effects fast 1/3800, default 1/1600, slow 1/800. Fast is for small controls, default for partial screen, slow for full screen.
- When: Android component defaults; convert stiffness before using another spring solver.
- Where: Motion.md, spring tokens
- For: ui, animation

### GF-D04-F04: M3 duration ladder runs from 50 to 1000 ms in 50 to 100 ms steps
- Evidence: start value
- Says: Short 50-200, medium 250-400, long 450-600, extra long 700-1000 ms.
- When: Tween-based motion; springs have no fixed duration.
- Where: Motion.md, duration tokens
- For: ui

### GF-D04-F05: Motion starts where the input happened and never makes the user wait
- Evidence: taste
- Says: Respond at once from the touch point, keep transitions simple, do not move many items in conflicting directions.
- When: All UI.
- Where: M1 material motion
- For: ui

## Conflicts
- M1 and M3 curves differ; do not mix.
- The sources read say nothing on interrupting a running animation.

## Follow up
- m3.material.io motion pages in a browser, for interruption guidance
