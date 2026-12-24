// Run from the repository root: node scripts/validate-skills.cjs
// Checks the plugin's skills, knowledge indexes, links, preserved content, package catalog, manifests and hooks.
// Runs the hooks as child processes, creates and removes temporary projects and marker files in the OS temp folder,
// and prints { topics, preservedLines, droppedNavigationLines, errors } as JSON to stdout; exit code 1 on any error.
const fs = require('fs');
const path = require('path');
const crypto = require('crypto');
const { execFileSync } = require('child_process');
/** Every problem found, one message each; printed by {@link report}. */
const errors = [];
/**
 * Reads a text file.
 * @param {string} f The file path.
 * @returns {string} The file's UTF-8 text.
 * @throws {Error} When the file cannot be read.
 */
const read = f => fs.readFileSync(f, 'utf8');
/**
 * Returns a file's size.
 * @param {string} f The file path.
 * @returns {number} The size in bytes.
 * @throws {Error} When the file does not exist.
 */
const size = f => fs.statSync(f).size;
/**
 * Lists every file below a folder, recursively.
 * @param {string} d The folder.
 * @returns {string[]} The file paths, joined onto `d`.
 * @throws {Error} When a folder cannot be read.
 */
const walk = d => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name)]);
/**
 * Returns the local Markdown link targets of a file.
 * @param {string} f The file path.
 * @returns {string[]} The targets without `#` anchors; external URLs and anchor-only links are left out.
 * @throws {Error} When the file cannot be read.
 */
const links = f => [...read(f).matchAll(/\[[^\]]*\]\(([^)]+)\)/g)].map(m => m[1].split('#')[0]).filter(t => t && !/^[a-z]+:\/\//i.test(t));
/**
 * Adds an error to {@link errors} when the file is missing or larger than its size budget.
 * @param {string} f The file path.
 * @param {number} max The budget in bytes.
 */
const budget = (f, max) => { if (!fs.existsSync(f)) errors.push(`${f}: missing`); else if (size(f) > max) errors.push(`${f}: ${size(f)} B over the ${max} B budget`); };

// Skills: valid metadata, small entry points.
for (const name of fs.readdirSync('skills')) {
  const entry = path.join('skills', name, 'SKILL.md');
  const front = read(entry).match(/^---\r?\nname: ([a-z0-9-]+)\r?\ndescription: (.+)\r?\n---/);
  if (!front || front[1] !== name || front[2].length > 1024) errors.push(`${name}: invalid metadata`);
  budget(entry, 4096);
}

// Two-level index: the top index links every category index, each category index links every file in its folder.
/** The knowledge folder. */
const K = 'knowledge';
/** The link targets of the top knowledge index. */
const top = links(path.join(K, 'INDEX.md'));
/** The number of topic files in the category folders, printed by {@link report}. */
let topics = 0;
for (const cat of fs.readdirSync(K).filter(d => fs.statSync(path.join(K, d)).isDirectory())) {
  const index = path.join(K, cat, 'INDEX.md');
  if (!fs.existsSync(index)) { errors.push(`${cat}: missing INDEX.md`); continue; }
  if (!top.includes(`${cat}/INDEX.md`)) errors.push(`${K}/INDEX.md: missing link to ${cat}/INDEX.md`);
  const listed = links(index);
  for (const file of fs.readdirSync(path.join(K, cat)).filter(f => f !== 'INDEX.md')) {
    topics++;
    if (!listed.includes(file)) errors.push(`${index}: missing link to ${file}`);
    if (cat !== 'workflows') budget(path.join(K, cat, file), 3584);
  }
  // zero-gc and measurement get 3072 B so their next splits fit (owner decision).
  budget(index, cat === 'workflows' ? 6144 : ['zero-gc', 'measurement', 'csharp-rules'].includes(cat) ? 3072 : 2560);
}
// The top index grows with every category, so it gets more room than a category index (owner decision).
budget(path.join(K, 'INDEX.md'), 3072);
// The core rules carry their verified conditions in short form, so they get 3900 B (owner decision).
budget(path.join('rules', 'unity-csharp-core.md'), 3900);

// Local links resolve.
/** Every Markdown doc whose links are checked and whose lines count as present. */
const docs = [...walk('skills'), ...walk(K), ...walk('rules'), 'README.md', 'MIGRATION.md'].filter(f => f.endsWith('.md'));
// Templates are copied into projects, so they must not link into the plugin by relative path.
for (const f of walk('templates')) if (links(f).length) errors.push(`${f}: relative link breaks once the file is copied into a project`);
for (const f of docs) for (const t of links(f)) if (!fs.existsSync(path.resolve(path.dirname(f), t))) errors.push(`${f}: broken link ${t}`);

// Content preservation: every line of the pre-split references (evals/content-preservation.json) still exists verbatim
// somewhere in the docs, except lines listed as dropped navigation.
/**
 * Normalizes a line for the preservation check.
 * @param {string} l The line.
 * @returns {string} The line without trailing whitespace and with every link target emptied.
 */
const canon = l => l.trimEnd().replace(/\]\([^)]*\)/g, ']()');
/**
 * Hashes a normalized line.
 * @param {string} l The line from {@link canon}.
 * @returns {string} The first 16 hex digits of its SHA-256.
 */
