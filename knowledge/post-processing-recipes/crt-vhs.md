# PPA-04: CRT, VHS, scanlines and RGB interference

Follow [conventions](conventions.md). Goal: designed display/analog-video cues. Choose low-resolution world source versus final output mask; CRT phosphors belong to display pixels while game pixels may use a lower logical resolution.

**Properties:** `_Curvature` >=0, `_ScanlineStrength` [0,1], `_MaskStrength`, `_RGBOffsetPixels`, `_NoiseStrength`, `_TrackingPhase`, `_Overscan`. Artistic start: all distortions zero, then scanline strength 0.1 and RGB shift below 1 output pixel. Tune at the intended resolution; these are not hardware emulation parameters.

**Graph:** normalized source UV → centered aspect-aware radial curvature → guarded sample UV → source sample. Output pixel coordinates drive scanline/subpixel masks → modulate image. Separate RGB UV offsets create chromatic separation; sparse row-band phase/noise offsets add VHS tracking. HLSL equivalent samples each channel and keeps the selected alpha/output-domain contract. [Distortion](../post-processing-authoring/distortion.md), [color math](../post-processing-authoring/color-math.md).

**CRT mask:** periodic display-grid stripes/dots need filtering/fade when unresolved; multiplying raw sharp RGB masks can reduce brightness and create moire. Preserve intended average luminance or compensate deliberately. Curvature/overscan loses edge data; choose a border policy. Optional persistence follows [owned history](../post-processing-authoring/temporal-history.md).

**VHS:** noisy horizontal tracking displacement, reduced chroma resolution, color bleed and sparse dropouts; it is not the same mechanism as CRT geometry/phosphors. Low-color retro game rendering is [another layer](pixel-palette.md). Apply text/UI either inside the simulated display deliberately or later for clarity.

Cyanilux's pinned Graph is a structural/README study: its fullscreen source can be Blit Source or an explicit low-res texture, with different camera ownership. Do not render the world twice merely to display the first capture. Runtime shader keyword toggles require the chosen variants in Player; don't universally replace every shader_feature with multi_compile without the project's inclusion strategy.

Low route: authored overlay + mild scanline/warp; richer: separated logical/display grids, chroma filtering and per-camera persistence. Expose user intensity/off options. Verify still/moving text, diagonal lines, aspect, tiny outputs, overscan edges, pause/cut and both logical/output resizes. [Existing per-pixel/platform guidance](../post-processing/per-pixel-effects.md).

Sources: [Cyanilux CRT](https://github.com/Cyanilux/URP_RetroCRTShader), [sample integration limits](../../research/post-processing-authoring/source-notes.md).
