# Overdraw, draw order and debug views

GPU overview: [GPU load](gpu-load.md). Fill-rate and bandwidth causes: [Render bottleneck causes](render-bottleneck-causes.md).

- **Overdraw** means drawing the same pixel more than once. It lowers fill rate and costs extra memory bandwidth. Common causes: overlapping opaque or transparent geometry, complex shaders with several render passes, unoptimized particles, overlapping UI elements.
- **No single fix**: experiment with each cause on the target device and keep what the profile shows helps.
- **[BiRP]** Unity sorts by Rendering Mode and `renderQueue`. Each shader places an object in a queue, which usually decides draw order. The Opaque Geometry queue sorts front to back, the Transparent queue back to front.
- **[HDRP]** Order is set in three steps: group meshes by shared material, sort the groups by Material Priority, then sort inside each group by each Mesh Renderer's Priority.
- **Debug views**:
  - **[BiRP]** Scene view draw mode **Overdraw**: brighter pixels mean more objects drawn on top of each other, dark pixels mean less.
  - **[HDRP]** Window > Render Pipeline > Render Pipeline Debug > Rendering > Fullscreen Debug Mode > **TransparencyOverdraw**: a heatmap from blue (low) to white (critical number of transparency layers).
- Re-run the view after each change as a visual check that the overlap shrank.

Sources: https://unity.com/resources/console-pc-game-performance-optimization-unity-6 (p77-p80)
