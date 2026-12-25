# Obfuscation and hardening products
Read 2026-12-25. Source IDs: see ../sources.md.

One block per product. A field that is not listed was not stated on the pages read. Independent evidence: none found for any product below (one web search on obfuscation studies; none evaluates a named product). Removal steps: none of the pages read describes them.

## Findings
### O-F01: GuardingPearSoftware Obfuscator (Unity)
- Claim: Unity-specific obfuscator that runs inside the normal build. Renames identifiers, obfuscates strings, offers further layers, and takes MonoBehaviours, ScriptableObjects, serialization and reflection into account. A DoNotRename attribute keeps names.
- Conditions: Renaming: Mono, IL2CPP and CoreCLR, all Unity build targets. One protection scheme described on the overview page works on Mono and CoreCLR only, not IL2CPP. The vendor states renaming breaks string-based reflection and can break loading of data saved with old names.
- Source: C01 (description), O25 (rename guide)
- Evidence: V
- Use: Exclude reflected, serialized and RPC names before release; test loading of old saves.

### O-F02: Obfuscator Free and Obfuscator Pro on the Asset Store
- Claim: Both listings (version 2027) are current: Free released Dec 18 2026, Pro Dec 21 2026, latest version 2027.2.0, original Unity version 2022.3.62. Pro showed EUR 46 on sale from EUR 92, tax excluded.
- Conditions: Price as served on 2026-12-25; it varies by region and date. The publisher name was not in the text read, so the link to O-F01 is not confirmed.
- Source: O15, O16
- Evidence: V
- Use: Check the publisher and backend support on the listing before buying.

### O-F03: Asset Store listing 48919 is deprecated
- Claim: The listing at ID 48919 says it is no longer available for purchase and no longer supported by its publisher.
- Conditions: A third-party blog attributes that ID to Beebyte Obfuscator; the page text read does not name it. The Beebyte site was not reachable.
- Source: C07
- Evidence: E1 (store page)
- Use: Do not start a new project on it without confirming its state with the publisher's own notes.

### O-F04: Eazfuscator.NET
- Claim: Commercial .NET obfuscator with code virtualization. Single developer licence USD 399 (shown discounted to 339), site licence USD 1,699 (1,444); perpetual, with 1 year of support and upgrades; renewal USD 99 and 419.
- Conditions: Prices on 2026-12-25 during a sale. Its Unity and IL2CPP compatibility page was not found (404 and no search hit).
- Source: C09, O02
- Evidence: V
- Use: Do not assume Unity support; ask the vendor or test.

### O-F05: .NET Reactor
- Claim: Protector for .NET assemblies with NecroBit, virtualization and standard obfuscation; GUI, command line and IDE add-ins. The vendor says it supports .NET Framework and .NET 5 to 11, including Unity assemblies. From USD 249.
- Conditions: Version 7.7.5.0, 17 Dec 2026. No statement on IL2CPP or Burst read.
- Source: C11, O04
- Evidence: V
- Use: Protections that replace method bodies act on IL; verify any Unity use with an IL2CPP and a Mono build first.

### O-F06: Dotfuscator
- Claim: .NET obfuscator with renaming, control-flow obfuscation, string encryption, runtime checks and tamper detection.
- Conditions: The page read names .NET, C# and MAUI, not Unity. No price read (pricing URL 404).
- Source: C12
- Evidence: V
- Use: Not a Unity-specific choice on the evidence read.

### O-F07: Obfuscar
- Claim: Open source .NET obfuscator under MIT with basic features. Releases are current (3.0.6, December 2026).
- Conditions: Works on assemblies; no Unity statement read.
- Source: C13, O07
- Evidence: E1 (repository)
- Use: A free option for Mono-style assemblies if you write and test the Unity exclusions yourself.

