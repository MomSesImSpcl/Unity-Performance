# Embedded scripting engines (mods, hot update)

Open when a project wants scripts running inside the player and has no engine yet. Lua code rules: [Lua hard rules](lua.md). Suggest the engine in one line with why; add it only after the user says yes.

The pick depends on the scripting backend. Measured in 6000.7.1f1 Windows x64 players (i7-5930K; IL2CPP Master, CoreCLR Release) with 15 precompiled benchmark scripts, medians of 5 rounds. Spreads reached 50% and more on some scripts, so treat small gaps as ties. Mobile and consoles were not measured.

- **IL2CPP only: [xLua](https://github.com/Tencent/xLua)** (MIT, some bundled parts under other permissive licences; native Lua 5.3, release 2.1.16), the fastest engine that ran every script, calls into C# included.
- **CoreCLR only: [NuLua](https://github.com/nuskey8/NuLua)** 0.2.0 (MIT, native Lua 5.2), fastest on 9 scripts; Lua-CSharp won 4 (sorting, strings, coroutines, C# calls) and 2 were ties. xLua does not start there: `new LuaEnv()` throws `Can not find System.MonoType` until you patch its source, and patched it was slower than NuLua on every script.
- **Both backends, or no native library: [Lua-CSharp](https://github.com/nuskey8/Lua-CSharp)** 0.5.8 (MIT, managed), the fastest Lua engine that ran every script on both without a patch. It takes 0.9-4.4x xLua's time on IL2CPP and 0.5-5.3x NuLua's on CoreCLR; numeric loops make no garbage, scripts that build tables, strings or coroutines 2-779 KB per run.

| Script, ms per run | IL2CPP: xLua | Lua-CSharp | CoreCLR: NuLua | Lua-CSharp |
|---|---|---|---|---|
| `fib` | 2.24 | 5.37 | 0.93 | 3.54 |
| `table-access` | 0.55 | 0.93 | 0.34 | 0.33 |
| `strings` | 0.64 | 1.92 | 0.58 | 0.39 |
| `host-calls` (one C# call per iteration) | 0.30 | 1.06 | 0.25 | 0.18 |
| `mandelbrot` | 52 | 88 | 16 | 28 |
| create a state, compile `nbody` | 1.99 | 0.27 | 0.24 | 0.16 |

- **Numeric code compiled to WebAssembly**: [WaaS](https://github.com/ruccho/WaaS) 0.5.0 (MIT) took 19-49% of xLua's time on IL2CPP; on CoreCLR it beat NuLua on `fib` and `mandelbrot` only. A loop of C# calls took 2.6x xLua's time and 1.6x NuLua's.
- **WaaS with game functions registered as `ExternalFunctionDelegate`**, not with `CoreBinder` as in the line above: a third of the time per call on IL2CPP, 0.4x on CoreCLR. Then a mod with many small calls took 0.24x / 0.53x of Lua-CSharp's time (IL2CPP / CoreCLR), and with the data passed as arrays 0.16x / 0.5x ([figures](../../research/findings/MOD1.md)).
- **Keep hot math in C#**: on IL2CPP the same `mandelbrot` takes 0.89 ms in C#, 11x less than the fastest engine. Batch the calls across the border ([Lua rule 3](lua.md)).

## Scripts from strangers: what to switch on

Both engines run without limits until you set them. Tried with hostile mods in IL2CPP and CoreCLR players ([all cases](../../research/findings/MOD1.md)); a trial, not a proof.

- **Lua-CSharp**
  - Open only the libraries you need: never `io`, `os`, `debug`; remove `load`, `loadfile`, `dofile`.
  - Code to start from: [a script mod in Lua](../coding/mod-scripts.md#a-script-mod-in-lua).
  - `SetHook(hook, "", 100)` before each call into the mod. The hook counts steps **and looks at the clock**, and throws `OperationCanceledException`; a mod can catch a `LuaRuntimeException` with `pcall`. Steps alone are not enough: thousands of coroutines or errors ran for seconds. With 1,000 instead of 100, a mod that joins a large list again and again ran for 4 s despite a limit of 200 ms; 100 costs 4 to 10 % more time.
  - `MaxCallDepth` about 120. With the default of 100,000, recursion through `pcall` or `gsub` ends an IL2CPP player.
  - Remove `string.find`, `match`, `gmatch`, `gsub` and `rep`, or replace them with limited ones of your own: one pattern hangs the game, because the hook does not run inside library functions.
  - **Memory cannot be limited.** A few lines that double a text took 3 to 6 GB.
- **WaaS**
  - Before each call `Fuel`, once `MaxMemoryPages` and the number of stack frames in the constructor of `ExecutionContext`.
  - Check the module before `new Instance(...)`: refuse a `StartSection` (it runs without `Fuel`), and limits in `MemorySection` and `TableSection` above yours (`MaxMemoryPages` counts only for growth). Without these checks a file of 43 bytes took 15 GB.
  - Check every address and length that a mod passes, as with any data from outside.

Before adopting any engine, in a player of each backend you ship:

- **Register and call one C# function.** On IL2CPP a native binding whose callbacks lack `[MonoPInvokeCallback]` throws `NotSupportedException`. NuLua does, so there it fits only scripts that never call C#.
- **Call every standard library module at your stripping level.** xLua, Lua-CSharp and WaaS passed Managed Stripping High on IL2CPP without a `link.xml`; MoonSharp 2.0.0, which registers its library by reflection, lost it without a build warning (`attempt to call a nil value`).
- **Count the build size**: `xlua.dll` is 660 KB plus its C# source, NuLua's `lua52.dll` 267 KB; Lua-CSharp adds 441 KB of stripped managed code on IL2CPP.
