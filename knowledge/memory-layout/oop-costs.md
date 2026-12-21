## Data-oriented design: code cache and OOP costs

Source: Unity's DOTS e-book (2022 LTS edition), appendix. Data first and code as a pipeline: [data-oriented pipeline](data-oriented-pipeline.md).

### Code cache friendliness
- Code must be loaded from memory when not cached. Calling a function from few places, ideally in one loop per frame, means it is loaded at most about once per frame instead of at scattered call sites, which eases instruction-cache and decoded-µop-cache pressure.
- Inlining and unrolling pull the other way: they remove calls and enable vectorization but grow the code. Forcing `[MethodImpl(AggressiveInlining)]` on a large helper called from several sites makes the copies compete for instruction cache; Burst already inlines small helpers itself. Which wins depends on the workload and the core: measure the build you ship.
- Unity's default structure works against this: each MonoBehaviour event function is invoked separately, not grouped by type (1000 `Monster` objects are updated one at a time).

### Costs the e-book ties to OOP-heavy code
Costs appear when these patterns sit on a hot path; they are not universal.
- Data scattered over many small objects (poor cache use); a GameObject and its components are allocated separately.
- Layers of delegation and long call chains of tiny methods.
- Virtual calls: dispatch overhead and no inlining. In Unity 6.6 a virtual call stays virtual on Mono and IL2CPP, even through a sealed-class receiver ("some JITs may inline" describes CoreCLR, which devirtualizes from the receiver type). Against a direct call to the same sealed-class objects in the same order it cost 1.46x at 1,000 elements and 1.09-1.22x at a million (small update bodies, Windows x64 Mono and IL2CPP Master players, Release not timed); a mixed type order adds a mispredicted indirect call, 5.7-6.0 ns per call on both backends.
- Complex lifetimes push code toward many small allocations and GC.
- Processing object by object because the code lives in the object.

Sources: https://unity.com/resources/introduction-to-dots-ebook (p6-7, p43, p45-47)
