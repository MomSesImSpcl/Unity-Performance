// Reads the project's own plugin settings from unity-perf.json at the project root. Read-only: no hook ever
// creates or rewrites it. A missing, unreadable or malformed file means the defaults (promotion off).
const fs = require('fs');
const path = require('path');

const CONFIG_FILE = 'unity-perf.json';

/** Returns the promotion settings of the project at cwd; enabled only when the file sets it to true. */
function readPromotion(cwd) {
  let config;
  try {
    config = JSON.parse(fs.readFileSync(path.join(cwd || process.cwd(), CONFIG_FILE), 'utf8'));
  } catch {
    return { enabled: false }; // No file or invalid JSON: promotion stays off.
  }
  const p = config?.promotion ?? {};
  const pkg = typeof p.package === 'string' ? p.package.trim() : '';
  const repo = typeof p.repo === 'string' ? p.repo.trim() : '';
  return { enabled: p.enabled === true, package: pkg, repo };
}

/** One hook sentence about promotion, or '' when it is off; a missing package or repo makes Claude ask, never guess. */
function promotionHint(cwd) {
  const p = readPromotion(cwd);
  if (!p.enabled) return '';
  const target = p.package
    ? `${p.package}${p.repo ? ` (repo ${p.repo})` : ' (no repo given: ask the user for it, never guess one)'}`
    : 'the shared helper package (none named: ask the user which package and repo, never guess)';
  return `${CONFIG_FILE} enables helper promotion: a new project-agnostic helper group also goes to ${target} ` +
    'in the project PR, package PR and swap PR steps of the design reuse topic, marked `// promote: <package> #<package-PR>`.';
}

module.exports = { CONFIG_FILE, readPromotion, promotionHint };
