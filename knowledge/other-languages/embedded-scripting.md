# Embedded scripting engines (mods, hot update)

Open when a project wants scripts running inside the player and has no engine yet. Lua code rules: [Lua hard rules](lua.md). Suggest the engine in one line with why; add it only after the user says yes.

Measured in a 6000.7.1f1 Windows x64 IL2CPP Master player (i7-5930K) with precompiled benchmark scripts. **CoreCLR timings are still open**; mobile and consoles were not measured.

**The pick: [xLua](https://github.com/Tencent/xLua)** (MIT, some bundled parts under other permissive licences; native Lua 5.3, release 2.1.16): the fastest engine that ran every script on IL2CPP, calls into C# included.

| Script, ms per run | xLua | Lua-CSharp 0.5.8 |
|---|---|---|
| `fib` | 2.24 | 5.37 |
| `table-access` | 0.55 | 0.93 |
| `strings` | 0.64 | 1.92 |
| `host-calls` (one C# call per iteration) | 0.30 | 1.06 |
| `nbody` | 1.08 | 2.00 |
| `mandelbrot` | 52 | 88 |
| create a state and compile `nbody` | 1.99 | 0.27 |

- **No native library possible or wanted**: [Lua-CSharp](https://github.com/nuskey8/Lua-CSharp) (MIT), the fastest managed engine: 0.9-4.4x xLua's time per script, no garbage on numeric scripts, 10-779 KB per run on scripts that build tables, strings or coroutines.
- **Numeric code compiled to WebAssembly**: [WaaS](https://github.com/ruccho/WaaS) 0.5.0 (MIT) ran the numeric scripts in 19-49% of xLua's time, but a loop of C# calls took 2.6x as long.
- **Keep hot math in C#**: the same `mandelbrot` takes 0.89 ms in C#, 11x less than the fastest engine and 59x less than xLua. Batch the calls across the border ([Lua rule 3](lua.md)).

Before adopting any engine, in an IL2CPP player:

- **Register and call one C# function.** A native binding whose callbacks lack `[MonoPInvokeCallback]` throws `NotSupportedException` there and works on Mono. NuLua 0.2.0 does: it ran 13 of 14 scripts 1.1-3.8x faster than xLua, so it fits only scripts that never call C#.
- **Call every standard library module at your stripping level.** xLua, Lua-CSharp and WaaS passed Managed Stripping High without a `link.xml`; MoonSharp 2.0.0, which registers its library by reflection, lost it without a build warning (`attempt to call a nil value`).
- **Count the build size**: `xlua.dll` is 660 KB plus its C# source; Lua-CSharp adds 441 KB of stripped managed code, 10.9 MB as generated C++ source.
