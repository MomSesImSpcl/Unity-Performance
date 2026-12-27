// Tests the shipped bundle (dist/helper-index.cjs) against the C# fixture project in test/fixtures/Project.
const test = require('node:test');
const assert = require('node:assert/strict');
const fs = require('fs');
const os = require('os');
const path = require('path');
const { spawn } = require('child_process');

/** The built bundle under test. */
const BUNDLE = path.resolve(__dirname, '..', '..', '..', 'dist', 'helper-index.cjs');
/** The fixture Unity project; tests that write to it use {@link copyProject}. */
const FIXTURE = path.join(__dirname, 'fixtures', 'Project');
/** The bundle's exports. */
const h = require(BUNDLE);

/**
 * A writable copy of the fixture project, removed after the test.
 * Creates a folder in the OS temp folder and registers its removal with `t.after`.
 * @param {import('node:test').TestContext} t The running test.
 * @returns {string} The copy's folder.
 */
function copyProject(t) {
  const dir = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-handbook-index-'));
  fs.cpSync(FIXTURE, dir, { recursive: true });
  t.after(() => fs.rmSync(dir, { recursive: true, force: true }));
  return dir;
}

/**
 * The full names of every entry of an index.
 * @param {object} index The index.
 * @returns {string[]} The names.
 */
const names = (index) => h.allEntries(index).map(e => e.name);

// Proves the index covers Assets, Packages and Library/PackageCache but not ~ folders, and marks only hidden members private.
test('indexes members of Assets, Packages and Library/PackageCache only, marking the ones hidden outside their type', async () => {
  const { index } = await h.refreshIndex(FIXTURE, { version: 3, files: {} });
  const all = h.allEntries(index);
  /**
   * Finds an entry by its member name or full name.
   * @param {string} n The member name or full name.
   * @returns {object|undefined} The entry, or undefined when none matches.
   */
  const find = (n) => all.find(e => e.name.endsWith(`.${n}`) || e.name === n);
  for (const n of ['Game.Utilities.VectorExtensions.SqrDistanceTo', 'Game.Utilities.VectorExtensions.Epsilon', 'Game.Utilities.VectorExtensions.Tolerance',
    'Game.Items.Inventory.Count', 'Game.Items.Inventory.TryAdd', 'Game.Items.Inventory.ItemAdded', 'Game.Items.IStackable.MaxStack',
    'Example.Utils.MathUtils.Remap', 'Unity.Sample.ListPoolHelper.RemoveAtSwapBack']) {
    const e = all.find(x => x.name === n);
    assert.ok(e, `missing ${n}`);
    assert.equal(e.private, undefined, `${n} marked private`);
  }
  // Private, default-private, protected, and a public member of a private type.
  for (const n of ['Hidden', 'AlsoHidden', 'OnlySubclasses', 'NotVisible']) assert.equal(find(n)?.private, true, `${n} not indexed as private`);
  assert.equal(find('ShouldNotBeIndexed'), undefined, 'indexed a ~ folder');
});

// Proves search returns private members by default and leaves them out when includePrivate is false.
test('search can leave private members out', async () => {
  const { index } = await h.refreshIndex(FIXTURE, { version: 3, files: {} });
  /**
   * Searches for "hidden".
   * @param {boolean} inc True to include private members, false otherwise.
   * @returns {string[]} The full names of the hits.
   */
  const hits = (inc) => h.search(index, 'hidden', 50, inc).map(r => r.entry.name);
  assert.ok(hits(true).some(n => n.endsWith('.Hidden')));
  assert.ok(!hits(false).some(n => n.endsWith('.Hidden')));
});