### O-F08: Babel Obfuscator
- Claim: .NET obfuscator with renaming, control flow, string encryption, MSBuild task and CLI. A map file decodes stack traces. Ultimate adds NuGet, macOS and Linux build hosts and unattended CI.
- Conditions: Targets .NET 10, .NET Framework and .NET Standard; Unity not named in the text read. The single developer licence covers two Windows workstations and no build server. Price not read.
- Source: C19, C14
- Evidence: V
- Use: CI use needs the higher licence.

### O-F09: DexGuard
- Claim: Android hardening: obfuscation, encryption, virtualization, injected integrity checks and runtime protection; builds differ from each other. Integrates with Gradle.
- Conditions: Commercial; price not public on the page read. Unity not named there.
- Source: C03
- Evidence: V
- Use: Android layer only; it says nothing about other platforms.

### O-F10: iXGuard
- Claim: iOS hardening for native and cross-platform apps and SDKs, Unity named.
- Conditions: Commercial; price not public on the page read.
- Source: C04
- Evidence: V
- Use: Candidate for iOS Unity builds; test with your Unity version.

### O-F11: Appdome
- Claim: Service that adds mobile app security, including code obfuscation, to Android and iOS apps without code changes by the developer.
- Conditions: The front page read does not name Unity; price not read. Using a build service means handing your binary to a third party.
- Source: C15
- Evidence: V
- Use: Check data handling and lock-in before use.

### O-F12: Denuvo (Irdeto)
- Claim: Game protection against pre-release leaks, piracy and cheating, for PC, console and mobile, including leak tracing.
- Conditions: Vendor statements only; price not public; no Unity or back end detail on the pages read. A press report of the Subnautica 2 leak shows leaks still occur in general; it says nothing measured about this product.
- Source: C05, O19
- Evidence: V
- Use: A commercial option for larger releases, bought by contract.

### O-F13: Obfuz
- Claim: Open source (MIT) Unity obfuscator: symbol and constant obfuscation, control-flow flattening, call and expression obfuscation, random virtual machine, in-memory variable encryption, code watermark. Says it supports Unity 2019+, Tuanjie, all platforms, Mono and IL2CPP, DOTS and HybridCLR, with automatic handling of MonoBehaviour names.
- Conditions: Reflection is the case it says is not handled automatically. Releases: v3.1.0 October 2025, v4.0.0 September 2026. Documentation and README are Chinese first; an English README exists.
- Source: C20, O10, O14, O09
- Evidence: V
- Use: Free and source-available; the DOTS claim is untested here.

### O-F14: Mfuscator: IL2CPP Encryption
- Claim: Asset Store tool for IL2CPP builds (encryption), version 2.2.0, released Dec 10 2026, EUR 36.79 on sale from EUR 73.59.
- Conditions: Tax excluded; details of what it covers were not extracted.
- Source: O17
- Evidence: V
- Use: It targets the IL2CPP side that .NET obfuscators do not reach.

### O-F15: Native protectors VMProtect, Themida and Code Virtualizer
- Claim: Commercial native-code protection and virtualization tools exist; Oreans lists releases dated 2025 and 2026.
- Conditions: Product level only; no Unity statement read.
- Source: O20, O21
- Evidence: V
- Use: Not a Unity workflow; check platform rules and antivirus effects before considering one.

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

## Open
- Beebyte: current state, price and support. beebyte.co.uk gave no page; only the deprecated listing was read.
- Digital.ai (page 403), Promon (404), Verimatrix (404), Zimperium (product page read, nothing Unity-specific found): no usable rows.
- Burst and AOT statements: none found on the pages read, apart from Obfuz's DOTS claim.
- Mapping file formats and crash decoding, except Babel's map file.
- What breaks SendMessage, Animation Events, UnityEvent, JSON, DI, Addressables: only the vendor statement on reflection, serialized data and RPC names (O-F01) was read. The Unity pages were not checked for this.
- Independent evaluations of any product, and documented removal steps: none found.
- Unity's own obfuscation options: none read.
