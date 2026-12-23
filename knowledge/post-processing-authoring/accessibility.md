# Keep feedback readable and user-adjustable

Unity 6.7. Use post-processing to communicate a state without making that state depend solely on blur, hue, flashing or camera motion. This applies across genres and display sizes.

Expose meaningful user controls: motion blur, camera/screen distortion, chromatic aberration, vignette strength, grain and flash intensity as appropriate. A reduced-effects mode can retain a stable outline/icon/short color shift while reducing image motion and rapid contrast changes. Persist settings and apply them to both built-in and custom paths.

**Envelopes:** bounded attack/release, restrained peak, explicit cooldown/retrigger policy. A rapid repeated white flash can remain aggressive even at low per-event duration. Do not present an arbitrary frequency/intensity tuple as a universal accessibility guarantee. Use project testing and relevant accessibility guidance with representative players/devices.

**Readability checks:** grayscale/color-vision alternatives, important object contrast, text/UI sharpness, peripheral navigation, target acquisition, low-health/dark-scene visibility and small-screen output. Keep semantic colors recognizable through grades/thermal palettes; use shapes/icons/patterns as redundant cues.

**Camera comfort:** global warps/zoom/radial blur, horizon motion, full-screen oscillation and XR image shifts need deliberate restraint. Screen-space discomfort is not fixed solely by turning down Bloom. A local world effect, edge-only mask or UI overlay can preserve the intended signal with less image motion. [Camera/UI](camera-ui.md), [distortion](distortion.md).

**Gameplay:** hit stop/time slow can suspend scaled-time animation; use the intended clock so feedback can fade/rest. Fullscreen darkness/blur should not erase a necessary defensive input cue. Per-player effects and settings must remain isolated in split screen; a shared global Volume can violate that expectation.

Test each option at zero and maximum, alongside overlapping gameplay effects and menu transitions. Verify effects return to neutral after disable/re-enable, pooling, scene changes and camera cuts. Include actual players/artwork in acceptance; simple fixture screenshots only establish mechanism behavior. [Lifetimes](effect-lifecycles.md), [validation](validation.md).

Performance settings and comfort/readability settings can overlap, but are different product decisions. Reuse [existing platform guidance](../post-processing/postfx-platforms.md) for graphics constraints without inventing blanket device budgets.

Sources: [Unity effect reference](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/effect-list), [composition](composition.md). Numeric values elsewhere are labeled artistic starts, not medical/safety thresholds.
