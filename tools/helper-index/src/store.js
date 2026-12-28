// The per-machine helper index of one Unity project: Library/UnityPerfIndex/index.json, refreshed by file mtime.
// Library/ is ignored by Unity's own .gitignore, so the index never reaches the repository.
const fs = require('fs');
const path = require('path');
const { extractEntries } = require('./parse');
const { Bm25, entryTokens } = require('./bm25');

/** The folders below a project root that are always indexed; {@link scopeOf} adds local packages. */
const SCOPE = ['Assets', 'Packages', path.join('Library', 'PackageCache')];
/** The format version of the saved index; an index of another version is rebuilt from scratch. */
const INDEX_VERSION = 3; // 2: private members indexed and marked. 3: <remarks>, <param> and <returns> indexed.

/**
 * True when dir looks like a Unity project root.
 * @param {string} dir The folder.
 * @returns {boolean} True if the folder holds Assets/ and ProjectSettings/, false otherwise.
 */
const isUnityRoot = (dir) => fs.existsSync(path.join(dir, 'Assets')) && fs.existsSync(path.join(dir, 'ProjectSettings'));

/**
 * The Unity project root at or above start, else one directly below it (a repository holding the project in a
 * subfolder), else null.
 * @param {string} start The folder to start from.
 * @returns {string|null} The project root, or null when none is found.
 */
function findUnityRoot(start) {
  for (let dir = path.resolve(start); ; dir = path.dirname(dir)) {
    if (isUnityRoot(dir)) return dir;
    if (path.dirname(dir) === dir) break;
  }
  try {
    for (const e of fs.readdirSync(start, { withFileTypes: true })) {
      if (e.isDirectory() && isUnityRoot(path.join(start, e.name))) return path.join(start, e.name);
    }
  } catch { /* Unreadable start folder: no project. */ }
  return null;
}

/**
 * The path of a project's saved index.
 * @param {string} root The Unity project root.
 * @returns {string} The path of `Library/UnityPerfIndex/index.json` below `root`.
 */
const indexPath = (root) => path.join(root, 'Library', 'UnityPerfIndex', 'index.json');
/**
 * The index key of a file: its path relative to the project root, with forward slashes.
 * @param {string} root The Unity project root.
 * @param {string} file The file path.
 * @returns {string} The key, such as `Assets/Scripts/Inventory.cs`.
 */
const toKey = (root, file) => path.relative(root, file).split(path.sep).join('/');

/**
 * True when a file or folder lies in one of the folders.
 * @param {string[]} scope The folders' keys, as {@link scopeOf} returns them.
 * @param {string} key The key of the file or folder.
 * @returns {boolean} True if it is one of the folders or lies below one, false otherwise.
 */
const inScope = (scope, key) => scope.some(s => key === s || key.startsWith(`${s}/`));

/**
 * The folders to index: Assets, Packages, Library/PackageCache and the folders of packages that Packages/manifest.json
 * loads from elsewhere through "file:" (a submodule in External/, for example).
 * @param {string} root The Unity project root.
 * @returns {string[]} The folders' keys, as {@link toKey} returns them.
 */
function scopeOf(root) {
  const scope = SCOPE.map(s => toKey(root, path.join(root, s)));
  let dependencies;
  try { ({ dependencies } = JSON.parse(fs.readFileSync(path.join(root, 'Packages', 'manifest.json'), 'utf8').replace(/^\uFEFF/, ''))); } catch { /* No or broken manifest: no local packages. */ }
  for (const v of Object.values(dependencies ?? {})) {
    if (typeof v !== 'string' || !v.startsWith('file:')) continue;
    const dir = path.resolve(root, 'Packages', v.slice(5)), key = toKey(root, dir);
    // shortcut: a package on another drive is left out, its key would not be relative; store absolute keys if someone needs it.
    if (!path.isAbsolute(key) && !inScope(scope, key) && fs.statSync(dir, { throwIfNoEntry: false })?.isDirectory()) scope.push(key);
  }
  return scope;
}

/** Test folders (Tests, Unity.Collections.Tests) hold no helpers to reuse and crowd the results. */
const TEST_DIR = /(^|\.)Tests?$/i;

