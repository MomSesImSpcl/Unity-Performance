# Magical card reveal, rarity border, upgrade and merge

ID: fx.card-reveal. Family: UI/rewards. Keywords: card activation, destruction, upgrade, merging, magical border. [Conventions](reading-recipes.md); suggested 300×420 logical UI pixel card or 0.5 m world card. Define Canvas mode/camera and reference resolution first. Assets: card silhouette mask, edge/rune texture, star and ring; mesh/sprite shader for reveal.

Hierarchy `Card/BackGlow,RevealMask,EdgeSweep,Stars`. Anticipation 0–0.25 s: compress/pulse the back glow. At reveal 0.25 s: flip/unmask the card, one short flash behind it, then 8–12 stars away from the border for 0.3–0.6 s. Color uses rarity palette with a separate border/shape cue. Fade/PulseSize profiles; keep text/art readable at peak brightness.

Edge sweep: animate a scalar progress around a UV border or a sampled ribbon, 0.4–0.8 s. Mask strictly outside/along the card edge; arbitrary full-card particles need not obey rounded corners or Canvas masks. Persistent magical border loops slowly, with sparse staggered glints rather than continuous flashing.

Upgrade: old border contracts, short central pulse, new border expands. Merge: two cards/motes travel to one target with one authoritative completion; destruction reverses reveal with erosion and outward fragments. [Disintegration](disintegration.md) shares threshold/mask methods. Do not reconstruct card state from particle collisions.

UI Images/meshes are adequate for a small reveal; use a verified Canvas particle adapter for dense decoration only if project dependencies allow it. Overlay Canvas requires compatible rendering/masking. Minimal/low: border pulse + a few Images; high: supported shader reveal and richer stars. Reset progress, sorting, tint and transform on reuse; avoid trailing particles from a previous card. [UI route](ui-collection.md), [quality](../particle-authoring/quality.md).

Sources: [UGUI particles](https://github.com/mob-sakai/ParticleEffectForUGUI), [Custom Data](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCustomDataModule.html), [timing](https://www.vfxapprentice.com/blog/the-soul-of-effects-what-is-timing-in-vfx).
