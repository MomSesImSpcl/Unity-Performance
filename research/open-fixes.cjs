// Usage: node research/open-fixes.cjs [<ref>]   (default origin/main; run from the repo root after `git fetch`)
// Writes research/open-fixes.md: every research/fixes.md entry without a Closed line, sorted by what a line
// comparison against <ref> can tell. For an entry with a quoted line it finds the full line holding the quote at
// the quote's base commit (the Fix line's "from origin/main at <sha>", else 3a16532) and checks whether that exact
// line still exists in any knowledge/ or rules/ file at <ref>. Merged PR bodies (before their "Excluded" section)
// that name the file and the entry's line number are listed; a PR naming an entry does not prove it applied it.
const fs = require('fs'), path = require('path'), cp = require('child_process');
const ref = process.argv[2] || 'origin/main';
const run = (cmd, args) => { try { return cp.execFileSync(cmd, args, { encoding: 'utf8', maxBuffer: 1 << 28, stdio: ['ignore', 'pipe', 'ignore'] }); } catch { return null; } };
const cache = {};
const show = (sha, f) => { const k = sha + ':' + f; if (!(k in cache)) cache[k] = run('git', ['show', k]); return cache[k]; };
const refSha = run('git', ['rev-parse', '--short', ref]).trim();
const fixSha = run('git', ['log', '-1', '--format=%h', '--', 'research/fixes.md']).trim();
const files = run('git', ['ls-tree', '-r', '--name-only', ref, 'knowledge', 'rules']).split('\n').filter((f) => f.endsWith('.md'));
const refLines = new Set();
for (const f of files) for (const l of show(ref, f).split('\n')) refLines.add(l.trim());
const prs = JSON.parse(run('gh', ['pr', 'list', '--state', 'merged', '--limit', '500', '--json', 'number,body']) || '[]')
  .map((p) => ({ n: p.number, b: (p.body || '').split(/\n#+ Excluded/i)[0] }));

const norm = (s) => s.replace(/\s+/g, ' ').trim();
const E = [];
let sec = null, e = null;
for (const l of fs.readFileSync(path.join('research', 'fixes.md'), 'utf8').split('\n')) {
  const h = l.match(/^## (.+)$/);
  if (h) { sec = h[1].trim(); e = null; continue; }
  const m = l.match(/^- (.*?) — \*\*(.+?)\*\*\s*$/);
  if (m && sec) { e = { sec, head: m[1], kind: m[2], sub: [] }; E.push(e); continue; }
  if (e && /^ {2}- /.test(l)) e.sub.push(l.slice(4));
}

const groups = { closed: [], unchanged: [], changed: [], noline: [], notfound: [] };
for (const x of E) {
  const has = (k) => x.sub.filter((s) => s.startsWith(k));
  if (has('Closed').length && !has('Closed except').length) { groups.closed.push(x); continue; }
  const isFile = /^(knowledge|rules)\//.test(x.sec);
  const lm = x.head.match(/^(L\S*)\s*"(.*)"$/);
  const vr = has('Verify result');
  const audit = has('Findings: none').length > 0;
  x.flags = [];
  if (audit && !vr.some((v) => /class [ABD]\b|probed/.test(v.slice(0, 160)))) x.flags.push('unverified');
  if (vr.some((v) => /class [^)]*E\b/.test(v.slice(0, 60))) && !has('Decision').length) x.flags.push('needs Mark (class E, no Decision line)');
  if (has('Held').some((s) => !/Resolved/.test(s))) x.flags.push('held by Mark');
  if (vr.some((v) => /probe to build/.test(v)) && !vr.some((v) => /probed/.test(v))) x.flags.push('waits on a probe');
  if (has('Decision').length) x.flags.push('has Decision line');
  if (isFile) {
    const t = show(ref, x.sec);
    x.size = t == null ? null : Buffer.byteLength(t);
    if (t == null) x.flags.push('file not at ' + refSha);
    else {
      // Budgets as in scripts/validate-skills.cjs at origin/main: core rules 3,750 B (PR #84), workflows/ exempt.
      const cap = x.sec === 'rules/unity-csharp-core.md' ? 3750 : /^knowledge\/workflows\//.test(x.sec) ? Infinity : 3584;
      if (x.size >= cap - 84) x.flags.push(`file ${x.size} of ${cap} B`);
    }
    const short = x.sec.replace(/^knowledge\//, ''), base = path.basename(short);
    const n = lm && (lm[1].match(/^L(\d+)/) || [])[1];
    x.prs = prs.filter((p) => (p.b.includes(short) || p.b.includes('`' + base + '`')) && (!n || new RegExp('\\bL' + n + '\\b').test(p.b))).map((p) => p.n).sort((a, b) => a - b);
  } else x.prs = [];
  if (!lm || !isFile) { groups.noline.push(x); continue; }
  const fix = x.sub.find((s) => s.startsWith('Fix:')) || '';
  const bm = fix.match(/from origin\/main at ([0-9a-f]{7,})/);
  const parts = lm[2].split(/\s*(?:\.\.\.|…)\s*/).map(norm).filter((p) => p.length >= 6);
  const txt = show(bm ? bm[1] : '3a16532', x.sec);
  const hit = txt && txt.split('\n').find((l) => parts.length && parts.every((p) => norm(l).includes(p)));
  if (!hit) groups.notfound.push(x);
  else (refLines.has(hit.trim()) ? groups.unchanged : groups.changed).push(x);
}

const item = (x) => `- \`${x.sec}\` ${x.head.length > 90 ? x.head.slice(0, 87) + '..."' : x.head} — ${x.kind}`
  + (x.flags.length ? `; ${x.flags.join('; ')}` : '') + (x.prs.length ? `; PRs naming it: ${x.prs.map((n) => '#' + n).join(', ')}` : '');
const order = ['unverified', 'needs Mark', 'held by Mark', 'waits on a probe', 'file '];
const blocker = (x) => order.find((o) => x.flags.some((f) => f.startsWith(o))) || 'no recorded blocker';
const out = [];
out.push('# Open fixes.md entries (generated)', '');
out.push(`Generated by \`node research/open-fixes.cjs\` against ${ref} ${refSha} and \`research/fixes.md\` at ${fixSha}. Do not edit by hand; rerun after a knowledge PR merges or after fixes.md changes.`, '');
out.push('Method: an entry with a `Closed` line counts as applied. For every other entry with a quoted line, the script finds the full line holding the quote at the quote\'s base commit and checks whether that exact line still exists in any `knowledge/` or `rules/` file at the ref (a line moved unchanged by a split still counts as unchanged). "PRs naming it" lists merged PRs whose body, before its Excluded section, names the file and the entry\'s line number; that is a pointer, not proof that the PR applied the entry. Flags come from the entry\'s own lines (Findings, Verify result, Held, Decision) and the file size at the ref (budgets as in `scripts/validate-skills.cjs`: 3,584 B, core rules 3,750 B, `workflows/` none).', '');
out.push('| Group | Entries |', '| --- | --- |');
out.push(`| Closed (applied, marked) | ${groups.closed.length} |`);
out.push(`| A. Quoted line unchanged at the ref: not applied | ${groups.unchanged.length} |`);
out.push(`| B. Quoted line changed since its quote, no Closed line: a later PR changed the line (this entry applied, partly applied, or the line changed for another entry); check, then mark Closed or keep open | ${groups.changed.length} |`);
out.push(`| C. No quoted line (gap entries, Conflicts, Gaps section): not checkable by line | ${groups.noline.length} |`);
out.push(`| D. Quote not found at its base commit: check by hand | ${groups.notfound.length} |`);
out.push(`| All entries | ${E.length} |`, '');
out.push(`## A. Quoted line unchanged at ${refSha} (${groups.unchanged.length})`, '');
for (const b of [...order, 'no recorded blocker']) {
  const xs = groups.unchanged.filter((x) => blocker(x) === b);
  if (!xs.length) continue;
  out.push(`### ${b === 'file ' ? 'target file within 84 B of its budget' : b} (${xs.length})`, '', ...xs.map(item), '');
}
for (const [k, title] of [['changed', `B. Quoted line changed since its quote (${groups.changed.length})`], ['noline', `C. No quoted line (${groups.noline.length})`], ['notfound', `D. Quote not found at its base commit (${groups.notfound.length})`]]) {
  out.push(`## ${title}`, '', ...groups[k].map(item), '');
}
fs.writeFileSync(path.join('research', 'open-fixes.md'), out.join('\n').replace(/\n+$/, '\n'));
console.log(Object.fromEntries(Object.entries(groups).map(([k, v]) => [k, v.length])));
