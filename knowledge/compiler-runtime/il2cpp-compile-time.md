## 5. IL2CPP and compile time

- Ship mobile with **IL2CPP** (AOT — faster than Mono, and the only choice on iOS); set C++ Compiler Configuration to Master.
- **Code stripping** (Managed Stripping Level = High) shrinks the build and speeds loading; pair it with `[Preserve]` / link.xml to keep types used via reflection.
- Sealed classes (`sealed`) help IL2CPP devirtualize; avoid interface and virtual calls on hot paths (they can't be inlined).
- Generic value-type arguments generate specialized code (fast) while reference types share code (no inherent slowdown) — prefer value-type constraints for hot-path generics.
- **Mono for local iteration, IL2CPP for release**: IL2CPP converts IL to C++ and runs faster but builds slower. Developers may build Mono locally and leave IL2CPP to build machines and release candidates; profile and accept on IL2CPP builds, since Mono numbers don't carry over.
- **Assembly definitions (`.asmdef`) cut script compile time**: a change recompiles only its assembly and the ones that reference it, instead of the whole default assembly. Split by module along the dependency direction (no circular references). Editor scripts go in an asmdef whose platform is Editor only, so they never reach a build.
