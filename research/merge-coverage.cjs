// Usage: node research/merge-coverage.cjs research <outDir> <topic> [<file>]
// After a merge agent finishes: checks research/merged/<file or topic>.md places every ID of
// <outDir>/topics/<topic>.homed.tsv exactly once (Evidence without "(homed in", Dropped or Re-home),
// lists Re-home requests, then appends a "## Coverage" section from <topic>.tagged.tsv (grouped by home).
const fs = require('fs'), path = require('path');
const [rdir, odir, topic, file = topic] = process.argv.slice(2);
const read = n => fs.readFileSync(path.join(odir, 'topics', `${topic}.${n}.tsv`), 'utf8').trim().split('\n').filter(Boolean).map(l => l.split('\t'));
const homed = new Set(read('homed').map(r => r[0])), tagged = read('tagged');
const mp = path.join(rdir, 'merged', `${file}.md`);
const md = fs.readFileSync(mp, 'utf8');
if (/^## Coverage/m.test(md)) { console.log('Coverage already present; nothing appended'); process.exit(0); }
const ID = /\b[A-Z]\d{2,3}-F\d{2}\b/g, count = new Map(), rehome = [];
// Cited, not homed: "(homed in X)" follows the ID, also after a run like "A01-F01 and B02-F02 (homed in X)".
const CITED = /^(?:\s*(?:,|and)?\s*[A-Z]\d{2,3}-F\d{2})*\s*\(homed in/;
/**
 * Finding IDs a line homes in this file.
 * @param {string} l One Evidence line or evidence-table row of the merged file.
 * @returns {string[]} Every ID on the line that is not marked "(homed in X)"; no side effects.
 */
const homes = l =>[...l.matchAll(ID)].filter(m => !CITED.test(l.slice(m.index + m[0].length))).map(m => m[0]);
let sec = '';
for (const l of md.split(/\r?\n/)) {
  const s = l.match(/^## (.+)/); if (s) { sec = s[1].trim(); continue; }
  let ids = [];
  if (sec === 'Candidates' && /^- Evidence:/.test(l)) ids = homes(l);
  else if (sec.startsWith('Candidates') && /^\s*\|/.test(l)) ids = homes(l); // evidence tables
  else if (sec === 'Dropped') { const m = l.match(/^- ([A-Z]\d+-F\d+)/); if (m) ids = [m[1]]; }
  else if (sec === 'Re-home') { const m = l.match(/^- ([A-Z]\d+-F\d+)\s*\|\s*([a-z-]+)/); if (m) { ids = [m[1]]; rehome.push(`${m[1]} -> ${m[2]}`); } }
  ids.forEach(id => count.set(id, (count.get(id) || 0) + 1));
}
const missing = [...homed].filter(id => !count.has(id)), twice = [...count].filter(([id, n]) => homed.has(id) && n > 1).map(([id]) => id);
const foreign = [...count.keys()].filter(id => !homed.has(id));
console.log(`${topic}: ${homed.size} homed, missing ${missing.length}, twice ${twice.length}, homed here but not in list ${foreign.length}, re-home ${rehome.length}`);
[['missing', missing], ['twice', twice], ['foreign', foreign], ['re-home', rehome]].forEach(([k, v]) => v.length && console.log(`  ${k}: ${v.join(', ')}`));
if (missing.length || twice.length || foreign.length) { console.log('ID check failed; Coverage not appended'); process.exit(1); }
const by = {};
for (const [id, home] of tagged) (by[home] = by[home] || []).push(id);
const lines = ['', '## Coverage', '', `Findings tagged ${topic} but homed in another topic (research/merged/homes.md; appended by merge-coverage.cjs):`, ''];
for (const h of Object.keys(by).sort()) lines.push(`- ${h}: ${by[h].join(', ')}`);
fs.writeFileSync(mp, md.replace(/\s*$/, '\n') + lines.join('\n') + '\n');
console.log(`appended Coverage: ${tagged.length} IDs under ${Object.keys(by).length} homes`);
