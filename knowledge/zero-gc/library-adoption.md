# Choosing frontier zero-allocation libraries (2025–2026 ecosystem)

## Library adoption discipline (read this first)

1. **Official before third-party**: if UnityEngine.Pool / Awaitable / Unity.Collections covers it, don't add a library.
2. **AOT/IL2CPP compatibility is a hard gate**: exclude outright any library that depends on runtime Emit. A source-generator approach (compile-time generation) is a heuristic marker of AOT friendliness, not proof: it avoids reflection, but the IL2CPP limits (no `Reflection.Emit`, generics need compile-time instantiation) still apply.
3. **Hot-path libraries must be source-controllable** (readable, modifiable, version-lockable); SDK-grade black boxes don't go on hot paths.
4. Before adopting, run a **minimal benchmark** to verify the claimed zero allocation actually holds on your Unity version + IL2CPP: allocation checks of the [Unity Performance Testing package](../measurement/unity-performance-testing.md) or Test Framework in the Editor and in a Development IL2CPP player ([CI allocation assertions](ci-allocation-assertions.md)). [BenchmarkDotNet](../measurement/benchmarkdotnet.md) cannot verify it: its MemoryDiagnoser reads 0 B for allocating code on Unity's standalone Mono, it runs on Unity's Mono only (standalone, or in a Mono player with workarounds), and not on IL2CPP (0.15.8; 0.16.0-preview.2 by IL read) or Burst.
5. **Generic-heavy plugin DLLs need a stripping level**: Managed Stripping Level Minimal (the IL2CPP default) leaves plugin DLLs whole, so LinqAF's 26 MB DLL drove il2cpp.exe to 24 GB with no output (Windows x64 build), while Low or Medium linked it to 13 KB. Check the DLL size before adopting such a library and build above Minimal, with no `link.xml` that preserves the assembly.
