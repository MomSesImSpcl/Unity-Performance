// Checks every "<ID> (homed in X)" citation in research/merged/*.md against the homed lists.
// Usage: node cites.cjs <research dir> <merge dir with topics/>; prints mismatches, exits 1 if any.
const fs = require('fs'), path = require('path');
const [res, dir] = process.argv.slice(2);
const topics = fs.readdirSync(path.join(dir, 'topics')).filter(f => f.endsWith('.homed.tsv')).map(f => f.slice(0, -10));
const home = new Map(); // id -> Set of topics (re-homed IDs sit in two lists)
for (const t of topics) for (const l of fs.readFileSync(path.join(dir, 'topics', t + '.homed.tsv'), 'utf8').split(/\r?\n/)) {
  const id = l.split('\t')[0]; if (!id) continue;
  if (!home.has(id)) home.set(id, new Set()); home.get(id).add(t);
}
// Pilot homes: index.tsv column 4 names the pilot candidate (LOOPS-nn or NUMERICS-nn) that holds the ID.
for (const l of fs.readFileSync(path.join(dir, 'index.tsv'), 'utf8').split(/\r?\n/).slice(1)) {
  const [id, , , pilot = ''] = l.split('\t'), m = pilot.match(/\b(LOOPS|NUMERICS)-\d+/);
  if (id && m) { if (!home.has(id)) home.set(id, new Set()); home.get(id).add(m[1].toLowerCase()); }
}
const merged = path.join(res, 'merged'), files = fs.readdirSync(merged).filter(f => f.endsWith('.md') && !f.startsWith('homes'));
const prefix = new Map(); // candidate prefix -> topic, from "### PREFIX-nn" headings
for (const f of files) { const t = f.slice(0, -3); for (const m of fs.readFileSync(path.join(merged, f), 'utf8').matchAll(/^### ([A-Z]+)-\d+/gm)) if (topics.includes(t)) prefix.set(m[1], t); }
const target = x => { // topic named in the "(homed in X)" text, or null when it names none
  const c = x.match(/\b([A-Z]+)-\d+/); if (c && prefix.has(c[1])) return prefix.get(c[1]);
  return topics.filter(t => x.includes(t)).sort((a, b) => b.length - a.length)[0] || null;
};
let bad = 0;
for (const f of files) fs.readFileSync(path.join(merged, f), 'utf8').split(/\r?\n/).forEach((l, i) => {
  for (const m of l.matchAll(/((?:[A-Z]\d{2,3}-F\d{2}(?:\s*(?:,|and)\s*)?)+)\s*\(homed in ([^)]*)\)/g)) {
    const t = target(m[2]); if (!t) continue;
    for (const id of m[1].match(/[A-Z]\d{2,3}-F\d{2}/g)) {
      const h = home.get(id);
      if (!h || !h.has(t)) { bad++; console.log(`${f}:${i + 1} ${id} cited as homed in ${t}, home: ${h ? [...h].join('/') : 'none'}`); }
    }
  }
});
console.log(`mismatches: ${bad}`); process.exit(bad ? 1 : 0);
