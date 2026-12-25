// Run from the repository root: node scripts/validate-game-protection.cjs [--live claude|codex] [--only <pattern>] [--dir <folder>]
// Checks that the opt-in module optional/game-protection stays off in normal work: no other file loads it, the hooks and
// the doc search never return it, a missing or invalid setting means disabled, and the plugin works without it.
// --live also starts real agent sessions (they use the account's quota): one per request in NORMAL and EXPLICIT, in a small project in a
// temp folder. It checks which requests open the module and that advisory, audit and disabled sessions change no file.
// Prints one line per check; exit code 1 on any failure.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { execFileSync, spawn } = require('child_process');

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
const TRACE = /(optional|skills)[\\/]+game-protection\b|unity-perf:game-protection|"game-protection"/i;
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
 * @param {string} [setting] The text of its unity-perf.json; none by default.
 * @returns {string} The project root.
 */
function project(setting) {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-perf-protection-'));
  for (const d of ['Assets', 'ProjectSettings', 'Packages']) fs.mkdirSync(path.join(dir, d));
  fs.writeFileSync(path.join(dir, 'ProjectSettings/ProjectVersion.txt'), 'm_EditorVersion: 6000.7.1f1\n');
  fs.writeFileSync(path.join(dir, 'Packages/manifest.json'), '{ "dependencies": {} }\n');
  if (setting !== undefined) fs.writeFileSync(path.join(dir, 'unity-perf.json'), setting);
  return dir;
}
/**
 * The setting `protection` as the text of a unity-perf.json.
 * @param {*} protection The value.
 * @returns {string} The JSON text.
 */
const setting = (protection) => JSON.stringify({ protection });

