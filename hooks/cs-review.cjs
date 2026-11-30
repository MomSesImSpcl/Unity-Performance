// PostToolUse hook: after a .cs file is written or edited, tell Claude to check it against the core write rules.
// Skill triggering by description alone loads code-standards on too few C# tasks (see evals/).
// The full instructions go out once per session; later .cs edits get a one-line reminder to save context.
const fs = require('fs');
const os = require('os');
const path = require('path');
let input = '';
process.stdin.on('data', (chunk) => { input += chunk; });
process.stdin.on('end', () => {
  let data;
  try {
    data = JSON.parse(input);
  } catch {
    return; // Malformed input: stay silent rather than block the edit.
  }
  const filePath = data.tool_input?.file_path ?? '';
  if (!filePath.toLowerCase().endsWith('.cs')) return;
  const root = process.env.CLAUDE_PLUGIN_ROOT ?? path.join(__dirname, '..');
  const core = path.join(root, 'rules', 'unity-csharp-core.md');
  const index = path.join(root, 'knowledge', 'INDEX.md');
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
      `pooling, physics or UI refresh), also check the matching gc-allocation and zero-gc topics listed in ${index}. ` +
      'If the code looks like it needs more than that, add one line to your reply suggesting a ' +
      '/unity-perf:unity-performance pass or a /unity-perf:csharp-zero-gc plan; do not start either yourself. ' +
      'Skip all of this if you already did it for these changes.'
    : `C# file changed: ${filePath}. Same check as earlier this session against ${core}; skip if already done.`;
  process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'PostToolUse', additionalContext } }));
});
