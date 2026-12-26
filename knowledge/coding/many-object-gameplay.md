# Projectiles, area damage, status effects and timers on many objects (C#)

Read this whole page before you write the code. Gameplay code for hundreds of towers, projectiles or enemies: shells and bullets, area damage with falloff, damage over time (burning, poison), slows and other buffs, cooldowns, fire rates, AI ticks (what an enemy decides and how often: [AI behavior](ai-behavior.md)). The visual effects are separate topics ([particle recipes](../particle-recipes/INDEX.md)). How one manager loop works, coroutines and events: [timers and events](timers-events.md). Crowds of thousands: [Burst and jobs](burst-jobs.md) too.

- **Projectiles**: pooled ([pooling](spawning.md)) and moved by one manager loop instead of an `Update` per projectile ([update architecture](timers-events.md#many-objects-that-update-every-frame)). What a player ability creates (fireball, explosion, dash trail) goes through the same pool, also when older code nearby still calls `Instantiate`.
- **Area damage, enemies in range**: one pass over the enemies' positions in an array, comparing squared distance; take the square root for the falloff only on a hit. The cost is impacts per frame × enemies: a few impacts against some hundred enemies need nothing more. Where every enemy looks for neighbours, that product is N²: use a uniform grid ([data structure selection](spatial-grids.md)). With physics colliders use the NonAlloc queries ([Unity API discipline](unity-api-calls.md#physics-queries)).
- **Status effects**: the active effects are structs in one list, ticked by one manager loop and removed by swapping with the last entry; no coroutine, `Update` or component per effect and enemy. **Reach a running effect through its enemy**: the enemy holds the index of its entry per kind (correct it on the swap), or a few fixed effects are fields of the enemy's own data. Searching the list on every hit costs hits × active effects: with 1200 enemies on fire the frame took 30 % longer on IL2CPP, 12 % on CoreCLR. **Several of one kind on the same enemy**: keep each with its own end, and use the strongest of those still running. One `slow` and one `slowUntil` field per enemy lose the weaker effect that lasts longer.

## Many timers with the same interval

Timers that start in the same frame stay in step and all fire in the same frame, every time. 60 towers with a 2 s fire rate, loaded together, fire 60 shots in one frame at 60 FPS and none in the next 119. Give each timer a different first delay:

- **The group is known when it starts** (level load, a wave): spread it evenly, `firstDelay = interval * index / count`. The 60 towers then fire one shot every second frame.
- **Each object starts its own timer** and many can start in one frame: `firstDelay = Random.Range(0f, interval)`.
- **Not when objects start one after another** (a player placing towers): they are already spread, and random delays can push some of them together.
- **Not when the timing is part of the design** (damage exactly 0.5 s after the hit, a rhythm): the first delay changes by up to one interval. Keep the timing and make the shared frame cheap with one loop over packed data.
