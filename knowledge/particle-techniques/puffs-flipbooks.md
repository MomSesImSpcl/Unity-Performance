# Smoke puffs, dust clouds and animated fire

Unity 6.7. Build volume from a few asymmetric silhouettes with distinct birth times, not many copies of one circular glow.

**Smoke puff**: alpha-blended irregular mask/flipbook, white Start Color, dark/grey lifetime colors, expanding PuffSize and Fade profiles. Start with low speed, then upward/side flow. Randomize rotation, size, lifetime and starting variant row within narrow ranges. Avoid rotating lit flipbook normal/light maps independently from their color frames.

**Dust cloud**: a fast outward hemisphere burst followed by drag and weak gravity; flatter initial shape, muted surface-matched color, short core puff and longer low-opacity tail. Add a few heavier debris pieces only if readable. Dust near feet should describe contact without covering the character.

**Flame**: directional tapered mask or ordered animated sheet, rising flow, hot base to dim tip, shrinking/eroding end. Separate luminous core from alpha smoke. Noise breaks up the silhouette but shouldn't dominate motion. Baked flipbooks give internal evolution; a static card that merely fades/rotates reads as a floating shape.

Keep atlas frame order, padding, mip behavior and material frame-blending streams consistent. Stagger continuous effects; start a one-shot explosion at its beginning, not a random frame. Distinct overlapping alpha cards can sort badly: inspect from several cameras. Higher-quality lighting can use lit smoke/six-way maps; minimal quality uses one or two authored cards. [Flipbooks](../particle-authoring/modules-flipbooks.md), [cost](../vfx/particle-system-cost.md).

Sources: [Texture Sheet Animation](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTexSheetAnimModule.html), [Noise](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysNoiseModule.html), [style guide](https://www.vfxapprentice.com/blog/creating-vfx-style-guides-for-games).
