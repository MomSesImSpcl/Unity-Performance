## Android: Vulkan pre-rotation, device filtering, large screens [Android]

Open when the project ships on Android with Vulkan or on foldables and large screens. Also open [Android runtime](android-runtime.md).

### Graphics
- **Framebuffer pre-rotation** (Vulkan): if the framebuffer differs from the device's native orientation, Android rotates it every frame, which can cost performance. Enable `PlayerSettings.vulkanEnablePreTransform` ("Apply display rotation during rendering"). Check shaders using `SV_Position` or `ddx`/`ddy` and native swapchain plug-ins.
- Some Vulkan devices run Unity apps poorly. Vulkan Device Filtering Assets allow or deny Vulkan and set graphics jobs modes per device; the manual recommends **Vulkan hardware profiles** instead.
- Foldables and large screens: App Category = Game exempts the app from the Android 16 resizing override. Detect changes with `AndroidApplication.onConfigurationChanged`. Non-resizable apps run in compatibility mode, where an OS restart prompt loses app state.

Sources: https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/graphics/vulkan-swapchain-pre-rotation, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/graphics/vulkanapi-graphics-jobs-configuration, https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/developing/optimization/large-screen-and-foldable-support
