# Choosing frontier zero-allocation libraries (2025–2026 ecosystem)

## Library adoption discipline (read this first)

1. **Official before third-party**: if UnityEngine.Pool / Awaitable / Unity.Collections covers it, don't add a library.
2. **AOT/IL2CPP compatibility is a hard gate**: exclude outright any library that depends on runtime Emit. A source-generator approach (compile-time generation) is the marker of AOT friendliness.
3. **Hot-path libraries must be source-controllable** (readable, modifiable, version-lockable); SDK-grade black boxes don't go on hot paths.
4. Before adopting, run a **minimal benchmark** to verify the claimed zero allocation actually holds on your Unity version + IL2CPP (for method see [BenchmarkDotNet](../measurement/benchmarkdotnet.md) and the [Unity Performance Testing package](../measurement/unity-performance-testing.md)).
