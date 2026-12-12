// Usage: node research/merge-index.cjs research <outDir>/index.tsv (run first; input for merge-homes.cjs)
// Writes one line per finding: ID \t file \t topics \t pilot placement \t title.
// Pilot placement: "LOOPS-nn"/"NUMERICS-nn" (homed as candidate evidence), "dropped:<topic>", "coverage:<from>><to>", or "".
const fs = require('fs'), path = require('path');
const [dir, out] = process.argv.slice(2);
const ID = /\b[A-Z]\d{2,3}-F\d{2}\b/g;
const rows = new Map();
for (const f of fs.readdirSync(path.join(dir, 'findings')).filter(f => f.endsWith('.md'))) {
  let cur = null;
  for (const l of fs.readFileSync(path.join(dir, 'findings', f), 'utf8').split(/\r?\n/)) {
    const h = l.match(/^###\s+([A-Z]\d+-F\d+):?\s*(.*)$/);
    if (h) { cur = { id: h[1], file: f, title: h[2].trim(), topics: '', place: [] }; rows.set(cur.id, cur); continue; }
    const t = cur && !cur.topics && l.match(/^-\s*Topics:\s*(.*)$/);
    if (t) cur.topics = t[1].trim();
  }
}
const problems = [];
const place = (id, p) => { const r = rows.get(id); if (!r) problems.push(`unknown ID ${id} (${p})`); else r.place.push(p); };
for (const [file, topic] of [['loops.md', 'loops'], ['numerics.md', 'numerics']]) {
  let sec = '', cand = '', covTo = '';
  for (const l of fs.readFileSync(path.join(dir, 'merged', file), 'utf8').split(/\r?\n/)) {
    const s = l.match(/^## (\w+)/); if (s) { sec = s[1]; continue; }
    const c = l.match(/^### ((?:LOOPS|NUMERICS)-\d+)/); if (c) { cand = c[1]; continue; }
    if (sec === 'Candidates' && /^- Evidence:/.test(l)) {
      // An ID followed by "(homed in" is cited, not homed here.
      for (const m of l.matchAll(ID)) if (!/^\s*\(homed in/.test(l.slice(m.index + m[0].length))) place(m[0], cand);
    } else if (sec === 'Dropped') {
      const m = l.match(/^- ([A-Z]\d+-F\d+)/); if (m) place(m[1], `dropped:${topic}`);
    } else if (sec === 'Coverage') {
      let m = l.match(/^- ([A-Z]\d+-F\d+): ([a-z-]+)/);           // loops.md form: "- ID: topic (...)"
      if (m) { place(m[1], `coverage:${topic}>${m[2]}`); continue; }
      m = l.match(/^- ([a-z-]+): (.*)$/);                          // numerics.md form: "- topic: ID, ID"
      if (m) for (const id of m[2].replace(/\([^)]*\)/g, '').match(ID) || []) place(id, `coverage:${topic}>${m[1]}`);
    }
  }
}
const lines = [...rows.values()].map(r => [r.id, r.file, r.topics, r.place.join(' '), r.title.replace(/\t/g, ' ')].join('\t'));
fs.writeFileSync(out, 'id\tfile\ttopics\tpilot\ttitle\n' + lines.join('\n') + '\n');
const count = k => [...rows.values()].filter(r => r.place.some(p => p.startsWith(k))).length;
console.log('findings', rows.size, '| LOOPS homed', count('LOOPS-'), '| NUMERICS homed', count('NUMERICS-'),
  '| dropped', count('dropped:'), '| coverage', count('coverage:'));
const multi = [...rows.values()].filter(r => r.place.filter(p => !p.startsWith('coverage:')).length > 1);
console.log('homed twice', multi.length); multi.slice(0, 20).forEach(r => console.log('  ', r.id, r.place.join(' ')));
// Change (8) between the pilots: coverage sent to loops/numerics must be homed there.
const lost = [...rows.values()].filter(r => r.place.some(p => /coverage:\w+>(loops|numerics)$/.test(p)) &&
  !r.place.some(p => /^(LOOPS|NUMERICS)-|^dropped:/.test(p)));
console.log('sent to loops/numerics but not taken', lost.length); lost.forEach(r => console.log('  ', r.id, r.place.join(' '), '|', r.topics));
console.log('problems', problems.length); problems.forEach(p => console.log('  ', p));
