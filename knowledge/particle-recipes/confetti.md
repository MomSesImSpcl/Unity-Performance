# Confetti, glitter and celebratory stars

ID: fx.confetti. Family: rewards/celebration. Keywords: paper burst, glitter, success, star pop. [Conventions](reading-recipes.md); suggested 2 m burst, camera 4–8 m. Assets: small quad/rectangle/star mesh or sprite, simple colored material. Can use generated geometry with no external textures.

Shuriken World-space burst, Cone/Hemisphere facing up, 40–80 particles, life 1–2.5 s, speed 2–4 m/s, gravity 0.4–0.8 and drag. Mesh render mode, size 0.03–0.08 m, 3D Rotation over Lifetime with bounded random signs; colorful birth palette, alpha holds until late then fades. Keep paper broad enough to read but not fill the whole screen. Unlit/flat-lit material, two-sided paper deliberately if needed.

Glitter = a few tiny star/core flashes over the paper, 0.1–0.3 s, not bloom on every fragment. A compact success pop can burst 6–12 stars for 0.4 s with PulseSize/Fade. Pixel variant uses stepped sprite frames instead of smoothly tumbling 3D paper.

Fire once from reward confirmation, separate from actual award logic. World decoration doesn't automatically sort inside an Overlay Canvas; see [UI collection](ui-collection.md). Pool only after the longest paper tails finish, and reset seeds/position on replay.

Minimal/low: 8–20 flat colored sprites and one pop, no collision/light; medium uses the burst above; high adds richer shapes and sparse collision near camera. No universal count guarantees performance: measure geometry, material and coverage. Flat paper moving in sync → vary spin, lifetime and speed; vanishing edges → inspect mesh faces and camera. [Quality](../particle-authoring/quality.md), [rotation](../particle-authoring/modules-appearance.md).

Sources: [Rotation](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRotOverLifeModule.html), [Renderer](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRendererModule.html).
