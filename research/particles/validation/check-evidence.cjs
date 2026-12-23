const fs = require('fs');
const path = require('path');
const assert = require('assert/strict');
const root = path.join(__dirname, 'evidence');
const read = name => fs.readFileSync(path.join(root, name), 'utf8');
const json = name => JSON.parse(read(name));
const pipelines = ['Builtin', 'URP', 'HDRP'];
let ids;
for (const pipeline of pipelines) {
  const rows = json(pipeline + '-recipes.json');
  const current = rows.map(row => row.id).sort();
  assert.equal(rows.length, 25, pipeline + ' family count');
  assert.equal(new Set(current).size, 25, pipeline + ' unique families');
  if (ids) assert.deepEqual(current, ids, 'All pipelines cover the same families');
  ids = current;
  for (const row of rows) for (const key of ['systems', 'aliveLate', 'earlyChangedPixels', 'lateChangedPixels']) assert(Number.isInteger(row[key]) && row[key] >= 0, pipeline + '/' + row.id + '/' + key);
  for (const phase of ['early', 'late']) {
    const png = fs.readFileSync(path.join(root, pipeline + '-' + phase + '.png'));
    assert.equal(png.readUInt32BE(16), 2400); assert.equal(png.readUInt32BE(20), 1600);
  }
}
const lifecycle = read('lifecycle.txt');
assert(!/^FAIL/m.test(lifecycle), 'No failed lifecycle assertion');
assert(lifecycle.split('\n').filter(line => line.startsWith('PASS ')).length >= 17, 'Complete lifecycle gate');
assert(lifecycle.includes('PASS Trail tail persists after particle heads expire'));
assert(lifecycle.includes('PASS Offscreen cancellation clears hierarchy'));
const integration = read('integration.txt');
assert(!/^FAIL/m.test(integration), 'No failed integration assertion');
assert(integration.split('\n').filter(line => line.startsWith('PASS ')).length >= 8, 'Complete integration gate');
assert(integration.includes('PASS Canvas adapter has rendered cyan pixels='));
const mask = integration.match(/PASS Rendered Canvas mask pixels inside=(\d+) outside=0/); assert(mask && Number(mask[1]) > 0);
const gpu = integration.match(/OBSERVATION GPU alive=(\d+) culled=False/); assert(gpu && Number(gpu[1]) > 0);
assert(integration.includes('PASS Native URP2D sprite sorting renders green over red'));
const summary = [];
for (const build of ['development', 'release']) {
  const report = json('performance-' + build + '.json');
  assert.equal(report.rows.length, 36, 'Complete measurement windows');
  assert.equal(report.development, build === 'development');
  assert.equal(report.unity, '6000.7.1f1'); assert.equal(report.backend, 'Mono');
  assert.equal(report.width, 960); assert.equal(report.height, 640);
  assert.equal(new Set(report.rows.map(row => row.id + '/' + row.tier)).size, 36);
  assert.deepEqual(report.rows.filter(row => row.tier === 0 && row.id !== 'empty-scene').map(row => row.id).sort(), ids);
  for (const tier of [1, 2]) assert.equal(report.rows.filter(row => row.tier === tier).length, 5);
  for (const row of report.rows) {
    for (const key of ['meanFrameMs', 'medianFrameMs', 'p95FrameMs', 'maxFrameMs', 'meanGpuMs', 'meanGcBytes']) assert(Number.isFinite(row[key]), row.id + '/' + key);
    assert(row.meanFrameMs > 0 && row.medianFrameMs > 0 && row.p95FrameMs >= row.medianFrameMs && row.maxFrameMs >= row.p95FrameMs, row.id + ' frame statistics');
    assert(row.meanGpuMs >= -1 && row.meanGcBytes >= -1);
    assert(Number.isInteger(row.over60HzBudgetFrames) && row.over60HzBudgetFrames >= 0 && row.over60HzBudgetFrames <= 360);
    assert.equal(row.over60HzBudgetFrames > 0, row.maxFrameMs > 1000 / 60);
  }
  summary.push({ build, windows: 36, worstP95Ms: Math.max(...report.rows.map(row => row.p95FrameMs)), framesOver60Hz: report.rows.reduce((sum, row) => sum + row.over60HzBudgetFrames, 0), peakSystemMemoryBytes: report.peakSystemMemoryBytes, maxMeanGcBytes: Math.max(...report.rows.map(row => row.meanGcBytes)), gpuAvailableWindows: report.rows.filter(row => row.meanGpuMs >= 0).length });
}
console.log(JSON.stringify({ families: 25, pipelines: 3, lifecycleAssertions: lifecycle.split('\n').filter(line => line.startsWith('PASS ')).length, integrationAssertions: integration.split('\n').filter(line => line.startsWith('PASS ')).length, summary }, null, 2));
