// The project map in the session-start text: names the map a project sets as `map` in unity-handbook.json and the lines
// of it whose paths no longer exist, or tells Claude to suggest a map in a large project that has none.
// A session starts again after a long conversation is shortened, so the map comes back then too. Reads files only.
const fs = require('fs');
const path = require('path');
const { CONFIG_FILE, configFile, projectSetting } = require('./project-config.cjs');

/** From this many scripts below Assets/ a project counts as large. A chosen limit, not a measured one. */
const LARGE = 500;
/** The most folders the script count opens, so that the session start stays quick. */
const MAX_FOLDERS = 5000;

/**
 * Tells whether a project has at least {@link LARGE} scripts below Assets/; stops counting there.
 * shortcut: a project whose scripts all come after {@link MAX_FOLDERS} other folders counts as small, until one shows up.
 * @param {string} root The Unity project root.
 * @returns {boolean} True if the project is large, false otherwise.
 */
function isLarge(root) {
  const folders = [path.join(root, 'Assets')];
  let scripts = 0;
  for (let i = 0; i < folders.length && i < MAX_FOLDERS; i++) {
    let items;
    try { items = fs.readdirSync(folders[i], { withFileTypes: true }); } catch { continue; }
    for (const item of items) {
      if (item.isDirectory()) folders.push(path.join(folders[i], item.name));
      else if (item.name.endsWith('.cs') && ++scripts >= LARGE) return true;
    }
  }
  return false;
}

/**
 * The lines of a map that name a path which no longer exists. Checked are paths in backticks that start with Assets/,
 * ProjectSettings/ or the folder of a package that lies in Packages/; patterns and placeholders are left out.
 * Only line numbers leave this function: the map may come from someone else's repository, and its text would reach the
 * agent as part of this hook's instructions.
 * @param {string} root The Unity project root.
 * @param {string} text The map's Markdown text.
 * @returns {number[]} The line numbers, counted from 1.
 */
function outdatedLines(root, text) {
  return text.split('\n').flatMap((line, i) => {
    const gone = [...line.matchAll(/`((?:Assets|Packages|ProjectSettings)\/[^`<>*?{}|"]{1,200}?)(?::\d+)?`/g)].some(([, p]) => {
      const parts = p.split('/');
      if (parts.some(s => /^\.+$/.test(s))) return false; // `..` leads out of the project, `...` stands for something.
      if (parts[0] === 'Packages' && !fs.existsSync(path.join(root, ...parts.slice(0, 2)))) return false; // From the registry: not in this folder.
      return !fs.existsSync(path.join(root, p));
    });
    return gone ? [i + 1] : [];
  });
}

/**
 * The map file a project names, if it is an ordinary Markdown file inside the project.
 * @param {string} root The Unity project root.
 * @param {*} map The setting `map` as written in the file.
 * @returns {string|null} The absolute path, or `null` when the value is no such file or reads like a sentence.
 */
function mapFile(root, map) {
  if (typeof map !== 'string' || !/^[^\n\r]{1,150}\.md$/i.test(map) || /[.:;,!?]\s/.test(map)) return null;
  try {
    const file = fs.realpathSync(path.join(root, map.replace(/\\/g, '/')));
    const inside = path.relative(fs.realpathSync(root), file);
    return !inside.startsWith('..') && !path.isAbsolute(inside) && fs.statSync(file).isFile() ? file : null;
  } catch {
    return null; // Missing or unreadable.
  }
}

/**
 * The part of the session-start text on the project map.
 * @param {string} root The Unity project root.
 * @param {string} plugin The plugin root.
 * @returns {string} The text with a leading space, or `''` for a small project without a map.
 */
function mapHint(root, plugin) {
  const guide = path.join(plugin, 'knowledge', 'project-guide');
  const map = projectSetting(root, 'map');
  if (map === undefined) {
    if (!isLarge(root)) return '';
    return ` This project is large and names no project map. Work in it as ${path.join(guide, 'INDEX.md')} describes; at the first task in which you had to ` +
      `find your way, suggest a map in one line, and write it (${path.join(guide, 'project-map.md')}) and set map in ${CONFIG_FILE} only after the user says yes.`;
  }
  const file = mapFile(root, map);
  if (!file) return ` The entry map in ${path.basename(configFile(root))} names no Markdown file inside the project: tell the user.`;
  const lines = outdatedLines(root, fs.readFileSync(file, 'utf8'));
  return ` Project map: ${file}. Read it before you search for code or decide where new code goes, and correct it in the same change when an owner, a place or an ` +
    `interface changes (${path.join(guide, 'project-map.md')}); how to work in existing code: ${path.join(guide, 'INDEX.md')}.` +
    (lines.length ? ` The map names paths that no longer exist in line ${lines.slice(0, 10).join(', ')}${lines.length > 10 ? ` and ${lines.length - 10} more` : ''}: correct them when you know the new place.` : '');
}

module.exports = { LARGE, mapHint };
