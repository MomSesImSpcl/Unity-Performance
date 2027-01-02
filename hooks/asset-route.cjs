// PostToolUse hook: after Claude writes or edits a Unity asset file of a content area (.anim, .shadergraph, .vfx,
// .inputactions...), point it to that area's authoring topics. .cs files are handled by cs-review.cjs.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout; writes nothing when no area
// that was not announced yet this session matches, or neither the session nor the file is in a Unity project.
const path = require('path');
const { AREAS, unannounced, message } = require('./authoring-areas.cjs');
const { inUnityProject, sessionKey } = require('./project-config.cjs');

/** The raw hook input, collected from stdin until it ends. */
let input = '';
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', () => {
  let data;
  try {
    data = JSON.parse(input);
  } catch {
    return; // Malformed input: stay silent rather than block the edit.
  }
  const ext = path.extname(String(data.tool_input?.file_path ?? '')).toLowerCase();
  if (!ext || ext === '.cs') return;
  const matched = AREAS.filter(a => a.ext.includes(ext));
  if (!matched.length || !inUnityProject(data)) return;
  const fresh = unannounced(matched, sessionKey(data));
  if (!fresh.length) return;
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'PostToolUse', additionalContext: message(fresh, root, data.cwd) } }));
});
