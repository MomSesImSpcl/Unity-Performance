// Reads the plugin settings: the user's defaults (Claude Code plugin options, passed to hooks as
// CLAUDE_PLUGIN_OPTION_* variables) overridden by the project's own unity-perf.json at the project root.
// Read-only: no hook ever creates or rewrites the file. A missing, unreadable or malformed file means the
// user's defaults; without those, the built-in defaults (promotion off).
const fs = require('fs');
const path = require('path');

const CONFIG_FILE = 'unity-perf.json';

/** The user's promotion defaults from the plugin options; fields the user did not set stay undefined. */
function userPromotion(env = process.env) {
  const text = (key) => (typeof env[key] === 'string' && env[key].trim() !== '' ? env[key].trim() : undefined);
  const enabled = text('CLAUDE_PLUGIN_OPTION_PROMOTION_ENABLED');
  return {
    enabled: enabled === undefined ? undefined : enabled.toLowerCase() === 'true',
    package: text('CLAUDE_PLUGIN_OPTION_PROMOTION_PACKAGE'),
    repo: text('CLAUDE_PLUGIN_OPTION_PROMOTION_REPO'),
  };
}

/** The promotion object of the project's unity-perf.json, or {} when the file is missing or invalid. */
function projectPromotion(cwd) {
  try {
    const p = JSON.parse(fs.readFileSync(path.join(cwd || process.cwd(), CONFIG_FILE), 'utf8'))?.promotion;
    return p && typeof p === 'object' ? p : {};
  } catch {
    return {}; // No file or invalid JSON: the user's defaults apply.
  }
}

/** Returns the promotion settings for the project at cwd: each field the project sets wins over the user's default. */
function readPromotion(cwd, env = process.env) {
  const user = userPromotion(env);
  const project = projectPromotion(cwd);
  const str = (v) => (typeof v === 'string' ? v.trim() : undefined);
  const enabled = typeof project.enabled === 'boolean' ? project.enabled : user.enabled === true;
  return { enabled, package: str(project.package) ?? user.package ?? '', repo: str(project.repo) ?? user.repo ?? '' };
}

/** One hook sentence about promotion, or '' when it is off; a missing package or repo makes Claude ask, never guess. */
function promotionHint(cwd) {
  const p = readPromotion(cwd);
  if (!p.enabled) return '';
  const target = p.package
    ? `${p.package}${p.repo ? ` (repo ${p.repo})` : ' (no repo given: ask the user for it, never guess one)'}`
    : 'the shared helper package (none named: ask the user which package and repo, never guess)';
  return `Helper promotion is on (plugin options or ${CONFIG_FILE}): a new project-agnostic helper group also goes to ${target} ` +
    'in the project PR, package PR and swap PR steps of the design reuse topic, marked `// promote: <package> #<package-PR>`.';
}

module.exports = { CONFIG_FILE, readPromotion, promotionHint };
