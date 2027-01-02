// UserPromptSubmit hook: in a Unity project, tell Claude with every request to look the topic up in the knowledge
// folder first. Agents that are not told answer from memory. New-feature requests also get a one-time pointer to the
// package catalog. Silent outside a Unity project.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const path = require('path');
const { featureHint } = require('./authoring-areas.cjs');
const { inUnityProject } = require('./project-config.cjs');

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
  if (!inUnityProject(data)) return;
  const prompt = String(data.prompt ?? '');
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const parts = [searchHint(root), featureHint(prompt, data.session_id, root, data.cwd)].filter(Boolean);
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'UserPromptSubmit', additionalContext: parts.join(' ') } }));
});

/**
 * The line that sends Claude to the knowledge topics. This wording was tested; test it again before changing it.
 * @param {string} root The plugin root.
 * @returns {string} The line.
 */
function searchHint(root) {
  return `For Unity work, before answering or coding, call search_knowledge with a query in Unity terms; if that tool is missing, open ${path.join(root, 'knowledge', 'INDEX.md')}. When the request is not about Unity, there is nothing to look up.`;
}
