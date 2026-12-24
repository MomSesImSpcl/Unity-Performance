# Findings errata

Corrections found by the topic reviewers against the 17.7 source. The topics follow these; the findings files stay as the agents wrote them.

| Finding | Says | Correct (evidence) |
| :------ | :--- | :----------------- |
| DMR-F07, FLT | SSR preset "Fastest" | enum `PerformancePreset.Fast`, shown by EnumPopup as Fast; only a source comment says Fastest |
| DMR-F11 | HDRP DoF resolution Quarter or Half | also Full; new assets default High to Full (`DepthOfField.cs`, `GlobalPostProcessingQualitySettings.cs`) |
| FLT-F21 | groupshared halo overhead 2.25x at tile 8, radius 4 | 4x ((8+2*4)^2 / 8^2) |
| URS-F03 | Uber worst case 13 fetches | 14 (the listed taps sum to 14) |
| PRF-F01 | LUT pass `ColorGradingLUT` | pass "Blit Color LUT"; `ColorGradingLUT` is an inner marker |
| PRF-F01 | the top `Bloom`, `BokehDepthOfField`, `StpTaa` and `UberPostProcess` markers carry GPU time; only sub-stages lack it | no Render Graph pass sampler of URP post returned GPU time in a 17.7 Development player on D3D12; only scopes opened on a command buffer did (PRB-F07, measured) |
| FLT-F26/F27, DMR | SSAO Downsample paired with the bilateral blur | GTAO forces bilateral blur (`GTAOPass.cs`); in SSAO mode Low and Medium pair Downsample with Kawase or Gaussian |
| UDC-F21 | manual: Bloom Intensity 0 hides flares | source (`PostProcess.cs:184`) runs Bloom for Screen Space Lens Flare |
