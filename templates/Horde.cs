// A flow field (one search for all units with the same goal), and units that follow it, push each other out of overlaps and stop in a heap at the goal.
//
//   var search = new GridSearch(map.Cost.Length);
//   var field = new NativeArray<byte>(map.Cost.Length, Allocator.Persistent);
//   var horde = new Horde(10_000, map.Cost.Length);                               // at most so many units
//   horde.Add(new float2(3.5f, 7.5f));                                            // in cells: the middle of cell (3, 7)
//   ...
//   _handle.Complete(); horde.SetOff();                                           // with each new goal
//   _handle = new FlowFieldJob { Map = map, Search = search, Goal = map.Index((int2)goal), Field = field }.Schedule();
//   ...
//   _handle = horde.Step(map, field, goal, 4f, Time.fixedDeltaTime, _handle);     // in every fixed step
//   ... later in the frame:
//   _handle.Complete();                                                           // then draw Position[0] to Position[Count - 1]
//   ...
//   horde.Dispose(); field.Dispose(); search.Dispose();                           // after Complete
//
// Needs GridMap.cs, GridSearch.cs, the packages Burst, Collections and Mathematics, and "Allow unsafe code" in the assembly.
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

/// <summary>One search for all units with the same goal. Units read one byte of their cell: the direction to walk in. <br/>
/// To compute it again while units walk, write into a second array and swap when it is done.</summary>
[BurstCompile]
public struct FlowFieldJob : IJob
{
    /// <summary>The value of the goal, of walls and of cells without a way to the goal.</summary>
    public const byte None = 255;

    /// <summary>The map. Several jobs may read it at the same time.</summary>
    [ReadOnly]
    public GridMap Map;

    /// <summary>The memory for the search. No other job may use it at the same time.</summary>
    public GridSearch Search;

    /// <summary>Index of the goal's cell. It must lie inside the map.</summary>
    public int Goal;

    /// <summary>Receives a <see cref="GridMap.Direction"/> or <see cref="None"/> for each cell of the map.</summary>
    [WriteOnly]
    public NativeArray<byte> Field;

    /// <summary>Searches from the goal over the whole map and turns the steps around.</summary>
    public void Execute()
    {
        Search.Run(Map, Goal, -1, toStart: true);
        for (int i = 0; i < Field.Length; i++) Field[i] = Search.Reached(i) && i != Goal ? (byte)(Search.From(i) ^ 4) : None;
    }
}

/// <summary>Many units that walk along a flow field and may touch: they follow the field, push each other out of overlaps, and stop in a heap at the goal. <br/>
/// The cells of the map are 1 m wide and hold the units too, so <see cref="Radius"/> is at most 0.5. Positions are in cells: (3.5, 7.5) is the middle of cell (3, 7). <br/>
/// Each step reads the old positions and writes new ones, so the result does not depend on the number of threads.</summary>
public sealed class Horde : IDisposable
{
    /// <summary>Radius of a unit in metres.</summary>
    public const float Radius = 0.4f;

    /// <summary>Number of units. Change it only with <see cref="Add"/> and <see cref="RemoveAt"/>.</summary>
    public int Count;

    /// <summary>Where the units are after the last <see cref="Step"/>. Only the first <see cref="Count"/> entries count.</summary>
    public NativeArray<float2> Position;

    /// <summary>Where they were before it. Readable while the jobs of one step run.</summary>
    public NativeArray<float2> Next;

    /// <summary>1 for a unit that stands, 0 for one that walks, after the last <see cref="Step"/>.</summary>
    public NativeArray<byte> Arrived;

    /// <summary>The same before it. Readable while the jobs of one step run.</summary>
    public NativeArray<byte> NextArrived;

    /// <summary>Per unit: closest distance to the goal so far, and the seconds since then.</summary>
    private NativeArray<float2> _progress;

    /// <summary>Per cell: where its units begin in <see cref="_order"/>.</summary>
    private NativeArray<int> _cellStart;

    /// <summary>The units, ordered by cell.</summary>
    private NativeArray<int> _order;

