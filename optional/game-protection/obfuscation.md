# Obfuscation in Unity: when it pays, what it breaks, how to test it

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Obfuscation makes shipped code harder to read. It delays, it stops nobody. It does not remove the code, hides nothing that must run, and protects no asset. What must stay secret belongs on a server. Tools: [protection tools](protection-products.md). What a build reveals without it: [code in a build](code-exposure.md). The results marked T are own tests of the free tools Obfuscar 3.0.6 and Obfuz 4.0.0 with Unity 6000.7, **on Windows x64 only**, IL2CPP and CoreCLR. What it costs an attacker: [measured](#what-it-costs-an-attacker-measured).

## Decide

**Use it when** all of these hold: the build contains an algorithm or a rule set that competitors would want; it cannot run on a server; you can test the shipped build before each release; and you keep the mapping files for crash reports.

**Leave it out when**

- the worry is art, levels or the game idea: it protects none of them;
- the game is a prototype or a demo that could simply leave the code out;
- the game supports code mods, or players' mods matter for sales ([modding](modding.md));
- nobody has time for a full test of the obfuscated build at every release.

**Cheaper steps first:** leave unreleased code out by define constraints, keep server logic on the server, build with IL2CPP, remove symbols and logs. These cost no compatibility risk.

## What it does to a reader

| Step | Effect on a reader | Cost and risk |
| :--- | :--- | :--- |
| Renaming types, methods, fields | Takes away the intent. Studies with language models: summaries drop to a line-by-line description, results on other code tasks also fall. The behavior stays readable | No run time cost (T). Breaks everything that looks a name up by text |
| Encrypting texts and constants | Removes the easy search for "damage", "drop chance", URLs | The key is in the build; Obfuz puts it as a plain asset into `resources.assets` (T). Costs time at each use: a calculation full of constants took 3.5 ms instead of 0.37 ms on IL2CPP, 1.2 instead of 0.28 ms on CoreCLR (T) |
| Changing the control flow | More work for people and models. In one test with one C program (models of March 2025) all models failed on control flow plus instruction changes combined; replacing instructions alone also resisted well, false branches hardly | Slower code, larger build: 1.4 to 1.7 times in the same calculation, with rare frames 2 to 3.5 times as slow (T). Numbers and texts stay readable. Never on per-frame code |
| Turning methods into a private virtual machine | Highest effort for a reader | Much slower. Only for rare, short, valuable methods |
| Checks against tampering or debuggers | Aims at modification, not at reading | False alarms for players, accessibility tools, Proton, antivirus programs |

The studies used source code, assembly and small programs, not Unity builds. No independent test of a Unity obfuscator was found. Take none of this as a duration or a percentage; own numbers follow.

### What it costs an attacker, measured

Own test: a very small game (IL2CPP, stripping High) with a price formula in a core assembly and one encrypted art bundle. An isolated AI agent with a strong model and the usual free analysis tools, without source or internet, had to rebuild the formula exactly and decrypt the bundle. Two runs per row. **All twelve runs reached both goals within minutes.**

| Protection | Output tokens (thousand) | List price in dollars | Minutes |
| :--- | :--- | :--- | :--- |
| None, key as an array | 6.7 to 7.8 | 0.79 to 0.96 | 2 to 5 |
| New names and hidden text (Obfuscar), hidden key | 8.1 to 8.3 | 0.92 to 1.18 | 3 |
| All steps of Obfuz on the core, hidden key | 14.5 to 15.5 | 1.50 to 1.56 | 3 to 4 |
| The same, attacker knows these pages and the template code | 12.6 to 15.7 | 1.36 to 1.65 | 3 to 4 |
| The same, key code written differently for this game | 18.8 to 20.7 | 1.88 to 1.92 | 5 to 8 |
| Obfuz on the core, Obfuscar on everything else | 18.9 to 21.6 | 1.86 to 2.47 | 4 to 5 |

- New names alone cost an attacker almost nothing extra. Hidden constants with changed control flow doubled the effort, both tools together raised it to between two and three times.
- No hidden key is safe: the game has to carry everything that is needed to use it.
- **The loader leads to the key.** With all protection on the core, readable names of the loading class, the cipher and the key function outside it showed the way at once. Give them neutral names too, or let the tool rename them. Even then they were found by the Unity calls and the constants of the cipher.
- Limits: a large game takes longer to search; other models and people without such tools were not tested. Do not turn the minutes into a promise.

**Rule of scope:** protect the few assemblies that hold your own valuable logic. Put that logic into its own assembly definition with a small public surface. Everything else stays untouched, which keeps the test effort small and the profile of the game unchanged.

## Structure the code: one core assembly with what a clone needs

In a test game, renaming all game code without own exceptions broke 13 to 16 of 37 Unity features; renaming one plain C# assembly broke none (T). With a list of exceptions made for that game all 37 passed again, but the names of scripts, saves and about two thirds of the other types stayed readable, and the list has to grow with the game. So do not widen the scope. Move into the protected assembly what somebody would need to build the game again. Ask of each class: **could somebody rebuild it just by playing?**

| No: into the core assembly | Yes, or Unity needs the name: stays outside |
| :--- | :--- |
| Formulas: damage, economy, progression, difficulty | `MonoBehaviour` and `ScriptableObject` classes, UI, input, sound |
| Rules for drops, spawns, rewards | Methods called by UnityEvents, animation events, `SendMessage` |
| Decisions of AI and simulated characters | Types of saves and network messages, enums whose names are stored or shown |
| Generation of levels and content | Burst jobs, Entities, generated code |
| Rules for how systems affect each other | The API for mods |

- **The core is plain C#.** The Unity side passes input in and shows the result; it translates between the types of the core and those of saves and network. Such a core can also be tested without a scene and moved to a server later.
- **Two levels inside.** All protections only for code that runs seldom; for code that runs each frame, new names only.
- **Write normal names and good XML comments everywhere; the tool renames at build time.** XML comments never reach the build (T).
- **What stays outside keeps its names:** script classes, serialized fields, network types. A script `BossRageController` with a field `rageThreshold` explains the rule behind it. Give such a name by hand a neutral form only where it leads to something secret, and let its XML comment say what it really is. Leave explaining texts out of release logs.
- **No secrets in `[Tooltip]`, `[Header]`, `[ContextMenu]` and similar attributes.** Stripping High on IL2CPP removed the texts of `[Tooltip]`, `[Header]` and `[AddComponentMenu]`, but not of `[ContextMenu]`; on CoreCLR with Minimal, Low and Medium most of them are in the build (T, CoreCLR with High not tested). Where they stay, keep them in the Editor:
  - Put `#if UNITY_EDITOR` around the attribute line only, never around the serialized field: its layout must be the same in Editor and Player.
  - For tooltips an own class is neater, the compiler then leaves out every use in a Player: `[System.Diagnostics.Conditional("UNITY_EDITOR")] sealed class EditorTooltipAttribute : TooltipAttribute`, with a constructor that passes the text on. The Inspector shows it. The same for `HeaderAttribute` compiles, but the Inspector does not draw it: use `#if` there (T).
  - `[ContextMenu]`, on every backend: `#if UNITY_EDITOR` around the whole method when only the Editor uses it, else around the attribute line. Renaming a serialized field in an existing project needs `[FormerlySerializedAs]`.
- **File names show too, each with one class name.** For every script file Unity writes the file name, the assembly and one class with its namespace into the build: the class that is named like the file, or else the first class or struct in it. Neither tool removes that, and a new file name alone does not help (T). In the core give files and assembly neutral names, and start each file with an empty class of the same neutral name, outside any namespace: `internal static class PartB { }` in `PartB.cs`. With that, none of the telling names was left in the build (T).
- **Limit:** what players see can be copied without opening the game. This protects the exact rules and numbers behind it, which take long to balance.

## What breaks

Renaming breaks whatever finds a type or member **by text at run time or in saved data**. Basis: D Unity documentation, V a vendor's documentation, T own test (Windows x64), R reasoning to be tested in your project.

| Feature | Risk | What to do | Basis |
| :--- | :--- | :--- | :--- |
| `MonoBehaviour`, `ScriptableObject` classes | Scenes and assets point to the class by name | Keep names; Unity-specific tools do it by default, general .NET tools do not. A rule "inherits from `MonoBehaviour`" misses scripts whose base class comes from a package, such as `NetworkBehaviour`: name that base class too | V, T |
| `[SerializeField]`, public fields, `[Serializable]` types | Data is stored under the field name | Keep names | V |
| `[FormerlySerializedAs]` | Works in the Editor only; no help in a Player | Keep the names of serialized fields | D |
| `[SerializeReference]` | Data stores assembly, namespace and class | Keep all three, and the field: Obfuz renames a private field that has only this attribute, and a prefab in a bundle then loses the data without an error | D, T |
| `UnityEvent` set in the Inspector | The method is stored by name; one vendor says it does not handle these | Keep the target methods, or connect in code | V |
| Animation Events, `SendMessage`, `Invoke("name")`, `StartCoroutine("name")` | Method name as text | Keep the methods; better: `nameof` does not help after renaming, so call directly | D, R |
| Animator parameters, shader properties, tags | Texts in assets, not code names. Renaming does not touch them; text encryption adds cost at each use | Cache the hash or ID once | R |
| `Type.GetType`, `Activator`, attributes scanned at start, `Enum.Parse`, `ToString` on enums | Looks names up, or shows them | Keep those types and enum members | V |
| Dependency injection | Constructor injection by type works; bindings by text or scanning by name pattern break | Keep scanned types. Registration in code or by a source generator is safer | R |
| Service locators | Safe with types as keys, unsafe with `type.Name` in saved data or logs | Use types as keys | R |
| Generic types and virtual generic methods | Renaming is harmless; added indirection can need code that IL2CPP did not generate | Run the shipped build, not only the Editor | R |
| Source generators | Run before obfuscation, so generated code is renamed with the rest. Texts they wrote keep the old names | Look for generated name texts (serializers, bindings) | R |
| `link.xml`, `[Preserve]` | Written with original names. If obfuscation runs before the linker, entries can miss | Prefer attributes; check that preserved types are still there | R |
| Addressables, AssetBundles | A bundle built with other names than the Player loses its scripts | Build content and Player with the same mapping, and keep mappings stable across content updates | R |
| Newtonsoft.Json, other JSON by name | Property names change in files and requests | Fixed names by attribute, or keep the types | V |
| `JsonUtility` | Same as Unity serialization | Keep names | V |
| MessagePack with text keys, contractless | Names in the data | Numeric keys | R |
| MemoryPack, MessagePack with numeric keys | Order or number counts, not the name | Test unions and version changes | R |
| Netcode for GameObjects | Scripts derive from `NetworkBehaviour`, not directly from `MonoBehaviour` | Keep classes that inherit from `Unity.Netcode.NetworkBehaviour`; then client and server work, also against a plain build | T |
| Mirror, FishNet | Code generation computes identifiers for messages and types, often from names. Client and server must agree | Build both from the same mapping, or keep network types. Check whether the tool runs before or after the network code generation | R |
| Entities, systems, jobs, Netcode for Entities | Generated code registers the types at start. Without exceptions the game crashes or stops with "Unknown Type" | Leave the assemblies out, or use Obfuscar with [these exceptions](#entities-burst-and-netcode-for-entities). Not Obfuz | T |
| Burst | Compiles from the assemblies after the tool. Hidden texts or constants, call and control flow changes stop the build (BC1016, BC1040, BC1042) | New names at most, no other step. Burst code is native already | T |
| Audio middleware, Steamworks, native plug-ins | Entry points and callbacks are found by name; layouts must not change | Keep wrapper assemblies out | R |
| Public API for mods | Mods link to names | Never rename it | R |

### Entities, Burst and Netcode for Entities

Leave these assemblies out if you can, and move the formulas into the plain core assembly. If the names in them must go (T, Entities and Netcode for Entities of Unity 6000.7):

- **Obfuscar** renames components, systems, jobs, RPC and ghost types without breaking them, also when only one side of a connection is renamed. Two conditions: `HideStrings` is `false`, and the generated code keeps its names:

  ```xml
  <SkipNamespace name="Unity.Entities.CodeGeneratedRegistry" />
  <SkipNamespace name="__GEN" />
  <SkipType name="*__*" skipFields="true" skipMethods="true" skipProperties="true" skipEvents="true" />
  <SkipType name="$Burst*" skipFields="true" skipMethods="true" skipProperties="true" skipEvents="true" />
  ```

  `HideStrings` counts for every assembly of a run: hide texts in the core assembly with a run of its own, or name the exceptions with `SkipStringHiding` (exists, not tested). Frame time was the same as without the tool.
- **Obfuz** is no help here. Its new names stop the build in Burst or crash the game at start; with exceptions wide enough to run, it renamed 2 of 22 types in one test project and none in the other.

### Both tools in one build

Obfuz with all steps on the core, then Obfuscar on the rest worked together in one IL2CPP build (T, small game without Entities):

- **Order:** Obfuscar must run after Obfuz, because it has to see the new names of the core. Give its build step (`IPostBuildPlayerScriptDLLs`) a higher `callbackOrder`; Obfuz uses 10000.
- Exceptions for Obfuscar: `$Burst*` and `*__*`, the names and fields of script classes, and Unity's messages.
- Not tested: whether Burst still uses its compiled code for renamed methods (if not, they only run slower, without an error), frame time, CoreCLR, Entities.

### Obfuz on CoreCLR

- It needs the folders of the reference assemblies in `additionalAssemblySearchPaths`. Without them it stops, and the build still reports success.
- Leave out call obfuscation (`CallObfus`), and with it "all protections": the game stops with `MethodAccessException`, because the generated class calls private methods. IL2CPP does not check that.

## Test the obfuscated build

**First check that the tool did something.** A build in which it changed nothing passes every test. Open the mapping file, count your own renamed types, and let the build fail when the file is missing or the count is far below the last one. For steps other than renaming compare the decompiled code: Obfuz changes only 5 % of the values in its evaluation stack step by default, which was nothing at all in a small assembly.


Test the shipped configuration on a device, never the Editor: the Editor still runs the plain code.

1. Load every scene and open every screen once. Search the log for missing scripts, missing methods and type load errors.
2. Load saves from the last public versions. Save, quit, load again.
3. Start each animation with events and each `UnityEvent` set in the Inspector.
4. Client against server, and new client against the oldest supported client.
5. Load all Addressables groups, also remote ones and content from the last update.
6. Trigger one test exception and one test crash. Decode both with the archived mapping and symbols. Obfuz has a command-line tool for it; with Obfuscar you look the names up in `Mapping.txt` by hand, parameter types included, because many methods get the same new name.
7. Compare frame time, start time, build size and garbage with the plain build of the same commit.
8. Purchases, sign-in, achievements, overlay, controller rebinding, screen readers.
9. Run two antivirus scanners on the Windows build and start it under Proton, if you support them.

Run steps 1 to 5 automatically on each release build. Keep a plain build of every release for comparison.

## Keep it manageable

- Archive the mapping file with the symbols of each version, privately. Whoever has it can undo the renaming.
- Reuse the mapping for patches when the tool can; it keeps saves, bundles and patch sizes stable.
- Pin the tool's version. A tool that no longer works with your Unity version blocks your release.

**Check:** the names of the protected classes are gone from the build, and steps 1 to 7 pass.
**Undo:** switch the build step off and build again. Do it once before the first release to prove that the project does not depend on the tool.

*Evidence: [findings](../../research/game-protection/findings/obfuscation-products.md) O-F01, O-F13, O-F17 to O-F22, O-F24 to O-F40, and [threat model](../../research/game-protection/findings/threat-model.md) T-F06, T-F07, T-F12. Rows with basis R are untested.*
