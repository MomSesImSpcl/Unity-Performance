# Protection tools: free tools, kinds of paid products, questions before you choose

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Read on 2026-12-25 from public pages; nothing was bought or requested. The two free tools were tested on Windows x64 with Unity 6000.7. Almost every statement is the maker's own. **For no tool was an independent test of its effect found** (own small test of the free ones: [obfuscation](obfuscation.md#what-it-costs-an-attacker-measured)), and none of the pages read describes how to remove the tool. Paid products are left unnamed on purpose. Decide first whether you need one: [obfuscation](obfuscation.md).

## Free tools with open source code

| Tool | State | Backends and platforms | Covers | Known limits |
| :--- | :--- | :--- | :--- | :--- |
| Obfuz | MIT, 4.0.0 of September 2026 | Made for Unity 2019 and later, Mono and IL2CPP, says all platforms and DOTS | Names, constants, control flow, calls, private virtual machine for methods, code watermark | Inspector `UnityEvent` methods and reflection need exclusions; start-up order with preloaded assets; documentation partly Chinese. Tested: works for plain C# and `MonoBehaviour` code on IL2CPP and CoreCLR; not for Entities and Burst; can fail while the build reports success; hiding constants is slow |
| Obfuscar | MIT, 3.0.6, December 2026 | General .NET tool, no statement on Unity found | Mainly names, texts | You write and test all Unity exclusions and the build step. Tested: works on IL2CPP and CoreCLR for plain C#, `MonoBehaviour` code, Netcode for GameObjects, Entities and Netcode for Entities. Numbers stay readable |

A general .NET tool works on assemblies before IL2CPP or in a Mono or CoreCLR player. It does not know Unity's name rules unless you write the exclusions.

## Kinds of paid products

| Kind | Covers | Fits | To know |
| :--- | :--- | :--- | :--- |
| Obfuscator made for Unity | Names, texts, further layers; knows Unity's serialization | One assembly with valuable logic | Renaming works on Mono, IL2CPP and CoreCLR; a further layer can be missing on IL2CPP. Reflection by text and old save data can break. Check that it is still sold and supported: one listing is marked as deprecated |
| General .NET obfuscator | Names, control flow, texts, method bodies, private virtual machine | Mono or CoreCLR on desktop | Replaced method bodies act on IL, and no statement on IL2CPP was found. A license can exclude build servers |
| Encryption of IL2CPP builds | The side that .NET obfuscators do not reach | IL2CPP | Ask for platforms and the effect on crash reports |
| Hardening for Android and iOS apps | Obfuscation, encryption, run time checks | Mobile games with purchases and a budget | On Android it covers the app layer; Unity's native library is a separate question |
| Hardening as a service | The same, added to the finished app | Teams without build engineering | You hand your build to a third party |
| Tamper protection by contract | Released PC games | Large PC releases whose sales depend on the first weeks | Affects players, offline use, support and preservation; protects the shop phase, not your source or art: [integrity and DRM](integrity.md) |
| Protectors for native programs | Native code | Not a Unity workflow | Antivirus alarms, platform rules |

## Not a protection

- **HybridCLR** loads assemblies into an IL2CPP game for hot updates. Those assemblies are readable .NET code again and need their own treatment.
- **Stripping and compression** make builds smaller. They hide nothing on purpose.

## Questions before you buy

Ask the vendor in writing, and test with your project:

1. Which Unity version and which backend does the current release support, and how fast did it follow the last two Unity versions?
2. Which steps still work with IL2CPP? Which skip Burst, Entities and network code generation?
3. Does it run on a build server, on which systems, under which license?
4. How are crash reports decoded, and does that work with your crash service?
5. What does each step cost at run time? Which can be limited to single classes?
6. What happens to your released game when the license ends or the vendor stops?
7. Does it add network access, drivers, services or permissions?
8. Is there a test by someone else?

A "no" or silence on 1, 4 or 6 rules a product out for a game that will be patched for years.

## Choosing

- No budget, a few valuable classes in a plain C# assembly: Obfuz or Obfuscar on that one assembly, names first. Both work on IL2CPP and CoreCLR without run time cost. Only Obfuz also hides numbers, and that only for code that runs seldom.
- No budget, names in Entities or Netcode for Entities code: Obfuscar, with exceptions for generated code: [obfuscation](obfuscation.md#entities-burst-and-netcode-for-entities).
- Mono or CoreCLR on desktop: changing to IL2CPP removes the readable assemblies from the build before any purchase. Check speed and mod support first.
- Mobile with purchases: server validation and platform integrity first ([integrity](integrity.md)), hardening after that.
- A large PC release: a contract product is a business decision about the first weeks, with an exit date agreed in advance.

**Check:** the test list in [obfuscation](obfuscation.md).
**Undo:** keep the tool as a separate build step, and prove once that a release without it works.

*Evidence: [findings](../../research/game-protection/findings/obfuscation-products.md) O-F01 to O-F34, class V unless noted there; missing numbers were entries that only described a paid product. The choices are reasoning.*
