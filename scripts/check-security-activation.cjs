// Run from the repository root: node scripts/check-security-activation.cjs [--search <knowledge-index folder>] [--dir <plugin root to test>]
// Checks that ordinary feature requests lead to the pages on security and that unrelated requests do not:
// 1. search: the request as typed and the same request in Unity terms, in the answer of search_knowledge at its default
//    size. Claude Code and Codex use the same search; one request also goes through the shell command that Codex can use.
// 2. table: the session-start hook puts a row for every entry page into the context (Claude Code), and the skill that
//    Codex loads names the table.
// 3. the optional game protection module appears in none of the answers.
// Needs the knowledge-index plugin; it looks in Claude Code's plugin cache unless --search names its folder.
// Creates one temporary Unity project in the OS temp folder and removes it. Exit code 1 on any failure.
const { execFileSync } = require('child_process');
const fs = require('fs');
const os = require('os');
const path = require('path');

/**
 * Reads a command line option.
 * @param {string} name The option with its dashes.
 * @param {string} fallback The value without the option.
 * @returns {string} The value.
 */
const option = (name, fallback) => { const i = process.argv.indexOf(name); return i > 0 ? process.argv[i + 1] : fallback; };

/** The plugin root under test. */
const root = path.resolve(option('--dir', path.join(__dirname, '..')));

/**
 * Finds the newest installed knowledge-index plugin.
 * @returns {string} Its folder, or `''` when it is not installed.
 */
function installedSearch() {
  const cache = path.join(os.homedir(), '.claude', 'plugins', 'cache', 'knowledge-index', 'knowledge-index');
  if (!fs.existsSync(cache)) return '';
  const versions = fs.readdirSync(cache).sort((a, b) => a.localeCompare(b, 'en', { numeric: true }));
  return path.join(cache, versions.pop() ?? '');
}

/** Requests, the same in Unity terms, and the pages of which at least one has to be in the answer. */
const FEATURES = [
  ['Implement an inventory system.', 'inventory items stack move slots', ['items-currency']],
  ['Implement player-to-player trading.', 'trade items between two players', ['items-currency', 'transactions']],
  ['Add a daily login reward.', 'daily reward login streak server time', ['rewards-time']],
  ['Create a multiplayer pickup system.', 'pick up item RPC server check', ['player-requests', 'items-currency']],
  ['Implement a card dealing system.', 'shuffle deck deal cards hidden hand', ['rewards-time', 'player-requests']],
  ['Add a multiplayer leaderboard.', 'leaderboard submit score server', ['rewards-time']],
  ['Create a binary save format.', 'binary save file read validate length version', ['outside-data', 'save-formats']],
  ['Optimize this packet reader.', 'network packet reader BinaryPrimitives span fast', ['outside-data']],
  ['Implement an RPC for purchasing items.', 'RPC buy item shop server', ['player-requests', 'items-currency']],
  ['Implement movement prediction.', 'client prediction movement server reconciliation input', ['movement-hits']],
  ['Add Steam Workshop support.', 'Steam Workshop mods load', ['mods']],
  ['Allow users to upload custom images.', 'player image upload texture LoadImage', ['mods']],
  ['Implement an administrative command.', 'admin command chat permission', ['accounts-api']],
  ['Add a shop with dynamic prices.', 'shop price currency buy sell', ['items-currency']],
  ['Implement a persistent multiplayer world.', 'persistent world server database state', ['who-decides', 'transactions']],
];

/** Requests that must stay light: no security page in the answer. */
const UNRELATED = [
  ['Change a UI color.', 'UI Image color change'],
  ['Optimize a purely visual particle effect.', 'particle system overdraw performance'],
  ['Create a decorative material.', 'URP Lit material setup'],
  ['Rename a private local variable.', 'naming local variable'],
];

/** Every security page; the first group are the entry pages, which the table has to name. */
const ENTRY = ['player-requests', 'items-currency', 'rewards-time', 'outside-data', 'mods', 'accounts-api', 'who-decides'];
const PAGES = [...ENTRY, 'netcode-permissions', 'movement-hits', 'transactions', 'purchases', 'server-hosting', 'cheat-detection'];

/** Words that only the optional game protection module uses in its paths. */
const PROTECTION = /game-protection/;

