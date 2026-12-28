# AUD1: Sounds from code, music on the bar, occlusion

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage; 48 kHz, DSP buffer 1,024. The probe records the finished mix with `OnAudioFilterRead`. "Own calculation": a small script, no Unity. Tables: `numbers/sounds-from-code.md`.

## Findings

### AUD1-F01: Sounds from code: cooldown, range, limit per cue with three steal rules, pool by priority and loudness, harmless old handles, no clip twice in a row, end time never before the real end
- Conditions: pools of 4 and 16 voices, pitch 0.5 to 2.
- Evidence: player probe `audio`, rows `audio check`.

### AUD1-F02: Sounds from code: a loop ends with its emitter, a cue without a clip and a listener that comes later do no harm, a player that was switched off starts clean
- Evidence: probe rows `audio check loop ends with its emitter`, `cue without a clip`, `no listener yet, off and on again`.

### AUD1-F03: Sounds from code: `isPlaying` is false for a paused source, also during `AudioListener.pause`
- Evidence: [AudioSource-isPlaying](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource-isPlaying.html); probe row `audio check change during AudioListener.pause`, value `isPlaying_in_pause`.

### AUD1-F04: Sounds from code: `AudioListener.pause` freezes `dspTime` and scheduled starts; `ignoreListenerPause` is set by code only and not serialized
- Evidence: [AudioListener-pause](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioListener-pause.html), [AudioSource-ignoreListenerPause](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource-ignoreListenerPause.html); probe row `audio check pause`.

### AUD1-F05: Sounds from code: `AudioMixer.SetFloat` not in `Awake`, `OnEnable`, `AfterSceneLoad`; returns false for an unknown name; takes the parameter away from snapshots
- Evidence: [Audio.AudioMixer.SetFloat](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Audio.AudioMixer.SetFloat.html). Not tested: no authored mixer in the probe.

### AUD1-F06: Sounds from code: snapshot transitions follow game time unless `updateMode` is `UnscaledTime`
- Evidence: [Audio.AudioMixer-updateMode](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Audio.AudioMixer-updateMode.html). Not tested.

### AUD1-F07: Sounds from code: linear crossfade of two different recordings is 3 dB low in the middle, the square root crossfade of the same recording 3 dB high
- Conditions: equal loudness, no correlation between the two in the first case.
- Evidence: own calculation, -3.01 and +3.01 dB.

### AUD1-F08: Sounds from code: `Stop()` cuts the wave, volume 0 is ramped
- Evidence: probe rows `audio click`.

### AUD1-F09: Sounds from code: a change of the output device restarts the audio system; old end times would block voices
- Evidence: [AudioSettings.OnAudioConfigurationChanged](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSettings.OnAudioConfigurationChanged.html) and the example of AudioSettings.Reset, which plays the source again; probe row `audio reset` with `AudioSettings.Reset` in place of a device.

### AUD1-F10: Sounds from code: clips made or changed by scripts are lost when the audio system restarts; clips from assets and mixers are loaded again; what played has to be started again. `loadState` of a lost clip still says `Loaded`
- Evidence: [class-AudioSettings](https://docs.unity3d.com/6000.7/Documentation/Manual/class-AudioSettings.html); probe row `audio generated_clip`: silent after `AudioSettings.Reset`, samples no longer readable, a clip made anew plays.

### AUD1-F11: Sounds from code: an Audio Random Container sets clips, volume and pitch at random
- Evidence: [AudioRandomContainer-UI](https://docs.unity3d.com/6000.7/Documentation/Manual/AudioRandomContainer-UI.html). That it has no limit of copies and no cooldown follows from the property table, which names none.

### AUD1-F12: Sounds from code: without an outside source
- Cooldown 0.05 s, 4 voices, 1 semitone, place of the listener in third person: design judgement, no source.

### AUD1-F13: Music and occlusion: a start time in the past plays at once and is not made up for
- Evidence: [AudioSource.PlayScheduled](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource.PlayScheduled.html).

### AUD1-F14: Music and occlusion: `SetScheduledEndTime` with overlapping clips hides the joints of block-based codecs
- Evidence: [AudioSource.SetScheduledEndTime](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioSource.SetScheduledEndTime.html).

### AUD1-F15: Music and occlusion: ADPCM is audible in music
- Evidence: [AudioFiles-compression](https://docs.unity3d.com/6000.7/Documentation/Manual/AudioFiles-compression.html).

### AUD1-F16: Music and occlusion: the change falls on the bar to the sample, layers stay in step, a wish during a change comes after it, a stinger falls on the beat
- Evidence: probe rows `audio check part changes on the bar`, `layers in step`, `a wish during a change`, `stinger on the beat`.

### AUD1-F17: Music and occlusion: the part that plays goes on when it is wished again; a change asked for during `AudioListener.pause` comes after it
- Evidence: probe rows `audio check the part that plays goes on`, `change during AudioListener.pause`, `music off and on again`.

### AUD1-F18: Music and occlusion: a `float` clock loses single samples after about four minutes
- Evidence: own calculation: from 256 s on the step of a 32-bit float is 1.46 samples at 48 kHz.

### AUD1-F19: Music and occlusion: `dspTime` moves in steps of one buffer
- Evidence: probe rows `audio dspTime step_ms` and `beat clock` (frames in which it stood still).

### AUD1-F20: Music and occlusion: `customCutoffCurve` and `cutoffFrequency` replace each other
- Evidence: [AudioLowPassFilter-customCutoffCurve](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AudioLowPassFilter-customCutoffCurve.html).

### AUD1-F21: Music and occlusion: without an outside source
- Cutoff 1,500 Hz, half volume, 0.15 s: design judgement.
