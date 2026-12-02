## XR: Meta VR Glasses and Quest, quad views, subsampled layout [XR]

Open when targeting Meta VR Glasses or porting a Quest 2/3 project to them. Base checklist: [XR URP settings](xr-urp-untethered.md); foveation setup: [resolution and foveation](xr-resolution-foveation.md).

### Device facts that change tuning
- Larger on-chip GPU memory than Quest 3, so the tiled renderer splits a frame into fewer tiles. Per-eye 2412 x 2288, 37 pixels per degree (Quest 3: 25).
- Higher pixels per degree: UI placed near the screen edges on Quest may need moving toward the center.
- Refresh rates 72, 90 and 120 Hz, as on Quest 3.

### Pick a foveation technique
- Fixed foveated rendering (FFR) saves less on Meta VR Glasses than on Quest 3: re-evaluate it when porting.
- Choose between **gaze-based foveated rendering** and **Quad Views**; the book says to benchmark which wins for the project. Gaze-based is described as better than FFR because full resolution follows the gaze.
- **Quad Views** (OpenXR): full-resolution center, lower-resolution periphery per eye. Enable: XR Plug-in Management > OpenXR > Foveated Rendering feature > Foveated Rendering Method: Quad Views, with Single Pass Instanced / Multiview.
- The Meta Quest build profile lists Quad Views as most effective when GPU-bound, with better post-processing support than foveation (fixed center inset). It adds CPU cost: profile to see whether GPU gain outweighs it.
- Eye tracking permission and fallback: [XR hands and eyes](xr-hands-eyes-input.md).

### Subsampled layout
- OpenXR, Vulkan only. The GPU reads fewer samples from the low-resolution periphery of the eye texture: less memory bandwidth, shorter frame time with foveated rendering.
- With Application SpaceWarp on, benchmark total app plus compositor cost.

### Resolution and load
- Automatic viewport dynamic resolution needs Vulkan, a supported OpenXR provider and URP without compatibility mode.
- Combine dynamic resolution with Adaptive Performance (Basic provider, reports CPU/GPU use from the device) to hold the frame rate under load and raise quality when there is headroom.

### Shipping requirements
- IL2CPP backend and ARM64 (the Meta Quest build profile sets both). A 32-bit build is only for faster Editor iteration.

Sources: https://unity.com/resources/build-xr-with-unity-meta-xr (p7-8, p29-31, p33, p52-56)
