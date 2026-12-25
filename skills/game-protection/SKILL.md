---
name: game-protection
description: Protect a Unity game against cloning, copying, asset theft, repackaging, reverse engineering and leaks. Use only when the user asks for protection itself, for example to audit theft risks, compare obfuscators or DRM, secure a confidential demo or playtest, plan an IP strategy, or enable or disable game protection. Never for ordinary work on builds, IL2CPP, demos, saves, Addressables, shaders, networking or CI.
---

# game-protection

Opt-in. It applies to the task the user asked it for and ends with that task. Nothing here is a coding standard: never carry its advice into other work, reviews or code generation.

If you opened this skill for a task that is not about protection, stop reading and do the task without it.

## 1. Find the mode

Run `node ../../optional/game-protection/settings.cjs <project root>` (path relative to this file). It reads `protection` in the project's `unity-perf.json` and prints the mode, the domains, the approved measures and any problem.

| Mode printed | What to do |
| :--- | :--- |
| `none` | The project has no valid setting. The user's request turns protection on for this task only, without asking: *audit* when they ask to check something, else *advisory*. If `problems` names an invalid setting, say so in one line. |
| `disabled` | The owner switched it off. Say so and ask whether to go on for this task only. |
| `advisory` | Explain, compare and recommend. |
| `audit` | Also inspect the project and its builds, and report what is exposed. |
| `implementation` | Also change the project, but only the measures listed under `approved`. |

- **Advisory and audit write nothing**: no project file, setting, package, build script or commit. Show proposed changes as text.
- **Implementation needs an approval by the user**, in this conversation or in `approved`. Before the first change, name the measures you are about to add and wait for the user's go. A measure that is not on the list is a proposal, also when it seems small.
- The user's current words win over the file. "Stop" or "disable protection" ends it at once.
- `domains` limits the topics. Without it, all are open. If the task needs another domain, ask; do not open it.
- Write or change `protection` in `unity-perf.json` only when the user asks to enable, change or disable it for the project. Show them the lines you add.

## 2. Do the work

Open [the index](../../optional/game-protection/INDEX.md), then only the pages the question needs. A single question ("which obfuscator works with IL2CPP?") needs one page and an answer, not the steps below.

For a strategy or an audit of a whole game:

1. **Value and threats.** What would hurt most if it were copied or leaked, and who would do it? Take what the project shows (platforms, backend, packages, build scripts, stores) and ask only for what it cannot show: budget, plans, contracts, what is still secret.
2. **Audit** how the game is built, stored and shipped today. Look at the shipped files, not only at the settings.
3. **Options** with what each one protects, what stays exposed, what it costs players, builds and money, and how to undo it.
4. **Two sets**: the smallest one that covers the main threats, and an advanced one. Prefer leaving content out and access control over tools that hide what is shipped.
5. **The user chooses.** Never add DRM, obfuscation, an online requirement, telemetry, watermarks, new permissions, a third-party service or a limit for players without their explicit yes.
6. **Implement** only what was approved, one measure at a time.
7. **Check** each one: the game works, saves and mods still load, crash reports stay readable, and the exposure is really gone from the build.
8. **Report** what stays exposed, and how to roll back each measure.

## Limits

- Only for software and content the user owns or may protect.
- Give no steps for extracting, decrypting or bypassing someone's protection, and write no anti-debugging, tool detection, stealth or destructive code.
- Say plainly that whatever a player's device can run or show can be copied. Give no percentages and no hours for how long a protection holds.
- Legal topics: name the country and the source, and say when a lawyer is needed. Send no takedown notice without a person's decision.
