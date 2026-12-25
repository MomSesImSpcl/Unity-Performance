# Numbers: `[SerializeReference]` and serialized dictionaries

Measurements behind the rules, for doubts about a rule. You do not need them to apply it. The setup stands in each sentence.

## `[SerializeReference]`

Rule: [interfaces and subclasses](../knowledge/coding/serialized-fields.md#interfaces-and-subclasses-serializereference).

- In Unity 6.6 Windows x64 players (Mono / IL2CPP, i7-5930K; value-type item data, a quarter of the items a second subclass): `Instantiate` plus `DestroyImmediate` of a component with 16 `[SerializeReference]` items cost 3.5-3.7x the same items inline (48,340 / 32,277 against 13,025 / 9,144 ns); a `JsonUtility` round trip of one item 3-4x (`ToJson` 4,926 / 4,188 against 1,320 / 1,091 ns); and every `FromJsonOverwrite` re-creates the `[SerializeReference]` objects (16 items: 50,803 / 39,071 ns and 573 / 765 B against 8,668 / 8,745 ns and 0 B inline).

## Dictionary fields

Rule: [dictionaries and sets](../knowledge/coding/serialized-fields.md#dictionaries-and-sets).

- Two hand-written `List`s rebuilt into a pre-sized dictionary in `OnAfterDeserialize` load faster: 10,000 `int` entries per `Instantiate` took 0.24 against 1.24 ms on IL2CPP and 0.20 against 0.42 ms on CoreCLR, 100 entries 9.5 against 21 µs and 9.0 against 12 µs (6000.7.1f1, i7-5930K); the lists hold every entry a second time unless you clear them there.
