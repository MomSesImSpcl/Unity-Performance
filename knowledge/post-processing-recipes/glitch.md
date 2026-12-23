# PPA-08: Digital interference, holographic screens and datamosh

Follow [conventions](conventions.md). Goal: readable designed digital failure/scan cues. Source color, optional classification mask and owned history/flow are distinct inputs. Glitch does not automatically imply a temporal codec simulation.

**Controls:** `_Strength` [0,1], `_RowScale`, `_CellScale`, `_OffsetPixels`, `_RGBOffsetPixels`, `_EventSeed`, `_Phase`, `_HistoryRetention`. Artistic start: sparse event gates and 1–3 pixel row offsets; stronger global motion/flash needs user intensity controls.

**Graph:** pixel row/cell ID → stable hash/noise → bounded event-time gate → X displacement before source sample. Add masked RGB separation, sparse dropout/palette blocks or scanline pattern as separate layers. HLSL equivalent uses stable row IDs and explicit source dimensions/border policy. Multiplying offsets by a mask is different from fading the already-distorted result; choose the desired transition.

**Holographic screen:** stable scan bands + tint/limited palette + optional edge/rim-like mask + timed noise. A surface Fresnel term needs normals/view vectors; a radial screen vignette is a different facing-inspired cue. Display text often needs a protected mask or later UI layer. [Masks](../post-processing-authoring/masks-inputs.md).

**Datamosh-inspired:** owned previous image sampled through intentional flow/block offsets and mixed with current image; decay/reset policy prevents stale frame lock. It is an artistic history effect, not genuine codec motion-vector/datablock corruption unless a codec is actually involved. [Temporal state](../post-processing-authoring/temporal-history.md). Avoid reading/writing one history target in place.

Low: sparse current-frame row offsets; richer: flow/history regions, object masks and controlled chroma filtering. Runtime seeds an event once, drives its envelope and cleans up/resets on cut/disable/resize. Per-camera state prevents one player's corruption leaking into another view.

Verify strength 0 identity, sparse gate/row boundaries, exact reset, known history sequence, text, aspect and all source edges. Full-screen jitter often means every row uses one global random offset; persistent ghosts mean invalid history ownership/reset. [Existing temporal/per-pixel authority](../post-processing/temporal-aa-upscaling.md), [accessibility](../post-processing-authoring/accessibility.md).

Sources: [Cyanilux CRT](https://github.com/Cyanilux/URP_RetroCRTShader), [8izips scoped study](https://github.com/8izips/PostProcessingURP) (source review, no imported migration acceptance).
