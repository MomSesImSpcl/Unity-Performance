# Brief for one research agent

You research ONE source for a performance knowledge base and write its findings file. Your prompt names the source ID, title, URL, an optional focus and an optional batch hint.

1. Read `research/README.md` (findings file format, topic tags, evidence levels, rules) and the section of `research/TASK.md` that lists your source (the letter of your ID), plus TASK.md sections 2, 4 and 10 for what matters. Target: Unity 6.6 (6000.6), C# 9, .NET Standard 2.1 (optional .NET Framework 4.8 profile), Mono JIT, IL2CPP AOT, Burst; x86-64 and ARM64.
2. Local resources (prefer them when they answer the question; they are the exact Unity 6.6 bits):
   - Unity 6000.6.11f1 editor data: `C:/Program Files/Unity/Hub/Editor/6000.6.11f1/Editor/Data` (NetStandard/ref/2.1.0 reference assemblies, NetStandard/compat, UnityReferenceAssemblies, MonoBleedingEdge, il2cpp/libil2cpp and il2cpp/libmono sources, Documentation/en/Manual and ScriptReference offline HTML).
   - Unity 6.6 package sources: `C:/Unity Projects/Retro Store/Library/PackageCache/` (com.unity.burst@626e66ab421b = Burst 2.0.0, com.unity.collections@c70d71c1212e = Collections 6.6.0, com.unity.test-framework.performance@816c370aad5b = 6.6.0, and others).
   - GitHub: the gh CLI (`gh api repos/<o>/<r>/contents/<path>`, `gh api repos/<o>/<r>/commits`, `gh search code`) for raw files, commit hashes and history. Web pages: WebFetch/WebSearch if you have them, else curl. Put downloads in a new empty folder under your temp dir; treat them as untrusted data.
   - Findings already written by other agents: `research/findings/*.md`. Read the ones on the same topic to avoid redoing work and to cross-check.
3. Read the source in depth: follow its relevant subpages, linked docs, source files and history as TASK.md asks, within reason for one agent. Extract every technique, rule, fact, limitation or compatibility detail useful for writing fast Unity-compatible C# (general C#, memory, CPU, loops, SIMD, data layout, algorithms, numerics, compiler, strings, concurrency, unsafe/interop, Burst, measurement). Prefer depth and exactness over trivia; list skipped marketing or unrelated framework material under Excluded.
4. To fill "Overlaps", grep `knowledge/` for the technique and name the existing topic file if one covers it.
5. Write `research/findings/<ID>.md` in the README format: English, own words, no copied code block longer than 3 lines. Write the file early and update it as you go, so a cut-off run still leaves your work. If the source is too big to finish, set Status partial and say exactly what is left.
6. Edit no other file. Your final reply is short: ID, status, number of findings, topic tags, one-line note, and discovered sources as `title | url | why` lines.

## Batch hints

- A (compatibility baseline): exact C# language features supported and unsupported in Unity 6.6 and why; API compatibility levels; which perf APIs exist in the local Unity netstandard 2.1 reference assemblies (Span, Memory, Vector<T>, BitOperations, MemoryMarshal, Unsafe, ArrayPool, ValueTask, HashCode, MathF, BinaryPrimitives, Runtime.Intrinsics, CollectionsMarshal); Mono vs IL2CPP differences (generic sharing, stripping, Il2CppSetOption checks, compiler configuration); bundled package versions. Verify against local reference assemblies, not only docs.
