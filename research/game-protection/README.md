# Game protection research

Material behind the opt-in module in [optional/game-protection](../../optional/game-protection/INDEX.md). Nothing here is a rule, and no skill, hook or search leads here.

| File | Content |
| :--- | :--- |
| [coverage.md](coverage.md) | How knowledge reaches agents, why the module lies outside `knowledge/`, what existed before |
| [sources.md](sources.md) | Every source with its status |
| [findings/](findings/) | What the sources say, one file per topic, with evidence class |
| [benchmarks/](benchmarks/README.md) | Own measurements and plans for more |
| [integration.md](integration.md) | Changes that existing files need, and open questions |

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
| [obfuscation-products](findings/obfuscation-products.md) | O-F01 to O-F23 | obfuscation, protection-products |
| [assets](findings/assets.md) | S-F01 to S-F18 | build-contents, asset-classes, content-delivery |
| [prerelease](findings/prerelease.md) | P-F01 to P-F16 | demo-builds, playtests |
| [server-authority](findings/server-authority.md) | V-F01 to V-F17 | server-side, integrity |
| [integrity](findings/integrity.md) | I-F01 to I-F18 | integrity, content-delivery |
| [watermarking](findings/watermarking.md) | W-F01 to W-F16 | leak-tracing |
| [detection-legal](findings/detection-legal.md) | L-F01 to L-F21 | clones-and-law |
| [modding](findings/modding.md) | M-F01 to M-F13 | modding |

What each topic could not answer is under **Open** in its file. The largest gaps: no independent test of any Unity obfuscator or hardening product; no study of language models on obfuscated IL or on IL2CPP output; Epic, console and Amazon GameLift Streams test features; trademark registration; the terms of most stores for automated searches.
