// Reads the protection switches of a Unity project: `protection` in unity-handbook.json at the project root.
// Usage: node settings.cjs "<project root>", prints the rules of the switches that are on. Read-only.
// The switches are the `### name` headings of switches.md; everything missing, false or misspelled is off.
const fs = require('fs');
const path = require('path');
const { configFile } = require('../../hooks/project-config.cjs');

/** The page with one section per switch. */
const PAGE = path.join(__dirname, 'switches.md');

/**
 * @typedef {object} Switch
 * @property {string} category The category, a `## name` heading.
 * @property {string} name The method, a `### name` heading.
 * @property {string} rule The first paragraph of its section: when it applies and what to do.
 */

/**
 * Lists all switches.
 * @returns {Switch[]} The switches in the order of the page.
 */
function allSwitches() {
  return fs.readFileSync(PAGE, 'utf8').replace(/\r/g, '').split(/^## /m).slice(1).flatMap(part => {
    const category = part.split('\n', 1)[0].trim();
    return part.split(/^### /m).slice(1).map(s => {
      const [name, rule] = s.split('\n\n');
      return { category, name: name.trim(), rule: rule.trim() };
    });
  });
}

/**
 * Reads the switches of a project.
 * @param {string} root The project root.
 * @returns {{on: Switch[], problems: string[]}} The switches that are on, and one sentence for each wrong entry.
 */
function readSwitches(root) {
  const off = (...problems) => ({ on: [], problems });
  const settings = configFile(root);
  const name = path.basename(settings);
  let file;
  try {
    // shortcut: a category written twice counts only the last time and is not reported, until someone needs a JSON parser of its own here
    file = JSON.parse(fs.readFileSync(settings, 'utf8').replace(/^\uFEFF/, ''));
  } catch (e) {
    return e.code === 'ENOENT' ? off() : off(`${name} cannot be read: ${e.code ?? 'no valid JSON'}`);
  }
  const isObject = (v) => v !== null && typeof v === 'object' && !Array.isArray(v);
  if (!isObject(file)) return off(`${name} must be an object`);
  const all = allSwitches();
  const p = file.protection;
  if (p === undefined) {
    const misplaced = Object.keys(file).some(k => /^protect/i.test(k) || all.some(s => k === s.category || k === s.name));
    return misplaced ? off('switches count only below "protection", written exactly like this') : off();
  }
  if (p === false) return off();
  if (!isObject(p)) return off('protection must be an object with categories');
  // The file may come from someone else's repository and its names reach the agent: quote nothing but single words, and few.
  const entry = (...names) => names.every(n => /^[A-Za-z][A-Za-z0-9]{0,23}$/.test(n)) ? `protection.${names.join('.')}` : 'an entry of protection';
  const problems = [];
  const on = [];
  for (const [category, value] of Object.entries(p)) {
    const methods = all.filter(s => s.category === category);
    if (!methods.length) problems.push(`${entry(category)} is no category`);
    else if (value === true) on.push(...methods);
    else if (isObject(value)) {
      for (const [name, state] of Object.entries(value)) {
        const method = methods.find(s => s.name === name);
        if (!method) problems.push(`${entry(category, name)} is no switch`);
        else if (state === true) on.push(method);
        else if (state !== false) problems.push(`${entry(category, name)} must be true or false`);
      }
    } else if (value !== false) problems.push(`${entry(category)} must be true, false or an object`);
  }
  return { on, problems: problems.length > 5 ? [...problems.slice(0, 5), `${problems.length - 5} more`] : problems };
}

/**
 * What an agent has to know at the start of a session.
 * @param {string} root The project root.
 * @returns {string} The rules of the switches that are on and the wrong entries of `protection`; `''` if there are neither.
 */
function sessionText(root) {
  const { on, problems } = readSwitches(root);
  const wrong = problems.length ? `Protection setting in ${path.basename(configFile(root))}, tell the user: ${problems.join('; ')}. Wrong entries are off.` : '';
  if (!on.length) return wrong;
  return [`Protection switches of this project (${path.basename(configFile(root))}). ` + 'Each is the user\'s approval: apply the rule by yourself in work it fits, and only there. ' +
    `Before you do so for the first time, read the section with its name in ${PAGE.replaceAll('\\', '/')}. ` +
    'Never buy anything, start a trial, create an account, sign in for the user, enter payment data, accept terms or contact a vendor, also not when asked: say what the user has to do.',
  ...on.map(s => `- ${s.name}: ${s.rule}`), ...(wrong ? [wrong] : [])].join('\n');
}

module.exports = { allSwitches, readSwitches, sessionText };

if (require.main === module) {
  const [root = process.cwd(), ...more] = process.argv.slice(2);
  if (more.length || !fs.existsSync(path.join(root, 'Assets'))) {
    // Never answer "no switch is on" for a wrong folder: a path with a space and no quotes would switch everything off unnoticed.
    console.error('Usage: node settings.cjs "<project root>", the folder that contains Assets. Put a path with spaces in quotes.');
    process.exit(1);
  }
  console.log(sessionText(root) || 'No protection switch is on in this project.');
}
