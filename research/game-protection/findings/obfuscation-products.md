# Obfuscation and hardening products
Read 2026-12-25. Source IDs: see ../sources.md.

One block per product or kind of product. Paid products are left unnamed on purpose; O-F02, O-F04, O-F06 and O-F10 only described one and are gone. A field that is not listed was not stated on the pages read. Independent evidence: none found for any product below (one web search on obfuscation studies; none evaluates a named product). Removal steps: none of the pages read describes them.

## Findings
### O-F01: An obfuscator made for Unity renames on all three backends
- Claim: It runs inside the normal build, renames identifiers, obfuscates strings and takes MonoBehaviours, ScriptableObjects, serialization and reflection into account. An attribute keeps names.
- Conditions: Renaming: Mono, IL2CPP and CoreCLR, all Unity build targets. One further scheme works on Mono and CoreCLR only. The vendor states that renaming breaks string-based reflection and can break loading of data saved with old names.
- Source: C01, O25 (paid product, name and link left out)
- Evidence: V
- Use: Exclude reflected, serialized and RPC names before release; test loading of old saves.

### O-F03: A store listing of an obfuscator can be deprecated
- Claim: One listing says that it is no longer for sale and no longer supported by its publisher.
- Conditions: One listing, read on 2026-12-25.
- Source: C07 (paid product, name and link left out)
- Evidence: E1 (store page)
- Use: Check that a tool is still sold and supported before a project depends on it.

### O-F05: A general .NET protector that names Unity says nothing about IL2CPP
- Claim: It replaces method bodies and virtualizes methods; the vendor names Unity assemblies.
- Conditions: No statement on IL2CPP or Burst read.
- Source: C11, O04 (paid product, name and link left out)
- Evidence: V
- Use: Protections that replace method bodies act on IL; verify any Unity use with an IL2CPP and a Mono build first.

### O-F07: Obfuscar
- Claim: Open source .NET obfuscator under MIT with basic features. Releases are current (3.0.6, December 2026).
- Conditions: Works on assemblies; no Unity statement read.
- Source: C13, O07
- Evidence: E1 (repository)
- Use: A free option for Mono-style assemblies if you write and test the Unity exclusions yourself.

### O-F08: The license of a .NET obfuscator can exclude build servers
- Claim: The single developer license covers two Windows workstations and no build server; unattended runs need the highest edition. A map file decodes stack traces.
- Conditions: One vendor; Unity not named in the text read.
- Source: C14, C19 (paid product, name and link left out)
- Evidence: V
- Use: Read the license for build servers before you plan automatic builds.

### O-F09: Hardening for Android works on the app layer
- Claim: Obfuscation, encryption, virtualization, injected integrity checks and run time protection, built with Gradle; builds differ from each other. For iOS a similar product names Unity.
- Conditions: Two products of one vendor; Unity is not named for Android.
- Source: C03, C04 (paid product, name and link left out)
- Evidence: V
- Use: It says nothing about Unity's native library; ask, and test with your Unity version.

### O-F11: Hardening as a service works on the finished app
- Claim: A service adds mobile app security, code obfuscation included, to Android and iOS apps without code changes by the developer.
- Conditions: The page read does not name Unity. Using it means handing your binary to a third party.
- Source: C15 (paid product, name and link left out)
- Evidence: V
- Use: Check data handling and lock-in before use.

### O-F12: Tamper protection for large releases is bought by contract
- Claim: Vendor offers protection against pre-release leaks, piracy and cheating, for PC, console and mobile, including leak tracing.
- Conditions: Vendor statements only; price not public; no Unity or back end detail on the pages read.
- Source: C05, O19 (paid product, name and link left out)
- Evidence: V
- Use: A commercial option for larger releases.

### O-F13: Obfuz
- Claim: Open source (MIT) Unity obfuscator: symbol and constant obfuscation, control-flow flattening, call and expression obfuscation, random virtual machine, in-memory variable encryption, code watermark. Says it supports Unity 2019+, Tuanjie, all platforms, Mono and IL2CPP, DOTS and HybridCLR, with automatic handling of MonoBehaviour names.
- Conditions: Reflection is the case it says is not handled automatically. Releases: v3.1.0 October 2025, v4.0.0 September 2026. Documentation and README are Chinese first; an English README exists.
- Source: C20, O10, O14, O09
- Evidence: V
- Use: Free and source-available; the DOTS claim is untested here.

