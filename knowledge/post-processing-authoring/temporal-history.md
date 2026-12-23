# Temporal feedback and per-camera history

Unity 6.7. Current image, previous image, accumulated exposure and reprojected history are different resources/models. Graph textures live for a camera graph/frame; persistent histories must be owned textures/RTHandles imported into the current graph. [Existing temporal authority](../post-processing/temporal-aa-upscaling.md).

**Simple feedback:** `output=lerp(current,history,retention)`, retention [0,1). Graph samples both textures and Lerps; HLSL equivalent. First valid frame copies current into history. Read old history and write a distinct destination, then swap only after the scheduled work completes. A stable exponential retention can use `exp(-dt/tau)` for tau>0 so persistence doesn't depend arbitrarily on frame rate.

**Ownership:** history key identifies camera/view (and eye/slices as required), dimensions, format, viewport/output domain and validity. Do not share one texture between split-screen cameras. Reallocate/reset on descriptor changes; clear/copy both sides initially. Remove histories for destroyed/stale cameras and release on feature teardown. Cap/expire cached camera entries; no unbounded camera dictionary.

**Reset events:** first frame, camera cut/teleport, projection/FOV discontinuity, resolution/dynamic-scale change according to the chosen reconstruction, format/output-mode change, scene load, disable/re-enable and effect-state reset. A frozen pause image has a different lifetime than temporal feedback. [Effect lifecycle](effect-lifecycles.md).

**Reprojection:** move history lookup using correctly defined motion vectors/current-previous matrices and jitter. Check sign/units by a known moving marker. Validate previous UV, depth/normal consistency/disocclusion, then reject/clamp history where invalid. Neighborhood clamping/variance/reactive treatment are algorithm choices, not a proof that a frame blend is a denoiser. Transparency/deformation lacking vectors produces ghosts.

**Artistic variants:** long exposure accumulates defined weighted radiance; afterimages can use selected object masks/geometry; datamosh uses intentional history/flow corruption; history-based distortion warps an owned old image. These are not real video-codec datamoshing unless codec state is actually manipulated. Game rewind/time stop needs gameplay state, not just an old picture.

Expose retention/tau, strength, reset and camera policy. Neutral disables accumulation or passes current as defined; retention=1 can freeze stale content indefinitely and needs an explicit mode. Test static input, known color sequence, cut, resize, camera A/B isolation, pause, transparent motion and reset. A screenshot changing proves little without expected sequence/reset assertions.

Sources: [existing history/Render Graph rules](../post-processing/custom-postfx-render-graph.md), [8izips scoped study](https://github.com/8izips/PostProcessingURP) (source review, not runtime acceptance).
