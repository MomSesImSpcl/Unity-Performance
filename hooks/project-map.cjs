// The project map in the session-start text: names the map a project sets as `map` in unity-handbook.json and the paths
// in it that no longer exist, or tells Claude to suggest a map in a large project that has none.
// A session starts again after a long conversation is shortened, so the map comes back then too. Reads files only.
const fs = require('fs');
const path = require('path');
const { CONFIG_FILE, configFile } = require('./project-config.cjs');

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
 * The project paths in a map that no longer exist. Checked are paths in backticks that start with Assets/,
 * ProjectSettings/ or the folder of a package that lies in Packages/; patterns and placeholders are left out.
 * The map may come from someone else's repository and its text reaches the agent: only plain path characters count.
 * @param {string} root The Unity project root.
 * @param {string} text The map's Markdown text.
 * @returns {string[]} The missing paths, each once.
 */
function missingPaths(root, text) {
  const found = new Set();
  for (const [, p] of text.matchAll(/`((?:Assets|Packages|ProjectSettings)\/[\w .()+@&/-]{1,150})(?::\d+)?`/g)) {
    if (p.startsWith('Packages/') && !fs.existsSync(path.join(root, ...p.split('/').slice(0, 2)))) continue; // From the registry: not in this folder.
    if (!p.split('/').includes('..') && !fs.existsSync(path.join(root, p))) found.add(p);
  }
  return [...found];
}

/**
 * The part of the session-start text on the project map.
 * @param {string} root The Unity project root.
 * @param {string} plugin The plugin root.
 * @returns {string} The text with a leading space, or `''` for a small project without a map.
 */
function mapHint(root, plugin) {
  const guide = path.join(plugin, 'knowledge', 'project-guide');
  let map;
  try { map = JSON.parse(fs.readFileSync(configFile(root), 'utf8').replace(/^\uFEFF/, ''))?.map; } catch { /* No or invalid settings: no map. */ }
  if (typeof map !== 'string' || !/^[\w .()+@&/-]{1,150}$/.test(map) || path.isAbsolute(map) || map.split('/').includes('..')) {
    if (map !== undefined) return ` The entry map in ${path.basename(configFile(root))} is not a path inside the project: tell the user.`;
    if (!isLarge(root)) return '';
    return ` This project is large and names no project map. Work in it as ${path.join(guide, 'INDEX.md')} describes; at the first task in which you had to ` +
      `find your way, suggest a map in one line, and write it (${path.join(guide, 'project-map.md')}) and set map in ${CONFIG_FILE} only after the user says yes.`;
  }
  let text;
  try { text = fs.readFileSync(path.join(root, map), 'utf8'); } catch {
    return ` The project map ${map} named in ${path.basename(configFile(root))} cannot be read: tell the user.`;
  }
  const missing = missingPaths(root, text);
  return ` Project map: ${map}. Read it before you search for code or decide where new code goes, and correct it in the same change when an owner, a place or an ` +
    `interface changes (${path.join(guide, 'project-map.md')}); how to work in existing code: ${path.join(guide, 'INDEX.md')}.` +
    (missing.length ? ` These paths in the map no longer exist: ${missing.slice(0, 5).join(', ')}${missing.length > 5 ? ` and ${missing.length - 5} more` : ''}. Correct them when you know the new place.` : '');
}

module.exports = { LARGE, mapHint };
