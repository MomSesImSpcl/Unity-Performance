// UserPromptSubmit hook: in a Unity project, tell Claude with every request to look the topic up in the knowledge
// folder first. Agents that are not told answer from memory. New-feature requests also get a one-time pointer to the
// package catalog.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const path = require('path');
const { featureHint } = require('./authoring-areas.cjs');

/** The raw hook input, collected from stdin until it ends. */
let input = '';
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', () => {
  let data;
  try {
    data = JSON.parse(input);
  } catch {
    return; // Malformed input: stay silent rather than block the prompt.
  }
  const prompt = String(data.prompt ?? '');
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const parts = [searchHint(root, data.cwd || process.cwd()), featureHint(prompt, data.session_id, root, data.cwd)].filter(Boolean);
  if (!parts.length) return;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'UserPromptSubmit', additionalContext: parts.join(' ') } }));
});

/**
 * The line that sends Claude to the knowledge topics. This wording was tested; test it again before changing it.
 * @param {string} root The plugin root.
 * @param {string} cwd The folder the session runs in.
 * @returns {string} The line, or `''` outside a Unity project.
 */
function searchHint(root, cwd) {
  try {
    if (!require('../dist/helper-index.cjs').findUnityRoot(cwd)) return '';
  } catch {
    return ''; // Index bundle missing or broken: stay silent rather than block the prompt.
  }
  return `For Unity work, before answering or coding, call search_knowledge with a query in Unity terms; if that tool is missing, open ${path.join(root, 'knowledge', 'INDEX.md')}. When the request is not about Unity, there is nothing to look up.`;
}
