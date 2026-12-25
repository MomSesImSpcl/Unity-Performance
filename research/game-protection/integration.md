# Joining the game protection module

What existing files need so that the module fits in. **Step 1 is required for the switches**: without it Claude Code learns of a switch only when someone opens the skill. The module changes no existing file itself. The steps fit the branch that regroups the knowledge into `knowledge/coding/`. The steps marked *tested* were tried on a copy of it on 2026-12-25; both validators and `claude plugin validate . --strict` accepted them.

New files: `optional/game-protection/`, `skills/game-protection/`, `scripts/validate-game-protection.cjs`, `research/game-protection/`.

## 1. Session start gives the switches (required, tested)

A project with a switch that is on gets the rules of its switches at session start, 30 to 55 words per switch and about 100 words around them. A project without one gets nothing. A misspelled switch is reported in one line.

In `hooks/session-start.cjs`, directly before `text += writeRules(plugin);` (in a version without that line, before `process.stdout.write(`):

```js
  text += protectionText(root, plugin);
```

and above `projectProfile`:

```js
/**
 * The rules of the protection methods that this project switched on in unity-perf.json.
 * @param {string} root The Unity project root.
 * @param {string} plugin The plugin root.
 * @returns {string} The rules; `''` when no switch is on or the optional module was removed.
 */
function protectionText(root, plugin) {
  const settings = path.resolve(plugin, 'optional', 'game-protection', 'settings.cjs');
  if (!fs.existsSync(settings)) return '';
  const rules = require(settings).sessionText(root);
  return rules && `\n\n${rules}`;
}
```

`scripts/validate-game-protection.cjs` notices the change and then also checks this output. Subagents get no session start of their own: the main agent has to pass on a rule that matters for their part.

## 2. Setup for a project

Nothing to change. The skill writes the switches on request, and a user can write them by hand:

```json
{ "protection": { "build": true, "code": { "il2cpp": true, "obfuscation": false } } }
```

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

- "The four skills share one knowledge tree. Claude opens the top index, the" becomes: "Four skills share one knowledge tree; the fifth, `game-protection`, is opt-in and does not use it. Claude opens the top index, the"
- "The other three load when your request matches them (stutter, FPS, zero-GC, content or editor work and so on), and" becomes: "`unity-performance`, `csharp-zero-gc` and `unity-authoring` load when your request matches them (stutter, FPS, zero-GC, content or editor work and so on), `game-protection` only when you ask for protection, and"
- List of calls below it: add `/unity-perf:game-protection`.
- "Project settings (optional)": "Today it holds one setting, package-first development:" becomes: "Today it holds two settings, `protection` (see [Game protection](#game-protection-optional)) and package-first development:"
- Table under "Skills", new last row:

```
| `game-protection` | only an explicit request for protection: audit theft risks, compare obfuscators or DRM, secure a confidential demo or playtest, plan an IP strategy, switch protection methods on or off | Opt-in. Threat model, audit, options with trade-offs, and a switch per protection method. All off by default; see [Game protection](#game-protection-optional). |
```

- Block under "Layout", after `knowledge/packages/`:

```
optional/game-protection/        opt-in: protect a game against copying and leaks; not searched; the session start reads only the switches a project turned on
```

- New section after "Package overrides (optional)":

```
### Game protection (optional)

Help with protecting your own game, its code, art and unreleased content against copying, repackaging and AI-assisted
cloning. Each method has its own switch in the project's `unity-perf.json`, and all are off by default:

{
  "protection": {
    "build": true,
    "code": { "il2cpp": true, "obfuscation": false }
  }
}

A method that is on is applied by the agent in the work it fits, without asking again. `true` on a category switches on all
its methods; what is missing is off. Ask the agent to switch a method on, or edit the file; it counts from the next session on.

| Category | Methods |
| :--- | :--- |
| `build` | `leaveOutUnreleased`, `contentCheck`, `cleanRelease`, `separateDemo` |
| `code` | `il2cpp`, `stripping`, `obfuscation` |
| `content` | `signedDownloads`, `signedManifest`, `encryptedBundles`, `encryptedPreload` |
| `server` | `serverLogic` |
| `ownership` | `codeSigning`, `steamDrm`, `ownershipCheck`, `platformIntegrity`, `commercialDrm` |
| `leaks` | `testerMarks` |
| `studio` | `secretsAndAccess`, `agentLimits` |

What each one does, costs and conflicts with: [switches](optional/game-protection/switches.md). For an audit, a plan or a
comparison of products, ask for it or call `/unity-perf:game-protection`; that needs no switch and changes nothing. The agent
never buys anything, creates accounts or accepts terms.

In Codex, which runs no hooks of this plugin, also add this line to the project's `AGENTS.md`: "Protection switches are on in
unity-perf.json: before changing code, assets, build or release settings, read them with the game-protection skill."

To remove the module, delete `optional/game-protection/`, `skills/game-protection/`, `research/game-protection/` and
`scripts/validate-game-protection.cjs`, and the line that runs it in `.github/workflows/validate.yml`. What is documented, measured, only
claimed by a vendor or open: [research](research/game-protection/README.md).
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
- Codex runs no hooks of this plugin, so step 1 has no effect there. A line in the project's `AGENTS.md` (see the README text) sends it to the skill, which reads the switches.

## 8. MIGRATION.md

```
## <next> follow-up: opt-in game protection

- New skill `game-protection` and module `optional/game-protection/`, off by default. It is not in `knowledge/` and
  not in the doc search. New setting `protection` in `unity-perf.json` with a switch per method; the session start gives only the
  rules of switches that are on, so projects without one see no change.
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

1. **May the skill's description stay in every session?** It is the only text of the module that agents see in a project without switches (one entry in the skill list). It lets an agent find the module when the user asks for protection, or for a switch, in own words. The alternative, `disable-model-invocation: true`, removes it completely for Claude Code; the user must then type the skill's name, and the head check in `scripts/validate-skills.cjs`, which accepts only `name` and `description`, must allow the line. Recommendation: keep the description as long as the activation tests stay clean.
2. **Version bump and store texts (steps 5, 6, 8):** the wording is a proposal. A new skill is a visible change for users of the plugin.
3. **Should the pages stay in the installed plugin,** or become a plugin of their own in the same marketplace? One plugin is simpler. A separate one gives users who never want the topic a package without it.
4. **A safety classifier stops the comparison of obfuscation products** in Claude Code with Sonnet 5.6 (two of two runs, see [activation tests](README.md)). Codex answers it. The pages were not reworded for it. Should this be watched, or reported to the vendor as a possible false alarm?
