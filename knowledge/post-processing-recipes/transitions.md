# PPA-20: Fades, wipes, reveals and captured-scene transitions

Follow [conventions](conventions.md). Goal: controlled transition between visual states/scenes. Inputs: current image and optionally owned old/new capture, reveal field/mask, exact progress [0,1] and intended UI inclusion. Match dimensions, color/output domain, alpha and orientation.

**Graph:** scalar reveal field f (directional dot, radial distance, circle/diamond SDF or linear noise) → threshold/soft width against Progress → mask → Lerp old/new (or image/fade color). HLSL same Lerp with explicit full-old/full-new endpoint branches. `clip(0)` survives and a normalized noise field can include exact 1, so a naïve threshold does not guarantee fully hidden endpoints.

**Controls:** `_Progress`, `_Feather` >0 field units, `_Direction`/`_Center`, `_FadeColor`, `_DistortionPixels`, `_LogicalSize` and `_DurationSeconds`. Artistic start: 0.3–0.6 s reveal with restrained feather; chosen timing belongs to game flow, not a universal preset.

Variations: fade black/white; directional wipe; radial/pie/iris/circular/diamond reveal; noise dissolve; pixelation/glitch/blur/zoom/distortion transition. Each richer branch needs its actual filtered/warped source, not a renamed scalar. Portal transitions may require a real destination camera/render texture and world clip/framing; a wipe through a destination picture is a lower route.

**Crossfade:** two valid images → `lerp(A,B,t)` in the declared compositing domain. Capturing an already-graded image and grading it again changes its look; choose capture/injection stage deliberately. Frozen background owns a capture until replaced/closed; keep new menu text out of old world capture. [Menu blur](menu-blur.md).

Runtime stages capture/readiness/scene change/progress/resource release with cancellation policy. A transition continuing at pause uses unscaled time. Stop input/hit targets according to product state, not just because alpha reached zero. Multiple cameras/players may require separate captures or a deliberate shared presentation layer.

Low route: UI overlay fade; richer: source-aware mask crossfade, blur/warp and staged real scene capture. Verify t=0/1, direction/center, scene load failure/cancel, resize, camera/viewport changes, transparent layers, sharp UI and resource cleanup. Smears/UV flips mean capture-domain/coordinate mismatch; remnants mean endpoint/coverage logic. [Existing capture setup](../authoring/cameras-stacking-capture.md).

Sources: [Full Screen Pass](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass), [simple iris/transition references](https://github.com/keijiro/SimplePostEffects).
