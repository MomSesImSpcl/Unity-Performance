# SPR1: Sprite glow, smooth pixel art, status looks, upright sprites, plants that swing back

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage. Tables: `numbers/sprite-shaders.md`, `numbers/upright-sprites.md`, `numbers/plants.md`. "Own calculation": a small script, no Unity.

## Findings

### SPR1-F01: A wide glow from coarse mips costs about half of 37 samples at full size, one from a baked texture little more than a plain sprite
- Conditions: 256 x 256 sprite with mips, glow 32 texels wide, trilinear reading. With 5 coarse samples the glow is blocky, with one it follows the texel grid.
- Evidence: `numbers/sprite-shaders.md`; pictures of all forms side by side.

### SPR1-F02: The baked glow lies in the right place behind the sprite
- Claim: same pivot, same scale, texture larger by the glow on each side.
- Conditions: SpriteRenderer. An `Image` stretches the sprite into its own rect (uGUI 2.7, `Image.GetDrawingDimensions`), so pivot and size of the RectTransform have to be set.
- Evidence: Editor test: bounds of the baked sprite against the bounds of the source; picture.

### SPR1-F03: One bilinear sample at a moved position gives flat texels with borders one screen pixel wide
- Conditions: size at least 1 screen pixel per texel (below that every sample lies near a border of a texel), Bilinear, padding of 1 texel in an atlas.
- Evidence: picture at 3.3 times the size beside plain Bilinear. Rotation not pictured.

### SPR1-F04: Many effects in one shader: a branch on the strength costs less than mixing by the strength
- Conditions: all strengths 0. While they stay 0 the driver of the measured card sometimes builds a special shader for these constants (seen in some runs only); a test should change them every frame.
- Evidence: `numbers/sprite-shaders.md`, "Eight effects in one shader".

### SPR1-F05: The hue formula is a rotation around the gray axis
- Claim: gray stays gray and the sum of the channels stays, no detour over HSV. The luminance does not: (0, 0, 4) turned by a third is (0, 4, 0), 2.86 instead of 0.29; (4, 0, 0) turned by half is (0, 2.67, 2.67) after negative values are cut.
- Evidence: Rodrigues' rotation formula with the axis (1, 1, 1) / sqrt(3); picture.

### SPR1-F06: The status looks
- Claim: colors, speeds and pattern sizes are starting values by eye.
- Evidence: pictures in the player probe on a shaded test sprite; no source.

### SPR1-F07: Upright sprites: the shadow of an unturned card shrinks with the cosine of the angle to the light, the turned one keeps its area
- Conditions: directional light 40 degrees high, 8 directions, normal and mirrored card.
- Evidence: geometry; player probe `spriteshadow`, rows `area`, compared with area of the picture / tan(height).

### SPR1-F08: Upright sprites: read at the pixel, the card shadows half of itself; read on the middle line in front, it does not
- Evidence: pictures `sprite_shadow_lights.png` and `sprite_shadow_shade.png`, columns 2 and 3.

### SPR1-F09: Upright sprites: URP sets `_LightDirection` (to the light) and `_LightPosition` for the shadow pass
- Evidence: URP 17.7 `ShadowCasterPass.hlsl`.

### SPR1-F10: Upright sprites: a graph can take the light from the view matrix of the shadow pass
- Evidence: probe rows `area view_matrix` and `check lamp from the view matrix`, with the same terms in the hand-written shader. The graph itself was not built.

### SPR1-F11: Upright sprites: batched SpriteRenderers lose their own place in the shader
- Evidence: picture `sprite_shadow_spriterenderer.png`.

### SPR1-F12: Upright sprites: a card that takes its direction from the camera needs the sign of its width
- Evidence: `GetOddNegativeScale` in the core shader library; probe row `area turned_mirrored`.

### SPR1-F13: Upright sprites: with the renderer feature Screen Space Shadows on, URP switches `_MAIN_LIGHT_SHADOWS` and `_MAIN_LIGHT_SHADOWS_CASCADE` off while it draws opaque objects
- Evidence: URP 17.7 `ScreenSpaceShadows.cs`; not pictured.

### SPR1-F14: Upright sprites: the macros for single pass instanced stereo are in the shaders
- Evidence: compiled only; not seen in a headset.

### SPR1-F15: Upright sprites: `SetShaderUserValue` is not saved
- Evidence: rule already in `knowledge/shader-authoring/runtime-control.md`.

### SPR1-F16: Plants in a side view: a ring of 256 cells gives the same bends as a table of all places
- Conditions: 3,000 steps, three walkers, one of them over the edge of the window, 6 jumps of up to 2,000 m, negative places.
- Evidence: player probe `plants`, row `ring against a table`.

### SPR1-F17: Plants in a side view: largest error of the spring 0.047 at 10 to 60 fps, 0.023 at 120, 0.012 at 240; swing past rest 0.45 against 0.44
- Conditions: stiffness 120, damping 0.25, let go at 1.
- Evidence: own calculation against the closed solution; probe rows `spring fps`.

### SPR1-F18: Plants in a side view: with the damping at the start of the step the held spring grows without end below 25 fps
- Conditions: stiffness 400, damping 1, one step per frame.
- Evidence: own calculation: grows at 24 fps, not at 25.

### SPR1-F19: Plants in a side view: a character that goes back to its pool lets the plants rise
- Evidence: probe row `pushes away, swings past rest, sleeps`, value `asleep_after_pooling`.

### SPR1-F20: Plants in a side view: the ring repeats after 256 x 0.125 m = 32 m
- Evidence: geometry: an orthographic view is 2 x size x aspect wide, 32 m at size 9 (16:9) and 6.86 (21:9).

### SPR1-F21: Plants in a side view: the cost does not depend on the number of plants on the C# side
- Evidence: the loop runs over the cells; probe rows `plants count`.

### SPR1-F22: Plants in a side view: without an outside source
- "Up to about 50 plants with a script each": judgement, to be checked against the row for 100.