/**
 * Every .cs file in the scope folders; skips hidden and test folders and the "~" folders Unity ignores (Samples~).
 * @param {string} root The Unity project root.
 * @returns {string[]} The file paths, joined onto `root`; unreadable folders are skipped.
 */
function listSources(root) {
  const files = [];
  /**
   * Adds the .cs files below a folder to `files`, recursively.
   * @param {string} dir The folder.
   */
  const walk = (dir) => {
    let list;
    try { list = fs.readdirSync(dir, { withFileTypes: true }); } catch { return; }
    for (const e of list) {
      if (e.name.startsWith('.') || e.name.endsWith('~')) continue;
      const full = path.join(dir, e.name);
      if (e.isDirectory()) { if (!TEST_DIR.test(e.name)) walk(full); }
      else if (e.name.endsWith('.cs')) files.push(full);
    }
  };
  for (const s of scopeOf(root)) walk(path.join(root, s));
  return files;
}

/**
 * The file record of one source file.
 * @typedef {object} FileRecord
 * @property {number} mtimeMs The file's modification time when it was parsed.
 * @property {number} size The file's size in bytes when it was parsed.
 * @property {Array<object>} entries The file's entries, as `extractEntries` returns them.
 */

/**
 * The helper index of one project.
 * @typedef {object} Index
 * @property {number} version The format version, {@link INDEX_VERSION}.
 * @property {Object<string, FileRecord>} files The record of each source file, by {@link toKey} key.
 */

/**
 * The saved index, or null when there is none or it is from another format version.
 * @param {string} root The Unity project root.
 * @param {string} [file] The index file; {@link indexPath} of `root` by default.
 * @returns {Index|null} The index, or null when the file is missing, unreadable, invalid or of another version.
 */
function loadIndex(root, file = indexPath(root)) {
  try {
    const index = JSON.parse(fs.readFileSync(file, 'utf8'));
    return index.version === INDEX_VERSION ? index : null;
  } catch {
    return null;
  }
}

/**
 * Writes the index atomically, so a reader never sees half a file.
 * Creates the folder, writes `<file>.<pid>.tmp` and renames it over the index file.
 * @param {string} root The Unity project root.
 * @param {Index} index The index to save.
 * @param {string} [file] The index file; {@link indexPath} of `root` by default.
 * @throws {Error} When the folder or file cannot be written.
 */
function saveIndex(root, index, file = indexPath(root)) {
  fs.mkdirSync(path.dirname(file), { recursive: true });
  const tmp = `${file}.${process.pid}.tmp`;
  fs.writeFileSync(tmp, JSON.stringify(index));
  fs.renameSync(tmp, file);
}

/**
 * Parses one file into its index record; an unreadable file becomes an empty record.
 * @param {string} file The .cs file path.
 * @param {fs.Stats} stat The file's stats, stored to detect later changes.
 * @returns {Promise<FileRecord>} The record.
 */
async function recordOf(file, stat) {
  let entries = [];
  try { entries = await extractEntries(fs.readFileSync(file, 'utf8')); } catch { /* Unreadable or unparsable: no entries. */ }
  return { mtimeMs: stat.mtimeMs, size: stat.size, entries };
}

/**
 * Brings the index of root up to date: parses new and changed files, drops deleted ones.<br/>
 * Returns { index, changed } where changed counts reparsed or removed files.
 * Does not save the index; see {@link saveIndex}.
 * @param {string} root The Unity project root.
 * @param {Index|null} [index] The index to update in place; the saved one ({@link loadIndex}) by default, or a new one
 * when that is null.
 * @returns {Promise<{index: Index, changed: number}>} The updated index and the number of reparsed or removed files.
 */
