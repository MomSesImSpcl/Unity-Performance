# SRA-24: Beams, lightning, warp and cosmic effects

Follow [conventions](conventions.md). Unlit/additive ribbon/tube/proxy mesh or fullscreen effect; UV along path and across width, alpha envelope, optional depth/scene color. Gameplay supplies path/endpoints; the shader shades it.

**Controls/assets:** `_CoreColor`/`_GlowColor` HDR, `_Width` host units, `_ScrollSpeed` repeats/sec, `_NoiseStrength`, `_Phase`, `_Envelope` [0,1], texture/noise/gradient. Artistic starts: narrow core at 20% ribbon width and a 0.15 s lightning envelope; scale for the intended readability.

**Graph beam:** UV Y (across width, by declared mesh convention) → distance to center → smooth narrow core and broad glow; UV X along path + phase → scrolling breakup/noise; multiply masks and envelope → HDR color/Alpha using matching [blend](../shader-techniques/transparency.md). HLSL uses the same center-distance field and samples; soft depth fade needs a valid depth source.

**Lightning/arcs:** generate a stable segmented path with timed seeded offsets, then render line/ribbon geometry. Vertex noise alone on a straight quad gives limited shapes; disconnected branches need geometry. Lasers use a stable core; plasma broader turbulent layers; thrusters tapered scrolling cone/ribbon plus particles. [Particle/trail material](particle-trails.md).

**Warp/hyperspace:** move star streaks in a world/camera basis or radially warp scene UV around a declared center. Fullscreen radial blur samples along the center-to-pixel ray with normalized weights; protect the center and screen boundaries. A gravity/black-hole distortion uses radial/tangential UV displacement plus a masked core/accretion layers; this is a stylized lens, not relativistic ray tracing. [Fullscreen host](../shader-authoring/fullscreen.md).

**Cosmic art:** nebulae use layered noise/volume integration; galaxies use disk/spiral masks, dust and stable star seeds; planets use spherical mapping, terrain/surface material and atmosphere shell/background. A richer volumetric route follows [ray marching](../shader-techniques/raymarching.md); low routes use authored textures/particles/cubemaps. Magical fire/lightning/ice changes palette/motion and supporting geometry, not just a recipe name.

Runtime owns path buffers/mesh, envelope and stable random event seed; resource layouts/bounds are explicit. Verify endpoints/branches, camera-facing ribbons, bright/dark backgrounds, extreme widths, near camera and repeat/reset. A beam disappearing edge-on needs a facing/tube solution; unstable branch positions often mean a seed changing every frame. [Existing stage constraints](../shaders/shader-stages-interpolators.md).

Sources: [patterns](../shader-techniques/patterns.md), [noise](../shader-techniques/noise.md), [volume integration](../shader-techniques/raymarching.md).
