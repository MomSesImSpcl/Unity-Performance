// Content and editor-workflow areas: the words in a request, and the Unity asset types, that point to each
// area's authoring topics. Shared by prompt-route.cjs (UserPromptSubmit) and asset-route.cjs (PostToolUse).
// Each area is announced at most once per session (marker file in the system temp folder) to save context.
const fs = require('fs');
const os = require('os');
const path = require('path');

const AREAS = [
  { name: 'animation import and rigs', files: ['animation-import-rigs.md'],
    words: /\b(import (?:an? )?animations?|animation import|fbx|rig type|humanoid|generic rig|avatar|retarget\w*|mixamo|mocap|motion capture|blend ?shapes?|shape keys?|morph targets?|split clips?)\b/i,
    ext: ['.fbx'] },
  { name: 'Animator and Animation window', files: ['animation-animator-setup.md'],
    words: /\b(animat(?:e|es|ed|ion|ions|or|or controller)|blend ?trees?|avatar masks?|root motion|keyframes?|animation events?|animation window|dopesheet|has exit time|any state)\b/i,
    ext: ['.anim', '.controller', '.overridecontroller', '.mask'] },
  { name: 'Animation Rigging and Timeline', files: ['animation-rigging-timeline.md'],
    words: /\b(timeline|cutscenes?|playable director|signal (?:track|emitter)s?|animation rigging|ik|inverse kinematics|rig builder|two bone ik|multi-aim)\b/i,
    ext: ['.playable', '.signal'] },
  { name: 'Cinemachine, Recorder and FBX Exporter', files: ['animation-cameras-recorder.md'],
    words: /\b(cinemachine|virtual cameras?|follow camera|camera blends?|unity recorder|record (?:a )?(?:video|trailer)|image sequence|fbx exporter|export to fbx)\b/i,
    ext: [] },
  { name: 'Shader Graph basics', files: ['shaders-shader-graph.md'],
    words: /\b(shaders?|shader ?graph|hlsl|sub ?graphs?|custom function node|shader keywords?|shader variants?|multi_compile|shader_feature|magenta)\b/i,
    ext: ['.shadergraph', '.shadersubgraph', '.shader', '.hlsl', '.cginc'] },
  { name: 'shader recipes', files: ['shaders-recipes.md'],
    words: /\b(outlines?|toon|cel[- ]?shad\w*|fresnel|rim light\w*|dissolve|vertex animation|wind sway|flag wave|vertex displacement)\b/i,
    ext: [] },
  { name: 'water and refraction', files: ['shaders-water-refraction.md'],
    words: /\b(water|refraction|glass|heat haze|depth fade|foam|flow ?maps?|gradient noise|voronoi|perlin noise|lava|river)\b/i,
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
  { name: 'post-processing and grading', files: ['post-processing-grading.md'],
    words: /\b(post[- ]?process\w*|volume profiles?|global volume|local volume|colou?r grading|lut|colou?r lookup|bloom|ssao|ambient occlusion|lens flares?|motion blur|tonemapping|vignette)\b/i,
    ext: [] },
  { name: 'camera stacking and captures', files: ['cameras-stacking-capture.md'],
    words: /\b(camera stack\w*|overlay cameras?|base camera|first[- ]person hands|weapon camera|viewmodel|screenshots?|screen grabs?|photo mode|submitrenderrequest|render textures?)\b/i,
    ext: ['.rendertexture'] },
  { name: 'VFX authoring', files: ['vfx-authoring.md'],
    words: /\b(vfx|visual effects?|vfx graph|particle systems?|particles?|emitters?|sub[- ]?emitters?|texture sheet animation|trails? renderer|flipbooks?|smoke|explosions?|sparks?)\b/i,
    ext: ['.vfx', '.vfxoperator', '.vfxblock'] },
  { name: 'VFX from gameplay and URP', files: ['vfx-gameplay-urp.md'],
    words: /\b(sendevent|vfxeventattribute|event binders?|property binders?|output events?|play (?:an? |the )?(?:vfx|effect|particles?)|six[- ]way|onparticlecollision)\b/i,
    ext: [] },
  { name: '2D art pipeline', files: ['2d-art-pipeline.md'],
    words: /\b(sprites?|sprite (?:editor|atlas|import)|psd importer|psb|aseprite|pixels per unit|ppu|sorting layers?|sorting groups?|2d renderer|pixel perfect|sprite masks?|pixel art)\b/i,
    ext: ['.spriteatlas', '.spriteatlasv2', '.psb', '.aseprite', '.ase'] },
  { name: '2D tilemaps and Sprite Shape', files: ['2d-tilemaps-sprite-shape.md'],
    words: /\b(tilemaps?|tile palettes?|rule tiles?|autotile|isometric tilemap|settile|tile seams?|texture bleeding|sprite shape)\b/i,
    ext: [] },
  { name: '2D animation and lights', files: ['2d-animation-lights.md'],
    words: /\b(2d animation|skinning editor|2d ik|sprite swap|sprite library|sprite resolver|2d lights?|light 2d|freeform lights?|shadow caster 2d|normal maps? for sprites)\b/i,
    ext: [] },
  { name: 'XR setup', files: ['xr-setup.md'],
    words: /\b(xr|vr|virtual reality|mixed reality|openxr|meta quest|visionos|polyspatial|passthrough|xr origin|xr device simulator)\b/i,
    ext: [] },
  { name: 'XR interaction', files: ['xr-interaction.md'],
    words: /\b(xr interaction toolkit|xri|teleport\w*|snap turn|continuous move|tunneling vignette|grab interactables?|socket interactors?|poke interact\w*|gaze interact\w*|xr ui)\b/i,
    ext: [] },
  { name: 'level design process', files: ['level-design-process.md'],
    words: /\b(level design|level layout|blockout|block out|greybox\w*|graybox\w*|whitebox\w*|gym scenes?|metrics page|3cs|paper design|critical path|golden path|signposting|sightlines?|soft[- ]?locks?|playtest\w*)\b/i,
    ext: [] },
  { name: 'level tools', files: ['level-tools.md'],
    words: /\b(probuilder|polybrush|splines?|splineinstantiate|splineextrude|terrains?|terrain tools|heightmaps?|starter assets)\b/i,
    ext: ['.terrainlayer', '.brush'] },
  { name: 'NPC navigation', files: ['npc-navigation.md'],
    words: /\b(nav ?mesh\w*|navmeshagent|navmeshsurface|navmeshlink|navmeshobstacle|ai navigation|pathfinding|path finding|off[- ]mesh links?|setdestination)\b/i,
    ext: [] },
  { name: 'Input System', files: ['input-system.md'],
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
];

/** Returns the areas not yet announced in this session, and marks them announced. */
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

/** Builds the context line pointing to the authoring topics of the given areas. */
function message(areas, root) {
  const dir = path.join(root, 'knowledge', 'authoring');
  const list = areas.map(a => `${a.name}: ${a.files.map(f => path.join(dir, f)).join(', ')}`).join('; ');
  return `This task touches content or editor work. Before doing it, open only the matching authoring topics (${list}); ` +
    `their linked performance topics apply too. Leave other categories closed.`;
}

module.exports = { AREAS, unannounced, message };
