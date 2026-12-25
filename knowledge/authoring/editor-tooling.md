# Editor tooling: attributes, custom Inspectors, Property Drawers

Open when: adding Inspector attributes, writing a custom Inspector or Property Drawer. Windows, menus, gizmos: [Editor windows, menus, gizmos](editor-tooling-windows-gizmos.md).

## Where editor code lives

- Anything using `UnityEditor` goes in an `Editor` folder, so it never ships. The folder is enough while the code it uses is in `Assembly-CSharp`, which an own assembly could not reference. Below an `.asmdef` it needs an assembly of its own whose platform is **Editor only** and that references the runtime one ([Editor code](../coding/project-structure.md#editor-code-and-assembly-definitions)). Editor-only bits inside runtime classes go in `#if UNITY_EDITOR`.
- Custom attribute *classes* (`: PropertyAttribute`) live in the runtime code; their drawers in the Editor code.

## Inspector attributes (no editor code needed)

- `[Header("Movement")]` before the first field of a group; `[Space(8)]` for a gap.
- `[Tooltip("…")]` on every serialized field; it replaces the `<summary>` ([documentation rule](../coding/new-class.md#documentation-hard-rule)).
- `[Range(a, b)]`, `[Min(0)]`: bounded numbers ([serialization](../coding/serialized-fields.md)). `[TextArea(2, 6)]` / `[Multiline]` for long strings. `[ColorUsage(showAlpha: false, hdr: true)]` for colors.
- `[HelpURL("https://…")]` on the class: the Inspector's `?` icon opens your doc page.
- `[ContextMenu("Rebuild")]` on a method: runs it from the component's ⋮ menu. `[ContextMenuItem("Reset", nameof(ResetSpeed))]` on a field: right-click entry for that field.
- `[SelectionBase]` on the root's component: Scene clicks pick the root, not a child mesh. `[RequireComponent(typeof(Rigidbody))]` adds the dependency (checked only on add). `[DisallowMultipleComponent]`, `[AddComponentMenu("Game/Spawner")]`.

## Custom Inspector (UI Toolkit)

Override `CreateInspectorGUI`, not IMGUI `OnInspectorGUI`. Bind through `serializedObject` so Undo, prefab overrides and multi-object editing work.

```csharp
[CustomEditor(typeof(Spawner)), CanEditMultipleObjects]
sealed class SpawnerEditor : Editor
{
    public override VisualElement CreateInspectorGUI()
    {
        var root = new VisualElement();
        InspectorElement.FillDefaultInspector(root, serializedObject, this);
        root.Add(new Button(() => ((Spawner)target).Respawn()) { text = "Respawn" });
        return root;
    }
}
```

- The returned tree is bound automatically; add fields with `new PropertyField(serializedObject.FindProperty("_count"))`.
- Changing `target` directly: `Undo.RecordObject(target, "Respawn")` first, or the change isn't undoable or saved.
- Layout from UXML: a `[SerializeField] VisualTreeAsset` on the editor (set as a default reference on the script asset), then `uxml.CloneTree()`. Styling: [UI Toolkit styling](../coding/ui-toolkit-styling.md).

## Property Drawer

Draws one type or attribute everywhere, lists included.

```csharp
[CustomPropertyDrawer(typeof(FloatRange))]
sealed class FloatRangeDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        var row = new VisualElement { style = { flexDirection = FlexDirection.Row } };
        row.Add(new Label(property.displayName) { style = { minWidth = 120 } });
        row.Add(new PropertyField(property.FindPropertyRelative("min"), ""));
        row.Add(new PropertyField(property.FindPropertyRelative("max"), ""));
        return row;
    }
}
```

- Keep no state in drawer fields; read everything from the `SerializedProperty`.
- `new PropertyField(property)` inside a drawer for that same property recurses: draw its children instead.
- IMGUI-only drawers (`OnGUI`) still work in UI Toolkit Inspectors; not the reverse.
