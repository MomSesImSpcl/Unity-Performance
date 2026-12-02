# Editor windows, menus, gizmos and debug views

Open when: writing an EditorWindow, a MenuItem or context menu, gizmos/Handles, custom icons, or Editor-only helper objects. Inspectors, drawers, attributes, where editor code lives: [Editor tooling](editor-tooling.md).

## Menu items

```csharp
static class LevelMenu
{
    // Ctrl/Cmd+Shift+G.
    [MenuItem("Tools/Level/Snap To Grid %#g")]
    static void Snap()
    {
        Undo.RecordObjects(Selection.transforms, "Snap");
        foreach (var t in Selection.transforms) t.position = Vector3Int.RoundToInt(t.position);
    }

    [MenuItem("Tools/Level/Snap To Grid %#g", true)]
    static bool CanSnap() => Selection.transforms.Length > 0;

    [MenuItem("CONTEXT/Rigidbody/Zero Velocity")]
    static void Zero(MenuCommand c) => ((Rigidbody)c.context).linearVelocity = default;
}
```

- Hotkey suffix: `%` Ctrl/Cmd, `#` Shift, `&` Alt, `_g` a plain key. Optional third argument `priority` orders items.
- `CONTEXT/<Component>/…` adds to that component's ⋮ menu; `MenuCommand.context` is the component.
- In-Editor cheats: a menu item whose validator returns `Application.isPlaying`.
- New asset types: `[CreateAssetMenu]` on the ScriptableObject, not a MenuItem.

## EditorWindow

```csharp
sealed class LevelToolsWindow : EditorWindow
{
    [SerializeField] VisualTreeAsset _layout;
    [MenuItem("Tools/Level/Tools Window")]
    static void Open() => GetWindow<LevelToolsWindow>("Level Tools");
    void CreateGUI() => _layout.CloneTree(rootVisualElement);
}
```

- `CreateGUI` builds the UI Toolkit tree. Serialized window fields survive domain reloads; per-user settings go in `EditorPrefs`.
- Live data: `rootVisualElement.schedule.Execute(Refresh).Every(250)`, not work every repaint.

## Gizmos and Handles

- `OnDrawGizmos` (always) / `OnDrawGizmosSelected` (selected only) for spawn points, triggers, ranges. Set `Gizmos.matrix = transform.localToWorldMatrix` to draw in local space. They only run in the Editor; wrap them in `#if UNITY_EDITOR` to strip the code.
- Keep runtime classes clean: a static `[DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)] static void Draw(Spawner s, GizmoType type)` in the Editor asmdef.
- Interactive editing: `Handles` in the custom Editor's `OnSceneGUI`.

```csharp
void OnSceneGUI()
{
    var s = (Spawner)target;
    EditorGUI.BeginChangeCheck();
    float r = Handles.RadiusHandle(Quaternion.identity, s.transform.position, s.Radius);
    if (EditorGUI.EndChangeCheck()) { Undo.RecordObject(s, "Radius"); s.Radius = r; }
}
```

- Scene view Gizmos dropdown toggles gizmos per type and scales icons; the Game view has its own Gizmos toggle.

## Icons

- Per GameObject: the icon button at the top-left of the Inspector (labels, or Other… for a texture).
- Per script: `[Icon("Assets/Art/Editor/spawner.png")]` on the class, or set the icon on the script asset. `Gizmos.DrawIcon` loads by name from `Assets/Gizmos`.

## Exposing debug data

- Inspector ⋮ > **Debug** mode shows private serialized fields and internal data. Back to Normal the same way.
- Non-serialized runtime state: a custom Inspector with read-only labels refreshed by `schedule` while `Application.isPlaying`. Don't serialize a field just to see it.

## EditorOnly tag

Objects tagged `EditorOnly` (and their children) are stripped from builds: notes, level-design markers, reference meshes. Runtime references to them are null in the build.
