# Build or describe a Shader Graph

Unity 6.7 / Shader Graph 17.7. Open when the result is a graph, or when you explain one to the user node by node. Create it from a template (Create > Shader Graph > From Template), not from an empty graph: the template already has the right target, texture and tint. From a script: [editor assets](editor-assets.md). Ready Sub Graphs come with the package: Depth Fade, SoftParticles, Particle Distortion, HeightMask, FlowMap Sample, Sample Flipbook.

**Graph Settings** (Graph Inspector, URP)

| Setting | Typical |
| --- | --- |
| Material | Lit, Unlit, Decal, Sprite …, Canvas, UI, Fullscreen; can be changed later |
| Surface Type | Opaque. Transparent shows Alpha and Blending Mode (Alpha, Premultiply, Additive, Multiply) |
| Alpha Clipping | on for dissolve, leaves, fences; adds Alpha Clip Threshold |
| Render Face | Both for cards, leaves, banners |
| Override Depth | off. On to set Depth Test Always (visible through walls) or Write Depth on for a transparent shell |
| Cast Shadows, Receive Shadows | off for glow and holograms |
| Additional Motion Vectors | Time Based when the vertices move by Time |
| Allow Material Override | on to choose surface and blend per material |

**Where results go**
- Surface color: Base Color. In a Lit graph glow goes to **Emission** (HDR color × mask), never to Base Color. Unlit has no Emission: add the glow to Base Color.
- Shape movement: Position (Object space) in the Vertex block. Its pass-through is Position node, Space Object. Correct the normal too: [vertex motion](../shader-techniques/vertex-deformation.md).
- Normal map: Sample Texture 2D with **Type Normal** → Normal Strength → Normal (Tangent Space).

**Properties**: set the Reference in Node Settings by hand (`_Dissolve`), it is what scripts use. Slider mode with range, HDR mode for glow colors. Group in Blackboard categories. For sprites and Canvas images the texture Reference must be `_MainTex`.

**Describe a graph so that somebody can rebuild it**: one line per chain, with node names from the Create Node menu, port names and values.

```text
UV → Tiling And Offset (Tiling 4,4; Offset = Time × _Speed) → Gradient Noise (Scale 6) → A
A, _Dissolve → Step (Edge = _Dissolve, In = A) → Alpha
A - _Dissolve → Divide by _EdgeWidth → Saturate → One Minus → Multiply _EdgeColor → Emission
```

Then list Graph Settings, properties with default, and where the parts are connected in the Master Stack.

**More than about 25 nodes of math**: write one [Custom Function or reflected node](subgraphs-functions.md); it is easier to check and to change.

**Differences from the preview**: the node preview has no scene lights beyond a main light, no camera textures, no atlas and no UI tint. Scene Depth and Scene Color need Depth Texture and Opaque Texture in the URP Asset.

**What goes wrong**
- Change is not visible in the scene: Save Asset not pressed.
- Pattern stands still in the Scene view: turn on Always Refresh in its effects menu.
- Alpha has no effect: Surface Type Opaque and Alpha Clipping off.
- Pink node: port types do not fit, or a Custom Function has an error; hover over the badge.

Costs of nodes and keywords: [graph performance](../shaders/shader-graph-performance.md). Ready graphs: Package Manager > Shader Graph > Samples: Feature Examples, Production Ready Shaders, Node Reference (one graph per node).

Sources: URP `UniversalTarget.cs`, `UniversalLitSubTarget.cs`; Shader Graph `Graph-Settings-Tab`, `Create-Node-Menu`.