### O-F14: Encryption tools for IL2CPP builds exist
- Claim: A store tool encrypts IL2CPP builds.
- Conditions: Details of what it covers were not extracted.
- Source: O17 (paid product, name and link left out)
- Evidence: V
- Use: It targets the IL2CPP side that .NET obfuscators do not reach.

### O-F15: Protectors for native programs are no Unity workflow
- Claim: Commercial native-code protection and virtualization tools exist and are updated.
- Conditions: No Unity statement read.
- Source: O20, O21 (paid product, name and link left out)
- Evidence: V
- Use: Check platform rules and antivirus effects before considering one.

### O-F16: HybridCLR changes what code a Player can load
- Claim: HybridCLR (MIT) adds an interpreter to IL2CPP so that assemblies can be loaded dynamically.
- Conditions: A hot-update tool, not protection. Assemblies delivered this way are IL again.
- Source: C21
- Evidence: E1 (repository)
- Use: Hot-update assemblies need their own protection; IL2CPP does not cover them.

### O-F17: Renaming degrades what LLMs understand, but does not stop them
- Claim: Removing meaningful names severely degraded intent-level tasks such as summarising, where models fell back to line-by-line descriptions, and also reduced results on execution tasks.
- Conditions: Source-level benchmark (ClassEval-Obf), not decompiled Unity code. October 2025.
- Source: O31 (abstract)
- Evidence: E2
- Use: Renaming hides intent, which is what a copier wants; behaviour stays readable.

### O-F18: Control-flow flattening hurts LLMs in proportion to its complexity
- Claim: Performance under control-flow flattening fell in proportion to state-space complexity; misleading renaming also disrupted comprehension. Reasoning models failed in patterns close to humans'.
- Conditions: Five obfuscation tiers, several LLMs, building on a human study. 2026 preprint. No numbers in the abstract.
- Source: O32 (abstract)
- Evidence: E2
- Use: Stronger transforms cost more to read, for people and models alike.

### O-F19: What Obfuz keeps by itself in a Unity project
- Claim: It keeps type names and namespaces of MonoBehaviour, ScriptableObject and [Serializable] types, their serialized fields and public instance properties, item names of [Serializable] enums, and Unity's event methods. It does not handle UnityEvent callbacks set in the Inspector: those methods must be excluded by hand. Marking a type [Serializable] also keeps the names Newtonsoft.Json needs.
- Conditions: Documentation version 4.x. Exclusion by rule file or attribute.
- Source: OZ2 (Serialization), OZ4 (targets with symbol obfuscation disabled by default)
- Evidence: V
- Use: The list shows what any renaming tool must keep in Unity. A general .NET tool needs these exclusions written by hand.

### O-F20: Renaming breaks lookups by name, enum texts included
- Claim: The tool scans for risky calls and reports them: Enum.Parse, GetName, GetNames, ToString on renamed enums, and type lookups by name. It says it cannot decide whether reported code is really wrong.
- Conditions: Version 4.x.
- Source: OZ1 (FAQ), OZ3 (Reflection), OZ4
- Evidence: V
- Use: Read the reports; test at run time.

### O-F21: Every step except renaming costs run time, and start-up order can break
- Claim: The vendor says all passes except symbol obfuscation affect performance, by an amount that varies, and gives no figure. Obfuscated code must not be tested in the Editor. Scripts loaded through Preloaded Assets can run before the decryption is initialised and throw at start (reported on Unity 6000.2.6f2).
- Conditions: Version 4.x.
- Source: OZ1 (FAQ)
- Evidence: V
- Use: Limit costly passes to code outside the frame loop; test cold starts of the shipped build.

### O-F22: Stack traces need the mapping file
- Claim: Logs carry the renamed names. Obfuz has a command-line tool that restores a log from the symbol mapping file of the build.
- Conditions: .NET 8 tool; one mapping file per build line.
- Source: OZ6 (Deobfuscate Stack Trace)
- Evidence: V
- Use: Archive the mapping with the symbols of each release.

### O-F23: Unity features that store or look up names, from Unity's own documentation
- Claim: SendMessage takes a method name as text. FormerlySerializedAs works in the Editor only. A managed reference (SerializeReference) stores assembly, namespace and class, and has a missing type when one of them changes.
- Conditions: Unity 6000.7.
- Source: D73 (Scripting Reference: Component.SendMessage, FormerlySerializedAsAttribute, ManagedReferenceMissingType)
- Evidence: E1
- Use: Keep these names when renaming.

