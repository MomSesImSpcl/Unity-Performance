# Secondary and delayed emission

Unity 6.7. Use secondary particles to explain contact or transformation: rain → splash, shell → firework, hot debris → smoke. Independent delayed child layers are better when there is no per-particle event relationship.

**Sub-emitter route**: configure parent event, child single burst and chosen inheritance; keep the child from playing independently. For Death/Collision/Trigger/Manual, rates and multiple bursts are not the supported child-emission pattern. See [module details](../particle-authoring/modules-sub-emitters.md).

**Scripted contact route**: retrieve cosmetic contacts into reused buffers, orient a pooled impact prefab with contact normal, apply surface palette/shape, play once. A gameplay hit event can request the same impact without particle collision, avoiding many physics tests. Deduplicate audio/camera feedback and cap decorative contacts independently from authoritative hits.

**Delayed layers**: each sibling uses Start Delay or burst time relative to the root coordinator. A smoke puff 0.1 s after a flash feels like aftermath; random delays can make a repeated effect less mechanical, but should not obscure the gameplay contact time.

Count descendants explicitly: parent count × events × child burst, recursively. Probability reduces expected density but does not reduce worst-case capacity. Avoid recursive emitter graphs, per-contact Instantiate/Destroy and pools that return before child tails finish. [Lifecycle](../particle-authoring/lifecycle.md), [quality](../particle-authoring/quality.md).

Sources: [Sub Emitters](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysSubEmitModule.html), [Collision](https://docs.unity3d.com/6000.7/Documentation/Manual/PartSysCollisionModule.html).
