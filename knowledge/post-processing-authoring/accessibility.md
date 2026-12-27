# Comfort, visibility, options

Unity 6.7. An effect must not be the only sign of something, and players must be able to switch off what makes them sick.

**Options to offer** (each a slider or switch, saved, applied at once)

| Option | Acts on |
| --- | --- |
| Screen shake, camera effects | shake, field of view kick, zoom blur, screen waves |
| Motion blur | Motion Blur intensity 0 |
| Flashes | exposure peaks, white flashes, lightning: 0 to 100 %; at 0 a steady color, an outline or a sound still says it |
| Lens effects | grain, fringes, distortion, lens dirt |
| Depth of field | in play; cutscenes may keep it |
| Damage effect strength | 40 to 100 %; never 0 without another sign |
| Brightness | Post Exposure -0.5 to +0.8, with a test picture |

Simple way: one component that multiplies the weights of the event Volumes by the option.

**Flashing**: at most three flashes in any second, counted over the whole screen, not longer than 5 s, and no saturated red flashing. One flash is a pair of changes: brighter and darker again, or the reverse. Limits of the guidelines, very small flashes and a gate in code: [flash limits](../game-feel/comfort-options.md#flash-limits-photosensitive-epilepsy). It is no medical guarantee. Lightning: one bright flash and a weak second one.

**Motion sickness**, worst first: slow waves over the whole screen, moving horizon, zoom blur during normal walking, field of view changes, motion blur at low frame rates. Safer: only the border changes, short (under 0.5 s), middle still. In VR: no screen distortion, no camera shake, no Depth of Field, no lens effects.

**Seen by everyone**
- Red and green look alike to about one in twelve men. Damage = red **and** dark **and** from the border; healing = light **and** upward. Enemies and clues in vision modes: outline shape or icon as well.
- Check in gray: Saturation -100. What you cannot find now, many players cannot find.
- Dark looks: the darkest walkable place needs shapes on a normal monitor in a lit room. Nearly black under 10 % of the picture in play.
- Text never lies on the raw picture: plate or outline.

**Long play**: grain above 0.4, permanent fringes, permanent vignette above 0.4 and constant pulsing tire. After two seconds bring a state effect down to half.

Test with somebody who did not make the effect: "what just happened?" If they do not know, more post does not help; add sound, animation or an icon.