const hash = l => crypto.createHash('sha256').update(l).digest('hex').slice(0, 16);
/** The hashes of every non-empty normalized line in {@link docs}. */
const present = new Set(docs.flatMap(f => read(f).split('\n').map(canon).filter(Boolean).map(hash)));
/** The recorded line hashes: `files` and `optional` by source, and the `dropped` navigation lines. */
const record = JSON.parse(read('evals/content-preservation.json'));
/** The number of recorded lines checked, printed by {@link report}. */
let preserved = 0;
for (const [file, hashes] of Object.entries(record.files)) for (const h of hashes) {
  preserved++;
  if (!present.has(h)) errors.push(`${file}: a line (hash ${h}) is missing from the docs`);
}
// Optional categories may be deleted in a fork; while their folder exists, their lines must be intact too.
for (const [cat, hashes] of Object.entries(record.optional)) if (fs.existsSync(path.join(K, cat))) for (const h of hashes) {
  preserved++;
  if (!present.has(h)) errors.push(`${K}/${cat}: a line (hash ${h}) is missing from the docs`);
}

// Package catalog: every line names a package once, with a docs link and a description.
/** Matches one catalog line: the package name in backticks, linked to its docs, then a description. */
const catalogLine = /^- \[`(com\.unity\.[\w.-]+)`\]\((https?:\/\/[^)]+)\): (.+)$/;
/** The packages already listed, to find one listed twice. */
const seenPackages = new Set();
for (const f of fs.readdirSync(path.join(K, 'packages')).filter(f => f !== 'INDEX.md' && f !== 'replacements.md')) {
  for (const line of read(path.join(K, 'packages', f)).split('\n').filter(l => l.startsWith('- '))) {
    const m = line.match(catalogLine);
    if (!m || /\bTODO\b/.test(m[3])) { errors.push(`${K}/packages/${f}: malformed catalog line: ${line.slice(0, 60)}`); continue; }
    if (seenPackages.has(m[1])) errors.push(`${K}/packages/${f}: ${m[1]} listed twice`);
    seenPackages.add(m[1]);
  }
}

// Manifests parse and agree: the same name, version and description are kept by hand in each.
/** The parsed JSON of each manifest, by path; a file that fails to parse is left out. */
const manifests = {};
for (const file of ['plugin.config.json', '.claude-plugin/plugin.json', '.codex-plugin/plugin.json', '.claude-plugin/marketplace.json']) {
  try { manifests[file] = JSON.parse(read(file)); } catch (e) { errors.push(`${file}: ${e.message}`); }
}
/** The plugin entry of the marketplace manifest, or undefined when it has none. */
const listed = manifests['.claude-plugin/marketplace.json']?.plugins?.[0];
for (const [file, m] of Object.entries({ ...manifests, 'marketplace.json plugins[0]': listed })) {
  if (!m || file === '.claude-plugin/marketplace.json') continue;
  const ref = manifests['plugin.config.json'];
  for (const key of ['name', 'version', 'description']) if (key in m && m[key] !== ref?.[key]) errors.push(`${file}: ${key} differs from plugin.config.json`);
}

// Hook: first .cs edit of a session gets the full check, later ones a reminder; every path it names exists.
/**
 * Runs hooks/cs-review.cjs with the plugin root `.`.
 * @param {object} body The hook input.
 * @returns {string} The hook's `additionalContext`, or `''` when it printed nothing.
 * @throws {Error} When the hook exits with an error or prints invalid JSON.
 */
const runHook = (body) => {
  const out = execFileSync('node', ['hooks/cs-review.cjs'], { input: JSON.stringify(body), encoding: 'utf8', env: { ...process.env, CLAUDE_PLUGIN_ROOT: '.' } }); // Relative root: a space in the clone path would split the paths checked below.
  return out ? JSON.parse(out).hookSpecificOutput.additionalContext : '';
};
/** The session id of the .cs hook runs, unique per validator run. */
const session = `validate-${process.pid}-${Date.now()}`;
/** The .cs hook's first message of the session. */
const first = runHook({ session_id: session, tool_input: { file_path: 'Assets/A.cs' } });
/** The .cs hook's second message of the session. */
const second = runHook({ session_id: session, tool_input: { file_path: 'Assets/B.cs' } });
if (runHook({ session_id: session, tool_input: { file_path: 'README.md' } })) errors.push('hook: reacted to a non-.cs file');
if (!first.includes('documentation rules') || second.length >= first.length) errors.push('hook: unexpected full/reminder messages');
for (const p of [...first.matchAll(/(\S+\.md)\b/g)].map(m => m[1])) if (!fs.existsSync(p)) errors.push(`hook: names missing file ${p}`);
fs.rmSync(path.join(require('os').tmpdir(), `unity-perf-cs-review-${session}`), { force: true });
// Package-first: only a project or user that sets a mode other than disabled gets the step, with its package;
// no file, a disabled mode or invalid JSON add nothing, and no hook writes the file.
/** A temporary project folder for the package-first and session-start checks, removed afterwards. */
const promoProject = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-perf-config-'));
/** The number of {@link promoRun} calls, each with its own session. */
let promoCall = 0;
/**
 * Runs the .cs hook in {@link promoProject} in a new session.
 * @returns {string} The hook's `additionalContext`.
 */