// Proves an entry records its signature without attributes or body, its cleaned summary, file key and line.
test('records signature without attributes or body, cleaned summary and line', async () => {
  const { index } = await h.refreshIndex(FIXTURE, { version: 3, files: {} });
  const byName = Object.fromEntries(h.allEntries(index).map(e => [e.name, e]));
  const sqr = byName['Game.Utilities.VectorExtensions.SqrDistanceTo'];
  assert.equal(sqr.signature, 'public static float SqrDistanceTo(this Vector3 a, in Vector3 b)');
  assert.equal(sqr.summary, 'Squared distance between two points; cheaper than Vector3.Distance.');
  assert.equal(sqr.details, 'a First point.');
  assert.equal(byName['Game.Utilities.VectorExtensions.Flatten'].details,
    'Use it to project a direction onto the ground plane. v The vector to flatten. The vector with y = 0.');
  assert.equal(byName['Game.Utilities.VectorExtensions.Tolerance'].details, undefined);
  assert.equal(sqr.file, 'Assets/Scripts/VectorExtensions.cs');
  assert.equal(sqr.line, 11);
  assert.equal(byName['Game.Utilities.VectorExtensions.Tolerance'].signature, 'internal const float Tolerance');
  assert.equal(byName['Game.Items.Inventory.TryAdd'].signature, 'public bool TryAdd<T>(T item) where T : struct');
});

// Proves BM25 ranks the intended helper first for plain-language queries.
test('BM25 ranks the matching helper first', async () => {
  const { index } = await h.refreshIndex(FIXTURE, { version: 3, files: {} });
  /**
   * Returns the best hit for a query.
   * @param {string} q The query.
   * @returns {string|undefined} The full name of the best hit, or undefined when nothing matches.
   */
  const top = (q) => h.search(index, q, 1)[0]?.entry.name;
  assert.equal(top('squared distance between points'), 'Game.Utilities.VectorExtensions.SqrDistanceTo');
  assert.equal(top('remap value range'), 'Example.Utils.MathUtils.Remap');
  assert.equal(top('remove from list by swapping last element'), 'Unity.Sample.ListPoolHelper.RemoveAtSwapBack');
  assert.equal(top('set y to zero'), 'Game.Utilities.VectorExtensions.Flatten');
  assert.equal(top('project direction onto ground plane'), 'Game.Utilities.VectorExtensions.Flatten'); // <remarks> only.
});

// Proves a refresh reparses only changed files, drops deleted ones, and that saveIndex writes the index file.
test('refresh reparses only changed files and drops deleted ones', async (t) => {
  const root = copyProject(t);
  const first = await h.refreshIndex(root);
  assert.equal(first.changed, 4);
  h.saveIndex(root, first.index);
  assert.ok(fs.existsSync(path.join(root, 'Library', 'UnityPerfIndex', 'index.json')));
  assert.equal((await h.refreshIndex(root)).changed, 0);
  const file = path.join(root, 'Assets', 'Scripts', 'Inventory.cs');
  fs.appendFileSync(file, '\npublic static class Late { /// <summary>Added later.</summary>\n public static void Added() { } }\n');
  fs.rmSync(path.join(root, 'Packages', 'com.example.utils'), { recursive: true });
  const second = await h.refreshIndex(root);
  assert.equal(second.changed, 2);
  assert.ok(names(second.index).includes('Game.Items.Late.Added'));
  assert.ok(!names(second.index).includes('Example.Utils.MathUtils.Remap'));
});

// Proves a package that manifest.json loads from outside Packages/ is indexed once, and that an archive, a missing folder and a byte order mark do no harm.
test('indexes a local package that the manifest loads through file:', async (t) => {
  const root = copyProject(t);
  fs.mkdirSync(path.join(root, 'External', 'Kit', 'Runtime'), { recursive: true });
  fs.writeFileSync(path.join(root, 'External', 'Kit', 'Runtime', 'Kit.cs'), 'public static class Kit { public static void Assemble() { } }\n');
  fs.writeFileSync(path.join(root, 'External', 'NotAPackage.cs'), 'public static class Stray { }\n');
  fs.writeFileSync(path.join(root, 'Packages', 'manifest.json'), '\uFEFF' + JSON.stringify({ dependencies: {
    'com.kit': 'file:../External/Kit', 'com.example.utils': 'file:com.example.utils', 'com.gone': 'file:../Gone', 'com.zip': 'file:../kit.tgz', 'com.unity.x': '1.0.0' } }));
  const { index, changed } = await h.refreshIndex(root);
  assert.equal(changed, 5);
  assert.ok(index.files['External/Kit/Runtime/Kit.cs']);
  h.saveIndex(root, index);
  assert.deepEqual(await h.checkEdit(path.join(root, 'External', 'Kit', 'Runtime', 'Kit.cs')), []);
});

