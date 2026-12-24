# Blur behind menus, panels and dialogs

Unity 6.7 / URP 17.7. The world steps back, the text steps forward. Darkening does more for the text than blur: do both.

## Paused
Without own shader: a global Volume, priority 200, weight 0 to 1 in 0.2 s of **unscaled** time. Perspective cameras only.
```csharp
look.Tone(ACES, exposure: -0.9f, temperature: -4, tint: 0, contrast: -6, saturation: -45);
look.Edges(0.3f, 0.6f);
look.Focus(0.1f, 300, 1); // everything beyond the lens is out of focus: the largest blur URP can do
```
- Keep the tone mapper of the game's own look in the `Tone` line; a different one makes the picture jump.
- The largest blur of Depth of Field is 14 pixels at 1080p. Softer than that needs an own blur: [blur routes and their cost](../post-processing/blur-backgrounds-ui.md).
- Orthographic or 2D camera: Depth of Field is wrong there. Use the own blur or only the dark grade.

| Case | Route |
| --- | --- |
| Pause menu, game stands still | blur once into a texture, show it as the menu's background image, switch the game camera off |
| Panel with frosted glass over a moving game | UI Toolkit [backdrop filter](../ui/ui-toolkit-filters-materials.md), or a small copy of the screen for the panel |
| Dialog in the game | only dim: exposure -0.6, saturation -20; the player wants to see the world |
| Inventory with a 3D figure | blur the world camera, figure on an Overlay camera |

**The menu must stay sharp**: Screen Space - Overlay canvases are drawn after post and stay sharp. Screen Space - Camera canvases on the same camera get blurred: move them to an Overlay camera with Post Processing off.

**Frosted glass** instead of plain blur: blur radius 8 to 14 pixels at 1080p, add 6 % white, a border line of 1 pixel at 20 % white, noise of 2 %. Dark mode: 40 % black instead of the white.

- Text hard to read over bright places: a dark plate at 40 to 60 % behind the text beats more blur.
- Menu opens with a delay: do not wait for the blur; fade it in behind the visible menu.
- Blur stays after closing: set the weight to exactly 0 and switch the camera back on in the same frame.
