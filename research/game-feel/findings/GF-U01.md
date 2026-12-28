# GF-U01: Input System: reading, timing, interactions, dead zones, touch, 2026

- Source: https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html (package com.unity.inputsystem 6.7.0, documentation and source)
- Read: timing, interaction, processor, focus and touch pages; InputSettings, InputAction, dead zone processors
- Kind: official docs
- Checked against the original: yes, defaults and formulas compared with package source

## Findings
### GF-U01-F01: Read press/release edges in the loop that matches Update Mode
- Evidence: engine
- Says: Dynamic Update is the default: use WasPressedThisFrame/WasReleasedThisFrame in Update; in Fixed Update mode only in FixedUpdate. The other loop misses presses or sees them twice.
- When: all polling of buttons
- Where: timing-missed-duplicate-events
- For: input

### GF-U01-F02: Fixed Update mode adds latency; for least latency keep Dynamic Update and latch for physics
- Evidence: engine
- Says: Fixed mode processes only fully elapsed fixed steps, so input in a partial step waits for a later frame. Keep Dynamic, latch discrete presses in Update, consume and clear them in FixedUpdate; visual response may start in Update before physics follows.
- When: physics-driven characters where latency matters; if a few frames do not matter, Fixed mode is simpler
- Where: timing-optimize-fixed-update, timing-mixed-scenarios
- For: input, movement

### GF-U01-F03: Polling keeps one value per frame; callbacks keep every event
- Evidence: engine
- Says: Several on/off changes inside one frame and their order are invisible to polling. Events arrive before Update in order with backdated timestamps.
- When: low frame rates, very fast repeated input, input buffers that need order
- Where: timing-optimize-dynamic-update
- For: input, combat

### GF-U01-F04: WasPressedThisFrame ignores interactions; performed does not
- Evidence: engine
- Says: WasPressedThisFrame is true when actuation crosses the press point, even if a Hold or other interaction has not performed. WasPerformedThisFrame and performed follow the interaction. It also works on sticks (magnitude).
- When: immediate feedback on press before an interaction resolves (charge start)
- Where: InputAction.WasPressedThisFrame source remarks
- For: input, ui

### GF-U01-F05: Default timings: press point 0.5, release at 75 % of it, tap 0.2 s, slow tap 0.5 s, hold 0.4 s, multi-tap spacing 0.75 s
- Evidence: engine
- Says: InputSettings defaults. Release threshold 0.75 is a factor of the press point and applies to Press, Tap, MultiTap; Hold and SlowTap release at the press point itself.
- When: overridable per binding or project
- Where: InputSettings fields; built-in-interactions
- For: input

### GF-U01-F06: Each interaction decides how late performed fires
- Evidence: engine
- Says: Press: at press point (or on release with ReleaseOnly). Tap: on release, within duration. Hold: duration after crossing the press point. SlowTap: on release after duration. MultiTap: on the last release. So an action that must react instantly must not wait on Tap/SlowTap/MultiTap; use started for hold feedback.
- When: choosing interactions
- Where: built-in-interactions
- For: input, combat, ui

### GF-U01-F07: A Button action fires started as soon as the control leaves rest
- Evidence: engine
- Says: performed comes at the press point, canceled when it falls to the release threshold. A Value action performs on every change.
- When: analog triggers: started can be used for early anticipation
- Where: default-interactions
- For: input

### GF-U01-F08: Stick dead zone defaults are radial, 0.125 to 0.925, rescaled
- Evidence: engine
- Says: StickDeadzoneProcessor scales the magnitude and keeps direction: below min gives zero, above max gives length 1, between is linearly remapped. AxisDeadzoneProcessor does the same per axis keeping the sign. Do not add a second dead zone in code.
- When: gamepad sticks
- Where: InputSettings.defaultDeadzoneMin/Max; StickDeadzoneProcessor.Process
- For: input, movement, camera

### GF-U01-F09: Focus loss cancels held actions without triggering release
- Evidence: engine
- Says: Default background behavior Reset And Disable Non Background Devices soft-resets devices, so actions are canceled and release-triggered actions do not fire. The setting matters only with Run In Background.
- When: charge-and-release mechanics must handle canceled
- Where: background-behavior
- For: input

### GF-U01-F10: Touch: use EnhancedTouch for per-finger tracking
- Evidence: engine
- Says: EnhancedTouch.Touch gives active fingers and touches with Began, Moved, Stationary, Ended, Canceled and does not allocate managed memory; enable EnhancedTouchSupport. Handle Canceled like a release without the action.
- When: mobile gestures
- Where: touch-introduction
- For: input, ui

## Conflicts
- Input timing for physics differs from the common advice to move all input code into FixedUpdate.

## Follow up
- timing-input-events-queue page.
