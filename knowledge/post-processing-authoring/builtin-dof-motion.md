# Depth of Field and Motion Blur

Unity 6.7 / URP 17.7. How to use them for a picture: [focus recipes](../post-processing-recipes/cinema-optics.md), [speed](../post-processing-recipes/speed-impact.md). Cost: [performance](../post-processing/dof-motion-blur.md).

**Depth of Field**

| | Gaussian | Bokeh |
| --- | --- | --- |
| Blurs | only far things | near and far |
| Controls | Start, End in meters; Max Radius 0.5 to 1.5 | Focus Distance, Aperture 1 to 32, Focal Length 1 to 300 |
| Character | soft | round or polygon light spots |
| For | gameplay, wide scenes, weak devices | cutscene, dialog, photo mode |

- **More blur**: smaller aperture number, longer focal length, shorter focus distance. The default 50 mm f/5.6 shows nothing beyond 3 m; 85 mm f/2.8 blurs the background of a third-person shot with 7 to 12 pixels. Largest radius: 14 pixels at 1080p.
- Focal Length here is only for the blur; it does not change the view.
- Focus Distance is measured along the view direction to the plane of the subject, not to its feet or pivot.
- **Orthographic cameras: do not use it.** The depth is read as perspective; Bokeh blurs everything, Gaussian nothing.
- Glass, particles and sprites write no depth and get the blur of what is behind them. Fine for small things; for a big glass pane keep the focus behind it.
- Blade Count, Curvature and Rotation may not update while playing until radius or aspect changes: set them before the scene starts.
- Not visible in the Scene view.

**Motion Blur**
- **Camera Only**: blur when the camera turns. **Camera And Objects**: also moving things; needs motion vectors, not in the 2D Renderer.
- Start: Intensity 0.6, Quality Medium. Clamp 0.05 is the longest streak as a part of the screen width, but only in Camera Only; the other mode ignores it. Intensity 0.15 gives at most 9 pixels: nobody sees it.
- Only in Play mode and not in the Scene view. An edit-mode picture without blur is no fault.
- Vertex animation in a shader (wind, waves) needs its own motion vectors, or it stays sharp: Shader Graph option Additional Motion Vectors.
- First and third person with a mouse: 0.2 to 0.3 or off, and always an option in the settings.
- After a teleport or cut one frame may smear: set the intensity to 0 for that frame.
- Trails that stay for a while are something else: [trails and echoes](../post-processing-recipes/temporal-art.md).

**Which of the two for "speed"?** Neither alone. Field of view +8 to +12 and [zoom blur](../post-processing-recipes/speed-impact.md) read as speed; Motion Blur only makes it smooth.

Sources: URP 17.7 `DepthOfFieldBokehProcessPass.cs`, `BokehDepthOfField.shader`, `MotionBlurPostProcessPass.cs`, `CameraMotionBlur.shader`.
