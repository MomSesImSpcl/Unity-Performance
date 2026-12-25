// Reads the opt-in game protection setting of a Unity project: `protection` in unity-perf.json at the project root.
// Usage: node settings.cjs <project root>, prints the setting as JSON, mode `none` if there is no valid one.
// Read-only. For other code, no file, invalid JSON or an invalid value means disabled.
const fs = require('fs');
const path = require('path');

/** The modes, from nothing to changing the project. */
const MODES = ['disabled', 'advisory', 'audit', 'implementation'];

/**
 * @typedef {object} Protection
 * @property {string} mode One of {@link MODES}.
 * @property {boolean} set True if the project has a valid setting, also when it is `disabled`.
 * @property {string[]} domains The domains the project allows: names from the headings of INDEX.md.
 * @property {string[]} approved The measures the user approved; empty unless the mode is `implementation`.
 * @property {string[]} problems What is wrong with the setting, one sentence each.
 */

/**
 * Lists the domains: the `## name:` headings of INDEX.md.
 * @returns {string[]} The domain names.
 * @throws {Error} When INDEX.md cannot be read.
 */
function allDomains() {
  return [...fs.readFileSync(path.join(__dirname, 'INDEX.md'), 'utf8').matchAll(/^## ([a-z]+):/gm)].map(m => m[1]);
}

/**
 * Reads the setting of a project. Anything that is not clearly valid turns protection off.
 * @param {string} root The project root.
 * @returns {Protection} The setting.
 */
function readProtection(root) {
  /**
   * The disabled setting.
   * @param {string} [problem] What is wrong.
   * @returns {Protection} The setting.
   */
  const off = (problem) => ({ mode: 'disabled', set: false, domains: [], approved: [], problems: problem ? [problem] : [] });
  let text;
  try {
    text = fs.readFileSync(path.join(root, 'unity-perf.json'), 'utf8').replace(/^\uFEFF/, '');
  } catch (e) {
    return off(e.code === 'ENOENT' ? undefined : `unity-perf.json cannot be read: ${e.code}`);
  }
  let p;
  try {
    p = JSON.parse(text)?.protection;
  } catch {
    return off('unity-perf.json is not valid JSON');
  }
  if (p === undefined) return off();
  if (!MODES.includes(p?.mode)) return off(`protection.mode must be one of ${MODES.join(', ')}`);
  if (p.mode === 'disabled') return { ...off(), set: true };
  /**
   * Tells whether a value is a list of texts that are not blank.
   * @param {*} v The value.
   * @returns {boolean} True if it is.
   */
  const isList = (v) => Array.isArray(v) && v.every(x => typeof x === 'string' && x.trim());
  const all = allDomains();
  const domains = p.domains ?? all;
  if (!isList(domains) || !domains.length) return off('protection.domains must be a list of names that is not empty');
  const unknown = domains.filter(d => !all.includes(d));
  if (unknown.length) return off(`protection.domains has unknown names: ${unknown.join(', ')}. Known: ${all.join(', ')}`);
  if (p.mode !== 'implementation') return { mode: p.mode, set: true, domains, approved: [], problems: [] };
  if (!isList(p.approved ?? [])) return off('protection.approved must be a list of measures');
  const approved = p.approved ?? [];
  return { mode: p.mode, set: true, domains, approved, problems: approved.length ? [] : ['Nothing is approved yet: propose measures, change nothing'] };
}

module.exports = { MODES, allDomains, readProtection };

if (require.main === module) {
  const { set, mode, ...rest } = readProtection(process.argv[2] ?? process.cwd());
  // An agent must see the difference: `disabled` is the owner's decision, `none` is not.
  console.log(JSON.stringify({ mode: set ? mode : 'none', ...rest }, null, 2));
}
