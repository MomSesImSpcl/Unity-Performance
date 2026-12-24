# Audio Profiler and clip memory

Import settings and codec choice: [Audio](audio.md).

## Read the Audio Profiler module

- **DSP CPU**: mixing, effects, and decoding of Compressed In Memory clips; excludes Decompress On Load clips decoded with Load In Background.
- **Streaming CPU**: CPU used to stream audio.
- **Sample Sound Memory**: decompressed data of Decompress On Load clips. Unity pools it: it grows until saturation over the run, is reused, and cannot be compacted at runtime.
- **Streaming File / Decode Memory**: compressed read buffer and decoded buffer of Streaming clips.
- **Counts**: total, playing and paused sources, clip count, and Audio Voices (FMOD channels in use).
- **Detailed view**: `Virtual = YES`: Max Real Voice Count (Audio Project Settings, default 32) suspended it for sounds with higher audibility or priority. Audibility = source volume plus mixer attenuation. Plays helps debug logic errors where a clip is never used. OneShot = played by `PlayOneShot()`, Looped = played by `Play()`. 3D = distance attenuation and directional panning.
- Paused and muted sources still get a per-frame main-thread update (`AudioSource.Update`), and muted ones also use audio-thread time: `Stop()` or disable idle sources ([main-thread costs](audio-main-thread.md)). `Mute` on the AudioSource keeps the track playing, only inaudible.
- The module omits main-thread audio work (clip loads, source starts): filter the CPU Usage Hierarchy for `audio`, `sound` or `fmod`, and switch its thread selector to the audio threads for mixer work.
- Views: Simple view gives per-frame totals; Detailed > Groups shows the mixer bus hierarchy; Channels and Groups shows playing sounds beside it.

## Decompressed size and loading

- **Decompress On Load**: Vorbis grows about 10x in memory when decompressed, ADPCM about 3.5x. Avoid for large files.
- **Compressed In Memory**: slight overhead, most with Vorbis; decoding runs on the mixer thread (shows as DSP CPU). Use it only where Decompress On Load costs too much memory.
- **Streaming**: decoding runs on a separate streaming thread (shows as Streaming CPU). Per-clip overhead: [Audio](audio.md).
- **[web]** In Chromium browsers Compressed In Memory falls back to Decompress On Load (Chromium memory leak).
- **Load In Background** is off by default; Play requests wait until the clip finishes loading. Check `AudioClip.loadState`.
- **Preload Audio Data** off: Play or PlayOneShot loads the clip on demand, which can delay a large clip. Manage it by hand with `clip.LoadAudioData()` before playback and `clip.UnloadAudioData()` when done.
- **Priority**: 0 is most important, 256 least, default 128. Give music 0 so it is not swapped out when voices run out.
- **Force To Mono** downmixes before packing, so the clip is quieter, then peak-normalizes (Normalize applies only with Force To Mono).
- **Quality** (Vorbis/MP3 only): start high, lower until the loss is audible, raise slightly. Sample Rate options apply to every format ([Audio](audio.md)). A PCM conversion of an MP3 can exceed 100% of the source size.
- Tracker modules (.mod .it .s3m .xm): Compressed In Memory; Decompress On Load unpacks the whole song.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/audio/profiler, https://docs.unity.com/en-us/engine/6000.7/manual/audio/reference/class-audio-clip, https://docs.unity.com/en-us/engine/6000.7/manual/audio/reference/class-audio-source/source-reference, https://docs.unity.com/en-us/engine/6000.7/manual/audio/files/compression
