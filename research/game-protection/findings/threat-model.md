# Threat model
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### T-F01: A public tool connects coding agents to shipped software to explain and rebuild features
- Claim: REA (open source, MIT) lets a coding agent inspect software locally from the built artifact or a recording. It returns evidence such as functions, module relationships or network requests, and can also inspect a running program. Its stated aim is to explain how a feature works and build a version of it.
- Conditions: Listed targets: native binaries, JavaScript and Electron apps, websites, .NET assemblies, Android apps, firmware, recorded runtime and network activity. Native decompilation needs a separate provider tool. This is the project's own description; no independent evaluation read. Unity and IL2CPP are not named in the README read.
- Source: T24 (What REA does), T01
- Evidence: V
- Use: Assume that anyone holding a build can ask an AI agent about it. Anything shipped, and anything visible on screen, is in scope.

### T-F02: The tool's disclaimer forbids copying, but that is a policy, not a technical limit
- Claim: The REA disclaimer says the project does not support copying proprietary software or reproducing its protected code and assets, or circumventing protection measures.
- Conditions: It governs the project's support and community. The licence is MIT and the disclaimer does not amend it.
- Source: T25 (Responsible use), T24
- Evidence: E1 (for the wording)
- Use: Do not count a tool's terms as protection.

### T-F03: Fine-tuned LLMs decompile native code better than GPT-4o and Ghidra on two benchmarks
- Claim: LLM4Decompile models (1.3B to 33B) beat GPT-4o and Ghidra by over 100% in re-executability rate; a model refining Ghidra output gained a further 16.2%.
- Conditions: HumanEval and ExeBench benchmarks, which are small programs and functions. Relative gains only in the abstract; absolute success rates not read. arXiv, v3 October 2024.
- Source: T08 (abstract)
- Evidence: E2
- Use: Compiled native code is not a secret. Specialised models exist that turn it into runnable code.

### T-F04: On real-world C functions, LLM decompilers read better but are less often correct than classic decompilers
- Claim: LLM-based methods were more understandable than commercial decompilers but had 52.2% lower functionality correctness. Hex-Rays lost 36.11% functionality correctness at -O3.
- Conditions: DecompileBench: 23,400 functions from 130 open-source programs (OSS-Fuzz); 6 classic decompilers and 6 LLM approaches. Understandability is scored by an LLM judge. Native code, not .NET or IL2CPP as such. May 2025.
- Source: T11 (abstract), T17 (introduction)
- Evidence: E2
- Use: Expect readable explanations of native logic that may be wrong in detail. Readable enough to copy an idea is a lower bar than correct code.

### T-F05: Whole-program behaviour is rarely recovered exactly from stripped-down native binaries in an automated pipeline
- Claim: The best decompiler and repair-LLM pair reached 22.3% exact-or-partial program-level behaviour match and 1.2% exact output match.
- Conditions: DeBench: 240 small test functions in 8 source files (C and C++), 640 binaries, 5 decompilers, 3 repair LLMs, fixed budget of 50 repair iterations. Differences between decompilers (20x) were much larger than between LLMs (1.6x). May 2026, preprint.
- Source: T03 (abstract), T14
- Evidence: E2
- Use: Full automatic rebuild of native code was unreliable in this setup. It says nothing about a person who works on one feature with an agent.

### T-F06: LLMs failed on combined control-flow and instruction obfuscation at assembly level
- Claim: Resistance in this study: bogus control flow low, control-flow flattening moderate, instruction substitution and the combination high. All tested models failed on the combination.
- Conditions: One known C program obfuscated with Obfuscator-LLVM, raw assembly, commercial models as of March 2025, without tool support. The paper's abstract says seven models, its method section names eight. Results may not hold for newer models or agents with tools.
- Source: T09, T16
- Evidence: E2
- Use: Layered obfuscation raised the cost in this test; a single weak transform did not. Do not read it as a guarantee.

