// UserPromptSubmit hook: when a request mentions a content or editor-workflow area (animation, shaders, lighting,
// VFX, level design...), point Claude to that area's authoring topics only. Silent for everything else.
const path = require('path');
const { AREAS, unannounced, message, featureHint } = require('./authoring-areas.cjs');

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
  const fresh = unannounced(AREAS.filter(a => a.words.test(prompt)), data.session_id);
  const parts = [fresh.length ? message(fresh, root, data.cwd) : '', featureHint(prompt, data.session_id, root, data.cwd)].filter(Boolean);
  if (!parts.length) return;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'UserPromptSubmit', additionalContext: parts.join(' ') } }));
});
