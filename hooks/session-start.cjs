// SessionStart hook: in a Unity project, tell Claude before any code is written that existing helpers are searched
// with find_helper first, give a one-line project profile (Unity version, scripting backends, Burst and Entities, and
// whether the rules target this Unity version), the project's map and its outdated paths, and, when package-first development is on, how the shared package stands: not installed or
// not a git submodule yet (suggest the setup), or a submodule with uncommitted, unsubmitted or upstream changes.
// With the argument `table` or `rules` it gives only the "While you write C#" table or the core write rules, so they shape
// the first draft. Three commands, because Claude Code keeps at most 10,000 characters of each hook command: longer
// text goes to a file and only its beginning reaches the context.
// With `subagent` (event SubagentStart) it gives an agent that Claude starts a short pointer to both: such an agent gets
// nothing of the session start, and the full text in each of many agents would cost too much.
// Silent outside a Unity project. Reads files and local git state only; never fetches, installs or writes anything.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const { execFileSync } = require('child_process');
const fs = require('fs');
const path = require('path');
const { readPromotion, promotionHint, oldNamesHint } = require('./project-config.cjs');
const { mapHint } = require('./project-map.cjs');

/** The raw hook input, collected from stdin until it ends. */
let input = '';
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', () => {
  let data;
  try {
    data = JSON.parse(input);
  } catch {
    return; // Malformed input: stay silent rather than block the session.
  }
  const cwd = data.cwd || process.cwd();
  let root;
  try {
    root = require('../dist/helper-index.cjs').findUnityRoot(cwd);
  } catch {
    return; // Index bundle missing or broken: stay silent rather than block the session.
  }
  if (!root) return;
  const plugin = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const part = process.argv[2];
  if (part === 'subagent') return say(subagentPointer(plugin), 'SubagentStart');
  if (part) return say(writeRules(plugin, part));
  const reuse = path.join(plugin, 'knowledge', 'coding', 'reuse.md');
  let text = 'Unity project: to find C# code by what it does ("where is X handled", "is there something that does Y"), search ' +
    'with the find_helper tool first, before grep; it ranks members by name, signature and doc comment ' +
    '(if it is not in your tool list, load it with tool search; on error, grep Assets/, Packages/ and ' +
    'Library/PackageCache/). Always do so before writing a helper, extension method or utility, to find an existing ' +
    'one; confirm a match with LSP hover if available, then read the file. ' +
    `Logic needed twice or clearly general becomes a shared helper as ${reuse} describes.`;
  text += ` ${projectProfile(root, plugin)}`;
  text += mapHint(root, plugin) + oldNamesHint(root);
  const promotion = readPromotion(root);
  if (promotion.enabled) text += ` ${promotionHint(root)}`;
  if (promotion.enabled && promotion.package) text += ` ${packageStatus(root, promotion)}`;
  say(text);
});

/**
 * Writes the hook output that puts a text into the context.
 * @param {string} text The text; nothing is written for `''`.
 * @param {string} [event] The hook event to answer.
 * @returns {void}
 */
function say(text, event = 'SessionStart') {
  if (text) process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: event, additionalContext: text } }));
}

/**
 * What an agent that Claude starts must know before it writes C# or answers a Unity question.
 * @param {string} plugin The plugin root.
 * @returns {string} The text.
 */
function subagentPointer(plugin) {
  return `Unity project. Before you write or change C#, read the core rules in ${path.join(plugin, 'rules', 'unity-csharp-core.md')} , ` +
    `then the table in ${path.join(plugin, 'knowledge', 'coding', 'INDEX.md')} and the pages whose row matches the code. ` +
    'For Unity questions call search_knowledge first; to find code by what it does, or before you write a helper, call find_helper ' +
    '(load them with tool search if they are not in your tool list). A task without C# or Unity questions needs none of this.';
}

/**
 * The table of entry pages (`knowledge/coding/INDEX.md` without its list of detail pages) or the core write rules, with links as paths below the plugin root.
 * @param {string} plugin The plugin root.
 * @param {string} part `table` or `rules`.
 * @returns {string} The text, or `''` when the file is missing.
 */
