# Material Inspector for a shader

Unity 6.7. Open when a material needs readable controls, options that show and hide, or keywords that follow a toggle. Attributes in the `Properties` block are usually enough ([list](shaderlab.md)): `[Header(Glow)]`, `[Space]`, `Range`, `[Toggle(_GLOW)]`, `[KeywordEnum(Off, Edge, Full)]`, `[Enum(UnityEngine.Rendering.CullMode)]`, `[HDR]`.

**Write labels with unit and neutral value**: `"Outline width, pixels"`, `"Tone edge, 0 is the middle"`. Group by purpose: base, effect, motion, detail.

**Shader Graph**: Blackboard categories become foldouts; order there is the order in the Inspector. Set per property in Graph Inspector > Node Settings: Tooltip, Range, Show in Inspector, **Custom Attributes**. For example attribute `Remap` with values draws a Vector2 as min/max slider and `HelpBox` draws a note; both scripts are in the Shader Graph sample **Custom Material Property Drawers**. They are project scripts, not part of Unity.

**Own GUI class**, in an Editor folder. Name it in the shader with `CustomEditor "FoilGui"`, or in Graph Settings > Custom Editor GUI:

```csharp
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class FoilGui : ShaderGUI
{
    public override void OnGUI(MaterialEditor editor, MaterialProperty[] properties)
    {
        editor.ShaderProperty(FindProperty("_FoilColor", properties), "Foil color");
        MaterialProperty glow = FindProperty("_UseGlow", properties);
        editor.ShaderProperty(glow, "Glow");
        if (glow.floatValue > 0.5f)
            editor.ShaderProperty(FindProperty("_GlowColor", properties), "Glow color", 1);
        editor.RenderQueueField();
    }

    // Runs on load, on import and after every change in the Inspector.
    public override void ValidateMaterial(Material material)
    {
        CoreUtils.SetKeyword(material, "_GLOW", material.GetFloat("_UseGlow") > 0.5f);
    }
}
```

- `editor.ShaderProperty` brings Undo, multi-selection and Material Variant overrides. Drawing with `EditorGUILayout.Slider` and `material.SetFloat` loses all three.
- Set keywords, blend state and queue in `ValidateMaterial`, not in `OnGUI`: otherwise a material made by script stays wrong until somebody clicks on it.
- For a shader with the property names of URP/Lit call `BaseShaderGUI.SetMaterialKeywords` there: [materials](materials.md).

**Own drawer for one property**: class `RemapDrawer : MaterialPropertyDrawer` is used as `[Remap(0, 1)]`; a class ending in `Decorator` draws an extra line, such as `[HelpBox(Text)]`. The suffix is left out in the shader.

**Keep names stable.** Materials store values by Reference name. Rename the label freely; a changed Reference sets all materials back to the default, unless the old property stays in the shader with `[HideInInspector]` and an Editor script copies its value. A Range limits only the Inspector: guard divisions in the shader with `max(x, 1e-4)`.

**What goes wrong**
- Inspector falls back to the standard look: wrong class name (include the namespace) or a compile error in the Editor folder.
- Toggle changes nothing: the keyword in the attribute and the one in `#pragma shader_feature_local` differ.

Sources: Scripting Reference `ShaderGUI`, `ShaderGUI.ValidateMaterial`, `MaterialPropertyDrawer`; Shader Graph sample Custom Material Property Drawers.
