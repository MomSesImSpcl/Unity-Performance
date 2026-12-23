# Author UI Toolkit element shaders

Unity 6.7. UI Shader Graph renders UI mesh elements. **Filter Shader Graph** processes a rendered subtree; choose it separately for effects such as blur. A uGUI Canvas graph/material modifier does not supply the UI Toolkit contract.

Create an installed UI graph/template and use **Render Type Branch** to preserve Solid, Texture, SDF Text, Bitmap Text and Gradient behavior. Disconnected branch inputs keep defaults. To tint only a background, modify Default Solid → desired color/mask → Solid input, then route branch Base Color/Alpha to the Fragment stack. Leave text branches unchanged for readable labels.

Use **Element Layout UV** for a procedural border/shape aligned to the element rectangle; use **Element Texture UV** with **Sample Element Texture** for its assigned image. That texture can also be a font atlas or vector/background resource, so do not feed a generic image distortion into every render type. Source texture UV and layout UV are not interchangeable.

**17.7 sample binding pattern**: assign the material with `element.style.unityMaterial = new MaterialDefinition(material)`. Own a per-element clone when its values must differ; mutate that clone and call `MarkDirtyRepaint()`. On DetachFromPanelEvent release owned resources and clear/rebind the style as appropriate. Reattaching an element must restore valid state; avoid destroying an externally assigned shared material.

For a resizable SDF control, pass contentRect.width/height to an explicit size property after GeometryChangedEvent. The installed ElementSizeBinding writes **`_RectSize`**; its UIShaderBinding shares one owned clone among that element's bindings. Geometry values are panel/local units, not automatically physical screen pixels. Derivative antialiasing and scale-aware radius controls keep the result stable.

Button/hover/progress animation is presentation data: map pointer/focus/interaction events to named properties, without changing layout or game state inside the shader. Shader alpha does not automatically change the element's hit-test shape. A clip or deformed graphic must still agree with intended interaction bounds.

Test real visual elements containing backgrounds, images, vector gradients and text; verify clipping, opacity, resize, detach/reattach and different render targets. UI Toolkit filters and their intermediate rendering costs have [existing guidance](../ui/ui-toolkit-filters-materials.md); keep those separate from the element material.

Sources: [UI Shader Graph introduction](https://docs.unity.com/en-us/engine/6000.7/manual/uitoolkits/uielements/uie-uss/ui-shader-graph/introduction-to), installed `com.unity.shadergraph@17.7.0/Samples~/UITKShaders/Scripts/Runtime/UIShaderBinding.cs` and `ElementSizeBinding.cs`.
