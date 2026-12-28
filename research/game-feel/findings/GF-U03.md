# GF-U03: Time scale, pause and unscaled time, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Time-timeScale.html and linked pages
- Read: Time.timeScale, fixedDeltaTime, time-scale manual pages, AnimatorUpdateMode, useUnscaledTime, DirectorUpdateMode, AudioListener.pause, AudioMixer.updateMode
- Kind: official docs
- Checked against the original: yes, against the 6000.7 offline docs

## Findings
### GF-U03-F01: At timeScale 0, Update still runs but FixedUpdate and WaitForSeconds do not
- Evidence: engine
- Says: deltaTime is 0, negative values are ignored, a change takes effect from the following frames. Hit stop timers must use WaitForSecondsRealtime or unscaled time, else they never end.
- When: pause and hit stop
- Where: Time.timeScale; time-handling-variations
- For: orchestration, combat

### GF-U03-F02: Slow motion does not shorten the fixed step by itself
- Evidence: engine
- Says: fixedDeltaTime is in game time: at timeScale 0.5 with 1 s steps, steps come every 2 real seconds. Scale fixedDeltaTime with timeScale only if physics must keep its real-time rate (costs more steps per game second). Otherwise rely on Rigidbody interpolation, since very low scales give rare physics updates.
- When: bullet time
- Where: Time.fixedDeltaTime, Time.timeScale
- For: orchestration, combat, movement

### GF-U03-F03: Animators keep running in pause only with AnimatorUpdateMode.UnscaledTime
- Evidence: engine
- Says: Normal follows Update (scaled), Fixed follows FixedUpdate and so freezes with it, UnscaledTime ignores timeScale. Use unscaled for UI and pause-screen animation.
- When: UI animators
- Where: ScriptReference AnimatorUpdateMode
- For: animation, ui

### GF-U03-F04: Particles need main.useUnscaledTime to play during pause
- Evidence: engine
- Says: Default uses scaled time.
- When: menu and hit-stop effects that must continue
- Where: ParticleSystem.MainModule.useUnscaledTime
- For: particles, ui

### GF-U03-F05: Audio does not pause with timeScale; use AudioListener.pause
- Evidence: engine
- Says: Pause freezes all sources and dspTime; new play requests start paused and scheduled sounds keep their remaining delay. Set ignoreListenerPause on menu sounds and music (script only, not serialized). The timeScale page documents no effect on pitch or playback.
- When: pause menu
- Where: AudioListener.pause, ignoreListenerPause
- For: audio, orchestration

### GF-U03-F06: Mixer snapshot transitions have their own update mode
- Evidence: engine
- Says: AudioMixer.updateMode Normal follows scaled time, UnscaledTime real time; set unscaled for pause-menu snapshot fades.
- When: snapshots used on pause
- Where: ScriptReference AudioMixer.updateMode
- For: audio

### GF-U03-F07: Timeline time source is PlayableDirector update mode
- Evidence: engine
- Says: GameTime stops with pause, UnscaledGameTime runs through it, DSPClock syncs to audio, Manual is driven by Evaluate (local bullet time).
- When: cutscenes, menu transitions
- Where: ScriptReference DirectorUpdateMode
- For: animation, audio, orchestration

### GF-U03-F08: Local hit stop can use Animator.speed instead of global timeScale
- Evidence: engine
- Says: Animator.speed scales one Animator (1 normal); negative values only with the recorder. It does not stop particles, audio or physics of that object.
- When: hit stop on attacker and target only
- Where: ScriptReference Animator.speed
- For: animation, combat

### GF-U03-F09: Cinemachine Brain has Ignore Time Scale; impulses have their own switch
- Evidence: engine
- Says: The Brain setting keeps blends and damping in real time. Impulse time is Time.time unless CinemachineImpulseManager.Instance.IgnoreTimeScale is set in code.
- When: camera during pause or slow motion
- Where: Cinemachine 6.7.0 CinemachineBrain docs; CinemachineImpulseManager source
- For: camera

## Conflicts
- The AnimatorUpdateMode page tells to set Animator.animatePhysics, which reads as outdated next to the update mode enum (unsure).

## Follow up
- managing-time-and-frame-rate manual page.
