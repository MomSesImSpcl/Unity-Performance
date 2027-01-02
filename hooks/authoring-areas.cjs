// The Unity asset types that point to a content or editor-workflow area's topics, for asset-route.cjs (PostToolUse),
// the game feel pages for player-facing code, for cs-review.cjs (PostToolUse),
// and the package catalog hint, for prompt-route.cjs (UserPromptSubmit).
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
 * @property {string[]} ext Lower-case asset file extensions, with the dot, that point to the area.
 */

/**
 * Every area an edited asset file can point to, with its topic files and asset extensions.
 * @type {Area[]}
 */
const AREAS = [
  { name: 'animation import and rigs', files: ['animation-import-rigs.md'],
    ext: ['.fbx'] },
  { name: 'Animator and Animation window', files: ['animation-animator-setup.md', 'game-feel/animation-motion.md'],
    ext: ['.anim', '.controller', '.overridecontroller', '.mask'] },
  { name: 'Animation Rigging and Timeline', files: ['animation-rigging-timeline.md'], packages: ['com.unity.animation.rigging', 'com.unity.timeline'],
    ext: ['.playable', '.signal'] },
  { name: 'shader creation', files: ['shader-authoring/workflow.md', 'shader-recipes/INDEX.md'], packages: ['com.unity.shadergraph'],
    ext: ['.shadergraph', '.shadersubgraph', '.shader', '.hlsl', '.cginc'] },
  { name: 'Shader Graph construction', files: ['shader-authoring/shader-graph.md'],
    ext: ['.shadergraph', '.shadersubgraph'] },
  { name: 'handwritten shaders and templates', files: ['shader-authoring/urp-hlsl.md', 'shader-authoring/templates.md'],
    ext: ['.shader', '.hlsl', '.cginc'] },
  { name: 'decals and materials', files: ['shaders-decals-materials.md'],
    ext: ['.mat'] },
  { name: 'lighting setup', files: ['lighting-setup.md'],
    ext: ['.lighting'] },
  { name: 'camera stacking and captures', files: ['cameras-stacking-capture.md'],
    ext: ['.rendertexture'] },
  { name: 'creating visual effects (pick pages from the indexes)', packages: ['com.unity.visualeffectgraph'],
    files: ['vfx-authoring.md', 'particle-recipes/INDEX.md', 'particle-techniques/INDEX.md', 'particle-authoring/INDEX.md', 'game-feel/visual-feedback.md'],
    ext: ['.vfx', '.vfxoperator', '.vfxblock'] },
  { name: '2D art pipeline', files: ['2d/2d-art-pipeline.md'], packages: ['com.unity.2d.sprite', 'com.unity.2d.psdimporter', 'com.unity.2d.aseprite'],
    ext: ['.spriteatlas', '.spriteatlasv2', '.psb', '.aseprite', '.ase'] },
  { name: 'terrain', files: ['level-terrain.md'], packages: ['com.unity.terrain-tools'],
    ext: ['.terrainlayer', '.brush'] },
  { name: 'Input System', files: ['input-system.md', 'game-feel/input-response.md'], packages: ['com.unity.inputsystem'],
    ext: ['.inputactions'] },
  { name: 'asset pipeline and prefabs', files: ['asset-pipeline-prefabs.md'],
    ext: ['.preset'] },
  { name: '2D Renderer and atlases', files: ['2d/2d-renderer-asset-atlases.md'],
    ext: ['.spriteatlas', '.spriteatlasv2'] },
  { name: 'rigidbodies and colliders', files: ['coding/physics.md', 'coding/colliders.md', 'coding/physics-settings.md'],
    ext: ['.physicmaterial', '.physicsmaterial2d'] },
  { name: 'audio', files: ['audio/audio.md', 'audio/audio-profiler-memory.md', 'game-feel/sound.md'],
    ext: ['.wav', '.ogg', '.mp3', '.aif', '.aiff', '.mixer'] },
  { name: 'UI Toolkit', files: ['coding/ui-toolkit.md', 'coding/ui-toolkit-styling.md', 'coding/ui-toolkit-rendering.md', 'game-feel/interface.md'], packages: ['com.unity.modules.uielements'],
    ext: ['.uxml', '.uss', '.tss'] },
  { name: 'VFX data assets and Custom HLSL', files: ['vfx/vfx-data-assets-hlsl.md'],
    ext: ['.pcache', '.vf'] },
  { name: 'compute particles and vertex animation', files: ['vfx/compute-particles-baked-vertex-animation.md'],
    ext: ['.compute'] },
  { name: 'shader performance', files: ['shaders/shader-review-checklist.md', 'shaders/unity-shader-compatibility.md'],
    ext: ['.shader', '.hlsl', '.cginc', '.raytrace'] },
  { name: 'compute shaders', files: ['shaders/compute-dispatch.md', 'shaders/compute-sync-atomics.md'],
    ext: ['.compute'] },
  { name: 'Shader Graph performance', files: ['shaders/shader-graph-performance.md'],
    ext: ['.shadergraph', '.shadersubgraph'] },
  { name: 'code formatting', files: ['coding/project-conventions.md'],
    ext: ['.editorconfig'] },
];

