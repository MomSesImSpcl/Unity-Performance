# Code exposure in shipped Players
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### C-F01: Three scripting back ends exist, and Mono is the default where it is available
- Claim: Mono compiles C# just in time. IL2CPP converts IL to C++ and compiles it ahead of time to native code. CoreCLR (experimental) compiles just in time. IL2CPP is supported on all platforms; platforms without Mono or CoreCLR are IL2CPP only. Where several exist, Mono is the default.
- Conditions: Unity 6000.7.
- Source: C50 (scripting backends comparison, platform support)
- Evidence: E1
- Use: Check the back end of every build profile; a desktop build is Mono unless someone changed it.

### C-F02: CoreCLR in 6000.7 is a desktop technical preview, not for production
- Claim: The manual marks CoreCLR as experimental, only for macOS, Windows and Linux build profiles, and not suitable for production use.
- Conditions: 6000.7.
- Source: C51 (introduction)
- Evidence: E1
- Use: Do not plan protection for a shipping game around CoreCLR yet.

### C-F03: CoreCLR Players use JIT, so managed code has to be present at run time
- Claim: CoreCLR uses JIT compilation to turn C# code into machine code at run time, and its troubleshooting section names managed assembly load failures in Players.
- Conditions: The page does not list the files of a CoreCLR build or say "managed DLLs are shipped". The conclusion is reasoning from the JIT statement and the troubleshooting text.
- Source: C51 (introduction, troubleshooting)
- Evidence: E0 (from C51)
- Use: Treat a CoreCLR Player like a Mono Player: assume the IL of your scripts is in the build.

### C-F04: IL2CPP ships native code, not your managed DLLs' IL as the code that runs
- Claim: IL2CPP converts IL to C++ and packages platform-specific native code. On Windows the script code is in GameAssembly.dll, on Linux in GameAssembly.so.
- Conditions: The Windows file list also names a SymbolMap, a list of managed function addresses and lengths used to resolve stack traces. The offline manual has no page on the metadata file IL2CPP keeps for names.
- Source: C52 (introduction), C53 (Windows IL2CPP build files), C54 (Linux build binaries)
- Evidence: E1
- Use: IL2CPP raises the bar compared with shipped IL. It does not make code secret (see the threat model on native decompilation).

### C-F05: An IL2CPP build writes a folder of debug data that must not be shipped
- Claim: <product>_BackUpThisFolder_ButDontShipItWithYourGame holds debug data, including PDB files and the C++ generated from your scripts. The manual says to back it up for every build and not to redistribute it.
- Conditions: Named on the Windows and Linux pages.
- Source: C53, C54
- Evidence: E1
- Use: Strip this folder in the packaging step, fail the upload if it is present, and archive it privately per version.

### C-F06: Managed stripping removes unused code; it is not obfuscation
- Claim: The Unity linker removes unreachable managed code at levels Disabled (Mono only, default there), Minimal (class libraries and UnityEngine only, the default with IL2CPP), Low, Medium and High.
- Conditions: From Low upwards user assemblies are searched too. Higher levels may need link.xml and can change reflection behaviour; High can break managed debugging of some methods. No page read says the linker renames anything.
- Source: C55 (levels), C56 (ManagedStrippingLevel)
- Evidence: E1
- Use: Raise the level to ship less code, with tests of every reflection path. Do not count it as hiding names.

### C-F07: MonoBehaviour and ScriptableObject types keep all members when marked
- Claim: When the linker marks a MonoBehaviour or ScriptableObject type, it marks all its members, at every level from Minimal to High.
- Conditions: 6000.7 marking rules.
- Source: C57 (dependency marking rules)
- Evidence: E1
- Use: Stripping removes little from component classes. Unused methods on them still ship, debug helpers included.

### C-F08: Preserve and link.xml keep code in the build
- Claim: The Preserve attribute and link.xml files under Assets mark roots that the linker does not remove.
- Conditions: link.xml cannot be inside a package. Broad entries keep more than needed.
- Source: C58 (root annotations)
- Evidence: E1
- Use: Preserve the narrowest types that reflection needs, not whole assemblies.

### C-F09: Method names always appear in IL2CPP stack traces; file and line data is an opt-in that ships a data file
- Claim: IL2CPP Stacktrace Information is MethodOnly or MethodFileLineNumber. The second makes Unity generate a data file from the debug symbols, ship it with the Player and read it at run time for C# line numbers.
- Conditions: Needs PDB files for the assemblies. Slightly larger build.
- Source: C59 (IL2CPP stack trace information), C60 (Il2CppStacktraceInformation)
- Evidence: E1
- Use: Release builds: MethodOnly. Resolve line numbers on your side with uploaded symbols instead.

### C-F10: Development Build adds diagnostic surface
- Claim: A Development Build includes the Profiler and assertions in managed assemblies. Script Debugging lets debuggers attach remotely. Deep Profiling records every function call. On Linux, Development Build also copies *.pdb and *_s.debug symbol files into the build directory.
- Conditions: Script debugging and Deep Profiling need Development Build. DEVELOPMENT_BUILD is defined in such Players.
- Source: C61 (Build Profiles reference), C62 (BuildOptions.AllowDebugging), C54, C63 (scripting symbol reference)
- Evidence: E1
- Use: Never hand a Development Build to outside testers. Make the release pipeline fail when the option is set.

