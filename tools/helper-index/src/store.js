// The per-machine helper index of one Unity project: Library/UnityPerfIndex/index.json, refreshed by file mtime.
// Library/ is ignored by Unity's own .gitignore, so the index never reaches the repository.
const fs = require('fs');
const path = require('path');
const { extractEntries } = require('./parse');
const { Bm25, entryTokens } = require('./bm25');

const SCOPE = ['Assets', 'Packages', path.join('Library', 'PackageCache')];
const INDEX_VERSION = 2; // 2: private members indexed and marked.

/** True when dir looks like a Unity project root. */
const isUnityRoot = (dir) => fs.existsSync(path.join(dir, 'Assets')) && fs.existsSync(path.join(dir, 'ProjectSettings'));

/**
 * The Unity project root at or above start, else one directly below it (a repository holding the project in a
 * subfolder), else null.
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

const indexPath = (root) => path.join(root, 'Library', 'UnityPerfIndex', 'index.json');
const toKey = (root, file) => path.relative(root, file).split(path.sep).join('/');

// Test folders (Tests, Unity.Collections.Tests) hold no helpers to reuse and crowd the results.
const TEST_DIR = /(^|\.)Tests?$/i;

/** Every .cs file in the scope folders; skips hidden and test folders and the "~" folders Unity ignores (Samples~). */
function listSources(root) {
  const files = [];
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
  for (const s of SCOPE) walk(path.join(root, s));
  return files;
}

/** The saved index, or null when there is none or it is from another format version. */
function loadIndex(root, file = indexPath(root)) {
  try {
    const index = JSON.parse(fs.readFileSync(file, 'utf8'));
    return index.version === INDEX_VERSION ? index : null;
  } catch {
    return null;
  }
}

/** Writes the index atomically, so a reader never sees half a file. */
function saveIndex(root, index, file = indexPath(root)) {
  fs.mkdirSync(path.dirname(file), { recursive: true });
  const tmp = `${file}.${process.pid}.tmp`;
  fs.writeFileSync(tmp, JSON.stringify(index));
  fs.renameSync(tmp, file);
}

/** Parses one file into its index record; an unreadable file becomes an empty record. */
async function recordOf(file, stat) {
  let entries = [];
  try { entries = await extractEntries(fs.readFileSync(file, 'utf8')); } catch { /* Unreadable or unparsable: no entries. */ }
  return { mtimeMs: stat.mtimeMs, size: stat.size, entries };
}

/**
 * Brings the index of root up to date: parses new and changed files, drops deleted ones.<br/>
 * Returns { index, changed } where changed counts reparsed or removed files.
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

/** All entries of an index, each with its file key. */
const allEntries = (index) => Object.entries(index.files).flatMap(([file, r]) => r.entries.map(e => ({ ...e, file })));

/** Top-k entries of the project for a free-text query. */
function search(index, query, limit, includePrivate = true) {
  return new Bm25(allEntries(index)).search(query, limit, includePrivate ? undefined : (e) => !e.private);
}

// A new method whose own BM25 score is matched this closely by another member is reported as a likely duplicate.
// Measured on a Unity 6 project (59k entries): near-copies with reworded docs scored 0.60-0.71, unrelated methods <= 0.44.
// shortcut: one fixed ratio from one real project; make it configurable if it misfires elsewhere.
const DUPLICATE_RATIO = 0.6;

/**
 * Updates the index for one edited .cs file and returns likely duplicates of the methods the edit added:
 * [{ added, existing }]. Returns [] when the file is outside a Unity project or the project has no index yet
 * (the find_helper server builds it).
 */
async function checkEdit(filePath) {
  const file = path.resolve(filePath);
  const root = findUnityRoot(path.dirname(file));
  if (!root) return [];
  const key = toKey(root, file);
  if (!SCOPE.some(s => key.startsWith(`${s.split(path.sep).join('/')}/`))) return [];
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
  const bm25 = new Bm25(entries);
  const found = [];
  for (const a of added) {
    const self = entries.findIndex(e => e.file === key && e.name === a.name && e.signature === a.signature);
    const scores = bm25.scores(entryTokens(a));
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