// Proves checkEdit flags only a near-copy helper, updates the index, and stays silent without an index, on repeats or outside a project.
test('an edit adding a near-copy of an existing helper is flagged; unrelated helpers are not', async (t) => {
  const root = copyProject(t);
  const file = path.join(root, 'Assets', 'Scripts', 'MoreMath.cs');
  fs.writeFileSync(file, 'public static class MoreMath { }\n');
  assert.deepEqual(await h.checkEdit(file), [], 'no index yet: nothing to compare');
  h.saveIndex(root, (await h.refreshIndex(root)).index);
  fs.writeFileSync(file, `public static class MoreMath
{
    /// <summary>Squared distance between two points, cheaper than Vector3.Distance.</summary>
    public static float SqrDistanceBetween(this Vector3 a, in Vector3 b) => (a - b).sqrMagnitude;

    /// <summary>Converts degrees per second to a quaternion step for one physics tick.</summary>
    public static Quaternion SpinStep(float degreesPerSecond, float tickSeconds) => Quaternion.identity;
}
`);
  const found = await h.checkEdit(file);
  assert.deepEqual(found.map(f => [f.added.name, f.existing.name]), [['MoreMath.SqrDistanceBetween', 'Game.Utilities.VectorExtensions.SqrDistanceTo']]);
  assert.ok(names(h.loadIndex(root)).includes('MoreMath.SpinStep'), 'the edit updates the index');
  assert.deepEqual(await h.checkEdit(file), [], 'unchanged methods are not reported again');
  assert.deepEqual(await h.checkEdit(path.join(os.tmpdir(), 'NotInAProject.cs')), []);
});

// Proves the MCP server answers over stdio, rejects unknown methods and exits on stdin close, and findHelper suggests grep outside a project.
test('find_helper answers over MCP stdio and falls back when no project is found', async (t) => {
  const root = copyProject(t);
  const child = spawn(process.execPath, [BUNDLE], { cwd: root, env: { ...process.env, CLAUDE_PROJECT_DIR: '' } });
  let out = '';
  const replies = new Map();
  child.stdout.on('data', (d) => {
    out += d;
    for (let nl; (nl = out.indexOf('\n')) >= 0; out = out.slice(nl + 1)) { const m = JSON.parse(out.slice(0, nl)); replies.set(m.id, m); }
  });
  /**
   * Sends one JSON-RPC request to the server's stdin and waits for its response.
   * @param {number} id The request id.
   * @param {string} method The method.
   * @param {object} [params] The parameters.
   * @returns {Promise<object>} The response with that id, polled every 10 ms.
   */
  const call = (id, method, params) => {
    child.stdin.write(`${JSON.stringify({ jsonrpc: '2.0', id, method, params })}\n`);
    return new Promise((resolve) => { const poll = () => replies.has(id) ? resolve(replies.get(id)) : setTimeout(poll, 10); poll(); });
  };
  const init = await call(1, 'initialize', { protocolVersion: '2025-06-18', capabilities: {}, clientInfo: { name: 'test', version: '1' } });
  assert.deepEqual(init.result.capabilities, { tools: {} });
  child.stdin.write(`${JSON.stringify({ jsonrpc: '2.0', method: 'notifications/initialized' })}\n`);
  assert.equal((await call(2, 'tools/list')).result.tools[0].name, 'find_helper');
  const text = (await call(3, 'tools/call', { name: 'find_helper', arguments: { query: 'remap a value to another range' } })).result.content[0].text;
  assert.match(text, /^Example\.Utils\.MathUtils\.Remap \(method\)/);
  assert.match(text, /Packages\/com\.example\.utils\/Runtime\/MathUtils\.cs:7/);
  assert.equal((await call(4, 'nope')).error.code, -32601);
  const exited = new Promise((resolve) => child.once('exit', resolve));
  child.stdin.end(); // The server exits when its client closes stdin.
  await exited;
  const empty = fs.mkdtempSync(path.join(os.tmpdir(), 'unity-handbook-empty-'));
  t.after(() => fs.rmSync(empty, { recursive: true, force: true }));
  assert.match(await h.findHelper('anything', empty), /search with grep instead/);
});