async function refreshIndex(root, index = loadIndex(root)) {
  index ??= { version: INDEX_VERSION, files: {} };
  const seen = new Set();
  let changed = 0;
  for (const file of listSources(root)) {
    const key = toKey(root, file);
    seen.add(key);
    let stat;
    try { stat = fs.statSync(file); } catch { continue; }
    const old = index.files[key];
    if (old && old.mtimeMs === stat.mtimeMs && old.size === stat.size) continue;
    index.files[key] = await recordOf(file, stat);
    changed++;
    if (changed % 64 === 0) await new Promise(setImmediate); // Keep the MCP connection responsive during a full build.
  }
  for (const key of Object.keys(index.files)) if (!seen.has(key)) { delete index.files[key]; changed++; }
  return { index, changed };
}

/**
 * All entries of an index, each with its file key.
 * @param {Index} index The index.
 * @returns {Array<object>} Copies of the entries, each with a `file` property.
 */
const allEntries = (index) => Object.entries(index.files).flatMap(([file, r]) => r.entries.map(e => ({ ...e, file })));

/**
 * Top-k entries of the project for a free-text query.
 * Builds a new {@link Bm25} over the whole index on every call.
 * @param {Index} index The index.
 * @param {string} query The free-text query.
 * @param {number} [limit] The most results to return; 10 by default.
 * @param {boolean} [includePrivate] True to include members not visible outside their type, false otherwise; true by
 * default.
 * @returns {Array<{entry: object, score: number}>} The results, best first.
 */
function search(index, query, limit, includePrivate = true) {
  return new Bm25(allEntries(index)).search(query, limit, includePrivate ? undefined : (e) => !e.private);
}

// A new method whose own BM25 score is matched this closely by another member is reported as a likely duplicate.
// Measured on a Unity 6 project (59k entries): near-copies with reworded docs scored 0.60-0.71, unrelated methods <= 0.44.
// shortcut: one fixed ratio from one real project; make it configurable if it misfires elsewhere.
/** The share of a new method's own score another method must reach to be reported as a likely duplicate. */
const DUPLICATE_RATIO = 0.6;

/**
 * Updates the index for one edited .cs file and returns likely duplicates of the methods the edit added:
 * [{ added, existing }]. Returns [] when the file is outside a Unity project or the project has no index yet
 * (the find_helper server builds it).
 * Saves the updated index to the project's index file.
 * @param {string} filePath The edited file.
 * @returns {Promise<Array<{added: object, existing: object}>>} Each added method with its closest existing method,
 * both with a `file` key; empty when nothing is close.
 * @throws {Error} Rejects when the updated index cannot be saved.
 */
async function checkEdit(filePath) {
  const file = path.resolve(filePath);
  const root = findUnityRoot(path.dirname(file));
  if (!root) return [];
  const key = toKey(root, file);
  if (!inScope(scopeOf(root), key)) return [];
  const index = loadIndex(root);
  if (!index) return [];
  let stat;
  try { stat = fs.statSync(file); } catch { return []; }
  const before = new Set((index.files[key]?.entries ?? []).map(e => `${e.name}|${e.signature}`));
  index.files[key] = await recordOf(file, stat);
  saveIndex(root, index);
  const added = index.files[key].entries.filter(e => e.kind === 'method' && !before.has(`${e.name}|${e.signature}`));
  if (!added.length) return [];
  const entries = allEntries(index).filter(e => e.kind === 'method'); // Methods only: fewer to score, no false hits on fields.
  // Doc comment details stay out: DUPLICATE_RATIO was measured on name, signature and summary.
  const bm25 = new Bm25(entries, false);
  const found = [];
  for (const a of added) {
    const self = entries.findIndex(e => e.file === key && e.name === a.name && e.signature === a.signature);
    const scores = bm25.scores(entryTokens(a, false));
    const own = scores.get(self) ?? 0;
    let best = -1;
    for (const [doc, score] of scores) {
      if (entries[doc].name === a.name) continue; // Skip itself and its own overloads.
      if (best < 0 || score > scores.get(best)) best = doc;
    }
    if (best >= 0 && own > 0 && scores.get(best) >= DUPLICATE_RATIO * own) found.push({ added: { ...a, file: key }, existing: entries[best] });
  }
  return found;
}

module.exports = { findUnityRoot, indexPath, listSources, loadIndex, saveIndex, refreshIndex, search, checkEdit, allEntries, DUPLICATE_RATIO };
