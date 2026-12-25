# Numbers: default interface members, loading a ScriptableObject

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. Setup: Unity 6.6, Windows x64 players, Mono and IL2CPP (Master for the interface calls), i7-5930K for the ScriptableObject load.

## Default interface members

Rule: [default interface members](../knowledge/coding/design-patterns.md#default-interface-members).

- C# 8 default interface members (they compile and run on Unity 6.6 Mono and IL2CPP; through a class the call is ordinary interface dispatch, 1.7 ns on Mono and 2.9 ns on IL2CPP Master in Windows x64 players, the same for a default and an overriding member) can share a little behaviour without a base class, but hold no instance fields.
- On a struct a default member the struct does not implement runs on a boxed copy of `this`, so changes it makes are lost; called through a constrained generic it boxes the struct on every call (32 B; always on Mono, 93-96 ns per call; on IL2CPP Master only when the default body uses `this`, 78-79 ns), so in hot struct code implement the member in the struct.

## Loading a ScriptableObject

Rule: [saves, JSON and mods](../knowledge/coding/scriptableobjects.md#saves-json-and-mods).

- Loading an SO asset avoids the temporary objects of text parsing, but deserialization still allocates the asset's managed arrays and strings, once per load: a `Resources.Load` of an SO holding 100 16-char ASCII strings and a `List<int>` of 1,000 allocated about 11.8 KB (28-38 µs) in Mono and IL2CPP Windows x64 players (Unity 6.6, i7-5930K), all at load (reading the fields afterwards added 0 B).
