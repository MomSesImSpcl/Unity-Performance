# GF-U13: Cutscene signals and Volume blending for feedback, 2026

- Source: https://docs.unity3d.com/Packages/com.unity.timeline@6.7/manual/index.html (6.7.0); com.unity.render-pipelines.core 17.7.0 Volume source
- Read: signal footstep page, SignalEmitter and Volume source
- Kind: official docs
- Checked against the original: yes, against package source

## Findings
### GF-U13-F01: Timeline signals trigger feedback; check Retroactive and Emit Once
- Evidence: engine
- Says: Both off by default. Retroactive emits when playback starts past the marker; Emit Once emits only once across loops.
- When: cutscene sound, shake, rumble; skipping or looping
- Where: SignalEmitter.cs; signals workflow page
- For: orchestration, animation, audio

### GF-U13-F02: Fade post effects by animating Volume.weight
- Evidence: engine
- Says: weight 0 to 1 (default 1); priority decides between volumes of equal influence, higher wins; blendDistance is the outer distance for local blending, 0 = immediate; isGlobal default true. Keep a separate high-priority volume per effect (damage, low health) and drive its weight.
- When: screen feedback; respect flash limits (GF-X02)
- Where: Volume.cs
- For: camera, ui, orchestration

## Conflicts
- None found.

## Follow up
- Playables INotification / INotificationReceiver.
