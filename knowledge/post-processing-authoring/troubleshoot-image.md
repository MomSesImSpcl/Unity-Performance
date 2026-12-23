# Diagnose color, geometry, edges and temporal artifacts

Unity 6.7. Render intermediate UV/depth/mask/normal/color views; compare a neutral pass-through before adding more effects. [Setup faults](troubleshoot-setup.md).

| Symptom | Inspect → correction |
| --- | --- |
| Washed-out image | Working/output domain, double gamma/tonemap, exposure, grade/LUT import; restore neutral reference before adding contrast |
| HDR clipped/oversaturated | Target format, early Saturate, tonemapper/gamut/output path and bright source values; inspect HDR/primary ramps |
| Color banding | Locate first damaged intermediate/LUT, compression/precision and final output quantization; final dithering cannot undo earlier clipping |
| Bloom on wrong objects | Threshold selects luminance, not identity; use emission/ID mask or owned separate source; inspect source before bloom |
| Upside-down/wrong region | Source UV scale/bias/orientation, target viewport and eye; don't apply a second projection divide |
| Wrong orthographic depth | Perspective-only conversion, raw/NDC/reversed-Z mismatch; use [projection-correct reconstruction](depth-world.md) |
| Resolution-dependent blur/lines | Offset units and actual input size, logical versus display grid; normalize filter/shape width in declared units |
| Outline noise/halos | Depth/normal decode, texture edges, thresholds, missing IDs, interpolation/filtering; inspect source neighborhood |
| Foreground pulled by distortion | Source contains foreground, invalid UVs, no rejection/overscan; fade/reject, acknowledge missing hidden data |
| Transparent objects wrong | Their color/depth/normals/motion may be absent at capture time; choose a different render path or explicit contribution |
| Ghosts/smears | History validity, vector sign/units/jitter, cuts, disocclusion and shared-camera histories; reset/reject before increasing blend |
| Distortion jitters | Random seed/time precision, event reprojection and changing resolution; stable bounded phase/coordinates |
| XR half-screen/one-eye faults | Texture dimension/slices, stereo matrices/UV helpers and viewport; macro presence is not device validation |

For dynamic resolution distinguish allocated texture size, active viewport, render size and output/upscaled size. History resize policy and pixel-width masks must follow the correct one. A blur kernel normalized for 1080p display pixels may be wrong on a quarter-resolution source.

Use a constant image for filter energy, an impulse for spread, colored corners for UVs, known-distance planes for depth, a gray/primary/HDR ramp for grading and a known frame sequence for history. A changed-pixel count or assigned property alone cannot establish correctness. [Validation](validation.md).

For performance diagnosis follow the existing [post-processing diagnosis](../post-processing/postfx-diagnosis.md), [sampling](../shaders/texture-sampling.md) and [grading](../post-processing/color-grading-tonemapping.md) topics; this table addresses visible construction faults.

Sources: existing post-processing findings, installed URP/core 17.7 source and [Unity custom-effect reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/with-volume).
