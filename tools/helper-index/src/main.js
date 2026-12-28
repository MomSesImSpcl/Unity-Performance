// Entry of dist/helper-index.cjs. Run with no arguments it is the find_helper MCP server (stdio, JSON-RPC);
// `find <query> [projectDir]` prints the same results in a shell; required as a module it serves the .cs hook.
const store = require('./store');
const { Bm25 } = require('./bm25');

/** The number of results find_helper returns when the call gives no limit. */
const DEFAULT_LIMIT = 8;

/** @type {Map<string, {index: object, bm25: Bm25}>} The index and search structure of each project root, kept between queries of one server process. */
const cache = new Map();

/**
 * The up-to-date index and search structure of a project; rebuilds the BM25 index only after a change.
 * Saves a changed index to `Library/UnityPerfIndex/index.json` (a failed save is ignored) and stores
 * the result in {@link cache}.
 * @param {string} root The Unity project root.
 * @returns {Promise<{index: object, bm25: Bm25}>} The project's index and its {@link Bm25} search structure.
 */
async function prepare(root) {
  const state = cache.get(root) ?? {};
  const { index, changed } = await store.refreshIndex(root, state.index);
  if (changed) {
    try { store.saveIndex(root, index); } catch { /* File busy (the hook writing it): the file stays stale until the next change or server start rebuilds it. */ }
  }
  if (changed || !state.bm25) cache.set(root, { index, bm25: new Bm25(store.allEntries(index)) });
  return cache.get(root);
}

/**
 * Text answer for a query: one block per hit with name, signature, summary and file:line.
 * Refreshes and saves the project's index through {@link prepare}.
 * @param {string} query The free-text query.
 * @param {string} startDir The folder to look for the Unity project from, as `findUnityRoot` does.
 * @param {number} [limit] The most hits to return; {@link DEFAULT_LIMIT} by default.
 * @param {boolean} [includePrivate] True to include members not visible outside their type, false otherwise; true by
 * default.
 * @returns {Promise<string>} The hits, or a message saying that no project or no match was found.
 */
async function findHelper(query, startDir, limit = DEFAULT_LIMIT, includePrivate = true) {
  const root = store.findUnityRoot(startDir);
  if (!root) return `No Unity project (Assets/ and ProjectSettings/) at, above or directly below ${startDir}: search with grep instead.`;
  const { index, bm25 } = await prepare(root);
  const hits = bm25.search(query, limit, includePrivate ? undefined : (e) => !e.private);
  if (!hits.length) return `No match for "${query}" in ${Object.keys(index.files).length} indexed files: try other words, then grep.`;
  return hits.map(({ entry: e }) => `${e.name} (${e.private ? 'private ' : ''}${e.kind})\n  ${e.signature}\n${e.summary ? `  ${e.summary}\n` : ''}  ${e.file}:${e.line}`).join('\n') +
    '\nConfirm a match with LSP hover where available, then read the file before using it.';
}

/** The find_helper tool definition, as `tools/list` returns it. */
const TOOL = {
  name: 'find_helper',
  description: 'Search the Unity project\'s own C# code and its packages (Assets, Packages, Library/PackageCache, local file: packages) by what ' +
    'the code does. Use it first whenever you look for code: where something is handled, what an API offers, and an ' +
    'existing helper before writing a new one. Ranks types, methods, properties and fields (private ones marked) by their ' +
    'name, signature and doc comment (<summary>, <remarks>, <param>, <returns>; BM25 keyword search: use the words a doc comment would use, e.g. "squared distance vector").',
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

/**
 * Minimal MCP server over stdio: newline-delimited JSON-RPC 2.0 with the tools capability only.
 * Reads requests from stdin and writes responses to stdout until stdin closes; starts building the index of the
 * project at `CLAUDE_PROJECT_DIR` (or the working folder) in the background.
 */
function serve() {
  const startDir = process.env.CLAUDE_PROJECT_DIR || process.cwd();
  /**
   * Writes one JSON-RPC message as a line to stdout.
   * @param {object} msg The message without `jsonrpc`.
   */
  const send = (msg) => process.stdout.write(`${JSON.stringify({ jsonrpc: '2.0', ...msg })}\n`);
  // Build the index in the background at startup so the first query rarely waits for a full parse.
  let pending = Promise.resolve();
  const warm = store.findUnityRoot(startDir);
  if (warm) pending = prepare(warm).catch(() => {});
  /**
   * Answers one JSON-RPC request.
   * @param {{method: string, params?: object}} msg The request.
   * @returns {Promise<object>} The `result` of the response.
   * @throws {Error} With `code` -32602 for an unknown tool or -32601 for an unknown method.
   */
  const handle = async (msg) => {
    switch (msg.method) {
      case 'initialize':
        return { protocolVersion: msg.params?.protocolVersion ?? '2025-06-18', capabilities: { tools: {} }, serverInfo: { name: 'unity-handbook-helpers', version: '1.0.0' } };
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
