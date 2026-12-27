// Reads the plugin settings: the user's defaults (Claude Code plugin options, passed to hooks as
// CLAUDE_PLUGIN_OPTION_* variables) overridden by the project's own unity-handbook.json at the project root.
// Read-only: no hook ever creates or rewrites the file. A missing, unreadable or malformed file means the
// user's defaults; without those, the built-in defaults (package-first development off).
const fs = require('fs');
const path = require('path');

/** File name of the project's plugin settings, at the project root. */
const CONFIG_FILE = 'unity-handbook.json';
/** Its name before 3.0.0, still read in projects that have no {@link CONFIG_FILE}. */
const OLD_CONFIG_FILE = 'unity-perf.json';

/**
 * The settings file of a project: {@link CONFIG_FILE}, or {@link OLD_CONFIG_FILE} when only that one exists.
 * @param {string} root The project folder.
 * @returns {string} The absolute path; it names {@link CONFIG_FILE} when neither file exists.
 */
function configFile(root) {
  const old = path.join(root, OLD_CONFIG_FILE);
  const current = path.join(root, CONFIG_FILE);
  return !fs.existsSync(current) && fs.existsSync(old) ? old : current;
}

/**
 * How Claude works with the shared helper package, from least to most autonomous:
 * `disabled` uses the package without changing it; `local` extends it without upstream PRs; `maintainer` also opens
 * upstream PRs and merges them once the required checks pass.
 */
const MODES = ['disabled', 'local', 'maintainer'];

/**
 * Package-first settings (the `promotion` object in unity-handbook.json, kept under its old name).
 * @typedef {object} Promotion
 * @property {string} mode One of {@link MODES}.
 * @property {boolean} enabled True if the mode is not `disabled`, false otherwise.
 * @property {string} package The shared helper package, or `''` when none is set.
 * @property {string} repo The GitHub owner/name of that package's repository, or `''` when none is set.
 */

/**
 * Turns a mode setting into one of {@link MODES}. The mode `contributor`, which 3.0.0 removed, and a legacy `enabled`
 * flag of `true` become `local`, so nobody's pull requests start merging by themselves; `false` becomes `disabled`.
 * @param {*} mode The `mode` value, any type.
 * @param {*} enabled The legacy `enabled` value, any type.
 * @returns {string|undefined} The mode, or undefined when neither value is set or valid.
 */
function toMode(mode, enabled) {
  const m = typeof mode === 'string' ? mode.trim().toLowerCase() : '';
  if (MODES.includes(m)) return m;
  if (m === 'contributor') return 'local';
  if (typeof enabled === 'boolean') return enabled ? 'local' : 'disabled';
  return undefined;
}

/**
 * The user's defaults from the plugin options; fields the user did not set stay undefined.
 * @param {Object<string, string|undefined>} [env] The environment holding the `CLAUDE_PLUGIN_OPTION_PROMOTION_*`
 * variables; `process.env` by default.
 * @returns {{mode: string|undefined, package: string|undefined, repo: string|undefined}} The user's defaults.
 */
function userPromotion(env = process.env) {
  /**
   * Reads one environment variable.
   * @param {string} key The variable name.
   * @returns {string|undefined} The trimmed value, or undefined when the variable is unset, not a string or blank.
   */
  const text = (key) => (typeof env[key] === 'string' && env[key].trim() !== '' ? env[key].trim() : undefined);
  const enabled = text('CLAUDE_PLUGIN_OPTION_PROMOTION_ENABLED');
  return {
    mode: toMode(text('CLAUDE_PLUGIN_OPTION_PROMOTION_MODE'), enabled === undefined ? undefined : enabled.toLowerCase() === 'true'),
    package: text('CLAUDE_PLUGIN_OPTION_PROMOTION_PACKAGE'),
    repo: text('CLAUDE_PLUGIN_OPTION_PROMOTION_REPO'),
  };
}

/**
 * The promotion object of the project's unity-handbook.json, or {} when the file is missing or invalid.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {object} The `promotion` object as written in the file, not validated, or `{}`.
 */
function projectPromotion(cwd) {
  try {
    const p = JSON.parse(fs.readFileSync(configFile(cwd || process.cwd()), 'utf8'))?.promotion;
    return p && typeof p === 'object' ? p : {};
  } catch {
    return {}; // No file or invalid JSON: the user's defaults apply.
  }
}

/**
 * Returns the settings for the project at cwd: each field the project sets wins over the user's default.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @param {Object<string, string|undefined>} [env] The environment holding the user's plugin options; `process.env`
 * by default.
 * @returns {Promotion} The merged settings; the mode is `disabled` unless the project or the user sets another.
 */
function readPromotion(cwd, env = process.env) {
  const user = userPromotion(env);
  const project = projectPromotion(cwd);
  /**
   * Trims a value from unity-handbook.json.
   * @param {*} v The value.
   * @returns {string|undefined} The trimmed string, or undefined when `v` is not a string.
   */
  const str = (v) => (typeof v === 'string' ? v.trim() : undefined);
  const mode = toMode(project.mode, project.enabled) ?? user.mode ?? 'disabled';
  return { mode, enabled: mode !== 'disabled', package: str(project.package) ?? user.package ?? '', repo: str(project.repo) ?? user.repo ?? '' };
}

/** What Claude does with a finished helper group in each mode after `disabled`. */
const MODE_STEPS = {
  local: 'commit it on a local branch in the submodule and open no upstream pull request',
  maintainer: 'commit it on its own branch in the submodule, open one pull request per helper group upstream with a ' +
    'Conventional Commits title, run the package tests, and enable auto-merge (`gh pr merge --auto --squash`) so it ' +
    'merges once the required checks pass; first confirm `main` has a required status check (`gh api ' +
    'repos/<repo>/rules/branches/main` lists `required_status_checks`), else auto-merge would merge at once untested: then ' +
    'leave the merge to the user and tell them; never change the repository rules or required checks',
};

/**
 * One hook sentence about package-first development, or '' when it is off; a missing package or repo makes Claude
 * ask, never guess.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {string} The sentence, or `''`.
 */
function promotionHint(cwd) {
  const p = readPromotion(cwd);
  if (!p.enabled) return '';
  const target = p.package
    ? `${p.package}${p.repo ? ` (repo ${p.repo})` : ' (no repo given: ask the user for it, never guess one)'}`
    : 'the shared helper package (none named: ask the user which package and repo, never guess)';
  return `Package-first development is on, mode ${p.mode} (plugin options or ${CONFIG_FILE}): decide before writing; ` +
    `new project-agnostic functionality goes straight into ${target}, as knowledge/coding/reuse.md describes. ` +
    `Edit the package only in its git submodule (at Packages/<package>, or elsewhere through a file: dependency), never in Library/PackageCache; ${MODE_STEPS[p.mode]}; ` +
    'then commit the updated submodule in the project.';
}

/**
 * One sentence that has Claude suggest the new names, while a project still uses those from before 3.0.0.
 * @param {string} root The project folder.
 * @returns {string} The sentence with a leading space, or `''` when no old name is left.
 */
function oldNamesHint(root) {
  const old = [[OLD_CONFIG_FILE, CONFIG_FILE], ['.unity-perf', '.unity-handbook']].filter(([name]) => fs.existsSync(path.join(root, name)));
  if (!old.length) return '';
  return ` This project still has ${old.map(([name, current]) => `${name} (now ${current})`).join(' and ')}: the old name counts only while the new one is missing, ` +
    'so never create the new one beside it. Suggest renaming in one line; do it after a yes.';
}

module.exports = { CONFIG_FILE, configFile, oldNamesHint, MODES, readPromotion, promotionHint };
