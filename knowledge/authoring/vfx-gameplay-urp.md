# VFX from gameplay, Timeline and URP

Open when: playing, stopping or feeding an effect from code, Timeline or scene objects, or picking VFX Graph outputs in URP. Authoring the effect: [VFX authoring](vfx-authoring.md).

Event payload limits, GPU events, GraphicsBuffers: [VFX Graph data and events](../vfx/particles-vfx-graph.md). Reuse effect objects instead of instantiating per hit: [pooling](../gc-allocation/pooling.md).

## Particle System from code

- `Play()`; `Stop(true, ParticleSystemStopBehavior.StopEmitting)` lets live particles finish, `StopEmittingAndClear` removes them.
- One-off hits: `Emit(count)`, or `Emit(emitParams, count)` with `ParticleSystem.EmitParams.position` (set `applyShapeToPosition` to keep the Shape module), so one pooled system serves every impact.
- Particles reacting back: Collision module Send Collision Messages to `OnParticleCollision(GameObject)`, Triggers module to `OnParticleTrigger()`.

## VFX Graph events and properties

- Each Spawn Context gets OnPlay and OnStop by default (the component's Play and Stop send them). Add an Event Context with your own name (e.g. `Hit`) wired to Spawn Start; test it in the Visual Effect Event Tester.
- C#: cache IDs (`static readonly int HitId = Shader.PropertyToID("Hit")`), then `vfx.SendEvent(HitId)`. Payload: create `VFXEventAttribute attr = vfx.CreateVFXEventAttribute()` once, `attr.SetVector3(positionId, p)`, `vfx.SendEvent(HitId, attr)`.
- Read a payload in Initialize with Get Source Attribute or an Inherit Attribute Block; it never reaches Update or Output unless you set it as an attribute in Initialize.
- Exposed properties: `vfx.SetFloat(id, v)`, `SetVector3`, `SetTexture`, `SetGraphicsBuffer`; check with `HasFloat` etc. `vfx.Reinit()` restarts the effect; `vfx.aliveParticleCount` reads the alive count.
- No-code binders on the GameObject: Event Binders (Mouse with a Collider, Rigidbody Collision, Trigger OnEnter/OnExit/OnStay, Visibility OnBecameVisible/Invisible) and the VFX Property Binder (Add Component > VFX > Property Binders: Transform, Sphere Collider, Light, Audio, and more; write your own with `VFXBinderBase`).
- Timeline: Visual Effect Activation Track; each clip sends one event at its start and one at its end, optionally with event attributes. Mute a track to debug.
- Graph to scripts: Output Event plus a component deriving `VFXOutputEventAbstractHandler`, overriding `OnVFXOutputEvent(VFXEventAttribute)`. The Output Event Helpers sample has camera shake and prefab spawn handlers.

## VFX Graph in URP

- No gamma color space. Lit outputs react to scene lights; Unlit outputs for stylized or 2D looks.
- Shader Graph outputs: turn on Support VFX Graph in the Shader Graph's Graph Settings, then assign it to an output; per-particle values drive the shader. 2D Renderer: Shader Graph sprite sub-targets (Create > Shader Graph > URP) render particles as sprites.
- Decals: decal outputs for impacts and footprints; URP needs the Decal renderer feature.
- Smoke and fire: Lit output Material Type Six-Way Smoke Lit with two RGBA lightmap textures baked from six directions (Houdini, Blender, EmberGen).
- Camera buffers: [Main Camera buffer support](../vfx/particle-system-jobs-vfx-settings.md) needs SRP integration; verify URP access before using depth collisions or visible-surface spawning. Motion vectors work for opaque particles only in URP.
- No compute shaders on the target device: use the Particle System instead.
