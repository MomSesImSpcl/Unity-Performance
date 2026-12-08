// Ledger helper for research/sources.md.
// node research/ledger.cjs status <ID> <todo|partial|done|skipped|failed> "<note>"
// node research/ledger.cjs add "<title>" "<url>" "<why>" "<found by ID>"   (adds a Z row unless the URL is already listed)
const fs = require('fs');
const path = require('path');
const file = path.join(__dirname, 'sources.md');
const lines = fs.readFileSync(file, 'utf8').split('\n');
const [cmd, ...a] = process.argv.slice(2);
const cell = (s) => String(s || '').replace(/\|/g, '/').replace(/\r?\n/g, ' ');

if (cmd === 'status') {
  const [id, status, note] = a;
  const i = lines.findIndex((l) => l.startsWith(`| ${id} |`));
  if (i < 0) throw new Error(`no row ${id}`);
  const c = lines[i].split('|');
  // c: ['', ID, Title, URL, Status, Notes, '']
  c[4] = ` ${status} `;
  c[5] = ` ${cell(note)} `;
  lines[i] = c.join('|');
} else if (cmd === 'add') {
  const [title, url, why, by] = a;
  if (lines.some((l) => l.includes(`| ${url} |`))) { console.log('already listed'); process.exit(0); }
  const z = lines.filter((l) => /^\| Z\d+ \|/.test(l)).length;
  const id = 'Z' + String(z + 1).padStart(3, '0');
  lines.push(`| ${id} | ${cell(title)} | ${url} | todo | ${cell(why)} (found by ${by}) |`);
  console.log(id);
} else {
  throw new Error('usage: status <ID> <status> <note> | add <title> <url> <why> <by>');
}
fs.writeFileSync(file, lines.join('\n').replace(/\n*$/, '\n'));
