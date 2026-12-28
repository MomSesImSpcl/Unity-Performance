# Obfuscation in Unity: when it pays, what it breaks, how to test it

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Obfuscation makes shipped code harder to read. It does not remove the code, hides nothing that must run, and protects no asset. Tools: [protection tools](protection-products.md). What a build reveals without it: [code in a build](code-exposure.md).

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
| Renaming types, methods, fields | Takes away the intent. Studies with language models: summaries drop to a line-by-line description, results on other code tasks also fall. The behavior stays readable | No run time cost, says a vendor. Breaks everything that looks a name up by text |
| Encrypting texts and constants | Removes the easy search for "damage", "drop chance", URLs | The key is in the build. Costs time where texts are used often |
| Changing the control flow | More work for people and models. In one test with one C program (models of March 2025) all models failed on control flow plus instruction changes combined; replacing instructions alone also resisted well, false branches hardly | Slower code, larger build. Never on per-frame code |
| Turning methods into a private virtual machine | Highest effort for a reader | Much slower. Only for rare, short, valuable methods |
| Checks against tampering or debuggers | Aims at modification, not at reading | False alarms for players, accessibility tools, Proton, antivirus programs |

The studies used source code, assembly and small programs, not Unity builds. No independent test of a Unity obfuscator was found. Take none of this as a duration or a percentage.

**Rule of scope:** protect the few assemblies that hold your own valuable logic. Put that logic into its own assembly definition with a small public surface. Everything else stays untouched, which keeps the test effort small and the profile of the game unchanged.

## Structure the code: one core assembly with what a clone needs

In a test game, renaming all game code broke 16 of 37 Unity features; renaming one plain C# assembly broke none (Unity 6000.7, IL2CPP, free tool Obfuz without own exceptions). So do not widen the scope. Move into the protected assembly what somebody would need to build the game again. Ask of each class: **could somebody rebuild it just by playing?**

| No: into the core assembly | Yes, or Unity needs the name: stays outside |
| :--- | :--- |
| Formulas: damage, economy, progression, difficulty | `MonoBehaviour` and `ScriptableObject` classes, UI, input, sound |
| Rules for drops, spawns, rewards | Methods called by UnityEvents, animation events, `SendMessage` |
| Decisions of AI and simulated characters | Types of saves and network messages, enums whose names are stored or shown |
| Generation of levels and content | Burst jobs, Entities, generated code |
| Rules for how systems affect each other | The API for mods |

- **The core is plain C#.** The Unity side passes input in and shows the result; it translates between the types of the core and those of saves and network. Such a core can also be tested without a scene and moved to a server later.
- **Two levels inside.** All protections only for code that runs seldom; for code that runs each frame, new names only.
- **What stays outside keeps its names.** A script `BossRageController` with a field `rageThreshold` explains the rule behind it. Give scripts next to the core neutral names, and leave explaining texts out of release logs. Renaming a serialized field in an existing project needs `[FormerlySerializedAs]`.
- **File names show too.** Unity writes the file name of every script into the build, and the class name with its namespace when a class is named like its file. No tool removes that. In the core give files, folder and assembly neutral names, and name no file after its class.
- **Limit:** what players see can be copied without opening the game. This protects the exact rules and numbers behind it, which take long to balance.

## What breaks

Renaming breaks whatever finds a type or member **by text at run time or in saved data**. Basis: D Unity documentation, V a vendor's documentation, R reasoning to be tested in your project.

| Feature | Risk | What to do | Basis |
| :--- | :--- | :--- | :--- |
| `MonoBehaviour`, `ScriptableObject` classes | Scenes and assets point to the class by name | Keep names; Unity-specific tools do it by default, general .NET tools do not | V |
| `[SerializeField]`, public fields, `[Serializable]` types | Data is stored under the field name | Keep names | V |
| `[FormerlySerializedAs]` | Works in the Editor only; no help in a Player | Keep the names of serialized fields | D |
| `[SerializeReference]` | Data stores assembly, namespace and class | Keep all three | D |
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
| Netcode for GameObjects, Mirror, FishNet, Netcode for Entities | Code generation computes identifiers for messages and types, often from names. Client and server must agree | Build both from the same mapping, or keep network types. Check whether the tool runs before or after the network code generation | R |
| Entities, systems, jobs | Code generation and type registration at start | Keep the assemblies out unless the vendor names support | R |
| Burst | Compiles from the assemblies. A vendor's virtual machine or text decryption is managed code and cannot run in a Burst job | Leave Burst assemblies out. Burst code is native already | R |
| Audio middleware, Steamworks, native plug-ins | Entry points and callbacks are found by name; layouts must not change | Keep wrapper assemblies out | R |
| Public API for mods | Mods link to names | Never rename it | R |

## Test the obfuscated build

Test the shipped configuration on a device, never the Editor: the Editor still runs the plain code.

1. Load every scene and open every screen once. Search the log for missing scripts, missing methods and type load errors.
2. Load saves from the last public versions. Save, quit, load again.
3. Start each animation with events and each `UnityEvent` set in the Inspector.
4. Client against server, and new client against the oldest supported client.
5. Load all Addressables groups, also remote ones and content from the last update.
6. Trigger one test exception and one test crash. Decode both with the archived mapping and symbols.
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

*Evidence: [findings](../../research/game-protection/findings/obfuscation-products.md) O-F01, O-F13, O-F17 to O-F22, O-F24, O-F25, O-F28, and [threat model](../../research/game-protection/findings/threat-model.md) T-F06, T-F07, T-F12. Rows with basis R are untested.*
