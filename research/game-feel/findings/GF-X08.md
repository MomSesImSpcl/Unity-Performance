# GF-X08: Mobile haptics, Apple Human Interface Guidelines "Playing haptics" and Android haptics design principles and APIs, Apple 2024 and Google n.d.

- Source: https://developer.apple.com/design/human-interface-guidelines/playing-haptics ; https://developer.android.com/develop/ui/views/haptics/haptics-principles ; https://developer.android.com/develop/ui/views/haptics/haptics-apis
- Read: whole
- Kind: guideline
- Checked against the original: no

## Findings
### GF-X08-F01: One meaning per haptic pattern, used consistently with system meanings
- Evidence: practice
- Says: Use system patterns (success/warning/error, light to heavy impact, selection) for their documented meaning; never the same pattern for opposite outcomes.
- When: iOS; same principle on Android with action constants
- Where: Apple best practices; Android "be consistent"
- For: haptics, ui

### GF-X08-F02: Less is more: subtle for frequent events, stronger for important ones, short for discrete ones
- Evidence: practice
- Says: Scrolling or dragging ticks are very subtle, submission or impact stronger; overuse leads players to switch haptics off. Make haptics optional and keep the app complete without them.
- When: phones and tablets
- Where: both guides
- For: haptics, ui

### GF-X08-F03: A key-click haptic is 10 to 20 ms; better no haptic than a buzzy one for touch feedback
- Evidence: start value
- Says: Actuators may ring 20 to 50 ms after a 20 ms input ends. Long one-shot vibrations feel buzzy, so use predefined effects or action constants, not timed one-shots.
- When: Android; buzzy fallback is acceptable only to demand attention (calls, alarms)
- Where: Android principles, last section
- For: haptics

### GF-X08-F04: Android capability differs: without amplitude control every nonzero amplitude plays at full strength
- Evidence: practice
- Says: Check hasAmplitudeControl and drop or redesign graded effects when false. A startComposition() effect with one unsupported primitive plays nothing, so check arePrimitivesSupported. Action constants and predefined effects have platform fallbacks.
- When: native Android haptic plugins
- Where: Android APIs page
- For: haptics

### GF-X08-F05: Android action constants honour the user's touch feedback setting; custom vibration may not
- Evidence: practice
- Says: View.performHapticFeedback needs no permission and follows the system setting; VibrationEffect needs the VIBRATE permission and custom paths may need to check the setting themselves.
- When: Android
- Where: Android APIs page
- For: haptics, accessibility

### GF-X08-F06: Match haptics to animation and sound; strong vibration can disturb camera, gyroscope and microphone
- Evidence: practice
- Says: Intensity and sharpness follow the visual, timed with sound; out-of-sync haptics feel broken. Avoid vibrating during gyro aiming, camera or voice capture unless tested.
- When: mobile
- Where: Apple best practices; Android co-design
- For: haptics, input, audio, orchestration

## Conflicts
- None found.

## Follow up
- Apple "Playing haptics on game controllers"; Core Haptics.
