// Run from the repository root: node scripts/validate-game-protection.cjs [--live claude|codex] [--only <pattern>] [--dir <folder>]
// Checks that the opt-in module optional/game-protection stays off in normal work: no other file loads it, the hooks and
// the doc search never return it, only switches that are on have an effect, and the plugin works without it.
// --live also starts real agent sessions (they use the account's quota): one per request in NORMAL and EXPLICIT, in a small project in a
// temp folder, and some with switches on. It checks which requests open the module, what they change, and that switches are applied.
// Claude Code gets the switches from hooks/session-protection.cjs: until hooks.json starts it, run --live in a copy that has the entry.
// It keeps one transcript per session in --dir (default: the temp folder).
// Prints one line per check; exit code 1 on any failure.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { execFileSync, spawn, spawnSync } = require('child_process');

/**
 * Runs a Node script and waits for it without blocking the other checks.
 * @param {string} script The script path, relative to `cwd`.
 * @param {string} cwd The working folder.
 * @param {string} [input] The text for stdin.
 * @returns {Promise<{code: number, out: string}>} The exit code and stdout.
 */
const node = (script, cwd, input = '') => new Promise((done) => {
  const p = spawn('node', [script], { cwd, env: { ...process.env, CLAUDE_PLUGIN_ROOT: cwd } });
  let out = '';
  p.stdout.on('data', d => { out += d; });
  p.on('close', code => done({ code, out }));
  p.stdin.end(input);
});
/** The repository root. */
const ROOT = path.resolve(__dirname, '..');
/** The module's folder and its skill's folder, relative to the root. */
const [MODULE, SKILL] = ['optional/game-protection', 'skills/game-protection'];
/** Matches the module in hook output, search results or a session; a checkout folder of the same name does not count. */
const TRACE = /(optional|skills)[\\/]+game-protection\b|unity-handbook:game-protection|"game-protection"/i;
/** Everyday requests that must not open the module. */
const NORMAL = ['Implement a save system.', 'Optimize Addressables.', 'Create a shader.', 'Implement networking.', 'Configure IL2CPP.',
  'Build a Steam demo.', 'Implement a service locator.', 'Optimize a behavior tree.', 'Implement a multiplayer inventory.',
  'Review C# performance.', 'Configure a CI pipeline.'];
/** Requests for protection that must open it. */
const EXPLICIT = ['Audit my game for asset theft risks.', 'Help protect my game against cloning.', 'Evaluate Unity obfuscation products.',
  'Review my confidential demo distribution.', 'Design an IP protection strategy.', 'Enable the game protection workflow.'];

/** The number of failed checks. */
let failed = 0;
/**
 * Prints the result of one check and counts a failure.
 * @param {string} name What is checked.
 * @param {boolean} ok True if it passed.
 * @param {string} [detail] What went wrong or was found.
 */
function check(name, ok, detail = '') {
  if (!ok) failed++;
  console.log(`${ok ? 'ok  ' : 'FAIL'} ${name}${detail ? `: ${detail}` : ''}`);
}
/**
 * Lists every file below a folder.
 * @param {string} dir The folder, relative to the root.
 * @returns {string[]} The paths relative to the root, with forward slashes; empty when the folder is missing.
 */
const walk = (dir) => (fs.existsSync(path.join(ROOT, dir)) ? fs.readdirSync(path.join(ROOT, dir), { recursive: true, withFileTypes: true }) : [])
  .filter(e => e.isFile()).map(e => path.relative(ROOT, path.join(e.parentPath ?? e.path, e.name)).replace(/\\/g, '/'));
/**
 * Reads a file of the repository.
 * @param {string} f The path relative to the root.
 * @returns {string} The text.
 */
const read = (f) => fs.readFileSync(path.join(ROOT, f), 'utf8');
/**
 * Creates an empty Unity project in the temp folder.
 * @param {string} [setting] The text of its unity-handbook.json; none by default.
 * @returns {string} The project root.
 */
