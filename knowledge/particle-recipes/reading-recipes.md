# How to use particle recipes

All recipes target **Unity 6.7 (6000.7)**. VFX Graph alternatives target the **17.7** package family with a compatible renderer/device. Built-in Particle System variants need no VFX Graph package; use a material for the project's Built-in/URP/HDRP pipeline. Check 2D Renderer and UI separately. [Choose implementation](../particle-authoring/implementation.md).

**Evidence**: recipe settings are **suggested starting values**, written for composition and iteration. Linked documentation supports module behavior, not proof of the complete preset. A source-extracted setting must name its asset/revision; a tutorial value must name its demonstration/version; derived equations are labeled. Runtime/visual verification applies only to the exact cases in the [coverage report](../../research/particles/coverage.md), not automatically to every variation.

Unless a recipe overrides it: one world unit = 1 m, uniform scale, perspective gameplay camera 3–10 m away, a 1–2 m stylized/semi-realistic effect. Adjust for orthographic size, target resolution, exposure and project palette. A realistic variant needs suitable painted/baked art; procedural discs alone do not supply realistic smoke.

Shared setup: root coordinator with named child layers; white Start Color, pipeline-compatible unlit particle material consuming vertex color/alpha, no unintended rate emission for bursts, Play On Awake off, explicit loop/space/seed. Soft-disc/ring/streak textures may be generated with [procedural masks](../particle-techniques/procedural-masks.md). Use [curves](../particle-authoring/curves-gradients.md): Fade, Flash, PuffSize and PulseSize; linear key segments unless stated. A color sequence lists age/color keys; alpha is specified separately.

For every effect: [reset/replay/pool](../particle-authoring/lifecycle.md), scale and pause tests, [tier choices](../particle-authoring/quality.md), [visual](../particle-authoring/troubleshooting-visual.md) and [runtime diagnostics](../particle-authoring/troubleshooting-runtime.md). Minimal/low tiers keep timing and identity, medium uses the listed layers, high/cinematic adds justified detail. Never change gameplay outcomes with visual quality.

Sources: [Main](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysMainModule.html), [VFX Graph 17.7](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/index.html).
