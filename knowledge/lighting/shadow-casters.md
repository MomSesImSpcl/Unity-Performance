# Reduce shadow caster geometry and submission

Unity 6.7. Apply when shadow-map draw/vertex/alpha-test work dominates, not when receiver filtering is the bottleneck. Use pass counters and a capture to establish which.

Set Cast Shadows Off for objects whose shadow contributes no required cue. Use Shadows Only on a simpler proxy while the visible mesh stops casting; preserve contact footprint, silhouette and motion. Do not draw the visible and proxy shadows together. Match skinning/animation bounds and vertex deformation where they affect the silhouette. Off-screen objects may cast into visible receivers, so main-camera visibility alone is not a valid shadow cull test.

LODGroup shadow behavior, light-space culling and camera LOD decisions must be checked in the actual pass. A custom shadow LOD can use projected size/light distance, but needs hysteresis, conservative bounds and an authored transition. A proxy that saves vertices but adds a renderer/material/draw per object can lose on a CPU-bound scene. Reuse shared shadow materials/meshes and compatible batching; don't combine an entire level into one un-cullable caster.

Alpha-tested foliage needs the same cutout/deformation in ShadowCaster as the visible silhouette; depth-only alpha sampling still costs bandwidth and can hurt early-depth efficiency. Reduce subpixel leaf casters or use distant canopy proxies where acceptable. Two-sided casting may increase raster load. Skinned casters can require skinning for each relevant view/pass; measure bone/vertex work and bounds. Terrain shadow LOD/proxies must preserve hill silhouettes and holes; compare view-independent light-space errors at low sun.

For point lights, six potentially overlapping caster views are needed; a spot restricts work to its cone. Six faces is a geometric reason for cost, not a promise of exactly six times total frame time. Empty/cullable faces, geometry, receiver work and scheduling affect the measured ratio.

Verify shadow-only draw calls/triangles, alpha-test occupancy and CPU submission separately from main-camera counters. Sweep caster count/complexity at fixed light views. Test contact at the lowest LOD, low sun, mirrored views and character movement. [Atlas](shadow-atlas.md), [precision](shadow-bias-precision.md).

Sources: [Unity shadow performance](https://docs.unity.com/en-us/engine/6000.7/manual/lighting-overview/shadows/shadow-performance), [terrain shadow research](https://gpuopen.com/learn/optimizing-terrain-shadows/), [validation scope](../../research/lighting-shadow-performance/benchmarks.md).
