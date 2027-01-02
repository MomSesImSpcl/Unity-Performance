// PostToolUse hook: after a .cs file is written or edited, tell Claude to check it against the core write rules.
// The pages in knowledge/coding carry the hot-code rules; profiling and reviews stay on request.
// Skill triggering by description alone loads code-standards on too few C# tasks (see evals/).
// Code that the player notices also gets the game feel page for it, once per page and session.
// The full instructions go out once per session; later .cs edits get a one-line reminder to save context.
// Each edit also names, once per session, the coding pages for what the new code uses that no Read call has opened yet.
// When the project has a helper index (built by the find_helper server), the edit also updates it and names
// likely duplicates of the methods it added.
// Silent when neither the session nor the file is in a Unity project.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { inUnityProject, sessionKey, promotionHint } = require('./project-config.cjs');
const { feelHint } = require('./authoring-areas.cjs');
/** The raw hook input, collected from stdin until it ends. */
let input = '';
/** Coding pages and the code that calls for them. Only signs that rarely mean something else. */
const PAGES = [
  ['new-class', /^\s*(?:(?:public|internal|sealed|abstract|static|partial|readonly)\s+)*(?:class|struct|interface)\s+\w+/m],
  ['tweens', /\bDOTween\b|\.DO[A-Z]\w*\(|\bPrimeTween\b|\bTween\.\w+\(|\bLeanTween\b/],
  ['ui', /\bTMP_\w+|\bTextMeshPro\w*|\bCanvasGroup\b|\bUnityEngine\.UI\b|\bVisualElement\b/],
  ['spawning', /\bInstantiate\s*\(|\bInstantiateAsync\s*\(|\bI?ObjectPool\b/],
  ['timers-events', /\bvoid\s+(?:Update|LateUpdate|FixedUpdate)\s*\(|\bStartCoroutine\s*\(|\bIEnumerator\b/],
  ['async-threads', /\basync\s+[\w.<>]+\s+\w+\s*\(|\bUniTask\b|\bAwaitable\b/],
  ['save-data', /\bPlayerPrefs\b|\bpersistentDataPath\b/],
  ['bytes-files', /\bTextAsset\b|\bFile\.(?:Read|Write|Open|Append)\w*|\bFileStream\b|\bBinary(?:Reader|Writer|Primitives)\b|\bJson(?:Utility|Serializer|Convert)\b|\bMemoryPack\w*/],
  ['serialized-fields', /\[(?:field:\s*)?(?:SerializeField|SerializeReference|FormerlySerializedAs)\b/],
  ['physics', /\bPhysics(?:2D)?\.\w+|\bRigidbody(?:2D)?\b|\bCharacterController\b/],
  ['burst-jobs', /\bBurstCompile\b|\bIJob\w*\b/],
  ['player-requests', /\[(?:Server|Client)?Rpc\b/],
];
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', async () => {
  let data;
  try {
    data = JSON.parse(input);
  } catch {
    return; // Malformed input: stay silent rather than block the edit.
  }
  const filePath = data.tool_input?.file_path ?? '';
  if (!filePath.toLowerCase().endsWith('.cs') || !inUnityProject(data)) return;
  const duplicates = await findDuplicates(path.resolve(data.cwd ?? '', filePath));
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const core = path.join(root, 'rules', 'unity-csharp-core.md');
  const coding = path.join(root, 'knowledge', 'coding', 'INDEX.md');
  const reuse = path.join(root, 'knowledge', 'coding', 'reuse.md');
  const promotion = promotionHint(data.cwd); // '' unless package-first mode is set (plugin options or unity-handbook.json).
  const session = sessionKey(data);
  const marker = session && path.join(os.tmpdir(), `unity-handbook-cs-review-${session}`);
  let firstThisSession = true;
  if (marker) {
    try { fs.writeFileSync(marker, '', { flag: 'wx' }); } catch { firstThisSession = false; } // Exists: already sent.
  }
  const pages = pagesToOpen(data, marker, path.dirname(coding));
  const additionalContext = firstThisSession
    ? `C# file changed: ${filePath}. If you wrote it without the matching page of the "While you write C#" table in ${coding} , read that page now and fix ` +
      `what breaks its rules or the core rules in ${core} (read them if they are not in context), the documentation rules included. ` +
      'If a package the project lacks (such as Burst or Collections) would help, suggest it in one line; add it only after a yes. ' +
      'Do not run profiling, benchmarks or a performance review unless asked. ' +
      `Search for an existing helper before writing one (find_helper, else grep); shared logic goes where ${reuse} describes. ` +
      (promotion && `${promotion} `) + 'Skip all of this if you already did it for these changes.'
    : `C# file changed: ${filePath}. Same check as earlier this session against ${core}; skip if already done.`;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'PostToolUse', additionalContext: additionalContext + pages + feelHint(path.resolve(data.cwd ?? '', filePath), session, root) + duplicates } }));
});

/**
 * One message naming the coding pages for what the new code uses, each once per session and only while no Read call opened it.
 * @param {object} data The hook input.
 * @param {string} marker The session's marker file, which also keeps the pages already named; `''` without a session.
 * @param {string} folder The folder of the coding pages.
 * @returns {string} The message, starting with a space, or `''` when no page is left to open.
 */
function pagesToOpen(data, marker, folder) {
  const { content, new_string: text, edits } = data.tool_input;
  const code = [content, text, ...(Array.isArray(edits) ? edits.map(e => e?.new_string) : [])].filter(Boolean).join('\n');
  const matched = PAGES.filter(([, sign]) => sign.test(code)).map(([name]) => name);
  if (!matched.length) return '';
  let seen = '';
  try { seen = fs.readFileSync(marker, 'utf8'); } catch { /* No session: name them every time. */ }
  const done = new Set(seen.split('\n'));
  try {
    // An agent that Claude started has its own transcript, in a folder beside the main one.
    const transcript = data.agent_id ? data.transcript_path.replace(/\.jsonl$/, `/subagents/agent-${data.agent_id}.jsonl`) : data.transcript_path;
    for (const [, name] of fs.readFileSync(transcript, 'utf8').matchAll(/"file_path":\s*"[^"]*knowledge[\\/]+coding[\\/]+([\w-]+)\.md"/g)) done.add(name);
  } catch { /* No transcript: only the marker counts. */ }
  const open = matched.filter(name => !done.has(name));
  if (!open.length) return '';
  try { if (marker) fs.appendFileSync(marker, open.join('\n') + '\n'); } catch { /* Still name them. */ }
  return ` This code uses things with a page you have not opened this session: ${open.map(name => path.join(folder, `${name}.md`)).join(' , ')} . ` +
    'Read them before the next edit, with the detail pages they name for your case, and fix what they rule out in the code you just wrote.';
}

/**
 * One message naming likely duplicates of the methods the edit added; '' without an index or when the bundle is missing.
 * Updates the project's helper index through `checkEdit` of `dist/helper-index.cjs`, which rewrites
 * `Library/UnityPerfIndex/index.json` when the project already has one.
 * @param {string} file The absolute path of the edited .cs file.
 * @returns {Promise<string>} The message, starting with a space, or `''` when there is nothing to report.
 */
async function findDuplicates(file) {
  let found;
  try {
    found = await require('../dist/helper-index.cjs').checkEdit(file);
  } catch {
    return ''; // Index tool missing or broken: the edit still gets the rule check.
  }
  if (!found.length) return '';
  /**
   * Formats an index entry as its name and location.
   * @param {{name: string, file: string, line: number}} e The index entry.
   * @returns {string} The entry as `Name (file:line)`.
   */
  const where = (e) => `${e.name} (${e.file}:${e.line})`;
  return ' Probable duplicate helper: ' + found.slice(0, 3).map(d => `${where(d.added)} closely matches ${where(d.existing)}`).join('; ') +
    '. Reuse or extend the existing one instead of a second copy, or say why both are needed.';
}
