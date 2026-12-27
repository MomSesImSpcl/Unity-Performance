# Drive a shader from C#

Unity 6.7. Open when a script starts a dissolve, fills a bar, follows the pointer or gives each object its own values.

**Which way for which object**

| Object | Way |
| --- | --- |
| all objects with the look change together | one material asset; in the Editor `sharedMaterial.SetFloat` changes the asset file permanently, so use a copy |
| one renderer, own values, animated | `new Material(asset)`, assign to `sharedMaterial`, `Destroy` it in `OnDestroy` |
| many renderers, a few values each | Built-in RP or explicit instancing: `MaterialPropertyBlock`. URP and HDRP: Material Variants or `renderer.SetShaderUserValue`, because a property block takes the renderer out of the SRP Batcher and the GPU Resident Drawer ([values per renderer](../coding/unity-api-calls.md#animator-parameters-shader-properties-and-materials)) |
| many renderers, one number or packed color | `renderer.SetShaderUserValue(uint)` on MeshRenderer, SkinnedMeshRenderer, SpriteRenderer; in HLSL `unity_RendererUserValue`; not saved with the scene |
| the whole scene (wind, player position) | `Shader.SetGlobalVector`; the property must **not** be in the shader's `Properties` block, in a graph set its Scope to Global |
| uGUI Image | `UiEffectSize.SetFloat`: [Canvas](ui-canvas.md) |
| UI Toolkit | `MaterialDefinition`: [UI Toolkit](ui-toolkit.md) |
| Full Screen Pass | the feature's Pass Material |

`renderer.material` makes a hidden copy that you must destroy too. Costs: [draw calls](../rendering-engine/drawcalls-batching.md).

**One-shot effect** (dissolve, flash, reveal): the script drives a 0 to 1 value, the shader has no `_Time` for it. Then it can be paused, reversed and tested at a fixed value.

```csharp
using System.Collections;
using UnityEngine;

public sealed class DissolvePlayer : MonoBehaviour
{
    static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    [SerializeField] Renderer target;
    [SerializeField] float duration = 0.8f;
    Material material;

    void Awake() => target.sharedMaterial = material = new Material(target.sharedMaterial);

    public void Play()
    {
        StopAllCoroutines();
        StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            material.SetFloat(DissolveId, time / duration);
            yield return null;
        }
        material.SetFloat(DissolveId, 1f);
    }

    void OnDestroy() => Destroy(material);
}
```

**Names**: `SetFloat` needs the **Reference** (`_Dissolve`), not the label. A wrong name gives no error; check with `material.HasProperty(id)`. In a graph set the Reference by hand (Node Settings), the generated one is easy to misspell.

**Colors**: `Material.SetColor` converts to linear, `SetVector` does not. HDR colors: multiply the color, `color * 3f`.

**On/off switches**: a Boolean Keyword needs `material.EnableKeyword("_GLOW")` and must be Multi Compile if only scripts switch it; as Shader Feature the build removes it. A Float used as 0 or 1 in a `lerp` avoids that.

**Loops**: `_Time.y` restarts with the scene and stops at Time Scale 0. For motion in a pause menu send `Time.unscaledTime` yourself. Give each object an offset, else all pulse together.

**What goes wrong**
- Value has no effect: script writes to another material than the one displayed, or an Animator or property block overrides it.
- Works in the Editor, not in the build: keyword variant removed.

Sources: Scripting Reference `Material`, `MaterialPropertyBlock`, `MeshRenderer.SetShaderUserValue`, `Shader.SetGlobalVector`.
