# Shadow caching and update scheduling

Apply when the same light/casters are redrawn while unchanged. Distinguish a renderer's view reuse from persistent static/dynamic shadow caches.

In installed URP 17.7, internal `useCachedShadowMap` supports XR quad-view inner-pass reuse. It is not a public general-purpose per-light On Demand/update-every-N-frames mode. Ordinary URP shadow lights cannot retain a usable atlas slot merely by setting Light.enabled false, shadowStrength zero or skipping a pass. HDRP exposes cached shadow facilities with its own supported light/update modes; inspect residency and invalidation rather than transferring HDRP API expectations to URP.

A custom URP/SRP cache owns persistent textures, slot identity, projection and update metadata. Invalidate for light transform/range/type/cone, caster transform/skin/deformation/alpha material, enabled/layer changes, atlas resize/eviction and origin shifts. Camera-relative directional cascades also depend on camera/FOV/splits. Cache only the stable part; static and dynamic depths must combine with correct nearest-depth semantics before comparison. Multiplying two already-filtered visibility values is not generally equivalent to filtering the combined depth.

Prioritize dirty slots by visible error and importance; budget face/texel/geometry work and maximum staleness. Stagger updates with hysteresis and reserve capacity for newly important lights. Partial updates require correct scissor/viewport clears, preserved unaffected depth, filter-border repair and explicit resource hazards. A moving caster must erase its old silhouette, not simply draw its new one over cached depth. Avoid stale safety/gameplay shadows.

Render Graph transients do not persist across frames: import owned resources, declare reads/writes, and release on disable/dispose/reconfiguration. Test repeated Create and device/resource recreation. Cache memory and invalidation CPU work may exceed saved GPU time in highly dynamic scenes.

Verify static residency, light/caster movement, removed objects, atlas pressure, camera cuts and abrupt day/night changes. Report cache hit rate, dirty/update cost, memory and maximum visible latency; compare against ordinary rendering. This topic is architecture guidance, not a supplied production cache or measured URP speedup.

Sources: installed UniversalRenderPipeline.cs/MainLightShadowCasterPass.cs/AdditionalLightsShadowCasterPass.cs; [source findings](../../research/lighting-shadow-performance/findings.md), [virtual-map cache example](https://docs.unrealengine.com/5.6/en-US/virtual-shadow-maps-in-unreal-engine/).
