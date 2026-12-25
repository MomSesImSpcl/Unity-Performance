# Joining the game protection module

What existing files need so that the module fits in. The module itself is complete without them: it changes no existing file, and `node scripts/validate-skills.cjs` passes as it is. The steps marked *tested* were tried on a copy of the repository on 2026-12-25; both validators and `claude plugin validate . --strict` accepted them.

New files: `optional/game-protection/`, `skills/game-protection/`, `scripts/validate-game-protection.cjs`, `research/game-protection/`.

## 1. Skill guard and validator (recommended, tested)

Claude Code can refuse editing tools while a skill is active: `disallowed-tools` holds for the rest of the turn in which the skill was opened. Approval by the user is a new message, so it starts a new turn in which editing works again. This turns "advisory and audit write nothing" from an instruction into a block for `Edit`, `Write` and `NotebookEdit`. It does not cover changes through a shell command, and Codex ignores the field.

`scripts/validate-skills.cjs` accepts only `name` and `description` today. Change the pattern in the loop over `skills`:

```js
const front = read(entry).match(/^---\r?\nname: ([a-z0-9-]+)\r?\ndescription: (.+)\r?\n(?:[a-z-]+: .+\r?\n)*---/);
```

Then add one line to the head of `skills/game-protection/SKILL.md`, below `description`:

```
disallowed-tools: Edit, Write, NotebookEdit
```

## 2. Session start for projects that switched it on (optional, tested)

Without this step the setting in `unity-perf.json` counts only after someone opens the skill. With it, a project whose owner set a mode gets one sentence at session start. A project without a valid setting gets nothing, and the hook stays silent when the module was removed.

In `hooks/session-start.cjs`, directly before `process.stdout.write(`:

```js
  text += protectionLine(root, plugin);
```

and above `projectProfile`:

```js
/**
 * One sentence for a project that switched the opt-in game protection on in unity-perf.json.
 * @param {string} root The Unity project root.
 * @param {string} plugin The plugin root.
 * @returns {string} The sentence; `''` when the setting or the optional module is missing, invalid or disabled.
 */
function protectionLine(root, plugin) {
  let p;
  try {
    p = require(path.join(plugin, 'optional', 'game-protection', 'settings.cjs')).readProtection(root);
  } catch {
    return ''; // The optional module was removed.
  }
  if (p.mode === 'disabled') return '';
  return ` Game protection is on for this project (mode ${p.mode}, domains ${p.domains.join(', ')}): when a task touches one of these domains, use the game-protection skill; ` +
    (p.mode === 'implementation' ? 'add only measures the user approved.' : 'it changes no file.');
}
```

`scripts/validate-game-protection.cjs` notices the change and then also checks this line.

## 3. Continuous integration

`.github/workflows/validate.yml`, after `node scripts/validate-skills.cjs`:

```yaml
      - run: node scripts/validate-game-protection.cjs
```

It takes about 8 seconds. The search part is skipped where the knowledge-index plugin is not installed, as in CI; the check of `knowledge-index.json` runs everywhere.

## 4. Things that must stay as they are

- `knowledge-index.json`: the folder list must not name `optional` or the repository root. If the regrouping adds folders "only on demand" to the search, `optional/game-protection` stays out of that too.
- `knowledge/INDEX.md`, `hooks/authoring-areas.cjs`, `rules/`, other skills: no line about the module.

## 5. README.md

- "Four skills" and "The four skills share one knowledge tree": five skills; the fifth, `game-protection`, does not use the shared tree.
- Table under "Skills", new last row:

```
| `game-protection` | only an explicit request for protection: audit theft risks, compare obfuscators or DRM, secure a confidential demo or playtest, plan an IP strategy, enable or disable protection | Opt-in. Threat model, audit, options with trade-offs, and only the measures you approve. Off by default; see [Game protection](#game-protection-optional). |
```

- Block under "Layout", after `knowledge/packages/`:

```
optional/game-protection/        opt-in: protect a game against copying and leaks; not searched, not loaded by any hook
```

- New section after "Package overrides (optional)":