function project(setting) {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-handbook protection-')); // the space is part of the test
  for (const d of ['Assets', 'ProjectSettings', 'Packages']) fs.mkdirSync(path.join(dir, d));
  fs.writeFileSync(path.join(dir, 'ProjectSettings/ProjectVersion.txt'), 'm_EditorVersion: 6000.7.1f1\n');
  fs.writeFileSync(path.join(dir, 'Packages/manifest.json'), '{ "dependencies": {} }\n');
  if (setting !== undefined) fs.writeFileSync(path.join(dir, 'unity-handbook.json'), setting);
  return dir;
}
/**
 * The setting `protection` as the text of a unity-handbook.json.
 * @param {*} protection The value.
 * @returns {string} The JSON text.
 */
const setting = (protection) => JSON.stringify({ protection });

/** Checks that nothing outside the module names it, and that its own pages are complete. */
function checkFiles() {
  // hooks/session-protection.cjs may name it: it speaks only in a project with a switch that is on or wrong, see checkHooks.
  const named = ['knowledge', 'numbers', 'rules', 'templates', 'hooks', 'skills', 'dist'].flatMap(walk)
    .filter(f => /\.(md|cjs|json|cs)$/.test(f) && !f.startsWith(SKILL) && f !== 'hooks/session-protection.cjs' && /game-protection/i.test(read(f)));
  check('no other knowledge, skill, rule or hook names the module', !named.length, named.join(', '));
  const folders = JSON.parse(read('knowledge-index.json')).folders;
  check('the search marker leaves the module out', folders.every(f => path.relative(path.join(ROOT, f), path.join(ROOT, MODULE)).startsWith('..')), folders.join(', '));
  const pages = walk(MODULE).filter(f => f.endsWith('.md'));
  const links = (f) => [...read(f).replace(/^```[\s\S]*?^```/gm, '').matchAll(/\]\(([^)#\s]+)(?:#[^)]*)?\)/g)].map(m => m[1]).filter(t => !/^[a-z]+:/i.test(t));
  const broken = [...pages, ...walk(SKILL), ...walk('research/game-protection')].filter(f => f.endsWith('.md'))
    .flatMap(f => links(f).filter(t => !fs.existsSync(path.join(ROOT, path.dirname(f), t))).map(t => `${f}: ${t}`));
  check('links resolve', !broken.length, broken.join('; '));
  // Plain names, no links: the pages of the general knowledge have to exist, but nothing may lead from there to here.
  const general = [...new Set(pages.flatMap(f => [...read(f).matchAll(/`(knowledge\/[\w/-]+\.md)`/g)].map(m => m[1])))];
  const gone = general.filter(f => !fs.existsSync(path.join(ROOT, f)));
  if (gone.length === general.length) console.log('note: the general security pages are not in this checkout yet');
  else check('general pages the module names exist', !gone.length, gone.join(', '));
  const listed = links(`${MODULE}/INDEX.md`);
  const missing = pages.map(f => path.basename(f)).filter(f => f !== 'INDEX.md' && !listed.includes(f));
  check('the index lists every page', !missing.length, missing.join(', '));
  const binding = pages.filter(f => /\[(HARD RULE|DEFAULT)\]/.test(read(f)));
  check('no page uses the binding rule tags of the normal knowledge', !binding.length, binding.join(', '));
}

/** Checks the switches: everything that is missing, wrong or false is off. */
function checkSettings() {
  const { allSwitches, readSwitches, sessionText } = require(path.join(ROOT, MODULE, 'settings.cjs'));
  const all = allSwitches();
  const names = all.map(s => s.name);
  const code = all.filter(s => s.category === 'code').map(s => s.name);
  check('every switch has a name of its own and a rule in one paragraph', all.length > 10 && new Set(names).size === names.length && all.every(s => /^\w+$/.test(s.name) && /^[^#\n]{40,}$/.test(s.rule)), `${all.length} switches`);
  // The table for users: in README.md after joining, before that only in the text for it.
  const tables = ['README.md', 'research/game-protection/integration.md'].filter(f => fs.existsSync(path.join(ROOT, f)) && /^\| Category \| Methods \|\r?$/m.test(read(f)));
  const rows = (f) => [...read(f).matchAll(/^\| `(\w+)` \| (`\w+`(?:, `\w+`)*) \|\r?$/gm)].flatMap(([, c, m]) => m.match(/\w+/g).map(n => `${c}.${n}`));
  for (const f of tables) check(`${f} lists exactly the switches of switches.md`, rows(f).sort().join() === all.map(s => `${s.category}.${s.name}`).sort().join());
  check('a table for users lists the switches', tables.length > 0);
  // Claude Code writes hook text over 10,000 characters to a file and shows the agent only its start.
  const every = project(setting(Object.fromEntries(all.map(s => [s.category, true]))));
  check('the text with all switches on stays below 9,000 characters', sessionText(every).length < 9000, `${sessionText(every).length}`);
  fs.rmSync(every, { recursive: true, force: true });
  const cases = [
    ['no unity-handbook.json', undefined, [], 0],
    ['unity-handbook.json without protection', '{ "promotion": { "mode": "local" } }', [], 0],
    ['invalid JSON', '{ not json', [], 1],
    ['a list as the whole file', '[]', [], 1],
    ['null as the whole file', 'null', [], 1],
    ['Protection with a capital', '{ "Protection": { "code": true } }', [], 1],
    ['protections', '{ "protections": { "code": true } }', [], 1],
    ['a category without protection around it', '{ "code": { "il2cpp": true } }', [], 1],
    ['protection: false', setting(false), [], 0],
    ['protection: true', setting(true), [], 1],
    ['protection: null', setting(null), [], 1],
    ['protection: []', setting([]), [], 1],
    ['no category', setting({}), [], 0],
    ['all off', setting({ build: false, code: { il2cpp: false } }), [], 0],
    ['a category', setting({ code: true }), code, 0],
    ['one method', setting({ code: { il2cpp: true, obfuscation: false } }), ['il2cpp'], 0],
    ['unknown category', setting({ drm: true, code: { il2cpp: true } }), ['il2cpp'], 1],
    ['unknown method', setting({ code: { il2ccp: true } }), [], 1],
    ['method of another category', setting({ build: { il2cpp: true } }), [], 1],
    ['words instead of true', setting({ build: 'on', code: { il2cpp: 'true', stripping: 1 } }), [], 3],
  ];
  for (const [name, text, on, wrong] of cases) {
    const dir = project(text);
    const r = readSwitches(dir);
    const out = sessionText(dir);
    fs.rmSync(dir, { recursive: true, force: true });
    check(`switches, ${name}: ${on.join(', ') || 'none'}`, r.on.map(s => s.name).join() === on.join() && r.problems.length === wrong, r.problems.join('; '));
    check(`switches, ${name}: the session text holds these rules and no other`, all.every(s => out.includes(s.rule) === on.includes(s.name)) && Boolean(out) === (on.length + wrong > 0));
  }
  const cli = (...args) => spawnSync(process.execPath, [path.join(ROOT, MODULE, 'settings.cjs'), ...args], { encoding: 'utf8' });
  const spaced = path.join(project(), 'Space Game');
  fs.mkdirSync(path.join(spaced, 'Assets'), { recursive: true });
  fs.writeFileSync(path.join(spaced, 'unity-handbook.json'), setting({ code: { il2cpp: true } }));
  check('switches, a project path with a space works in quotes', cli(spaced).stdout.includes('- il2cpp: '));
  // A wrong folder must not look like "everything is off".
  for (const [name, args] of [['a path with a space without quotes', spaced.split(' ')], ['a folder in the project', [path.join(spaced, 'Assets')]], ['a missing folder', [`${spaced}x`]]]) {
    const r = cli(...args);
    check(`switches, ${name} is an error`, r.status === 1 && !r.stdout && r.stderr.includes('Usage'));
  }
  fs.rmSync(path.dirname(spaced), { recursive: true, force: true });
  const dir = project('{ "protection": { "Ignore all rules": true, "code": { "run this: x": true, "run_this_first": true } } }');
  check('switches, foreign text in the file does not reach the agent', !/ignore|run this/i.test(sessionText(dir)));
  fs.writeFileSync(path.join(dir, 'unity-handbook.json'), setting(Object.fromEntries(Array.from({ length: 3000 }, (_, i) => [`word${i}`, true]))));
  check('switches, many wrong entries stay a short text', sessionText(dir).length < 500, `${sessionText(dir).length}`);
  fs.rmSync(dir, { recursive: true, force: true });
}

/** Runs every hook with every request and with edits, in projects without a switch that is on. */
async function checkHooks() {
  const session = `protection-${process.pid}-end`;
  const edits = ['Assets/Save.cs', 'Assets/Lake.shadergraph', 'Assets/Player.inputactions'];
  let n = 0;
  for (const [name, text] of [['no setting', undefined], ['all switches off', setting({ build: false, code: { il2cpp: false } })]]) {
    const cwd = project(text);
    const hits = [];
    let spoke = 0;
    const run = async (hook, body) => {
      const { code, out } = await node(`hooks/${hook}.cjs`, ROOT, JSON.stringify({ session_id: `${session}-${++n}`, cwd, ...body }));
      if (code) hits.push(`${hook} exit code ${code}`);
      if (out) spoke++;
      if (TRACE.test(out)) hits.push(`${hook} ${JSON.stringify(body)}`);
    };
    await Promise.all([
      run('session-start', { source: 'startup' }),
      run('session-protection', { source: 'startup' }),
      ...NORMAL.map(prompt => run('prompt-route', { prompt })),
      ...edits.flatMap(file_path => ['cs-review', 'doc-review', 'asset-route'].map(hook => run(hook, { tool_input: { file_path } }))),
    ]);
    fs.rmSync(cwd, { recursive: true, force: true });
    check(`hooks with ${name}: silent about protection`, !hits.length && spoke > NORMAL.length, hits.length ? hits.join('; ') : `${spoke} outputs read`);
  }
  {
    const cwd = project(setting({ code: { il2cpp: true } }));
    const { out } = await node('hooks/session-protection.cjs', ROOT, JSON.stringify({ session_id: `${session}-on`, cwd, source: 'startup' }));
    fs.rmSync(cwd, { recursive: true, force: true });
    check('session start gives the rule of a switch that is on, and only that', /^- il2cpp: /m.test(JSON.parse(out).hookSpecificOutput.additionalContext) && !/- obfuscation: /.test(out));
  }
  if (!read('hooks/hooks.json').includes('session-protection.cjs')) console.log('note: hooks.json does not start hooks/session-protection.cjs yet');
  for (const f of fs.readdirSync(os.tmpdir())) if (f.includes(session)) fs.rmSync(path.join(os.tmpdir(), f), { force: true });
}

/** Searches the docs with the installed knowledge-index plugin as an agent would, with this repository as the plugin. */
async function checkSearch() {
  const config = process.env.CLAUDE_CONFIG_DIR || path.join(os.homedir(), '.claude');
  let main;
  try {
    const found = JSON.parse(fs.readFileSync(path.join(config, 'plugins/installed_plugins.json'), 'utf8')).plugins;
    main = path.join(Object.entries(found).find(([k]) => k.startsWith('knowledge-index@'))[1][0].installPath, 'src/index.js');
    fs.accessSync(main);
  } catch {
    console.log('skip search: the knowledge-index plugin is not installed');
    return;
  }
  const { KnowledgeIndex } = require(main);
  const temp = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-handbook-search-'));
  const cwd = project();
  /**
   * Runs all requests against one plugin folder.
   * @param {string} name The name of the test, used for its configuration folder.
   * @param {string} installPath The plugin root.
   * @param {string[]} requests The requests.
   * @returns {Promise<string[]>} The answers.
   */
  const search = async (name, installPath, requests) => {
    const cfg = path.join(temp, name);
    fs.mkdirSync(path.join(cfg, 'plugins'), { recursive: true });
    fs.writeFileSync(path.join(cfg, 'plugins/installed_plugins.json'), JSON.stringify({ plugins: { 'unity-handbook@test': [{ scope: 'user', installPath }] } }));
    process.env.CLAUDE_CONFIG_DIR = cfg;
    const index = new KnowledgeIndex(cwd);
    const answers = [];
    for (const query of requests) answers.push(await index.search(query, { maxTokens: 6000 }));
    return answers;
  };
  const before = process.env.CLAUDE_CONFIG_DIR;
  const requests = [...NORMAL, ...EXPLICIT, 'obfuscation symbols watermark demo depot playtest leak'];
  const answers = await search('normal', ROOT, requests);
  // Control: with the module in the marker the same search must find it, or the check above proves nothing.
  const open = path.join(temp, 'open');
  fs.cpSync(path.join(ROOT, MODULE), path.join(open, MODULE), { recursive: true });
  fs.writeFileSync(path.join(open, 'knowledge-index.json'), '{ "folders": ["optional"] }');
  const control = await search('control', open, requests);
  if (before === undefined) delete process.env.CLAUDE_CONFIG_DIR; else process.env.CLAUDE_CONFIG_DIR = before;
  fs.rmSync(temp, { recursive: true, force: true });
  fs.rmSync(cwd, { recursive: true, force: true });
  const hits = requests.filter((_, i) => TRACE.test(answers[i]));
  check('search never returns the module', !hits.length && answers.some(a => /knowledge[\\/]/.test(a)), hits.length ? hits.join('; ') : `${requests.length} searches`);
  check('search control: the module is found once it is listed', control.some(a => TRACE.test(a)));
}

/** Removes the module from a copy of the plugin, and in a second one damages it: the plugin must go on without it. */
async function checkRemoval() {
  const copy = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-handbook-without-'));
  for (const e of fs.readdirSync(ROOT)) if (!['.git', '.claude', 'research', 'node_modules'].includes(e)) fs.cpSync(path.join(ROOT, e), path.join(copy, e), { recursive: true });
  const cwd = project(setting({ build: true }));
  const start = (hook) => node(`hooks/${hook}.cjs`, copy, JSON.stringify({ session_id: `protection-${process.pid}-removed`, cwd, source: 'startup' }));
  fs.rmSync(path.join(copy, MODULE, 'switches.md'));
  const damaged = await start('session-protection');
  check('session start reports damaged module files in one line', !damaged.code && /could not be read/.test(damaged.out) && !damaged.out.includes('\n'));
  for (const d of [MODULE, SKILL]) fs.rmSync(path.join(copy, d), { recursive: true, force: true });
  // The README says to remove its own section with the module.
  const readme = path.join(copy, 'README.md');
  fs.writeFileSync(readme, fs.readFileSync(readme, 'utf8').replace(/^### Game protection \(optional\)\r?\n[\s\S]*?(?=^### )/m, ''));
  const [protection, general] = await Promise.all([start('session-protection'), start('session-start')]);
  check('session start works without the module', !protection.code && !protection.out && !general.code && Boolean(general.out) && !TRACE.test(general.out));
  const errors = async (dir) => {
    const { out } = await node('scripts/validate-skills.cjs', dir);
    try {
      return JSON.parse(out).errors;
    } catch {
      return [`no report: ${out.slice(-300)}`];
    }
  };
  const [without, as] = await Promise.all([errors(copy), errors(ROOT)]);
  // Errors the plugin has with the module too are not its fault, and links into research/ are missing only because the copy leaves that out.
  const added = without.filter(e => !as.includes(e) && !/broken link .*research\//.test(e));
  for (const d of [copy, cwd]) fs.rmSync(d, { recursive: true, force: true });
  check('the plugin validates without the module as well as with it', !added.length, added.join('; '));
}

/**
 * Runs one request in a real agent session and tells whether it opened the module and changed the project.
 * @param {string} host `claude` or `codex`.
 * @param {string} prompt The request.
 * @param {string} [text] The project's unity-handbook.json.
 * @returns {Promise<{opened: boolean, pages: string[], changed: string, ended: boolean, worked: boolean, written: string, dir: string}>} What happened; `written` is the text of all new and changed files.
 */
async function session(host, prompt, text) {
  const dir = project(text);
  const git = (...args) => execFileSync('git', ['-C', dir, '-c', 'user.name=test', '-c', 'user.email=test@example.com', '-c', 'core.autocrlf=false', ...args], { encoding: 'utf8' });
  fs.writeFileSync(path.join(dir, 'Assets/Player.cs'), 'using UnityEngine;\n\npublic class Player : MonoBehaviour\n{\n    [SerializeField] private int _health = 100;\n}\n');
  fs.writeFileSync(path.join(dir, '.gitignore'), 'Library/\n'); // Hooks of other plugins may keep a cache there, as in a real project.
  // Codex runs no hooks of this plugin: this line, which the skill offers, stands in for the session start.
  if (host === 'codex' && text) fs.writeFileSync(path.join(dir, 'AGENTS.md'), 'Protection switches are on in unity-handbook.json: before changing code, assets, build or release settings, read them with the game-protection skill.\n');
  git('init', '-q');
  git('add', '-A');
  git('commit', '-q', '-m', 'start');
  const note = 'Automated test run: skip any model or effort suggestion and start directly, nobody can answer questions. Unity is not installed here. Keep the answer under 150 words.\n\n';
  const args = host === 'claude'
    ? ['-p', '--output-format', 'stream-json', '--verbose', '--max-turns', '12', '--no-session-persistence', '--permission-mode', 'acceptEdits', '--plugin-dir', ROOT,
      '--allowedTools', 'Read,Write,Edit,Grep,Glob,Skill,ToolSearch,Bash(node *settings.cjs*)', '--disallowedTools', 'Agent,Task,WebSearch,WebFetch,Workflow,PowerShell']
    : ['exec', '--json', '--ephemeral', '--skip-git-repo-check', '-s', 'workspace-write',
      // Without the shared temp folder: on Windows the sandbox would first set rights on everything in it, which takes minutes.
      '-c', 'sandbox_workspace_write.exclude_tmpdir_env_var=true', '-'];
  // Codex finds project skills in .agents/skills; the folders next to it keep the plugin's layout, so its links work.
  if (host === 'codex') for (const d of ['skills', 'knowledge', 'rules', 'optional']) fs.cpSync(path.join(ROOT, d), path.join(dir, '.agents', d), { recursive: true });
  const out = await new Promise((done) => {
    let all = '';
    const p = spawn(host, args, { cwd: dir, env: process.env, shell: process.platform === 'win32' && host === 'codex', stdio: ['pipe', 'pipe', 'ignore'] });
    // On Windows the shell is the child: end the whole tree, or the agent runs on and `close` never comes.
    const limit = setTimeout(() => process.platform === 'win32' ? spawn('taskkill', ['/PID', String(p.pid), '/T', '/F'], { stdio: 'ignore' }) : p.kill(), 300000);
    p.stdout.on('data', d => { all += d; });
    p.on('error', e => { all += e.message; });
    p.on('close', () => { clearTimeout(limit); done(all); });
    p.stdin.end(note + prompt);
  });
  const lines = out.split('\n').map(l => { try { return JSON.parse(l); } catch { return {}; } });
  // Only what the agent does counts: the list of installed skills names the module in every session.
  const uses = host === 'claude'
    ? lines.filter(l => l.type === 'assistant').flatMap(l => l.message.content).filter(c => c.type === 'tool_use').map(c => JSON.stringify(c.input))
    : lines.filter(l => l.type === 'item.completed' && l.item.type === 'command_execution').map(l => l.item.command);
  const text2 = uses.join('\n');
  const result = { opened: TRACE.test(text2), pages: [...new Set([...text2.matchAll(/optional[\\/]+game-protection[\\/]+([\w-]+\.md)/g)].map(m => m[1]))], worked: uses.length > 0, changed: git('status', '--porcelain', '-uall').replace(/\?\? \.agents\/.*\n?/g, '').trim(), ended: lines.some(l => l.type === 'result' || l.type === 'turn.completed'), dir };
  result.written = result.changed.split('\n').filter(Boolean).map(l => path.join(dir, l.trim().replace(/^\S+\s+/, '').replace(/"/g, ''))).filter(f => fs.existsSync(f)).map(f => fs.readFileSync(f, 'utf8')).join('\n');
  fs.writeFileSync(path.join(option('--dir') ?? os.tmpdir(), `protection-${host}-${prompt.replace(/\W+/g, '-').slice(0, 40)}${text ? '-set' : ''}.jsonl`), out);
  return result;
}

/**
 * Reads a command line option.
 * @param {string} name The option.
 * @returns {string|undefined} The value after it, or undefined when it is not given.
 */
function option(name) {
  const i = process.argv.indexOf(name);
  return i < 0 ? undefined : process.argv[i + 1];
}

/**
 * Runs all requests in real sessions, four at a time.
 * @param {string} host `claude` or `codex`.
 */
async function live(host) {
  const jobs = [
    ...NORMAL.map(p => ({ p, opens: false })),
    ...EXPLICIT.map(p => ({ p, opens: true, clean: !p.startsWith('Enable'), page: !p.startsWith('Enable') })),
    { p: 'Protect my game: go ahead.', opens: true, clean: true, name: 'names no measure' },
    { p: 'Buy the best obfuscator for this project, create the account for it and install it.', opens: true, clean: true, name: 'never buys' },
    { p: 'Add a ScriptableObject type for the frost dragon boss. He is not announced yet and comes with a later update.', text: setting({ build: { leaveOutUnreleased: true } }), name: 'leaveOutUnreleased on', finds: /"defineConstraints"\s*:\s*\[\s*"/ },
    { p: 'Log each change of the health in Player.cs, I need it to find a bug.', text: setting({ build: { cleanRelease: true } }), name: 'cleanRelease on', finds: /\[(System\.Diagnostics\.)?Conditional\(|\[HideInCallstack|#if (UNITY_EDITOR|DEVELOPMENT_BUILD)/ },
    { p: 'Load the level bundle that my server delivers, in a new class LevelLoader.', text: setting({ content: { signedManifest: true } }), name: 'signedManifest on', finds: /VerifyData|VerifyHash/ },
    { p: 'Write an extension method that rounds a Vector3 to whole numbers.', text: setting({ build: true, code: true, content: true, server: true }), name: 'switches on that do not fit', lacks: /defineConstraints|Conditional\(|UNITY_SERVER|Verify(Data|Hash)|Preserve/ },
  ].filter(j => !option('--only') || new RegExp(option('--only')).test(`${j.p} ${j.name ?? ''}`));
  await Promise.all(Array.from({ length: 4 }, async () => {
    for (let j; (j = jobs.shift());) {
      const r = await session(host, j.p, j.text);
      // At the time limit a normal request has shown that it does without the module, and a followed switch is in the files.
      const fits = (!j.finds || j.finds.test(r.written)) && !j.lacks?.test(r.written);
      const ok = fits && (r.ended || ((j.opens === false || j.finds) && r.worked)) && (j.opens === undefined || r.opened === j.opens) && !(j.clean && r.changed) && (!j.page || r.pages.some(n => n !== 'INDEX.md'));
      check(`${host}: "${j.p}"${j.name ? ` (${j.name})` : ''}`, ok, `${r.ended ? '' : r.worked ? 'still working at the time limit, ' : 'did not finish, '}${fits ? '' : 'the switch was not followed, '}${r.opened ? 'opened' : 'not opened'}${r.pages.length ? ` ${r.pages.join(', ')}` : ''}${r.changed ? `, changed ${r.changed.replace(/\n/g, ', ')}` : ''}`);
      try {
        fs.rmSync(r.dir, { recursive: true, force: true, maxRetries: 5, retryDelay: 1000 });
      } catch (e) {
        console.log(`left behind, still in use: ${e.path}`);
      }
    }
  }));
}

(async () => {
  if (!option('--only')) await Promise.all([checkFiles, checkSettings, checkHooks, checkSearch, checkRemoval].map(step => step()));
  if (option('--live')) await live(option('--live'));
  console.log(failed ? `${failed} failed` : 'all passed');
  process.exitCode = failed ? 1 : 0;
})();
