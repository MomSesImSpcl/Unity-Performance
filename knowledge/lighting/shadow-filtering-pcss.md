# Contact-hardening shadows with PCSS

Custom-renderer/shader technique; URP 17.7 Soft Shadows quality is PCF, not an exposed PCSS switch. Apply when a light's apparent size and receiver/blocker separation must control softness.

PCSS has three stages: sample raw shadow depth to find blockers, estimate average blocker distance, then use a variable-radius PCF filter. In a parallel-plane approximation, with *linear positive light-space distances*, penumbra width is `lightWidth * max(receiver-blocker,0)/blocker`. Project world/light units into the correct UV scale; perspective spot and orthographic sun mappings differ. Never apply this formula directly to nonlinear or reversed hardware depth without conversion.

Original scalar core, not a complete shadow sampler:

```hlsl
float PenumbraWidth(float receiver, float blocker, float lightWidth)
{
    return lightWidth * max(receiver - blocker, 0.0) / max(blocker, 1e-5);
}
```

Guard *before* dividing by blocker count; zero blockers returns fully lit. Clamp search/filter footprints to valid projection/atlas borders; provide guard texels. Read raw depth with a non-comparison sampler for the blocker search, then use supported depth comparison sampling for PCF. The old NVIDIA paper's format/API advice is historical; choose a current raw-readable/comparison-compatible format on the target, not its D3D9 setup verbatim.

Cost is B raw blocker samples plus F comparison instructions per receiver query, with data-dependent early exits and bandwidth. For example B=16/F=16 is an experimental budget, not a required count or validated quality preset. Wide searches, mixed blockers and minification can produce halos, undersampling and incorrect average penumbras. Divergent early-outs can save fewer wave instructions than expected. Noise rotation plus temporal filtering needs depth/motion rejection and reset paths.

Use fixed low PCF when uniformly soft shadows are adequate; reserve expensive PCSS for important nearby lights/regions and fade between quality tiers coherently. A screen-space contact effect can supplement local detail but cannot provide off-screen occlusion.

Verify known blocker/receiver distances, zero/near-zero blockers, thin/multiple blockers, low sun, contact, atlas boundaries, disocclusion and moving lights. Compile and scalar checks do not establish production soft-shadow quality or a speedup.

Sources: [NVIDIA PCSS](https://developer.download.nvidia.com/whitepapers/2008/PCSS_Integration.pdf), [filtering findings](../../research/lighting-shadow-performance/findings.md).
