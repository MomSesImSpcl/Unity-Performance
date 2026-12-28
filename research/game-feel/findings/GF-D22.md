# GF-D22: Haptics design principles, Android Developers, n.d.

- Source: https://developer.android.com/develop/ui/views/haptics/haptics-principles
- Read: whole
- Kind: official docs
- Checked against the original: yes, page text read

## Findings
### GF-D22-F01: Buzzy vibration is worse than none
- Evidence: practice
- Says: Prefer crisp predefined effects; for touch feedback choose no haptics over a long buzz. Legacy one-shot vibrations ring on weak actuators.
- When: Touch feedback; calls and notifications may buzz as fallback.
- Where: classifications, guidelines
- For: haptics

### GF-D22-F02: A key click is 10 to 20 ms of drive, plus 20 to 50 ms of actuator ringing
- Evidence: start value
- Says: Avoid raw one-shot timings for this; use action constants, which also give device fallbacks.
- When: Android.
- Where: legacy one-shot section
- For: haptics

### GF-D22-F03: Strength follows importance and inversely frequency
- Evidence: practice
- Says: Scrolling ticks very subtle, submitting stronger than a toggle; strength may ramp up toward a snap point. Same meaning, same effect everywhere.
- When: All apps and games.
- Where: guidelines
- For: haptics, ui

### GF-D22-F04: Design haptics with sound and animation together
- Evidence: practice
- Says: Out-of-sync haptics feel like a broken device. Rich effects need fallbacks.
- When: Always.
- Where: guidelines
- For: haptics, audio

## Conflicts
- None found.

## Follow up
- https://source.android.com/docs/core/interaction/haptics/haptics-ux-design
