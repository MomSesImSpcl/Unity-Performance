## Script templates and test assemblies

Use when: the user asks to set up project script templates or EditMode/PlayMode test assemblies.

### Steps

1. **Check** `Assets/ScriptTemplates/` and the editor version (`ProjectSettings/ProjectVersion.txt`). Unity 6 renamed the built-in templates; an override with a pre-Unity 6 name is ignored without an error.
2. **File naming:** `<order>-<Menu>__<Submenu>-<DefaultName>.<ext>.txt`, e.g. `1-Scripting__MonoBehaviour Script-NewMonoBehaviourScript.cs.txt` (Unity 6; earlier `81-C# Script-NewBehaviourScript.cs.txt`). Lower order sorts higher in Assets > Create; `__` nests submenus. The built-in name replaces that menu entry; a new name adds one. Copy built-ins from the editor's `Data/Resources/ScriptTemplates` (macOS: `Unity.app/Contents/Resources/ScriptTemplates`) into the project; never edit the editor's copies (they affect every project and are lost on upgrade). Keep only the templates you change. If a change does not show, restart the Editor.
3. **Tokens:** `#SCRIPTNAME#` (the typed file name, used as class name), `#NOTRIM#` (keeps the line's whitespace), `#ROOTNAMESPACEBEGIN#`/`#ROOTNAMESPACEEND#` (wrap the body in `namespace <root>`; dropped when no root namespace is set). Root namespace: the owning `.asmdef`'s `rootNamespace`, else Project Settings > Editor > C# Project Generation (`EditorSettings.asset` → `m_ProjectGenerationRootNamespace`). Keep `#ROOTNAMESPACEBEGIN#` indented four spaces like the built-in.
4. **Content** follows the project's code style: its header (if it uses one), its doc comment format ([documentation](../coding/new-class.md#documentation-hard-rule)) and no empty `Update` ([code hygiene](../coding/lifecycle.md#empty-callbacks)). Example:
   ```
   using UnityEngine;

       #ROOTNAMESPACEBEGIN#
   /// <summary>
   /// TODO: what this component does.
   /// </summary>
   public class #SCRIPTNAME# : MonoBehaviour
   {
       #NOTRIM#
   }
   #ROOTNAMESPACEEND#
   ```
   Whether to have a header (author and date duplicate Git history) is the owner's call.
5. **Custom tokens** (e.g. `#CREATIONDATE#`): an Editor-only `AssetModificationProcessor` with `static void OnWillCreateAsset(string path)`: strip `.meta` from the path, only handle `.cs`, read the file, replace tokens, write it back, `AssetDatabase.Refresh()`. An author token from `Environment.UserName` writes local user names into the repo: ask first.
6. **Test assemblies** (package `com.unity.test-framework`): Window > General > Test Runner, or Assets > Create > Testing > Test Assembly Folder. EditMode: an `.asmdef` for the Editor platform only, with `overrideReferences` and `nunit.framework.dll`, referencing `UnityEngine.TestRunner`, `UnityEditor.TestRunner` ([example](../coding/project-structure.md#code-that-can-be-tested-without-a-scene)). PlayMode: a separate `.asmdef` for the players you test on, without `UnityEditor.TestRunner`. Add the define constraint `UNITY_INCLUDE_TESTS`. Tests reach game code only through its `.asmdef` (Assembly-CSharp cannot be referenced), so game code needs assemblies first: in an existing project the split is the owner's decision ([when it is worth it](../coding/project-structure.md#assembly-definitions-when-to-split-and-which-way-references-point)).