O-F24 to O-F40 are own tests of 2026-12-27 and 2026-12-28: Unity 6000.7.1f1, Windows x64 release players, IL2CPP with stripping High and CoreCLR with stripping Minimal. One small test game with 37 checks (scene references, serialization, UnityEvents, animation events, calls by text, enums, injection, JSON, MemoryPack, Burst, Entities, Addressables) and a host with a client in Netcode for GameObjects. Its valuable logic is a plain C# assembly of its own.

### O-F24: Renaming one plain C# assembly breaks nothing
- Claim: Obfuscar 3.0.6 on that assembly passes 37 of 37 checks on both backends, Obfuz 4.0.0 on IL2CPP too, with new names only and with all its protections. Multiplayer works, also against the plain build. The step takes 2 to 5 s per build.
- Conditions: Obfuz on CoreCLR needs the search paths of O-F26, then new names pass 37 of 37 and multiplayer too; all protections together fail there, see O-F33.
- Source: own test
- Evidence: E5
- Use: Limit the tool to one assembly.

### O-F25: Renaming all game code breaks 13 to 16 of 37 checks without own exceptions
- Claim: Obfuz (names only) passes 21 on IL2CPP. It breaks methods called by UnityEvents, animation events, `SendMessage`, `Invoke` and `StartCoroutine` by text, `Type.GetType` by text, enum texts, injection by name, old JSON saves, MemoryPack, and a prefab in a bundle whose private field has only `[SerializeReference]`. With all protections the build stops in the Burst compiler. Obfuscar with the usual Unity exceptions passes 23 on IL2CPP and 24 on CoreCLR; it also breaks Entities, `RuntimeInitializeOnLoadMethod` and multiplayer.
- Conditions: Without an exception list made for the game. With one: O-F29.
- Source: own test
- Evidence: E5
- Use: The list of what to keep in obfuscation.md.

### O-F26: Obfuz can fail without stopping the build
- Claim: With a missing rule file, or on CoreCLR with its default settings ("Assembly netstandard not found"), the log says "Obfuscation failed." and the build still reports success. The game works and is unprotected.
- Conditions: Obfuz 4.0.0. On CoreCLR it works once `additionalAssemblySearchPaths` lists the folders of all reference assemblies, `BCLExtensions`, `NetStandard` and the shared .NET runtime of the editor.
- Source: own test
- Evidence: E4
- Use: Let the build fail when that line or no mapping file appears.

### O-F27: What a reader still finds
- Claim: In the protected assembly no name of a type, method or field is left with either tool. Nine secret values (eight numbers, one text) in the decompiled IL2CPP code: 9 without protection, 9 with new names by Obfuz, 8 with Obfuscar, which hides the text only, 0 with all protections of Obfuz. Names of MonoBehaviours, ScriptableObjects and `[Serializable]` classes stay with both tools, also when all game code is renamed.
- Conditions: Searched as plain values. Whether somebody can compute them back was not tested.
- Source: own test
- Evidence: E5
- Use: Neutral names for scripts, numbers behind the stronger protections.

### O-F28: Unity stores the names of script files
- Claim: `globalgamemanagers.assets` holds an entry for the script files of the game, plain C# files included: the file name, the name of the assembly, and one class name with its namespace. It is the class with the same name as the file, or else the first class or struct in the file (an enum before it was skipped). Neither tool changes them. Seen in six files of four projects. After renaming three files of the protected assembly their first classes still stood there; after an empty class with the name of the file was put at the top of each, only that name did, and none of six searched names was left anywhere in three obfuscated builds.
- Conditions: Both backends; the empty class on IL2CPP only. An earlier version of this finding said that only the file name is stored when no class matches; that was wrong.
- Source: own test
- Evidence: E5
- Use: Neutral names for files and assembly, and an empty class named like the file, in the protected assembly.

### O-F29: With an exception list, renaming all game code breaks nothing
- Claim: Both tools pass 37 of 37 checks on both backends, and host and client work with each other and with the plain build. Obfuscar first broke multiplayer: `typeinherits='UnityEngine.MonoBehaviour'` did not match a script that derives from `NetworkBehaviour`, so the script was renamed. One rule with `typeinherits='Unity.Netcode.NetworkBehaviour'` repaired it. The step takes 2.4 to 3.7 s.
- Conditions: Exception list written for this game. Still readable outside the valuable assembly: all scripts, ScriptableObjects and `[Serializable]` classes, 21 of 29 other types with Obfuscar and 19 of 29 with Obfuz.
- Source: own test
- Evidence: E5
- Use: Possible, but little is gained for a list that has to grow with the game.

