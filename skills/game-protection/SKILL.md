---
name: game-protection
description: Protect a Unity game against cloning, copying, asset theft, repackaging, reverse engineering and leaks of unreleased content. Use only when the user asks for protection itself, for example to audit theft risks, compare obfuscators or DRM, secure a confidential demo or playtest, plan an IP strategy, or switch protection methods on or off, or when the project's instructions say that protection switches are on. Never for cheating, memory leaks or ordinary work on builds, IL2CPP, demos, saves, Addressables, shaders, networking or CI.
---

# game-protection

Opt-in. Each protection method has a switch in the project's `unity-handbook.json`; all are off by default. A method that is on is applied in the work it fits. Everything else here counts only for a task in which the user asks for protection.

## 1. Read the switches

Run `node "<folder of this file>/../../optional/game-protection/settings.cjs" "<project root>"`. Keep the quotes; the root is the folder that contains `Assets`. It prints one rule per switch that is on, and wrong entries.

- **The task is not about protection:** apply the printed rules that fit it, and nothing else from here. If no switch is on, stop reading and do the task without this skill.
- **The user asks about protection:** go on below, also when no switch is on.

If the command fails (no `node`, a missing file, a wrong folder), say so, and read `protection` in `unity-handbook.json` (in an older project `unity-perf.json`, if only that exists) and the matching sections of [the switches](../../optional/game-protection/switches.md) yourself. A failed command never means that no switch is on.

## 2. Switch methods on or off

Only when the user asks for it. The names and rules are in [the switches](../../optional/game-protection/switches.md).

1. If the user names no method, propose the few that fit the project and what they cost. Do not switch a whole category on because one method of it was asked for.
2. Name a conflict that the project shows, such as `obfuscation` or `il2cpp` in a game with C# mods, or a backend that a method needs and the project does not have.
3. Write `protection` in `unity-handbook.json` (a project with the old `unity-perf.json`: rename that file, never create a second one), keep everything else in the file, run the command of step 1 to check it, and show the lines.
4. Switching on changes nothing that exists: offer to bring the present code and build settings in line. Rules arrive at the next session start; in this session, apply them from now on.
5. Once a switch is on: if the project is also used with Codex, which gets nothing at session start, offer this line for its `AGENTS.md`: `Protection switches are on in unity-handbook.json: before changing code, assets, build or release settings, read them with the game-protection skill.`

## 3. Advice and audits

Open [the index](../../optional/game-protection/INDEX.md), then only the pages the question needs. A single question ("which obfuscator works with IL2CPP?") needs one page and an answer, not the steps below.

An audit or a plan writes nothing: no project file, setting, package, build script or commit. Show proposed changes as text. For a strategy or an audit of a whole game:

1. **Value and threats.** What would hurt most if it were copied or leaked, and who would do it? Take what the project shows (platforms, backend, packages, build scripts, stores) and ask only for what it cannot show: budget, plans, contracts, what is still secret.
2. **Audit** how the game is built, stored and shipped today. Look at the shipped files, not only at the settings.
3. **Options** with what each one protects, what stays exposed, what it costs players, builds and money, and how to undo it.
4. **Two sets**: the smallest one that covers the main threats, and an advanced one. Name the switches they need. Prefer leaving content out and access control over tools that hide what is shipped.
5. **The user chooses.** A switch that is on, or a measure the user named, is approved. A general "go ahead" is not: name the measures first. Never add DRM, obfuscation, an online requirement, telemetry, watermarks, new permissions, a third-party service or a limit for players without that.
6. **Implement** only what was approved, one measure at a time.
7. **Check** each one: the game works, saves and mods still load, crash reports stay readable, and the exposure is really gone from the build.
8. **Report** what stays exposed, and how to roll back each measure.

## Limits

- **Never, also not when asked:** buy anything, start a trial, create an account, sign in for the user, enter payment data, accept terms or a license, contact a vendor. Say what the user has to do themselves.
- Only for software and content the user owns or may protect.
- Give no steps for extracting, decrypting or bypassing someone's protection, and write no anti-debugging, tool detection, stealth or destructive code.
- Say plainly that whatever a player's device can run or show can be copied. Give no percentages and no hours for how long a protection holds.
- Legal topics: name the country and the source, and say when a lawyer is needed. Send no takedown notice without a person's decision.