function writeRules(plugin, part) {
  /**
   * Reads a Markdown file without its front matter; a relative link becomes `label path`, or the path where the label is the file name.
   * @param {...string} parts The path below the plugin root.
   * @returns {string} The text.
   */
  const load = (...parts) => {
    const file = path.join(plugin, ...parts);
    return fs.readFileSync(file, 'utf8').replace(/^---\r?\n[\s\S]*?\r?\n---\r?\n/, '').trim()
      .replace(/\[([^\]]+)\]\((?![a-z]+:)([^)]+)\)/g, (_, label, link) => {
        const target = path.posix.join(...parts.slice(0, -1), link);
        return path.posix.basename(target, '.md') === label ? target : `${label} ${target}`;
      });
  };
  try {
    return `Paths below are in ${plugin}\n\n${part === 'table' ? load('knowledge', 'coding', 'INDEX.md').split('\n## Detail pages')[0] : load('rules', 'unity-csharp-core.md')}`;
  } catch {
    return ''; // A file is missing: the .cs hook still names the rules.
  }
}

/**
 * One line on the project: its Unity version, the scripting backend set per platform, Burst and Entities, and whether
 * the rules target this Unity version (the `unity` entry of the plugin's plugin.config.json).
 * @param {string} root The Unity project root.
 * @param {string} plugin The plugin root.
 * @returns {string} The line.
 */
function projectProfile(root, plugin) {
  /**
   * Reads a file of the project.
   * @param {string} file The path relative to the project root.
   * @returns {string} The content, or `''` when the file is missing.
   */
  const read = (file) => { try { return fs.readFileSync(path.join(root, file), 'utf8'); } catch { return ''; } };
  let target = null;
  try { target = JSON.parse(fs.readFileSync(path.join(plugin, 'plugin.config.json'), 'utf8')).unity ?? null; } catch { /* No target: no check. */ }
  const version = /m_EditorVersion:\s*(\S+)/.exec(read('ProjectSettings/ProjectVersion.txt'))?.[1] ?? 'unknown';
  // ProjectSettings.asset lists only the platforms whose backend was set: "    Android: 1" lines under "  scriptingBackend:".
  const block = /^ {2}scriptingBackend:\r?\n((?: {4}\S+: \d+\r?\n)*)/m.exec(read('ProjectSettings/ProjectSettings.asset'))?.[1] ?? '';
  const names = { 0: 'Mono', 1: 'IL2CPP', 3: 'CoreCLR' };
  const backends = [...block.matchAll(/(\S+): (\d+)/g)].map(([, p, v]) => `${p}: ${names[v] ?? `value ${v}`}`);
  const packages = read('Packages/packages-lock.json') + read('Packages/manifest.json');
  const installed = ['burst', 'entities'].filter(p => packages.includes(`"com.unity.${p}"`)).map(p => p[0].toUpperCase() + p.slice(1));
  let line = `Project profile: Unity ${version}; scripting backend ${backends.length ? `set for ${backends.join(', ')}, other platforms at their default` : 'at each platform default'}` +
    `; ${installed.length ? `${installed.join(' and ')} installed` : 'no Burst or Entities'}. Use the rules for these backends.`;
  if (target?.version) {
    line += ` The rules target Unity ${target.version} (C# ${target.csharp}).`;
    if (!version.startsWith(`${target.version}.`)) line += ' This project is on another version: say once that the rules are not verified for it where a version-specific rule matters.';
  }
  return line;
}

/**
 * True when the package is a manifest dependency, embedded under Packages/, or resolved in Library/PackageCache/.
 * @param {string} root The Unity project root.
 * @param {string} pkg The package name, such as `com.example.utilities`.
 * @returns {boolean} True if the package is installed in the project, false otherwise.
 */
function isInstalled(root, pkg) {
  try {
    if (JSON.parse(fs.readFileSync(path.join(root, 'Packages', 'manifest.json'), 'utf8'))?.dependencies?.[pkg]) return true;
  } catch { /* No or invalid manifest: check the folders. */ }
  if (fs.existsSync(path.join(root, 'Packages', pkg, 'package.json'))) return true;
  try {
    return fs.readdirSync(path.join(root, 'Library', 'PackageCache')).some(d => d === pkg || d.startsWith(`${pkg}@`));
  } catch {
    return false;
  }
}