const promoRun = () => runHook({ session_id: `${session}-promo-${++promoCall}`, cwd: promoProject, tool_input: { file_path: 'Assets/A.cs' } });
/**
 * Writes the unity-perf.json of {@link promoProject}.
 * @param {string} text The file content.
 */
const writeConfig = (text) => fs.writeFileSync(path.join(promoProject, 'unity-perf.json'), text);
/** The text that marks the package-first step in the .cs hook message. */
const firstOn = 'Package-first development is on';
if (promoRun().includes(firstOn)) errors.push('hook: package-first step without unity-perf.json');
writeConfig('{ "promotion": { "enabled": false, "package": "com.example.utilities" } }');
if (promoRun().includes(firstOn)) errors.push('hook: package-first step while promotion.enabled is false');
writeConfig('{ "promotion": { "mode": "disabled", "package": "com.example.utilities" } }');
if (promoRun().includes(firstOn)) errors.push('hook: package-first step while the mode is disabled');
writeConfig('{ not json');
if (promoRun().includes(firstOn)) errors.push('hook: package-first step from an invalid unity-perf.json');
writeConfig('{ "promotion": { "mode": "maintainer", "package": "com.example.utilities", "repo": "example/Utilities" } }');
/** The .cs hook message in maintainer mode. */
const maintainer = promoRun();
if (!maintainer.includes('com.example.utilities (repo example/Utilities)')) errors.push('hook: package-first package not named');
if (!maintainer.includes('--auto') || !maintainer.includes('never change the repository rules')) errors.push('hook: maintainer steps missing');
writeConfig('{ "promotion": { "enabled": true } }');
/** The .cs hook message with only the legacy switch on. */
const legacy = promoRun();
if (!legacy.includes('mode contributor') || !legacy.includes('ask the user which package')) errors.push('hook: legacy enabled:true is not contributor without a package');
// User-wide defaults (plugin options) turn it on in every project; a project's unity-perf.json wins field by field.
const { readPromotion } = require('../hooks/project-config.cjs');
/** Plugin options that set maintainer mode as a user default. */
const userOn = { CLAUDE_PLUGIN_OPTION_PROMOTION_MODE: 'maintainer', CLAUDE_PLUGIN_OPTION_PROMOTION_PACKAGE: 'com.example.utilities', CLAUDE_PLUGIN_OPTION_PROMOTION_REPO: 'example/Utilities' };
fs.rmSync(path.join(promoProject, 'unity-perf.json'), { force: true });
if (readPromotion(promoProject, {}).enabled) errors.push('config: package-first on without options or unity-perf.json');
if (readPromotion(promoProject, userOn).package !== 'com.example.utilities') errors.push('config: user default package ignored');
if (readPromotion(promoProject, { CLAUDE_PLUGIN_OPTION_PROMOTION_ENABLED: 'true' }).mode !== 'contributor') errors.push('config: legacy user option is not contributor');
writeConfig('{ "promotion": { "enabled": false } }');
if (readPromotion(promoProject, userOn).enabled) errors.push('config: project enabled:false did not override the user default');
writeConfig('{ "promotion": { "mode": "local", "enabled": true } }');
if (readPromotion(promoProject, userOn).mode !== 'local') errors.push('config: project mode did not win over enabled and the user default');
writeConfig('{ "promotion": { "package": "com.other.helpers" } }');
/** The settings with the user's defaults and a project that sets only the package. */
const mixed = readPromotion(promoProject, userOn);
if (mixed.mode !== 'maintainer' || mixed.package !== 'com.other.helpers' || mixed.repo !== 'example/Utilities') errors.push('config: project fields not merged over user defaults');
// Session start: a Unity project gets the find_helper line before any edit, plus the package state only when
// package-first is on; a non-Unity folder gets nothing.
/**
 * Runs hooks/session-start.cjs with the plugin root `.` and without the plugin options of this environment.
 * @param {string} cwd The project folder passed as the hook's `cwd`.
 * @param {Object<string, string>} [env] Extra environment variables, such as plugin options.
 * @returns {string} The hook's `additionalContext`, or `''` when it printed nothing.
 * @throws {Error} When the hook exits with an error or prints invalid JSON.
 */
