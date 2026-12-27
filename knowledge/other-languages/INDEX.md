# Other languages (optional)

Go, C++, Java, Lua hard rules and naming; embedded scripting engines; cross-language protocol contracts. Open only the topics that match the task.

- [Go hard rules](go.md): errors, goroutine ownership, shared data, escapes, slices
- [C++ hard rules](cpp.md): ownership, zero heap on hot paths, lifetimes, const
- [Java hard rules](java.md): autoboxing, concurrency, GC, try-with-resources
- [Lua hard rules](lua.md): no globals, zero creation per frame, C# bridging, hot-update discipline
- [Container costs](container-costs.md): cheap and expensive containers on hot paths in Go, C++, Java, Lua
- [Embedded scripting engines](embedded-scripting.md): the Lua engine per scripting backend (xLua, NuLua, Lua-CSharp), WebAssembly, player checks
- [Cross-language collaboration clauses](cross-language-contracts.md): protocol as contract, time, currency, error codes
- [Lua naming quick reference](lua-naming.md): camel family for game Lua
