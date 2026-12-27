# Code that runs often and must not allocate: zero garbage in Update, per object, per event (GC Alloc)

Read this whole page before you write the code. It applies to hot paths: code that runs every frame or at high frequency — Update/LateUpdate/FixedUpdate, coroutine loop bodies, UI refresh, network send/receive, and object spawn/destroy peaks; also combat and every other path that each user interaction goes through. Read it too when you remove `GC.Alloc` entries, GC spikes or stutter caused by garbage collection.

## Zero allocation on hot paths [HARD RULE: 0 B/frame]

- **[HARD RULE]** covers the sections below too: strings, LINQ, lambdas, boxing, pre-sizing and budgets, temporary buffers, pool sizes, coroutines and async, log calls.
- **The target in these places is GC Alloc = 0 B/frame.** Non-hot paths (initialization, low-frequency callbacks) needn't be held to this standard; readability comes first there.
- **Small allocations count too**, also when a small test of one of them shows no loss: garbage adds up over all systems of a large project (1 KB per frame at 60 FPS is 3.6 MB per minute).
- **Incremental GC does not make garbage free**: it treats the *spikes*, not the *volume*, so total allocation still has to be reduced ([when collections run](gc-modes.md)).
- **Resident memory has a budget.** For every pool, cache and pre-allocated buffer, state who owns it, its cap and what happens past the cap (grow once, reject, evict).

## Strings

