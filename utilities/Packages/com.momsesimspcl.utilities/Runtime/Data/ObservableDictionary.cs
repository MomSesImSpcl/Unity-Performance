#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A <see cref="Dictionary{TKey,TValue}"/> that raises an event for every change. <br/>
    /// <i>Each event is raised after the change is made, before the changing method returns.</i> <br/>
    /// <b>Not thread-safe, like <see cref="Dictionary{TKey,TValue}"/>.</b>
    /// </summary>
    /// <typeparam name="TKey">The type of the keys.</typeparam>
    /// <typeparam name="TValue">The type of the values.</typeparam>
    public sealed class ObservableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, IReadOnlyDictionary<TKey, TValue> where TKey : notnull
    {
        #region Fields
        /// <summary>
        /// Stores the entries.
        /// </summary>
        private readonly Dictionary<TKey, TValue> dictionary;
        #endregion

        #region Events
        /// <summary>
        /// Raised with the key and value of each added entry.
        /// </summary>
        public event Action<TKey, TValue>? ItemAdded;
        /// <summary>
        /// Raised with the key and the removed value of each removed entry. Not raised by <see cref="Clear"/>.
        /// </summary>
        public event Action<TKey, TValue>? ItemRemoved;
        /// <summary>
        /// Raised with the key and the new value when the indexer replaces a value with a different one.
        /// </summary>
        public event Action<TKey, TValue>? ItemUpdated;
        /// <summary>
        /// Raised once by <see cref="Clear"/>, instead of <see cref="ItemRemoved"/> per entry.
        /// </summary>
        public event Action? Cleared;
        #endregion

        #region Indexer
        /// <summary>
        /// Gets the value of <c>_Key</c>, or sets it: raises <see cref="ItemAdded"/> for a new key, <see cref="ItemUpdated"/> for a different value of an existing key, nothing for an equal value.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <exception cref="KeyNotFoundException">When getting a key that doesn't exist.</exception>
        public TValue this[TKey _Key]
        {
            get => this.dictionary[_Key];
            set
            {
                if (this.dictionary.TryGetValue(_Key, out var _current))
                {
                    if (EqualityComparer<TValue>.Default.Equals(_current, value))
                    {
                        return;
                    }

                    this.dictionary[_Key] = value;
                    this.ItemUpdated?.Invoke(_Key, value);
                }
                else
                {
                    this.dictionary.Add(_Key, value);
                    this.ItemAdded?.Invoke(_Key, value);
                }
            }
        }
        #endregion

        #region Properties
        /// <summary>
        /// The keys, enumerable without allocating.
        /// </summary>
        public Dictionary<TKey, TValue>.KeyCollection Keys => this.dictionary.Keys;
        /// <summary>
        /// The values, enumerable without allocating.
        /// </summary>
        public Dictionary<TKey, TValue>.ValueCollection Values => this.dictionary.Values;
        /// <summary>
        /// The number of entries.
        /// </summary>
        public int Count => this.dictionary.Count;
        /// <inheritdoc/>
        ICollection<TKey> IDictionary<TKey, TValue>.Keys => this.dictionary.Keys;
        /// <inheritdoc/>
        ICollection<TValue> IDictionary<TKey, TValue>.Values => this.dictionary.Values;
        /// <inheritdoc/>
        IEnumerable<TKey> IReadOnlyDictionary<TKey, TValue>.Keys => this.dictionary.Keys;
        /// <inheritdoc/>
        IEnumerable<TValue> IReadOnlyDictionary<TKey, TValue>.Values => this.dictionary.Values;
        /// <summary>
        /// Always false.
        /// </summary>
        bool ICollection<KeyValuePair<TKey, TValue>>.IsReadOnly => false;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an empty <see cref="ObservableDictionary{TKey,TValue}"/>.
        /// </summary>
        /// <param name="_Comparer">Compares the keys; <c>null</c> for <see cref="EqualityComparer{T}.Default"/>.</param>
        public ObservableDictionary(IEqualityComparer<TKey>? _Comparer = null) : this(0, _Comparer) { }

        /// <summary>
        /// Creates an empty <see cref="ObservableDictionary{TKey,TValue}"/> with room for <c>_Capacity</c> entries.
        /// </summary>
        /// <param name="_Capacity">The number of entries to allocate room for.</param>
        /// <param name="_Comparer">Compares the keys; <c>null</c> for <see cref="EqualityComparer{T}.Default"/>.</param>
        public ObservableDictionary(int _Capacity, IEqualityComparer<TKey>? _Comparer = null)
        {
            this.dictionary = new Dictionary<TKey, TValue>(_Capacity, _Comparer);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Adds an entry and raises <see cref="ItemAdded"/>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <param name="_Value">The value.</param>
        /// <exception cref="ArgumentException">When the key already exists.</exception>
        public void Add(TKey _Key, TValue _Value)
        {
            this.dictionary.Add(_Key, _Value);
            this.ItemAdded?.Invoke(_Key, _Value);
        }

        /// <inheritdoc cref="Add(TKey, TValue)"/>
        /// <param name="_Item">The entry.</param>
        void ICollection<KeyValuePair<TKey, TValue>>.Add(KeyValuePair<TKey, TValue> _Item)
        {
            this.Add(_Item.Key, _Item.Value);
        }

        /// <summary>
        /// Removes the entry with <c>_Key</c> and raises <see cref="ItemRemoved"/>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <returns>True if the entry was removed, false if the key doesn't exist.</returns>
        public bool Remove(TKey _Key)
        {
            if (!this.dictionary.Remove(_Key, out var _value))
            {
                return false;
            }

            this.ItemRemoved?.Invoke(_Key, _value);
            return true;
        }

        /// <summary>
        /// Removes the entry only if both its key and its value match <c>_Item</c>, and raises <see cref="ItemRemoved"/>.
        /// </summary>
        /// <param name="_Item">The entry to remove.</param>
        /// <returns>True if the entry was removed, false if the key doesn't exist or has a different value.</returns>
        public bool Remove(KeyValuePair<TKey, TValue> _Item)
        {
            if (!((ICollection<KeyValuePair<TKey, TValue>>)this.dictionary).Remove(_Item))
            {
                return false;
            }

            this.ItemRemoved?.Invoke(_Item.Key, _Item.Value);
            return true;
        }

        /// <summary>
        /// Removes every entry and raises <see cref="Cleared"/> once. Does nothing when empty.
        /// </summary>
        public void Clear()
        {
            if (this.dictionary.Count == 0)
            {
                return;
            }

            this.dictionary.Clear();
            this.Cleared?.Invoke();
        }

        /// <summary>
        /// Gets the value of <c>_Key</c>.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <param name="_Value">The value; <c>default</c> when the method returns false.</param>
        /// <returns>True if the key exists, false otherwise.</returns>
        public bool TryGetValue(TKey _Key, out TValue _Value)
        {
            return this.dictionary.TryGetValue(_Key, out _Value);
        }

        /// <summary>
        /// Checks if <c>_Key</c> exists.
        /// </summary>
        /// <param name="_Key">The key.</param>
        /// <returns>True if the key exists, false otherwise.</returns>
        public bool ContainsKey(TKey _Key)
        {
            return this.dictionary.ContainsKey(_Key);
        }

        /// <inheritdoc/>
        bool ICollection<KeyValuePair<TKey, TValue>>.Contains(KeyValuePair<TKey, TValue> _Item)
        {
            return ((ICollection<KeyValuePair<TKey, TValue>>)this.dictionary).Contains(_Item);
        }

        /// <inheritdoc/>
        void ICollection<KeyValuePair<TKey, TValue>>.CopyTo(KeyValuePair<TKey, TValue>[] _Array, int _ArrayIndex)
        {
            ((ICollection<KeyValuePair<TKey, TValue>>)this.dictionary).CopyTo(_Array, _ArrayIndex);
        }

        /// <summary>
        /// Returns an enumerator over the entries, without allocating.
        /// </summary>
        /// <returns>The <see cref="Dictionary{TKey,TValue}.Enumerator"/>.</returns>
        public Dictionary<TKey, TValue>.Enumerator GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.dictionary.GetEnumerator();
        }
        #endregion
    }
}
