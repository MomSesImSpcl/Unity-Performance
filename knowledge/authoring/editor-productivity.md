# Editor productivity

Open when: speeding up Editor work: shortcuts, finding assets, Inspectors, Scene clutter, Play mode setup, script templates, previewing on phone screens. Debugging and tests: [Debugging and testing](debugging-testing.md).

## Shortcuts

- **Edit > Shortcuts** (macOS: Unity > Shortcuts) shows bindings per context (Global, Scene view, tools) and conflicts. Export a profile and import it on other machines to share a team layout.
- Your own rebindable shortcut: `[Shortcut("Level/Snap", KeyCode.G, ShortcutModifiers.Action | ShortcutModifiers.Shift)]` on a static method (`UnityEditor.ShortcutManagement`, Editor asmdef).
- Worth knowing: F frames the selection (Shift+F follows it in Play mode), Shift+H isolates it, Shift+Space or double-clicking a tab maximizes a view, Shift+Alt+A toggles active, V vertex snap, Ctrl/Cmd+K opens Search.

## Unity Search (Ctrl/Cmd+K)

- Type filters: `t:prefab`, `t:texture`, `t:scene`. Provider tokens narrow the scope: `p:` assets, `h:` scene objects, `m:` menus, `set:` settings, `pkg:` packages.
- **Query Builder** (puzzle toggle next to the field) builds filters without the syntax.
- **Save > Save Project** stores a query as a project asset the team shares (unused assets, prefabs by tag); **Save User** keeps it private.

## Inspectors

- Right-click a GameObject, component or asset > **Properties**: a focused Inspector that stays on that item. Open several to compare objects side by side.
- The lock icon freezes an Inspector on its current selection.
- Asset Preview (bottom of the Inspector): drag to rotate models; its dropdown shows UVs, normals and tangents.

## Scene clutter

- **Scene visibility** (eye in the Hierarchy) hides objects in the Scene view only; active state and the game are unchanged. Prefer it to deactivating objects.
- **Pickability** (hand icon) stops Scene view clicks from selecting an object or branch. `[SelectionBase]`: [Editor tooling](editor-tooling.md).
- Shift+H isolates the selection; the Scene view toolbar toggle turns visibility overrides off.
- **Layers** dropdown (toolbar): hide layers such as UI that cover the scene, or lock them against edits.
- **Edit > Selection > Save/Load Selection**: numbered slots for objects you reselect often.

## Play mode

- **Preferences > Colors > Playmode tint**: a strong tint makes it obvious that edits will be lost on exit.
- **Enter Play Mode Settings** (Project Settings > Editor): skipping Domain Reload and/or Scene Reload makes entering Play mode much faster. Without Domain Reload (may be on or off: check it), statics survive between runs; reset session state ([how](../csharp-rules/static-reset-no-domain-reload.md)):

```csharp
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
static void ResetStatics() { s_instance = null; Spawned = null; }
```

- **Device Simulator** (Game view dropdown > Simulator, or Window > General > Device Simulator): phone screen shape, safe area, resolution and orientation. It doesn't simulate device performance or rendering: measure those on hardware.

## Script templates

Create `Assets/ScriptTemplates/` and copy the Editor's templates (`Data/Resources/ScriptTemplates` in the Editor install) there to override them for this project: add the namespace, drop empty `Update`. Restart the Editor to pick them up.

## Misc

- Project Settings > Editor > **Numbering Scheme** sets how duplicates are named (`Enemy (1)`, `Enemy_1`).
- **GameObject > Align With View** moves the selected camera to the Scene view; **Align View to Selected** does the reverse.
