# Diagnose setup, cameras and resource ownership

Unity 6.7. Start at the first missing contract; inspect effective camera state, pass order and actual inputs. [Image symptoms](troubleshoot-image.md), [existing diagnosis/tools](../post-processing/postfx-diagnosis.md).

| Symptom | Diagnostic → corrective action |
| --- | --- |
| No effect | Check camera post toggle, active renderer, Volume mask/layer/trigger, profile, component active, parameter overrideState and neutral value; debug one obvious override first |
| Wrong Volume blend | Inspect effective camera stack, priorities, local collider/blend region, weight, same-priority ties and discrete parameter types; [Volume contract](volumes.md) |
| Wrong camera/player | Check mask/trigger/viewport and global versus per-camera material/history state; separate player ownership |
| Effect repeated | Count feature instances and processed cameras/events; Base-only isn't final-stack processing; filter/compose deliberately |
| UI also blurred/graded | Identify UI mode/panel/camera composition; move sharp UI later or use an explicit world capture, not a stronger blur mask |
| Depth/normal/motion absent | Request the specific input before scheduling; inspect actual event/renderer and contributing geometry; transparent data may be absent |
| Pink shader | Read compiler messages, target/pipeline tag/includes/pass and build variant; assigned material is not compile success |
| Black screen | Verify valid source/destination, pass index, shader output, finite math and distinct read/write; debug a pass-through sample first |
| Render Graph validation | Declare each texture read/write/attachment, avoid same-resource feedback, reject backbuffer sampling, import owned histories in this graph; no retained transient handles |
| Material/texture leak | Audit repeated Create, replacement, disable, stale-camera histories and Dispose; destroy only owned data |
| Scene View differs | Match camera-type filtering, Scene View post toggle, trigger/projection/output and intended preview policy |
| Editor works, build fails | Serialize shader/compute/material references, include runtime variants and inspect Player initialization/logs; Shader.Find in Editor is not inclusion |
| LUT assigned but inert | Validate N²×N size matches URP asset, nonsRGB 2D format and Contribution/override state; [LUT](lut-authoring.md) |

Do not “fix” unknown resource order by turning on Requirements Everything or copying camera color several times. Use Frame Debugger/Render Graph Viewer to identify the actual missing input/order, then request the correct contract. These tools are recommended diagnostic routes; their mention is not a claim that this research ran a Frame Debugger session.

Custom templates have a declared camera/output scope; adapt that scope before enabling camera stacks/XR. Defaults cached by the Volume system are not animated profiles. Record exact versions/API, minimal scene, expected outcome and first failing stage. [Validation](validation.md), [existing custom-pass rules](../post-processing/custom-postfx-render-graph.md).

Sources: [6.7 Full Screen Pass](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass), matching core/URP 17.7 source.
