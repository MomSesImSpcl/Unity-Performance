## Web: textures, audio, video, mobile browsers [Web]

Open when importing textures, audio or video for a Unity Web build, or targeting mobile browsers. Build settings: [Web](web.md), memory and loading: [Web memory](web-memory-loading.md).

### Textures
- Desktop and mobile browsers support different formats. DXT for desktop and ASTC for mobile is the manual's example; ETC2 where ASTC is missing. A device without the chosen format gets a software fallback: more memory, possibly slower.
- Per texture: Web settings > Override For Web > an ASTC block size (4x4 to 12x12). Larger blocks give smaller, lower-quality textures; 8x8 is suggested for mobile download time, larger if still slow.
- Precedence: per-texture override, then Build Settings Texture Compression (stored in `Library`, not version control), then Player Settings.
- Dual build: build once per `WebGLTextureSubtarget` (DXT, ASTC), copy the ASTC `.data` into the desktop build, and in the Web template `index.html` load it when `WEBGL_compressed_texture_astc` exists.
- Smaller download: Crunch format for all compressed textures (Texture Importer).

### Mobile browsers
- Quality level Low or Very Low (fastest) gives a smaller build but changes visuals; check it.
- Compress audio (lower quality). Do not ship Development builds: they are not compressed or minified.

### Audio
- Web uses an internal Web Audio implementation: Scriptable Audio Pipeline is unsupported, Audio Mixer changes volume only, clips import as AAC.
- Load Type: **CompressedInMemory** (lower memory, higher latency) for music; **DecompressOnLoad** (more memory, lower latency) for effects and dialog. On iOS Silent Mode DecompressOnLoad clips are silent (WebKit issue): use CompressedInMemory for sounds that must play. To have a sound ready when a scene starts, load it in a temporary scene, then the target scene additively.
- Browsers block audio until the user clicks, touches or presses a key: add an interactive loading screen in the Web template.
- Looping glitches: the encoder can alter the first 1024 samples. Use WAV, add at least 1024 silent samples at the start, and move the `smpl` loop start after them.

### Video
- Assigned `VideoClip` assets are not supported: use the Video Player's URL option. No frame accuracy, no `captureFramerate` sync, and no drift correction (Safari limits).

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/texture-compression, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/web-optimization-mobile, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/building-distribution/distributionsize-codestripping, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/audio, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/webgl/develop/video
