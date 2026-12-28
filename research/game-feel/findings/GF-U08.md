# GF-U08: Audio playback: Random Container, scheduling, voices, ducking, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/Manual/AudioRandomContainer-UI.html and linked pages
- Read: Random Container pages, AudioSource API, mixer inspector, audio manager
- Kind: official docs
- Checked against the original: yes, against the 6000.7 offline docs

## Findings
### GF-U08-F01: Use an Audio Random Container for repeated sounds
- Evidence: engine
- Says: Volume and pitch randomization ranges, per-clip volume, modes Sequential, Shuffle (no repeat until all played), Random with Avoid Repeating Last. Trigger Manual advances one clip per AudioSource.Play; Automatic uses Pulse (steady, e.g. rifle) or Offset (gap after each clip), with loop by clips or cycles. No clip count limit is documented.
- When: footsteps, impacts, UI clicks
- Where: AudioRandomContainer pages
- For: audio

### GF-U08-F02: A container source ignores AudioSource.pitch
- Evidence: engine
- Says: Source pitch is ignored (warning outside 0.0001 to 3.0); a plain clip allows -3 to 3.
- When: pitch shifting in code
- Where: AudioSource.pitch
- For: audio

### GF-U08-F03: PlayOneShot overlaps, Play restarts
- Evidence: engine
- Says: PlayOneShot does not cancel clips already playing and takes a volume scale (above 1 may clip); Play restarts the clip on that source. PlayOneShot takes an AudioClip, so a container is played with Play.
- When: rapid repeated hits
- Where: PlayOneShot, Play, AudioRandomContainer-fundamentals
- For: audio

### GF-U08-F04: For sample-accurate timing use PlayScheduled on dspTime, 100 to 200 ms ahead
- Evidence: engine
- Says: Past times start as soon as possible. Play has no accurate timing; its delay parameter is deprecated.
- When: music sync, stitched loops, rhythm; not for reaction to input
- Where: PlayScheduled, AudioSettings.dspTime
- For: audio, orchestration

### GF-U08-F05: Beyond Max Real Voices sources go virtual by priority then volume
- Evidence: engine
- Says: priority 0 highest to 256 lowest; equal priority drops the quieter. Keep Max Virtual Voices above the number played. Set important cues to high priority.
- When: dense combat; no limit applies on Web
- Where: AudioSource.priority, class-AudioManager
- For: audio, combat

### GF-U08-F06: Duck with Send plus Duck Volume units
- Evidence: engine
- Says: Duck Volume is side-chain compression driven by signal sent from another group; it needs at least one Send.
- When: music or effects under dialogue and warnings
- Where: AudioMixerInspectors
- For: audio, orchestration

### GF-U08-F07: AudioMixer.SetFloat takes a parameter away from snapshots
- Evidence: engine
- Says: Parameter must be exposed; do not call it in Awake, use Start or later.
- When: volume sliders
- Where: AudioMixer.SetFloat
- For: audio, ui

### GF-U08-F08: spatialBlend 0 is 2D, 1 is full 3D
- Evidence: engine
- Says: Attenuation and doppler scale with it.
- When: UI and player sounds usually 2D, world cues 3D
- Where: AudioSource.spatialBlend
- For: audio

## Conflicts
- None found.

## Follow up
- Scripting API AudioSource.SetScheduledEndTime.
