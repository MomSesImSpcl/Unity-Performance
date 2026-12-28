# Audio runtime costs: sources, mixer thread, custom DSP

Import settings and load types: [Audio](audio.md). Starting, culling and seeking sources: [Audio main-thread costs](audio-main-thread.md).

## Mixer thread

- **DSP Buffer Size**: 256 (Best Latency), 512 (Good Latency), 1024 (Best Performance) samples, Unity's figures 5.3, 10.7 and 21.3 ms at 48 kHz; larger buffers absorb heavy mixes (fewer crackles) at the cost of latency.
- Mixer work scales with the output sample rate and the output channel count (Default Speaker Mode). Changing the speaker mode at runtime needs `AudioSettings.Reset`, which reloads all audio: only behind a loading screen.
- **Voices**: Max Real Voices (default 32) caps mixing; keep Virtualize Effects on so virtual voices skip effects. Max Virtual Voices (default 512): past it sounds drop and "Ran out of virtual channels" is logged, a costly warning itself.
- **Spatializers**: enable a spatializer plug-in only on near sources, plain panning for far ones. Audio Pitch Shifter: each +2 of Overlap doubles its CPU. An ambisonic decoder reserves 16 channels.
- **Audio Foundation** (Audio settings, 6.7): Enhanced moves device enumeration, device switches and `Microphone.Start`/`End` off the main thread; with explicit Output Channel Layout and Output Sampling Rate a device change no longer resets the audio engine. Device Native skips Enhanced's final resample and remix but brings the reset back.
- **Custom DSP**: an `IAudioEffect` (6.7) runs in the source's chain without the script call and buffer copies of `OnAudioFilterRead`; write its `Process` as Burst-compiled struct code. In either: no allocations, locks, logging or UnityEngine calls on the audio thread; write every output sample. Disable unused `OnAudioFilterRead` filters, above all on the AudioListener (runs with no audio playing).

## Runtime-created clips

- `DownloadHandlerAudioClip` decompresses fully by default: set `compressed` (decode CPU at playback) or `streamAudio`. Dispose the `UnityWebRequest` after taking a non-streamed clip. `AudioClip.Create` stores 32-bit samples. `Microphone.Start` allocates length x frequency at once: loop a short buffer. Destroy such clips yourself. **A restart of the audio system** (`AudioSettings.Reset`, some device changes) deletes the samples of clips made or changed in code, while `loadState` still says `Loaded`: make them again in `AudioSettings.OnAudioConfigurationChanged`. Clips from assets come back by themselves.

Source: https://docs.unity.com/en-us/engine/6000.7/manual/audio/optimization
