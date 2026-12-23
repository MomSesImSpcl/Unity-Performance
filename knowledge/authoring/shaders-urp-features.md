## URP Renderer Features: full-screen passes, Render Objects, render graph

Open when: adding a custom post effect or full-screen shader, x-ray/silhouette or stencil effects, or writing a Renderer Feature in C#.

Features live on the active Universal Renderer Data asset (Add Renderer Feature). Costs: [Post-processing](../rendering-engine/post-processing.md), framebuffer fetch and pass merging: [URP settings](../rendering-engine/urp-settings.md). [Decals and materials](shaders-decals-materials.md).

**Full-screen effect, no code** (urp p145–146)
1. Create > Shader Graph > URP > Fullscreen Shader Graph. URP Sample Buffer node: Blit Source = current color; also Normal World Space, Motion Vectors.
2. Add **Full Screen Pass Renderer Feature**: Pass Material, Injection Point, Requirements (Depth, Normal, Motion when sampled); Fetch Color Buffer adds a copy pass.
- Edge outline (shadersvfx p41–43): sample normals and color at ±(`Thickness` ÷ Screen size) around Screen Position, sum the Length of the differences, Step against thresholds, Saturate, Lerp to `OutlineColor`.

**Render Objects: character silhouette behind walls** (urp p107–108)
1. Put the character on layer `SeeBehind`; remove it from Opaque Layer Mask.
2. Render Objects #1: AfterRenderingOpaques, Layer Mask SeeBehind, Override Material = flat silhouette material, Depth Test Greater, Write Depth off.
3. Render Objects #2: same layer, no overrides (draws the visible character).

**Stencil x-ray lens** (shadersvfx p14–19)
1. Lens shader writes nothing visible (`ColorMask 0`, `ZWrite Off`); lens on layer `Mask`, hidden object on `SeeThrough`; both removed from Opaque Layer Mask.
2. Render Objects BeforeRenderingOpaques, layer Mask, Stencil Value 1, Compare Always, Pass Replace.
3. Render Objects AfterRenderingOpaques, layer SeeThrough, Stencil Value 1, Compare Not Equal, all Keep. Equal flips it: visible only through the lens.

**Render graph Renderer Feature skeleton** (Unity 6; template: Create > Rendering > URP Renderer Feature)
```csharp
public class TintFeature : ScriptableRendererFeature {
  public Material material;
  public RenderPassEvent injectionPoint = RenderPassEvent.BeforeRenderingPostProcessing;
  TintPass pass;
  public override void Create() => pass = new TintPass { renderPassEvent = injectionPoint };
  public override void AddRenderPasses(ScriptableRenderer r, ref RenderingData d) {
    if (material == null) return;
    pass.material = material; r.EnqueuePass(pass);
  }
  class TintPass : ScriptableRenderPass {
    public Material material;
    public TintPass() => requiresIntermediateTexture = true;
    public override void RecordRenderGraph(RenderGraph g, ContextContainer frame) {
      var res = frame.Get<UniversalResourceData>();
      if (res.isActiveTargetBackBuffer) return;
      var desc = g.GetTextureDesc(res.activeColorTexture);
      desc.name = "_TintTarget"; desc.clearBuffer = false;
      TextureHandle dst = g.CreateTexture(desc);
      g.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(res.activeColorTexture, dst, material, 0), "Tint");
      res.cameraColor = dst; // later passes read dst
    }
  }
}
```
- Namespaces: `UnityEngine.Rendering.Universal`, `UnityEngine.Rendering.RenderGraphModule(.Util)`. The material can use a Fullscreen Shader Graph.
- Custom passes: `AddRasterRenderPass<PassData>`, declare reads (`UseTexture`) and writes (`SetRenderAttachment`), draw in `SetRenderFunc`. Passes with unused outputs get culled.
- Check with Window > Analysis > Render Graph Viewer ("Failed to merge" marks extra passes).
