# SRA-29: Sprite normals, emission and 2D light response

Follow [conventions](conventions.md). URP 2D Renderer Sprite Lit/Custom Lit target is a separate lighting contract from URP Universal Renderer 3D Lit. Select the actual renderer before debugging light response. [Integration](../shader-authoring/sprites-atlases.md).

**Inputs:** sprite color/coverage, normal texture aligned with the sprite/atlas secondary-texture contract, optional emission mask and a 2D light setup using the intended blend styles. `_NormalStrength` >=0 and `_EmissionColor` HDR; suggested normal strength 1/emission intensity 0.5 are artistic starts.

**Graph:** Sprite Lit graph samples supported sprite texture/tint/alpha and decoded normal into the target's normal input; normal pass and 2D light textures are supplied by the target. For custom stylization use Sprite Custom Lit and its supported 2D light data; quantize/remap that response or mix an authored ramp. Do not replace it with Main Light Direction and expect Light2D blend styles/shadows to appear.

**HLSL:** use the installed 17.7 sprite shader/pass pattern, including Universal2D and required normal/forward/editor integration for the chosen features. Retain the renderer's input/tint/alpha/mask macros and matching secondary-texture UV. Adding a normal texture declaration to a generic unlit shader does not register it with the 2D normals pass. [Pass contract](../shader-authoring/passes.md).

Emission can be a controlled unlit contribution blended into the final result with its own mask; it does not automatically light other sprites or trigger bloom. A 3D billboard Lit material is a separate option when actual 3D lights/probes are desired, with different sorting/masking/normal conventions. Sprite refraction requires a supported scene-copy/fullscreen path and appropriate ordering; no default guarantee from the 2D light target.

**Variations:** flat diffuse sprites, normal-mapped surface relief, emissive signs, stylized custom-lit bands and selected unlit UI-like sprites. Low: Sprite Unlit; richer: Sprite Lit normals/blend styles or a custom-lit material. Runtime sets per-sprite state while preserving the renderer's material/secondary texture data.

Verify no-light/one-light/multiple blend styles, normal light moving left/right, SpriteMask, flip X/Y, atlas secondary texture alignment, 2D shadows and intended bloom. A black sprite may be correctly unlit by the scene's Light2D setup; missing normal detail may be a normals-pass/secondary texture issue. [Existing 2D lighting](../2d/2d-animation-lights.md).

Sources: [Unity 2D custom materials](https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/2d-light-custom-material), [2D lighting](https://docs.unity.com/en-us/engine/6000.7/manual/unity2d/2d-urp/2d-index/lights-2d-intro). [Existing verification](../shaders/shader-verification.md).