const runStart = (cwd, env = {}) => {
  const clean = Object.fromEntries(Object.entries(process.env).filter(([k]) => !k.startsWith('CLAUDE_PLUGIN_OPTION_')));
  const out = execFileSync('node', ['hooks/session-start.cjs'], { input: JSON.stringify({ session_id: session, cwd, source: 'startup' }), encoding: 'utf8', env: { ...clean, ...env, CLAUDE_PLUGIN_ROOT: '.' } });
  return out ? JSON.parse(out).hookSpecificOutput.additionalContext : '';
};
if (runStart(promoProject)) errors.push('session-start: reacted outside a Unity project');
fs.rmSync(path.join(promoProject, 'unity-perf.json'), { force: true });
for (const d of ['Assets', 'ProjectSettings', 'Packages']) fs.mkdirSync(path.join(promoProject, d), { recursive: true });
/** The session-start message for a Unity project without package-first. */
const start = runStart(promoProject);
if (!start.includes('find_helper') || start.includes('com.example')) errors.push('session-start: wrong message without package-first');
for (const p of [...start.matchAll(/(\S+\.md)\b/g)].map(m => m[1])) if (!fs.existsSync(p)) errors.push(`session-start: names missing file ${p}`);
// Project profile: backends set per platform, packages, and a warning when the Unity version is not the rules' target.
if (!start.includes('Unity unknown; scripting backend at each platform default; no Burst or Entities')) errors.push('session-start: wrong profile for an empty project');
fs.writeFileSync(path.join(promoProject, 'ProjectSettings', 'ProjectVersion.txt'), 'm_EditorVersion: 6000.6.11f1\n');
fs.writeFileSync(path.join(promoProject, 'ProjectSettings', 'ProjectSettings.asset'), 'PlayerSettings:\n  scriptingBackend:\n    Android: 1\n    Standalone: 0\n  il2cppCompilerConfiguration: {}\n');
fs.writeFileSync(path.join(promoProject, 'Packages', 'packages-lock.json'), '{ "dependencies": { "com.unity.burst": {} } }');
/** The session-start message for a 6.6 project (not the target) with backends set and Burst. */
const profiled = runStart(promoProject);
if (!profiled.includes('Unity 6000.6.11f1; scripting backend set for Android: IL2CPP, Standalone: Mono') || !profiled.includes('Burst installed') || !profiled.includes('not verified')) errors.push('session-start: wrong profile for a 6.6 project');
fs.writeFileSync(path.join(promoProject, 'ProjectSettings', 'ProjectVersion.txt'), `m_EditorVersion: ${manifests['plugin.config.json'].unity.version}.1f1\n`);
if (runStart(promoProject).includes('not verified')) errors.push('session-start: version warning on the target version');
fs.rmSync(path.join(promoProject, 'Packages', 'packages-lock.json'));
if (!runStart(promoProject, userOn).includes('com.example.utilities is not installed in this project')) errors.push('session-start: no setup suggestion for a missing package');
fs.writeFileSync(path.join(promoProject, 'Packages', 'manifest.json'), '{ "dependencies": { "com.example.utilities": "https://example.com/u.git" } }');
if (!runStart(promoProject, userOn).includes('not as a git submodule')) errors.push('session-start: no convert suggestion for a package from the manifest');
/** The package folder, a git repository standing in for a submodule. */
const subDir = path.join(promoProject, 'Packages', 'com.example.utilities');
fs.mkdirSync(subDir);
execFileSync('git', ['init', '-q', subDir]);
fs.writeFileSync(path.join(subDir, 'package.json'), '{}');
fs.writeFileSync(path.join(subDir, '.git', 'info', 'exclude'), 'package.json\n'); // Keeps the stand-in clean without a commit.
if (runStart(promoProject, userOn).includes('Package checkout')) errors.push('session-start: status for a clean submodule');
fs.writeFileSync(path.join(subDir, 'A.cs'), '');
if (!runStart(promoProject, userOn).includes('uncommitted changes')) errors.push('session-start: uncommitted submodule changes not reported');
// A package repository that is a whole Unity project: a checkout outside Packages/, loaded through a file: dependency.
fs.rmSync(subDir, { recursive: true, force: true });
/** The package folder inside a separate checkout. */
const fileDir = path.join(promoProject, 'External', 'Utilities', 'Packages', 'com.example.utilities');
fs.mkdirSync(fileDir, { recursive: true });
fs.writeFileSync(path.join(fileDir, 'package.json'), '{}');
fs.writeFileSync(path.join(promoProject, 'Packages', 'manifest.json'), '{ "dependencies": { "com.example.utilities": "file:../External/Utilities/Packages/com.example.utilities" } }');
if (!runStart(promoProject, userOn).includes('not as a git submodule')) errors.push('session-start: file: copy outside git reported as editable');
execFileSync('git', ['init', '-q', path.join(promoProject, 'External', 'Utilities')]);
if (!runStart(promoProject, userOn).includes('Package checkout External')) errors.push('session-start: file: checkout status not reported');
fs.rmSync(promoProject, { recursive: true, force: true });
for (let i = 1; i <= promoCall; i++) fs.rmSync(path.join(require('os').tmpdir(), `unity-perf-cs-review-${session}-promo-${i}`), { force: true });
// Helper index: the .cs hook names a near-copy of an existing helper once the project has an index, and the
// manifest starts the find_helper server from a file that exists.
/** A temporary copy of the helper index fixture project, removed once the check ends. */
const dupProject = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-perf-dup-'));
fs.cpSync(path.join('tools', 'helper-index', 'test', 'fixtures', 'Project'), dupProject, { recursive: true });
/** The built helper index bundle. */
const helperIndex = require('../dist/helper-index.cjs');
/** The file the duplicate check writes a near-copy helper into. */
const dupFile = path.join(dupProject, 'Assets', 'Scripts', 'Copy.cs');
helperIndex.refreshIndex(dupProject).then(({ index }) => {
  helperIndex.saveIndex(dupProject, index);
  fs.writeFileSync(dupFile, 'public static class Copy {\n/// <summary>Squared distance between two points, cheaper than Vector3.Distance.</summary>\n' +
    'public static float SqrDistanceBetween(this Vector3 a, in Vector3 b) => (a - b).sqrMagnitude;\n}\n');
  const out = runHook({ session_id: `${session}-dup`, tool_input: { file_path: dupFile } });
  if (!out.includes('Probable duplicate helper: Copy.SqrDistanceBetween')) errors.push('hook: no duplicate warning for a near-copy helper');
}).catch(e => errors.push(`helper index: ${e.message}`)).finally(() => {
  fs.rmSync(dupProject, { recursive: true, force: true });
  fs.rmSync(path.join(require('os').tmpdir(), `unity-perf-cs-review-${session}-dup`), { force: true });
  report();
});
for (const server of Object.values(manifests['.claude-plugin/plugin.json']?.mcpServers ?? {})) {
  for (const arg of server.args ?? []) if (arg.includes('${CLAUDE_PLUGIN_ROOT}') && !fs.existsSync(arg.replace('${CLAUDE_PLUGIN_ROOT}', '.'))) errors.push(`plugin.json: MCP server file missing: ${arg}`);
}
if ((read('hooks/project-config.cjs').match(/fs\.\w+/g) || []).some(c => c !== 'fs.readFileSync')) errors.push('hooks/project-config.cjs: uses a non-read fs call');

