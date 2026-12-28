# GF-U04: Documented latency controls: vSync, target frame rate, queued frames, audio buffer, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/QualitySettings-maxQueuedFrames.html and linked pages
- Read: property pages, class-AudioManager, standalone player settings
- Kind: official docs
- Checked against the original: yes, against the 6000.7 offline docs

## Findings
### GF-U04-F01: maxQueuedFrames trades throughput for input latency
- Evidence: engine
- Says: Default 2 on PC; a smaller value makes the CPU wait for the GPU and can lower frame rate. Honored by D3D11, D3D12 and Vulkan only.
- When: latency-critical PC games
- Where: QualitySettings.maxQueuedFrames
- For: input

### GF-U04-F02: vSyncCount overrides targetFrameRate; mobile ignores vSyncCount
- Evidence: engine
- Says: vSyncCount 0 to 4, default 1. targetFrameRate applies only with vSyncCount 0 (desktop, web), is software paced and can microstutter. Android and iOS use targetFrameRate. VR ignores both.
- When: frame pacing and latency settings
- Where: QualitySettings.vSyncCount, Application.targetFrameRate
- For: input, camera

### GF-U04-F03: Windows D3D11 flip model removes one frame of latency in borderless fullscreen
- Evidence: engine
- Says: Unity player setting useFlipModelSwapchain; Independent Flip then applies. Vulkan swapchain buffer count 2 may help latency on some platforms; default 3.
- When: Windows builds
- Where: PlayerSettings standalone manual
- For: input

### GF-U04-F04: There is no manual page on end-to-end input latency
- Evidence: engine
- Says: Docs do not say how many frames a given setup takes; measure on hardware.
- When: all platforms
- Where: search of the 6000.7 manual
- For: input, evaluation

### GF-U04-F05: Audio latency is set by DSP Buffer Size
- Evidence: engine
- Says: Project Settings Audio: Best Latency, Good Latency, Best Performance. AudioConfiguration.dspBufferSize is one buffer; more buffers and the platform add on top. AudioSettings.Reset changes it at run time.
- When: rhythm and tight hit sounds
- Where: class-AudioManager, AudioConfiguration.dspBufferSize
- For: audio, input

## Conflicts
- None found.

## Follow up
- Input System timing pages (GF-U01).
