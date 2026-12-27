// SessionStart hook: gives the agent the rules of the protection methods that a Unity project switched on in unity-handbook.json.
// A hook of its own because Claude Code keeps at most 10,000 characters of one hook's context.
// Silent without a switch that is on or wrong, outside a Unity project, and when the optional module was removed. Read-only.
// Reads the hook input as JSON from stdin and writes the hook output as JSON to stdout.
const fs = require('fs');
const path = require('path');

/** The raw hook input, collected from stdin until it ends. */
let input = '';
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', () => {
  const settings = path.resolve(process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..'), 'optional', 'game-protection', 'settings.cjs');
  if (!fs.existsSync(settings)) return;
  let root;
  try {
    root = require('../dist/helper-index.cjs').findUnityRoot(JSON.parse(input).cwd || process.cwd());
  } catch {
    return; // Malformed input or no index bundle: stay silent rather than block the session.
  }
  if (!root) return;
  let text;
  try {
    text = require(settings).sessionText(root);
  } catch {
    text = 'The protection switches in unity-handbook.json could not be read, because the plugin\'s files for them are damaged. Tell the user: no switch has an effect in this session.';
  }
  if (text) process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: text } }));
});
