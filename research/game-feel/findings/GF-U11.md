# GF-U11: Unity accessibility APIs: what 6.7 exposes and what it does not, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Accessibility.AccessibilitySettings.html and Accessibility pages
- Read: AccessibilitySettings, VisionUtility, AssistiveSupport index
- Kind: official docs
- Checked against the original: yes, against the 6000.7 offline docs

## Findings
### GF-U11-F01: AccessibilitySettings exists on Android and iOS only
- Evidence: engine
- Says: Read-only fontScale, isBoldTextEnabled, isClosedCaptioningEnabled, with change events. Use closed captioning state as the captions default.
- When: mobile
- Where: AccessibilitySettings
- For: accessibility, ui

### GF-U11-F02: No reduced-motion, reduce-flashing or haptics preference is exposed there
- Evidence: engine
- Says: AccessibilitySettings lists none, so games need their own shake, flash, motion and vibration options, or a native plugin to read the OS preference.
- When: all platforms
- Where: AccessibilitySettings members
- For: accessibility, camera, haptics

### GF-U11-F03: Screen reader support is AssistiveSupport with an accessibility node hierarchy
- Evidence: engine
- Says: isScreenReaderEnabled and notifications; UI is not announced automatically without nodes (unsure for UI Toolkit: check the accessibility manual).
- When: mobile and supported desktop
- Where: AssistiveSupport pages
- For: accessibility, ui

### GF-U11-F04: VisionUtility.GetColorBlindSafePalette builds distinguishable colors
- Evidence: engine
- Says: Fills an array within a luminance range (0.2 or higher minimum for dark backgrounds, 0.8 or lower maximum for light) for normal, deuteranopia, protanopia and tritanopia vision; returns how many are unambiguous and repeats beyond that. Still add shape or text.
- When: team and marker colors
- Where: VisionUtility
- For: accessibility, ui

## Conflicts
- Accessibility guidelines expect a motion setting; Unity offers no engine switch for it.

## Follow up
- Manual accessibility section.
