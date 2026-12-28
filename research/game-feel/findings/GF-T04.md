# GF-T04: Math for Game Programmers: Fast and Funky 1D Nonlinear Transformations, Squirrel Eiserloh, 2015

- Source: https://www.gdcvault.com/play/1022142/Math-for-Game-Programmers-Fast ; slides listed at https://www.essentialmath.com/tutorial.htm
- Read: whole (automatic transcript)
- Kind: talk
- Checked against the original: GDC Vault listing (title, speaker, 2015). The slide archive was not downloaded; formulas were compared with third-party notes (christianjmills.com/posts/1d-nonlinear-transformations-for-games-notes) and by algebra. BounceClamp, Bezier and the fake-power weights are not confirmed by either.

## Findings
### GF-T04-F01: Shape the parameter t, not the thing being interpolated
- Evidence: practice
- Says: Any function of one float (movement, colour, spiral, AI score, damage curve) can be made non-linear by remapping t in 0..1 first, keeping f(0)=0 and f(1)=1. Range mappings already pass through 0..1, so the curve costs almost nothing there.
- When: Every time-driven or normalized value. Objects with different curves still arrive at the same time.
- Where: introduction
- For: animation, ui, camera

### GF-T04-F02: SmoothStart and SmoothStop by multiplication
- Evidence: practice
- Says: SmoothStartN(t) = t^N written as repeated multiplication; SmoothStopN(t) = 1 - (1 - t)^N. Higher N is more extreme. N=2 still stops with abrupt deceleration, N=3 ends acceleration at zero too, N=4 also jerk. Do not use a square root for the mirrored curve: wrong shape and slower.
- When: N is the lever for how hard the start or stop feels.
- Where: easing library section
- For: animation

### GF-T04-F03: Mix and crossfade build new curves, including SmoothStep
- Evidence: practice
- Says: Mix(a, b, w) = a + w * (b - a). Using t as the weight between SmoothStart2 and SmoothStop2 gives SmoothStep = 3t^2 - 2t^3. A constant 50/50 mix of those two is linear.
- When: Both ends should be soft.
- Where: mixing section
- For: animation

### GF-T04-F04: Fractional powers without Pow
- Evidence: practice
- Says: Blend integer powers: about 0.8 * t^2 + 0.2 * t^3 approximates t^2.2 within about 0.01 on 0..1 (weights and error checked by algebra here; the transcript states them in the opposite order). The speaker measured pow at about 10 times the cost of the multiplications on his machine.
- When: Feel curves and large particle counts, not where exact gamma is required. The cost ratio depends on CPU and compiler.
- Where: mixing section and questions
- For: animation, particles

### GF-T04-F05: Multiply curves to scale, arch and bell them
- Evidence: practice
- Says: t * f(t) eases f in, (1 - t) * f(t) eases it out. Arch2 = t * (1 - t) goes out and back (multiply by 4 for a peak of 1, derived). A bell with flat ends is 64 * t^3 * (1 - t)^3 (derived; the spoken "stop3 times start3" must mean the flipped term (1 - t)^3).
- When: Pulses, pops, hops and recoil that return to rest without a second tween.
- Where: scaling section
- For: animation, ui, combat

### GF-T04-F06: Bounce by folding out-of-range values back
- Evidence: practice
- Says: Absolute value bounces a curve off 0; applying it to 1 - f(t) and flipping back bounces off 1.
- When: Cheap bounce on any overshooting function.
- Where: bounce section
- For: animation, ui

### GF-T04-F07: Name curves by where they are soft, not ease-in or ease-out
- Evidence: taste
- Says: "Ease in/out" and "quad/cubic/quartic" are read inconsistently; SmoothStart, SmoothStop and a numeric order are unambiguous.
- When: Naming in code and talking with artists. Library names (DOTween, CSS) keep their own convention.
- Where: naming section
- For: animation

## Conflicts
- Linear alpha fade looks mostly done early, so linear in data is not linear to the eye; colour space affects this (not examined in the talk).

## Follow up
- GF-T01, GF-T02; the speaker's earlier curves and Bezier talk.
