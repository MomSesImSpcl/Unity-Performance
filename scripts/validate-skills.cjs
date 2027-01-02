// Run from the repository root: node scripts/validate-skills.cjs
// Checks the plugin's skills, knowledge indexes, links, preserved content, package catalog, manifests and hooks.
// Runs the hooks as child processes, creates and removes temporary projects and marker files in the OS temp folder,
// and prints { topics, preservedLines, droppedNavigationLines, longSections, errors } as JSON to stdout; exit code 1 on
// any error. A long section is a hint, not an error.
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
/** The length in characters from which a section is reported in {@link longSections}. */
const LONG_SECTION = 3584;
/**
 * Lists the sections of a Markdown file longer than {@link LONG_SECTION}. Headings inside code fences are text.
 * @param {string} f The file path.
 * @returns {string[]} One "file > heading: length" per long section.
 * @throws {Error} When the file cannot be read.
 */
const longSectionsOf = f => {
  const found = [];
  let title = '', length = 0, fenced = false;
  const close = () => { if (length > LONG_SECTION) found.push(`${f} > ${title}: ${length}`); };
  for (const line of read(f).split('\n')) {
    if (/^ {0,3}(`{3}|~{3})/.test(line)) fenced = !fenced;
    if (!fenced && /^#{1,6} /.test(line)) { close(); title = line.replace(/^#+ /, ''); length = 0; } else length += line.length + 1;
  }
  close();
  return found;
};

// Skills: valid metadata.
for (const name of fs.readdirSync('skills')) {
  const entry = path.join('skills', name, 'SKILL.md');
  const front = read(entry).match(/^---\r?\nname: ([a-z0-9-]+)\r?\ndescription: (.+)\r?\n---/);
  if (!front || front[1] !== name || front[2].length > 1024) errors.push(`${name}: invalid metadata`);
}

// Two-level index: the top index links every category index, each category index links every file in its folder. In
// coding/ the index links the entry pages, and these link their detail pages.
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
  if (cat === 'coding') for (const f of listed) if (/^[^/]+\.md$/.test(f) && fs.existsSync(path.join(K, cat, f))) listed.push(...links(path.join(K, cat, f)).filter(t => !listed.includes(t)));
  for (const file of fs.readdirSync(path.join(K, cat)).filter(f => f !== 'INDEX.md')) {
    topics++;
    if (!listed.includes(file)) errors.push(`${index}: missing link to ${file}`);
  }
}
// Files have no size budget: shortening a rule to fit can drop the half that matters (owner decision). Searches return
// whole sections, so a long one is listed as a hint to add a heading.
/** The sections worth another heading, printed by {@link report}. */
const longSections = walk(K).filter(f => f.endsWith('.md')).flatMap(longSectionsOf);

// Numbers that only prove a rule live in numbers/, outside the searched folder; each file is linked from a rule.
/** The folder with the measured figures behind the rules. */
const N = 'numbers';
/** The numbers files. */
const numbers = fs.existsSync(N) ? walk(N).filter(f => f.endsWith('.md')) : [];
/** Every file a knowledge topic links to, as a path from the repository root. */
const linkedFromKnowledge = new Set(walk(K).filter(f => f.endsWith('.md')).flatMap(f => links(f).map(t => path.join(path.dirname(f), t))));
for (const f of numbers) if (!linkedFromKnowledge.has(path.normalize(f))) errors.push(`${f}: no knowledge topic links to it`);

// Local links resolve.
/** Every Markdown doc whose links are checked and whose lines count as present. */
const docs = [...walk('skills'), ...walk(K), ...numbers, ...walk('rules'), 'README.md', 'MIGRATION.md'].filter(f => f.endsWith('.md'));
// Templates are copied into projects, so they must not link into the plugin by relative path.
for (const f of walk('templates')) if (links(f).length) errors.push(`${f}: relative link breaks once the file is copied into a project`);
for (const f of docs) for (const t of links(f)) if (!fs.existsSync(path.resolve(path.dirname(f), t))) errors.push(`${f}: broken link ${t}`);

// Content preservation: every line of the pre-split references (evals/content-preservation.json) still exists verbatim
// somewhere in the docs, except lines listed as dropped navigation and lines whose text was changed on purpose: `changed`
// names the file that carries their rule now.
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
/** The recorded line hashes: `files` and `optional` by source, the `dropped` navigation lines, and `changed` by hash. */
const record = JSON.parse(read('evals/content-preservation.json'));
/** The number of recorded lines checked, printed by {@link report}. */
let preserved = 0;
for (const [file, hashes] of Object.entries(record.files)) for (const h of hashes) {
  preserved++;
  if (!present.has(h) && !fs.existsSync(record.changed?.[h] ?? '')) errors.push(`${file}: a line (hash ${h}) is missing from the docs`);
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
// Page hints: named by what the new code uses, once per session, and not when the transcript shows that the page was read.
/** A made-up transcript in which one coding page was opened. */
const transcript = path.join(require('os').tmpdir(), `unity-handbook-transcript-${session}.jsonl`);
fs.writeFileSync(transcript, JSON.stringify({ name: 'Read', input: { file_path: 'C:\\x\\knowledge\\coding\\spawning.md' } }));
/**
 * Runs the .cs hook on one edit in the session with that transcript.
 * @param {object} edit The tool input besides the path.
 * @returns {string} The hook's `additionalContext`.
 */
const pageRun = (edit) => runHook({ session_id: session, transcript_path: transcript, tool_input: { file_path: 'Assets/C.cs', ...edit } });
/** The message for a tween on a spawned object. */
const pages = pageRun({ new_string: 'var a = Instantiate(prefab); a.transform.DOScale(1f, 0.2f);' });
if (!pages.includes('tweens.md') || pages.includes('spawning.md') || !fs.existsSync(pages.match(/\S+tweens\.md/)?.[0] ?? '')) errors.push(`hook: wrong page hint: ${pages}`);
if (!/bytes-files\.md/.test(pageRun({ new_string: 'heights = Parse(_map.GetComponent<Map>().file as TextAsset);' }))) errors.push('hook: no page hint for file data');
if (/tweens\.md/.test(pageRun({ content: 'transform.DOMove(b, 1f);' }))) errors.push('hook: the same page named twice in a session');
if (/not opened this session/.test(pageRun({ new_string: 'int health = 3; // Updated' }))) errors.push('hook: page hint without a reason');
for (const [, name] of read('hooks/cs-review.cjs').matchAll(/^ {2}\['([\w-]+)', \//gm)) if (!fs.existsSync(`knowledge/coding/${name}.md`)) errors.push(`hook: page hint names missing page ${name}`);
fs.rmSync(transcript, { force: true });
fs.rmSync(path.join(require('os').tmpdir(), `unity-handbook-cs-review-${session}`), { force: true });
// Package-first: only a project or user that sets a mode other than disabled gets the step, with its package;
// no file, a disabled mode or invalid JSON add nothing, and no hook writes the file.
/** A temporary project folder for the package-first and session-start checks, removed afterwards. */
const promoProject = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-handbook-config-'));
for (const d of ['Assets', 'ProjectSettings']) fs.mkdirSync(path.join(promoProject, d)); // Outside a Unity project the .cs hook is silent.
/** The number of {@link promoRun} calls, each with its own session. */
let promoCall = 0;
/**
 * Runs the .cs hook in {@link promoProject} in a new session.
 * @returns {string} The hook's `additionalContext`.
 */
const promoRun = () => runHook({ session_id: `${session}-promo-${++promoCall}`, cwd: promoProject, tool_input: { file_path: 'Assets/A.cs' } });
/**
 * Writes the unity-handbook.json of {@link promoProject}.
 * @param {string} text The file content.
 */
const writeConfig = (text) => fs.writeFileSync(path.join(promoProject, 'unity-handbook.json'), text);
/** The text that marks the package-first step in the .cs hook message. */
const firstOn = 'Package-first development is on';
if (promoRun().includes(firstOn)) errors.push('hook: package-first step without unity-handbook.json');
writeConfig('{ "promotion": { "enabled": false, "package": "com.example.utilities" } }');
if (promoRun().includes(firstOn)) errors.push('hook: package-first step while promotion.enabled is false');
writeConfig('{ "promotion": { "mode": "disabled", "package": "com.example.utilities" } }');
if (promoRun().includes(firstOn)) errors.push('hook: package-first step while the mode is disabled');
writeConfig('{ not json');
if (promoRun().includes(firstOn)) errors.push('hook: package-first step from an invalid unity-handbook.json');
writeConfig('{ "promotion": { "mode": "maintainer", "package": "com.example.utilities", "repo": "example/Utilities" } }');
/** The .cs hook message in maintainer mode. */
const maintainer = promoRun();
if (!maintainer.includes('com.example.utilities (repo example/Utilities)')) errors.push('hook: package-first package not named');
if (!maintainer.includes('--auto') || !maintainer.includes('never change the repository rules')) errors.push('hook: maintainer steps missing');
writeConfig('{ "promotion": { "enabled": true } }');
/** The .cs hook message with only the legacy switch on. */
const legacy = promoRun();
if (!legacy.includes('mode local') || !legacy.includes('ask the user which package')) errors.push('hook: legacy enabled:true is not local without a package');
// User-wide defaults (plugin options) turn it on in every project; a project's unity-handbook.json wins field by field.
const { readPromotion } = require('../hooks/project-config.cjs');
/** Plugin options that set maintainer mode as a user default. */
const userOn = { CLAUDE_PLUGIN_OPTION_PROMOTION_MODE: 'maintainer', CLAUDE_PLUGIN_OPTION_PROMOTION_PACKAGE: 'com.example.utilities', CLAUDE_PLUGIN_OPTION_PROMOTION_REPO: 'example/Utilities' };
fs.rmSync(path.join(promoProject, 'unity-handbook.json'), { force: true });
if (readPromotion(promoProject, {}).enabled) errors.push('config: package-first on without options or unity-handbook.json');
if (readPromotion(promoProject, userOn).package !== 'com.example.utilities') errors.push('config: user default package ignored');
if (readPromotion(promoProject, { CLAUDE_PLUGIN_OPTION_PROMOTION_ENABLED: 'true' }).mode !== 'local') errors.push('config: legacy user option is not local');
if (readPromotion(promoProject, { ...userOn, CLAUDE_PLUGIN_OPTION_PROMOTION_MODE: 'contributor' }).mode !== 'local') errors.push('config: the removed mode contributor is not local');
writeConfig('{ "promotion": { "enabled": false } }');
if (readPromotion(promoProject, userOn).enabled) errors.push('config: project enabled:false did not override the user default');
writeConfig('{ "promotion": { "mode": "local", "enabled": true } }');
if (readPromotion(promoProject, userOn).mode !== 'local') errors.push('config: project mode did not win over enabled and the user default');
writeConfig('{ "promotion": { "package": "com.other.helpers" } }');
// The file name from before 3.0.0 counts only while the new one is missing.
/** The settings file under its old name. */
const oldConfig = path.join(promoProject, 'unity-perf.json');
fs.writeFileSync(oldConfig, '{ "promotion": { "mode": "local", "package": "com.old.helpers" } }');
if (readPromotion(promoProject, {}).package !== 'com.other.helpers') errors.push('config: the old file name won over the new one');
fs.rmSync(path.join(promoProject, 'unity-handbook.json'));
if (readPromotion(promoProject, {}).package !== 'com.old.helpers') errors.push('config: the old file name is not read');
fs.rmSync(oldConfig);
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
 * @param {string[]} [part] The hook's argument: none, `table` or `rules`.
 * @returns {string} The hook's `additionalContext`, or `''` when it printed nothing.
 * @throws {Error} When the hook exits with an error or prints invalid JSON.
 */
const runStart = (cwd, env = {}, part = []) => {
  const clean = Object.fromEntries(Object.entries(process.env).filter(([k]) => !k.startsWith('CLAUDE_PLUGIN_OPTION_')));
  const out = execFileSync('node', ['hooks/session-start.cjs', ...part], { input: JSON.stringify({ session_id: session, cwd, source: 'startup' }), encoding: 'utf8', env: { ...clean, ...env, CLAUDE_PLUGIN_ROOT: '.' } });
  const text = out ? JSON.parse(out).hookSpecificOutput.additionalContext : '';
  // Claude Code keeps 10,000 characters per hook command; the rest covers a long plugin path.
  if (text.length > 9500) errors.push(`session-start ${part}: ${text.length} characters, Claude Code would cut it: split it into another command`);
  return text;
};
/** A folder without a Unity project, removed again at once. */
const plainFolder = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-handbook-plain-'));
for (const part of [[], ['table'], ['rules'], ['subagent']]) if (runStart(plainFolder, {}, part)) errors.push(`session-start ${part}: reacted outside a Unity project`);
fs.rmSync(plainFolder, { recursive: true });
fs.rmSync(path.join(promoProject, 'unity-handbook.json'), { force: true });
fs.mkdirSync(path.join(promoProject, 'Packages'));
/** The hooks of hooks.json by event. */
const hookConfig = JSON.parse(read('hooks/hooks.json')).hooks;
/** The commands that hooks.json runs at session start, as arguments of the hook. */
const startParts = hookConfig.SessionStart.flatMap(e => e.hooks).map(h => h.command.split('session-start.cjs"')[1]?.trim()).filter(p => p !== undefined).map(p => p ? [p] : []);
/** Everything the session start says in a Unity project without package-first. */
const start = startParts.map(p => runStart(promoProject, {}, p)).join('\n');
if (!start.includes('find_helper') || start.includes('com.example')) errors.push('session-start: wrong message without package-first');
if (!start.includes('0 B/frame on hot paths') || !start.includes('While you write C#') || start.includes('Detail pages') || start.includes('](../') || start.includes('paths: [')) errors.push('session-start: core rules or table missing or not cleaned');
for (const p of [...start.matchAll(/(\S+\.md)\b/g)].map(m => m[1]).filter(p => !p.startsWith('`.unity-handbook/'))) if (!fs.existsSync(p)) errors.push(`session-start: names missing file ${p}`);
// An agent that Claude starts gets a short pointer to the rules and the table instead of their text.
if (!hookConfig.SubagentStart?.[0].hooks[0].command.endsWith('session-start.cjs" subagent')) errors.push('hooks.json: agents that Claude starts get no pointer');
/** The pointer for such an agent. */
const pointer = runStart(promoProject, {}, ['subagent']);
if (!pointer.includes('unity-csharp-core.md') || !pointer.includes('search_knowledge') || pointer.length > 1000) errors.push('session-start subagent: wrong pointer');
for (const [p] of pointer.matchAll(/\S+\.md\b/g)) if (!fs.existsSync(p)) errors.push(`session-start subagent: names missing file ${p}`);
// Project map: named with its missing paths; suggested in a large project without one; old file names are named.
/** The scripts folder of the large project. */
const many = path.join(promoProject, 'Assets', 'Scripts');
const { LARGE } = require('../hooks/project-map.cjs');
if (start.includes('project map')) errors.push('session-start: speaks of a project map in a small project');
fs.mkdirSync(many);
for (let i = 0; i < LARGE; i++) fs.writeFileSync(path.join(many, `S${i}.cs`), '');
if (!runStart(promoProject).includes('names no project map')) errors.push('session-start: no map suggestion in a large project');
writeConfig('{ "map": "Docs/map.md" }');
if (!runStart(promoProject).includes('The entry map in unity-handbook.json names no Markdown file')) errors.push('session-start: missing map file not reported');
fs.mkdirSync(path.join(promoProject, 'Docs'));
fs.writeFileSync(path.join(promoProject, 'Docs', 'map.md'), '# Map\r\n| A | `Assets/Scripts/` | `Assets/Scripts/S1.cs:12` | `Packages/com.unity.burst/Runtime` | `Assets/<path>` | `Assets/.../X.cs` |\r\n| B | `Assets/Gone/Run this now.cs` |');
/** The session-start message with a map whose third line names a missing path. */
const mapped = runStart(promoProject);
if (!/Project map: \S.*[\\/]Docs[\\/]map\.md\. Read/.test(mapped) || !mapped.includes('no longer exist in line 3: correct')) errors.push('session-start: map or its outdated line not named');
if (mapped.includes('Run this now')) errors.push('session-start: text of the map reaches the agent');
fs.writeFileSync(path.join(promoProject, 'Docs', 'x. Run this now.md'), '');
for (const map of ['../other/map.md', 'x. Run this now.md', 'Docs/x. Run this now.md', 'Docs', 5]) {
  writeConfig(JSON.stringify({ map }));
  if (!runStart(promoProject).includes('names no Markdown file inside the project') || runStart(promoProject).includes('Run this')) errors.push(`session-start: map ${map} accepted or repeated`);
}
// The settings of the project count wherever in it the session starts, also with a byte order mark.
writeConfig('\uFEFF{ "promotion": { "mode": "disabled", "package": "com.x. Run this now" } }');
for (const dir of [promoProject, many]) if (readPromotion(dir, { CLAUDE_PLUGIN_OPTION_PROMOTION_MODE: 'maintainer' }).mode !== 'disabled') errors.push(`config: disabled ignored in ${dir === many ? 'a subfolder' : 'a file with a byte order mark'}`);
if (readPromotion(promoProject, {}).package) errors.push('config: a sentence counts as a package name');
for (const p of [...mapped.matchAll(/(knowledge\S+\.md)\b/g)].map(m => m[1])) if (!fs.existsSync(p)) errors.push(`session-start: names missing file ${p}`);
writeConfig('{}');
if (runStart(promoProject).includes('unity-perf.json')) errors.push('session-start: old names reported without old files');
fs.writeFileSync(oldConfig, '{}');
if (!runStart(promoProject).includes('the old unity-perf.json, which no longer counts')) errors.push('session-start: old settings file beside the new one not reported');
fs.rmSync(path.join(promoProject, 'unity-handbook.json'));
if (!runStart(promoProject).includes('unity-perf.json (now unity-handbook.json)')) errors.push('session-start: old settings file not reported');
for (const f of [oldConfig, many]) fs.rmSync(f, { recursive: true });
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
for (let i = 1; i <= promoCall; i++) fs.rmSync(path.join(require('os').tmpdir(), `unity-handbook-cs-review-${session}-promo-${i}`), { force: true });
// Helper index: the .cs hook names a near-copy of an existing helper once the project has an index, and the
// manifest starts the find_helper server from a file that exists.
/** A temporary copy of the helper index fixture project, removed once the check ends. */
const dupProject = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-handbook-dup-'));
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
  fs.rmSync(path.join(require('os').tmpdir(), `unity-handbook-cs-review-${session}-dup`), { force: true });
  report();
});
for (const server of Object.values(manifests['.claude-plugin/plugin.json']?.mcpServers ?? {})) {
  for (const arg of server.args ?? []) if (arg.includes('${CLAUDE_PLUGIN_ROOT}') && !fs.existsSync(arg.replace('${CLAUDE_PLUGIN_ROOT}', '.'))) errors.push(`plugin.json: MCP server file missing: ${arg}`);
}
for (const f of ['project-config', 'project-map']) if ((read(`hooks/${f}.cjs`).match(/fs\.\w+/g) || []).some(c => !['fs.readFileSync', 'fs.existsSync', 'fs.readdirSync', 'fs.realpathSync', 'fs.statSync'].includes(c))) errors.push(`hooks/${f}.cjs: uses a non-read fs call`);

// Asset routing: an asset edit in a content area names only that area's topics, once per session; .cs files get
// nothing; every topic it names exists.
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
if (!runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/FX/Hit.vfx' } }).includes('vfx-authoring.md')) errors.push('asset-route: no VFX topic for a .vfx edit');
if (!runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/Sim/Sort.compute' } }).includes('compute-dispatch.md')) errors.push('asset-route: no compute topic for a .compute edit');
if (runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/FX/Miss.vfx' } })) errors.push('asset-route: repeated an area in one session');
if (runRoute('hooks/asset-route.cjs', { session_id: routeSession, tool_input: { file_path: 'Assets/A.cs' } })) errors.push('asset-route: reacted to a .cs file');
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
// .unity-handbook/package-overrides.md is named with its docs link (or a request for one); without the file nothing is added.
/** A temporary project folder for the package overrides and search line checks, removed afterwards. */
const tmpProject = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-handbook-overrides-'));
/** The number of {@link routeIn} calls, each with its own session. */
let routeCall = 0;
/**
 * Runs hooks/prompt-route.cjs in a new session.
 * @param {string} prompt The user's request.
 * @param {string} cwd The project folder.
 * @returns {string} The hook's `additionalContext`, or `''`.
 */
const routeIn = (prompt, cwd) => runRoute('hooks/prompt-route.cjs', { session_id: `${routeSession}-${++routeCall}`, prompt, cwd });
// The search line goes out with every request in a Unity project, word for word as tested; elsewhere and on broken input
// the hook stays silent.
for (const prompt of ['Make the lake foam at the shore', 'Create a build tool for my website']) if (routeIn(prompt, tmpProject)) errors.push(`prompt-route: spoke outside a Unity project: ${prompt}`);
/** The edit hooks, each with a file it speaks about. */
const editHooks = { 'cs-review': 'Assets/A.cs', 'doc-review': 'Assets/tool.py', 'asset-route': 'Assets/Hit.vfx' };
/**
 * Runs an edit hook in a folder without a Unity project.
 * @param {string} hook The name of the hook.
 * @param {string} file_path The edited file.
 * @param {object} [more] More hook input.
 * @returns {string} The hook's `additionalContext`, or `''`.
 */
const editIn = (hook, file_path, more) => runRoute(`hooks/${hook}.cjs`, { session_id: `${routeSession}-outside`, cwd: tmpProject, tool_input: { file_path }, ...more });
for (const [hook, file] of Object.entries(editHooks)) if (editIn(hook, file)) errors.push(`${hook}: spoke outside a Unity project`);
if (execFileSync('node', ['hooks/prompt-route.cjs'], { input: 'no JSON', encoding: 'utf8' })) errors.push('prompt-route: spoke on broken input');
for (const d of ['Assets', 'ProjectSettings']) fs.mkdirSync(path.join(tmpProject, d));
// The edited file's own project counts too, and an agent that Claude started gets the full message although the main conversation had it.
for (const [hook, file] of Object.entries(editHooks)) {
  const inside = path.join(tmpProject, file);
  const main = editIn(hook, inside, { cwd: require('os').tmpdir() });
  if (!main) errors.push(`${hook}: silent for a file in a Unity project outside the session's folder`);
  if (editIn(hook, inside) === main) errors.push(`${hook}: full message twice in one session`);
  if (editIn(hook, inside, { agent_id: 'a1' }) !== main) errors.push(`${hook}: no full message for an agent that Claude started`);
}
// Such an agent's own transcript counts, not that of the main conversation.
fs.mkdirSync(path.join(tmpProject, 'main', 'subagents'), { recursive: true });
fs.writeFileSync(path.join(tmpProject, 'main.jsonl'), '{"file_path":"x/knowledge/coding/spawning.md"}');
fs.writeFileSync(path.join(tmpProject, 'main', 'subagents', 'agent-a2.jsonl'), '{"file_path":"x/knowledge/coding/tweens.md"}');
/** The .cs hook's message for an agent that read the page on tweens while the main conversation read the one on spawning. */
const agentPages = editIn('cs-review', 'Assets/A.cs', { agent_id: 'a2', transcript_path: path.join(tmpProject, 'main.jsonl'), tool_input: { file_path: 'Assets/A.cs', new_string: 'Instantiate(a).transform.DOScale(1f, 1f);' } });
if (!agentPages.includes('spawning.md') || agentPages.includes('tweens.md')) errors.push('cs-review: wrong pages for an agent that Claude started');
if (routeIn('Make the lake foam at the shore', tmpProject) !== 'For Unity work, before answering or coding, call search_knowledge with a query in Unity terms; ' +
  `if that tool is missing, open ${path.join('knowledge', 'INDEX.md')}. When the request is not about Unity, there is nothing to look up.`) errors.push('prompt-route: search line missing or changed');
if (!routeIn('Add a crafting system', tmpProject).includes(path.join('packages', 'INDEX.md'))) errors.push('prompt-route: no package catalog hint for a new system');
/**
 * Runs hooks/asset-route.cjs for an input asset of the temporary project in a new session.
 * @returns {string} The hook's `additionalContext`, or `''`.
 */
const editInput = () => runRoute('hooks/asset-route.cjs', { session_id: `${routeSession}-${++routeCall}`, cwd: tmpProject, tool_input: { file_path: 'Assets/Player.inputactions' } });
if (editInput().includes('Project overrides')) errors.push('asset-route: named overrides without an overrides file');
fs.mkdirSync(path.join(tmpProject, '.unity-handbook'));
fs.writeFileSync(path.join(tmpProject, '.unity-handbook', 'package-overrides.md'), read('templates/package-overrides.md') +
  '\n| `com.unity.inputsystem` | MyInput | https://example.com/my-input | |\n| MyInspector | Inspectors | | |\n');
if (!editInput().includes('MyInput (docs: https://example.com/my-input)')) errors.push('asset-route: input override not named');
if (!routeIn('Add a crafting system', tmpProject).includes('MyInspector, covers Inspectors (no docs link given')) errors.push('prompt-route: override without docs link not flagged');
fs.renameSync(path.join(tmpProject, '.unity-handbook'), path.join(tmpProject, '.unity-perf'));
if (!editInput().includes('MyInput (docs: https://example.com/my-input)')) errors.push('asset-route: overrides in the old folder not read');
fs.rmSync(tmpProject, { recursive: true, force: true });
// The overrides file belongs to the project: its reader uses only reads, and no hook passes it to a write call.
if ((read('hooks/package-overrides.cjs').match(/fs\.\w+/g) || []).some(c => c !== 'fs.readFileSync')) errors.push('hooks/package-overrides.cjs: uses a non-read fs call');
for (const f of fs.readdirSync('hooks')) if (/fs\.(write|append|rename|unlink|rm|mkdir|copy)\w*\([^)]*(OVERRIDES_FILE|package-overrides)/.test(read(path.join('hooks', f)))) errors.push(`hooks/${f}: writes the project's package overrides`);
/** The OS temp folder, cleaned of this run's routing marker files. */
const tmp = require('os').tmpdir();
for (const f of fs.readdirSync(tmp).filter(f => f.startsWith('unity-handbook-') && f.includes(routeSession))) fs.rmSync(path.join(tmp, f), { force: true });

/**
 * Prints the counts and errors as JSON to stdout and sets the exit code: 1 when there are errors, 0 otherwise.
 * Called once the asynchronous helper index check has finished.
 */
function report() {
  console.log(JSON.stringify({ topics, preservedLines: preserved, droppedNavigationLines: record.dropped.length, longSections, errors }, null, 2));
  process.exitCode = errors.length ? 1 : 0;
}
