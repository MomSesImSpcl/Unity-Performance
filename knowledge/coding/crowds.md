# Crowds: flow fields, hordes, RTS group orders, units that stop at one goal

Detail page of [grid pathfinding](grid-paths.md) and [NavMesh](navmesh.md): many units walk to the same place.

## Flow field: one search for all

One search runs from the goal over the whole map and leaves one byte per cell: the direction to walk in. Each unit reads the byte of its cell.

- **When**: a field costs as much as 10 to 18 single paths on maps with many walls and 160 to 1,589 on open ground, where A* walks almost straight to the goal ([numbers](../../numbers/paths.md#flow-field-impossible-goal-edit)). Fewer units per goal, or a goal for each: A*.
- Walls or the goal's cell changed: compute it again, at most every 0.1 to 0.5 s, into a second array; units read the old one until the new one is done.
- One field per goal and kind of unit. Many goals at a time on a large map: only the cells the units stand on count, so stop the search when all of them are reached.
- In the goal's cell steer straight at the goal.

`FlowFieldJob` in [`templates/Horde.cs`](../../templates/Horde.cs) does this with the [map and search](grid-paths.md#the-search) of the grid page. Copy it unless the project has its own.

```csharp
JobHandle field = new FlowFieldJob { Map = map, Search = search, Goal = map.Index(goalCell), Field = bytes }.Schedule(edit);   // bytes: NativeArray<byte>, one per cell

byte d = bytes[map.Index((int2)position)];
float2 walk = d != FlowFieldJob.None ? math.normalize((float2)GridMap.Direction(d)) : math.normalizesafe(goal - position);     // None: goal, wall or no way
```

## Horde: units that may touch

For zombies, swarms and RTS units that push each other: no avoidance solver. Units follow the field, are sorted into cells ([counting sort](spatial-grids.md)) and pushed out of overlaps by half the overlap each. 10,000 units: 0.33 ms per step on 11 worker threads.

- Reads the old positions and writes new ones, so the result does not depend on the order or the number of threads.
- **A unit that stands is not pushed by those who walk**, or the heap never comes to rest.
- **Steps shorter than a cell**, or a fast unit jumps over a wall. The code cuts a step at 0.3 m: above 9 m/s it needs more than 30 steps per second.
- Units that must keep a distance from each other or walk through a crowd without touching need avoidance: [ORCA](navmesh.md).

### `Horde`: two jobs per step

Copy [`templates/Horde.cs`](../../templates/Horde.cs) (tests: [`HordeTests.cs`](../../templates/HordeTests.cs)) unless the project has its own. It needs `GridMap.cs` and `GridSearch.cs`. The grid cells of 1 m hold the units too, so `Radius` (0.4) is at most 0.5; positions are in cells.

```csharp
var horde = new Horde(10_000, map.Cost.Length);                  // the most units, cells of the map
horde.Add(new float2(3.5f, 7.5f));                               // the middle of cell (3, 7); it must be an open cell inside the map

handle.Complete();                                               // a new goal: no Step may run
horde.SetOff();
handle = new FlowFieldJob { Map = map, Search = search, Goal = map.Index((int2)goal), Field = field }.Schedule();

handle = horde.Step(map, field, goal, speed: 4, dt: Time.fixedDeltaTime, handle);   // each fixed step
handle.Complete();                                               // later in the frame, then draw Position[0 .. Count - 1]
```

- `Add`, `RemoveAt` and `SetOff` only with no `Step` running. `RemoveAt(i)` moves the last unit to the free place: do the same with your own data per unit. Builds do not check the capacity: test `Count` before `Add`.
- `SetOff` after each new goal, or all who stand stay where they are.
- **After `Step`, `Position` and `Arrived` are the new state at once, but the job still writes it**: until the returned handle is complete, read `Next` and `NextArrived`, the state before the step.
- Several hordes may share a map in the same frame. Each needs its own `Horde`, field and `GridSearch`.

## Stopping at a common goal

A hundred units with one goal never all reach it: the first stands on it and the others push for ever, and `remainingDistance` stays above the stopping distance. 100 `NavMeshAgent`s that started within 6 m of their goal: none had arrived after 25 s, all still walked. With the rule below all of 10,000 units stopped walking, 73 of them were still pushed about by their neighbors ([numbers](../../numbers/paths.md#crowd-with-one-goal)).

- **A unit has arrived when it touches one that stands and has come no closer to the goal for a second.** Both conditions are needed. Touch alone stops a queue at a door for good. No progress alone stops units that wait behind a crowd which still moves.
- After each new goal set the state back: who stands, the shortest distance so far, the time since then.
- A circle around the goal in which units may stop does not work next to walls and in corners, where the group has no room to fill it: part of the units stay outside and push for ever.
- **Orders for a group**: if it stands close together, send each unit to the goal plus its own offset from the middle of the group; if it is scattered, send all to one goal with the rule above. Snap each target to a cell with the unit's region number.
