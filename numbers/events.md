# Numbers: events, delegates, function pointers

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup unless stated: Windows x64 players (Unity 6.6, i7-5930K), one thread, field-like `event`.

## Publish and subscribe

Patterns A to D: [events](../knowledge/coding/timers-events.md#patterns-without-allocations).

- **The pick** (6000.7.1f1 Mono and IL2CPP Master players, `int` payload, 0 B per publish on every path): a cached `Action` when listeners rarely change, the fastest publish (IL2CPP 2.3 / 15.7 / 117 ns at 1 / 8 / 64 listeners) but 176-2,418 B per subscribe and unsubscribe; pattern A when listeners churn (19-49 ns and 0 B per subscribe and unsubscribe, publish 1.6-3x the `Action`).
- In the CoreCLR player pattern A also publishes faster than the `Action` at 8 and 64 listeners (9.4 and 80 against 21.7 and 154 ns).
- Library: [R3](../knowledge/coding/data-libraries.md#event-streams-r3) `Subject`, the fastest library publish on IL2CPP (4.6 / 33 / 288 ns) at 127 B per subscription; MessagePipe publishes faster on Mono and on CoreCLR at 8-64 listeners. The three R3 values are for 1, 8 and 64 listeners (6000.7.1f1, IL2CPP Master); the 490 ns in the next point are for 100 subscribers.
- **Commands that need ordering or interceptors**: VitalRouter 2.8.0 (MIT) is a command router, not a faster event bus: on IL2CPP a publish cost 99-124 ns at 0-10 subscribers against 1.8-39 ns for R3, and was faster only at 100 (362 against 490 ns; 6000.7.1f1).

## UnityEvent

- **`UnityEvent`**: with runtime listeners (`AddListener`) `UnityEvent<int>.Invoke` allocates nothing per call but cost 4-6.5x a cached `Action<int>` at 1, 8 and 64 listeners (6000.7.1f1: 21.6 against 3.3 ns on Mono, 11.2 against 2.3 ns on IL2CPP Master with one).
- Each `AddListener` allocates 33-113 B plus 65-164 B on the next `Invoke` (the execution list is rebuilt), each `RemoveListener` 287-322 B.

## Deferred calls

"Both" are a cached `Action` and `UnityEvent`. Pattern C's deferred call stored as a generic struct (`Action<TState, TArg>`, state, argument) in an array allocates nothing per raise but was slower than both: 35.9 ns (Mono) and 22.7 ns (IL2CPP Master) per raise with one listener, 277 and 170 ns with eight (drained every 64 raises, Incremental GC on; cause not isolated, Incremental GC off not timed); use it only where deferral is the point.

## Shape of a cached delegate

Invoke cost of a cached `Func<int, int>` in Windows x64 players, ns per call: IL2CPP Master non-capturing lambda 1.41, closed instance method 1.70, open static method group 2.25 (direct NoInlining call 1.69); Mono 2.23-2.25 for every shape (direct 1.67).

## Function pointers

- On Mono each `&M` evaluation is a runtime helper call: 43 ns per loop iteration in a Windows x64 player.
- A native loop calling an `[UnmanagedCallersOnly]` method cost 4.58 ns per call on IL2CPP and 10.4 ns on Mono, 6% and 13% less than a `[MonoPInvokeCallback]` delegate pointer.

## SkipLocalsInit

On Mono x64 the attribute drops the `stackalloc` clear: 256 B from 18.1 to 2.5 ns per call.
