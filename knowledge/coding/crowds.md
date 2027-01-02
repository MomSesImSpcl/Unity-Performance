# Crowds: flow fields, hordes, RTS group orders, units that stop at one goal

Detail page of [grid pathfinding](grid-paths.md) and [NavMesh](navmesh.md): many units walk to the same place.

## Flow field: one search for all

One search runs from the goal over the whole map and leaves one byte per cell: the direction to walk in. Each unit reads the byte of its cell.

- **When**: a field costs as much as 10 to 18 single paths on maps with many walls and 160 to 1,589 on open ground, where A* walks almost straight to the goal ([numbers](../../numbers/paths.md#flow-field-impossible-goal-edit)). Fewer units per goal, or a goal for each: A*.
- Walls or the goal's cell changed: compute it again, at most every 0.1 to 0.5 s, into a second array; units read the old one until the new one is done.
- One field per goal and kind of unit. Many goals at a time on a large map: only the cells the units stand on count, so stop the search when all of them are reached.
- In the goal's cell steer straight at the goal.

```csharp
/// One search for all units with the same goal. Units read one byte: the direction to walk in.
[BurstCompile]
public struct FlowFieldJob : IJob
{
    public const byte None = 255;                        // goal, wall or no way
    [ReadOnly] public GridMap Map;
    public GridSearch Search;
    public int Goal;
    [WriteOnly] public NativeArray<byte> Field;

    public void Execute()
    {
        Search.Run(Map, Goal, -1, toStart: true);
        for (int i = 0; i < Field.Length; i++) Field[i] = Search.Reached(i) && i != Goal ? (byte)(Search.From(i) ^ 4) : None;
    }
}
```

## Horde: units that may touch

For zombies, swarms and RTS units that push each other: no avoidance solver. Units follow the field, are sorted into cells ([counting sort](spatial-grids.md)) and pushed out of overlaps by half the overlap each. 10,000 units: 0.33 ms per step on 11 worker threads.

- Reads the old positions and writes new ones, so the result does not depend on the order or the number of threads.
- **A unit that stands is not pushed by those who walk**, or the heap never comes to rest.
- **Steps shorter than a cell**, or a fast unit jumps over a wall. The code cuts a step at 0.3 m: above 9 m/s it needs more than 30 steps per second.
- Units that must keep a distance from each other or walk through a crowd without touching need avoidance: [ORCA](navmesh.md).

### `Horde`: two jobs per step

```csharp
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

/// Many units that walk along a flow field and may touch: they follow the field, push each other out of overlaps, and stop in a heap at the goal.
/// Grid cells of 1 m that hold the units too, so Radius is at most 0.5.
public sealed class Horde : IDisposable
{
    public const float Radius = 0.4f;
    public int Count;
    public NativeArray<float2> Position, Next;
    public NativeArray<byte> Arrived, NextArrived;
    NativeArray<float2> progress;                        // closest distance to the goal so far, seconds since then
    NativeArray<int> cellStart, order;

    public Horde(int capacity, int cells)
    {
        Position = new NativeArray<float2>(capacity, Allocator.Persistent); Next = new NativeArray<float2>(capacity, Allocator.Persistent);
        Arrived = new NativeArray<byte>(capacity, Allocator.Persistent); NextArrived = new NativeArray<byte>(capacity, Allocator.Persistent);
        progress = new NativeArray<float2>(capacity, Allocator.Persistent);
        order = new NativeArray<int>(capacity, Allocator.Persistent); cellStart = new NativeArray<int>(cells + 2, Allocator.Persistent);
    }

    // Both with no Step running. RemoveAt moves the last unit to the free place.
    public void Add(float2 position)
    {
        Position[Count] = position;
        Arrived[Count] = 0;
        progress[Count++] = default;
    }
    public void RemoveAt(int i)
    {
        Position[i] = Position[--Count];
        Arrived[i] = Arrived[Count];
        progress[i] = progress[Count];
    }

    // After each new goal, with no Step running.
    public unsafe void SetOff()
    {
        UnsafeUtility.MemClear(Arrived.GetUnsafePtr(), Arrived.Length);
        UnsafeUtility.MemClear(progress.GetUnsafePtr(), (long)progress.Length * sizeof(float2));
    }

    // Position and Arrived are the new state at once, but the job still writes it: until the returned handle is complete, read Next and NextArrived.
    public JobHandle Step(GridMap map, NativeArray<byte> field, float2 goal, float speed, float dt, JobHandle after)
    {
        var sort = new SortJob { Map = map, Count = Count, Position = Position, Start = cellStart, Order = order }.Schedule(after);
        var move = new MoveJob { Map = map, Field = field, Goal = goal, Step = speed * dt, Time = dt, Progress = progress, Position = Position, Arrived = Arrived, Start = cellStart, Order = order, Next = Next, NextArrived = NextArrived }.Schedule(Count, 64, sort);
        (Position, Next) = (Next, Position);
        (Arrived, NextArrived) = (NextArrived, Arrived);
        return move;
    }

    public void Dispose() { Position.Dispose(); Next.Dispose(); Arrived.Dispose(); NextArrived.Dispose(); progress.Dispose(); order.Dispose(); cellStart.Dispose(); }

    // Units ordered by cell: counting sort
    [BurstCompile]
    struct SortJob : IJob
    {
        [ReadOnly] public GridMap Map; public int Count;
        [ReadOnly] public NativeArray<float2> Position;
        public NativeArray<int> Start, Order;
        public unsafe void Execute()
        {
            UnsafeUtility.MemClear(Start.GetUnsafePtr(), (long)Start.Length * 4);
            for (int i = 0; i < Count; i++) Start[Map.Index((int2)Position[i]) + 2]++;
            for (int c = 2; c < Start.Length; c++) Start[c] += Start[c - 1];
            for (int i = 0; i < Count; i++) Order[Start[Map.Index((int2)Position[i]) + 1]++] = i;
        }
    }

    [BurstCompile]
    struct MoveJob : IJobParallelFor
    {
        [ReadOnly] public GridMap Map;
        [ReadOnly] public NativeArray<byte> Field, Arrived;
        [ReadOnly] public NativeArray<float2> Position;
        [ReadOnly] public NativeArray<int> Start, Order;
        [WriteOnly] public NativeArray<float2> Next;
        [WriteOnly] public NativeArray<byte> NextArrived;
        public NativeArray<float2> Progress;
        public float2 Goal; public float Step, Time;

        public void Execute(int i)
        {
            float2 p = Position[i], push = 0;
            int2 cell = (int2)p;
            int index = Map.Index(cell), direction = Field[index];
            float left = math.distance(p, Goal);
            float2 best = Progress[i];
            best = best.x == 0 || left < best.x - 0.05f ? new float2(left, 0) : new float2(best.x, best.y + Time);
            Progress[i] = best;
            bool arrived = Arrived[i] != 0, stop = arrived || left < Step;
            int2 from = math.max(cell - 1, 0), to = math.min(cell + 1, Map.Size - 1);
            for (int y = from.y; y <= to.y; y++)
                for (int k = Start[y * Map.Size.x + from.x], end = Start[y * Map.Size.x + to.x + 1]; k < end; k++)
                {
                    int j = Order[k];
                    float2 away = p - Position[j];
                    float square = math.lengthsq(away);
                    if (j == i || square > 4 * Radius * Radius * 1.1f) continue;
                    if (best.y > 1 && Arrived[j] != 0) stop = true;          // touches one that stands and came no closer for a second
                    if (arrived && Arrived[j] == 0) continue;                // those who stand are not moved by those who walk
                    float distance = math.sqrt(square), overlap = 2 * Radius - distance;
                    if (overlap <= 0) continue;
                    float2 side = distance > 1e-4f ? away / distance : new float2(i < j ? 1 : -1, 0);
                    push += side * overlap * (Arrived[j] != 0 && !arrived ? 1 : 0.5f);
                }
            float2 walk = 0;
            if (!stop) walk = direction != FlowFieldJob.None ? math.normalize((float2)GridMap.Direction(direction)) : math.normalizesafe(Goal - p);
            float2 move = walk * Step + push;
            move *= math.min(1, 0.3f / math.max(math.length(move), 1e-6f));   // never past a cell in one step
            Next[i] = Slide(p, move);
            NextArrived[i] = (byte)(stop ? 1 : 0);
        }

        // Walls: first along x, then along y
        float2 Slide(float2 p, float2 move)
        {
            if (Open(new float2(p.x + move.x + math.sign(move.x) * Radius, p.y))) p.x += move.x;
            if (Open(new float2(p.x, p.y + move.y + math.sign(move.y) * Radius))) p.y += move.y;
            return p;
        }
        bool Open(float2 p) { int2 c = (int2)math.floor(p); return math.all(c >= 0 & c < Map.Size) && Map.Cost[Map.Index(c)] != GridMap.Blocked; }
    }
}
```

## Stopping at a common goal

A hundred units with one goal never all reach it: the first stands on it and the others push for ever, and `remainingDistance` stays above the stopping distance. 100 `NavMeshAgent`s that started within 6 m of their goal: none had arrived after 25 s, all still walked. With the rule below all of 10,000 units stopped walking, 73 of them were still pushed about by their neighbors ([numbers](../../numbers/paths.md#crowd-with-one-goal)).

- **A unit has arrived when it touches one that stands and has come no closer to the goal for a second.** Both conditions are needed. Touch alone stops a queue at a door for good. No progress alone stops units that wait behind a crowd which still moves.
- After each new goal set the state back: who stands, the shortest distance so far, the time since then.
- A circle around the goal in which units may stop does not work next to walls and in corners, where the group has no room to fill it: part of the units stay outside and push for ever.
- **Orders for a group**: if it stands close together, send each unit to the goal plus its own offset from the middle of the group; if it is scattered, send all to one goal with the rule above. Snap each target to a cell with the unit's region number.
