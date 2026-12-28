# GF-U02: Rumble, DualSense, mobile and XR haptics APIs, 2026

- Source: https://docs.unity3d.com/Packages/com.unity.inputsystem@6.7/manual/index.html (package com.unity.inputsystem 6.7.0, documentation and source); XR Interaction Toolkit 3.7.0; OpenXR Plugin 1.19.0; https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Handheld.Vibrate.html
- Read: gamepad haptics and PlayStation pages, rumble source, XRI haptic pages, OpenXR input haptics section
- Kind: official docs
- Checked against the original: yes, docs compared with package source

## Findings
### GF-U02-F01: Gamepad.SetMotorSpeeds(low, high) runs until you change it
- Evidence: engine
- Says: Values 0 to 1, left low frequency, right high frequency. There is no duration parameter: stop it yourself (unscaled timer), also when the object playing it is disabled or destroyed. Android alone stops about 10 s after the last call.
- When: all gamepad rumble
- Where: gamepad-haptics
- For: haptics

### GF-U02-F02: Pause, resume, reset are global on InputSystem
- Evidence: engine
- Says: PauseHaptics sends zero but remembers speeds, ResumeHaptics restores them, ResetHaptics clears them. Docs suggest pause on opening a menu. Time.timeScale = 0 is not mentioned as stopping rumble, so call them in the pause code.
- When: pause menus, cutscenes, scene changes
- Where: gamepad-haptics; InputSystem.PauseHaptics
- For: haptics, orchestration

### GF-U02-F03: Rumble on focus loss: docs do not say
- Evidence: engine
- Says: The package source contains no haptics call in its focus handling; pause or reset haptics in OnApplicationFocus/Pause rather than rely on the platform.
- When: desktop and mobile
- Where: InputManager focus handling (source)
- For: haptics

### GF-U02-F04: Rumble support depends on device and OS
- Evidence: engine
- Says: Documented: PS4/Xbox/Switch pads on their consoles (console packages), PS4 pads on Mac and Windows, Xbox pads on Windows, pads on Android (Unity 6000.6+; Android 11 or earlier may offer only on/off on one motor), pads on iOS/tvOS/visionOS (6000.7+; first call allocates and adds latency, released after 2 min idle). Web: no rumble for PlayStation pads.
- When: choosing fallbacks; never carry information by rumble alone
- Where: gamepad-haptics, gamepads-p
- For: haptics, accessibility

### GF-U02-F05: DualSense: rumble and light bar; no adaptive trigger or haptic-actuator API in the package
- Evidence: engine
- Says: DualSenseGamepadHID (desktop) overrides SetMotorSpeeds and SetLightBarColor; the package has no trigger effect API. The docs rumble list names PS4 but not PS5 pads on desktop, so verify on device. DualShock 4 drops one of two quick calls: use SetMotorSpeedsAndLightBarColor. Use the DualShockGamepad base class in cross-platform code.
- When: PlayStation pads
- Where: gamepads-p; DualShockGamepadHID source
- For: haptics

### GF-U02-F06: Handheld.Vibrate has no strength or duration control
- Evidence: engine
- Says: The OS decides the duration; use platform libraries for anything finer. The Input System rumble pages cover gamepads only; they name no phone vibration API.
- When: mobile: use native plugins for tap-like feedback
- Where: ScriptReference Handheld.Vibrate
- For: haptics

### GF-U02-F07: XR: play impulses through HapticImpulsePlayer or OpenXRInput.SendHapticImpulse
- Evidence: engine
- Says: XRI HapticImpulsePlayer has an amplitude multiplier; Simple Haptic Feedback takes amplitude 0 to 1, duration in seconds, frequency in Hz with 0 = device default. OpenXR binds an action of type Haptic and sends via OpenXRInput; impulses can be stopped.
- When: VR controllers; the amplitude multiplier is a natural user setting
- Where: xri haptic-impulse-player, simple-haptic-feedback; OpenXR input.md Haptics
- For: haptics, accessibility

### GF-U02-F08: XR comfort components: tunneling vignette and snap turn
- Evidence: engine
- Says: XRI TunnelingVignetteController has aperture size 0 to 1, feathering, ease in/out times and per-locomotion-provider triggers (Starter Assets sample); toggle the whole GameObject, not the component. SnapTurnProvider default turn is 45 degrees in code, with debounce and delay times.
- When: VR artificial locomotion
- Where: xri tunneling-vignette-controller, snap-turn-provider; SnapTurnProvider.cs
- For: camera, accessibility

## Conflicts
- gameaccessibilityguidelines suggests 30 degree snap turns; the XRI default is 45.

## Follow up
- Platform console packages for trigger effects.
