// Content and editor-workflow areas: the words in a request, and the Unity asset types, that point to each
// area's authoring topics. Shared by prompt-route.cjs (UserPromptSubmit) and asset-route.cjs (PostToolUse).
// Each area is announced at most once per session (marker file in the system temp folder) to save context.
// A file name alone is an authoring topic; a path with a folder (rendering-engine/x.md) is relative to knowledge/.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { OVERRIDES_FILE, readOverrides, describe } = require('./package-overrides.cjs');

/**
 * One content, editor-workflow or performance area.
 * @typedef {object} Area
 * @property {string} name The area's name, also its key in the per-session marker file.
 * @property {string[]} files The area's topic files, resolved by {@link topicPath}.
 * @property {string[]} [packages] Unity packages the area covers besides the ones its topic files name.
 * @property {RegExp} words Words in a request that point to the area.
 * @property {string[]} ext Lower-case asset file extensions, with the dot, that point to the area.
 */

/**
 * Every area with its topic files, request words and asset extensions.
 * @type {Area[]}
 */
const AREAS = [
  { name: 'animation import and rigs', files: ['animation-import-rigs.md'],
    words: /\b(import (?:an? )?animations?|animation import|fbx|rig type|humanoid|generic rig|avatar|retarget\w*|mixamo|mocap|motion capture|blend ?shapes?|shape keys?|morph targets?|split clips?)\b/i,
    ext: ['.fbx'] },
  { name: 'Animator and Animation window', files: ['animation-animator-setup.md'],
    words: /\b(animat(?:e|es|ed|ion|ions|or|or controller)|blend ?trees?|avatar masks?|root motion|keyframes?|animation events?|animation window|dopesheet|has exit time|any state)\b/i,
    ext: ['.anim', '.controller', '.overridecontroller', '.mask'] },
  { name: 'Animation Rigging and Timeline', files: ['animation-rigging-timeline.md'], packages: ['com.unity.animation.rigging', 'com.unity.timeline'],
    words: /\b(timeline|cutscenes?|playable director|signal (?:track|emitter)s?|animation rigging|ik|inverse kinematics|rig builder|two bone ik|multi-aim)\b/i,
    ext: ['.playable', '.signal'] },
  { name: 'Cinemachine, Recorder and FBX Exporter', files: ['animation-cameras-recorder.md'], packages: ['com.unity.cinemachine', 'com.unity.recorder', 'com.unity.formats.fbx'],
    words: /\b(cinemachine|virtual cameras?|follow camera|camera blends?|unity recorder|record (?:a )?(?:video|trailer)|image sequence|fbx exporter|export to fbx)\b/i,
    ext: [] },
  { name: 'shader creation workflow', files: ['shader-authoring/workflow.md'], packages: ['com.unity.shadergraph'],
    words: /\b(shaders?|shader ?graph|hlsl|sub ?graphs?|custom function node|shader keywords?|shader variants?|multi_compile|shader_feature|magenta)\b/i,
    ext: ['.shadergraph', '.shadersubgraph', '.shader', '.hlsl', '.cginc'] },
  { name: 'Shader Graph construction', files: ['shader-authoring/shader-graph.md'],
    words: /\b(shader ?graph|sub ?graphs?|custom function node)\b/i,
    ext: ['.shadergraph', '.shadersubgraph'] },
  { name: 'handwritten shader construction', files: ['shader-authoring/urp-hlsl.md'],
    words: /\b(hlsl|shaderlab|handwritten shaders?|shader includes?)\b/i,
    ext: ['.shader', '.hlsl', '.cginc'] },
  // Appearance routes name a small family; its links supply techniques only when needed.
  { name: 'card foil', files: ['shader-recipes/card-foil.md'],
    words: /\b((?:holographic|holofoil|foil|prismatic|iridescent|metallic) (?:trading )?cards?|(?:rainbow|gold|silver|glitter) foil|card (?:foil|shine))\b/i,
    ext: [] },
  { name: 'card depth and tilt', files: ['shader-recipes/card-depth.md'],
    words: /\b(card (?:tilt|flip|parallax|perspective|depth)|parallax (?:card )?artwork|(?:multi[- ]layer|pop[- ]out) (?:card )?artwork)\b/i,
    ext: [] },
  { name: 'card borders and rarity', files: ['shader-recipes/card-borders.md'],
    words: /\b((?:animated|legendary|glowing|gold|engraved) card borders?|card (?:borders?|rarity|hover|highlight\w*))\b/i,
    ext: [] },
  { name: 'card state transitions', files: ['shader-recipes/card-transitions.md'],
    words: /\b((?:burning|frozen|cracking|dissolving) cards?|card (?:dissolve|destruction|reveal|summon\w*|merg\w*|corruption|freez\w*))\b/i,
    ext: [] },
  { name: 'sprite silhouette effects', files: ['shader-recipes/sprite-outlines.md'],
    words: /\b(sprite (?:outlines?|glow|drop shadows?)|(?:inner|outer) outlines? (?:for|on) (?:a )?sprite)\b/i,
    ext: [] },
  { name: 'sprite color effects', files: ['shader-recipes/sprite-color.md'],
    words: /\b(sprite (?:hit[- ]?flash|damage[- ]?flash|recolou?r\w*|palette|gradients?|grayscale)|palette swapp?\w*|pixel[- ]perfect palette)\b/i,
    ext: [] },
  { name: 'sprite material motion', files: ['shader-recipes/sprite-surface.md'],
    words: /\b(sprite (?:dissolve|burn\w*|freez\w*|distortion|deformation|wobble|wind|reflections?|trails?))\b/i,
    ext: [] },
  { name: 'sprite lighting construction', files: ['shader-recipes/sprite-lighting.md'],
    words: /\b(sprite (?:lighting|normal mapp?\w*|emission)|sprite custom lit)\b/i,
    ext: [] },
  { name: 'UI shader controls', files: ['shader-recipes/ui-controls.md'],
    words: /\b((?:ugui|ui|uitk|ui toolkit) (?:progress|radial|button|rounded|cooldown)|rounded (?:progress|health|mana) bars?|animated (?:ui )?button highlights?)\b/i,
    ext: [] },
  { name: 'UI shader surfaces and text', files: ['shader-recipes/ui-surfaces-text.md'],
    words: /\b(glassmorphism|ui (?:blur|dissolve|transitions?|gradients?)|text (?:shaders?|distortion|glow)|textmeshpro effects?|filter shader graph|ui shader graph)\b/i,
    ext: [] },
  { name: 'conductor and coated materials', files: ['shader-recipes/metals.md', 'shader-recipes/coated-materials.md'],
    words: /\b(brushed (?:metal|steel)|car paint|carbon fiber|(?:rusted|anodized|painted) metal|metallic materials?|(?:gold|silver|copper|chrome|titanium|aluminum) shaders?)\b/i,
    ext: [] },
  { name: 'glass and crystal materials', files: ['shader-recipes/glass.md', 'shader-recipes/gems-ice.md'],
    words: /\b((?:refractive|transparent|frosted|stained|cracked) (?:glass|crystals?)|glass shaders?|gemstone shaders?)\b/i,
    ext: [] },
  { name: 'energy and weapon materials', files: ['shader-recipes/energy.md', 'shader-recipes/particle-trails.md'],
    words: /\b(energy shields?|shield impacts?|force fields?|(?:glowing|animated|enchanted) (?:swords?|weapons?)|weapon (?:trails?|slashes)|soft particle shaders?)\b/i,
    ext: [] },
  { name: 'portals and rune materials', files: ['shader-recipes/portals-runes.md'],
    words: /\b((?:magical|animated) portals?|portal shaders?|magic(?:al)? circles?|animated runes?)\b/i,
    ext: [] },
  { name: 'toon lighting construction', files: ['shader-recipes/toon.md'],
    words: /\b(toon (?:shad\w*|lighting)|cel[- ]?shad\w*|anime shad\w*)\b/i,
    ext: [] },
  { name: 'vegetation shader construction', files: ['shader-recipes/vegetation.md'],
    words: /\b(interactive grass|grass shaders?|foliage shaders?|wind shaders?|tree wind)\b/i,
    ext: [] },
  { name: 'sky shader construction', files: ['shader-recipes/sky-atmosphere.md'],
    words: /\b(procedural sk(?:y|ies)|animated sk(?:y|ies)|sky shaders?|aurora shaders?|volumetric fog shaders?)\b/i,
    ext: [] },
  { name: 'outline construction', files: ['shader-recipes/outlines-selection.md'],
    words: /\b((?:object|selection|inverted[- ]hull|screen[- ]space) outlines?|outline shaders?)\b/i,
    ext: [] },
  { name: 'erosion construction', files: ['shader-techniques/erosion.md'],
    words: /\b(dissolve|animated erosion|burning edges?)\b/i,
    ext: [] },
  { name: 'vertex motion construction', files: ['shader-techniques/vertex-deformation.md'],
    words: /\b(vertex animation|wind sway|flag wave|vertex displacement)\b/i,
    ext: [] },
  { name: 'facing construction', files: ['shader-techniques/fresnel-matcap.md'],
    words: /\b(fresnel|rim light\w*|matcap)\b/i,
    ext: [] },
  { name: 'water and refraction', files: ['shader-recipes/water.md'],
    words: /\b(water shaders?|stylized water|realistic water|water surfaces?|shoreline foam|wave foam|river shaders?|ocean shaders?|lake shaders?|waterfall shaders?)\b/i,
    ext: [] },
  { name: 'noise construction', files: ['shader-techniques/noise.md'],
    words: /\b(gradient noise|voronoi|perlin noise|simplex noise|curl noise|domain warping)\b/i,
    ext: [] },
  { name: 'flow construction', files: ['shader-techniques/flow.md'],
    words: /\b(flow ?maps?|two[- ]phase flow|uv (?:distortion|advection))\b/i,
    ext: [] },
  { name: 'refraction construction', files: ['shader-techniques/reflection-refraction.md'],
    words: /\b(refraction|heat haze|refraction camouflage)\b/i,
    ext: [] },
  { name: 'depth contact construction', files: ['shader-techniques/depth.md'],
    words: /\b(depth fade|soft intersections?|world position reconstruction)\b/i,
    ext: [] },
  { name: 'liquid material construction', files: ['shader-recipes/liquids.md'],
    words: /\b(lava shaders?|liquid shaders?|liquid containers?|flowing liquids?)\b/i,
    ext: [] },
  { name: 'URP renderer features', files: ['shaders-urp-features.md'],
    words: /\b(renderer features?|full ?screen (?:pass|shader|effect)s?|render objects|stencil|x-?ray|silhouettes?|see[- ]through walls?|render ?graph|scriptablerenderpass|custom post[- ]?(?:process(?:ing)?|effects?))\b/i,
    ext: [] },
  { name: 'decals and materials', files: ['shaders-decals-materials.md'],
    words: /\b(decals?|decal projector|bullet holes?|footprints?|material variants?|material instances?|materialpropertyblock|sharedmaterial|renderer\.material)\b/i,
    ext: ['.mat'] },
  { name: 'lighting setup', files: ['lighting-setup.md'],
    words: /\b(lighting|lightmap\w*|bake(?:d)? (?:the )?light\w*|mixed lighting|shadowmask|ambient light\w*|environment lighting|skybox|shadow (?:cascades?|distance))\b/i,
    ext: ['.lighting'] },
  { name: 'probes and Rendering Layers', files: ['lighting-probes-gi.md'],
    words: /\b(light probes?|probe volumes?|apv|lighting scenarios?|day[- ]night|light leaks?|reflection probes?|box projection|rendering layers?|global illumination|gi)\b/i,
    ext: [] },
  { name: 'post-processing and grading', files: ['post-processing-grading.md'], packages: ['com.unity.render-pipelines.universal'],
    words: /\b(post[- ]?process\w*|volume profiles?|global volume|local volume|colou?r grading|lut|colou?r lookup|bloom|ssao|ambient occlusion|lens flares?|motion blur|tonemapping|vignette)\b/i,
    ext: [] },
  { name: 'camera stacking and captures', files: ['cameras-stacking-capture.md'],
    words: /\b(camera stack\w*|overlay cameras?|base camera|first[- ]person hands|weapon camera|viewmodel|screenshots?|screen grabs?|photo mode|submitrenderrequest|render textures?)\b/i,
    ext: ['.rendertexture'] },
  { name: 'VFX authoring', files: ['vfx-authoring.md'], packages: ['com.unity.visualeffectgraph'],
    words: /\b(vfx|visual effects?|vfx graph|particle systems?|particles?|emitters?|sub[- ]?emitters?|texture sheet animation|trails? renderer|flipbooks?|smoke|explosions?|sparks?)\b/i,
    ext: ['.vfx', '.vfxoperator', '.vfxblock'] },
  { name: 'VFX from gameplay and URP', files: ['vfx-gameplay-urp.md'],
    words: /\b(sendevent|vfxeventattribute|event binders?|property binders?|output events?|play (?:an? |the )?(?:vfx|effect|particles?)|six[- ]way|onparticlecollision)\b/i,
    ext: [] },
  { name: '2D art pipeline', files: ['2d/2d-art-pipeline.md'], packages: ['com.unity.2d.sprite', 'com.unity.2d.psdimporter', 'com.unity.2d.aseprite'],
    words: /\b(sprites?|sprite (?:editor|atlas|import)|psd importer|psb|aseprite|pixels per unit|ppu|sorting layers?|sorting groups?|2d renderer|pixel perfect|sprite masks?|pixel art)\b/i,
    ext: ['.spriteatlas', '.spriteatlasv2', '.psb', '.aseprite', '.ase'] },
  { name: '2D tilemaps and Sprite Shape', files: ['2d/2d-tilemaps-sprite-shape.md'], packages: ['com.unity.2d.tilemap', 'com.unity.2d.tilemap.extras', 'com.unity.2d.spriteshape'],
    words: /\b(tilemaps?|tile palettes?|rule tiles?|autotile|isometric tilemap|settile|tile seams?|texture bleeding|sprite shape)\b/i,
    ext: [] },
  { name: '2D animation and lights', files: ['2d/2d-animation-lights.md'], packages: ['com.unity.2d.animation'],
    words: /\b(2d animation|skinning editor|2d ik|sprite swap|sprite library|sprite resolver|2d lights?|light 2d|freeform lights?|shadow caster 2d|normal maps? for sprites)\b/i,
    ext: [] },
  { name: 'XR setup', files: ['platforms/xr-setup.md'], packages: ['com.unity.xr.management', 'com.unity.xr.openxr'],
    words: /\b(xr|vr|virtual reality|mixed reality|openxr|meta quest|visionos|polyspatial|passthrough|xr origin|xr device simulator)\b/i,
    ext: [] },
  { name: 'XR interaction', files: ['platforms/xr-interaction.md'], packages: ['com.unity.xr.interaction.toolkit'],
    words: /\b(xr interaction toolkit|xri|teleport\w*|snap turn|continuous move|tunneling vignette|grab interactables?|socket interactors?|poke interact\w*|gaze interact\w*|xr ui)\b/i,
    ext: [] },
  { name: 'level design process', files: ['level-design-process.md'],
    words: /\b(level design|level layout|blockout|block out|greybox\w*|graybox\w*|whitebox\w*|gym scenes?|metrics page|3cs|paper design|critical path|golden path|signposting|sightlines?|soft[- ]?locks?|playtest\w*)\b/i,
    ext: [] },
  { name: 'level tools', files: ['level-tools.md'], packages: ['com.unity.probuilder', 'com.unity.splines'],
    words: /\b(probuilder|polybrush|splines?|splineinstantiate|splineextrude|starter assets)\b/i,
    ext: [] },
  { name: 'terrain', files: ['level-terrain.md'], packages: ['com.unity.terrain-tools'],
    words: /\b(terrains?|terrain tools|heightmaps?|grass|detail meshes|speedtree)\b/i,
    ext: ['.terrainlayer', '.brush'] },
  { name: 'NPC navigation', files: ['npc-navigation.md'], packages: ['com.unity.ai.navigation'],
    words: /\b(nav ?mesh\w*|navmeshagent|navmeshsurface|navmeshlink|navmeshobstacle|ai navigation|pathfinding|path finding|off[- ]mesh links?|setdestination)\b/i,
    ext: [] },
  { name: 'Input System', files: ['input-system.md'], packages: ['com.unity.inputsystem'],
    words: /\b(input system|input actions?|inputactions|action maps?|playerinput|inputactionreference|control schemes?|input manager|getaxis|rebind\w*|binding overrides)\b/i,
    ext: ['.inputactions'] },
  { name: 'game feel', files: ['game-feel.md'],
    words: /\b(game feel|juice|juicy|microinteractions?|screen ?shake|camera shake|hit ?stop|impulse source|easing|designer levers?|tuning values?)\b/i,
    ext: [] },
  { name: 'custom Inspectors and drawers', files: ['editor-tooling.md'],
    words: /\b(custom inspectors?|createinspectorgui|property drawers?|createpropertygui|propertyattribute|editor asmdef|helpurl|contextmenuitem|serializedobject|propertyfield)\b/i,
    ext: [] },
  { name: 'editor windows, menus and gizmos', files: ['editor-tooling-windows-gizmos.md'],
    words: /\b(editor ?windows?|menuitem|context menus?|ondrawgizmos\w*|drawgizmo|gizmos?|handles\.\w+|onscenegui|gizmo icons?|editoronly|editor cheats?|editorprefs|editor tools?)\b/i,
    ext: [] },
  { name: 'asset pipeline and prefabs', files: ['asset-pipeline-prefabs.md'],
    words: /\b(preset manager|import presets?|default presets?|assetpostprocessor|onpreprocess\w*|onpostprocess\w*|import settings|prefab variants?|nested prefabs?|prefab overrides?|trim sheets?)\b/i,
    ext: ['.preset'] },
  { name: 'Build Profiles', files: ['build-profiles.md'],
    words: /\b(build profiles?|build settings|scripting defines?|dedicated server build|server build|unity_server|headless build|buildpipeline|buildplayerwithprofileoptions|batchmode build|ci build)\b/i,
    ext: [] },
  { name: 'editor productivity', files: ['editor-productivity.md'],
    words: /\b(shortcuts manager|keyboard shortcuts?|unity search|quick search|query builder|lock(?:ed)? inspector|focused inspector|scene visibility|pickability|isolation view|selection sets?|play ?mode tint)\b/i,
    ext: [] },
  { name: 'debugging and testing', files: ['debugging-testing.md'],
    words: /\b(debug\.break|debug\.assert|debug\.drawray|debug\.drawline|physics debugger|attach (?:the )?debugger|breakpoints?|test runner|unity test framework|edit ?mode tests?|play ?mode tests?|unitytest)\b/i,
    ext: [] },
  // Performance topics for the same work: opened by narrower words so a request gets only the rules it needs.
  { name: 'light baking', files: ['lighting-bake-backends.md'],
    words: /\b(light baker|progressive (?:gpu|cpu)|denois\w*|gi cache|bake times?|baking (?:is )?slow)\b/i,
    ext: [] },
  { name: 'GI system and lightmap encoding', files: ['lighting/gi-systems-lightmap-formats.md', 'lighting/surface-cache-gi.md'],
    words: /\b(enlighten|realtime gi|surface cache|lightmap encoding|bc6h|rgbm|dlbm)\b/i,
    ext: [] },
  { name: 'shadow and probe cost', files: ['lighting/shadows-reflections-birp-lights.md'],
    words: /\b(shadow casters?|cast shadows|pixel light count|realtime reflection probes?|time slicing)\b/i,
    ext: [] },
  { name: 'particle jobs and VFX settings', files: ['vfx/particle-system-jobs-vfx-settings.md'],
    words: /\b(ijobparticlesystem|particle (?:system )?jobs?|getparticles|setparticles|max capacity|vfx (?:project )?settings)\b/i,
    ext: [] },
  { name: 'decals, lines and trails', files: ['vfx/decals-lines-trails.md'],
    words: /\b(decal projectors?|line ?renderers?|trail ?renderers?|trail effects?)\b/i,
    ext: [] },
  { name: '2D Renderer and atlases', files: ['2d/2d-renderer-asset-atlases.md'],
    words: /\b(2d renderer|renderer 2d|sprite atlas(?:es)?|atlas variants?|camera sorting layer texture)\b/i,
    ext: ['.spriteatlas', '.spriteatlasv2'] },
  { name: '2D tilemap and material tips', files: ['2d/2d-tilemap-material-tips.md'],
    words: /\b(limb solver|camera tiling|secondary textures?|sprite materials?)\b/i,
    ext: [] },
  { name: 'XR rendering performance', files: ['platforms/xr-urp-untethered.md', 'platforms/xr-urp-support-tps.md', 'platforms/xr-resolution-foveation.md'],
    words: /\b(meta quest|quest [23]|quest pro|standalone vr|untethered|foveat\w*|spacewarp|renderviewportscale|eye tracking|xr performance)\b/i,
    ext: [] },
  { name: 'XR multiview and shaders', files: ['platforms/xr-multiview-tiles.md', 'platforms/xr-shaders.md'],
    words: /\b(multiview|single pass instanced|render regions?|memoryless|stereo (?:shaders?|rendering)|unity_stereoeyeindex)\b/i,
    ext: [] },
  { name: 'Android', files: ['platforms/android-runtime.md', 'platforms/android-startup-jni.md', 'platforms/android-graphics.md', 'platforms/mobile-build-size.md'],
    words: /\b(android|google play|aab|apk|play asset delivery)\b/i,
    ext: [] },
  { name: 'iOS build size', files: ['platforms/mobile-build-size.md'],
    words: /\b(ios|xcode|app slicing|on-demand resources)\b/i,
    ext: [] },
  { name: 'Web', files: ['platforms/web-memory-loading.md', 'platforms/web-assets-media.md'],
    words: /\b(webgl|webgpu|web builds?|browser builds?|web platform)\b/i,
    ext: [] },
  { name: 'animation clip compression', files: ['animation/clip-compression-curves.md'],
    words: /\b(anim(?:ation)? compression|keyframe reduction|resample curves|optimal compression)\b/i,
    ext: [] },
  { name: 'skinned characters', files: ['animation/skinned-character-budget.md'],
    words: /\b(skinned ?mesh(?:es| ?renderers?)?|bone count|bone weights?|skin weights?|skinning)\b/i,
    ext: [] },
  { name: 'rigidbodies and colliders', files: ['physics/physics-rigidbody-modes.md', 'physics/physics-collider-choice.md'],
    words: /\b(rigidbod(?:y|ies)|colliders?|continuous collision|ccd|tunnel\w*|physics materials?)\b/i,
    ext: ['.physicmaterial', '.physicsmaterial2d'] },
  { name: 'physics stepping', files: ['physics/physics-stepping-diagnosis.md'],
    words: /\b(fixed ?(?:delta ?)?time ?step|fixeddeltatime|physics\.simulate|simulation mode|physics settings|maximum allowed timestep)\b/i,
    ext: [] },
  { name: 'audio', files: ['audio/audio.md', 'audio/audio-profiler-memory.md'],
    words: /\b(audio ?clips?|audio ?sources?|audio ?mixers?|sounds?|sfx|music|voices|load type)\b/i,
    ext: ['.wav', '.ogg', '.mp3', '.aif', '.aiff', '.mixer'] },
  { name: 'LOD', files: ['rendering-engine/lod-mesh-lod-lod-group.md'],
    words: /\b(lods?|lod ?groups?|mesh lod|level of detail)\b/i,
    ext: [] },
  { name: 'URP asset settings', files: ['rendering-engine/urp-settings-checklist.md'],
    words: /\b(urp (?:asset|settings)|pipeline asset|universal render pipeline asset|render scale)\b/i,
    ext: [] },
  { name: 'post-processing performance', files: ['post-processing/postfx-review-checklist.md', 'post-processing/postfx-architecture.md'],
    words: /\b(post[- ]?process\w*|bloom|blur\w*|full[- ]?screen (?:pass|shader|effect)s?|uber ?post|copy ?colou?r|intermediate (?:textures?|formats?|targets?)|hdr (?:intermediates?|formats?|targets?)|(?:extra|additional|unexpected) (?:passes|blits?|copies)|(?:expensive|costly|cheaper) (?:visual |screen |full[- ]?screen )?effects?|ghosting|taa|temporal (?:aa|anti-?aliasing|effects?)|fxaa|smaa|depth of field|bokeh|chromatic aberration|film grain|tone ?mapping|downsampl\w*|upsampl\w*)\b/i,
    ext: [] },
  { name: 'tile-based GPU features', files: ['rendering-engine/urp-tile-vrs-depth-fetch.md'],
    words: /\b(variable rate shading|vrs|tile-only|framebuffer fetch|depth fetch|input attachments?)\b/i,
    ext: [] },
  { name: 'batching and draw calls', files: ['rendering-engine/draw-call-method-choice.md', 'rendering-engine/gpu-resident-drawer-conditions.md'],
    words: /\b(srp batcher|gpu instancing|draw calls?|batching|gpu resident drawer|setpass)\b/i,
    ext: [] },
  { name: 'mesh compression and upload', files: ['rendering-engine/mesh-compression-async-upload.md'],
    words: /\b(mesh compression|vertex compression|async upload\w*)\b/i,
    ext: [] },
  { name: 'GPU bottlenecks and profiling', files: ['rendering-engine/render-bottleneck-causes.md', 'measurement/rendering-profiler-gpu-tools.md'],
    words: /\b(gpu[- ]bound|fill ?rate|overdraw|frame debugger|renderdoc|gpu profil\w*|ondemandrendering)\b/i,
    ext: [] },
  { name: 'frame timing', files: ['measurement/frame-timing-manager.md'],
    words: /\b(frametimingmanager|frame timing|gpu frame time|profilerrecorder)\b/i,
    ext: [] },
  { name: 'UI Toolkit', files: ['ui/ui-toolkit.md', 'ui/ui-toolkit-runtime-atlas-profiling.md'], packages: ['com.unity.modules.uielements'],
    words: /\b(ui toolkit|uxml|uss|visualelements?|panel settings)\b/i,
    ext: ['.uxml', '.uss', '.tss'] },
  { name: 'UI Toolkit hiding and pooling', files: ['ui/ui-toolkit-hiding-pooling.md'],
    words: /\b(display ?: ?none|visibility ?: ?hidden|listview|element pool\w*)\b/i,
    ext: [] },
  { name: 'multiplayer game type', files: ['networking/unity-multiplayer-game-types.md'],
    words: /\b(multiplayer|netcode|co-?op|turn[- ]based|dedicated servers?|unity transport|multiplayer center)\b/i,
    ext: [] },
  { name: 'XR hands and eyes', files: ['platforms/xr-hands-eyes-input.md'],
    words: /\b(hand tracking|xr hands|eye gaze|gaze (?:input|interactor)|look and pinch|meta xr simulator)\b/i,
    ext: [] },
  { name: 'Meta VR Glasses', files: ['platforms/xr-meta-vr-glasses.md'],
    words: /\b(meta vr glasses|quad views|subsampled layout)\b/i,
    ext: [] },
  { name: 'visionOS', files: ['platforms/xr-visionos-polyspatial.md'],
    words: /\b(visionos|polyspatial|vision pro|volume cameras?)\b/i,
    ext: [] },
  { name: 'occlusion culling', files: ['rendering-engine/baked-occlusion-culling.md'],
    words: /\b(occlusion culling|occluder static|occludee static|bake occlusion)\b/i,
    ext: [] },
  { name: 'Render Graph', files: ['rendering-engine/render-graph-principles.md'],
    words: /\b(recordrendergraph|texturehandle|addrasterrenderpass|render graph viewer|failed to merge)\b/i,
    ext: [] },
  { name: 'URP quality levels', files: ['rendering-engine/urp-quality-assets.md'],
    words: /\b(quality levels?|renderer list|render pipeline converter)\b/i,
    ext: [] },
  { name: 'overdraw and draw order', files: ['rendering-engine/overdraw-render-queue.md'],
    words: /\b(overdraw|render ?queue|transparency overdraw|sorting transparent\w*)\b/i,
    ext: [] },
  { name: 'geometry density', files: ['rendering-engine/geometry-density-textures.md'],
    words: /\b(poly(?:gon)? counts?|triangle counts?|micro-?triangles?|high-poly)\b/i,
    ext: [] },
  { name: 'shader compilation and variants', files: ['rendering-engine/shader-graph-compile-log.md'],
    words: /\b(shader compil\w*|copy shader|variant counts?|too many variants)\b/i,
    ext: [] },
  { name: 'VFX data assets and Custom HLSL', files: ['vfx/vfx-data-assets-hlsl.md'],
    words: /\b(point cache|pcache|vector fields?|custom hlsl|signed distance fields?|sdf bake\w*)\b/i,
    ext: ['.pcache', '.vf'] },
  { name: 'VFX Graph techniques', files: ['vfx-graph-techniques.md'],
    words: /\b(particle strips?|sample (?:skinned )?mesh|flipbooks?|six-way)\b/i,
    ext: [] },
  { name: 'compute particles and vertex animation', files: ['vfx/compute-particles-baked-vertex-animation.md'],
    words: /\b(rendermeshindirect|renderprimitives|compute ?buffers?|graphicsbuffer|vertex animation textures?|baked vertex animation|flocking|boids)\b/i,
    ext: ['.compute'] },
  { name: 'shader performance', files: ['shaders/shader-review-checklist.md', 'shaders/unity-shader-compatibility.md'],
    words: /\b(shader (?:performance|optimi[sz]\w*|cost|review)|optimi[sz]e (?:the |this |my )?shaders?|hlsl performance|half precision|min16float|fp16|register pressure|occupancy|shader model 6|use_dxc|dxc)\b/i,
    ext: ['.shader', '.hlsl', '.cginc', '.raytrace'] },
  { name: 'compute shaders', files: ['shaders/compute-dispatch.md', 'shaders/compute-sync-atomics.md'],
    words: /\b(compute shaders?|compute kernels?|numthreads|groupshared|thread ?groups?|dispatchindirect|wave (?:intrinsics?|ops?)|asyncgpureadback|interlocked\w*|prefix sums?|parallel (?:scan|reduction|sort)\w*)\b/i,
    ext: ['.compute'] },
  { name: 'compute texture creation', files: ['shader-authoring/compute.md', 'shader-recipes/compute-simulations.md'],
    words: /\b(compute (?:texture|simulation)|procedural texture.*compute|compute shader.*(?:texture|simulation)|reaction[- ]diffusion)\b/i,
    ext: [] },
  { name: 'fullscreen shader appearance', files: ['shader-recipes/outlines-selection.md', 'shader-recipes/fullscreen-stylization.md'],
    words: /\b((?:full[- ]?screen|screen[- ]space) (?:edge detection|outlines?|stylization)|crt shaders?|vhs effects?)\b/i,
    ext: [] },
  { name: 'Shader Graph performance', files: ['shaders/shader-graph-performance.md'],
    words: /\b(shader ?graph (?:performance|cost|optimi[sz]\w*)|branch node)\b/i,
    ext: ['.shadergraph', '.shadersubgraph'] },
  { name: 'ray-marching and noise shaders', files: ['shaders-raymarch-noise.md'],
    words: /\b(ray ?march\w*|volumetric clouds?|fbm|musgrave|shadertoy)\b/i,
    ext: [] },
  { name: 'Job System', files: ['jobs-burst-dots/job-rules-and-scaling.md'],
    words: /\b(ijob\w*|jobhandle|job system|nativearray|burstcompile)\b/i,
    ext: [] },
  { name: 'DOTS', files: ['jobs-burst-dots/dots-2022-lts-ecosystem.md'],
    words: /\b(unity dots|dots package|ecs|unity entities|entities graphics|subscenes?)\b/i,
    ext: [] },
  { name: 'data-oriented design', files: ['memory-layout/data-oriented-pipeline.md'],
    words: /\b(data[- ]oriented|structure of arrays|soa|cache misses?)\b/i,
    ext: [] },
  { name: 'code formatting', files: ['csharp-rules/style-formatting-declarations.md'],
    words: /\b(editorconfig|code style|formatting rules?|brace style)\b/i,
    ext: ['.editorconfig'] },
  { name: 'namespaces and event naming', files: ['csharp-rules/naming-namespaces-events.md'],
    words: /\b(namespaces?|naming conventions?|event naming)\b/i,
    ext: [] },
  { name: 'clean code', files: ['design/clean-code-habits.md'],
    words: /\b(refactor\w*|code smells?|clean code|tdd|test[- ]driven)\b/i,
    ext: [] },
  { name: 'Cysharp replacement libraries', files: ['zero-gc/library-selection-more.md'],
    words: /\b(messagepipe|event bus|pub\/?sub|event aggregator|observable ?collections?|observablelist|zlogger|structured logg\w*|log files?|master data|mastermemory|ulid|guids?|unique ids?|data compression|gzip|brotli|lz4|zstd|zstandard|nativememoryarray|streamreader|readline|http\/?2|grpc|unitgenerator|value objects?|strongly[- ]typed ids?)\b/i,
    ext: [] },
  // Package catalog groups: requests that look for an existing solution in these areas.
  { name: 'package catalog: services', files: ['packages/services.md'],
    words: /\b(log ?in|sign[- ]in|authentication|cloud save|remote config|leaderboards?|in-game economy|virtual currenc\w*|analytics|push notifications?|friends list|moderation|crash report\w*|user reporting)\b/i,
    ext: [] },
  { name: 'package catalog: monetization and mobile', files: ['packages/monetization-mobile.md'],
    words: /\b(ads|rewarded ads?|ad mediation|in-app purchases?|iap|local notifications?|mobile notifications?)\b/i,
    ext: [] },
  { name: 'package catalog: multiplayer', files: ['packages/multiplayer.md'],
    words: /\b(lobby|lobbies|relay|matchmak\w*|voice chat|vivox|multiplayer play mode|server build)\b/i,
    ext: [] },
  { name: 'package catalog: world and gameplay', files: ['packages/world-gameplay.md'],
    words: /\b(locali[sz]\w*|translations?|behaviou?r trees?|character controller|ml-agents|machine learning|neural network|visual scripting)\b/i,
    ext: [] },
  { name: 'package catalog: assets and delivery', files: ['packages/assets-delivery.md'],
    words: /\b(addressables?|asset ?bundles?|resources\.load|remote content|content delivery|play asset delivery|asset packs?|zip files?)\b/i,
    ext: [] },
  { name: 'package catalog: platforms and build', files: ['packages/platforms-build.md'],
    words: /\b(steam(?:works)?|xbox|gdk|achievements|linux builds?|embedded linux|web stripping)\b/i,
    ext: [] },
  { name: 'package catalog: editor and workflow', files: ['packages/editor-workflow.md'],
    words: /\b(jetbrains rider|rider ide|visual studio|vs ?code|editor coroutines?|unity version control|plastic scm)\b/i,
    ext: [] },
  { name: 'package catalog: profiling and testing', files: ['packages/profiling-testing.md'],
    words: /\b(memory profiler|profile analyzer|code coverage|performance tests?|logcat|device simulator|project auditor)\b/i,
    ext: [] },
  { name: 'package catalog: DOTS and device performance', files: ['packages/dots-performance.md'],
    words: /\b(adaptive performance|thermal throttl\w*|unity physics package|entities graphics)\b/i,
    ext: [] },
  { name: 'package catalog: XR', files: ['packages/xr.md'],
    words: /\b(openxr|arkit|arcore|ar foundation|xr interaction toolkit|xr plug-?in management|passthrough)\b/i,
    ext: [] },
  { name: 'package catalog: 2D', files: ['packages/2d.md'],
    words: /\b(aseprite|psd import\w*|pixel perfect)\b/i,
    ext: [] },
  { name: 'package catalog: rendering', files: ['packages/rendering.md'],
    words: /\b(hdrp|render pipeline choice|choose a render pipeline|post-?processing stack|denois\w*)\b/i,
    ext: [] },
  { name: 'package catalog: animation and cinematics', files: ['packages/animation-cinematics.md'],
    words: /\b(alembic|fbx export\w*|unity recorder)\b/i,
    ext: [] },
];

