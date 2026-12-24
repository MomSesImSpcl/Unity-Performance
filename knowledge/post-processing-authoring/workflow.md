# Create a look or an effect, step by step

Unity 6.7 / URP 17.7. For speed problems use the [post-processing performance pages](../post-processing/INDEX.md) instead.

1. **Look at the scene first**: take a picture of what is there. Which renderer (3D or 2D), perspective or orthographic, which profile is already active? [Setup](pipeline-setup.md).
2. **Name the goal in one sentence**: what should the player feel or notice, and what must stay visible?
3. **Take a recipe** that comes close: [looks and effects](../post-processing-recipes/INDEX.md). Nothing close: [from a wish to values](look-from-a-wish.md).
4. **Fix light, fog and materials before the grade.** Post cannot add light to a wall, give a silhouette or make a lamp glow that is not brighter than its surroundings.
5. **Use built-in overrides** where they can do it: [color](builtin-color-tools.md), [brightness](tone-exposure.md), [glow](builtin-bloom-flares.md), [lens](builtin-lens.md), [focus and motion](builtin-dof-motion.md).
6. **Own shader** only for what they cannot do: the [PostEffect template](renderer-volume.md) or a [full-screen graph](fullscreen-graph.md).
7. **Separate the layers**, one Volume each: base look (priority 0), place or weather (10), what happens to the player (100). A short event then never destroys the base look. [Volumes](volumes.md), [from code](runtime-volumes.md).
8. **Render, look, correct** until the [checklist](validation.md) passes. Two to four rounds are normal; the first values are never right.
9. **Try it in play**: event twice in a row, pause, camera cut, scene change. [Lifetimes](effect-lifecycles.md), [comfort and options](accessibility.md).

**Order in which URP works** (the order in the profile does not matter): Depth of Field → Motion Blur → Bloom → Lens Distortion → Chromatic Aberration → bloom is added → Vignette → Post Exposure → grading → Film Grain. Inside grading: White Balance, Contrast, Color Filter, Split Toning, Channel Mixer, Shadows Midtones Highlights, Lift Gamma Gain, hue curves, Saturation, RGB curves, tone mapper.

What follows from it:
- Post Exposure does not change what blooms; light and emission do.
- The vignette is graded too: Saturation -100 makes a red vignette gray.
- Grain comes last and keeps its strength.
- Saturation -100 removes the colors of Split Toning. For a tinted black and white image use the Channel Mixer: [film noir](../post-processing-recipes/style-cinematic.md).

**Do not**: stack bloom, grain, fringes, blur and vignette because each looks good alone; copy all weak values of a table; tune with the Scene view (several effects are missing there); call it done without a picture.
