# Build a useful material inspector

Unity 6.7. Use an inspector to explain the shader's controls, validate combinations and preserve editing behavior. Defaults/ranges belong to a clear property contract; an inspector should not silently convert a project's art direction or overwrite unrelated assets.

For handwritten shaders, `CustomEditor "Namespace.MaterialInspector"` names a ShaderGUI type in an Editor assembly. Override `OnGUI(MaterialEditor, MaterialProperty[])`, find properties by stable reference names and use MaterialEditor/MaterialProperty controls for multi-selection, mixed values and Undo. Keep pipeline-owned state/keywords synchronized through that pipeline's supported GUI validation path when applicable.

A MaterialPropertyDrawer handles an individual property's UI; a decorator can add a label/help box without replacing the property's control. The installed 17.7 Custom Material Property Drawers sample demonstrates a Remap drawer and HelpBox decorator. Inspect its actual attribute/property setup rather than assuming a copied drawer name is built into Unity.

Group artist controls by purpose: base surface, masks, motion, response and optional detail. Show units (UV fraction, pixels, meters, seconds, IOR), explain neutral values, and expose color/texture references where artists need them. Clamp dangerous denominators/domains in the shader as well; an inspector range does not constrain values written by C#.

Changing a UI label should not rename a serialized property reference. Keep migration paths for renamed properties; do not break existing materials/prefabs by regenerating a shader with unrelated references. Material Variants inherit from their parent, so explain which controls are overridden or locked. [Existing variant workflow](../authoring/shaders-decals-materials.md).

For Graph shaders, use Blackboard categories, property descriptions/ranges and the target's available custom-inspector settings. Keep the graph's generated shader/target validation as the authority for pipeline render-state setup. A generic SurfaceType toggle in a custom GUI does not automatically implement all transparent/depth/shadow keywords and passes.

Test single/multiple materials, Undo/Redo, domain reload, variant inheritance and scene/asset reload. Validate a generated material without requiring a user to click every Inspector control; default serialized values and runtime setters must establish a coherent state too.

Sources: [ShaderGUI](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ShaderGUI.html), [MaterialPropertyDrawer](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/MaterialPropertyDrawer.html), [17.7 drawer samples](https://docs.unity3d.com/Packages/com.unity.shadergraph@17.7/manual/Shader-Graph-Sample-Custom-Material-Property-Drawers.html).
