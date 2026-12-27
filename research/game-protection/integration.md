# Joining the game protection module

What existing files need so that the module fits in. **Step 1 is required for the switches**: without it Claude Code learns of a switch only when someone opens the skill. The module changes no existing file itself. The steps fit the branch that regroups the knowledge into `knowledge/coding/` (version 2.27.0). The steps marked *tested* were tried on a copy of it on 2026-12-25; both validators and `claude plugin validate . --strict` accepted them.

New files: `hooks/session-protection.cjs`, `optional/game-protection/`, `skills/game-protection/`, `scripts/validate-game-protection.cjs`, `research/game-protection/`.

## 1. Session start gives the switches (required, tested)

A project with a switch that is on gets the rules of its switches at session start, about 35 to 75 words per switch and about 80 around them; 6,800 characters with all twenty. A project without one gets nothing. A misspelled switch is reported in one line.

[hooks/session-protection.cjs](../../hooks/session-protection.cjs) is a hook of its own, because Claude Code keeps at most 10,000 characters of one hook's context and shows the agent only the start of a longer text. In `hooks/hooks.json`, `SessionStart`, after the last command:

```json
          {
            "type": "command",
            "command": "node \"${CLAUDE_PLUGIN_ROOT}/hooks/session-protection.cjs\""
          }
```

`scripts/validate-game-protection.cjs` tests the hook itself; it prints a note as long as `hooks.json` does not start it. Subagents get no session start of their own: the main agent has to pass on a rule that matters for their part.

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

It takes about 10 seconds. The search part is skipped where the knowledge-index plugin is not installed, as in CI; the check of `knowledge-index.json` runs everywhere.

## 4. Things that must stay as they are

- `knowledge-index.json`: the folder list must not name `optional` or the repository root. If the regrouping adds folders "only on demand" to the search, `optional/game-protection` stays out of that too.
- `knowledge/INDEX.md`, `hooks/authoring-areas.cjs`, `rules/`, other skills: no line about the module.

## 5. README.md and AGENTS.md

Some of the old texts are broken over two lines in the file, so an exact search for the whole text finds nothing.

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

To remove the module, delete `optional/game-protection/`, `skills/game-protection/`, `research/game-protection/`,
`hooks/session-protection.cjs` with its entry in `hooks/hooks.json`, and `scripts/validate-game-protection.cjs` with the line that runs it in
`.github/workflows/validate.yml`, and what the README and `AGENTS.md` say about it. What is documented, measured, only
claimed by a vendor or open: [research](research/game-protection/README.md).
```

(In the README put the command and the JSON into code blocks.)

`AGENTS.md`, table of places, new row:

```
| `optional/game-protection/` | opt-in module, off by default; never linked from `knowledge/`. Each method has a section in `switches.md` and an entry in the README table. A new method goes into a new category, or an old `true` for its category would switch it on without a decision |
```

## 6. Manifests

`plugin.config.json`, `.claude-plugin/plugin.json`, `.codex-plugin/plugin.json` and `.claude-plugin/marketplace.json` carry the same description. New text, with version 2.28.0:

```
Unity / C# performance optimization and code standards skill library. Four skills: performance optimization, zero-GC engineering plans, code standards & review, and content and editor authoring. Plus an opt-in skill for game protection, off by default.
```

## 7. Codex version

There is no separate build: Codex reads the same folders through `.codex-plugin/plugin.json`, and finds `skills/game-protection/` by itself. Two differences matter:

- From Codex CLI 0.176.0 on, the session lists skills by name only, without descriptions. The name `game-protection` is chosen so that it says what it does.
- Codex runs no hooks of this plugin, so step 1 has no effect there. A line in the project's `AGENTS.md` (see the README text) sends it to the skill, which reads the switches.

## 8. MIGRATION.md

```
## Forty-sixth follow-up: opt-in game protection

- 2.28.0: new skill `game-protection` and module `optional/game-protection/`, off by default. It is not in `knowledge/` and
  not in the doc search. New setting `protection` in `unity-perf.json` with a switch per method; a session-start hook of its own gives only the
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

The general pages are `outside-data`, `player-requests`, `items-currency`, `purchases`, `accounts-api`, `cheat-detection`, `mods` and `server-hosting` in `knowledge/coding/`. The switches name the ones they build on, as plain text, and the validator checks that they exist. General rules must not link into this module: a link would lead normal work here.

## 10. Decisions

Decided by the maintainer on 2026-12-26:

- The skill's description stays visible in every session.
- The version bump and the texts of steps 5, 6 and 8 are accepted as proposed.
- The module stays in this plugin.
- A safety classifier stops the comparison of obfuscation products in Claude Code with Sonnet 5.6 (two of two runs, see [activation tests](README.md)). The maintainer sees it as a false alarm and reports it to the vendor. The pages stay as they are.
