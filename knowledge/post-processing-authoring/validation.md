# Render, look, correct

Unity 6.7 / URP 17.7. Code that compiles and values in a profile prove nothing about the picture. Never report a look or an effect as checked without having looked at a render of it. If you cannot render, say so.

**Take the picture**
```csharp
// PostLook.cs from ../../templates in an Editor folder
Debug.Log(PostLook.Capture(Camera.main, volume, "Logs/look.png")); // left without, right with the Volume; also mean brightness, black, white
```
- Without an open Editor: a static Editor method that opens the scene and calls it: `Unity -batchmode -projectPath <project> -executeMethod MyLooks.Render -quit -logFile <log>`. Not with `-nographics`; not into `Temp`.
- Own capture script: camera target R16G16B16A16_SFloat, then `Graphics.Blit` into an sRGB texture for the PNG. An 8-bit target cuts off everything above 1 before bloom, so lamps look gray and nothing glows.
- Two or three places: a typical one, the darkest one, one toward the sky. For an event: start, peak, end.
- Motion Blur needs Play mode. Depth of Field, Lens Distortion and Panini show in the game camera, not in the Scene view.
- Effects with `_Time` need several pictures, or Play mode with `ScreenCapture.CaptureScreenshot`.

**Say what you see before you judge** ("gray-blue ruins, one pale yellow spot, hero nearly black"), then compare with the wish. Change the worst thing, one at a time, render again.

| Check | If not |
| --- | --- |
| The wish is recognizable at thumbnail size without the title | light, fog and the two colors are too weak: [visible steps](look-from-a-wish.md) |
| Left and right differ clearly | values below the visible step, Volume not active, HDR grading off: [set-up faults](troubleshoot-setup.md) |
| Hero, path and enemies stand out in gray | brightness of the background; fog behind them |
| Lamps and fire have a colored glow; neon and crystals a colored body | emission 1.5 to 2 for colored bodies, bloom tint: [glow](../post-processing-recipes/cinema-glow.md) |
| Shadows still show shapes; nearly black under 5 to 10 % (horror, noir: 30 %) | contrast down, ambient up |
| Nearly white under 2 % (snow, dream: 10 %) | sun or exposure down; tone mapper on |
| Hero sharp, blur only behind | focus distance |
| Sky without rings or bands | camera Dithering on, grain 0.15 |
| UI sharp and in its own colors | [camera and UI](camera-ui.md) |
| Different from the other looks of the project | change the light and the own trait |

**For an own shader also**
- Strength 0 gives exactly the picture without the effect; strength 1 is complete.
- No jump, no smear at the screen border, circles stay round in 21:9, right in portrait.
- Works when an Overlay camera is stacked; UI unchanged.
- Start, repeat during the effect, pause, camera cut and scene change leave nothing behind.
- A build, not only the Editor: shader included, effects not stripped: [runtime profiles](runtime-volumes.md).

Say in the report which places and moments you looked at, and what you did not test (phone, VR, HDR screen).