### T-F07: LLMs simplify obfuscated JavaScript well but often break it
- Claim: On a large JavaScript deobfuscation benchmark, LLMs were better than baseline tools at simplifying code and worse at keeping syntax and execution correct.
- Conditions: JsDeObsBench, including renaming and structural transforms; GPT-4o, Mixtral, Llama, DeepSeek-Coder. The full text was not read (local tooling could not open the file). June 2025.
- Source: T10 (abstract)
- Evidence: E2
- Use: Minified or obfuscated JavaScript, as in Web builds' loader code, does not stop an LLM from explaining it.

### T-F08: Code models generate simple visual games with limited success
- Claim: In V-GameGym the best model (GPT-5) scored 45.0 points; dynamic gameplay and visual understanding were named limits.
- Conditions: 2,219 Pygame samples, 70 models, scores given by LLM judges. It measures generation from task descriptions, not cloning a given commercial game. September 2025.
- Source: T12, T18
- Evidence: E2
- Use: A score, not a success rate. It does not measure how close a clone gets to an original.

### T-F09: Coding agents do not yet build complete games reliably
- Claim: The strongest agent scored 41.46% and most scored below 40%. Agents often implemented recognisable mechanics but lacked content, visual feedback and coherent presentation.
- Conditions: GameCraft-Bench: 140 Godot tasks, 15 game families, natural-language specifications, replayed interactions and multimodal judging. Godot, not Unity. June 2026.
- Source: T13 (abstract), T19
- Evidence: E2
- Use: Mechanics are the cheap part to imitate; content, polish and live service are harder. This will change with newer models.

### T-F10: A neural model can imitate one game's play after training on recordings of that game
- Claim: GameNGen, trained on DOOM play, ran at 20 frames per second on one TPU and tracked state such as health, ammo and doors. Raters barely did better than chance on short clips.
- Conditions: The training data came from an agent playing the actual game. The model sees a little over 3 seconds of history. The authors call it not an exact simulation and could often tell it apart after a few seconds. It produces frames, not code, assets or server logic.
- Source: T04, T32 (abstract, limitations)
- Evidence: E2
- Use: Video models do not recover your source or assets. Do not treat them as the main copying risk.

### T-F11: Game video models generate and control game-like footage, not game projects
- Claim: GameGen-X generates open-world game video and lets inputs steer it, after training on over a million clips from over 150 games.
- Conditions: Output is video. Research model, December 2024. The abstract states no recovery of code, assets or rules.
- Source: T05
- Evidence: E2
- Use: Public footage can feed imitation of look and movement. It does not hand out the game's files.

### T-F12: OWASP treats resilience controls as added defence, not as a fix
- Claim: Obfuscation, anti-debugging, anti-tampering and RASP can increase resilience. Their absence is not a vulnerability by itself. They must not replace proper security architecture, which must rest on sound design, strong cryptography and server-side validation.
- Conditions: Written for mobile apps. The last sentences appear in the section on apps with transparency needs. OWASP names theft of algorithms, trade secrets and models, and fraud or cheating, as risks they can help mitigate.
- Source: T02 (introduction, business and transparency perspectives)
- Evidence: E1
- Use: Fix design first (server authority, no secrets in the client), then add hardening according to the threat model.

### T-F13: The MASVS resilience controls name four goals
- Claim: MASVS-RESILIENCE-1 platform integrity, -2 anti-tampering, -3 anti-static analysis, -4 anti-dynamic analysis.
- Conditions: Mobile apps. OWASP also warns of false positives across Android variants and of platform lock-in with attestation services.
- Source: T02 (controls table, platform lock-in)
- Evidence: E1
- Use: Use the four as a checklist of what a hardening product claims to cover.

