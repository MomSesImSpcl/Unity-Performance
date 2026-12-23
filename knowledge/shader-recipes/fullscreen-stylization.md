# SRA-36: Screen style, distortion and feedback

Follow [conventions](conventions.md) and [fullscreen pass ownership](../shader-authoring/fullscreen.md). URP Fullscreen target/renderer pass or HDRP supported custom post-process; source color, optional depth/normals/object masks and actual input dimensions. Never read and write the same camera texture without a supported fetch path.

**Controls:** `_Strength` [0,1], `_PixelSize` pixels, `_Palette`/`_LUT`, `_Distortion` pixels/UV, `_Phase`, `_Center` normalized UV and `_Transition` [0,1]. Artistic start: 1-pixel distortion, subtle grain 0.02 in a declared signal range. Injection before/after tonemapping/UI changes meaning.

**Graph:** sample BlitSource/own input using Screen UV → effect branch → Lerp original/effect by Strength/mask → output. Pixelation/limited palettes follow [retro](retro.md); posterization quantizes declared linear/display values. CRT uses curvature-remapped UV, vignette/scanline/subpixel mask with resolution-aware filtering; VHS adds sparse row offsets/chroma shift/dropouts. Guard invalid UVs and avoid unresolved mask moire.

**HLSL distortion:** `uv'=center+(uv-center)*radialScale(r)` or noise/normal pixel offset divided by input dimensions. Chromatic aberration uses separately offset RGB samples, with explicit border policy. Underwater/heat distortion needs a region/depth mask; speed lines use radial angle/radius patterns; glitch row IDs use stable event seeds. [Screen mapping](../shader-techniques/screen-mapping.md).

**Feedback/vision:** damage uses vignette/flash/masked overlay; night vision applies a designed luminance palette/grain; thermal needs actual temperature/material/object data to claim heat, otherwise it is a false-color luminance effect; monochrome/selective color uses a mask. Fades/wipes evaluate a stable SDF/plane field with exact endpoints. Camera-based distortion needs actual matrices/depth when world-anchored.

Outlines/edge detection use [depth/normal/mask sources](outlines-selection.md). Bloom/grading/tone mapping should use supported volume systems when they meet the visual goal; [filter families](fullscreen-filtering.md) cover construction choices. UI may need exemption or later composition.

Low: one masked color transform; richer: separate data masks, filtered distortion and target-supported temporal treatment. Runtime drives volume/pass state and owns source/history resources. Verify injection point, HDR range, screen edges, camera stacking, render scale, orientation and XR eyes. A shifted eye/half-screen effect suggests incorrect stereo/scaled UV. [Existing verification](../shaders/shader-verification.md).

Sources: [Unity fullscreen](../authoring/shaders-urp-features.md), [Ilett post-processing](https://danielilett.com/2025-10-14-tut9-12-post-processing/).