### C-F11: Windows standalone has a switch that puts PDB files into the Player
- Claim: The build setting Copy PDB files includes program database files, which contain debugging information, in the built Player.
- Conditions: Windows standalone builds.
- Source: C64 (Copy PDB files)
- Evidence: E1
- Use: Keep it off for release and scan the output for *.pdb.

### C-F12: Debug.Log is not removed from release builds
- Claim: UnityEngine.Debug logging calls are not stripped from release builds and write to log files when called. They can be removed with #if or a Conditional attribute on your own wrapper, using a symbol defined only in development builds.
- Conditions: All platforms of the manual page.
- Source: C65 (excluding Debug code from non-development builds)
- Evidence: E1
- Use: Route logs through a conditional wrapper. Never log keys, tokens, internal URLs or unreleased names.

### C-F13: Stack trace logging can be set per log type
- Claim: Stack trace output can be None, ScriptOnly (default, managed frames) or Full (managed and native).
- Conditions: Set in Player Settings or by script.
- Source: C66 (stack trace logging)
- Evidence: E1
- Use: Release builds: None for normal logs; keep what crash reporting needs.

### C-F14: Scripting symbols and define constraints keep code out of a build
- Claim: Code under #if UNITY_EDITOR or a custom symbol is compiled only where the symbol is defined. Symbols can be set for the whole project, a platform or a Build Profile. An assembly definition's Define Constraints decide whether the whole assembly is compiled and included.
- Conditions: DEVELOPMENT_BUILD only reflects the Development Build option.
- Source: C67 (custom scripting symbols), C68 (assembly definition includes), C63
- Evidence: E1
- Use: Put cheats, debug menus, editor tools and unreleased features in assemblies with define constraints, so they are absent rather than disabled.

### C-F15: A Web build sends code and data to the visitor's browser
- Claim: A Web build consists of a loader .js, a framework .js, a .wasm and a .data file, plus a .symbols.json when Debug Symbols is on in a release build. Compression changes the file extensions; Decompression Fallback adds .unityweb.
- Conditions: Name Files As Hashes renames the files by content hash, for cache-friendly updates. Compression and hashes are delivery features; the manual presents none of them as protection.
- Source: C69 (build output), C70 (server configuration)
- Evidence: E1
- Use: Assume any visitor has the whole client. Turn Debug Symbols off or do not publish the symbols file; keep secrets on the server.

### C-F16: Android native symbols are generated as a separate package
- Claim: Unity can produce symbol files for the native Unity libraries, at Public (symbol table only) or Debugging (full debug information) level, as a zip next to apk or aab, or embedded in an aab.
- Conditions: Embedding applies to aab only. Gradle makes symbol files for further shared libraries only if they still contain symbol sections.
- Source: C71 (Android symbols), C72 (DebugSymbolFormat.IncludeInBundle)
- Evidence: E1
- Use: Upload symbols to the crash service from CI and keep them private.

### C-F17: Google Play takes a mapping file and a symbol file per version
- Claim: Play Console accepts a ReTrace-compatible mapping file for Java or Kotlin and a debug symbols file for native code, for each app version. The page states an 800 MB limit for the symbols file.
- Conditions: Each new version needs its own files. Native libraries are stripped in release builds by default (Android docs).
- Source: C41, C42
- Evidence: E1
- Use: Private symbol workflow: build stripped, store symbols and mapping files by version, upload them in the release job.

### C-F18: Unity's symbol upload from CI uses a service account
- Claim: Unity documents a script for CI that authenticates with a service account, gets a time-limited token and uploads debugging symbols with usymtool; a Dashboard upload also exists.
- Conditions: Unity Diagnostics. The Cloud Diagnostics pages say that service is deprecated and will be phased out. Plan and price not read.
- Source: C43
- Evidence: E1
- Use: Give the pipeline its own service account with only this right, and keep its secret out of the project.

### C-F19: Sentry gets C# line numbers for IL2CPP from uploaded line mappings and symbols
- Claim: The mapping between C# and generated C++ is not shipped with the game. Sentry's SDK uploads it with the debug symbols, adding --emit-source-mapping to the IL2CPP arguments.
- Conditions: Unity 2021.3 or later; no line numbers on WebGL and Nintendo Switch. Debug files expire after 90 days without use. Source context bundles send source code to the service if enabled. Third-party service; price not read.
- Source: C45, C46
- Evidence: V
- Use: Readable crash reports do not require shipping symbols. Decide whether source context may leave your company.

## Open
- IL2CPP metadata file (contents, names kept): not in the offline 6000.7 manual; no official page read. Unity source or a build output (E4) would settle it.
- Burst "DoNotShip" debug folder: no offline manual page names it.
- File layout of a Mono and a CoreCLR Player (Managed folder): no manual page found by search of the offline manual.
- macOS and iOS "do not ship" folders and dSYM handling: only the iOS managed stack trace page was read; it does not cover symbol storage.
- Backtrace symbol upload: web search returned nothing.
- The successor of Cloud Diagnostics (Diagnostics in the Unity Dashboard): plan and price not read.
