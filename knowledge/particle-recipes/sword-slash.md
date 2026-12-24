# Sword slashes, parries, dash trails and speed lines

ID: fx.slash. Family: combat/action. Keywords: melee sweep, cross slash, anime hit, blocking, dash, speed line. [Conventions](reading-recipes.md); suggested 1.5 m sweep, gameplay camera 5 m. Assets: crescent/ribbon mesh, directional mask, spark/star.

Hierarchy `Sweep/Arc,EdgeTrail,Contact,Sparks`. Mesh + shader for a designed crescent or sampled weapon ribbon for motion history; Shuriken for accents. Align to the weapon plane and contact normal; do not force the entire slash to billboard toward the camera.

Arc: 0.12–0.25 s duration, rapid reveal along U then erosion. Suggested opacity (0,0), (0.08,1), (0.5,0.8), (1,0); size/width peaks early then tapers. Palette white edge → element hue → transparent. Use Custom Data per-particle erosion only if the arc is rendered by particles.

Weapon trail: sample base/tip only during the active animation window; short 0.08–0.2 s history, width envelope head to tail. Clear on teleport, interruption and pool acquire; let detached tail finish. Contact: 1 short star + 6 directional sparks at hit time. Parry/block emphasizes contact flash and sharp outward spokes, not a full damage sweep.

Dash: world-space trailing ribbon plus sparse afterimage/speed streaks opposite motion; no particle simulation decides collision. Manga lines are screen/composition-aligned textures/meshes, not random radial sparks. Hit-stop needs deliberate scaled/unscaled time: contact can freeze while tails pause or continue according to project direction.

Minimal/low: one animated crescent, no trail history; medium includes accents; high samples richer sweep geometry and optional distortion. Trail bridging two attacks → clear history or separate pool instances. Rigid flat crescent → inspect timing and pivot before adding noise. [Trail construction](../particle-techniques/trails-ribbons.md), [quality](../particle-authoring/quality.md).

Sources: [slash discussion](https://realtimevfx.com/t/sword-slash-in-unity/11830), [Trails](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysTrailsModule.html).
