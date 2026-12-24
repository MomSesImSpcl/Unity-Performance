# What was checked, and what was not

Unity 6000.7.1f1, URP 17.7, Windows, Direct3D 12, one desktop GPU, 1280 x 720, Editor in batch mode, half-float camera target. "Looked at" means that the rendered picture was opened and judged against the wish, not only measured.

## Looks: all 19 rendered and looked at
Scene: one courtyard with a brick wall and torches, towers, trees, a hero with a red cape, a dark enemy, a red glowing relic and cyan crystals. Per look: with its light from the game view and from a second place behind the enemy, and the grade alone without the `Scene` line.

- Every look differs clearly from the neutral picture and from the others, also with the grade alone; the light and fog of `Scene` make Toxic, Horror, Underwater, Desert and Dark fantasy much stronger.
- Corrected after looking: Toxic (far towers stood like green cutouts in front of a blue sky), Horror (almost half of the picture was black), Cozy and Desert (gray sky, brown wash), Cyberpunk (hero lost in the dark), Vibrant cartoon and High fantasy (red cape one flat pure red), Underwater (sky).
- The values fit this scene. Another scene has other light and colors: render, look, correct.

## Effects: all 17 shader blocks compiled, rendered and looked at
- At strength 0 and just above 0 the picture equals the one without the effect. Transitions at 1 cover the whole screen.
- Corrected after looking: frost (was square noise), glitch (as strong at 0.3 as at 1), damage (invisible at half strength), drops on the lens (cut off at cell borders).
- 2D Renderer with sprites and a stacked UI camera: one effect before and one after post-processing; the UI pixels stayed exactly the same.
- The echo of `temporal-art.md` ran with a fixed step of 1/60 s, not in Play mode.

## Measured
- **Brightness above 1 needs a half-float target.** A ball with emission 7 reached 1.00 in an 8-bit target and 7.02 in a half-float one; its glow was 0.05 against 21 of 255.
- Emission against color, in ACES, Neutral and AgX: the table in [cinema-glow.md](../../knowledge/post-processing-recipes/cinema-glow.md).
- One setting at a time: the table of visible steps in [look-from-a-wish.md](../../knowledge/post-processing-authoring/look-from-a-wish.md). Temperature -12 changes the picture as much as +25 (mean 9.1 and 8.9 of 255).
- `PostLook` run twice with the same sky factor gives the same sky.
- Which pages a request opens, looks or shaders: 28 fresh everyday requests, 23 went where expected, none opened both sides. The other five: three look requests opened nothing, one opened the particle pages, one unrelated request opened a shader page.

## Read in the source, not tried
Statements about URP order, defaults and limits come from the installed 17.7 source. The pages name the files.

## Not checked
- A player build, phones, consoles, VR, HDR monitors, other GPUs and graphics APIs, portrait and 21:9 pictures.
- Moving pictures: rhythm of glitches, pulses and flicker, fades of the pause look, Motion Blur, TAA.
- The short C# examples in the pages compile, but were not run in a game.
- HDRP and the Built-in Render Pipeline.
- Frame time of the effects.
