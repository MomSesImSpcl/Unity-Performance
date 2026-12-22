## Project settings checklist: quality, physics, timing, Editor

Use when: part of the [project settings review](project-settings-checklist.md); same steps, these files: `QualitySettings.asset`, `DynamicsManager.asset`, `TimeManager.asset`, `EditorSettings.asset` under `ProjectSettings/`, plus code that sets frame rate.

| Setting (key) | Recommended | Trade-off | Depends on |
|---|---|---|---|
| Quality levels (`m_QualitySettings`, `m_PerPlatformDefaultQuality`) | Delete levels no platform uses; one default per platform | Fewer variants to build and test | Device tiers ([quality tiers](../rendering-engine/quality-tiers.md)) |
| Texture Streaming (`streamingMipmapsActive`, `streamingMipmapsMemoryBudget`) | On, with a budget from the memory budget; Streaming Mipmaps on per texture. The budget covers all textures, streamed or not: set it slightly above `Texture.desiredTextureMemory` read in the heaviest area | Small CPU cost; mips may pop in; Max Level Reduction is never evicted and can push memory past the budget | 3D textures with mipmaps ([textures](../rendering-engine/textures-meshes.md)) |
| `asyncUploadBufferSize` (MB) | Default; raise to about the largest texture only if uploads stall | Ring buffer memory is never returned | Measured load stalls |
| VSync (`vSyncCount` per level) and `Application.targetFrameRate` | Mobile: 30 unless the design needs 60; lower in static menus | Higher rate costs battery and heat | Target devices, genre: owner ([frame budgets](../measurement/frame-budgets.md), [mobile](../platforms/mobile.md)) |
| Auto Sync Transforms (`m_AutoSyncTransforms`, deprecated) | 0 | Code that moves Transforms then queries physics needs an explicit `Physics.SyncTransforms()` | Existing physics code ([physics](../physics/physics.md)) |
| Reuse Collision Callbacks (`m_ReuseCollisionCallbacks`) | 1 | `Collision` objects are reused: don't keep them after the callback | Code storing `Collision` |
| Layer Collision Matrix (`m_LayerCollisionMatrix`) | Untick every pair that never collides | None at runtime; wrong ticks silently drop collisions | Gameplay layers: check with the owner |
| Fixed Timestep (`TimeManager.asset` `Fixed Timestep`) | 0.02 default; larger if precision allows, never below the frame time | Larger: cheaper, less precise physics | Physics feel, frame rate ([physics](../physics/physics.md)) |
| Enter Play Mode Options (`m_EnterPlayModeOptionsEnabled`, `m_EnterPlayModeOptions`) | Domain and scene reload off for fast iteration | Statics survive between play sessions: reset those that hold session state ([static reset](../csharp-rules/static-reset-no-domain-reload.md); Domain Reload may be on or off: new 6000.7 projects, from `-createProject` or the bundled Hub templates, start with it off, an upgraded project keeps its stored setting; check Project Settings > Editor > Enter Play Mode Settings) | Code with static state ([lifecycle](../csharp-rules/write-lifecycle.md)); audit statics before switching, ask the owner |

Enter Play Mode Options affect the Editor only; everything else changes the player. Re-measure after the changes.