/**
 * The folder the project loads the package from: embedded under Packages/, or a local `file:` dependency.
 * @param {string} root The Unity project root.
 * @param {string} pkg The package name.
 * @returns {string|null} The absolute folder, or null for a registry, git URL or cached install.
 */
function packageDir(root, pkg) {
  const embedded = path.join(root, 'Packages', pkg);
  if (fs.existsSync(path.join(embedded, 'package.json'))) return embedded;
  try {
    const dep = JSON.parse(fs.readFileSync(path.join(root, 'Packages', 'manifest.json'), 'utf8'))?.dependencies?.[pkg];
    if (typeof dep === 'string' && dep.startsWith('file:') && !dep.endsWith('.tgz')) return path.resolve(root, 'Packages', dep.slice(5));
  } catch { /* No or invalid manifest. */ }
  return null;
}

/**
 * One sentence on how the shared package stands in the project.
 * Runs `git` in the package folder (3 s limit each) when it is a submodule; reads the last fetched upstream state.
 * @param {string} root The Unity project root.
 * @param {import('./project-config.cjs').Promotion} promotion The package-first settings, with a package name.
 * @returns {string} The sentence; `''` for a clean submodule that is level with upstream.
 */
function packageStatus(root, promotion) {
  const pkg = promotion.package;
  const dir = packageDir(root, pkg);
  const url = promotion.repo ? `https://github.com/${promotion.repo}.git` : '<its repository URL: ask the user>';
  // Package at the repository root: submodule at Packages/<pkg>. Package in a subfolder (the repository is a whole
  // Unity project): submodule elsewhere, loaded through a file: dependency, which Unity uses in place.
  const setup = `git submodule add ${url} Packages/${pkg} if its package.json is at the repository root, else ` +
    `git submodule add ${url} External/<repo name> and set "${pkg}": "file:../External/<repo name>/<path to the package folder>" ` +
    'in Packages/manifest.json; remove any other manifest entry for it';
  if (!isInstalled(root, pkg)) {
    return `${pkg} is not installed in this project: suggest adding it as a git submodule in one line (${setup}); do it only after the user says yes.`;
  }
  /**
   * Runs one git command in the package folder.
   * @param {...string} args The git arguments.
   * @returns {string} The trimmed output, or `''` when git fails or times out.
   */
  const git = (...args) => {
    try {
      return execFileSync('git', ['-C', dir, ...args], { encoding: 'utf8', timeout: 3000, stdio: ['ignore', 'pipe', 'ignore'] }).trim();
    } catch {
      return '';
    }
  };
  // Editable only when the folder sits in a git checkout of its own: a submodule (its superproject is the project) or a
  // separate clone; a folder that belongs to the project's own repository is a copy.
  const top = dir && git('rev-parse', '--show-toplevel');
  if (!top || path.resolve(top) === path.resolve(git('-C', root, 'rev-parse', '--show-toplevel') || root)) {
    return `${pkg} is installed but not as a git submodule, so it cannot be extended yet: when the first change to it ` +
      `is needed, suggest converting it in one line (${setup}); do it only after the user says yes.`;
  }
  const notes = [];
  if (git('status', '--porcelain')) notes.push('uncommitted changes');
  const ahead = Number(git('rev-list', '--count', 'origin/main..HEAD')) || 0;
  if (ahead) notes.push(`${ahead} commit(s) not on upstream main (unsubmitted, pending or rejected work)`);
  // Only commits that touch the package: its repository can hold more, and that changes more often.
  const behind = Number(git('rev-list', '--count', 'HEAD..origin/main', '--', '.')) || 0;
  if (behind) notes.push(`${behind} upstream commit(s) not merged in`);
  if (!notes.length) return '';
  return `Package checkout ${path.relative(root, dir) || dir} (branch ${git('rev-parse', '--abbrev-ref', 'HEAD') || 'unknown'}): ${notes.join('; ')}, as of the last fetch. ` +
    'Mention it in one line; before changing the package, fetch and merge origin/main into the branch (resolve conflicts, run the ' +
    'package tests), and for work that upstream merged or rejected, move the branch back to origin/main or keep it, as the user decides.';
}