/**
 * Resolves an area file to its path: a bare name is an authoring topic, a path with a folder is relative to knowledge/.
 * @param {string} root The plugin root.
 * @param {string} file A file name from an area's `files`.
 * @returns {string} The path of the topic file below `root`.
 */
function topicPath(root, file) {
  return path.join(root, 'knowledge', file.includes('/') ? file : path.join('authoring', file));
}

/**
 * Returns the areas not yet announced in this session, and marks them announced.
 * Reads and rewrites the marker file `unity-perf-authoring-<session>` in the OS temp folder. Without a session id every
 * area counts as new and nothing is written; a failed write is ignored, so the areas are still announced.
 * @template {{name: string}} T
 * @param {T[]} areas The areas that matched; only their `name` is read.
 * @param {string|undefined} sessionId The hook's `session_id`.
 * @returns {T[]} The areas from `areas` not announced before in this session.
 */
function unannounced(areas, sessionId) {
  const session = String(sessionId ?? '').replace(/[^\w-]/g, '');
  if (!session) return areas;
  const marker = path.join(os.tmpdir(), `unity-perf-authoring-${session}`);
  let seen = [];
  try { seen = fs.readFileSync(marker, 'utf8').split('\n'); } catch { /* First announcement this session. */ }
  const fresh = areas.filter(a => !seen.includes(a.name));
  if (fresh.length) {
    try { fs.writeFileSync(marker, [...seen, ...fresh.map(a => a.name)].filter(Boolean).join('\n')); } catch { /* Still announce. */ }
  }
  return fresh;
}

