// UserPromptSubmit hook: when a request mentions a content or editor-workflow area (animation, shaders, lighting,
// VFX, level design...), point Claude to that area's authoring topics only. Silent for everything else.
const path = require('path');
const { AREAS, unannounced, message } = require('./authoring-areas.cjs');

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
  const matched = AREAS.filter(a => a.words.test(prompt));
  if (!matched.length) return;
  const fresh = unannounced(matched, data.session_id);
  if (!fresh.length) return;
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'UserPromptSubmit', additionalContext: message(fresh, root) } }));
});
