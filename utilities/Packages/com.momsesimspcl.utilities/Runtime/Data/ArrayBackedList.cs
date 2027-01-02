using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A serializable list like <see cref="List{T}"/> that exposes its items as a <see cref="Span{T}"/> and keeps a minimum capacity. <br/>
    /// <i><see cref="List{T}"/> has no span access in Unity's .NET Standard 2.1 profile (<c>CollectionsMarshal.AsSpan</c> is .NET 5+).</i> <br/>
    /// <i>Indexing, <see cref="Add"/> and <see cref="RemoveAtUnordered"/> are O(1); <see cref="Insert"/>, <see cref="RemoveAt"/> and the searches are O(n).</i>
    /// </summary>
    /// <typeparam name="T">The type of the items.</typeparam>
    [Serializable]
    public sealed class ArrayBackedList<T> : IList<T>, IReadOnlyList<T>, ISerializationCallbackReceiver
    {
        #region Inspector Fields
        /// <summary>
        /// What Unity saves and the Inspector shows: exactly the items, without spare slots. <br/>
        /// <i>Set before each save; at runtime the items are in <see cref="items"/>.</i>
        /// </summary>
        [SerializeField] private T[] elements;
        /// <summary>
        /// The number of items in <see cref="items"/>. <br/>
        /// <i>Saved only to read data from before <see cref="savesOnlyItems"/>.</i>
        /// </summary>
        [SerializeField, HideInInspector] private int count;
        /// <summary>
        /// The capacity <see cref="Clear"/> and <see cref="TrimExcess"/> never go below.
        /// </summary>
        [SerializeField] private int minSize;
        /// <summary>
        /// True when <see cref="elements"/> was saved without spare slots, so its length is the number of items, also after a row was added in the Inspector. <br/>
        /// <i>False in data saved by version 5.1.1 or older, where <see cref="count"/> tells the items from the spare slots.</i>
        /// </summary>
        [SerializeField, HideInInspector] private bool savesOnlyItems;
        #endregion

        #region Fields
        /// <summary>
        /// The backing array; the first <see cref="count"/> slots are the items.
        /// </summary>
        [NonSerialized] private T[] items;
        /// <summary>
        /// Incremented on every change, so an <see cref="Enumerator"/> can detect changes during enumeration.
        /// </summary>
        private int version;
        #endregion

        #region Properties
        /// <summary>
        /// The number of items.
        /// </summary>
        public int Count => this.count;
        /// <summary>
        /// The capacity <see cref="Clear"/> and <see cref="TrimExcess"/> never go below.
        /// </summary>
        public int MinSize => this.minSize;
        /// <summary>
        /// The length of the backing array.
        /// </summary>
        public int Capacity => this.items.Length;
        /// <summary>
        /// Always false.
        /// </summary>
        bool ICollection<T>.IsReadOnly => false;
        #endregion

        #region Indexer
        /// <summary>
        /// Gets or sets the item at <c>_Index</c>.
        /// </summary>
        /// <param name="_Index">The index, in <c>[0, <see cref="Count"/>)</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is outside <c>[0, <see cref="Count"/>)</c>.</exception>
        public T this[int _Index]
        {
            get
            {
                this.CheckIndex(_Index);
                return this.items[_Index];
            }
            set
            {
                this.CheckIndex(_Index);
                this.items[_Index] = value;
                this.version++;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an empty list with no minimum capacity.
        /// </summary>
        public ArrayBackedList() : this(0) { }

        /// <summary>
        /// Creates an empty list whose capacity never drops below <c>_MinSize</c>.
        /// </summary>
        /// <param name="_MinSize">The minimum capacity, allocated now.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_MinSize</c> is negative.</exception>
        public ArrayBackedList(int _MinSize)
        {
            if (_MinSize < 0) throw new ArgumentOutOfRangeException(nameof(_MinSize), _MinSize, "Must not be negative.");

            this.minSize = _MinSize;
            this.items = _MinSize == 0 ? Array.Empty<T>() : new T[_MinSize];
        }

        /// <summary>
        /// Creates a list with the items of <c>_Collection</c>.
        /// </summary>
        /// <param name="_Collection">The items to add.</param>
        /// <param name="_MinSize">The minimum capacity.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_MinSize</c> is negative.</exception>
        public ArrayBackedList(IEnumerable<T> _Collection, int _MinSize = 0) : this(_MinSize)
        {
            this.AddRange(_Collection);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Returns the items as a <see cref="Span{T}"/> over the backing array. <br/>
        /// <b>The span is invalid after the list grows, shrinks or is cleared; don't keep it across such calls.</b>
        /// </summary>
        /// <returns>The first <see cref="Count"/> slots of the backing array.</returns>
        public Span<T> AsSpan()
        {
            return this.items.AsSpan(0, this.count);
        }

        /// <summary>
        /// Adds an item at the end.
        /// </summary>
        /// <param name="_Item">The item to add.</param>
        public void Add(T _Item)
        {
            this.EnsureCapacity(this.count + 1);
            this.items[this.count++] = _Item;
            this.version++;
        }

        /// <summary>
        /// Adds the items of <c>_Collection</c> at the end.
        /// </summary>
        /// <param name="_Collection">The items to add.</param>
        public void AddRange(IEnumerable<T> _Collection)
        {
            if (_Collection is ICollection<T> _collection)
            {
                this.EnsureCapacity(this.count + _collection.Count);
                _collection.CopyTo(this.items, this.count);
                this.count += _collection.Count;
                this.version++;
                return;
            }

            foreach (var _item in _Collection)
            {
                this.Add(_item);
            }
        }

        /// <summary>
        /// Removes every item and keeps the backing array, so later adds don't allocate. <br/>
        /// <i>Call <see cref="TrimExcess"/> afterwards to release the memory.</i>
        /// </summary>
        public void Clear()
        {
            Array.Clear(this.items, 0, this.count);
            this.count = 0;
            this.version++;
        }

        /// <summary>
        /// Checks if the list has an item equal to <c>_Item</c>, by <see cref="EqualityComparer{T}.Default"/>.
        /// </summary>
        /// <param name="_Item">The item to look for.</param>
        /// <returns>True if the list has the item, false otherwise.</returns>
        public bool Contains(T _Item)
        {
            return this.IndexOf(_Item) >= 0;
        }

        /// <summary>
        /// Copies the items into <c>_Array</c>, starting at <c>_ArrayIndex</c>.
        /// </summary>
        /// <param name="_Array">The array to copy into.</param>
        /// <param name="_ArrayIndex">The index in <c>_Array</c> of the first item.</param>
        public void CopyTo(T[] _Array, int _ArrayIndex)
        {
            Array.Copy(this.items, 0, _Array, _ArrayIndex, this.count);
        }

        /// <summary>
        /// Returns the index of the first item equal to <c>_Item</c>, by <see cref="EqualityComparer{T}.Default"/>.
        /// </summary>
        /// <param name="_Item">The item to look for.</param>
        /// <returns>The index, or <c>-1</c> if the list doesn't have the item.</returns>
        public int IndexOf(T _Item)
        {
            return Array.IndexOf(this.items, _Item, 0, this.count);
        }

        /// <summary>
        /// Inserts an item at <c>_Index</c> and moves the following items back by one.
        /// </summary>
        /// <param name="_Index">The index, in <c>[0, <see cref="Count"/>]</c>.</param>
        /// <param name="_Item">The item to insert.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is outside <c>[0, <see cref="Count"/>]</c>.</exception>
        public void Insert(int _Index, T _Item)
        {
            if ((uint)_Index > (uint)this.count) throw new ArgumentOutOfRangeException(nameof(_Index), _Index, $"Must be in [0, {this.count}].");

            this.EnsureCapacity(this.count + 1);
            Array.Copy(this.items, _Index, this.items, _Index + 1, this.count - _Index);
            this.items[_Index] = _Item;
            this.count++;
            this.version++;
        }

        /// <summary>
        /// Removes the first item equal to <c>_Item</c> and keeps the order. <br/>
        /// <i>Use <see cref="RemoveUnordered"/> when the order doesn't matter.</i>
        /// </summary>
        /// <param name="_Item">The item to remove.</param>
        /// <returns>True if the item was removed, false if the list doesn't have it.</returns>
        public bool Remove(T _Item)
        {
            var _index = this.IndexOf(_Item);

            if (_index < 0)
            {
                return false;
            }

            this.RemoveAt(_index);
            return true;
        }

        /// <summary>
        /// Removes the first item equal to <c>_Item</c> by moving the last item into its place.
        /// </summary>
        /// <param name="_Item">The item to remove.</param>
        /// <returns>True if the item was removed, false if the list doesn't have it.</returns>
        public bool RemoveUnordered(T _Item)
        {
            var _index = this.IndexOf(_Item);

            if (_index < 0)
            {
                return false;
            }

            this.RemoveAtUnordered(_index);
            return true;
        }

        /// <summary>
        /// Removes the item at <c>_Index</c> and moves the following items forward by one. <br/>
        /// <i>Use <see cref="RemoveAtUnordered"/> when the order doesn't matter.</i>
        /// </summary>
        /// <param name="_Index">The index, in <c>[0, <see cref="Count"/>)</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is outside <c>[0, <see cref="Count"/>)</c>.</exception>
        public void RemoveAt(int _Index)
        {
            this.CheckIndex(_Index);

            this.count--;
            Array.Copy(this.items, _Index + 1, this.items, _Index, this.count - _Index);
            this.items[this.count] = default;
            this.version++;
        }

        /// <summary>
        /// Removes the item at <c>_Index</c> by moving the last item into its place, in O(1).
        /// </summary>
        /// <param name="_Index">The index, in <c>[0, <see cref="Count"/>)</c>.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is outside <c>[0, <see cref="Count"/>)</c>.</exception>
        public void RemoveAtUnordered(int _Index)
        {
            this.CheckIndex(_Index);

            this.count--;
            this.items[_Index] = this.items[this.count];
            this.items[this.count] = default;
            this.version++;
        }

        /// <summary>
        /// Shrinks the backing array to <see cref="Count"/>, but not below <see cref="MinSize"/>.
        /// </summary>
        public void TrimExcess()
        {
            var _capacity = Math.Max(this.minSize, this.count);

            if (this.Capacity > _capacity)
            {
                Array.Resize(ref this.items, _capacity);
                this.version++;
            }
        }

        /// <summary>
        /// Returns an enumerator over the items, without allocating.
        /// </summary>
        /// <returns>The <see cref="Enumerator"/>.</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        /// <inheritdoc/>
        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Grows the backing array to hold at least <c>_Capacity</c> items, doubling it at least.
        /// </summary>
        /// <param name="_Capacity">The capacity needed.</param>
        private void EnsureCapacity(int _Capacity)
        {
            if (_Capacity <= this.Capacity)
            {
                return;
            }

            var _newCapacity = Math.Max(Math.Max(this.Capacity * 2, 4), _Capacity);
            Array.Resize(ref this.items, _newCapacity);
        }

        /// <summary>
        /// Throws if <c>_Index</c> isn't the index of an item.
        /// </summary>
        /// <param name="_Index">The index to check.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is outside <c>[0, <see cref="Count"/>)</c>.</exception>
        private void CheckIndex(int _Index)
        {
            if ((uint)_Index >= (uint)this.count) throw new ArgumentOutOfRangeException(nameof(_Index), _Index, $"Must be in [0, {this.count}).");
        }

        /// <summary>
        /// Hands the items to Unity without the spare slots. <br/>
        /// <i>Allocates a copy when there are spare slots; Unity calls this on each save and clone, and while the Inspector shows the object.</i>
        /// </summary>
        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
            this.items ??= Array.Empty<T>(); // Unity can make the object without a constructor.
            this.elements = this.count == this.items.Length ? this.items : this.AsSpan().ToArray();
            this.savesOnlyItems = true;
        }

        /// <summary>
        /// Takes over the saved items, also rows added in the Inspector, and restores the minimum capacity. <br/>
        /// <i>Repairs values edited by hand: a missing array, a count beyond the array, a negative minimum.</i>
        /// </summary>
        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            this.items = this.elements ?? Array.Empty<T>();
            this.count = this.savesOnlyItems ? this.items.Length : Math.Clamp(this.count, 0, this.items.Length);
            this.minSize = Math.Max(this.minSize, 0);

            if (this.items.Length < this.minSize)
            {
                Array.Resize(ref this.items, this.minSize);
            }

            this.version++;
        }
        #endregion

        #region Types
        /// <summary>
        /// Enumerates the items of an <see cref="ArrayBackedList{T}"/> without allocating.
        /// </summary>
        public struct Enumerator : IEnumerator<T>
        {
            #region Fields
            /// <summary>
            /// The list being enumerated.
            /// </summary>
            private readonly ArrayBackedList<T> list;
            /// <summary>
            /// <see cref="ArrayBackedList{T}.version"/> when the enumeration started.
            /// </summary>
            private readonly int version;
            /// <summary>
            /// The index of <see cref="Current"/>.
            /// </summary>
            private int index;
            #endregion

            #region Properties
            /// <summary>
            /// The current item.
            /// </summary>
            public T Current { get; private set; }
            /// <inheritdoc/>
            object IEnumerator.Current => this.Current;
            #endregion

            #region Constructors
            /// <summary>
            /// Starts an enumeration of <c>_List</c>.
            /// </summary>
            /// <param name="_List">The list to enumerate.</param>
            internal Enumerator(ArrayBackedList<T> _List)
            {
                this.list = _List;
                this.version = _List.version;
                this.index = -1;
                this.Current = default;
            }
            #endregion

            #region Methods
            /// <summary>
            /// Moves to the next item.
            /// </summary>
            /// <returns>True if there is a next item, false at the end.</returns>
            /// <exception cref="InvalidOperationException">When the list changed since the enumeration started.</exception>
            public bool MoveNext()
            {
                if (this.version != this.list.version) throw new InvalidOperationException("The list changed during enumeration.");

                if (++this.index < this.list.count)
                {
                    this.Current = this.list.items[this.index];
                    return true;
                }

                this.Current = default;
                return false;
            }

            /// <summary>
            /// Restarts the enumeration.
            /// </summary>
            public void Reset()
            {
                this.index = -1;
                this.Current = default;
            }

            /// <summary>
            /// Does nothing.
            /// </summary>
            public void Dispose() { }
            #endregion
        }
        #endregion
    }
}
