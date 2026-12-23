# Shaders for UI Toolkit elements

Unity 6.7 / URP only: UI Shader Graph and custom filters do nothing in HDRP or Built-in. A uGUI Canvas graph or `IMaterialModifier` does not work here.

**First choose the tool**

| Wanted | Use |
| --- | --- |
| gradient, rounded corners, shadow | USS: `linear-gradient()`, `border-radius`, `box-shadow`, no shader |
| blurred background behind a panel | USS `backdrop-filter: blur(12px)` with a half-transparent background color; not in World Space |
| blur, tint or gray of an element with its children | USS `filter: blur(4px)` |
| own surface of one element (foil, animated border, meter) | UI Shader Graph, below |
| own image effect on an element with its children (twirl, glitch) | Filter Shader Graph, experimental |

**UI Shader Graph**: Create > Shader Graph > URP > UI Shader Graph, or From Template > UI. Ready examples (meters, buttons, clouds, halftone): Shader Graph sample **UI Toolkit Shaders**.

- One shader draws all parts of an element: backgrounds, images, text and vector art. Put **Render Type Branch** in front of Base Color and Alpha and connect only the inputs you change (`Solid`, `Texture`, `SDF Text`, `Bitmap Text`, `Gradient`). Open inputs keep the normal look, so labels stay readable.
- Effect on the background: **Default Solid** → your color and mask → `Solid`.
- **Element Layout UV** runs 0 to 1 over the element: for shapes, borders, sweeps. **Element Texture UV** with **Sample Element Texture** reads the assigned image, which may lie in an atlas.
- Element opacity is applied by the target (Graph Settings > Automatic Opacity).

**Assign**: USS `-unity-material: url("…/Foil.mat");`, UI Builder field Material, or C#. The property is **inherited by all children**, which then draw the same foil or border with the parent's size. Stop it on the children:

```css
.card { -unity-material: url("project://database/Assets/UI/Foil.mat"); }
.card > * { -unity-material: none; }
```

**Values per element** on one shared material, no copy to destroy. A `MaterialDefinition` read from the style is a copy: change it and assign it again.

```csharp
element.RegisterCallback<GeometryChangedEvent>(e =>
{
    MaterialDefinition look = element.resolvedStyle.unityMaterial;
    look.SetVector("_RectSize", new Vector4(e.newRect.width, e.newRect.height));
    element.style.unityMaterial = look;
});
```

The sample's `UIShaderBinding.cs` clones the material per element instead; such a clone must be destroyed on `DetachFromPanelEvent`. Shapes in real units: `p = (uv - 0.5) * _RectSize.xy`, as in [Canvas shaders](ui-canvas.md).

**Filter Shader Graph**: turn on Project Settings > UI Toolkit > Advanced > Enable Filter Shader Graph, then Create > Shader Graph > URP > Filter Shader Graph. Nodes: **Filter Input** (UV Space Local to read other pixels), **Normalize Filter UV**, **Filter Texel Size**. Assign the generated filter in the element's Filter field in UI Builder.

**What goes wrong**
- Text turns into blocks or gets the pattern: no Render Type Branch, or `SDF Text` connected.
- Effect repeats on every child: inheritance, see above.
- Corners become ellipses: `_RectSize` missing or not updated on resize.
- Clicks land outside the visible shape: shader alpha does not change the click area.

Cost and batching: [filters and materials](../ui/ui-toolkit-filters-materials.md).

Sources: Manual `UIE-USS-SupportedProperties`, `ui-systems/get-started-with-ui-shader-graph`, `create-custom-filter-shader-graph`, `backdrop-filter`; Scripting Reference `UIElements.MaterialDefinition`.
