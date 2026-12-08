// PostToolUse hook: after a .cs file is written or edited, tell Claude to check it against the core write rules.
// For hot code it also has Claude apply the optimization ladder while writing; profiling and reviews stay on request.
// Skill triggering by description alone loads code-standards on too few C# tasks (see evals/).
// The full instructions go out once per session; later .cs edits get a one-line reminder to save context.
// When the project has a helper index (built by the find_helper server), the edit also updates it and names
// likely duplicates of the methods it added.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { promotionHint } = require('./project-config.cjs');
/** The raw hook input, collected from stdin until it ends. */
let input = '';
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', async () => {
  let data;
  try {
    data = JSON.parse(input);
  } catch {
    return; // Malformed input: stay silent rather than block the edit.
  }
  const filePath = data.tool_input?.file_path ?? '';
  if (!filePath.toLowerCase().endsWith('.cs')) return;
  const duplicates = await findDuplicates(path.resolve(data.cwd ?? '', filePath));
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const core = path.join(root, 'rules', 'unity-csharp-core.md');
  const index = path.join(root, 'knowledge', 'INDEX.md');
  const ladder = path.join(root, 'knowledge', 'compiler-runtime', 'optimization-ladder.md');
  const reuse = path.join(root, 'knowledge', 'design', 'reuse-and-extensions.md');
  const promotion = promotionHint(data.cwd); // '' unless package-first mode is set (plugin options or unity-perf.json).
  const session = String(data.session_id ?? '').replace(/[^\w-]/g, '');
  const marker = session && path.join(os.tmpdir(), `unity-perf-cs-review-${session}`);
  let firstThisSession = true;
  if (marker) {
    try { fs.writeFileSync(marker, '', { flag: 'wx' }); } catch { firstThisSession = false; } // Exists: already sent.
  }
  const additionalContext = firstThisSession
    ? `C# file changed: ${filePath}. Before finishing, check your C# changes against ${core} (read it if it is not ` +
      'in context yet) and fix any violation, including the documentation rules: every changed member documented, ' +
      'and every doc comment that describes or references changed code still accurate. ' +
      'If the changed code runs per frame or often (Update/FixedUpdate/LateUpdate, per-frame loops, spawning, ' +
      `pooling, physics or UI refresh), also work through ${ladder} and apply every layer from L0 to L4 that fits ` +
      '(algorithm, allocation, data layout, compiler, Burst/SIMD; L5 unsafe only as that topic allows), opening only ' +
      `the matching gc-allocation, zero-gc, memory-layout, compiler-runtime, span-simd-concurrency and jobs-burst-dots topics listed in ${index}. ` +
      'If a package or plugin the project lacks (such as Burst or Collections) would help, suggest it in one line with why; add it only after the user says yes. ' +
      'Do not run profiling, benchmarks or a performance review unless asked. ' +
      'If the code touches a specific area (ScriptableObjects, serialization, scenes and object lifetime, networking, uGUI or UI Toolkit, ' +
      'animation, physics, rendering, lighting, particles or VFX, 2D, textures, meshes or audio, coroutines or Time, static state, ' +
      'reflection or generics under IL2CPP, or a target platform such as mobile, Android, XR, web or console), ' +
      `open only that area's category index in ${index} and its matching topics; leave every other category closed. ` +
      "Before writing a helper, search for an existing one: the project's own code, then the installed packages, then the " +
      'engine and BCL API (use the find_helper tool first if it is available, confirm with LSP hover, then read the file; ' +
      `otherwise grep); put logic needed in more than one place into a shared helper or extension method as ${reuse} describes. ` +
      (promotion && `${promotion} `) +
      'If the code looks like it needs more than that, add one line to your reply suggesting a ' +
      '/unity-perf:unity-performance pass or a /unity-perf:csharp-zero-gc plan; do not start either yourself. ' +
      'Skip all of this if you already did it for these changes.'
    : `C# file changed: ${filePath}. Same check as earlier this session against ${core}; skip if already done.`;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'PostToolUse', additionalContext: additionalContext + duplicates } }));
});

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
