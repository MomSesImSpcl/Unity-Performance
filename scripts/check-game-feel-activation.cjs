// Run from the repository root: node scripts/check-game-feel-activation.cjs [--search <knowledge-index folder>]
// Checks that work the player notices leads to the game feel pages, that internal work does not, and that the pages for the
// technique still come up beside them:
// 1. session start: the table row and the core rule reach the context; the rule file, the knowledge index and the authoring
//    skill name the pages for hosts without hooks.
// 2. .cs hook: names the page for what the code does, once per page and session, later pages still come, internal code stays silent.
// 3. search: the request in the words of a user and in Unity terms.
// A named page is no proof that an agent read or applied it; that needs live runs. Part 3 needs the knowledge-index plugin and is
// skipped with a note without it. Exit code 1 on any failure.
const { execFileSync } = require('child_process');
const fs = require('fs');
const os = require('os');
const path = require('path');

/** The plugin root. */
const root = path.join(__dirname, '..');

/** Requests that never say "feel", a query in Unity terms, the game feel pages of which one must come, and a technical page that must come too (or ''). */
const FEATURES = [
  ['Implement a double jump.', 'double jump Rigidbody2D grounded', /game-feel\/(jump|input-response)|jump-landing/, ''],
  ['Make the player land after falling.', 'landing after a fall animation dust', /game-feel\/jump|jump-landing/, ''],
  ['Create a magic projectile.', 'magic projectile impact effect hit', /game-feel\/|game-feel-recipes\//, 'particle-recipes/magic-projectile'],
  ['Add a muzzle flash.', 'muzzle flash weapon fire recoil', /game-feel\/|shooting-explosion/, 'particle-recipes/muzzle-impact'],
  ['Implement a sword parry.', 'parry timing window block sword', /defend-damage|game-feel\/combat/, ''],
  ['Create an explosion.', 'explosion camera shake sound damage', /shooting-explosion|game-feel\//, 'particle-recipes/explosion'],
  ['Add a health bar.', 'health bar damage animation', /game-feel\/interface|buttons-drag|defend-damage/, 'coding/u'],
  ['Implement inventory dragging.', 'inventory drag and drop slot snapping', /buttons-drag|game-feel\/interface/, ''],
  ['Add a purchase confirmation.', 'shop purchase button confirmation feedback', /shop-currency|game-feel\/interface/, ''],
  ['Implement card drawing.', 'draw card animation hand', /recipes\/cards|game-feel\//, ''],
  ['Create a boss transformation.', 'boss phase transition telegraph', /deaths-bosses|game-feel\/combat/, ''],
  ['Add recoil.', 'weapon recoil camera kick aim', /shooting-explosion|game-feel\/camera/, ''],
  ['Implement multiplayer hit confirmation.', 'hit confirmation server prediction hit marker', /game-feel\/multiplayer|game-feel\/combat/, 'coding/movement-hits'],
  ['Create a damage overlay.', 'damage overlay vignette screen edge', /defend-damage|visual-feedback|game-feel\//, 'post-processing-recipes/'],
  ['Create ambient rain.', 'rain particles ambient sound weather', /game-feel\/environment/, 'particle-recipes/rain'],
  ['Create a particle effect entirely through C#.', 'ParticleSystem from C# burst when something is hit', /game-feel\/visual-feedback|game-feel-recipes\//, 'particle-'],
  ['Make an existing attack feel heavier.', 'attack heavier weight hit stop anticipation', /melee-hits|game-feel\/(combat|hit-stop-time)/, ''],
];

/** Requests that stay free of game feel pages. */
const INTERNAL = [
  ['Refactor serialization helpers.', 'serialization helper refactor binary writer'],
  ['Fix a server database query.', 'SQL query database server'],
  ['Modify build automation.', 'build script Player Settings CI'],
  ['Update internal documentation.', 'XML documentation comments'],
  ['Rename an unrelated assembly.', 'asmdef rename assembly definition'],
  ['Fix a memory leak without changing player-facing behavior.', 'memory leak event unsubscribe native array dispose'],
  ['Implement an internal editor utility.', 'EditorWindow utility asset list'],
];

/** Code of one edit and the page the hook must name; `''` for silence. */
const CODE = [
  ['Assets/Fx/Editor/BuildFx.cs', 'static class B { static void Make() { new GameObject("Fx").AddComponent<ParticleSystem>(); } }', 'visual-feedback'],
  ['Assets/Player/Motor.cs', 'class Motor { CharacterController c; void Jump() {} }', 'jump'],
  ['Assets/Combat/Stop.cs', 'class Stop { void Go() { Time.timeScale = 0.05f; } }', 'hit-stop-time'],
  ['Assets/Ui/Slot.cs', 'class Slot : MonoBehaviour, IBeginDragHandler, IDropHandler {}', 'interface'],
  ['Assets/Combat/Sword.cs', 'class Sword { void Hit(Enemy e) { e.TakeDamage(5); } }', 'combat'],
  ['Assets/Data/Store.cs', 'class Store { public byte[] Write(Item i) => null; }', ''],
  ['Assets/Core/Clock.cs', 'class Clock { bool Paused => Time.timeScale == 0f; }', ''],
  ['Assets/Tests/JumpTests.cs', 'class JumpTests { void Jump() {} }', ''],
];

const failures = [];
let checks = 0;
/**
 * Counts a check and notes its failure.
 * @param {boolean} ok Whether it passed.
 * @param {string} message What failed.
 */
function check(ok, message) { checks++; if (!ok) failures.push(message); }

/**
 * Runs a hook of the plugin.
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
  const project = fs.mkdtempSync(path.join(os.tmpdir(), 'game-feel-check-'));
  const sessions = [];
  /**
   * Writes a file into the project and runs the .cs hook for it.
   * @param {string} session The session id; its marker files are removed at the end.
   * @param {string} file The path below the project.
   * @param {string} code The file's text.
   * @returns {string[]} The game feel pages the hook names.
   */
  const edit = (session, file, code) => {
    sessions.push(session);
    fs.mkdirSync(path.dirname(path.join(project, file)), { recursive: true });
    fs.writeFileSync(path.join(project, file), code);
    const text = hook('cs-review.cjs', { cwd: project, session_id: session, tool_input: { file_path: path.join(project, file) } });
    check(text.includes('C# file changed'), `.cs hook ${file}: the rule check is missing`);
    return [...text.matchAll(/game-feel[\\/]([\w-]+)\.md/g)].map(m => m[1]);
  };
  try {
    for (const dir of ['Assets', 'Packages', 'ProjectSettings']) fs.mkdirSync(path.join(project, dir));
    fs.writeFileSync(path.join(project, 'ProjectSettings', 'ProjectVersion.txt'), 'm_EditorVersion: 6000.7.1f1\n');
    const id = `game-feel-check-${process.pid}`;
    check(hook('session-start.cjs', { cwd: project, session_id: id }, 'table').includes('knowledge/game-feel/INDEX.md'), 'session start: no table row');
    check(hook('session-start.cjs', { cwd: project, session_id: id }, 'rules').includes('Work the player notices'), 'session start: no core rule');
    CODE.forEach(([file, code, page], i) => {
      const named = edit(`${id}-${i}`, file, code);
      check(page ? named.includes(page) : !named.length, `.cs hook ${file}: wanted ${page || 'silence'}, got ${named.join(', ') || 'silence'}`);
    });
    const all = 'class A { AudioSource s; ParticleSystem p; Animator a; void Attack() { a.SetTrigger(1); } }';
    const seen = [edit(`${id}-long`, 'Assets/A.cs', all), edit(`${id}-long`, 'Assets/A.cs', all), edit(`${id}-long`, 'Assets/A.cs', all)];
    check(seen[0].length === 2 && seen[1].length === 2 && !seen[2].length, `.cs hook: pages per edit ${seen.map(s => s.join('+') || 'none').join(' | ')}, wanted two, two others, none`);
  } finally {
    fs.rmSync(project, { recursive: true, force: true });
    for (const s of new Set(sessions)) for (const kind of ['authoring', 'cs-review']) fs.rmSync(path.join(os.tmpdir(), `unity-handbook-${kind}-${s}`), { force: true });
  }

  for (const file of ['rules/unity-csharp-core.md', 'knowledge/INDEX.md', 'knowledge/coding/INDEX.md', 'skills/unity-authoring/SKILL.md']) {
    check(fs.readFileSync(path.join(root, file), 'utf8').includes('game-feel/INDEX.md'), `${file}: does not name the game feel index (hosts without hooks)`);
  }

  const at = process.argv.indexOf('--search');
  const cache = path.join(os.homedir(), '.claude', 'plugins', 'cache', 'knowledge-index', 'knowledge-index');
  const search = at > 0 ? path.resolve(process.argv[at + 1]) : fs.existsSync(cache) ? path.join(cache, fs.readdirSync(cache).sort((a, b) => a.localeCompare(b, 'en', { numeric: true })).pop()) : '';
  if (search) {
    const { KnowledgeIndex } = require(path.join(search, 'src', 'index.js'));
    const index = new KnowledgeIndex(root);
    /**
     * The knowledge pages in the answer of a search at its default size.
     * @param {string} query The query.
     * @returns {Promise<string[]>} Paths such as `game-feel/jump`, without repeats.
     */
    const pages = async query => [...new Set([...(await index.search(query, { scope: 'project' })).matchAll(/knowledge\/([\w-]+\/[\w-]+)\.md/g)].map(m => m[1]))];
    for (const [request, terms, wanted, technical] of FEATURES) {
      const plain = await pages(request), worded = await pages(terms);
      check(worded.some(p => wanted.test(p)), `search "${terms}": no game feel page; got ${worded.join(', ')}`);
      if (technical) check([...plain, ...worded].some(p => p.startsWith(technical)), `search "${terms}": ${technical} is gone; got ${worded.join(', ')}`);
    }
    for (const queries of INTERNAL) for (const query of queries) {
      const found = (await pages(query)).filter(p => p.startsWith('game-feel'));
      check(!found.length, `search "${query}" should stay free of game feel; got ${found.join(', ')}`);
    }
  }
  console.log(JSON.stringify({ checks, search: search ? 'run' : 'skipped: knowledge-index is not installed', failures }, null, 2));
  process.exitCode = failures.length ? 1 : 0;
}

main().catch((error) => { console.error(error); process.exitCode = 1; });
