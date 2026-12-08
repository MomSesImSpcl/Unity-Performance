// Entry of dist/helper-index.cjs. Run with no arguments it is the find_helper MCP server (stdio, JSON-RPC);
// `find <query> [projectDir]` prints the same results in a shell; required as a module it serves the .cs hook.
const store = require('./store');
const { Bm25 } = require('./bm25');

const DEFAULT_LIMIT = 8;

const cache = new Map(); // project root -> { index, bm25 }, kept between queries of one server process

/** The up-to-date index and search structure of a project; rebuilds the BM25 index only after a change. */
async function prepare(root) {
  const state = cache.get(root) ?? {};
  const { index, changed } = await store.refreshIndex(root, state.index);
  if (changed) {
    try { store.saveIndex(root, index); } catch { /* File busy (the hook writing it): the next query saves again. */ }
  }
  if (changed || !state.bm25) cache.set(root, { index, bm25: new Bm25(store.allEntries(index)) });
  return cache.get(root);
}

/** Text answer for a query: one block per hit with name, signature, summary and file:line. */
async function findHelper(query, startDir, limit = DEFAULT_LIMIT, includePrivate = true) {
  const root = store.findUnityRoot(startDir);
  if (!root) return `No Unity project (Assets/ and ProjectSettings/) at, above or directly below ${startDir}: search with grep instead.`;
  const { index, bm25 } = await prepare(root);
  const hits = bm25.search(query, limit, includePrivate ? undefined : (e) => !e.private);
  if (!hits.length) return `No match for "${query}" in ${Object.keys(index.files).length} indexed files: try other words, then grep.`;
  return hits.map(({ entry: e }) => `${e.name} (${e.private ? 'private ' : ''}${e.kind})\n  ${e.signature}\n${e.summary ? `  ${e.summary}\n` : ''}  ${e.file}:${e.line}`).join('\n') +
    '\nConfirm a match with LSP hover where available, then read the file before using it.';
}

const TOOL = {
  name: 'find_helper',
  description: 'Search the Unity project\'s own C# code and its packages (Assets, Packages, Library/PackageCache) by what ' +
    'the code does. Use it first whenever you look for code: where something is handled, what an API offers, and an ' +
    'existing helper before writing a new one. Ranks types, methods, properties and fields (private ones marked) by their ' +
    'name, signature and <summary> (BM25 keyword search: use the words a doc comment would use, e.g. "squared distance vector").',
  inputSchema: {
    type: 'object',
    properties: {
      query: { type: 'string', description: 'What the code does, in words and likely identifier parts.' },
      limit: { type: 'integer', minimum: 1, maximum: 50, description: `Results to return (default ${DEFAULT_LIMIT}).` },
      include_private: { type: 'boolean', description: 'Include private and protected members (default true). Pass false when looking for a helper to call from elsewhere.' },
    },
    required: ['query'],
  },
};

/** Minimal MCP server over stdio: newline-delimited JSON-RPC 2.0 with the tools capability only. */
function serve() {
  const startDir = process.env.CLAUDE_PROJECT_DIR || process.cwd();
  const send = (msg) => process.stdout.write(`${JSON.stringify({ jsonrpc: '2.0', ...msg })}\n`);
  // Build the index in the background at startup so the first query rarely waits for a full parse.
  let pending = Promise.resolve();
  const warm = store.findUnityRoot(startDir);
  if (warm) pending = prepare(warm).catch(() => {});
  const handle = async (msg) => {
    switch (msg.method) {
      case 'initialize':
        return { protocolVersion: msg.params?.protocolVersion ?? '2025-06-18', capabilities: { tools: {} }, serverInfo: { name: 'unity-perf-helpers', version: '1.0.0' } };
      case 'ping':
        return {};
      case 'tools/list':
        return { tools: [TOOL] };
      case 'tools/call': {
        if (msg.params?.name !== TOOL.name) throw Object.assign(new Error(`Unknown tool ${msg.params?.name}`), { code: -32602 });
        const query = String(msg.params?.arguments?.query ?? '').trim();
        if (!query) return { content: [{ type: 'text', text: 'Give a query describing the helper.' }], isError: true };
        const limit = Math.min(50, Math.max(1, Number(msg.params.arguments.limit) || DEFAULT_LIMIT));
        const includePrivate = msg.params.arguments.include_private !== false;
        const run = pending.catch(() => {}).then(() => findHelper(query, startDir, limit, includePrivate)); // One refresh at a time.
        pending = run;
        return { content: [{ type: 'text', text: await run }] };
      }
      default:
        throw Object.assign(new Error(`Method not found: ${msg.method}`), { code: -32601 });
    }
  };
  let buffer = '';
  process.stdin.setEncoding('utf8');
  process.stdin.on('data', (chunk) => {
    buffer += chunk;
    for (let nl; (nl = buffer.indexOf('\n')) >= 0;) {
      const line = buffer.slice(0, nl).trim();
      buffer = buffer.slice(nl + 1);
      if (!line) continue;
      let msg;
      try { msg = JSON.parse(line); } catch { send({ id: null, error: { code: -32700, message: 'Parse error' } }); continue; }
      if (msg.id === undefined) continue; // Notifications (initialized, cancelled) need no answer.
      handle(msg).then(result => send({ id: msg.id, result }), (e) => send({ id: msg.id, error: { code: e.code ?? -32603, message: e.message } }));
    }
  });
}

if (require.main === module) {
  const [cmd, query, dir] = process.argv.slice(2);
  if (cmd === 'find' && query) findHelper(query, dir || process.cwd()).then(t => console.log(t), (e) => { console.error(e.message); process.exitCode = 1; });
  else if (!cmd) serve();
  else { console.error('Usage: node helper-index.cjs            (MCP server)\n       node helper-index.cjs find "<query>" [projectDir]'); process.exitCode = 2; }
}

module.exports = { ...store, findHelper, TOOL };