/**
 * Returns the Unity package names an area covers: its own list plus every package its topic files name.
 * Reads the area's topic files; a missing topic is skipped.
 * @param {Area} area The area.
 * @param {string} root The plugin root.
 * @returns {Set<string>} The package names, such as `com.unity.timeline`.
 */
function areaPackages(area, root) {
  const names = new Set(area.packages || []);
  for (const f of area.files) {
    try { for (const m of fs.readFileSync(topicPath(root, f), 'utf8').matchAll(/com\.unity\.[\w.-]+/g)) names.add(m[0]); } catch { /* Missing topic: the validator reports it. */ }
  }
  return names;
}

/**
 * Builds the context line pointing to the topics of the given areas, plus the project's overrides for their packages.
 * Reads the areas' topic files ({@link areaPackages}) and the project's overrides file ({@link readOverrides}).
 * @param {Area[]} areas The areas to announce.
 * @param {string} root The plugin root.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {string} The hook's `additionalContext` text.
 */
function message(areas, root, cwd) {
  const list = areas.map(a => `${a.name}: ${a.files.map(f => topicPath(root, f)).join(', ')}`).join('; ');
  const packages = new Set(areas.flatMap(a => [...areaPackages(a, root)]));
  const overrides = readOverrides(cwd).filter(r => r.pkg && packages.has(r.pkg));
  return `This task touches specific Unity areas. Before doing it, open only these topics (${list}); ` +
    `their linked performance topics apply too. Leave other categories closed.` +
    (overrides.length ? ` Project overrides (${OVERRIDES_FILE}) win over these packages: ${overrides.map(describe).join('; ')}.` : '');
}

