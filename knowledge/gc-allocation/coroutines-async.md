### 7. Coroutines and async

```csharp
// ✗ while(true){ yield return new WaitForSeconds(0.1f); }   // allocates every iteration
// ✓ Cache it: var wait = new WaitForSeconds(0.1f); while(true){ yield return wait; }
// The same goes for yield return 0 and new WaitForEndOfFrame(); yield return null allocates nothing

// Frontier options (pick one, don't mix):
// Unity 6+: Awaitable — officially pooled async/await replacing coroutines, with
//           Awaitable.NextFrameAsync() and Awaitable.BackgroundThreadAsync() to move heavy
//           work to a background thread and return to the main thread
// Unity 2021+, universal: UniTask (Cysharp) — allocation-free async/await driven by the
//           PlayerLoop, with the most mature ecosystem
// Both solve coroutines' two big pains: per-frame enumerator overhead, and the lack of
// return values and exception propagation
```
