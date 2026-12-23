# Screen inputs and selective effect masks

Unity 6.7. Name the source/representation/space of every input before composing effects. A renderer setting, texture binding and valid content at the chosen event are separate requirements.

| Input | Meaning / limitation |
| --- | --- |
| Blit Source/current color | Camera image at the pass event; includes only already-rendered content |
| Opaque Texture | URP opaque copy; excludes later transparents/UI and is not interchangeable with current color |
| Depth | Raw device/linear eye/world distance must be distinguished; transparent objects may be absent |
| Normal | Use pipeline decoder and declared space; do not assume RGB texture color or every sprite/transparent contributes |
| Motion | Previous/current projection convention, jitter and units/sign matter; missing deformation/transparent vectors cause artifacts |
| Object mask/ID | Explicit rendered selection/classification data; cannot be recovered reliably from scene color alone |
| Stencil | Shared renderer bits, writer/read masks and draw ordering; bind the actual depth-stencil attachment when needed |
| History | Owned previous image with matching camera, descriptor and validity; not a graph TextureHandle saved across frames |

**Scalar masks:** circle/ring from aspect-correct local screen distance; directional plane from dot(centeredUV,direction); depth/world band from reconstructed position; luminance threshold in a declared color domain; color-distance mask with a smooth tolerance. Use Step for a hard boundary, Smoothstep with ordered limits for a soft one; guard equal endpoints. A screen-centered ring is not a surface Fresnel term without normals/view data.

**Graph:** source scalar → Remap/Saturate → Smoothstep or authored linear mask texture → Multiply effect strength → Lerp(original,effect,T). Separate opacity, identity mask and emissive contribution. In HLSL equivalent `lerp(src,processed,saturate(mask*strength))`, preserving original alpha when required.

Selection/occlusion needs an owned mask/ID/depth pass or reserved stencil route; compare selected depth to scene depth for visible/hidden policy. A luminance mask cannot tell one bright object from another. Respect transparency/coverage of masked geometry. [Selection recipe](../post-processing-recipes/selection-occlusion.md).

Camera-relative world positions need absolute conversion for anchored world masks; screen coordinates need viewport, RTHandle scale/bias, render-scale and eye handling. Sample neighbor offsets in actual source pixels, not assumed display dimensions. [Depth/world](depth-world.md), [distortion](distortion.md).

Debug each input as a labeled view; test flat masks 0/1, gradients, thin shapes, overlapping writers, source missing/background and two cameras. Existing [render state](../shaders/shaderlab-render-state.md), [sampling](../shaders/texture-sampling.md) and [screen-space algorithms](../post-processing/screen-space-effects.md) remain authoritative.

Sources: [6.7 Full Screen Pass inputs](https://docs.unity.com/en-us/engine/6000.7/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass), matching URP depth/normal/motion helpers.
