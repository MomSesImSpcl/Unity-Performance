// PostToolUse hook: after a source file in a language other than C# is written or edited, tell Claude to document it
// to the same standard as C# (knowledge/coding/other-languages-style.md). C# files are covered by cs-review.cjs.
// Silent when neither the session nor the file is in a Unity project.
// The full instruction goes out once per session; later edits get a one-line reminder to save context.
const fs = require('fs');
const os = require('os');
const path = require('path');
const { inUnityProject, sessionKey } = require('./project-config.cjs');

/** Extensions of source files this hook covers; data, markup and config files are left out. */
const CODE = new Set(['.js', '.cjs', '.mjs', '.jsx', '.ts', '.tsx', '.jslib', '.py', '.c', '.h', '.cc', '.cpp', '.hpp',
  '.go', '.java', '.kt', '.lua', '.ps1', '.psm1', '.sh', '.bash', '.hlsl', '.cginc', '.shader', '.compute', '.glsl']);

/**
 * True if the path is a hand-written source file this hook covers, false otherwise.
 * Generated output (`dist/`, `node_modules/`, minified files) is skipped: its source is documented instead.
 * @param {string} filePath The edited file.
 * @returns {boolean} Whether to send the documentation reminder.
 */
function isDocumentedSource(filePath) {
  const p = filePath.replace(/\\/g, '/').toLowerCase();
  if (/(^|\/)(dist|node_modules)\//.test(p) || p.endsWith('.min.js')) return false;
  return CODE.has(path.extname(p));
}

/**
 * Sends the reminder for the edited file, once in full per session.
 * Writes an empty marker file in the OS temp folder to remember that the full text was sent.
 * @param {object} data The hook input: `tool_input.file_path`, `cwd`, `session_id` and `agent_id`.
 * @returns {string} The hook output as JSON, or `''` when the file is not covered.
 */
function review(data) {
  const filePath = data.tool_input?.file_path ?? '';
  if (!isDocumentedSource(filePath) || !inUnityProject(data)) return '';
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const topic = path.join(root, 'knowledge', 'coding', 'other-languages-style.md');
  const session = sessionKey(data);
  const marker = session && path.join(os.tmpdir(), `unity-handbook-doc-review-${session}`);
  let first = true;
  if (marker) {
    try { fs.writeFileSync(marker, '', { flag: 'wx' }); } catch { first = false; } // Exists: already sent.
  }
  const additionalContext = first
    ? `Source file changed: ${filePath}. Before finishing, document your changes to the same standard as C# in this ` +
      `language's own doc comment format, as ${topic} describes (read it if it is not in context yet): every changed ` +
      'function, type and exported value documented with its parameters, return value, errors and side effects, and ' +
      'every comment that describes or references changed code still accurate. Skip this if you already did it.'
    : `Source file changed: ${filePath}. Same documentation check as earlier this session (${topic}); skip if already done.`;
  return JSON.stringify({ hookSpecificOutput: { hookEventName: 'PostToolUse', additionalContext } });
}

module.exports = { isDocumentedSource, review };

if (require.main === module) {
  let input = '';
  process.stdin.on('data', (chunk) => { input += chunk; });
  process.stdin.on('end', () => {
    let data;
    try {
      data = JSON.parse(input);
    } catch {
      return; // Malformed input: stay silent rather than block the edit.
    }
    process.stdout.write(review(data));
  });
}
