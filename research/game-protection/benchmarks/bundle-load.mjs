// Times the loading of one AssetBundle in several ways: each run is a process of its own, the order is mixed in each round.
// node bundle-load.mjs <folder with bundle files> <csv> <name>=<player.exe> ...
// Other cases than the five of the first test: set CASES, for example CASES=file,filestream,burst,plaincode,library,file1,burst1,aes1 (1: loads one asset).
// Stops after 5 rounds if the last 5 lie within 5 % of their median, else after 15.
import fs from 'node:fs';
import { execFileSync } from 'node:child_process';

const CASES = (process.env.CASES ?? 'file,crc,sha256,memory,aes').split(',');
const [bundle, csv, ...players] = process.argv.slice(2);
const median = a => [...a].sort((x, y) => x - y)[a.length >> 1];
for (const p of players) {
  const at = p.indexOf('=');
  const [name, exe] = [p.slice(0, at), p.slice(at + 1)];
  const runs = Object.fromEntries(CASES.map(c => [c, []]));
  const once = c => {
    fs.rmSync(csv, { force: true });
    execFileSync(exe, ['-batchmode', '-nographics', '-case', c, bundle, csv], { stdio: 'ignore', timeout: 60000 });
    const [, open, total, count, before, peak, , garbage] = fs.readFileSync(csv, 'utf8').trim().split(',');
    return { open: +open, total: +total, count: +count, peak: +peak - +before, garbage: +garbage };
  };
  CASES.forEach(once); // fills the file cache
  let rounds = 0;
  const steady = () => CASES.every(c => { const t = runs[c].slice(-5).map(r => r.total); return (Math.max(...t) - Math.min(...t)) / median(t) <= 0.05; });
  do {
    for (const c of [...CASES].sort(() => Math.random() - 0.5)) runs[c].push(once(c));
    rounds++;
  } while (rounds < 5 || (rounds < 15 && !steady()));
  console.log(`${name}, ${rounds} rounds, ${runs[CASES[0]][0].count} assets\n| Case | Bundle open, ms | All assets loaded, ms (min to max) | Peak of committed memory, MiB more | Garbage, KiB |\n| :--- | ---: | ---: | ---: | ---: |`);
  for (const c of CASES) {
    const t = runs[c].map(r => r.total);
    console.log(`| ${c} | ${median(runs[c].map(r => r.open)).toFixed(1)} | ${median(t).toFixed(1)} (${Math.min(...t).toFixed(1)} to ${Math.max(...t).toFixed(1)}) | ${median(runs[c].map(r => r.peak))} | ${(median(runs[c].map(r => r.garbage)) / 1024).toFixed(0)} |`);
  }
}