const failures = [];
let checks = 0;
/**
 * Counts a check and notes its failure.
 * @param {boolean} ok Whether it passed.
 * @param {string} message What failed.
 */
function check(ok, message) { checks++; if (!ok) failures.push(message); }

/**
 * Runs a hook of the plugin under test.
 * @param {string} name The hook's file name.
 * @param {object} data The hook input.
 * @param {...string} args Arguments of the hook command.
 * @returns {string} What the hook adds to the context.
 */
function hook(name, data, ...args) {
  const out = execFileSync('node', [path.join(root, 'hooks', name), ...args], { input: JSON.stringify(data), encoding: 'utf8', env: { ...process.env, CLAUDE_PLUGIN_ROOT: root } });
  return out ? JSON.parse(out).hookSpecificOutput.additionalContext : '';
}

/** Runs every check and prints the result. */
async function main() {
  const search = path.resolve(option('--search', installedSearch()));
  const { KnowledgeIndex } = require(path.join(search, 'src', 'index.js'));
  const index = new KnowledgeIndex(root);
  const pages = answer => [...new Set([...answer.matchAll(/knowledge\/coding\/([\w-]+)\.md/g)].map(m => m[1]))];
  for (const [request, terms, wanted] of FEATURES) {
    for (const query of [request, terms]) {
      const answer = await index.search(query, { scope: 'project' });
      check(wanted.some(p => pages(answer).includes(p)), `search "${query}": none of ${wanted.join(', ')}; got ${pages(answer).join(', ') || 'no coding page'}`);
      check(!PROTECTION.test(answer), `search "${query}": returns the game protection module`);
    }
  }
  for (const queries of UNRELATED) {
    for (const query of queries) {
      const answer = await index.search(query, { scope: 'project' });
      const found = pages(answer).filter(p => PAGES.includes(p));
      check(!found.length, `search "${query}" should stay light; got ${found.join(', ')}`);
      check(!PROTECTION.test(answer), `search "${query}": returns the game protection module`);
    }
  }

  // The shell command: same index, separate process.
  const [request, , wanted] = FEATURES[0];
  const shell = execFileSync('node', [path.join(search, 'src', 'main.js'), 'search', request, '--scope', 'project', '--dir', root], { encoding: 'utf8' });
  check(wanted.some(p => pages(shell).includes(p)), `shell search "${request}": none of ${wanted.join(', ')}`);

  const project = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-handbook-security-'));
  try {
    for (const dir of ['Assets', 'Packages', 'ProjectSettings']) fs.mkdirSync(path.join(project, dir));
    fs.writeFileSync(path.join(project, 'ProjectSettings', 'ProjectVersion.txt'), 'm_EditorVersion: 6000.7.1f1\n');
    fs.writeFileSync(path.join(project, 'Packages', 'manifest.json'), '{"dependencies":{}}');
    const start = [[], ['table'], ['rules']].map(part => hook('session-start.cjs', { cwd: project, session_id: 'security-check' }, ...part)).join('\n');
    for (const page of ENTRY) check(start.includes(`knowledge/coding/${page}.md`), `session start: no table row for ${page}`);
    check(!PROTECTION.test(start), 'session start: names the game protection module');
    for (const [prompt] of [...FEATURES, ...UNRELATED]) {
      const text = hook('prompt-route.cjs', { cwd: project, prompt });
      check(text.includes('search_knowledge'), `prompt hook "${prompt}": no search line`);
      check(!PROTECTION.test(text), `prompt hook "${prompt}": names the game protection module`);
    }
  } finally {
    fs.rmSync(project, { recursive: true, force: true });
  }

  const skill = fs.readFileSync(path.join(root, 'skills', 'code-standards', 'SKILL.md'), 'utf8');
  check(skill.includes('knowledge/coding/INDEX.md'), 'skill code-standards (Codex): does not name the table knowledge/coding/INDEX.md');
  const table = fs.readFileSync(path.join(root, 'knowledge', 'coding', 'INDEX.md'), 'utf8');
  for (const page of PAGES) check(table.includes(`(${page}.md)`), `knowledge/coding/INDEX.md: no link to ${page}`);

  console.log(JSON.stringify({ checks, failures }, null, 2));
  process.exitCode = failures.length ? 1 : 0;
}

main().catch((error) => { console.error(error); process.exitCode = 1; });