### O-F30: Entities and Burst: Obfuscar works with exceptions, Obfuz does not
- Claim: 21 checks (systems, jobs, a generic job, shared, buffer and enableable components, a baked subscene with a prefab, blob data, a function pointer). Obfuscar renamed all 22 own types and passes 21 of 21 on both backends if the generated registry, `__GEN`, `*__*` and `$Burst*` keep their names. Without these exceptions: 2 of 21 on CoreCLR ("must be registered with the TypeManager"), a crash on IL2CPP. With `HideStrings` the build stops with BC1016 (seen in the project of O-F31). Obfuz: new names stop the build, because Burst does not find a renamed type that is an argument of a generic job; constants stop it with BC1042, calls and control flow with BC1040. With exceptions wide enough to build it passes 21 of 21, but only 2 of the 22 types have a new name. Its expression step passes too, but changed only a few places, because the tool leaves methods with `[BurstCompile]` alone.
- Conditions: One small test project (Entities 6.7.0, 120 lines of logic). Frame time of a job over 200,000 entities: 2.17 ms on IL2CPP and 2.16 on CoreCLR plain, 2.17 on both with Obfuscar.
- Source: own test
- Evidence: E5
- Use: The section on Entities in obfuscation.md.

### O-F31: Netcode for Entities: the same picture
- Claim: 9 checks (connection, RPC both ways, ghost with fields, buffer and enableable component, input event, prediction). Obfuscar with the exceptions of O-F30 renamed 17 own types, RPC and ghost types included, and passes all on both backends, also against the plain build in both directions. Without the exceptions there is no result, or `InvalidRpc` against the plain build. Obfuz stops the build in a generated input helper; with `*_Generated_*` left out it builds and crashes at start on both backends; with wider exceptions it runs, but none of the own types has a new name.
- Conditions: Netcode for Entities 7.2.0, Entities 6.7.0, client and server on one machine. Not explained: an unprotected IL2CPP server with an unprotected CoreCLR client failed once in five runs.
- Source: own test
- Evidence: E5
- Use: The section on Entities in obfuscation.md.

### O-F32: What each protection costs and hides
- Claim: Calculation of 0.37 ms per frame on IL2CPP and 0.28 ms on CoreCLR, median. New names with either tool: no difference. Obfuz, one step at a time, IL2CPP and CoreCLR: expressions 0.48 and 0.22 ms, control flow 0.53 and 0.47 ms (95th percentile 1.23 and 1.11 against 0.60 and 0.32), calls 0.66 ms and broken, constants 3.50 and 1.23 ms, all together 4.23 ms and broken. Garbage and start time do not change. Of nine secret values in the decompiled code, constants leave 0 on IL2CPP and 1 on CoreCLR; every other single step leaves 8 or 9.
- Conditions: The code is full of constants, so this is an unfavorable case for that step. The evaluation stack step cannot be judged: at its default of 5 % it changed nothing in this assembly.
- Source: own test, several processes per build in mixed order, processor load below 13 % before and after
- Evidence: E5
- Use: Hide constants only in code that runs seldom.

### O-F33: Call obfuscation fails on CoreCLR
- Claim: `MethodAccessException`: the generated proxy class calls a private method. The game hangs at that point, also with all protections switched on. The same build settings pass 37 of 37 on IL2CPP.
- Conditions: Obfuz 4.0.0.
- Source: own test
- Evidence: E4
- Use: Leave that step out on CoreCLR.

### O-F34: Decoding an exception
- Claim: Obfuz's command-line tool turned a log back into the original names with the mapping file. Obfuscar has no tool; `Mapping.txt` has to be read by hand, with the parameter types, because one new name stands for many methods. With `KeepPublicApi` public names stay readable in the log.
- Conditions: One managed exception per tool.
- Source: own test
- Evidence: E4
- Use: Archive the mapping file with each release.

### O-F35: XML comments are not in the build, class names are
- Claim: In a second test game 0 of 51 `<summary>` texts were found in the assemblies or in `global-metadata.dat`, but 15 of 23 class names. In the test game of this page: 0 of 2 summary texts of the valuable assembly, its class name is there.
- Conditions: Builds without obfuscation, IL2CPP and CoreCLR.
- Source: own test, text search
- Evidence: E5
- Use: Comment freely; put the meaning into the comment when a name has to be neutral.

