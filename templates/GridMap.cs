// The cells of a map on which units walk: what each one costs, where a unit may step from it, and which cells are connected.
//
//   var map = new GridMap(new int2(256, 256));                                    // once; all cells are open and cost nothing extra
//   map.Cost[map.Index(cell)] = GridMap.Blocked;                                  // a wall; 0 to 254 is the extra cost to enter the cell
//   new GridEdit { Map = map, Min = 0, Max = map.Size - 1 }.Run();                // once for the whole map, before the first search
//   ...
//   JobHandle edit = new GridEdit { Map = map, Min = min, Max = max }.Schedule(searches);  // later: only the rectangle that changed
//   ...
//   if (map.Region[a] != 0 && map.Region[a] == map.Region[b]) ...                 // there is a way from a to b
//   ...
//   map.Dispose();                                                                // when no job uses it any more
//
// Needs the packages Burst, Collections and Mathematics, and "Allow unsafe code" in the assembly. The search itself: GridSearch.cs.
using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

/// <summary>The walkable grid. Write <see cref="Cost"/>, then run <see cref="GridEdit"/>; searches read all three arrays. <br/>
/// Copies share the arrays. <see cref="Links"/> and <see cref="Region"/> hold for one kind of unit: one that swims, flies or is wider than a cell needs a map of its own.</summary>
public struct GridMap : IDisposable
{
    /// <summary>The value in <see cref="Cost"/> for a wall.</summary>
    public const byte Blocked = 255;

    /// <summary>Number of cells in x and y.</summary>
    public int2 Size;

    /// <summary>Extra cost to enter a cell, 0 to 254, or <see cref="Blocked"/>. A step costs 10 straight and 14 diagonal before that. The only array that the game writes.</summary>
    public NativeArray<byte> Cost;

    /// <summary>Bit d is set if a unit may step from this cell in <see cref="Direction"/> d. Written by <see cref="GridEdit"/>.</summary>
    public NativeArray<byte> Links;

    /// <summary>Equal numbers mean that a way exists, 0 is a wall. The numbers can change with every <see cref="GridEdit"/>, so do not keep them.</summary>
    public NativeArray<int> Region;

    /// <summary>Creates a map of open cells without extra costs. Until the first <see cref="GridEdit"/> over all cells no unit can step anywhere.</summary>
    /// <param name="size">Number of cells in x and y.</param>
    public GridMap(int2 size)
    {
        Size = size;
        Cost = new NativeArray<byte>(size.x * size.y, Allocator.Persistent);
        Links = new NativeArray<byte>(size.x * size.y, Allocator.Persistent);
        Region = new NativeArray<int>(size.x * size.y, Allocator.Persistent);
    }

    /// <summary>The step in one of the eight directions: 0 is east, 1 north-east, 2 north, and so on to 7, south-east. Odd ones are diagonal, and <c>d ^ 4</c> is the opposite of d.</summary>
    /// <param name="d">The direction, 0 to 7.</param>
    /// <returns>-1, 0 or 1 in x and y.</returns>
    public static int2 Direction(int d) => new int2((d + 1 & 7) < 3 ? 1 : (d + 5 & 7) < 3 ? -1 : 0, (d & 7) == 0 || d == 4 ? 0 : d < 4 ? 1 : -1);

    /// <summary>What a step adds to the index of a cell. It does not test the border: <see cref="Links"/> does.</summary>
    /// <param name="d">See <see cref="Direction"/>.</param>
    /// <returns>The difference.</returns>
    public readonly int Step(int d)
    {
        int2 s = Direction(d);
        return s.y * Size.x + s.x;
    }

    /// <summary>The index of a cell in the arrays.</summary>
    /// <param name="cell">A cell inside the map; this is not checked.</param>
    /// <returns>The index.</returns>
    public readonly int Index(int2 cell) => cell.y * Size.x + cell.x;

    /// <summary>The cell of an index.</summary>
    /// <param name="index">The index in the arrays.</param>
    /// <returns>The cell.</returns>
    public readonly int2 Cell(int index) => new int2(index % Size.x, index / Size.x);

    /// <summary>Frees the arrays. Complete all jobs that use them first.</summary>
    public void Dispose()
    {
        Cost.Dispose();
        Links.Dispose();
        Region.Dispose();
    }
}

/// <summary>Brings <see cref="GridMap.Links"/> and <see cref="GridMap.Region"/> up to date. Run it once for the whole map and then after every batch of changes to <see cref="GridMap.Cost"/>. <br/>
/// The links are computed for the rectangle only, the regions always for the whole map. Schedule it behind all searches that still read the map.</summary>
[BurstCompile]
public struct GridEdit : IJob
{
    /// <summary>The map.</summary>
    public GridMap Map;

    /// <summary>The lowest changed cell in x and y.</summary>
    public int2 Min;

    /// <summary>The highest changed cell in x and y, included.</summary>
    public int2 Max;

    /// <summary>Computes the links in and next to the rectangle, then all regions.</summary>
    public void Execute()
    {
        int2 a = math.max(Min - 1, 0), b = math.min(Max + 1, Map.Size - 1);
        for (int y = a.y; y <= b.y; y++)
            for (int x = a.x; x <= b.x; x++) Map.Links[y * Map.Size.x + x] = LinksOf(new int2(x, y));
        Regions();
    }

    /// <summary>Finds the directions in which a unit may leave a cell. Diagonal only when both sides are open, so nobody cuts a corner.</summary>
    /// <param name="cell">The cell.</param>
    /// <returns>One bit per direction, 0 for a wall.</returns>
    private byte LinksOf(int2 cell)
    {
        if (!Open(cell)) return 0;
        int links = 0;
        for (int d = 0; d < 8; d += 2)
            if (Open(cell + GridMap.Direction(d))) links |= 1 << d;
        for (int d = 1; d < 8; d += 2)
            if ((links >> d - 1 & 1) != 0 && (links >> (d + 1 & 7) & 1) != 0 && Open(cell + GridMap.Direction(d))) links |= 1 << d;
        return (byte)links;
    }

    /// <summary>Tells whether a unit can stand on a cell.</summary>
    /// <param name="c">Any cell, also outside the map.</param>
    /// <returns><see langword="true"/> if it is inside the map and no wall.</returns>
    private bool Open(int2 c) => math.all(c >= 0 & c < Map.Size) && Map.Cost[Map.Index(c)] != GridMap.Blocked;

    /// <summary>Gives every connected area a number. Straight links are enough: a diagonal one exists only where two straight ones lead to the same cell.</summary>
    private void Regions()
    {
        Clear(Map.Region);
        var stack = new NativeList<int>(1024, Allocator.Temp);
        int region = 0;
        for (int i = 0; i < Map.Region.Length; i++)
        {
            if (Map.Region[i] != 0 || Map.Cost[i] == GridMap.Blocked) continue;
            Map.Region[i] = ++region;
            stack.Add(i);
            while (stack.Length > 0)
            {
                int cell = stack[stack.Length - 1];
                stack.Length--;
                for (int d = 0; d < 8; d += 2)
                {
                    if ((Map.Links[cell] >> d & 1) == 0) continue;
                    int next = cell + Map.Step(d);
                    if (Map.Region[next] != 0) continue;
                    Map.Region[next] = region;
                    stack.Add(next);
                }
            }
        }
    }

    /// <summary>Sets an array to 0.</summary>
    /// <param name="a">The array.</param>
    private static unsafe void Clear(NativeArray<int> a) => UnsafeUtility.MemClear(a.GetUnsafePtr(), (long)a.Length * 4);
}