// Authoring routing: a request or asset edit in a content area names only that area's topics, once per session;
// unrelated requests and .cs files get nothing; every topic it names exists.
/**
 * Runs a routing hook with the plugin root `.`.
 * @param {string} script The hook script path.
 * @param {object} body The hook input.
 * @returns {string} The hook's `additionalContext`, or `''` when it printed nothing.
 * @throws {Error} When the hook exits with an error or prints invalid JSON.
 */
const runRoute = (script, body) => {
  const out = execFileSync('node', [script], { input: JSON.stringify(body), encoding: 'utf8', env: { ...process.env, CLAUDE_PLUGIN_ROOT: '.' } });
  return out ? JSON.parse(out).hookSpecificOutput.additionalContext : '';
};
/** The session id of the routing hook runs, unique per validator run. */
const routeSession = `validate-route-${process.pid}-${Date.now()}`;
/** The prompt-route message for an animation request. */
const anim = runRoute('hooks/prompt-route.cjs', { session_id: routeSession, prompt: 'Create a walk animation and set up the Animator' });
if (!anim.includes('animation-animator-setup.md') || anim.includes('shaders-')) errors.push('prompt-route: wrong topics for an animation request');
if (runRoute('hooks/prompt-route.cjs', { session_id: routeSession, prompt: 'Add another animation clip' })) errors.push('prompt-route: repeated an area in one session');
if (runRoute('hooks/prompt-route.cjs', { session_id: routeSession, prompt: 'Fix the null reference in Checkout.cs' })) errors.push('prompt-route: reacted to an unrelated request');
if (runRoute('hooks/prompt-route.cjs', { session_id: routeSession, prompt: 'Add a quest log to the save system' }).includes('platforms/xr')) errors.push('prompt-route: a game quest opened XR topics');
for (const [i, prompt] of ['Implement an efficient mobile bloom effect', 'Create a bandwidth-efficient background blur', 'Choose an appropriate format for an HDR intermediate', 'Optimize a temporal effect without excessive ghosting'].entries())
  if (!runRoute('hooks/prompt-route.cjs', { session_id: `${routeSession}-postfx${i}`, prompt }).includes('postfx-review-checklist.md')) errors.push(`prompt-route: no post-processing topics for "${prompt}"`);