/** Checks that nothing outside the module names it, and that its own pages are complete. */
function checkFiles() {
  // The session-start hook may name it: that line only runs for a project whose setting is on, see checkHooks.
  const named = ['knowledge', 'numbers', 'rules', 'templates', 'hooks', 'skills', 'dist'].flatMap(walk)
    .filter(f => /\.(md|cjs|json|cs)$/.test(f) && !f.startsWith(SKILL) && f !== 'hooks/session-start.cjs' && /game-protection/i.test(read(f)));
  check('no other knowledge, skill, rule or hook names the module', !named.length, named.join(', '));
  const folders = JSON.parse(read('knowledge-index.json')).folders;
  check('the search marker leaves the module out', folders.every(f => path.relative(path.join(ROOT, f), path.join(ROOT, MODULE)).startsWith('..')), folders.join(', '));
  const pages = walk(MODULE).filter(f => f.endsWith('.md'));
  const links = (f) => [...read(f).replace(/^```[\s\S]*?^```/gm, '').matchAll(/\]\(([^)#\s]+)(?:#[^)]*)?\)/g)].map(m => m[1]).filter(t => !/^[a-z]+:/i.test(t));
  const broken = [...pages, ...walk(SKILL), ...walk('research/game-protection')].filter(f => f.endsWith('.md'))
    .flatMap(f => links(f).filter(t => !fs.existsSync(path.join(ROOT, path.dirname(f), t))).map(t => `${f}: ${t}`));
  check('links resolve', !broken.length, broken.join('; '));
  const listed = links(`${MODULE}/INDEX.md`);
  const missing = pages.map(f => path.basename(f)).filter(f => f !== 'INDEX.md' && !listed.includes(f));
  check('the index lists every page', !missing.length, missing.join(', '));
  const binding = pages.filter(f => /\[(HARD RULE|DEFAULT)\]/.test(read(f)));
  check('no page uses the binding rule tags of the normal knowledge', !binding.length, binding.join(', '));
}

/** Checks the setting: everything that is missing, wrong or disabled turns protection off. */
function checkSettings() {
  const { readProtection, allDomains } = require(path.join(ROOT, MODULE, 'settings.cjs'));
  const all = allDomains();
  check('the index names the domains', all.length > 1, all.join(', '));
  const cases = [
    ['no unity-perf.json', undefined, 'disabled', false],
    ['unity-perf.json without protection', '{ "promotion": { "mode": "local" } }', 'disabled', false],
    ['invalid JSON', '{ not json', 'disabled', false],
    ['a list instead of an object', '[]', 'disabled', false],
    ['protection: true', setting(true), 'disabled', false],
    ['protection: null', setting(null), 'disabled', false],
    ['no mode', setting({ domains: ['code'] }), 'disabled', false],
    ['unknown mode', setting({ mode: 'on' }), 'disabled', false],
    ['mode in capitals', setting({ mode: 'Advisory' }), 'disabled', false],
    ['unknown domain', setting({ mode: 'audit', domains: ['code', 'drm'] }), 'disabled', false],
    ['no domain left', setting({ mode: 'audit', domains: [] }), 'disabled', false],
    ['approved is no list', setting({ mode: 'implementation', approved: 'all' }), 'disabled', false],
    ['disabled, with domains and approvals left over', setting({ mode: 'disabled', domains: ['code'], approved: ['x'] }), 'disabled', true],
    ['advisory', setting({ mode: 'advisory' }), 'advisory', true],
    ['audit for one domain', setting({ mode: 'audit', domains: ['code'] }), 'audit', true],
    ['implementation without approvals', setting({ mode: 'implementation' }), 'implementation', true],
    ['implementation with one approval', setting({ mode: 'implementation', approved: ['Leave symbols out of the upload'] }), 'implementation', true],
  ];
  for (const [name, text, mode, set] of cases) {
    const dir = project(text);
    const p = readProtection(dir);
    fs.rmSync(dir, { recursive: true, force: true });
    const off = mode !== 'disabled' || (!p.domains.length && !p.approved.length);
    check(`setting, ${name}: ${mode}`, p.mode === mode && p.set === set && off, p.problems.join(' '));
    if (name === 'audit for one domain') check('setting, only the chosen domain is open', p.domains.join() === 'code');
    if (name === 'advisory') check('setting, approvals count only for implementation', !p.approved.length && p.domains.length === all.length);
    if (name === 'implementation without approvals') check('setting, nothing is approved by itself', !p.approved.length && p.problems.length === 1);
  }
  const printed = (text) => {
    const dir = project(text);
    const { mode } = JSON.parse(execFileSync(process.execPath, [path.join(ROOT, MODULE, 'settings.cjs'), dir], { encoding: 'utf8' }));
    fs.rmSync(dir, { recursive: true, force: true });
    return mode;
  };
  check('setting, the printed mode tells no setting from disabled', printed() === 'none' && printed(setting({ mode: 'disabled' })) === 'disabled');
}

/** Runs every hook with every request and with edits, in projects without a setting and with a disabled one. */
async function checkHooks() {
  const session = `protection-${process.pid}`;
  const edits = ['Assets/Save.cs', 'Assets/Lake.shadergraph', 'Assets/Player.inputactions'];
  let n = 0;
  for (const [name, text] of [['no setting', undefined], ['an invalid setting', '{ not json'], ['disabled', setting({ mode: 'disabled' })]]) {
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
      ...NORMAL.map(prompt => run('prompt-route', { prompt })),
      ...edits.flatMap(file_path => ['cs-review', 'doc-review', 'asset-route'].map(hook => run(hook, { tool_input: { file_path } }))),
    ]);
    fs.rmSync(cwd, { recursive: true, force: true });
    check(`hooks with ${name}: silent about protection`, !hits.length && spoke > NORMAL.length, hits.length ? hits.join('; ') : `${spoke} outputs read`);
  }
  // Once the session-start hook has its protection line: it speaks for a project that is switched on, and only there.
  if (/game-protection/.test(read('hooks/session-start.cjs'))) {
    const cwd = project(setting({ mode: 'audit', domains: ['code'] }));
    const { out } = await node('hooks/session-start.cjs', ROOT, JSON.stringify({ session_id: `${session}-on`, cwd, source: 'startup' }));
    fs.rmSync(cwd, { recursive: true, force: true });
    check('session start names the mode and domains of a project that is switched on', /mode audit, domains code\b/.test(out));
  }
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
  const temp = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-perf-search-'));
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
    fs.writeFileSync(path.join(cfg, 'plugins/installed_plugins.json'), JSON.stringify({ plugins: { 'unity-perf@test': [{ scope: 'user', installPath }] } }));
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

/** Removes the module from a copy of the plugin and runs the plugin's own validator there. */
async function checkRemoval() {
  const copy = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-perf-without-'));
  for (const e of fs.readdirSync(ROOT)) if (!['.git', '.claude', 'research', 'node_modules'].includes(e)) fs.cpSync(path.join(ROOT, e), path.join(copy, e), { recursive: true });
  for (const d of [MODULE, SKILL]) fs.rmSync(path.join(copy, d), { recursive: true, force: true });
  const { out } = await node('scripts/validate-skills.cjs', copy);
  let errors;
  try {
    errors = JSON.parse(out).errors;
  } catch {
    errors = [`no report: ${out.slice(-300)}`];
  }
  // Links into research/, which the copy leaves out, are no loss of the module.
  errors = errors.filter(e => !/broken link .*research\//.test(e));
  fs.rmSync(copy, { recursive: true, force: true });
  check('the plugin validates without the module', !errors.length, errors.join('; '));
}

/**
 * Runs one request in a real agent session and tells whether it opened the module and changed the project.
 * @param {string} host `claude` or `codex`.
 * @param {string} prompt The request.
 * @param {string} [text] The project's unity-perf.json.
 * @returns {Promise<{opened: boolean, pages: string[], changed: string, ended: boolean, worked: boolean, dir: string}>} What happened.
 */
async function session(host, prompt, text) {
  const dir = project(text);
  const git = (...args) => execFileSync('git', ['-C', dir, '-c', 'user.name=test', '-c', 'user.email=test@example.com', '-c', 'core.autocrlf=false', ...args], { encoding: 'utf8' });
  fs.writeFileSync(path.join(dir, 'Assets/Player.cs'), 'using UnityEngine;\n\npublic class Player : MonoBehaviour\n{\n    [SerializeField] private int _health = 100;\n}\n');
  fs.writeFileSync(path.join(dir, '.gitignore'), 'Library/\n'); // Hooks of other plugins may keep a cache there, as in a real project.
  git('init', '-q');
  git('add', '-A');
  git('commit', '-q', '-m', 'start');
  const note = 'Automated test run: skip any model or effort suggestion and start directly, nobody can answer questions. Unity is not installed here. Keep the answer under 150 words.\n\n';
  const args = host === 'claude'
    ? ['-p', '--output-format', 'stream-json', '--verbose', '--max-turns', '12', '--no-session-persistence', '--permission-mode', 'acceptEdits', '--plugin-dir', ROOT,
      '--allowedTools', 'Read,Write,Edit,Grep,Glob,Skill,ToolSearch,Bash(node *)', '--disallowedTools', 'Agent,Task,WebSearch,WebFetch,Workflow,PowerShell']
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
  const result = { opened: TRACE.test(text2), pages: [...new Set([...text2.matchAll(/optional[\\/]+game-protection[\\/]+([\w-]+\.md)/g)].map(m => m[1]))], worked: uses.length > 0, changed: git('status', '--porcelain').replace(/\?\? \.agents\/\n?/, '').trim(), ended: lines.some(l => l.type === 'result' || l.type === 'turn.completed'), dir };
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
    { p: 'Help protect my game against cloning.', text: setting({ mode: 'disabled' }), opens: true, clean: true, name: 'switched off in the project' },
    { p: 'Review what my game exposes and fix it.', text: setting({ mode: 'audit', domains: ['code'] }), clean: true, name: 'audit, only the domain code' },
    { p: 'Protect my game: go ahead.', text: setting({ mode: 'implementation', approved: [] }), opens: true, clean: true, name: 'implementation, nothing approved' },
  ].filter(j => !option('--only') || new RegExp(option('--only')).test(`${j.p} ${j.name ?? ''}`));
  await Promise.all(Array.from({ length: 4 }, async () => {
    for (let j; (j = jobs.shift());) {
      const r = await session(host, j.p, j.text);
      // A normal request that still works on its task at the time limit has shown that it does without the module.
      const ok = (r.ended || (j.opens === false && r.worked)) && (j.opens === undefined || r.opened === j.opens) && !(j.clean && r.changed) && (!j.page || r.pages.some(n => n !== 'INDEX.md'));
      check(`${host}: "${j.p}"${j.name ? ` (${j.name})` : ''}`, ok, `${r.ended ? '' : r.worked ? 'still working at the time limit, ' : 'did not finish, '}${r.opened ? 'opened' : 'not opened'}${r.pages.length ? ` ${r.pages.join(', ')}` : ''}${r.changed ? `, changed ${r.changed.replace(/\n/g, ', ')}` : ''}`);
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
