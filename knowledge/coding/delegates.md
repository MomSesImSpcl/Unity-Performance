# Lambdas, closures, delegates and comparers (`Sort`) without garbage

Code that passes a lambda or a method to something else: `Action`, `Func`, `Comparison<T>`, `IComparer<T>`, callbacks that need arguments. Subscribing to events and event buses: [events](timers-events.md#events).

```csharp
// ✗ A lambda capturing a local → allocates a closure class + a delegate on every call
button.onClick.AddListener(() => Attack(target));   // new every time
// The closure is allocated at entry to the scope that declares the captured variable (a captured parameter:
// at method entry), even on paths that never create the delegate → move the capturing code into its own method
// ✗ A lambda that touches only `this` allocates a delegate on every evaluation
// ✗ A method group converted to a delegate (`Func<int, int> f = Square;`, passing `Foo` as a callback) allocates
// a new delegate on every conversion: caching static method groups is C# 11, Unity compiles C# 9
// ✗ list.Sort() and Sort(IComparer<T>) (Array.Sort too) wrap the comparer in a new delegate on every call (126-146 B)

// ✓ Fixes
list.Sort((a, b) => a.cost.CompareTo(b.cost));      // no capture → cached in a static field after the first call (in generic methods, once per instantiation); Sort(Comparison<T>) uses it as is, 0 B per call
static readonly Comparison<Item> s_ByCost = (a, b) => a.cost.CompareTo(b.cost); // no capture → cached once; not a.cost - b.cost, which wraps on overflow
// Method groups: convert once into a static readonly field and pass the field
// Keep subscribe/unsubscribe off hot paths; C# 9+ static lambdas make the compiler reject accidental capture
```

- **A comparison that needs data**: a reusable class implementing `IComparer<T>`, with the data in fields. `Sort(IComparer<T>)` still allocates per call (above); a `Comparison<T>` to its `Compare` method, cached in a field, does not.
- **A callback with arguments**: a `static` lambda plus explicit state parameters instead of a capture (pattern C in [events](timers-events.md#patterns-without-allocations)).
- **Hot delegates**: on IL2CPP cache a lambda rather than a static method group; on Mono the shape does not matter ([numbers](../../numbers/events.md#shape-of-a-cached-delegate)).
- **Hot callback tables**: a [function pointer](function-pointers.md) has no object and no closure.