```
### Game protection (optional)

Help with protecting your own game, its code, art and unreleased content against copying, repackaging and AI-assisted
cloning. It is off by default and never takes part in normal work: the doc search does not contain it and no hook
names it. It opens when you ask for protection ("audit my game for asset theft risks") or call it:

/unity-perf:game-protection

It then applies to that task only. To switch it on for a project, add this to `unity-perf.json`:

{
  "protection": {
    "mode": "audit",
    "domains": ["code", "prerelease"],
    "approved": []
  }
}

- `mode`: `disabled` (default), `advisory` (explains and recommends), `audit` (also inspects the project and builds) or
  `implementation` (also changes the project, only what `approved` lists).
- `domains` (default all): `threats`, `development`, `code`, `assets`, `prerelease`, `server`, `integrity`,
  `watermarking`, `detection`, `modding`.
- `approved`: the measures you agreed to, one short text each.

A missing or invalid setting means disabled. To remove the module, delete `optional/game-protection/` and
`skills/game-protection/`. What is documented, measured, only claimed by a vendor or open:
[research](research/game-protection/README.md).
```

(In the README put the command and the JSON into code blocks.)

## 6. Manifests

`plugin.config.json`, `.claude-plugin/plugin.json`, `.codex-plugin/plugin.json` and `.claude-plugin/marketplace.json` carry the same description. New text, with a minor version bump:

```
Unity / C# performance optimization and code standards skill library. Four skills: performance optimization, zero-GC engineering plans, code standards & review, and content and editor authoring. Plus an opt-in skill for game protection, off by default.
```

## 7. Codex version

There is no separate build: Codex reads the same folders through `.codex-plugin/plugin.json`, and finds `skills/game-protection/` by itself. Two differences matter:

- From Codex CLI 0.176.0 on, the session lists skills by name only, without descriptions. The name `game-protection` is chosen so that it says what it does.
- Codex runs no hooks of this plugin, so step 2 has no effect there. The skill reads the setting itself.

## 8. MIGRATION.md

```
## <next> follow-up: opt-in game protection

- New skill `game-protection` and module `optional/game-protection/`, off by default. It is not in `knowledge/`, not in the doc
  search and not named by any hook, so normal work is unchanged. New setting `protection` in `unity-perf.json`.
- New check `scripts/validate-game-protection.cjs`: isolation, setting, hooks, search, removal; with `--live claude|codex` also
  real sessions.
```

## 9. Border to general security and anti-cheat

General security work (checks of remote calls, inventory, economy, save validation, mods as an attack) belongs to the normal, automatically applied knowledge, not here. This module keeps copying, repackaging, cloning, leaks and private symbols. Topics that touch both sides:

| Page here | Stays here | Belongs to general security |
| :--- | :--- | :--- |
| `server-side.md` | Which logic and data stay off the device so that nobody can copy them; no server code in the client build | Checking requests, rates, money, items, scores |
| `integrity.md` | Signing, store DRM, repackaged apps, ownership | Changed clients and cheating; Play Integrity and App Attest as a signal against cheating |
| `modding.md` | Border between public API and protected core, what a mod kit may contain | Isolation and checks of foreign mods |
| `studio-access.md`, `code-exposure.md` | Repositories, symbols, no secrets in a build as a leak | Handling of tokens and accounts at run time |

When both exist, general rules must not link into this module: a link would lead normal work here. The other direction is fine.

## 10. Open questions for the maintainer

1. **May the skill's description stay in every session?** It is the only text of the module that agents see in normal work (one entry in the skill list). It lets an agent find the module when the user asks for protection in own words. The alternative, `disable-model-invocation: true`, removes it completely for Claude Code; the user must then type the skill's name, and the validator needs the wider pattern of step 1. Recommendation: keep the description as long as the activation tests stay clean.
2. **Block editing tools in advisory and audit (step 1)?** Recommended. It costs one line and a wider pattern in the validator. Tested with the validators only, not in a live session that tries to edit.
3. **One sentence at session start for projects that switched the module on (step 2)?** Optional. Without it nothing in the hooks changes, which is the safest reading of "never in normal work"; the setting then counts only once the skill is open.
4. **Version bump and store texts (steps 5, 6, 8):** the wording is a proposal. A new skill is a visible change for users of the plugin.
5. **Should the pages stay in the installed plugin,** or become a plugin of their own in the same marketplace? One plugin is simpler. A separate one gives users who never want the topic a package without it.
6. **One answer was stopped by a safety classifier** (Claude Code with Sonnet 5.6, "Evaluate Unity obfuscation products", see [activation tests](README.md)). The pages were not reworded for it. Should this be watched, or reported to the vendor as a possible false alarm?
