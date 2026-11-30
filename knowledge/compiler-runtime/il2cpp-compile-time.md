## 5. IL2CPP and compile time

- Ship mobile with **IL2CPP** (AOT — faster than Mono, and the only choice on iOS); set C++ Compiler Configuration to Master.
- **Code stripping** (Managed Stripping Level = High) shrinks the build and speeds loading; pair it with `[Preserve]` / link.xml to keep types used via reflection.
- Sealed classes (`sealed`) help IL2CPP devirtualize; avoid interface and virtual calls on hot paths (they can't be inlined).
- Generic value-type arguments generate specialized code (fast) while reference types share code (slightly slower) — prefer value-type constraints for hot-path generics.