/**
 * Player-facing code that a .cs edit can show, with the game feel page for it, for cs-review.cjs. The first match counts most.
 * @type {{name: string, file: string, code: RegExp}[]}
 */
const FEEL = [
  { name: 'time scale', file: 'hit-stop-time', code: /\bTime\.timeScale\s*=[^=]/ },
  { name: 'attacks and hits', file: 'combat', code: /TakeDamage|ApplyDamage|DealDamage|Knockback|Parry|Hitbox|Hurtbox|\bAttack\w*\(/ },
  { name: 'jumping and landing', file: 'jump', code: /Jump|Coyote|\bOnLand/ },
  { name: 'camera', file: 'camera', code: /\bCinemachine[A-Z]\w+|\.(?:fieldOfView|orthographicSize)\s*[-+*]?=[^=]/ },
  { name: 'interface', file: 'interface', code: /\bI(?:Pointer|Drag|BeginDrag|EndDrag|Drop|Submit)\w*Handler\b|\b(?:ClickEvent|PointerDownEvent|onClick)\b/ },
  { name: 'rewards and progress', file: 'rewards', code: /LevelUp|Achievement|Reward|LootDrop/ },
  { name: 'movement', file: 'movement', code: /\b(?:CharacterController|linearVelocity\w*|AddForce\w*)\b/ },
  { name: 'input', file: 'input-response', code: /\bInputAction\w*|\bInput\.Get|\bWasPressedThisFrame\b/ },
  { name: 'effects', file: 'visual-feedback', code: /\b(?:ParticleSystem|VisualEffect|TrailRenderer)\b/ },
  { name: 'vibration', file: 'haptics', code: /\b(?:SetMotorSpeeds|SendHapticImpulse|HapticImpulse\w*)\b|\bHandheld\.Vibrate/ },
  { name: 'sound', file: 'sound', code: /\b(?:AudioSource|PlayOneShot|AudioResource)\b/ },
  { name: 'character animation', file: 'animation-motion', code: /\.(?:SetTrigger|CrossFade\w*)\(/ },
];

/**
 * One line that names the game feel pages for what a .cs file does, each page once per session and two per edit, so a later edit
 * can still bring a new page. Reads the edited file and marks the pages through {@link unannounced}.
 * @param {string} file The absolute path of the edited .cs file.
 * @param {string|undefined} sessionId The name of `sessionKey` in project-config.cjs, or the hook's `session_id`.
 * @param {string} root The plugin root.
 * @returns {string} The line, starting with a space, or `''` for tests, internal code and pages named before.
 */
function feelHint(file, sessionId, root) {
  if (/[\\/]Tests?[\\/]/.test(file)) return '';
  let code;
  try { code = fs.readFileSync(file, 'utf8'); } catch { return ''; } // Moved or deleted since the edit.
  const fresh = unannounced(FEEL.filter(f => f.code.test(code)).map(f => ({ ...f, name: `game feel: ${f.name}` })), sessionId, 2);
  if (!fresh.length) return '';
  return ` The player notices this code (${fresh.map(f => f.name.slice(11)).join(', ')}): unless you read them for this task, check it against ` +
    `${fresh.map(f => topicPath(root, `game-feel/${f.file}.md`)).join(' and ')}. Unasked, only the basic response belongs in it; adding nothing can be right.`;
}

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
 * Reads and rewrites the marker file `unity-handbook-authoring-<session>` in the OS temp folder. Without a session id every
 * area counts as new and nothing is written; a failed write is ignored, so the areas are still announced.
 * @template {{name: string}} T
 * @param {T[]} areas The areas that matched; only their `name` is read.
 * @param {string|undefined} sessionId The name of `sessionKey` in project-config.cjs, or the hook's `session_id`.
 * @param {number} [limit] At most this many areas; the others stay unmarked for a later call.
 * @returns {T[]} The areas from `areas` not announced before in this session.
 */
function unannounced(areas, sessionId, limit = Infinity) {
  const session = String(sessionId ?? '').replace(/[^\w-]/g, '');
  if (!session) return areas.slice(0, limit);
  const marker = path.join(os.tmpdir(), `unity-handbook-authoring-${session}`);
  let seen = [];
  try { seen = fs.readFileSync(marker, 'utf8').split('\n'); } catch { /* First announcement this session. */ }
  const fresh = areas.filter(a => !seen.includes(a.name)).slice(0, limit);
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
    `the topics they link (techniques, templates, performance) apply too. Leave other categories closed.` +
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

module.exports = { AREAS, FEEL, unannounced, message, topicPath, featureHint, feelHint };
