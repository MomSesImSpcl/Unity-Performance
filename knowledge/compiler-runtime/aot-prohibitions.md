## 7. AOT environment prohibitions (IL2CPP / NativeAOT)

- ❌ `Reflection.Emit` and expression tree `.Compile()` → an outright crash or a fall back to the interpreter. New generic instantiations created at runtime run IL2CPP's slower shared fallback code ([generics](il2cpp-generics-limits.md)); stripping and AOT limits still apply. The alternative: a **source generator** (compile-time generation, the modern standard answer for serializers and mappers).
- Reflection itself works but is slow and obstructs stripping: replace hot-path reflective access with a source generator, or cache a `delegate*` / Delegate at startup.
- Generics plus value types expand code size combinatorially under AOT: use them for the extremely hot paths, but sprinkling them everywhere slows compilation and grows the build.
