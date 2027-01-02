# MOD1: script mods in Lua and WebAssembly: cost, 50 mods, hostile mods (Unity 6000.7.1f1, Windows)

- Status: done (2027-01-02). Question: which of the two should a game offer to modders for code. This file holds the figures, not the decision.
- Setup: one scratch project, Windows x64 release builds: player and dedicated server, each with IL2CPP (Master, OptimizeSpeed) and CoreCLR, stripping Low. i7-5930K, Windows 10. Median of 3 runs of medians of 15 samples; spreads up to 18 %, six rows of the IL2CPP server 27 to 106 % because of one slow run.
- Engines, as in V47: Lua-CSharp 0.5.8 (MIT, managed) and WaaS 0.5.0 (MIT, managed interpreter, here with its Burst loop, Burst 2.0.0). Both run on both backends. Native engines (xLua, NuLua) were not repeated, see V47-F04. Wasmtime and WAMR were not tried: both are native libraries that would need a download and a build per platform.
- The mod: 100 units. Each frame it reads health and distance of every unit and damages those that are alive and near (49 of 100). Five game functions: `unit_count`, `unit_health`, `unit_distance`, `damage`, `log_text`. "Single calls" asks for each value; "batch" gets two arrays and gives one back. Written in Lua and in C, the C compiled with the clang of Unity's Web support (`--target=wasm32 -O2 -nostdlib`), 1,554 bytes. Both gave the same result.

## MOD1-F01: cost of a call and of a frame

| µs | IL2CPP Lua | IL2CPP Wasm | CoreCLR Lua | CoreCLR Wasm |
| --- | --- | --- | --- | --- |
| 1,000 game functions called from a loop | 403 | 95 | 89 | 51 |
| one mod, 100 units, single calls | 99 | 24 | 24 | 13 |
| one mod, 100 units, batch | 39 | 6.2 | 9.5 | 4.8 |
| one mod, 1,000 units, single calls | 941 | 214 | 233 | 118 |
| one mod, 1,000 units, batch | 377 | 43 | 97 | 46 |
| 100 texts of 32 characters to the game | 35 | 33 | 9.8 | 8.6 |
| **50 mods, 100 units, single calls** | 4,917 | 1,168 | 1,271 | 630 |
| **50 mods, 100 units, batch** | 1,920 | 269 | 510 | 254 |
| load 50 mods (compile, first run) | 16,200 | 16,900 | 32,700 | 40,700 |

- The dedicated servers were between 5 % faster and 19 % slower than the players, with the same order.
- Limits for steps (and for memory in WaaS) cost nothing measurable.
- C# for the same work with 100 units: 0.18 / 0.14 µs.
- Garbage: Lua none in these loops; WaaS about 0.8 to 0.9 KB per call from the game into the mod, whatever the mod does. A text costs about 100 B in WaaS, because the game has to make a string of it.
- Memory per loaded mod: Lua 102 / 119 KB, WaaS 193 / 168 KB. Module of 1.5 KB with 2 pages of memory; a larger module needs more.

## MOD1-F02: how game functions are registered in WaaS decides the cost

- 1,000 calls: `CoreBinder.Instance.ToExternalFunction(delegate)` 350 / 137 µs, `ExternalFunctionDelegate` with the values read from the span 108 / 56 µs. The V47 figures for host calls in WaaS used `CoreBinder`.

## MOD1-F03: hostile mods, each in a process of its own

Limits: 1,000,000 steps per call. Lua: hook every 1,000 instructions that throws `OperationCanceledException`, no `load`, `loadfile`, `dofile`, `collectgarbage`, no `io`, `os`, `debug`. WaaS: `Fuel`, `MaxMemoryPages` 64, 500 stack frames.

