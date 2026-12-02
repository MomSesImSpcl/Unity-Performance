## 3. ECS / DOTS (Entities 1.x) — the ultimate move at maximum scale

Data-oriented layout (SoA + contiguous archetype chunks) + fully Job-ified + Burst, supporting tens of thousands of active entities and up (bullet hell, RTS armies, crowd simulation).

Adoption test (assess honestly; don't use it for its own sake):

- ✅ Tens of thousands of homogeneous entities, regular logic, and a team willing to accept a brand-new programming model → worth it
- ⚠️ Hundreds to a thousand entities → the "hybrid mode" above (Manager + Job + Burst) is usually enough and costs far less to adopt
- ❌ Ordinary gameplay / UI / flow logic → don't ECS it

**Hybrid mode (the most common frontier practice)**: a GameObject presentation layer plus an ECS/Job computation layer — logic data lives in NativeArrays processed by Burst Jobs, and each frame writes back a small number of Transforms and animation parameters. Pair the rendering with Entities Graphics or BatchRendererGroup (see GPU Resident Drawer in [DrawCalls and batching](../rendering-engine/drawcalls-batching.md) — the same underlying system).
