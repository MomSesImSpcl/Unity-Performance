# Post-processing for 2D and orthographic games

Unity 6.7 / URP 17.7. A 2D game can use a 2D or Universal Renderer; establish which. Orthographic projection and SpriteRenderer are separate properties. Volumes still use 3D colliders/trigger space, even when gameplay physics is 2D.

**Setup:** enable camera Post Processing **and Renderer2D Data post-processing inclusion/data**, select Volume mask/layer and add a base profile. Bare CreateInstance<Renderer2DData> leaves its post data null; use the supported Editor creation/toggle or a version-checked Editor generator. Bloom needs appropriate sprite emission/HDR output. Unlit sprites may lack 3D normals/motion. Sprite alpha/sorting remains a renderer contract.

**Projection:** perspective eye depth formulas involving reciprocal Z do not universally linearize orthographic depth. Use a versioned orthographic-aware conversion or reconstruct world/view position through the correct inverse view-projection and API depth convention. [Depth/world](depth-world.md). Rays vary in origin and share a direction; treating them as one perspective pinhole bends fog/scanner distances.

**Pixel art:** choose logical resolution, pixels-per-unit, camera pixel alignment, render scale, upscale filtering and final output resolution as one contract. Apply pixel/palette/dither before nearest upscale when patterns should align to logical pixels; apply display CRT masks at output resolution when they represent the display. Fractional camera movement/resizing can shimmer even with Point-filtered textures. [Pixel recipe](../post-processing-recipes/pixel-palette.md).

**Effect choice:** color grades/vignette/grain can work without depth; selective masks/classification require an explicit source; DoF in a layered orthographic scene is often a designed depth/mask blur rather than a photographic lens simulation. A universal 3D SSAO/SSR setup is not automatically supported in the 2D Renderer. [Existing 2D platform constraints](../post-processing/postfx-platforms.md).

UI after the world can remain sharp and ungraded; world labels may intentionally inherit the grade. A pause capture must include the intended world layers and exclude menu text. Sprite trails/afterimages that follow one actor are often better produced by actor geometry/history than a full-screen accumulation that drags the entire background.

Verify orthographic near/far changes, layer depths, transparent sprites absent from depth, 2D lights/emission, SpriteMask, logical/output resolution changes and UI text. Screen glow is not a substitute for lighting or emissive sprite material configuration. [2D authoring](../2d/2d-art-pipeline.md), [camera/UI](camera-ui.md).

Sources: [6.7 setup](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/add-post-processing), [depth/correctness authority](../shaders/shader-correctness.md).
