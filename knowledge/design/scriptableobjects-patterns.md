# ScriptableObject patterns: runtime sets, extendable enums, input, debugging

Builds on [ScriptableObjects](scriptableobjects.md) (event channels, strategy and type object assets).

## Runtime set

An SO registry of live scene objects, replacing `FindObjectsByType`, `FindWithTag` and singleton lists. Members add themselves in `OnEnable` and remove themselves in `OnDisable`; users read the set through a serialized reference.

```csharp
public abstract class RuntimeSet<T> : ScriptableObject
{
    private readonly HashSet<T> _items = new();
    public int Count => _items.Count;
    public void Add(T item) => _items.Add(item);
    public void Remove(T item) => _items.Remove(item);
    public void Clear() => _items.Clear();
    public HashSet<T>.Enumerator GetEnumerator() => _items.GetEnumerator();
}
```

- Membership is a `HashSet` (O(1)), not `List.Contains` before `Add` (hidden O(N), [A2](../algorithms/antipatterns-a1-a6.md)); its iteration order is unspecified. Need order or index access: a `List` where each member stores its index and removal swaps the last element into the gap.
- `GetEnumerator` returns the struct enumerator, so `foreach` doesn't allocate. Don't expose the set as an interface (boxed enumerator) or the mutable collection. Members must not join or leave during iteration.
- An asset can't serialize scene objects: a serialized list shows "Type mismatch" in the Inspector. Keep the collection non-serialized, as above.
- The owner calls `Clear()` at session start; with domain reload off the set keeps last session's (destroyed) entries.

## Extendable enum

A category (damage type, item slot) as thin SO assets compared by reference instead of a C# `enum`. Designers add a value by creating an asset; data and logic go on the asset (`public bool Beats(Hand other) => other.Weakness == this;`) instead of lookup tables. Asset references don't survive saves or network messages: give each asset a stable serialized id and resolve ids through a table built once at load.

## Input reader

An SO wraps the Input System's `InputAction`s (implementing the generated actions interface) and re-raises plain C# events (`event Action<Vector2> MoveChanged`). Consumers reference the reader asset and subscribe in `OnEnable`; rebinding or replacing actions changes only the reader. An anti-corruption layer ([module collaboration](patterns-collaboration.md)); overkill for a small game.

## Debugging event channels

- A `[CustomEditor(typeof(VoidEventChannel))]` with `DrawDefaultInspector()` plus a "Raise Event" button calling `Raise()` lets you fire a channel by hand in Play Mode. Channels with a payload keep a serialized debug value that the button passes.
- The channel may log its registered listeners for tracing who reacts. Editor scripts live in an Editor-only assembly; debug fields and logs stay inside `#if UNITY_EDITOR`.
