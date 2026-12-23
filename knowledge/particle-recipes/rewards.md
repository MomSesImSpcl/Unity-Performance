# Chest opening, loot beams, level-up and UI feedback

ID: fx.reward. Family: rewards/UI. Keywords: reward reveal, item rarity, achievement, selection, button, combo, progress bar. [Conventions](reading-recipes.md); suggested 1 m chest/reward display, camera 3–6 m. Assets: star/core, ring, vertical beam mesh, optional icons/confetti.

Hierarchy `Reveal/Anticipation,Flash,Beam,Stars,Ring`. Suggested timing: anticipation 0–0.3 s, reveal at 0.3 s, ring/stars 0.3–0.8 s, beam lingers 1–2 s. Animation opens chest; one event coordinates item presentation, sound and effects. Reward is granted by game state, not completion of a decorative particle.

Anticipation: small inward sparks and bounded pulse. Reveal: one 0.08 s flash, ring grows over 0.4 s, burst 8–16 stars with life 0.4–0.8 s, radial speed 0.5–1.5 m/s, PulseSize/Fade. Loot beam is a scrolling tapered mesh with lower alpha than the item; sparse rising motes, distinct rarity palette/shape. Level-up replaces chest with host-centered upward streaks and a clear ring.

Button/hover/selection: short local border pulse and 3–6 small accents; avoid hiding text. Failure can use a restrained inward collapse/shape cue; color alone is insufficient. Combo/score/progress accents are clamped to event rate and respect reduced-motion settings. UI variants need Canvas-compatible composition, not an ordinary world renderer under an Overlay Canvas.

Minimal/low: ring + star pop, no beam/refraction/light; high: richer mesh reveal and confetti. Pool on tail completion, reset rarity and animation state, handle cancellation/double-open. Item unreadable → lower beam/halo contrast; effect repeats per frame → trigger on state transition. [Card reveal](card-reveal.md), [UI collection](ui-collection.md), [quality](../particle-authoring/quality.md).

Sources: [Emission](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysEmissionModule.html), [timing](https://www.vfxapprentice.com/blog/the-soul-of-effects-what-is-timing-in-vfx).
