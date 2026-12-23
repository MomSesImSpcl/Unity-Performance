# SRA-06: Skin, eyes, hair and fur

Follow [conventions](conventions.md). Character materials need separate anatomical layers and lighting models; one generic shiny shader is insufficient. Realistic or stylized targets share maps/spaces but choose different response.

**Skin:** base color without directional highlights, tangent normal, roughness, AO and thickness/profile masks. Graph samples maps into the selected Lit/subsurface material blocks; metallic 0, smoothness=1-roughness. HDRP subsurface/profile settings are renderer-specific. URP ordinary Lit plus wrapped/backlight thickness is an approximation. HLSL uses the supported surface/lighting path; a custom fake term can be `thickness*pow(saturate(dot(V,-L)),power)*scatterColor`, bounded and explicitly artistic. Do not equate this with diffusion.

**Eyes:** separate cornea reflection/refraction from iris/sclera. Stable eye-local radial UV → iris texture; optional shallow [parallax](../shader-techniques/parallax.md) shifts iris below cornea. Normal/roughness controls corneal highlight; pupil dilation remaps radial iris coordinates with a guarded inner/outer region. A single sphere texture is the low route; layered geometry/materials and a supported eye model are richer. Wrong layer order causes floating highlights/double refraction.

**Hair:** cards/strands need alpha clipping, tangent direction, coverage texture and matching depth/shadow silhouettes. Sample color/alpha, clip coverage, feed decoded normal and target-supported hair/anisotropic response. HLSL must preserve tangent/strand orientation; ordinary PBR with low roughness is not a hair scattering model. Artistic controls: `_Cutoff` [0,1], `_RootTint`/`_TipTint`, `_Roughness` [0,1], directional highlight strengths. Suggested roughness 0.45 is merely a start.

**Fur:** low route is normal/detail shading on the surface; richer shell layers/fin geometry use height/fiber masks and wind. Geometry-shader examples require platform support and are not a universal mobile path. Shell density, clipping, normals, sorting and pass repetition need explicit integration. GPU fur motion does not update physics.

Animate eye state/root-tip effects with per-character data; keep long-running phase bounded. Test skin in neutral front/back light, eyes from side/front, hair against bright/dark backgrounds and fur at silhouette/distance. Check alpha mips, normals, eyelashes, depth sorting and shadow consistency. [Character lighting](../shader-techniques/lighting-models.md), [existing compatibility](../shaders/unity-shader-compatibility.md).

Sources: [Filament material models](https://google.github.io/filament/main/materials.html), [fur study](https://github.com/hecomi/UnityFurURP) (source study only; license/platform checks required).
