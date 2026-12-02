## XR: visionOS app types, PolySpatial conversion, input [XR]

Open when targeting Apple Vision Pro with Unity (Unity 2022 LTS-era book; check against the current manual). Basics: [XR](xr.md), [XR setup](xr-setup.md).

### App types
- Fully Immersive VR and Windowed apps render with Unity and Metal. MR (Bounded or Unbounded) is simulated by Unity but rendered by RealityKit through PolySpatial.
- Windowed: runs in the Shared Space; iPhone and iPad apps run this way. No AR data.
- Unbounded: its dimensions cannot be set; 1 Unity unit = 1 m; other Shared Space apps are hidden.
- Volume Camera can cull a layer mask; a larger size shows more of the scene. Mode comes from a Volume Camera Configuration asset.
- Play To Device ([XR setup](xr-setup.md)) is only for RealityKit (MR) apps; its host app runs in the simulator or on the device (TestFlight).

### What PolySpatial converts
- URP Lit, Simple Lit, Complex Lit and Shader Graph materials work in RealityKit (MaterialX is the exchange format; check the manual for unsupported nodes). Effects, unlit and occlusion materials are supported.
- Mesh Renderer and Skinned Mesh Renderer work in URP or Built-In; sprites are supported.
- Simple Particle Systems are translated; complex ones are baked to meshes; VFX Graph is unsupported in MR (render into a Render Texture).
- Non-rendering simulation (physics, animation, Timeline, pathfinding, MonoBehaviours) keeps working.

### Input
- Taps arrive as WorldTouch events with a 3D position (input colliders: [XR setup](xr-setup.md)). Pinch-hold starts a drag with move updates relative to the start point.
- In VR mode the counterpart `VisionOSSpatialPointerDevice` needs no colliders, so it lacks collider-related fields (`targetId`, `interactionPosition`).
- Hand tracking and AR data need user permission.
- Existing controller-based VR interactions must be redefined as tap or hand input.

Sources: https://unity.com/resources/create-virtual-mixed-reality-experiences-unity (p99-103, p108-112)