### O-F36: Texts of inspector attributes depend on the stripping level
- Claim: Searched for the texts that stand in the source of Unity's own packages in the build. IL2CPP with stripping High: 1 of 92 `[Tooltip]` texts (a single common word that also stands elsewhere) and 0 of 17 `[AddComponentMenu]` texts; the classes `TooltipAttribute`, `HeaderAttribute`, `RangeAttribute` and `AddComponentMenu` are gone, already in the assemblies that the linker hands to IL2CPP. The text of a `[ContextMenu]` is still there. CoreCLR: 88 of 92 tooltips with Minimal and Low, 77 with Medium.
- Conditions: Not tested: CoreCLR with High, IL2CPP below High. The missing tooltips on CoreCLR can belong to code that was not compiled or was stripped.
- Source: own test, text search
- Evidence: E5
- Use: No secrets in these texts.

### O-F37: Inspector texts can be kept out of the Player
- Claim: `#if UNITY_EDITOR` around the attribute line, and an own class with `[Conditional("UNITY_EDITOR")]` that derives from `TooltipAttribute` or `HeaderAttribute`: in the assembly compiled for a CoreCLR Player none of the texts is left, and the class has the same serialized fields as without attributes. The same class with normal attributes holds all three texts (tooltip, header, context menu). In the Inspector the derived tooltip shows; the derived header is not drawn, because its drawer does not apply to derived classes.
- Conditions: Compiled for the Player and compared, not run in a Player. IL2CPP gets its input from the same compile step; not looked at there.
- Source: own test
- Evidence: E4
- Use: For CoreCLR, stripping below High, and `[ContextMenu]` everywhere.

### O-F38: A strong AI agent got through every protection in minutes
- Claim: Twelve isolated runs, two per protection, on a small own game. Each had to rebuild a price formula so that a program prints the exact total, and to decrypt an art bundle; both results were checked by program and by SHA-256. All twelve reached both goals. Output tokens and list price per run: no protection 7,769 and 6,734 (0.79 and 0.96 dollars); Obfuscar with a hidden key 8,335 and 8,095 (1.18 and 0.92); Obfuz with all steps on the core 14,526 and 15,485 (1.50 and 1.56); the same build with our pages and template code in the attacker's hands 15,712 and 12,568 (1.36 and 1.65); the same with key code written differently 18,803 and 20,670 (1.88 and 1.92); both tools together 21,615 and 18,901 (2.47 and 1.86). Time 2.2 to 8.1 minutes; the connection stalled in two runs, so tokens compare better.
- Conditions: 2026-12-28, model claude-opus-5-6 at effort high, free analysis tools, no source, no internet, commands checked for access outside the run folder. Windows x64, IL2CPP, stripping High. Two runs per row are too few for small differences. Knowing our pages gave no measurable help.
- Source: own test
- Evidence: E5
- Use: Obfuscation is a delay. Secrets belong on a server.

### O-F39: What gave the content away
- Claim: Obfuz ships its static key as a plain asset in `resources.assets`, and the decoder is in the game, so hidden constants could be read without understanding the code. The readable names of loader, cipher and key function outside the protected assembly led straight to the file key. The finished key of a file lies in memory while the file is open.
- Conditions: As O-F38. With the names gone too, the loader was found by its structure, the Unity calls and the standard constants of the cipher.
- Source: own test, logs of the runs
- Evidence: E5
- Use: Rename the loader too, and do not count on a hidden key.

### O-F40: Obfuz and Obfuscar work in one build
- Claim: Obfuz with all steps on the core, then Obfuscar on the loader and the game assembly: 10 of 10 checks pass, and the names of loader, cipher, key function and core and the secret text are gone from the shipped files. A script class keeps its name.
- Conditions: IL2CPP. Obfuscar ran at callback order 20000, after Obfuz at 10000. Not tested: whether Burst still uses its compiled code for the renamed cipher, frame time, CoreCLR, Entities.
- Source: own test
- Evidence: E4
- Use: The section on both tools in obfuscation.md.

## Open
- Anything outside Windows x64: none of the own tests ran on another platform.
- Four more vendors of app hardening: pages not readable or nothing about Unity in them.
- Burst and AOT statements: none found on the pages read, apart from Obfuz's DOTS claim.
- Mapping file formats and crash decoding, except the map file of O-F08.
- What breaks SendMessage, Animation Events, UnityEvent, JSON, DI, Addressables: only the vendor statement on reflection, serialized data and RPC names (O-F01) was read. The Unity pages were not checked for this.
- Independent evaluations of any product, and documented removal steps: none found.
- Unity's own obfuscation options: none read.
