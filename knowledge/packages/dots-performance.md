## DOTS and device performance

Open for ECS/DOTS, Burst-friendly math and collections, or thermal adaptation.

- [`com.unity.entities`](https://docs.unity3d.com/Packages/com.unity.entities@6.7/manual/index.html): Data-oriented Entity Component System (ECS) implementation, the core of DOTS.
- [`com.unity.entities.graphics`](https://docs.unity3d.com/Packages/com.unity.entities.graphics@6.7/manual/index.html): Gathers the data to draw ECS entities and passes it to Unity's existing rendering; not a render pipeline.
- [`com.unity.collections`](https://docs.unity3d.com/Packages/com.unity.collections@6.7/manual/index.html): Unmanaged data structures for use with the Job System and Burst compiler; from Unity 6.7 they live in an engine module (`UnityEngine.ManagedKernelModule`) and the package only forwards to it.
- [`com.unity.mathematics`](https://docs.unity.com/en-us/engine/6000.7/manual/scripting/programming-math/unity-mathematics): Shader-like vector and matrix math for Burst. Built into the Editor from Unity 6.5 (`Unity.Mathematics`, no package needed; package 1.4.0 is empty and the package docs stop at 1.3). API: [`Unity.Mathematics.math`](https://docs.unity.com/en-us/engine/6000.7/script-reference/unity/mathematics/math).
- [`com.unity.physics`](https://docs.unity3d.com/Packages/com.unity.physics@6.7/manual/index.html): DOTS-based deterministic rigid body simulation and spatial queries.
- [`com.unity.adaptiveperformance`](https://docs.unity3d.com/Packages/com.unity.adaptiveperformance@6.0/manual/index.html): Adjusts quality from real-time thermal and power state to avoid throttling; package now holds only samples and visual scripting nodes.
- [`com.unity.adaptiveperformance.google.android`](https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.google.android@6.0/manual/index.html): Provider that feeds Android thermal and performance-mode data to Adaptive Performance.
- [`com.unity.adaptiveperformance.apple`](https://docs.unity3d.com/Packages/com.unity.adaptiveperformance.apple@6.0/manual/index.html): Provider that feeds Apple device thermal state and performance mode to Adaptive Performance.
