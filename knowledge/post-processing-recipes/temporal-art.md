# PPA-22: Afterimages, long exposure and history-based art

Follow [conventions](conventions.md) and [per-camera history contract](../post-processing-authoring/temporal-history.md). Goal: controlled trails/persistence/feedback. Inputs: current image, valid owned previous/history image, optional object/depth/motion mask and a declared color/time domain.

**Controls:** `_Retention` [0,1), `_DecaySeconds` >0, `_HistoryStrength` [0,1], `_WarpPixels`, `_Reset`, selection mask. Artistic start: retention 0.5 for a visible short diagnostic trail; product persistence should use time-based decay, e.g. retention=exp(-dt/tau), and be tuned at varied frame rates.

**Graph:** sample current and old history, optional masked/warped history UV, Lerp by bounded retention → new output; write a distinct history target and swap afterward. HLSL same. Initialize first frame from current; don't blend with uninitialized memory. A graph sampling a Texture2D does not allocate/update persistent history itself.

**Variants:** frame blending/persistence retains old color; temporal trails/motion echoes may use a selected-object mask so the whole background doesn't smear; afterimages can be separate actor geometry snapshots; long exposure accumulates defined weighted radiance/time; temporal feedback recursively warps/grades history; history-based distortion uses an old picture as an explicit source. Datamosh-inspired art is [separately scoped](glitch.md).

**Reprojection/denoising:** valid motion/matrices/jitter, prior UV and depth/normal/disocclusion rejection are required for scene-aligned reuse. Neighborhood clamps reduce ghosts but need a real algorithm. A stationary screen lerp is not a temporal denoiser just because noise looks smoother. [Existing temporal algorithms](../post-processing/temporal-aa-upscaling.md).

Low: short current-frame motion cue or selected afterimage geometry; richer: bounded per-camera RTHandles/history, reprojection and explicit mask/flow. Runtime resets on cut/teleport, descriptor/output/projection changes, disable, scene reload and owner replacement. Remove stale camera entries; don't store transient TextureHandles across frames.

Verify a known red→blue→green sequence, identity/current-only endpoint, first frame/reset, camera A/B isolation, frame-rate changes, resize and transparent motion. Persistent ghosts after a cut suggest invalid history/reset; camera cross-talk suggests shared ownership; frame-dependent trail length suggests raw fixed retention. [Existing resource/architecture guidance](../post-processing/custom-postfx-render-graph.md).

Sources: [8izips history study](https://github.com/8izips/PostProcessingURP) (source review only), [existing temporal findings](../post-processing/temporal-aa-upscaling.md).
