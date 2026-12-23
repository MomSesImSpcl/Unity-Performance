# Stable interaction fields and event-driven masks

Unity 6.7. Store interaction in the space of the effect: world-plane fields for grass/footprints, object-space hit points for a moving shield, local UV paint for a card. Declare origin, axes, dimensions, resolution and channel meaning. Do not silently mix world meters with normalized UV.

**Single actor:** `delta=position-center; weight=1-smoothstep(innerRadius,outerRadius,length(delta))` for 0<=inner<outer. Use a guarded normalized delta as bend direction; at zero distance choose zero/a stable fallback. Graph Position World → Subtract actor center → Length → Smoothstep → One Minus. Multiply by a root mask, strength and direction → vertex offset.

**Shield impact:** transform hit point into shield local space on event; compute distance from local fragment position, subtract expanding radius, then form a narrow ring with `1-smoothstep(0,width,abs(distance-radius))`. Multiply by age envelope and emission. This Euclidean field wraps poorly across a curved surface; use angular/geodesic or UV fields when required.

**Persistent field:** map world plane p to `uv=(p-origin)/size+0.5`. Stamp displacement/wetness/footprints into a RenderTexture, decay/advect into another target, swap. HLSL reads the field as linear data; Graph Sample Texture 2D in vertex stage uses explicit LOD. Channels can hold signed bend XY and scalar coverage/age with an explicit encode/decode contract. Clamp outside the field; wrapping repeats interactions unintentionally.

Runtime owns RenderTexture/GraphicsBuffer allocation, update and release. Bind cached IDs, keep actor lists bounded and document CPU/GPU layout. Ping-pong prevents feedback hazards; synchronization/lifetime follows the owning render/compute pass. [Runtime resources](../shader-authoring/runtime-control.md), [compute](../shader-authoring/compute.md).

A scrolling world field must preserve existing texels when the origin moves, clear newly exposed regions and avoid filtering across stale borders. Multiple cameras/players need an ownership policy. A shader bend does not update physics. For gameplay authority send collision/event state to the shader rather than reading a visual mask back every frame.

Artistic starts: radius 1 m and decay 1 s for a human-sized interaction are examples; field resolution comes from visible footprint size/domain. Verify stationary/moving hosts, domain edges, teleport/reset, overlapping stamps and resource recreation. [Vegetation](../shader-recipes/vegetation.md), [energy shields](../shader-recipes/energy.md), [existing resource correctness](../shaders/shader-correctness.md).

Sources: [Unity RenderTexture](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/RenderTexture.html), [compute foundation](../shader-authoring/compute.md).