/** A request for new functionality: point once per session to the package catalog and the project's own choices. */
const NEW_FEATURE = /\b(add|implement|build|create|make|write|set up)\b[^.?!]{0,60}\b(system|feature|manager|tool|mechanic|support|module|service|pipeline)s?\b/i;

/**
 * Returns the one-line package hint for a new-feature request, or '' when the request is not one or was hinted already.
 * Marks the hint as sent in the session's marker file through {@link unannounced} and reads the project's overrides
 * file ({@link readOverrides}).
 * @param {string} prompt The user's request.
 * @param {string|undefined} sessionId The hook's `session_id`.
 * @param {string} root The plugin root.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {string} The hint, or `''`.
 */
function featureHint(prompt, sessionId, root, cwd) {
  if (!NEW_FEATURE.test(prompt) || !unannounced([{ name: 'package catalog' }], sessionId).length) return '';
  const own = readOverrides(cwd);
  return `New functionality: before writing it, check the Unity package catalog (${path.join(root, 'knowledge', 'packages', 'INDEX.md')}) ` +
    `for a package that already covers it; open only the matching group. Suggest a missing package in one line; add it only after the user says yes.` +
    (own.length ? ` The project's own choices (${OVERRIDES_FILE}) win: ${own.map(describe).join('; ')}.` : '');
}

module.exports = { AREAS, unannounced, message, topicPath, featureHint };