    /// <summary>Takes the memory.</summary>
    /// <param name="capacity">The most units there can be.</param>
    /// <param name="cells">Number of cells of the map.</param>
    public Horde(int capacity, int cells)
    {
        Position = new NativeArray<float2>(capacity, Allocator.Persistent);
        Next = new NativeArray<float2>(capacity, Allocator.Persistent);
        Arrived = new NativeArray<byte>(capacity, Allocator.Persistent);
        NextArrived = new NativeArray<byte>(capacity, Allocator.Persistent);
        _progress = new NativeArray<float2>(capacity, Allocator.Persistent);
        _order = new NativeArray<int>(capacity, Allocator.Persistent);
        _cellStart = new NativeArray<int>(cells + 2, Allocator.Persistent);
    }

    /// <summary>Adds a unit that walks. Call it only while no <see cref="Step"/> runs and <see cref="Count"/> is below the capacity; builds do not check that.</summary>
    /// <param name="position">A place in an open cell of the map. One outside the map makes the next step write outside its memory.</param>
    public void Add(float2 position)
    {
        Position[Count] = position;
        Arrived[Count] = 0;
        _progress[Count++] = default;
    }

    /// <summary>Removes a unit and moves the last one to its place: do the same with your own data per unit. Call it only while no <see cref="Step"/> runs.</summary>
    /// <param name="i">Index of the unit, below <see cref="Count"/>.</param>
    public void RemoveAt(int i)
    {
        Position[i] = Position[--Count];
        Arrived[i] = Arrived[Count];
        _progress[i] = _progress[Count];
    }

    /// <summary>Lets all units walk again. Call it after each new goal, only while no <see cref="Step"/> runs.</summary>
    public unsafe void SetOff()
    {
        UnsafeUtility.MemClear(Arrived.GetUnsafePtr(), Arrived.Length);
        UnsafeUtility.MemClear(_progress.GetUnsafePtr(), (long)_progress.Length * sizeof(float2));
    }

    /// <summary>Schedules one step: sorts the units into cells, then moves them. <br/>
    /// <see cref="Position"/> and <see cref="Arrived"/> are the new state at once, but the job still writes them: until the returned handle is complete, read <see cref="Next"/> and <see cref="NextArrived"/>.</summary>
    /// <param name="map">The map. Hordes may share it, also in the same frame.</param>
    /// <param name="field">The result of a <see cref="FlowFieldJob"/> for the goal.</param>
    /// <param name="goal">The goal, in cells. Units without a direction in the field walk straight at it.</param>
    /// <param name="speed">Metres per second. A unit never moves more than 0.3 m per step, or it could jump over a wall: above 9 m/s take more than 30 steps per second.</param>
    /// <param name="dt">Seconds per step.</param>
    /// <param name="after">The step before this one, the job that writes the field, and a <see cref="GridEdit"/> of the map.</param>
    /// <returns>The handle of the step.</returns>
    public JobHandle Step(GridMap map, NativeArray<byte> field, float2 goal, float speed, float dt, JobHandle after)
    {
        var sort = new SortJob { Map = map, Count = Count, Position = Position, Start = _cellStart, Order = _order }.Schedule(after);
        var move = new MoveJob
        {
            Map = map, Field = field, Goal = goal, Step = speed * dt, Time = dt, Progress = _progress,
            Position = Position, Arrived = Arrived, Start = _cellStart, Order = _order, Next = Next, NextArrived = NextArrived
        }.Schedule(Count, 64, sort);
        (Position, Next) = (Next, Position);
        (Arrived, NextArrived) = (NextArrived, Arrived);
        return move;
    }

    /// <summary>Frees the memory. Complete the last step first.</summary>
    public void Dispose()
    {
        Position.Dispose();
        Next.Dispose();
        Arrived.Dispose();
        NextArrived.Dispose();
        _progress.Dispose();
        _order.Dispose();
        _cellStart.Dispose();
    }

    /// <summary>Orders the units by cell with a counting sort: count the units per cell, add the counts up to start indexes, put each unit in its place. <br/>
    /// Afterwards the units of the cells a to b of one row are <c>Order[Start[a]]</c> up to, without, <c>Order[Start[b + 1]]</c>.</summary>
    [BurstCompile]
    private struct SortJob : IJob
    {
        /// <summary>The map.</summary>
        [ReadOnly]
        public GridMap Map;

        /// <summary>Number of units.</summary>
        public int Count;

        /// <summary>Their places.</summary>
        [ReadOnly]
        public NativeArray<float2> Position;

