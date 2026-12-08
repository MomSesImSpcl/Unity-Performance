// Reads the project's own package choices from .unity-perf/package-overrides.md (copied from
// templates/package-overrides.md by the user). Read-only: no hook ever creates, rewrites or migrates this file.
// Unknown or missing columns are ignored so older files keep working after a plugin update.
const fs = require('fs');
const path = require('path');

/** Path of the project's package overrides file, relative to the project root. */
const OVERRIDES_FILE = '.unity-perf/package-overrides.md';

/**
 * One row of the overrides table.
 * @typedef {object} Override
 * @property {string|null} pkg The Unity package the row replaces, or `null` when the first cell names no `com.unity.*` package.
 * @property {string} name The first cell without backticks.
 * @property {string} use What the project uses instead, or what the tool covers.
 * @property {string} docs The docs link, or `''` when the cell holds no http(s) URL.
 */

/**
 * Returns the table rows of the overrides file in the project at cwd, or [] when the file is absent or unreadable.
 * Skips HTML comments, header and separator rows, and rows without a name or use.
 * @param {string|undefined} cwd The project folder; `process.cwd()` when empty.
 * @returns {Override[]} The rows, in file order.
 */
function readOverrides(cwd) {
  let text;
  try {
    text = fs.readFileSync(path.join(cwd || process.cwd(), OVERRIDES_FILE), 'utf8');
  } catch {
    return []; // No file: the project has no overrides.
  }
  const rows = [];
  for (const raw of text.replace(/<!--[\s\S]*?-->/g, '').split('\n')) {
    const line = raw.trim();
    if (!line.startsWith('|') || /^\|\s*-/.test(line)) continue;
    const cells = line.slice(1, line.endsWith('|') ? -1 : undefined).split('|').map(c => c.trim());
    const [first, use, docs] = cells;
    if (!first || !use || /^(unity package|tool)$/i.test(first)) continue;
    const pkg = (first.match(/com\.unity\.[\w.-]+/) || [null])[0];
    rows.push({ pkg, name: first.replace(/`/g, ''), use, docs: /^https?:\/\//.test(docs || '') ? docs : '' });
  }
  return rows;
}

/**
 * Formats one override for a hook message; a row without a docs link asks for one instead of guessing it.
 * @param {Override} row A row from {@link readOverrides}.
 * @returns {string} The row as one phrase.
 */
function describe(row) {
  const docs = row.docs ? `docs: ${row.docs}` : 'no docs link given: ask the user for it, never guess one';
  return row.pkg ? `${row.name} → ${row.use} (${docs})` : `${row.name}, covers ${row.use} (${docs})`;
}

module.exports = { OVERRIDES_FILE, readOverrides, describe };
