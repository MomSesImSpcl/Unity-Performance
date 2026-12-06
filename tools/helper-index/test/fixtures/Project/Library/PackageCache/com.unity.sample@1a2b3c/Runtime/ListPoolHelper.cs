namespace Unity.Sample
{
    /// <summary>Pooled list helpers.</summary>
    public static class ListPoolHelper
    {
        /// <summary>Removes the element at an index by swapping in the last element; O(1), changes order.</summary>
        public static void RemoveAtSwapBack<T>(System.Collections.Generic.List<T> list, int index)
        {
            list[index] = list[list.Count - 1];
            list.RemoveAt(list.Count - 1);
        }
    }
}
