## 7. AOT environment prohibitions (IL2CPP / NativeAOT)

- ❌ `Reflection.Emit`, expression tree `.Compile()`, and new generic instantiations created at runtime → an outright crash or a fall back to the interpreter. The alternative: a **source generator** (compile-time generation, the modern standard answer for serializers and mappers).
- Reflection itself works but is slow and obstructs stripping: replace hot-path reflective access with a source generator, or cache a `delegate*` / Delegate at startup.
- Generics plus value types expand code size combinatorially under AOT: use them for the extremely hot paths, but sprinkling them everywhere slows compilation and grows the build.
