# Rain with ground splashes and wet surfaces

ID: fx.rain. Family: weather. Keywords: drizzle, downpour, wind rain, puddles, rain impact. [Conventions](reading-recipes.md); suggested 8×6×8 m camera-local volume, camera near ground, 1 m units. Assets: narrow drop streak, splash/ring sheet; optional wet-ground shader.

Hierarchy `Weather/Drops,NearSplashes,GroundMist`; move the emission volume with camera but keep live drops in World space. Box volume above/around camera. A Box emits along +Z, so use Start Speed 0 and Velocity over Lifetime Y -8 to -12 m/s in World space; lifetime 0.5–1 s, rate 150–350/s as a blockout suggestion. Stretched billboards, small width, muted alpha; Fade without making every drop a bright laser. Add a consistent sideways velocity for wind, only small Noise.

Near splash layer: Collision Planes for flat ground or selected World layers, low bounce and high lifetime loss; Collision sub-emitter single burst 2–4 short droplets plus optional 0.2–0.4 s surface ring. Orient to surface normal. For distant rain place independent surface splashes or shader ripples instead of testing every drop. Mask splash regions to exposed/wet surfaces; avoid indoor rain with roof/volume logic rather than expensive universal collisions.

Wet material: animated ripple normals masked by puddle coverage, darker/smoother ground. The inspected older tutorial uses a 3×3 ripple sheet; that is source-demonstrated texture layout, not a mandatory default. Ripples in the material clip to puddles better than arbitrary transparent discs.

Minimal: wetness/ripples and sparse drops. Low/mobile: camera-local streaks + independently placed splashes, no per-drop collisions. High: depth-aware weather/occlusion and richer mist. Keep bounds covering fast drops, clear/rebase when camera teleports. If rain follows camera like a curtain, inspect simulation space; if white bands fill the scene, reduce projected width/alpha. [Collision](../particle-authoring/modules-collision-triggers.md), [quality](../particle-authoring/quality.md).

Sources: [rain and puddles](https://danielilett.com/2020-05-19-tut5-7-urp-rain/), [Shape](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysShapeModule.html).
