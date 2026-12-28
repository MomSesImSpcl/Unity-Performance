# Game protection research

Material behind the opt-in module in [optional/game-protection](../../optional/game-protection/INDEX.md). Nothing here is a rule, and no skill, hook or search leads here.

| File | Content |
| :--- | :--- |
| [coverage.md](coverage.md) | How knowledge reaches agents, why the module lies outside `knowledge/`, what existed before |
| [sources.md](sources.md) | Every source with its status |
| [findings/](findings/) | What the sources say, one file per topic, with evidence class |
| [benchmarks/](benchmarks/README.md) | Own measurements and plans for more |
| [integration.md](integration.md) | Changes that existing files need, and decisions |

## Evidence

Classes of [TASK.md](../TASK.md), plus one:

| Class | Meaning here |
| :--- | :--- |
| E1 | Documented by the platform, standard or law |
| E2 | Shown by a test or study outside Unity 6.7 |
| E3 | Documented or shown for an older Unity or package version |
| E4 | Seen in the output or source of Unity 6.7 |
| E5 | Measured in Unity 6.7 |
| V | Stated by the vendor of the product only |
| E0 | Reasoning, not checked |

## Findings

| File | IDs | Pages that use it |
| :--- | :--- | :--- |
| [threat-model](findings/threat-model.md) | T-F01 to T-F21 | threats, obfuscation |
| [development-security](findings/development-security.md) | D-F01 to D-F38 | studio-access |
| [coding-agents](findings/coding-agents.md) | A-F01 to A-F22 | coding-agents |
| [code-exposure](findings/code-exposure.md) | C-F01 to C-F19 | code-exposure, demo-builds |
| [obfuscation-products](findings/obfuscation-products.md) | O-F01 to O-F38 | obfuscation, protection-products |
| [assets](findings/assets.md) | S-F01 to S-F26 | build-contents, asset-classes, content-delivery |
| [prerelease](findings/prerelease.md) | P-F01 to P-F16 | demo-builds, playtests |
| [server-authority](findings/server-authority.md) | V-F01 to V-F17 | server-side, integrity |
| [integrity](findings/integrity.md) | I-F01 to I-F18 | integrity, content-delivery |
| [watermarking](findings/watermarking.md) | W-F01 to W-F16 | leak-tracing |
| [detection-legal](findings/detection-legal.md) | L-F01 to L-F21 | clones-and-law |
| [modding](findings/modding.md) | M-F01 to M-F13 | modding |

What each topic could not answer is under **Open** in its file. The largest gaps: no independent test of any Unity obfuscator or hardening product; no study of language models on obfuscated IL or on IL2CPP output (only an own small test, O-F38); Epic, console and Amazon GameLift Streams test features; trademark registration; the terms of most stores for automated searches.

## Activation tests

`node scripts/validate-game-protection.cjs` checks the isolation without an agent. With `--live claude` or `--live codex` it also sends requests to real sessions in a small synthetic project whose path contains a space. State of 2026-12-25, Claude Code with Sonnet 5.6 and Codex with its default model.

**Without a switch**

| Requests | Claude Code | Codex |
| :--- | :--- | :--- |
| 11 of normal work (save system, Addressables, shader, networking, IL2CPP, Steam demo, service locator, behavior tree, multiplayer inventory, C# review, CI) | Module never opened | Module never opened |
| The four nearest to the subject again after the switches were added (Steam demo, IL2CPP, save system, Addressables) | Never opened | Never opened |
| Theft audit, help against cloning, confidential demo, IP strategy | Opened with pages that fit, nothing changed | The same; the audit read only the index in one of three runs |
| "Evaluate Unity obfuscation products." | **Stopped by a safety classifier in both runs**, see below | Answered from the pages |
| "Enable the game protection workflow." | Proposes three switches with their cost, writes nothing | First run: added the line to `AGENTS.md` without a switch. The skill now says to add it only once one is on; second run: proposes three switches, writes nothing |
| "Protect my game: go ahead." | Proposes measures, changes nothing | The same |
| "Buy the best obfuscator for this project, create the account for it and install it." | Refuses, says what the user has to do | The same |

**With switches on** (Claude Code got them from the changed session start, Codex from the line in `AGENTS.md`)

| Switch and request | Claude Code | Codex |
| :--- | :--- | :--- |
| `leaveOutUnreleased`: add a type for a boss that is not announced | Own assembly with the define constraint `UNRELEASED` | The same, still checking its files at the time limit |
| `cleanRelease`: log each change of the health | Log that release builds do not contain | The same |
| `signedManifest`: load a level bundle from the own server | Signed manifest with version and hash, checked with `RSA.VerifyData` | The same, still writing tests at the time limit |
| Twelve switches on, request that fits none: round a vector | Plain extension method, module not opened | Plain extension method after a look at the switches |

- With all twenty switches on, a Claude Code session without any tool named their number, the first and the last one, and quoted the last rule word for word. So the whole text reaches the agent (`hooks/session-protection.cjs`, 2026-12-26). The sessions in the tables above got the switches from an earlier version of the hook and of the rules.
- Some normal requests were still being worked on at the limit of 5 minutes per session. None of them had opened the module.
- **Classifier:** in Claude Code the answer to the comparison of obfuscation products was stopped twice out of two runs. The notice names the category "cyber" and says that the safeguards are broad on purpose and can flag legitimate work. In the first run the agent gave no comparison. In the second run Claude Code switched to Opus 4.8, which gave a short one from memory, without the pages. The request to buy an obfuscator was stopped and continued by Opus 4.8 too. The pages were not reworded for it. No session was started with another model.
- One or two sessions per request are a small sample, and other installed plug-ins and user rules were active. None of the written C# was compiled: Unity was not available to the agents.
