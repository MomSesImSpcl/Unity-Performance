# GF-D23: Playing haptics (Human Interface Guidelines), Apple, 2024

- Source: https://developer.apple.com/design/human-interface-guidelines/playing-haptics
- Read: whole
- Kind: guideline
- Checked against the original: yes, page text read

## Findings
### GF-D23-F01: One meaning per pattern, tied to a visible cause
- Evidence: practice
- Says: Use system patterns only in their documented meaning (success, warning, error, impact weights, selection); never reuse a failure pattern for success.
- When: Apple platforms and controllers.
- Where: best practices
- For: haptics, ui

### GF-D23-F02: Match intensity and sharpness to the animation and sound
- Evidence: practice
- Says: Haptics complement other channels; transient events are taps, continuous ones sustained; short ones suit most discrete events.
- When: Long rumble may suit gameplay, not utility UI.
- Where: best practices, custom haptics
- For: haptics, orchestration

### GF-D23-F03: Make haptics optional and keep them off sensors
- Evidence: practice
- Says: Players can turn them off and still play; vibration can disturb camera, gyroscope or microphone use.
- When: Always; gyro aiming especially.
- Where: best practices
- For: haptics, accessibility, input

### GF-D23-F04: Do not overuse
- Evidence: practice
- Says: What is good occasionally grows tiresome when frequent; test it.
- When: Frequent events.
- Where: best practices
- For: haptics

## Conflicts
- None found.

## Follow up
- WWDC19 session 810 (causality, harmony, utility), transcript not read