        /// <summary>Receives the start of each cell. Two entries longer than the map: counting two ahead leaves the starts in the right place after the last loop.</summary>
        public NativeArray<int> Start;

        /// <summary>Receives the units.</summary>
        public NativeArray<int> Order;

        /// <summary>Sorts.</summary>
        public unsafe void Execute()
        {
            UnsafeUtility.MemClear(Start.GetUnsafePtr(), (long)Start.Length * 4);
            for (int i = 0; i < Count; i++) Start[Map.Index((int2)Position[i]) + 2]++;
            for (int c = 2; c < Start.Length; c++) Start[c] += Start[c - 1];
            for (int i = 0; i < Count; i++) Order[Start[Map.Index((int2)Position[i]) + 1]++] = i;
        }
    }

    /// <summary>Moves each unit: along the field, out of overlaps, not into walls.</summary>
    [BurstCompile]
    private struct MoveJob : IJobParallelFor
    {
        /// <summary>The map.</summary>
        [ReadOnly]
        public GridMap Map;

        /// <summary>The direction per cell.</summary>
        [ReadOnly]
        public NativeArray<byte> Field;

        /// <summary>Who stood before this step.</summary>
        [ReadOnly]
        public NativeArray<byte> Arrived;

        /// <summary>The places before this step.</summary>
        [ReadOnly]
        public NativeArray<float2> Position;

        /// <summary>See <see cref="SortJob.Start"/>.</summary>
        [ReadOnly]
        public NativeArray<int> Start;

        /// <summary>See <see cref="SortJob.Order"/>.</summary>
        [ReadOnly]
        public NativeArray<int> Order;

        /// <summary>Receives the new places.</summary>
        [WriteOnly]
        public NativeArray<float2> Next;

        /// <summary>Receives who stands now.</summary>
        [WriteOnly]
        public NativeArray<byte> NextArrived;

        /// <summary>See <see cref="_progress"/>.</summary>
        public NativeArray<float2> Progress;

        /// <summary>The goal.</summary>
        public float2 Goal;

        /// <summary>How far a unit walks in this step.</summary>
        public float Step;

        /// <summary>Seconds per step.</summary>
        public float Time;

        /// <summary>Moves one unit.</summary>
        /// <param name="i">Its index.</param>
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
                    if (best.y > 1 && Arrived[j] != 0) stop = true; // touches one that stands and came no closer for a second
                    if (arrived && Arrived[j] == 0) continue; // those who stand are not moved by those who walk
                    float distance = math.sqrt(square), overlap = 2 * Radius - distance;
                    if (overlap <= 0) continue;
                    float2 side = distance > 1e-4f ? away / distance : new float2(i < j ? 1 : -1, 0);
                    push += side * overlap * (Arrived[j] != 0 && !arrived ? 1 : 0.5f);
                }
            float2 walk = 0;
            if (!stop) walk = direction != FlowFieldJob.None ? math.normalize((float2)GridMap.Direction(direction)) : math.normalizesafe(Goal - p);
            float2 move = walk * Step + push;
            move *= math.min(1, 0.3f / math.max(math.length(move), 1e-6f)); // never past a cell in one step
            Next[i] = Slide(p, move);
            NextArrived[i] = (byte)(stop ? 1 : 0);
        }

        /// <summary>Moves along walls instead of into them: first along x, then along y.</summary>
        /// <param name="p">The place of the unit.</param>
        /// <param name="move">The move it wants, at most 0.3 m long.</param>
        /// <returns>The new place.</returns>
        private float2 Slide(float2 p, float2 move)
        {
            if (Open(new float2(p.x + move.x + math.sign(move.x) * Radius, p.y))) p.x += move.x;
            if (Open(new float2(p.x, p.y + move.y + math.sign(move.y) * Radius))) p.y += move.y;
            return p;
        }

        /// <summary>Tells whether a place is free.</summary>
        /// <param name="p">Any place, also outside the map.</param>
        /// <returns><see langword="true"/> if it is inside the map and not in a wall.</returns>
        private bool Open(float2 p)
        {
            int2 c = (int2)math.floor(p);
            return math.all(c >= 0 & c < Map.Size) && Map.Cost[Map.Index(c)] != GridMap.Blocked;
        }
    }
}
