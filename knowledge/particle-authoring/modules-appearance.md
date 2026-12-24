# Color, size and rotation modules

Unity 6.7. Start properties provide birth values; lifetime and speed modules modify them. Test one modifier at a time when values appear ignored. [Curves and units](curves-gradients.md).

| Module / API handle | Properties, combination and use |
| --- | --- |
| Color over Lifetime / `colorOverLifetime` | Gradient across normalized age: hot white to orange to dark red, independent alpha keys. Start Color × lifetime color × material tint × texture; dark/zero factors cannot be recovered by another ordinary multiplier |
| Color by Speed / `colorBySpeed` | Color gradient and Speed Range; endpoints clamp outside the range. Fast sparks can be brighter; never encode damage authority in a cosmetic particle color |
| Size over Lifetime / `sizeOverLifetime` | Size curve; Separate Axes XYZ for stretch and squash. Multiplies Start Size: use larger birth size plus a 0–1 envelope. Expanding smoke with falling alpha suggests diffusion |
| Size by Speed / `sizeBySpeed` | Size curve, speed range and independent axes. Faster droplets stretch; Stretched Billboard also stretches, so combining both can over-lengthen them |
| Rotation over Lifetime / `rotationOverLifetime` | Angular Velocity with Separate Axes; random sign/range breaks repeated cards. For billboard spin use Z; mesh tumbling can need all axes |
| Rotation by Speed / `rotationBySpeed` | Speed Range maps angular velocity; useful for faster debris spinning more. Keep small drifting smoke slow rather than spinning every layer equally |

A curve multiplier is relative to the property's base, not necessarily meters or seconds. By Speed uses particle speed, unlike Lifetime by Emitter Speed. Inspector rotation rates are degrees/second. In C# the module curves (`startRotation`, `rotationOverLifetime`, `rotationBySpeed`) take radians, so convert with `Mathf.Deg2Rad`; `Particle.rotation`, `angularVelocity` and `EmitParams.rotation` are already degrees ([units](axes-units-defaults.md)). Renderer alignment may hide rotation on one axis; inspect a non-symmetric texture or mesh.

Avoid spending simulation and shader work on invisible tail particles: shorten lifetime and fade near death. Birth color randomization supplies variation, while an age gradient supplies evolution. For deterministic previews fix seeds and use bounded variation; identical lifetimes, sizes and spin create synchronized motion.

Applications: embers (color+size shrink), snow (slow Z spin), debris (3D rotation), cartoon smoke (fast expansion followed by erosion). [Troubleshooting](troubleshooting-visual.md).

Sources: [color lifetime](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysColorOverLifeModule.html), [color speed](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysColorBySpeedModule.html), [size lifetime](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysSizeOverLifeModule.html), [size speed](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysSizeBySpeedModule.html), [rotation lifetime](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRotOverLifeModule.html), [rotation speed](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysRotBySpeedModule.html).
