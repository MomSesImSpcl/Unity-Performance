// SessionStart hook: in a Unity project, tell Claude before any code is written that existing helpers are searched
// with find_helper first, and, when helper promotion is on but its package is not installed, to suggest installing it.
// Silent outside a Unity project. Reads files only; never installs or writes anything.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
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
  if (promotion.enabled && promotion.package && !isInstalled(root, promotion.package)) {
    text += ` Helper promotion targets ${promotion.package}, which this project does not have installed: ` +
      `suggest installing it in one line${promotion.repo ? ` (see the ${promotion.repo} README for its install URL)` : ''}; ` +
      'install it only after the user says yes.';
  }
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
