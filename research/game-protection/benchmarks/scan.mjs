// Searches the files of finished builds for names and texts and prints one table: which marker is in which build.
// node scan.mjs <folder with one build per subfolder> <file with one marker per line: text, optionally "| label"> [build ...]
// "ship" counts files a player would receive; "debug" counts folders and files that Unity says not to ship.
import fs from 'node:fs';
import path from 'node:path';

const [root, markerFile] = process.argv.slice(2);
const markers = fs.readFileSync(markerFile, 'utf8').split(/\r?\n/).filter(Boolean).map(l => {
  const [text, label] = l.split('|').map(s => s.trim());
  return { label: label || text, bytes: [Buffer.from(text, 'utf8'), Buffer.from(text, 'utf16le')] };
});
const isDebug = p => /DontShipIt|DoNotShip|\.(pdb|dSYM|debug)$/i.test(p);
const walk = d => fs.readdirSync(d, { withFileTypes: true }).flatMap(e => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name)]);

const only = process.argv.slice(4);
const builds = fs.readdirSync(root, { withFileTypes: true })
  .filter(e => e.isDirectory() && (!only.length || only.includes(e.name)) && fs.readdirSync(path.join(root, e.name)).some(f => /_Data$/.test(f))).map(e => e.name);
const hits = {};
const sizes = {};
for (const b of builds) {
  hits[b] = markers.map(() => ({ ship: new Set(), debug: new Set() }));
  sizes[b] = { ship: 0, debug: 0 };
  for (const f of walk(path.join(root, b))) {
    const rel = path.relative(path.join(root, b), f).replaceAll('\\', '/');
    const kind = rel.split('/').some(isDebug) ? 'debug' : 'ship';
    const data = fs.readFileSync(f);
    sizes[b][kind] += data.length;
    markers.forEach((m, i) => { if (m.bytes.some(x => data.includes(x))) hits[b][i][kind].add(path.basename(rel)); });
  }
}
const cell = h => (h.ship.size ? 'ship: ' + [...h.ship].slice(0, 3).join(', ') : '–') + (h.debug.size ? ' (debug files)' : '');
console.log(`| Marker | ${builds.join(' | ')} |\n| :--- |${' :--- |'.repeat(builds.length)}`);
markers.forEach((m, i) => console.log(`| ${m.label} | ${builds.map(b => cell(hits[b][i])).join(' | ')} |`));
console.log(`| MiB shipped / debug | ${builds.map(b => `${(sizes[b].ship / 1048576).toFixed(1)} / ${(sizes[b].debug / 1048576).toFixed(1)}`).join(' | ')} |`);
