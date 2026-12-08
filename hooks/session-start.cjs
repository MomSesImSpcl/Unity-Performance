// SessionStart hook: in a Unity project, tell Claude before any code is written that existing helpers are searched
// with find_helper first, and, when package-first development is on, how the shared package stands: not installed or
// not a git submodule yet (suggest the setup), or a submodule with uncommitted, unsubmitted or upstream changes.
// Silent outside a Unity project. Reads files and local git state only; never fetches, installs or writes anything.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const { execFileSync } = require('child_process');
const fs = require('fs');
const path = require('path');
const { readPromotion, promotionHint } = require('./project-config.cjs');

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
    return; // Index bundle missing or broken: the .cs hook still gives the rule check.
  }
  if (!root) return;
  const plugin = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const reuse = path.join(plugin, 'knowledge', 'design', 'reuse-and-extensions.md');
  let text = 'Unity project: to find C# code by what it does ("where is X handled", "is there something that does Y"), search ' +
    'with the unity-perf find_helper tool first, before grep; it ranks members by name, signature and doc comment ' +
    '(if it is not in your tool list, load it with tool search; on error, grep Assets/, Packages/ and ' +
    'Library/PackageCache/). Always do so before writing a helper, extension method or utility, to find an existing ' +
    'one; confirm a match with LSP hover if available, then read the file. ' +
    `Logic needed twice or clearly general becomes a shared helper as ${reuse} describes.`;
  const promotion = readPromotion(cwd);
  if (promotion.enabled) text += ` ${promotionHint(cwd)}`;
  if (promotion.enabled && promotion.package) text += ` ${packageStatus(root, promotion)}`;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: text } }));
});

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
  const behind = Number(git('rev-list', '--count', 'HEAD..origin/main')) || 0;
  if (behind) notes.push(`${behind} upstream commit(s) not merged in`);
  if (!notes.length) return '';
  return `Package checkout ${path.relative(root, dir) || dir} (branch ${git('rev-parse', '--abbrev-ref', 'HEAD') || 'unknown'}): ${notes.join('; ')}, as of the last fetch. ` +
    'Mention it in one line; before changing the package, fetch and merge origin/main into the branch (resolve conflicts, run the ' +
    'package tests), and for work that upstream merged or rejected, move the branch back to origin/main or keep it, as the user decides.';
}
