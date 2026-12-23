# Fireworks with secondary starbursts

ID: fx.fireworks. Family: celebration. Keywords: rocket launch, starburst, crossette, spark shower. [Conventions](reading-recipes.md); suggested 5 m burst diameter, camera 15–25 m. Assets: spark/streak, smoke puff, optional ring/star meshes.

Parent shell rises with a thin World-space trail, lifetime chosen for its apex. Suggested launch speed 8 m/s and gravity modifier 1 gives apex around 0.82 s and height around 3.3 m under 9.81 m/s² gravity (derived ballistic approximation; tune scale). A gameplay/show timeline can trigger the burst at the designed instant instead of relying on collision.

Death or Manual sub-emitter: one burst of 30–60 small stars, Sphere Shape, speed 2–4 m/s, life 0.5–1.2 s, gravity/drag, short trails with fading width/alpha. White → palette hue → dim tail. Child Play On Awake off; no independent rate emission. Birth sub-emitter can leave rocket sparks; don't confuse its behavior with the death burst.

Optional delayed secondary crackle uses a capped sparse branch of small bursts. Account for parents × children × descendants, probability worst case and trail geometry. Avoid a true recursive emitter chain. Smoke puffs are lower contrast and outlive sparks; optional sound/light effects have separate owners/caps.

Minimal/low: launch line + one compact starburst, no child-of-child/trails; high: several intentionally timed color shapes and restrained smoke. Pool after all descendants/tails finish. Culling Mode Automatic keeps one-shots simulating offscreen; an explicit Pause stalls release. No starburst → inspect parent expiration, assigned child and single-burst rule. [Sub Emitters](../particle-authoring/modules-sub-emitters.md), [quality](../particle-authoring/quality.md).

Sources: [Sub Emitters](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysSubEmitModule.html), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html).
