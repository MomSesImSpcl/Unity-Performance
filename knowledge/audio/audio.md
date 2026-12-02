## Audio (clip import, load types, mixer)

Overview: [Assets and memory](../rendering-engine/assets-memory.md).

- **Mono for 3D**: clips played by spatial AudioSources are authored mono or use Force To Mono; a stereo clip there doubles disk and memory and is downmixed at runtime for extra CPU.
- **Source files**: import uncompressed WAV; an MP3/Vorbis source gets decompressed and recompressed at build (two lossy passes).
- **Sample rate** (PCM and ADPCM clips only; no effect on Vorbis or MP3): set Sample Rate Setting to Optimize or Override. **[mobile]** 22,050 Hz is enough, 44,100 Hz sparingly. **[PC]**/**[console]** 44,100 Hz. 48,000 Hz is excessive everywhere.
- **Codec**: **[mobile]** Vorbis for most sounds (MP3 for non-looping), ADPCM for short frequent sounds. **[PC]**/**[Xbox]** XMA (Microsoft suggests 8:1 to 15:1). **[PlayStation]** ATRAC9 (less CPU than Vorbis or MP3).
- **Load type by clip size**:
  - Small (< 200 KB; footsteps, gunshots, UI): Decompress On Load, or Compressed In Memory with ADPCM (fixed 3.5:1, cheap to decode).
  - Medium (≥ 200 KB; dialog, short music): Compressed In Memory if memory matters most, Decompress On Load if CPU does.
  - Large (> 350–400 KB; music, ambience, long dialog): Streaming. Streaming has about 200 KB overhead per clip, so never stream small clips.
- **Load In Background**: for clips not needed immediately, so loading runs on another thread. Preload Audio Data loads clips before the scene starts at the cost of longer scene loads.
- **Mute**: for a long mute, Destroy the AudioSource (unloads it) instead of setting volume to 0, unless the player toggles it often.
- **AudioMixer**: SFX Reverb is one of the most expensive effects, and a reverb group plus a group sending to it costs CPU even when no AudioSource plays into them (DSP processes silent signals). Keep mixer groups few (many children under one parent are costly), and merge a parent that has a single child group into it.
