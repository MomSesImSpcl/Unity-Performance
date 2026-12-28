# Tweens and easing in code: PrimeTween, or a hand-written loop on hot paths

Read this whole page before you write the code. It applies to values that code moves over time: fades, moves, scale pops, count-ups, sequences of them, camera and UI animation without an Animator. Which UI properties are cheap to animate: [UI](ui.md). Coroutines and other waits: [timers and events](timers-events.md).

**A TextMeshPro text whose own or parent's scale is tweened needs `isTextObjectScaleStatic` off** (check the prefab, copies of a shared text prefab often have it on). With it on, a text that starts at scale 0 stays blurred or invisible until something else rebuilds it ([TextMeshPro](textmeshpro.md)).

## Which form

| Library | Replaces | How it reaches zero allocation | Key constraints | When it fits |
|----|--------|-----------|---------|---------|
| **Hand easing loop** | Tween libraries on hot paths | One loop (or PlayerLoop system) over a struct array (`Transform`, from, to, t, 1/duration): one read, one ease, one write per tween | No sequences, callbacks or completion handling: write only what the job needs | Many simple tweens of one kind (positions, alphas, scales) |
| **PrimeTween** | Other tween libraries, an Animator on single values | Struct handle (an id plus pooled state, so a handle to a finished tween is safely dead); hot per-tween data in a persistent `NativeArray` | Main thread only (every API call checks); it has no job or Burst path; source-available ([license](library-licenses.md)) | Sequences and callbacks with 0 B starts |

- **How big the difference is** (position tweens on root Transforms, OutQuad, pools presized): on IL2CPP Master the hand loop starts a tween over 5x faster and updates 1,000 of them over 2.5x faster than PrimeTween, and it was fastest at every count from 10 to 50,000. In the CoreCLR player PrimeTween updated 10 and 1,000 live tweens faster; the hand loop leads from 10,000 and still starts faster. Both allocate nothing ([numbers](../../numbers/libraries.md#tweens)).
- PrimeTween has the fastest start and, at 1,000-10,000 live tweens, the fastest update of the measured libraries (IL2CPP Master, 6000.7.1f1). If you time it, do so in an IL2CPP build, not in Play Mode: on Mono, the Editor's backend, libraries rank differently.
- **Adding it**: suggest PrimeTween in one line with why; add it only after the user says yes.

## PrimeTween without garbage

For version 1.5.3 (source read).

- **Size the pool up front**: it starts at 200 tweens and doubles, allocating and logging a warning, when more are alive. Call `PrimeTweenConfig.SetTweensCapacity` in a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]` method (later calls allocate), sized from the maximum alive tweens its manager's Inspector shows. At the default capacity the start call of the 201st live tween cost 0.57 ms on IL2CPP, 2.9 ms on Mono and 14.3 ms on CoreCLR; with a capacity of 1,000 it took 5-9 µs and 0 B.
- Callbacks: the overloads that take a `target` with a capture-free lambda, or a struct payload (`TPayload`, up to 16 bytes, no reference fields); a capturing lambda allocates per start.
- **Cancellation**: `SetCancellationToken` is polled, so cancellation lands one update later; `await tween` still pays the async method's allocations.
