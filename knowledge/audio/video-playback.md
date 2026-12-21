# Video playback (VideoPlayer)

Web needs URL sources: [Web assets and media](../platforms/web-assets-media.md).

- **Codec**: H.264 is the best natively hardware-decoded codec. H.265 compresses more but decodes in hardware only on supported devices (Windows needs the HEVC extensions). VP8 decodes in software on most platforms (hardware on Android and Web) and costs more than H.264.
- **Resolution**: hardware decoders cap it, many desktop decoders at 4K, mobile often at 2K or less; this bounds real-time panoramic video.
- **Alpha**: transcoding a video with per-pixel alpha packs alpha beside the colour and doubles the width (1280x720 becomes 2560x720), which can pass H.264's typical 4096x2304 limit; VP8 allows 16383 wide but its software path is slow at those sizes.
- **Spatial Quality** Low or Medium stores the video at about a quarter or half size and upscales: less storage, blurrier. Transcoding lengthens builds and can lower quality; for finer control encode outside Unity and turn Transcode off.
- **Render Texture target**: match the video resolution; Anti-aliasing None, `R8G8B8A8_UNORM`, no depth-stencil, no mipmaps (unless scaled on screen), Clamp, Point filtering, `anisoLevel = 0`.
- **Video Profiler module**: pre-buffered frames (up to 16 per clip), frames dropped, Total Video Memory (system memory). Skip On Drop skips ahead when playback falls behind the game clock.

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/video/sources/encoding-compatibility, https://docs.unity.com/en-us/engine/6000.7/manual/video/player/rendertexture, https://docs.unity.com/en-us/engine/6000.7/manual/video/profiler-video-profiler-module
