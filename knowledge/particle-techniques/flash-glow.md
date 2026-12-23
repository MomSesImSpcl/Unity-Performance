# Flash, glow, core, halo and pulse

Guidance for Unity 6.7. A readable luminous effect often needs a small sharp core, medium colored body and soft halo, with different intensity and timing. More bloom cannot replace the core silhouette. Start Color cannot exceed 1; brightness for bloom comes from the [material](../particle-authoring/urp-material-script.md).

**Flash**: one burst particle or mesh at contact. Suggested 0.05–0.1 s lifetime for a 1 m stylized impact; Flash alpha from [curves](../particle-authoring/curves-gradients.md), rapid size expansion then disappearance. Capture at multiple times so a low-frame-rate game does not miss the whole event. Optional point light has its own fade and cap.

**Core/halo**: use an alpha or emissive solid-looking core plus an additive soft disc/ring. Core remains legible on a bright background; halo suggests energy. Give halo a wider footprint and lower contrast; avoid multiple large overlapping cards. Align ground halos to the floor, not the camera, when they indicate area.

**Pulse/flicker**: drive a cached material property or particle size/emission curve. Smooth bounded oscillation `x = base + amplitude*sin(omega*t+phase)` is derived periodic motion; keep size/intensity nonnegative. Independent small phase offsets break synchronized lights. Flame flicker uses low-frequency irregular variation over a readable body, not rapid black/white full-screen flashes.

Variations: sharp star core for loot, colored halo for healing, narrow rim for a shield. Color cycling should stay in the project's palette. No real lighting is produced by emission alone; use supported lights/baked surroundings when necessary. Respect flash-reduction settings. [Materials](../particle-authoring/materials.md), [cost](../vfx/particle-system-cost.md).

Sources: [Color over Lifetime](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysColorOverLifeModule.html), [Lights](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysLightsModule.html), [VFX style guide](https://www.vfxapprentice.com/blog/creating-vfx-style-guides-for-games).