- **Strings:** never concatenate, interpolate or `string.Format` per frame. Update text only on change; use TMP `SetText("Gold: {0}", gold)`, a `char[]` you fill via `SetText(ReadOnlySpan<char>)` or a number-string table. Compare with `StringComparison.Ordinal`; for hot equality and dictionary comparers on Mono use `a.Length == b.Length && string.CompareOrdinal(a, b) == 0` (4-11x faster than `==` at 9-65 chars in a Windows x64 Mono player), not on IL2CPP, where it is slower up to 23 chars ([costs](text.md#compare-and-search-strings)). Convert hot string keys to int IDs at startup.
- **A label and a number**: put the static label ("Score: ") and the changing number in two UI text objects, so no concatenation is needed.
- **Where text must be built**: cache invariant text; reuse a StringBuilder, but not `_sb.Append(gold)`: the numeric `Append` overloads call `ToString` and allocate a string per call; format numbers with allocation-free APIs (TextMeshPro `SetText`, which 6.6 also gives a `ReadOnlySpan<char>` overload; `int.TryFormat` into a `Span<char>`). Code: [text](text.md#show-numbers-and-composed-text).
- **`ToString`, `Join` and `Replace`** build a new string on every call, like interpolation and concatenation. Interpolation also boxes: C# 9 lowers `$"{i}"` to `string.Format`, one box per value hole; `"a" + i` calls `i.ToString()` and does not box.
- **Enums as text:** `Enum.ToString`, `IsDefined` and `TryParse` allocate and cost hundreds of ns per call: [enum text](enum-text.md).

## LINQ, `foreach` and iterators

- **LINQ and iterators:** LINQ banned on hot paths; no per-frame iterator allocations (one long-lived coroutine is fine: [coroutine cost](timers-events.md#coroutines-and-other-waits)). Use `for` loops and reused lists.
- `foreach` itself allocates nothing over concrete types like List, arrays, and Dictionary (struct enumerators); but over an **interface reference** such as `IEnumerable<T>` / `IList<T>` it boxes the enumerator — so hot-path parameters should take concrete types wherever possible. Type fields and locals as the concrete `List<T>` or array too. In Unity 6.6 `HashSet<T>`, `LinkedList<T>`, `Queue<T>`, `Stack<T>` and `NativeArray<T>` also have public struct enumerators (no box over the concrete type), and `foreach` over a `Span<T>` compiles to an index loop.
- **Non-generic collections allocate an enumerator on every `foreach`**: children of a `Transform`, the legacy `ArrayList` and `Hashtable`, third-party types that implement only the non-generic `IEnumerable`. The test is whether the static type of the iterated expression can supply a struct enumerator, not whether "it looks like one of my collections."
- `foreach` over a `Transform` does not box but allocates a `Transform.Enumerator` object per loop and makes two native calls per child; `for` over a cached `childCount` with `GetChild(i)` allocates nothing and makes one native call per child, provided children are not added or removed during the loop.
- **Search or test with a predicate**: the methods of the concrete `List<T>` or array (`Find`, `FindIndex`, `Exists`, `TrueForAll`, `RemoveAll`, and the `Array` statics) use no enumerator, unlike `First(p)`, `Any(p)` or `All(p)`. They allocate only for a capturing lambda or a method group ([LINQ calls and their replacements](linq-foreach.md)).

## Lambdas, closures and delegates

- Lambdas that capture allocate every call, also when they use only `this` (a field or method of the class). The closure is allocated on entry to the scope that declares the captured variable, even on paths that never use the lambda (a `TryGetValue` guard in the same method does not avoid it): move the capturing call into its own method, or use a `TArg` overload with a `static` lambda.
- At C# 9 (Unity 6.6) converting a method group to a delegate allocates on every evaluation, while a non-capturing lambda is cached; C# 11's static method-group caching is not available. A delegate created with `new` on every call allocates too. `static` on a lambda only forbids capture.
- Cache delegates in fields; use `static` lambdas with explicit state. Examples: [delegates](delegates.md).
- **`list.Sort()` and `Sort(IComparer<T>)`**, and the same overloads of `Array.Sort`, wrap the comparer in a new delegate on every call (126-146 B). `Sort(Comparison<T>)` with a lambda that captures nothing allocates 0 B per call ([delegates](delegates.md)).
- `event +=`/`-=` reallocates the invocation list, so keep subscriptions off hot paths, or use interface callbacks over a preallocated list. More: [events](timers-events.md#events).

## Boxing

Boxing happens when a value type converts to object or an interface reference — the most insidious allocation source:

```csharp
// ✗ Common ways to box
object o = 42;                          // explicit
string s = $"hp:{hp}";                  // C# 9: String.Format boxes hp ("hp:" + hp: no box, int.ToString() + Concat, still a temp string)
Debug.Log(someInt);                     // the parameter is object
e.Equals((object)f); e.CompareTo(f);    // enum members that box; on Mono also HasFlag with a non-constant argument, and ToString
// a struct instance calling a non-overridden Equals/GetHashCode → allocates on the ValueType base path, except IL2CPP's GetHashCode on all-int fields (GetHashCode: Mono 32 B, IL2CPP 0 B; with a long field Mono 112 B, IL2CPP 80 B)
foreach (var x in (IEnumerable<int>)list) // reference conversion, no box; foreach over the interface boxes the struct enumerator

// ✓ Fixes
// Generic APIs / concrete types, constrained: an unconstrained T.Equals(T) binds to Object.Equals(object) and boxes
// the argument for every value type, int included (Mono and IL2CPP); where T : IEquatable<T> makes it a direct call.
// Under IL2CPP OptimizeSize the shared body also pays runtime generic lookups. Use a cache or StringBuilder for strings.
// Enum dictionary keys and EqualityComparer<TEnum>.Default do not box in Unity 6.6 (Mono and IL2CPP): no custom comparer.
```

- **Also boxing**: passing a struct as an interface or `object`, `params object[]`, `Debug.Log(value)` (its other costs: [log calls](#log-calls)), non-generic containers (`ArrayList`, `Hashtable`), and `foreach` over an interface-typed collection or any non-generic `IEnumerable`. Use generic APIs. Iterate concrete types.
- **A struct as a key** of a `Dictionary` or `HashSet`, or in `Contains` and `IndexOf`: give it `IEquatable<T>`, `Equals(object)` and a mixing `GetHashCode` (`System.HashCode.Combine`). Without `IEquatable<T>` every comparison boxes the argument (in a `Dictionary` one per entry with a matching hash, in `Contains` and `IndexOf` one per element), and the default hash gives many keys the same value, which made lookups at least 100 times slower with keys such as grid coordinates ([why](boxing.md#structs-as-keys-default-equality)).
- **Enum keys** need no custom comparer in Unity 6.6; on older runtimes supply a comparer for enum dictionary keys.
- **An interface test in generic code**: `value is IFoo f` and `(IFoo)(object)value` allocate on every call, even when `T` is a struct. Call through a constrained type parameter instead (`where TFunc : struct, IFunc<T>`): no box. [Which casts box](boxing.md#generic-value-cast-to-an-interface).

## Arrays, `params` and collections that grow

- **Pre-size** every collection whose capacity you can predict (`new List<T>(cap)`); doubling growth leaves garbage arrays behind.
- **Returned arrays**: a method that returns a new array allocates every call. Pass a caller-allocated array to fill. To return an empty set, return `Array.Empty<T>()`, the preallocated zero-length array, not a new empty one. Every Unity API that returns an array copies it on each access: when you must read one, cache it in a local before the loop (the manual's loop reading `mesh.vertices` made 4 copies per iteration).
- **`params`**: each call with arguments allocates an array; an empty call gets `Array.Empty<T>()` from Unity's compiler and allocates nothing. C# 13 `params` spans and collections are unavailable at C# 9 (on Unity's profile they would still build a heap array per call). Use overloads without `params` where available.

## Temporary lists, arrays and buffers

- **Temporary memory** ([three-tier buffers](buffers.md)): `stackalloc` + `Span<T>` for ≤512 B within the current method (freed when the method returns: the span must not outlive it); `ArrayPool<T>.Shared`, `ListPool<T>` and the other `UnityEngine.Pool` collection pools (main thread only) for larger or multi-frame buffers; pre-allocated resident buffers for large, long-lived data. Buffers used every frame on the main thread stay resident instead of coming from `ArrayPool<T>.Shared`: Mono re-allocates its arrays after every GC, IL2CPP players a 64 KB `byte[]` after some ([limits](#arraypooltshared)). Code for the pools: [collection pools](collection-pools.md).
- **Never `stackalloc` inside a loop body**: the memory is freed only when the method returns, so allocate once before the loop and reuse the span.
- **`stackalloc` on Mono:** Mono never inlines a method that contains `stackalloc`, and on ARM64 it always zeroes the block. On Windows x64 it leaves buffers from 4080 B partly unzeroed; the 512 B cap stays below that.
- **`stackalloc` zeroing:** Mono and IL2CPP zero the block on each call, costing more the larger it is (IL2CPP pays less). For a buffer always written before it is read, a self-declared `[SkipLocalsInit]` (`unsafe`, unsupported per the Manual) removes it on IL2CPP and on Mono x64, not on Mono ARM64: [function pointers](function-pointers.md#skip-zeroing-a-stackalloc-buffer-skiplocalsinit).
- **Returning buffers:** return in `finally`/`using` only when nothing else (a job, a callback, pending async I/O, a span or pointer) can still hold the buffer: after `Return` the pool can hand it out at once, and the data is corrupted silently. Otherwise let a managed array be collected, or return or dispose it after the consumer completes. The same applies to `UnityEngine.Pool` pools and to `NativeArray.Dispose` while a job still reads it. Arrays of references: clear the used slots before `Return` (default `clearArray: false`), or the pool keeps the objects alive.

### `ArrayPool<T>.Shared`

- For per-frame main-thread scratch keep a resident buffer or a single-thread hand pool (4-6x faster); `Create()` does not trim but is slower than `Shared`.
- **`ArrayPool<T>.Shared` in Unity:** on Mono it trims after every GC, so a buffer rented and returned each frame is re-allocated after each collection; IL2CPP players kept 1024-element and 64K-`char` arrays (at most one new array in 10 forced collections, none in about 1,400 automatic ones) but re-allocated a 64 KB `byte[]` after most forced and some automatic collections. The IL2CPP figures are from 6000.6; in 6000.7.1f1 IL2CPP players kept a 64 KB `byte[]` through 10 forced collections.
- Arrays over 1,048,576 elements are never pooled.
- Only the first array of a size per thread is lock-free: each further one held at once costs two monitor pairs, and a miss locks every stack (on a 12-thread x64 CPU 0.85-0.99 µs on Mono, 1.5-1.9 µs on IL2CPP; more with more cores).
- `Rent` can return a longer array with old contents: track the length and clear when needed.

## Object pools: warm-up and cap

- **Pools have two sizes; keep them apart** ([how to warm up](spawning.md#pool-size-warm-up-and-cap)). Warm-up count = the realistic simultaneous peak, created during loading (`defaultCapacity` creates no objects), so memory isn't spent on a theoretical maximum per type (over-pooling trades GC spikes for a resident-memory blow-up on mobile).
- **Cap (`maxSize`)**: set it to the highest number that can ever be alive at once (e.g. the global alive limit), so anything beyond the warm-up grows once and is kept. A cap below the real peak makes the pool destroy on release and instantiate again on the next spike: recurring churn on the hot path.
- `maxSize` limits only the inactive objects that `Release` keeps. `Get` creates without limit, so a limit on live objects needs its own check of `CountActive` before `Get`.
- Everything else about object pools (example, return, reset, owner): [spawning](spawning.md).

## Coroutines and async

- **Coroutines and async** ([full topic](timers-events.md#coroutines-and-other-waits)): cache `WaitForSeconds` and other yield objects, but `WaitForSecondsRealtime` only per coroutine (it keeps per-wait state, so coroutines that wait at the same time must not share one instance); `yield return null` is free. Prefer UniTask for new async code (`Awaitable` where idle-frame cost or IL2CPP same-frame allocation decides); hot async with `Task` must usually complete synchronously (next point). `async void` only in event handlers.
- **Async**: an async method allocates its state-machine box only when it genuinely suspends (awaiting an incomplete task) — a synchronously completing path with `ValueTask`/UniTask allocates nothing. With `Task` the rule is: hot-path async must complete synchronously most of the time (a suspending `async Task` allocates on every call, about 500 B when it is awaited and 300-350 B when the result is dropped; [numbers](../../numbers/garbage.md#async-methods-that-suspend)); otherwise switch to polling or callbacks. `async UniTask` and `Awaitable` suspend for 0 B in steady state (pooled; `Awaitable` measured on Mono and IL2CPP Master), so with them a suspending path is not an allocation by itself. Exception: on IL2CPP a UniTask call that suspends and completes within one frame allocates each time (421 B or more, with the workaround UniTask ships), `Awaitable` does not. Dropped results, cancellations and pool growth still cost ([coroutines and async](async-threads.md#rules-for-unitask)). Await each `Awaitable` once: instances are pooled, so a second await on the same instance is undefined.
- A cached wait as code, and what each kind of wait costs: [coroutines and other waits](timers-events.md#coroutines-and-other-waits). Choosing and cancelling async methods: [async and threads](async-threads.md).

## Unity API calls

- **Calls that return a new array or string**: `Physics.RaycastAll` and `OverlapSphere`, `Physics2D.RaycastAll`, `GetComponents<T>()`, `Mesh.vertices` and `triangles`, `tag`, `name`, `Input.touches`, `Animator.parameters`, `Renderer.sharedMaterials`. What to call instead: [table](unity-api-allocations.md).
- **`renderer.material`**: reading it instantiates a material copy, so don't set values through it ([instead](unity-api-calls.md#animator-parameters-shader-properties-and-materials)).
- **Animator and shader names passed as strings** are hashed on every call: hash them once into `static readonly int`. Other lookups to cache: [Unity API calls](unity-api-calls.md).

## Log calls

- `Debug.Log` allocates on every call (an `object[]` and a formatted string), even for a string literal, is not `[Conditional]`, so it runs in release players, and collects a stack trace unless disabled.
- Hot-path logs go through your own `[Conditional]` method, stripped wherever its symbol is undefined: in 6000.6.11f1 every Development player defines `DEBUG`, `TRACE`, `DEVELOPMENT_BUILD`, `UNITY_ASSERTIONS` and `ENABLE_PROFILER`, and the Debug variant also defines `DEBUG`, so a `[Conditional("DEBUG")]` log is stripped only from non-development players on the other variants. Check that the symbol really is undefined in Release before relying on it.
- `if (enabled) Log($"...")` still allocates when enabled. A check inside the log method saves nothing: the arguments are evaluated before the call, also with the log switch off.
- `[Conditional]` strips the whole call at compile time, argument evaluation included. The method must return `void`, and the symbol is tested in the calling assembly, not in the assembly of the log method: [log calls](unity-api-calls.md#log-calls). Stack traces and debug drawing: [logging](logging.md).

## `new T()` and reference stores

- **`new T()` in generic code** (x64 Mono and IL2CPP Release) cost 4-6x a direct `new` for a class, and for a struct 750-1,040 ns with a box on IL2CPP only: pass a `Func<T>` or write `default(T)`.
- **Storing references has a cost without any allocation**: with Incremental GC on (the default), each reference store into the heap costs about 13-15 ns on Mono and 9-10 ns on IL2CPP, `null` included, so 100,000 stores per frame take 1 to 1.5 ms (Windows x64 desktop). Code that writes only values pays nothing ([write barrier](gc-strategy.md#what-incremental-gc-costs-your-code)).

## Extension methods and helpers that hot code calls

- **No interface-typed `this` on structs**: `static void Foo(this IShape s)` boxes every struct receiver. Use a generic constraint: `static void Foo<T>(this T s) where T : struct, IShape` ([boxing](#boxing)). On IL2CPP each struct type gets its own specialized C++ copy of the method, so every struct type it is called with adds code size.
- **Structs by `in`** (`this in PathNode node`) to avoid copies; the struct should be a `readonly struct`, or member calls on an `in` receiver make defensive copies ([C# 9+ tools](function-pointers.md#large-structs-without-copies-ref-returns-and-in)). In calls that are not inlined (Windows x64 players; inlined calls not measured), `in` pays:
  - Mono: from 16 B, with `float` fields already from 8 B;
  - IL2CPP Master and Release: only at 64 B with all fields read, no difference up to 32 B;
  - Burst 2.0.0: from 32 B, no difference at 8 and 16 B ([numbers](../../numbers/garbage.md#structs-by-in)).
- **`[MethodImpl(MethodImplOptions.AggressiveInlining)]`** for small helpers in hot loops, above all on Mono, which inlines plain methods only up to 20 IL bytes ([inlining](method-calls.md)).
- No LINQ, closures or hidden allocations inside an extension a hot path calls; the caller can't see them.

## Before you say that code does not allocate

**A self-check claiming "this pattern is fully covered" must cover the full set of objects being checked, not just the few classes that occurred to you.** Check all of these, not only the first that comes to mind:

- **`foreach`**: not only your own `List<T>` and `Dictionary<K,V>`, which really don't box thanks to their struct enumerators, but also the non-generic enumerators of the engine and of third-party types ([above](#linq-foreach-and-iterators)).
- **Closures**: not only lambdas; each method-group-to-delegate conversion allocates too (Unity 6.6 compiles C# 9).
- **Strings**: not only interpolation; `ToString`, `Join` and `Replace` are the same family.
- **Boxing**: [how it shows in traces, IL and analyzers](boxing.md#signs-of-boxing-in-existing-code).

## Open only if

- the system has committed to 0 B (tiers L2 and L3): it gets at least one allocation assertion, and a new system ships it at merge time: [allocation checks](allocation-checks.md), [tiers](zero-gc-tiers.md)
- a struct is a dictionary key, generic code casts to an interface, or you look for boxing in existing code: [boxing](boxing.md)
- you replace LINQ calls, or want to know which of them allocate: [LINQ and `foreach`](linq-foreach.md)
- you call an engine API that returns arrays or strings: [Unity API allocations](unity-api-allocations.md)
- a class has a finalizer (`~Name()`), or thousands of finalizable objects or `WeakReference`s are alive: [finalizers](gc-strategy.md#finalizers-and-weak-references)
- you search types or members at run time (`Assembly.GetTypes`, `Type.GetMethods`): [reflection](gc-strategy.md#reflection)
- an array or list holds hundreds of thousands of elements: [large arrays](gc-strategy.md#large-arrays)
- you call `GC.Collect`, or allocate large blocks while loading: [GC strategy](gc-strategy.md)
- you need a pooled list, dictionary or array, or build the project's pool API: [collection pools](collection-pools.md)
- data goes into jobs or Burst: [native containers](jobs-containers.md)
- a cache or lookup must not keep its objects alive: [weak references](gchandle.md)

Sources: https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/arrays, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/reference-types, https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/gc-avoid-reflection
