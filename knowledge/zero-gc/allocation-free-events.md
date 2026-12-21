## §3 Allocation-free events and callbacks

C# `event` / `Action` multicast allocates whenever a `+=` or `-=` leaves two or more subscribers: each builds a new multicast delegate and its invocation array (176-193 B on Mono, 209-211 B on IL2CPP Master), while with the delegate cached in a field the first `+=` and a `-=` down to one or zero subscribers allocate nothing. A method group (`p.E += s.M`) adds a new delegate (128 B Mono, 145 B IL2CPP Master) to every `+=` and every `-=`, so cache the delegate for both. Lambda capture adds a closure on top. Pick a replacement pattern per situation:

```csharp
// A. Interface callback + pre-allocated list (most general):
public interface IDamageListener { void OnDamage(in DamageEvent e); }
// Subscribers implement the interface; the bus holds a List<IDamageListener> (pooled);
// struct events: a `readonly struct` by `in` pays for calls that are not inlined, from 16 B on Mono
//    (8 B with `float` fields), from 32 B in Burst 2.0.0, only at 64 B on IL2CPP; smaller gain nothing
//    (sizes: gc-allocation/extension-methods-hot-paths.md).
// Broadcast: a for loop calling the interface directly — no delegates, no boxing;
// unsubscribe by iterating in reverse or deferring removal.

// B. Struct messages + a generic static channel (the type is the route, so even the lookup disappears):
public static class Channel<T> where T : struct {
    static readonly List<IChannelListener<T>> listeners = new(64);
    public static void Publish(in T msg) { for (int i = 0; i < listeners.Count; i++) listeners[i].On(in msg); }
}

// C. When a delegate is unavoidable: cache it in a field — allocated once, reused for life.
//    Turn capture needs into explicit (target, state) parameters — a static lambda plus
//    a generic state avoids the closure:
RunDeferred(static (self, dmg) => self.Apply(dmg), this, damage);

// D. Lockstep / heavy systems: a ring command queue — struct commands written into a ring buffer,
//    dispatched by a switch on the consuming side; zero objects along the whole chain,
//    and naturally recordable for replay (a lockstep necessity).
```

Pattern B's static listener list keeps its subscribers across Play sessions when domain reload is off: reset it ([static reset without domain reload](../csharp-rules/static-reset-no-domain-reload.md)).

**`UnityEvent`**: with runtime listeners (`AddListener`) `UnityEvent<int>.Invoke` allocates nothing per call but cost 8.5x (Mono) and 7.4x (IL2CPP Master) a cached `Action<int>` with one listener (21.8 against 2.58 ns, 13.0 against 1.75 ns) and 4.3x and 4.6x with eight. Each `AddListener` allocates 33-113 B plus 65-164 B on the next `Invoke` (the execution list is rebuilt), each `RemoveListener` 287-322 B. Keep `UnityEvent` for Inspector wiring, not per-frame paths; persistent Inspector listeners not measured (with a static argument they box). Pattern C's deferred call stored as a generic struct (`Action<TState, TArg>`, state, argument) in an array allocates nothing per raise but was slower than both: 35.9 ns (Mono) and 22.7 ns (IL2CPP Master) per raise with one listener, 277 and 170 ns with eight (drained every 64 raises, Incremental GC on; cause not isolated, Incremental GC off not timed); use it only where deferral is the point.

Figures: Windows x64 players (Unity 6.6, i7-5930K), one thread, field-like `event`.
