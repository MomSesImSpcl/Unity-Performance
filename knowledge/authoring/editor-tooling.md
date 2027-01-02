# Editor tooling: attributes, custom Inspectors, Property Drawers

Open when: adding Inspector attributes, writing a custom Inspector or Property Drawer. Windows, menus, gizmos: [Editor windows, menus, gizmos](editor-tooling-windows-gizmos.md).

## Where editor code lives

- Anything using `UnityEditor` goes in an `Editor` folder, so it never ships. The folder is enough while the code it uses is in `Assembly-CSharp`, which an own assembly could not reference. Below an `.asmdef` it needs an assembly of its own whose platform is **Editor only** and that references the runtime one ([Editor code](../coding/project-structure.md#editor-code-and-assembly-definitions)). Editor-only bits inside runtime classes go in `#if UNITY_EDITOR`.
- Custom attribute *classes* (`: PropertyAttribute`) live in the runtime code; their drawers in the Editor code.

## Inspector attributes (no editor code needed)

- `[EditorHeader("Movement")]` before the first field of a group; `[Space(8)]` for a gap.
- `[EditorTooltip("…")]` on every serialized field; it replaces the `<summary>` ([documentation rule](../coding/new-class.md#documentation-hard-rule)). Both stay out of the build, unlike Unity's `[Tooltip]` and `[Header]` ([where they come from](../coding/serialized-fields.md#tooltips-and-headers)).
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

<!-- corrected line, replaces "new PropertyField(property) inside a drawer for that same property recurses: draw its children instead." -->
- Drawer for an **attribute**: `return new PropertyField(property)` draws the field with its next drawer (the one of its type, or of the next attribute such as `[Range]`), it does not recurse. Drawer for a **type**: draw the children of the property.

## Show a field only under a condition: [ShowIf] attribute

For settings that mean nothing in another mode (angle only for a cone, all fields of an effect only if it is on). Runtime code:

```csharp
using UnityEngine;

/// <summary>Shows a field only while another field of the same object has one of the values; without values: while it is true or set.</summary>
public sealed class ShowIfAttribute : PropertyAttribute
{
    public string Field { get; }
    public object[] Values { get; }

    public ShowIfAttribute(string field, params object[] values) : base(applyToCollection: true)
    {
        Field = field;
        Values = values;
    }
}
```

Editor folder:

```csharp
using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(ShowIfAttribute))]
sealed class ShowIfDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        var rule = (ShowIfAttribute)attribute;
        string path = property.propertyPath;
        string owner = path.Substring(0, path.LastIndexOf('.') + 1);   // also inside a list of classes
        SerializedProperty condition = property.serializedObject.FindProperty(owner + rule.Field)
            ?? property.serializedObject.FindProperty($"{owner}<{rule.Field}>k__BackingField");   // [field: SerializeField]
        if (condition == null) return new HelpBox($"ShowIf: there is no field {rule.Field}", HelpBoxMessageType.Error);

        var field = new PropertyField(property);                   // drawn by the next drawer of the field, for example [Range]
        void Refresh(SerializedProperty c) => field.style.display = Shows(rule, c) ? DisplayStyle.Flex : DisplayStyle.None;
        Refresh(condition);
        field.TrackPropertyValue(condition, Refresh);
        return field;
    }

    private static bool Shows(ShowIfAttribute rule, SerializedProperty condition)
    {
        if (condition.hasMultipleDifferentValues) return true;
        if (condition.propertyType == SerializedPropertyType.ObjectReference) return condition.objectReferenceValue != null;
        int current = condition.propertyType == SerializedPropertyType.Boolean ? Convert.ToInt32(condition.boolValue) : condition.intValue;
        if (rule.Values.Length == 0) return current != 0;
        foreach (object value in rule.Values)
            if (Convert.ToInt32(value) == current) return true;
        return false;
    }
}
```

Use: `[SerializeField, ShowIf(nameof(_shape), Shape.Cone), Range(0, 90)] private float _angle;`

- `applyToCollection: true`: without it an attribute on a list belongs to each element, and the empty list stays in sight.
- **Write `ShowIf` before the other drawer attributes** of the field. Behind `[Range]` it does nothing: the first drawer draws the field, and the one for `[Range]` asks no further one.
- `[EditorHeader]` and `[Space]` are not hidden with the field. Put them on a field that is always there.
- A hidden field keeps its value and still goes into the build. An asset in a hidden field is loaded with the scene.
- More than two or three modes with own fields each: a class per mode with `[SerializeReference]`, next section.

## Choose the class of a [SerializeReference] field in the Inspector: type picker

`[SerializeReference]` stores any class that fits the field (a list of effects, conditions, AI actions), but the Inspector offers no way to create one. The attribute is empty (`public sealed class TypePickerAttribute : PropertyAttribute { }`), the drawer builds the menu:

```csharp
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(TypePickerAttribute))]
sealed class TypePickerDrawer : PropertyDrawer
{
    private const string None = "None";

    public override VisualElement CreatePropertyGUI(SerializedProperty property)
    {
        if (property.propertyType != SerializedPropertyType.ManagedReference) return new HelpBox("TypePicker needs [SerializeReference]", HelpBoxMessageType.Error);

        List<Type> types = Fitting(FromUnityName(property.managedReferenceFieldTypename));
        var names = new List<string> { None };
        foreach (Type type in types)
        {
            string name = ObjectNames.NicifyVariableName(type.Name);
            names.Add(names.Contains(name) ? $"{name} ({type.FullName})" : name);
        }

        var root = new VisualElement();
        var menu = new DropdownField(property.displayName, names, 0);
        var values = new VisualElement { style = { paddingLeft = 15 } };
        root.Add(menu);
        root.Add(values);
        menu.SetEnabled(!property.serializedObject.isEditingMultipleObjects);

        string shown = null;
        void Refresh(SerializedProperty reference)
        {
            if (reference.managedReferenceFullTypename == shown) return;   // a value inside changed: rebuilding would take the cursor out of the field
            shown = reference.managedReferenceFullTypename;
            menu.SetValueWithoutNotify(names[types.IndexOf(FromUnityName(shown)) + 1]);
            values.Clear();
            SerializedProperty child = reference.Copy(), end = reference.GetEndProperty();
            for (bool enter = true; child.NextVisible(enter) && !SerializedProperty.EqualContents(child, end); enter = false) values.Add(new PropertyField(child.Copy()));
            values.Bind(reference.serializedObject);
        }
        menu.RegisterValueChangedCallback(_ =>
        {
            property.managedReferenceValue = menu.index > 0 ? Activator.CreateInstance(types[menu.index - 1], nonPublic: true) : null;
            property.serializedObject.ApplyModifiedProperties();
            Refresh(property);
        });
        Refresh(property);
        root.TrackPropertyValue(property, Refresh);                 // Undo, Reset, a preset
        return root;
    }

    // Classes that Unity can store and create: [Serializable], not abstract, not generic, no asset or component, constructor without parameters.
    private static List<Type> Fitting(Type field)
    {
        var types = new List<Type>(TypeCache.GetTypesDerivedFrom(field)) { field };
        types.RemoveAll(t => t.IsAbstract || t.IsInterface || t.IsValueType || t.ContainsGenericParameters || !t.IsSerializable || typeof(UnityEngine.Object).IsAssignableFrom(t)
            || t.GetConstructor(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic, null, Type.EmptyTypes, null) == null);
        types.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
        return types;
    }

    // "assembly namespace.outer/inner"; empty for null
    private static Type FromUnityName(string name)
    {
        int space = name.IndexOf(' ');
        return space < 0 ? null : Type.GetType($"{name.Substring(space + 1).Replace('/', '+')}, {name.Substring(0, space)}");
    }
}
```

Use: `[SerializeReference, TypePicker] private IEffect _onHit;` or `List<IEffect>`.

- Only `[Serializable]` classes: others are created and then not saved.
- **A new list element is null**, not a copy of the one before it: whoever adds a row still has to choose its class. Code that runs through the list skips null.
- **Renamed or moved classes** load as null, because the asset holds assembly, namespace and name as text. The data stays in the file: put `[MovedFrom]` on the class ([assemblies](../coding/assemblies-packages.md)).
- Choosing another class throws the old values away. Undo brings them back.
- [What SerializeReference costs](../coding/serialized-fields.md#interfaces-and-subclasses-serializereference). If the same data is used in many places, a ScriptableObject per effect is the better form.

## Stop the build when a reference is empty: [Required] and a build check

`if (_door == null)` in `Awake` finds an empty reference when a player opens that scene. A check in the build finds it before. Runtime code:

```csharp
using System;

/// <summary>An empty reference stops the build. Only for fields of components and ScriptableObjects.</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class RequiredAttribute : Attribute
{
    /// <summary>The reference points into the scene, so it is always empty in the prefab itself.</summary>
    public bool SceneOnly { get; set; }
}
```

Editor folder:

```csharp
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// <summary>Stops the build when a [Required] field is empty in a scene of the build, a prefab or a ScriptableObject. In Play mode it logs the empty fields of every scene that loads.</summary>
[BuildCallbackVersion(1)]
public sealed class RequiredCheck : IPreprocessBuildWithReport, IProcessSceneWithReport
{
    private static readonly Dictionary<Type, List<FieldInfo>> s_fields = new();

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        var problems = new List<string>();
        foreach (FieldInfo field in TypeCache.GetFieldsWithAttribute<RequiredAttribute>())
            if (!typeof(Object).IsAssignableFrom(field.DeclaringType) || !typeof(Object).IsAssignableFrom(field.FieldType))
                problems.Add($"{field.DeclaringType}.{field.Name}: [Required] only sees references in components and ScriptableObjects");
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab t:ScriptableObject", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Object asset = AssetDatabase.LoadMainAssetAtPath(path);
            if (asset is GameObject prefab) AddEmpty(prefab, path, false, problems);
            else if (asset != null) AddEmpty(asset, path, false, problems);
        }
        Stop(problems);
    }

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        var problems = new List<string>();
        foreach (GameObject root in scene.GetRootGameObjects()) AddEmpty(root, scene.path, true, problems);
        if (report != null) Stop(problems);
        else foreach (string problem in problems) Debug.LogError(problem);   // Play mode
    }

    private static void AddEmpty(GameObject root, string place, bool inScene, List<string> problems)
    {
        foreach (MonoBehaviour component in root.GetComponentsInChildren<MonoBehaviour>(true))
            if (component != null) AddEmpty(component, $"{place}, {component.name}", inScene, problems);   // null: the script is missing
    }

    private static void AddEmpty(Object owner, string place, bool inScene, List<string> problems)
    {
        Type type = owner.GetType();
        if (!s_fields.TryGetValue(type, out List<FieldInfo> fields))
        {
            fields = new List<FieldInfo>();
            for (Type t = type; t != null && t != typeof(MonoBehaviour); t = t.BaseType)   // private fields of a base class are only found on that class
                foreach (FieldInfo field in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    if (field.IsDefined(typeof(RequiredAttribute))) fields.Add(field);
            s_fields.Add(type, fields);
        }
        foreach (FieldInfo field in fields)
        {
            if (!inScene && field.GetCustomAttribute<RequiredAttribute>().SceneOnly) continue;
            if (field.GetValue(owner) as Object == null) problems.Add($"{place}: {type.Name}.{field.Name} is empty");   // also true for a deleted asset
        }
    }

    private static void Stop(List<string> problems)
    {
        if (problems.Count > 0) throw new BuildFailedException(string.Join("\n", problems));
    }
}
```

Use: `[SerializeField, Required] private AudioClip _shot;` and `[SerializeField, Required(SceneOnly = true)] private Transform _camera;`

- **`SceneOnly`** for references into the scene: they are always empty in the prefab, only the instance in the scene has them.
- Throw `BuildFailedException`. A logged error stops only builds in strict mode.
- `OnProcessScene` also runs when a scene loads in Play mode, there with `report == null`: log instead of throwing.
- `OnPreprocessBuild` runs for player builds only. For AssetBundles and content directories use `IPreprocessBuildWithContext`.
- **Raise `[BuildCallbackVersion]`** when the check changes, or Unity takes scenes from its cache without calling it.
- **A base prefab that only its variants fill in is reported too**: put a default into it. Assets inside another asset (sub-assets) are not checked.
- Fields of nested classes are not seen; the check says so in the build instead of leaving them out silently.
- Not for references that may be empty. A check that everybody has to silence is worse than none.

Sources: https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PropertyAttribute-applyToCollection.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IProcessSceneWithReport.OnProcessScene.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.IPreprocessBuildWithReport.OnPreprocessBuild.html
