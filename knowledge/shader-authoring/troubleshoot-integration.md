# Works here, not there: UI, build, renderer, device

Unity 6.7 / URP 17.7. Open when the same shader is right in one place and wrong in another. Wrong everywhere: [surface](troubleshoot-surface.md).

| Symptom | Cause | Fix |
| --- | --- | --- |
| Right in the Editor, wrong or missing in the build | keyword variant or shader stripped | reference the material from a scene or `Resources`; Multi Compile for keywords that only scripts set; Always Included Shaders for `Shader.Find` |
| Tint or fade applied twice (too dark, fades too fast) | graph multiplies by Vertex Color although Canvas and Sprite targets do it | remove the Multiply, or turn on Graph Settings > Disable Color Tint |
| UI ignores fade, Mask or scroll view | not a Canvas shader | [Canvas contract](ui-canvas.md) |
| UI value does not change under a Mask | Mask renders a copy of the material | set values through `IMaterialModifier`: `UiEffectSize.SetFloat` |
| UI Toolkit: children or text show the effect | `-unity-material` is inherited; text input connected | `-unity-material: none` on the children; [Render Type Branch](ui-toolkit.md) |
| Script changes nothing | wrong Reference name, another material instance, or property block and Animator override it | `material.HasProperty`; [runtime control](runtime-control.md) |
| All objects change together | shared material written | `new Material` per object |
| Effect sits differently on each sprite | atlas UV used directly | [atlas UV](../shader-techniques/atlas-uv.md) |
| Sprite black in 2D | Sprite Lit without a Light 2D, or a 3D Lit shader in the 2D Renderer | [sprites](sprites-atlases.md) |
| Additional lights missing in Forward+ or Deferred+ | no cluster keyword or no light loop macro | `#pragma multi_compile _ _CLUSTER_LIGHT_LOOP`, `LIGHT_LOOP_BEGIN`: [lighting](custom-lighting.md). The old name `_FORWARD_PLUS` still works with a warning |
| Object missing or unlit in Deferred | own lighting under the tag `UniversalForward` | tag `UniversalForwardOnly` and a DepthNormalsOnly pass |
| Scene Color gray, Scene Depth empty | Opaque or Depth Texture off in this Quality level's URP Asset; Renderer copies depth too late | turn on; Depth Texture Mode After Opaques; the material must be in the Transparent queue |
| Transparent objects missing in refraction | Scene Color is copied before them | expected; draw them later or fake it |
| No glow in the build or on one camera | HDR off, Post Processing off on the camera, no Bloom override | check all three |
| Different look on the phone | `half` overflow above 65504 or too coarse for UV × large number, other compression | `float` for UV, time, position; test the texture format |
| One eye wrong in VR | full-screen or screen UV without stereo macros | `UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX`, `SAMPLE_TEXTURE2D_X`: [XR](../platforms/xr-shaders.md) |
| Picture upside down in a render texture | flipped projection on Direct3D, Metal, Vulkan | use `GetNormalizedScreenSpaceUV`, not own math |
| Ghosting behind waving objects with TAA or motion blur | no motion vectors for the vertex movement | Additional Motion Vectors > Time Based, or a MotionVectors [pass](passes.md) |

**Which pass or material is really drawn?** Window > Analysis > Frame Debugger: select the draw call; it names shader, pass, keywords, blend state and textures. For the build: Project Settings > Player > Other Settings > Strict shader variant matching logs a missing variant and shows it in magenta.

Sources: URP `Core.hlsl`, `RealtimeLights.hlsl`, `CanvasPass.hlsl`; Manual `class-PlayerSettingsAndroid`.
