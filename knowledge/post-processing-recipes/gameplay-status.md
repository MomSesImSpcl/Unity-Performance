# PPA-10: Poison, frost, stun and altered perception

Follow [conventions](conventions.md). Goal: distinct bounded status feedback with redundant gameplay/UI cues. Inputs: player-local status intensity/time and optional lens/mask textures; depth/object data only when the design requires scene-local interaction.

**Controls:** `_Status` [0,1], `_Tint`, `_DistortionPixels`, `_BlurStrength`, `_EdgeMask`, `_Phase`, attack/recovery seconds. Artistic start: 1–2 pixel peripheral distortion and low tint/blur strength, then test readability. Do not stack every listed operation by default.

| State family | Construction / limit |
| --- | --- |
| Poison/toxic | Restrained palette shift + edge pattern/pulse; use icon/shape so color isn't the only cue |
| Burning/freezing | Warm ember edge or cold frost/crack mask; actual flames/ice on scene objects need particles/materials/geometry |
| Electrocution/stun | Short sparse edge arcs/contrast/tint envelope; rapid full-screen flashes are optional and user-adjustable |
| Blindness | Deliberate brightness/occlusion overlay with recovery envelope; retain required navigation/interface cues |
| Confusion/intoxication/hallucination | Bounded peripheral wave/UV distortion, optional limited double image/blur; avoid uncontrolled full-screen oscillation |
| Fear/sanity loss | Controlled vignette/desaturation/texture cue; scene lighting/audio/animation carry much of the effect |

**Graph:** source → optional [masked distortion](../post-processing-authoring/distortion.md)/filtered branch → Lerp original/processed by Status × EdgeMask; grade/tint in declared domain. HLSL uses the same masks and image branches. A BlurStrength property does not create a blur without a real filtered input. [Filter block](../post-processing-authoring/spatial-filters.md).

Runtime owns each status channel and one resolved visual output. Define priority/composition, pause/retrigger policy and exact recovery to base. “Restore previous values” must not overwrite a newer effect. [Lifecycle](../post-processing-authoring/effect-lifecycles.md). Per-player Volumes/materials/histories need separate ownership.

Low: dedicated Volume/UI mask/tint; richer: authored lens mask, short local distortion and scene-specific particles/material changes. Expose reduced-motion/flash intensity; keep effects distinguishable with UI/state icons.

Verify overlapping poison/frost/damage, status expiry, death/respawn, scene transition, text and bright/dark backgrounds. Inability to read a necessary threat is a design fault even if the shader math is correct. [Accessibility](../post-processing-authoring/accessibility.md), [existing per-pixel guidance](../post-processing/per-pixel-effects.md).

Sources: [Unity effect reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [composition](../post-processing-authoring/composition.md).