| Mod does | Lua-CSharp | WaaS |
| --- | --- | --- |
| endless loop, also inside `pcall` and a coroutine | stopped | stopped |
| endless recursion | stopped | stopped |
| recursion through `gsub` or `pcall` | **IL2CPP: the process ends**; stopped with `MaxCallDepth` 120 (default 100,000) | no such case |
| recursion through `pcall` with errors, `MaxCallDepth` 120 | step limit alone: 3 s on CoreCLR, more than 20 s on IL2CPP. With a time limit of 50 ms in the hook: 93 / 72 ms | no such case |
| thousands of coroutines (each has its own step counter) | step limit alone: 1.7 s on CoreCLR, 7 s on IL2CPP. With the time limit 109 / 53 ms | no such case |
| filling tables | step limit alone: 2.8 s, 217 to 258 MB for the process. With the time limit 85 / 54 ms | memory stops at 64 pages (4 MB) |
| text pattern with many `a*` | **hangs** (still running after 20 s): the hook does not run inside a library function. Gone without `find`, `match`, `gmatch`, `gsub` | no such case |
| `string.rep` with a billion | 4 GB, 2 to 3 s. Gone without `rep` | no such case |
| doubling a text with `..` | **2.8 / 5.4 GB**, then an error. 40 long texts: 5.6 / 5.9 GB. **No setting stops it** | no such case |
| source or module nested 200,000 deep | refused | runs, 0.5 / 0.2 s, about 70 MB |
| start function with an endless loop | no such case | **hangs**: it runs without `Fuel` inside `new Instance(...)`. Refuse modules with `StartSection` |
| wants 2 GB of memory from the start | no such case | **gets 2 GB**: `MaxMemoryPages` counts only for growth. Check `MemorySection` before |
| wants a table with 2 billion entries | no such case | **gets 15 GB**. Check `TableSection` before |
| reads and writes at 200,000 random addresses (CoreCLR), 3,000 (both) | no such case | all outside its memory refused |
| 8,000 randomly damaged files | every fault an exception | every fault an exception |

After every stopped mod a fresh mod ran normally in the same process.

- Conditions: a check by trying, not a proof. Both engines are young; WaaS's own page calls it "very experimental". Lua-CSharp's own page says that a hook cannot limit memory strictly and does not run inside a C# function.

## MOD1-F04: languages for WebAssembly mods

- C, C++, Rust, Go and MoonBit are the languages that WaaS names. Tested here: C only.
- **C# to WebAssembly is experimental** (read 2027-01-02, not tried): [NativeAOT-LLVM](https://github.com/dotnet/runtimelab/tree/feature/NativeAOT-LLVM) is a fork called experimental by its authors, builds on Windows x64 and Linux x64 only, and its page on game functions asks for a nightly SDK. [componentize-dotnet](https://github.com/bytecodealliance/componentize-dotnet) needs the .NET 10 SDK and builds WASI 0.2 components, not plain modules. The WASI SDK that such builds fetch is an archive of 643 MB. Size and memory of a C# mod are therefore unknown.

## MOD1-F05: the Lua example of the guide

- The class `ScriptMod` in `knowledge/coding/mod-scripts.md` was taken from the page and built into an IL2CPP and a CoreCLR player. An allow-list for Lua's own functions, no coroutines, `MaxCallDepth` 120, 1,000,000 steps and 200 ms per call.
- 24 hostile scripts, each while loading and (all but the syntax error) inside `on_tick`: all ended with a reason, the mod stayed off, a fresh mod ran afterwards. Longest 245 ms on CoreCLR, 392 ms on IL2CPP.
- **The distance between two checks matters.** With a check every 1,000 steps, joining a list of 100,000 texts again and again ran 0.5 s on CoreCLR and 3.9 s on IL2CPP, because each `table.concat` is one step. With 100: 0.25 / 0.39 s.
- Cost of that for an honest loop of 20,000 rounds: 1.97 to 2.09 ms on IL2CPP, 0.72 to 0.78 ms on CoreCLR (4 to 10 % in single pairs).
- Memory was not limited in this test either, see F03.
