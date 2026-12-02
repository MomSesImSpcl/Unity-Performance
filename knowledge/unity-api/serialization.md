# Serialization and Inspector data

- **Renaming a serialized field**: add `[FormerlySerializedAs("oldName")]` (namespace `UnityEngine.Serialization`), or every scene, prefab and asset silently loses the value. Keep the attribute until all assets have been re-saved.
- **Polymorphic data**: `[SerializeReference]` serializes a field by its runtime type (managed references), so a field of an abstract class or interface type can hold different plain C# implementations. Not for `UnityEngine.Object` types (those serialize as asset references with `[SerializeField]`).
- **Interfaces are not serialized by `[SerializeField]`.** Options: `[SerializeReference]` for plain C# implementations; or serialize a `UnityEngine.Object` field (a MonoBehaviour or ScriptableObject) and check in `OnValidate` that it implements the interface, then cast once at startup.
- **`OnValidate` validates and clamps Inspector values** (ranges, required references). It runs in the Editor only, on load and on every change, so keep it cheap and side-effect-free: don't modify other objects, create objects or start work from it.

```csharp
[SerializeField] private float _minSpeed = 1f;
[SerializeField] private float _maxSpeed = 5f;

private void OnValidate() => _maxSpeed = Mathf.Max(_minSpeed, _maxSpeed);
```

- **One serialized field, one purpose.** Never reuse a designer's start value as the live value (`health` set in the Inspector and then decremented at runtime): copy it into a separate runtime field. Otherwise ScriptableObject assets get modified in Play Mode and the Editor keeps the changed value.
- **Serialized enums store the integer**, not the name. Give every member an explicit value and only append new members; never insert, reorder or remove one, or every asset that stored the old number now means a different member. Retire a member by keeping its value unused. Categories that designers extend often: [extendable enum assets](../design/scriptableobjects-patterns.md).
- **`[Range(min, max)]` on bounded serialized numbers**: the Inspector shows a slider and can't assign a value outside the range. Code that writes the field isn't checked; `OnValidate` for rules between fields (above).
- **Group related Inspector data in a `[Serializable]` struct or class** (`PlayerStats` with speed, hit points, flags) and serialize one field of that type, instead of many loose fields on the component.
