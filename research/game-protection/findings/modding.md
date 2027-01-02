# Modding and user content
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### M-F01: .NET has no supported in-process sandbox for untrusted assemblies
- Claim: Code Access Security is an unsupported legacy technology; its infrastructure exists only in .NET Framework 2.x to 4.x, gets no security fixes, and most CAS APIs are obsolete.
- Conditions: .NET. Applied to Unity's Mono and IL2CPP by reasoning (E0).
- Source: M07
- Evidence: E1
- Use: A C# mod DLL runs with the game's full rights. Treat loading one as running a stranger's program; say so to players or do not allow it.

### M-F02: IL2CPP compiles ahead of time and cannot emit code
- Claim: IL2CPP turns IL into C++ and native code at build time. AOT platforms cannot implement `System.Reflection.Emit`. Code that the build cannot see may be missing at run time.
- Conditions: Unity 6000.7. IL2CPP is required where JIT is not supported.
- Source: D73 (Manual: scripting-backends, scripting-restrictions)
- Evidence: E1
- Use: Managed mod DLLs are not a stock feature of IL2CPP builds. Choose data mods or an embedded interpreter. No page read states the Assembly.Load behaviour in so many words.

### M-F03: HybridCLR is a third-party runtime for loading assemblies under IL2CPP
- Claim: HybridCLR adds an interpreter to the IL2CPP runtime so assemblies can be loaded dynamically, for hot updates on all IL2CPP platforms.
- Conditions: Vendor's description (repository readme). Platform store rules on downloaded code were not checked.
- Source: C21
- Evidence: V
- Use: It enables code loading, it does not sandbox it (E0, with M-F01).

### M-F04: Stripping can remove the API mods would call
- Claim: At Medium and High stripping, public members are not automatically roots; `[Preserve]` or `link.xml` keeps them. At Low, public types and members of many assemblies stay.
- Source: D73 (Manual: managed-code-stripping-marking-rules)
- Evidence: E1
- Use: Put the mod API in its own assembly and preserve it.

### M-F05: An obfuscator must keep the public mod API names
- Claim: Obfuscar has a `KeepPublicApi` setting (and `HidePrivateApi`) that controls whether public items keep their names.
- Source: B04
- Evidence: E1
- Use: Exclude the SDK assembly from renaming, or existing mods stop loading (E0).

### M-F06: MoonSharp can remove dangerous Lua modules
- Claim: MoonSharp's docs say scripts from others raise a trust problem; `io`, `os` and file APIs should be made inaccessible, most easily with the `CoreModules` choice in the `Script` constructor. Trusted and untrusted work goes into separate `Script` objects.
- Conditions: Any host objects you expose to scripts widen what they can do (E0). No memory or CPU limit was found on the page.
- Source: M05
- Evidence: E1
- Use: Start from the most restricted preset and expose a small API by hand. Guard against endless loops yourself.

### M-F07: Lua binary chunks can crash the interpreter
- Claim: Lua does not check the consistency of code in binary chunks; malicious bytecode can crash the interpreter. `load` has a mode argument to accept text only (`"t"`).
- Conditions: Reference Lua 5.4; MoonSharp is a separate implementation.
- Source: M04
- Evidence: E1
- Use: Load mod scripts as text only and pass a restricted environment.

### M-F08: WebAssembly runtimes are built as sandboxes
- Claim: Wasmtime describes Wasm as sandboxed by design with memory isolation between instances, and offers ways to interrupt execution, for example to stop an infinite loop. A .NET embedding exists.
- Conditions: Whether wasmtime-dotnet runs on Unity, IL2CPP, consoles or mobile was not checked. Another runtime, WaaS, was tested in IL2CPP and CoreCLR players on Windows: [MOD1](../../findings/MOD1.md).
- Source: M06, M53, M10
- Evidence: E1
- Use: The strongest option read for untrusted mod code, at the cost of an integration to prove first.

### M-F09: Data-only mods avoid running mod code
- Claim: If mods are only data that your code parses and checks, no mod code runs.
- Conditions: The parser is then the attack surface; do not use deserializers that create arbitrary types.
- Source: reasoning from M-F01
- Evidence: E0
- Use: Default to data mods.

### M-F10: Steam Workshop items stay hidden until the creator accepts the legal agreement
- Claim: Sharing uses the ISteamUGC API. Items are hidden by default until the contributor agrees to the Steam Workshop Legal Agreement; the game should check `m_bUserNeedsToAcceptWorkshopLegalAgreement` and send the user there. Moderation interfaces exist.
- Source: M51, P09
- Evidence: E1
- Use: Build the agreement prompt into the upload flow. Read the agreement itself for rights in the content.

### M-F11: mod.io offers a Unity plugin and layered moderation
- Claim: The Unity plugin supports Unity 2021.3 and later. Submitted content first passes automated scanning with mod.io and platform rules; further moderation and reporting levels exist, across platforms.
- Conditions: Vendor description; price and terms not read.
- Source: M02, M52
- Evidence: V
- Use: An option for cross-platform mods. Scanning is not a sandbox.

### M-F12: Unity Asset Store assets may only ship embedded in your product
- Claim: The EULA licenses an asset to be distributed incorporated in a licensed product with substantial original content, not as a substantial portion of it. SDK assets must not be included at run time except as authorized. Monetizing assets in a product mainly meant for user-generated content needs authorization, and end users may not be enabled to sell or commercialize them.
- Conditions: EULA last updated 2024-12-04; restricted assets have own terms.
- Source: L26 (Appendix 1, 2.2)
- Evidence: E1
- Use: A mod kit must not hand out Asset Store source files. Give modders your own or placeholder assets; check each asset's licence.

### M-F13: Contractors need their own Asset Store licences
- Claim: A contractor working on a project needs their own licence to the asset, except for multi-entity tiers. Extension assets are per seat.
- Source: L26 (2.3, 2.4)
- Evidence: E1
- Use: Do not share a repository full of bought assets with contractors without licences.

## Open
- Ownership and licence of user content: Steam Workshop Legal Agreement and mod.io terms not read.
- MoonSharp resource limits and IL2CPP compatibility: not found on the sandbox page.
- Apple and Google rules on downloading executable scripts in mods: not read.
- BepInEx page (mod loaders): not used.
