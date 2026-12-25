# Protection products compared

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Read on 2026-12-25 from public pages only; nothing was bought, tested or requested. Almost every cell is the vendor's own statement. **For no product was an independent test of its effect found**, and none of the pages read describes how to remove the product. Prices change by date and region. Decide first whether you need one: [obfuscation](obfuscation.md).

## Tools that name Unity

| Product | State | Backends and platforms | Covers | Price seen | Known limits |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Obfuz | Open source (MIT), 4.0.0 of September 2026 | Unity 2019 and later, Mono and IL2CPP, says all platforms and DOTS | Names, constants, control flow, calls, private virtual machine for methods, code watermark | Free | Inspector `UnityEvent` methods and reflection need exclusions; start-up order with preloaded assets; no performance figures; documentation partly Chinese |
| GuardingPearSoftware Obfuscator | Documented, in development | Renaming on Mono, IL2CPP and CoreCLR, all build targets. One further scheme only on Mono and CoreCLR | Names, texts, further layers; knows Unity's serialization | See the store entry below | Vendor warns about reflection by text and old save data |
| Obfuscator Free and Pro (Asset Store) | 2027.2.0, December 2026 | Built for Unity 2022.3 and later | See its listing | Free; Pro 46 EUR on sale, 92 EUR regular, plus tax | Publisher was not in the text read; check it |
| Mfuscator (Asset Store) | 2.2.0, December 2026 | IL2CPP | Calls itself IL2CPP encryption | 36.79 EUR on sale, 73.59 EUR regular, plus tax | Coverage was not readable; ask for platforms and the effect on crash reports |
| iXGuard (Guardsquare) | Commercial, active | iOS; names Unity | Code hardening and run time checks | On request | iOS only |
| Beebyte Obfuscator | Listing 48919 is marked as deprecated; a third-party blog says it is this product. Vendor site not reachable | Not verified | Not verified | None | Do not start a project on it before the publisher confirms support |

## General .NET tools

They work on assemblies before IL2CPP or in a Mono or CoreCLR player. They do not know Unity's name rules unless you write the exclusions.

| Product | State | Unity statement | Covers | Price seen | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Obfuscar | Open source (MIT), 3.0.6, December 2026 | None found | Mainly names | Free | You write and test all Unity exclusions |
| .NET Reactor | 7.7.5, December 2026 | Names Unity assemblies | Names, method bodies, private virtual machine | From 249 USD | Replaced method bodies act on IL; no statement on IL2CPP found |
| Babel | Version 12 | None found | Names, control flow, texts; map file for stack traces | Not read | The developer license covers no build server; unattended CI needs the top edition |
| Eazfuscator.NET | Active | Its compatibility page was not found | Names, texts, virtualization | Developer 399 USD, site 1,699 USD, one year of updates | Ask about Unity before buying |
| Dotfuscator | Active | None found (.NET and MAUI named) | Names, control flow, texts, tamper checks | Not public on the pages read | No reason to prefer it for Unity |

## Mobile and native hardening, DRM

| Product | Covers | Fits | Unknown or against it |
| :--- | :--- | :--- | :--- |
| DexGuard (Guardsquare) | Android app layer: obfuscation, encryption, run time checks, built with Gradle | Android games with purchases and a budget | Unity's native library is a separate question: ask the vendor. Price on request |
| Appdome | Adds protection to finished Android and iOS apps as a service | Teams without build engineering | You hand your build to a third party. Unity support and price not read |
| Digital.ai Application Protection | Not readable (site refuses automated access) | – | Everything open |
| Denuvo Anti-Tamper | PC protection of released games, by contract | Large PC releases whose sales depend on the first weeks | Affects players, offline use, support and preservation; protects the shop phase, not your source or art: [integrity and DRM](integrity.md) |
| VMProtect, Themida and similar | Native programs | Not a Unity workflow | Antivirus alarms, platform rules, no Unity statement read |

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

- No budget, IL2CPP, a few valuable classes: try Obfuz on that one assembly, names first.
- Mono or CoreCLR on desktop: changing to IL2CPP removes the readable assemblies from the build before any purchase. Check speed and mod support first.
- Mobile with purchases: server validation and platform integrity first ([integrity](integrity.md)), hardening after that.
- A large PC release: a contract product is a business decision about the first weeks, with an exit date agreed in advance.

**Check:** the test list in [obfuscation](obfuscation.md).
**Undo:** keep the tool as a separate build step, and prove once that a release without it works.

*Evidence: [findings](../../research/game-protection/findings/obfuscation-products.md) O-F01 to O-F22, class V unless noted there. The choices are reasoning.*
