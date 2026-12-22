## Audio (clip import, load types, mixer)

Overview: [Assets and memory](../rendering-engine/assets-memory.md).

- **Mono for 3D**: clips played by spatial AudioSources are authored mono or use Force To Mono; a stereo clip there doubles disk and memory and is downmixed at runtime for extra CPU. Keep stereo where Spatial Blend is partly 2D or Spread is above 0.
- **Source files**: import uncompressed WAV; an MP3/Vorbis source gets decompressed and recompressed at build (two lossy passes).
- **Sample rate**: set Sample Rate Setting to Optimize or Override; it applies to every format. Override 22,050 Hz on a 44.1 kHz stereo clip halved PCM and ADPCM and cut Vorbis (quality 100) by 64% (6000.7.1f1; Vorbis saves more on content above 11 kHz, less without it; MP3 not tested). Never above the source or output rate, except for clips played pitched down. **[mobile]** 22,050 Hz is enough, 44,100 Hz sparingly. **[PC]**/**[console]** 44,100 Hz. 48,000 Hz is excessive everywhere.
- **Codec**: **[mobile]** Vorbis for most sounds (MP3 for non-looping), ADPCM for short frequent sounds. **[PC]**/**[Xbox]** XMA (Microsoft suggests 8:1 to 15:1). **[PlayStation]** ATRAC9 (less CPU than Vorbis or MP3).
- **Load type by clip size**:
  - Small (< 200 KB; footsteps, gunshots, UI): Decompress On Load, or Compressed In Memory with ADPCM (fixed 3.5:1, cheap to decode).
  - Medium (≥ 200 KB; dialog, short music): Compressed In Memory if memory matters most, Decompress On Load if CPU does.
  - Large (> 350–400 KB; music, ambience, long dialog): Streaming. Streaming has about 200 KB overhead per clip, so never stream small clips.
  - Overlapping instances: Compressed In Memory decodes each playing instance, and each Streaming instance opens its own stream; a clip that often overlaps itself is cheaper as Decompress On Load (decoded once, shared). Merge streamed layers that always play together into one clip.
- **Load In Background**: for clips not needed immediately, so loading runs on another thread. Preload Audio Data loads clips before the scene starts at the cost of longer scene loads. Needed in a scene's first seconds: Preload on, Background off; early or often but not at once: both on; later, no precise timing: Preload off, Background on. Preload does nothing for Streaming; turn it off for rarely played clips. Main-thread clip loads show as `SoundManager.LoadFMODSound`.
- **Mute**: for a long mute, `Stop()` or disable the AudioSource, or Destroy it (unloads it), instead of setting volume to 0 or pausing, unless the player toggles it often. Paused and muted sources keep their per-frame `AudioSource.Update` and keep their mixer awake; muted ones also use audio-thread time.
- **AudioMixer**: SFX Reverb is one of the most expensive effects, and a reverb group plus a group sending to it costs CPU even when no AudioSource plays into them (DSP processes silent signals). Keep mixer groups few (many children under one parent are costly), and merge a parent that has a single child group into it.
- **Mixer suspension**: Unity suspends whole mixers only, and any playing source routed into one (muted or paused too) keeps it running. Route voiceover, UI or cutscene audio through their own mixers feeding the main one so they can suspend. Apply linear effects (EQ, filters, echo, reverb) once on a parent group; a wet level of -80 dB bypasses an effect.

Sources, voices, mixer thread, custom DSP: [Audio runtime costs](audio-runtime-costs.md). Sources: https://docs.unity.com/en-us/engine/6000.7/manual/audio/optimization
