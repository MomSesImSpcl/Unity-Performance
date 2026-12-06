namespace Game.Items;

/// <summary>Holds the player's items.</summary>
public sealed class Inventory
{
    /// <summary>Number of items held.</summary>
    public int Count { get; private set; }

    /// <summary>Raised when an item is added.</summary>
    public delegate void ItemAdded(int id);

    /// <summary>Adds an item and returns whether it fit.</summary>
    public bool TryAdd<T>(T item) where T : struct
    {
        Count++;
        return true;
    }

    protected void OnlySubclasses() { }
}

interface IStackable
{
    /// <summary>Maximum stack size.</summary>
    int MaxStack { get; }
}