if (!runRoute('hooks/prompt-route.cjs', { session_id: routeSession, prompt: 'Add footstep sounds' }).includes('audio-profiler-memory.md')) errors.push('prompt-route: no audio topics for a sound request');
if (!runRoute('hooks/prompt-route.cjs', { session_id: routeSession, prompt: 'Replace Guid with something faster for item IDs' }).includes('library-selection-more.md')) errors.push('prompt-route: no library topic for a Guid request');
if (!runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/FX/Hit.vfx' } }).includes('vfx-authoring.md')) errors.push('asset-route: no VFX topic for a .vfx edit');
if (!runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/Sim/Sort.compute' } }).includes('compute-dispatch.md')) errors.push('asset-route: no compute topic for a .compute edit');
if (runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/A.cs' } })) errors.push('asset-route: reacted to a .cs file');
// Requests to create a visual effect reach the particle indexes, in everyday words too; the agent picks the pages.
/** Requests that must name the particle indexes. */
const effectPrompts = [
  'Create a stylized magical fireball with a spiral trail for a mobile URP game',
  'Create an effect without external textures',
  'Make it snow in my level',
  'Add dust when the character lands',
  'The sword needs a cool swoosh when the player attacks',
  'Coins should fly to the score display when I collect them',
  'The explosion looks too small and flat',
  'Particles show up as squares',
];
for (const prompt of effectPrompts) {
  const context = runRoute('hooks/prompt-route.cjs', { prompt });
  for (const c of ['particle-recipes', 'particle-techniques', 'particle-authoring']) if (!context.includes(path.join(c, 'INDEX.md'))) errors.push(`effect routing: no ${c} index for ${prompt}`);
}
/** Programming requests with effect words that must stay silent. */
const nonEffectPrompts = [
  'Fix the explosion damage calculation in Grenade.cs',
  'Implement a web portal with user authentication',
  'Optimize cloud save and memory streams',
  'Add a waterfall chart to the analytics dashboard',
  'Create an enum for lightning damage',
  'Make this job Burst compatible',
];
for (const prompt of nonEffectPrompts) if (/particle-(?:authoring|recipes|techniques)[\\/]/.test(runRoute('hooks/prompt-route.cjs', { prompt }))) errors.push(`effect routing: reacted to unrelated programming: ${prompt}`);
/** Recipe identity, evidence conventions and construction details stay discoverable. */
const recipeFolder = path.join(K, 'particle-recipes');
for (const file of (fs.existsSync(recipeFolder) ? fs.readdirSync(recipeFolder) : []).filter(f => !['INDEX.md', 'reading-recipes.md'].includes(f))) {
  const text = read(path.join(recipeFolder, file));
  if (!/^ID: fx\.[a-z0-9-]+\./m.test(text) || !text.includes('[Conventions](reading-recipes.md)') || !text.includes('Sources:')) errors.push(`particle recipe: missing identity, conventions or sources: ${file}`);
}
/** The authoring areas module. */
const areas = require('../hooks/authoring-areas.cjs');
for (const area of areas.AREAS) for (const f of area.files) if (!fs.existsSync(areas.topicPath('.', f))) errors.push(`authoring-areas: names missing file ${f}`);
// Package catalog hint and project overrides: a new-feature request names the catalog once per session; an override in
// .unity-perf/package-overrides.md is named with its docs link (or a request for one); without the file nothing is added.
/** A temporary project folder for the package overrides checks, removed afterwards. */
const tmpProject = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-perf-overrides-'));
/** The number of {@link routeIn} calls, each with its own session. */
let routeCall = 0;
/**
 * Runs hooks/prompt-route.cjs in a new session.
 * @param {string} prompt The user's request.
 * @param {string} cwd The project folder.
 * @returns {string} The hook's `additionalContext`, or `''`.
 */
const routeIn = (prompt, cwd) => runRoute('hooks/prompt-route.cjs', { session_id: `${routeSession}-${++routeCall}`, prompt, cwd });
/** Requests about slow or wrong lights and shadows, in technical and in everyday words, with the topic each must open. */
const lightingCases = [
  ['How can I render hundreds of lights efficiently?', 'many-lights.md'],
  ['Why does this point light have such expensive shadows?', 'shadow-atlas.md'],
  ['How can I reduce shadow costs without obvious quality loss?', 'shadow-casters.md'],
  ['How should I stabilize distant directional shadows?', 'shadow-cascades.md'],
  ['Can I replace this dynamic light with a cheaper technique?', 'lighting-approximations.md'],
  ['How can I optimize lighting for a large indoor environment?', 'many-light-scenes.md'],
  ['How can I implement contact-hardening shadows?', 'shadow-filtering-pcss.md'],
  ['How can I optimize dynamic day/night lighting?', 'probe-performance.md'],
  ['How can I reduce the cost of 2D lighting?', '2d-lights-profiling.md'],
  ['Which lighting architecture suits this hardware and scene?', 'rendering-path-selection.md'],
  ['My frame rate drops when I add torches', 'lighting-profiling.md'],
  ['My level needs about 300 lamps at the same time, how do I keep it fast?', 'lighting-profiling.md'],
  ['The sun shadows cost 6 ms on the GPU', 'lighting-profiling.md'],
  ['Shadows look pixelated on the main character', 'shadow-atlas.md'],
  ['Shadows far away crawl and flicker when the camera moves', 'shadow-cascades.md'],
  ['Some lamps stop casting shadows', 'shadow-atlas.md'],
  ['Should I use Forward+ or Deferred for my game?', 'rendering-path-selection.md'],
  ['The lights in my 2D platformer eat the frame time', '2d-lights-profiling.md'],
];
for (const [prompt, topic] of lightingCases) {
  const context = routeIn(prompt, tmpProject);
  if (!context.includes(topic)) errors.push(`lighting route: ${prompt} missing ${topic}`);
  if (context.includes(path.join('lighting', 'INDEX.md'))) errors.push(`lighting route: whole category loaded for ${prompt}`);
  if (context.includes('shadow-filtering-moments.md')) errors.push(`lighting route: unrelated moment research for ${prompt}`);
}
if (routeIn('Fix a null reference in Shadow.cs', tmpProject).includes(path.join('lighting', 'shadow-'))) errors.push('lighting route: filename triggered shadow research');
// Light, torch and shadow as names, prices, colors and wanted looks are no performance problem.
for (const prompt of ['Add a light blue inventory theme', 'Write a PCF downloader for old font files', 'Fix the streetlight prefab name typo', 'Add a torch item to the shop with a price of 50 gold',
  'The Shadow Assassin is too slow in combat', 'The torch on the wall should flicker on purpose', 'Set up the first sun light in a new scene']) {
  if (routeIn(prompt, tmpProject).includes(path.join('knowledge', 'lighting'))) errors.push(`lighting route: opened for "${prompt}"`);
}
for (const prompt of ['My frame rate drops when I add torches', 'Shadows look pixelated on the main character']) {
  if (/particle-recipes|shader-recipes|post-processing/.test(routeIn(prompt, tmpProject))) errors.push(`lighting route: effect or look pages opened for "${prompt}"`);
}
const lightingOnce = `${routeSession}-lighting-once`;
if (!runRoute('hooks/prompt-route.cjs', { session_id: lightingOnce, prompt: 'Investigate shadow atlas fragmentation' }).includes('shadow-atlas.md')) errors.push('lighting route: first atlas request missing');
if (runRoute('hooks/prompt-route.cjs', { session_id: lightingOnce, prompt: 'Investigate shadow atlas fragmentation again' })) errors.push('lighting route: repeated atlas disclosure');
/** Requests for a look or a screen effect, in technical and in everyday words; each must open the recipe index and no performance review. */
const lookRequests = [
  'Create a dark fantasy post-processing profile',
  'Create a smooth transition between two environments',
  'Create a custom Volume-controlled fullscreen effect',
  'Set up SSAO and lens flares',
  'make it look moodier',
  'the colours are washed out',
  'give the scene a warm sunset feeling',
  'blur the background when the inventory is open',
  'the screen edges should go red when I have little life left',
  'Make my game look like an old tube TV',
];
for (const prompt of lookRequests) {
  const result = routeIn(prompt, tmpProject);
  if (!result.includes(path.join('post-processing-recipes', 'INDEX.md'))) errors.push(`look route: no recipe index for "${prompt}"`);
  if (result.includes('postfx-review-checklist.md')) errors.push(`look route: performance review opened for "${prompt}"`);
}
for (const prompt of ['Fix the null reference in Checkout.cs', 'Add a fantasy item to the inventory', 'Add a volume slider for the music', 'Make this class look like the others']) {
  if (routeIn(prompt, tmpProject).includes('post-processing')) errors.push(`look route: opened for "${prompt}"`);
}
if (!routeIn('The game lags with bloom on', tmpProject).includes('postfx-review-checklist.md')) errors.push('look route: a slow effect must open the performance review');
// Look pages and shader pages share everyday words: one request opens one side, the picture as a whole or an object.
for (const [prompt, side] of [['make the whole game look more colorful', 'post-processing-recipes'], ['write a full screen shader that makes the edges freeze', 'post-processing-recipes'],
  ['make the trees in my game look better', 'shader-recipes'], ['give the sword a neon look', 'shader-recipes'], ['make the water look better', 'shader-recipes']]) {
  const result = routeIn(prompt, tmpProject);
  const other = side === 'shader-recipes' ? 'post-processing-' : 'shader-';
  if (!result.includes(side) || result.includes(path.join('knowledge', other))) errors.push(`look or shader route: "${prompt}" must open ${side} only`);
}
// Representative creation requests exercise actual hooks and reject unrelated family expansion.
/** Creation prompt, required topic and optional extra required topic. */
const shaderCreationCases = [
  ['Create a holographic trading card', 'shader-recipes/card-foil.md'],
  ['Create a legendary animated card border', 'shader-recipes/card-borders.md'],
  ['Create a burning card dissolve', 'shader-recipes/card-transitions.md'],
  ['Create a 2D sprite outline compatible with sprite atlases', 'shader-recipes/sprite-outlines.md'],
  ['Create a sprite hit-flash shader', 'shader-recipes/sprite-color.md'],
  ['Create a pixel-perfect palette swapping shader', 'shader-recipes/sprite-color.md'],
  ['Create a UGUI progress bar with rounded corners', 'shader-recipes/ui-meters.md'],
  ['Create an animated UI button highlight', 'shader-recipes/ui-controls.md'],
  ['Create a physically plausible brushed metal', 'shader-recipes/metals.md'],
  ['Create a stylized water shader', 'shader-recipes/water.md'],
  ['Create a transparent refractive crystal', 'shader-recipes/gems-ice.md'],
  ['Create a magical portal', 'shader-recipes/portals-runes.md'],
  ['Create an animated energy shield', 'shader-recipes/energy.md'],
  ['Create a soft particle shader', 'shader-recipes/particle-trails.md'],
  ['Create a custom toon lighting model', 'shader-recipes/toon.md'],
  ['Create an interactive grass shader', 'shader-recipes/vegetation.md'],
  ['Create an animated procedural sky', 'shader-recipes/sky-atmosphere.md'],
  ['Create a full-screen edge detection effect', 'shader-recipes/outlines-selection.md'],
  ['Create a procedural texture using a compute shader', 'shader-authoring/compute.md'],
  ['Create a shader supporting multiple quality levels', 'shader-authoring/workflow.md'],
  ['Create a glowing animated sword for a mobile URP game', 'shader-recipes/energy.md'],
  // Everyday wording without the word "shader".
  ['make the water look better', 'shader-recipes/water.md', 'shader-recipes/INDEX.md'],
  ['add foam where the water meets the shore', 'shader-recipes/water.md'],
  ['make a lava river', 'shader-recipes/liquids.md'],
  ['give the character a toon look', 'shader-recipes/toon.md'],
  ['add an outline to the selected enemy', 'shader-recipes/outlines-selection.md'],
  ['make my trading cards shiny like a rare card when you tilt them', 'shader-recipes/card-foil.md'],
  ['when a card gets destroyed it should burn away from the bottom', 'shader-recipes/dissolve-burning.md', 'shader-recipes/card-transitions.md'],
  ['enemies should blink white for a moment when they get hit', 'shader-recipes/sprite-color.md'],
  ['the ability icon needs a cooldown overlay that sweeps around', 'shader-recipes/ui-meters.md'],
  ['cards should tilt when I hover them', 'shader-recipes/card-tilt-interaction.md'],
  ['make the title text glow gold', 'shader-recipes/text-effects.md'],
  ['make the play button shimmer every few seconds', 'shader-recipes/ui-controls.md'],
  ['the robot armor should look like real scratched steel', 'shader-recipes/metals.md'],
  ['I want see-through crystals that bend what is behind them', 'shader-recipes/gems-ice.md'],
  ['build a swirling gateway the player can step into', 'shader-recipes/portals-runes.md'],
  ['add a bubble shield around the ship that ripples where bullets hit', 'shader-recipes/energy.md'],
  ['the smoke has hard lines where it touches the ground, fix that', 'shader-techniques/depth.md'],
  ['grass should bend away when the player walks through it', 'shader-recipes/vegetation.md'],
  ['I want a sky with moving clouds that goes from day to night', 'shader-recipes/sky-atmosphere.md'],
  ['draw black ink lines around everything on screen', 'shader-recipes/outlines-selection.md'],
  ['the character should fade in as a flickering blue hologram', 'shader-recipes/hologram-cloak.md'],
];
for (const [prompt, ...required] of shaderCreationCases) {
  const result = routeIn(prompt, tmpProject);
  for (const topic of required) if (!result.includes(path.join(...topic.split('/')))) errors.push(`shader creation route: ${prompt} missing ${topic}`);
  if (/sword/.test(prompt)) for (const topic of ['terrain-weather.md', 'skin-eyes-hair.md', 'ui-controls.md', 'sky-atmosphere.md']) if (result.includes(topic)) errors.push(`shader creation route: sword opened unrelated ${topic}`);
}
/** Requests that use the same nouns for code, data or documents. */
const notShaderCases = ['Fix the null reference in Checkout.cs', 'Shuffle the card deck and save its order', 'Rename the Portal class to Gateway in all scripts',
  'The glass bottle prefab has the wrong pivot, fix it', 'Add an outline of the quest system to the design doc', 'Write a unit test for the shield cooldown timer',
  'Add a gold currency counter to the save file', 'Save the water level of the tank between scenes', 'UI button navigation is broken with the gamepad, fix the selection order'];
for (const prompt of notShaderCases) if (routeIn(prompt, tmpProject).includes('shader-')) errors.push(`shader creation route: unrelated request opened shader knowledge: ${prompt}`);
/** Fresh shader-only session checks once-per-session disclosure. */
const shaderRouteSession = `${routeSession}-shader-once`;
if (!runRoute('hooks/prompt-route.cjs', { session_id: shaderRouteSession, prompt: 'Create a holographic trading card' }).includes('card-foil.md')) errors.push('shader creation route: first foil request missing');
if (runRoute('hooks/prompt-route.cjs', { session_id: shaderRouteSession, prompt: 'Adjust the holographic trading card' })) errors.push('shader creation route: foil family repeated in one session');
if (!routeIn('Add a crafting system', tmpProject).includes(path.join('packages', 'INDEX.md'))) errors.push('prompt-route: no package catalog hint for a new system');
if (routeIn('Add rebinding to the input actions', tmpProject).includes('Project overrides')) errors.push('prompt-route: named overrides without an overrides file');
fs.mkdirSync(path.join(tmpProject, '.unity-perf'));
fs.writeFileSync(path.join(tmpProject, '.unity-perf', 'package-overrides.md'), read('templates/package-overrides.md') +
  '\n| `com.unity.inputsystem` | Rewired | https://example.com/rewired | |\n| Odin Inspector | Inspectors | | |\n');
/** The prompt-route message for an input request in a project with an input override. */
const withOverride = routeIn('Add rebinding to the input actions', tmpProject);
if (!withOverride.includes('Rewired (docs: https://example.com/rewired)')) errors.push('prompt-route: input override not named');
if (!routeIn('Add a crafting system', tmpProject).includes('Odin Inspector, covers Inspectors (no docs link given')) errors.push('prompt-route: override without docs link not flagged');
fs.rmSync(tmpProject, { recursive: true, force: true });
// The overrides file belongs to the project: its reader uses only reads, and no hook passes it to a write call.
if ((read('hooks/package-overrides.cjs').match(/fs\.\w+/g) || []).some(c => c !== 'fs.readFileSync')) errors.push('hooks/package-overrides.cjs: uses a non-read fs call');
for (const f of fs.readdirSync('hooks')) if (/fs\.(write|append|rename|unlink|rm|mkdir|copy)\w*\([^)]*(OVERRIDES_FILE|package-overrides)/.test(read(path.join('hooks', f)))) errors.push(`hooks/${f}: writes the project's package overrides`);
/** The OS temp folder, cleaned of this run's routing marker files. */
const tmp = require('os').tmpdir();
for (const f of fs.readdirSync(tmp).filter(f => f.startsWith(`unity-perf-authoring-${routeSession}`))) fs.rmSync(path.join(tmp, f), { force: true });

/**
 * Prints the counts and errors as JSON to stdout and sets the exit code: 1 when there are errors, 0 otherwise.
 * Called once the asynchronous helper index check has finished.
 */
function report() {
  console.log(JSON.stringify({ topics, preservedLines: preserved, droppedNavigationLines: record.dropped.length, errors }, null, 2));
  process.exitCode = errors.length ? 1 : 0;
}