### T-F14: Protection that fails once its method is known is a listed weakness
- Claim: CWE-656 is reliance on a protection whose strength depends heavily on obscurity, so that knowing the algorithm or key data defeats it. CWE allows obscurity as one small part of defence.
- Conditions: General software weakness entry.
- Source: T06 (description, notes)
- Evidence: E1
- Use: Embedded keys, custom encryption of assets and renaming are delay, not protection.

### T-F15: A server must not rely on the client to enforce protection of the server
- Claim: CWE-602 is a server relying on the client to implement a protection meant to protect the server.
- Conditions: Client-server products. Offline games have no server to move checks to.
- Source: T07 (description)
- Evidence: E1
- Use: Entitlements, currency, scores and unreleased content gates belong on the server.

### T-F16: A published demo was cloned with AI on a live stream
- Claim: A streamer who had played a developer's public demo then had AI make a copy of it on stream. The developer said game ideas cannot be copyrighted.
- Conditions: Material got out through the public demo and its play. The article says no clone game had been released. PC Gamer, 22 December 2026.
- Source: T29
- Evidence: E2 (press report)
- Use: A demo publishes your core loop. Show only what you can afford to see copied.

### T-F17: A released Steam game was copied and sold on consoles under another name
- Claim: The developer of a Backrooms game said a company ripped the Steam game and sold it on PlayStation, Xbox and Switch.
- Conditions: Material: the publicly sold PC build (developer's account). Removal went through DMCA; at the time of the article it was still on Switch. PC Gamer, 27 February 2025.
- Source: T30
- Evidence: E2 (press report)
- Use: Store reviews may not stop repackaged copies. Keep dated proof of authorship and watch other stores.

### T-F18: A full pre-release build of a large game leaked online
- Claim: A build of Space Marine 2 appeared online about two months before release. The studio confirmed it and called it old and unfinished.
- Conditions: PC Gamer article on the statement. How the build got out is not stated there. 2024.
- Source: T26
- Evidence: E2 (press report, company statement)
- Use: Old builds stay dangerous. Expire test builds and limit what they contain.

### T-F19: A build leaked shortly before an early access launch, reportedly through a reviewer
- Claim: Unknown Worlds confirmed that unofficial builds of Subnautica 2 circulated before launch.
- Conditions: The reviewer path is reported as "seemingly", not confirmed by the studio. 2026.
- Source: T27
- Evidence: E2 (press report)
- Use: Treat every external copy, review copies included, as able to leak.

### T-F20: A contractor was accused of reusing one client's game code for another
- Claim: Bethesda alleged that Warner's Westworld mobile game was built by Behaviour Interactive on Fallout Shelter code, citing a bug that had appeared in early Fallout Shelter builds.
- Conditions: Allegation in a 2018 lawsuit, not a ruling. Outcome not read. Path: the developer who had worked with the code.
- Source: T23
- Evidence: E2 (press report of a filing)
- Use: Contracts and repository access for external developers are part of code protection.

### T-F21: Large publishers have gone to court over mobile clones built from what players can see
- Claim: Ubisoft sued Apple and Google over Area F2 as a near copy of Rainbow Six Siege (2020). Krafton sued Apple, Google and Garena over Free Fire copying PUBG (2022).
- Conditions: Allegations; Garena called the claims groundless. No leaked code or files are alleged in the articles read. Outcomes not read.
- Source: T22, T21
- Evidence: E2 (press)
- Use: Gameplay and screen design can be copied without touching your files. Code and asset protection does not address it; legal and product measures do.

## Open
- Evaluations of LLM recovery from obfuscated .NET IL or IL2CPP output: web search found none. Own small test: O-F38 in [obfuscation-products](obfuscation-products.md).
- Evaluation of screenshot or gameplay video to a working clone of a given game: none found. V-GameGym and GameCraft-Bench measure generation from specifications or samples.
- A repackaged Unity APK case: the Unity Discussions thread found by search refused automated fetch (403), so it is not used.
- How Space Marine 2's build left the company: not stated in the article read.
- Independent measurement of what REA recovers from a Unity player: none read.
