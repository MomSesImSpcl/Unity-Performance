# PPA-12: Dash, impact frames, speed lines and radial blur

Follow [conventions](conventions.md). Goal: directional energy/impact while retaining aim/navigation. Inputs: source, screen center/direction and gameplay event envelope; velocity/depth only for a genuine motion-dependent implementation.

**Controls:** `_Center` normalized UV, `_BlurLength` pixels/source fraction, `_Strength` [0,1], `_LineDensity`, `_LineColor`, attack/release seconds. Artistic start: short 0.1–0.2 s envelope and small peripheral blur, center protected. Values are design starts, not comfort guarantees.

**Radial/zoom blur:** vector from center to pixel → sample a finite set along scaled vector → weighted average → mask/Lerp with original. HLSL `sum += weight[i]*Sample(uv + direction*offset[i])`, then divide weights. Graph uses explicit offset/sample branches or a bounded Custom Function. Guard center and borders. Directional blur uses one fixed/projected direction; it is not object motion blur without valid motion data. [Filters](../post-processing-authoring/spatial-filters.md).

**Speed lines:** aspect-correct polar angle/radius → stable stripe/noise field → radial/edge fade → color/alpha contribution. Keep the center and important UI clear. Source textures or procedural fields both need filtering and a bounded phase; changing seed every frame can shimmer. Camera shake is a separate transform effect, not implied by a screen warp.

**Impact frames/hit stop:** a brief designed contrast/palette/silhouette substitution with an exact event envelope. If game time stops, use the intended unscaled visual clock; avoid leaving a bright flash on screen indefinitely. Strong white/black alternation is optional/user-adjustable, with another cue available. [Lifecycle](../post-processing-authoring/effect-lifecycles.md), [accessibility](../post-processing-authoring/accessibility.md).

Variations: dash edge streaks, boost tunnel, adrenaline sharpen/desaturate, directional impact tint or selective object silhouette. Low: UI overlay/speed texture; richer: source-aware radial filtering and object masks. A narrow field of view/zoom also changes camera framing and belongs to camera design.

Verify zero strength, center/edge behavior, opposite directions, viewport/aspect, pause/retrigger and moving targets/text. Bands in low-sample blur need a chosen filtering/sample policy; more contrast doesn't remove them. Shared-source/duplicate camera processing can amplify the effect. [Existing directional blur authority](../post-processing/blur-backgrounds-ui.md).

Sources: [existing filter guidance](../post-processing/downsample-upsample-filters.md), [simple post examples](https://github.com/keijiro/SimplePostEffects) (legacy renderer host not reused).
