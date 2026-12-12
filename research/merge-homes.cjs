// Usage: node research/merge-homes.cjs research <outDir> (needs <outDir>/index.tsv from merge-index.cjs)
// Reads scratch/index.tsv and research/merged/homes-{1,2,3}.md; checks every unhomed ID is homed exactly once;
// writes research/merged/homes.md and per-topic inputs scratch/topics/<topic>.homed.tsv and <topic>.tagged.tsv.
const fs = require('fs'), path = require('path');
const [rdir, sdir] = process.argv.slice(2);
const TAGS = 'csharp-general allocation-gc memory-layout cpu-architecture loops simd dod algorithms-collections numerics compiler strings-serialization concurrency interop-unsafe burst-jobs unity-compat measurement'.split(' ');
const rows = fs.readFileSync(path.join(sdir, 'index.tsv'), 'utf8').trim().split('\n').slice(1).map(l => {
  const [id, file, topics, pilot, title] = l.split('\t');
  const tags = topics.split(/[,;]/).map(s => s.trim().replace(/`/g, '')).filter(Boolean);
  const m = pilot.match(/(LOOPS|NUMERICS)-\d+|dropped:(\w+)/);
  const pilotHome = m ? (m[1] ? m[1].toLowerCase() : m[2]) : null;
  return { id, file, tags, pilot, pilotHome, title };
});
const byId = new Map(rows.map(r => [r.id, r]));
const errs = [], notes = [], seen = new Map();
for (const n of [1, 2, 3]) {
  const p = path.join(rdir, 'merged', `homes-${n}.md`);
  if (!fs.existsSync(p)) { errs.push(`missing ${p}`); continue; }
  const lines = fs.readFileSync(p, 'utf8').split(/\r?\n/);
  if (!/^Status: done/.test(lines[1] || '')) errs.push(`homes-${n}.md not done: ${lines[1]}`);
  for (const l of lines) {
    const m = l.match(/^([A-Z]\d+-F\d+)\s*\|\s*([a-z-]+)\s*\|\s*(.*)$/); if (!m) continue;
    const [, id, home, reason] = m;
    if (seen.has(id)) errs.push(`${id} homed twice`);
    if (!TAGS.includes(home)) errs.push(`${id} bad home ${home}`);
    const r = byId.get(id);
    if (!r) errs.push(`${id} unknown`); else if (r.pilotHome) errs.push(`${id} already homed by pilot`);
    seen.set(id, home);
    if (reason.trim()) notes.push(`- ${id} → ${home}: ${reason.trim()}`);
  }
}
for (const r of rows) {
  if (r.pilotHome) r.home = r.pilotHome;
  else if (seen.has(r.id)) r.home = seen.get(r.id);
  else errs.push(`${r.id} has no home`);
}
console.log('errors', errs.length); errs.slice(0, 40).forEach(e => console.log('  ' + e));
const per = Object.fromEntries(TAGS.map(t => [t, rows.filter(r => r.home === t && !r.pilotHome)]));
TAGS.forEach(t => console.log(t.padEnd(22), String(per[t].length).padStart(4),
  'tagged elsewhere', rows.filter(r => r.home && r.home !== t && r.tags.includes(t)).length));
if (errs.length) process.exit(1);
const out = ['# Homes: one home topic per finding (merge phase input)', '',
  `Status: done (${seen.size} findings homed here; ${rows.filter(r => r.pilotHome).length} homed earlier by the pilots merged/loops.md and merged/numerics.md; ${rows.length} in all)`,
  'Input set: research/findings at commit 76e4fcb ("research: frozen merge input set"). Homes chosen by three agents (2026-12-12) from each finding\'s title, Topics and Claim, then checked by script: every finding has exactly one home. A topic\'s merge places every ID homed in it (candidate Evidence or Dropped); other tagged IDs are cited "(homed in <topic>)" and listed under Coverage. loops and numerics IDs below go to addendum merges of the pilots.', ''];
for (const t of TAGS) if (per[t].length) out.push(`## ${t} (${per[t].length})`, '', per[t].map(r => r.id).join(', '), '');
out.push('## Notes (homes outside the finding\'s tags, pilot overrides, addenda)', '', ...notes, '');
fs.writeFileSync(path.join(rdir, 'merged', 'homes.md'), out.join('\n'));
const tdir = path.join(sdir, 'topics'); fs.mkdirSync(tdir, { recursive: true });
for (const t of TAGS) {
  fs.writeFileSync(path.join(tdir, `${t}.homed.tsv`), per[t].map(r => [r.id, r.file, r.title].join('\t')).join('\n') + '\n');
  fs.writeFileSync(path.join(tdir, `${t}.tagged.tsv`), rows.filter(r => r.home !== t && r.tags.includes(t))
    .map(r => [r.id, r.home, r.title].join('\t')).join('\n') + '\n');
}
console.log('wrote homes.md and topics/*.tsv');
