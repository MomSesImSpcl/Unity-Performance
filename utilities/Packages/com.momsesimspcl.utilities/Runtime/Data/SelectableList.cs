using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MomSesImSpcl.Utilities
{
    /// <summary>
    /// A list of values, each with a checkbox, e.g. scenes to include in a build. <br/>
    /// <i>The Inspector has <b>Select all</b> and <b>Select none</b> buttons. With <see cref="ReadOnly"/>, only the checkboxes can be edited there; code fills the values, e.g. with <see cref="Populate"/>.</i>
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    [Serializable]
    public sealed class SelectableList<T> : IReadOnlyList<SelectableList<T>.Entry>
    {
        #region Constants
        /// <summary>
        /// The serialized name of the entries, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string ENTRIES = nameof(entries);
        /// <summary>
        /// The serialized name of <see cref="ReadOnly"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
        /// </summary>
        public const string READ_ONLY = nameof(readOnly);
        #endregion

        #region Inspector Fields
        [EditorTooltip("The values and whether each is selected.")]
        [SerializeField] private List<Entry> entries = new();
        [EditorTooltip("Whether only the checkboxes can be edited in the Inspector.")]
        [SerializeField] private bool readOnly;
        #endregion

        #region Indexer
        /// <summary>
        /// The entry at <c>_Index</c>.
        /// </summary>
        /// <param name="_Index">The index.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is out of range.</exception>
        public Entry this[int _Index] => this.entries[_Index];
        #endregion

        #region Properties
        /// <summary>
        /// The number of entries.
        /// </summary>
        public int Count => this.entries.Count;
        /// <summary>
        /// True if only the checkboxes can be edited in the Inspector, false if the values, the order and the number of entries can be edited too.
        /// </summary>
        public bool ReadOnly { get => this.readOnly; set => this.readOnly = value; }
        #endregion

        #region Constructors
        /// <summary>
        /// Creates an empty <see cref="SelectableList{T}"/>.
        /// </summary>
        public SelectableList() { }

        /// <summary>
        /// Creates an empty <see cref="SelectableList{T}"/>, e.g. <c>= new(true)</c> for a list that code fills.
        /// </summary>
        /// <param name="_ReadOnly">True if only the checkboxes can be edited in the Inspector.</param>
        public SelectableList(bool _ReadOnly)
        {
            this.readOnly = _ReadOnly;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Adds a value.
        /// </summary>
        /// <param name="_Value">The value.</param>
        /// <param name="_Selected">Whether the value is selected.</param>
        public void Add(T _Value, bool _Selected = true)
        {
            this.entries.Add(new Entry(_Value, _Selected));
        }

        /// <summary>
        /// Removes every entry.
        /// </summary>
        public void Clear()
        {
            this.entries.Clear();
        }

        /// <summary>
        /// Selects or deselects the entry at <c>_Index</c>.
        /// </summary>
        /// <param name="_Index">The index.</param>
        /// <param name="_Selected">Whether the entry is selected.</param>
        /// <exception cref="ArgumentOutOfRangeException">When <c>_Index</c> is out of range.</exception>
        public void SetSelected(int _Index, bool _Selected)
        {
            this.entries[_Index] = new Entry(this.entries[_Index].Value, _Selected);
        }

        /// <summary>
        /// Selects or deselects every entry.
        /// </summary>
        /// <param name="_Selected">Whether the entries are selected.</param>
        public void SetAllSelected(bool _Selected)
        {
            for (var i = 0; i < this.entries.Count; i++)
            {
                this.SetSelected(i, _Selected);
            }
        }

        /// <summary>
        /// Selects exactly the entries whose value is in <c>_Values</c>, and deselects the others.
        /// </summary>
        /// <param name="_Values">The values to select.</param>
        public void Select(ICollection<T> _Values)
        {
            for (var i = 0; i < this.entries.Count; i++)
            {
                this.SetSelected(i, _Values.Contains(this.entries[i].Value));
            }
        }

        /// <summary>
        /// Replaces the values with <c>_Values</c>, in their order. <br/>
        /// <i>A value that was selected stays selected; new values are not selected.</i>
        /// </summary>
        /// <param name="_Values">The new values.</param>
        public void Populate(IEnumerable<T> _Values)
        {
            var _selected = new HashSet<T>();

            foreach (var _entry in this.entries)
            {
                if (_entry.Selected)
                {
                    _selected.Add(_entry.Value);
                }
            }

            this.entries.Clear();

            foreach (var _value in _Values)
            {
                this.entries.Add(new Entry(_value, _selected.Contains(_value)));
            }
        }

        /// <summary>
        /// Adds the selected values to <c>_Results</c>, in order.
        /// </summary>
        /// <param name="_Results">Receives the selected values; not cleared first.</param>
        public void GetSelected(List<T> _Results)
        {
            foreach (var _entry in this.entries)
            {
                if (_entry.Selected)
                {
                    _Results.Add(_entry.Value);
                }
            }
        }

        /// <summary>
        /// Returns an enumerator over the entries, without allocating.
        /// </summary>
        /// <returns>The <see cref="List{T}.Enumerator"/>.</returns>
        public List<Entry>.Enumerator GetEnumerator()
        {
            return this.entries.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator<Entry> IEnumerable<Entry>.GetEnumerator()
        {
            return this.entries.GetEnumerator();
        }

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.entries.GetEnumerator();
        }
        #endregion

        #region Types
        /// <summary>
        /// A value of a <see cref="SelectableList{T}"/> and whether it is selected.
        /// </summary>
        [Serializable]
        public struct Entry
        {
            #region Constants
            /// <summary>
            /// The serialized name of <see cref="Selected"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
            /// </summary>
            public const string SELECTED = nameof(selected);
            /// <summary>
            /// The serialized name of <see cref="Value"/>, for <c>SerializedProperty.FindPropertyRelative</c>.
            /// </summary>
            public const string VALUE = nameof(value);
            #endregion

            #region Inspector Fields
            [EditorTooltip("Whether the value is selected.")]
            [SerializeField] private bool selected;
            [EditorTooltip("The value.")]
            [SerializeField] private T value;
            #endregion

            #region Properties
            /// <summary>
            /// True if the value is selected, false otherwise.
            /// </summary>
            public bool Selected => this.selected;
            /// <summary>
            /// The value.
            /// </summary>
            public T Value => this.value;
            #endregion

            #region Constructors
            /// <summary>
            /// Creates an entry of <c>_Value</c>.
            /// </summary>
            /// <param name="_Value">The value.</param>
            /// <param name="_Selected">Whether the value is selected.</param>
            public Entry(T _Value, bool _Selected)
            {
                this.value = _Value;
                this.selected = _Selected;
            }
            #endregion

            #region Methods
            /// <summary>
            /// Formats the entry.
            /// </summary>
            /// <returns>E.g. <c>[x] value</c> or <c>[ ] value</c>.</returns>
            public override string ToString()
            {
                return $"[{(this.selected ? 'x' : ' ')}] {this.value}";
            }
            #endregion
        }
        #endregion
    }
}
