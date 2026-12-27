using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws a <see cref="SelectableList{T}"/> as a foldout with <b>Select all</b> and <b>Select none</b> buttons above its entries. <br/>
    /// <i>With <see cref="SelectableList{T}.ReadOnly"/>, the values are greyed out and entries can't be added, removed or moved.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(SelectableList<>))]
    public sealed class SelectableListDrawer : PropertyDrawer
    {
        #region Constants
        /// <summary>
        /// The width of a checkbox and the space after it, in pixels.
        /// </summary>
        private const float TOGGLE_WIDTH = 18;
        #endregion

        #region Properties
        /// <summary>
        /// The height of one line plus the space below it.
        /// </summary>
        private static float Line => EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
        #endregion

        #region Methods
        /// <inheritdoc/>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            if (!_Property.isExpanded)
            {
                return EditorGUIUtility.singleLineHeight;
            }

            var _entries = _Property.FindPropertyRelative(SelectableList<object>.ENTRIES);

            if (!_Property.FindPropertyRelative(SelectableList<object>.READ_ONLY).boolValue)
            {
                return Line * 2 + EditorGUI.GetPropertyHeight(_entries, true);
            }

            var _height = Line * 2;

            for (var i = 0; i < _entries.arraySize; i++)
            {
                _height += GetEntryHeight(_entries.GetArrayElementAtIndex(i)) + EditorGUIUtility.standardVerticalSpacing;
            }

            return _height;
        }

        /// <inheritdoc/>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            using (new EditorGUI.PropertyScope(_Position, _Label, _Property))
            {
                var _line = new Rect(_Position.x, _Position.y, _Position.width, EditorGUIUtility.singleLineHeight);
                _Property.isExpanded = EditorGUI.Foldout(_line, _Property.isExpanded, _Label, true);

                if (!_Property.isExpanded)
                {
                    return;
                }

                var _entries = _Property.FindPropertyRelative(SelectableList<object>.ENTRIES);
                var _readOnly = _Property.FindPropertyRelative(SelectableList<object>.READ_ONLY).boolValue;

                using (new EditorGUI.IndentLevelScope())
                {
                    _line.y += Line;
                    var _buttons = EditorGUI.IndentedRect(_line);
                    var _half = new Rect(_buttons.x, _buttons.y, _buttons.width / 2, _buttons.height);

                    if (GUI.Button(_half, "Select all"))
                    {
                        SetAllSelected(_entries, true);
                    }

                    _half.x += _half.width;

                    if (GUI.Button(_half, "Select none"))
                    {
                        SetAllSelected(_entries, false);
                    }

                    var _rest = new Rect(_Position.x, _line.y + Line, _Position.width, 0);

                    if (!_readOnly)
                    {
                        _rest.height = EditorGUI.GetPropertyHeight(_entries, true);
                        EditorGUI.PropertyField(_rest, _entries, true);
                        return;
                    }

                    for (var i = 0; i < _entries.arraySize; i++)
                    {
                        var _entry = _entries.GetArrayElementAtIndex(i);
                        _rest.height = GetEntryHeight(_entry);
                        DrawEntry(EditorGUI.IndentedRect(_rest), _entry, true);
                        _rest.y += _rest.height + EditorGUIUtility.standardVerticalSpacing;
                    }
                }
            }
        }

        /// <summary>
        /// Selects or deselects every entry; undo comes with the <see cref="SerializedObject"/>.
        /// </summary>
        /// <param name="_Entries">The serialized entries of a <see cref="SelectableList{T}"/>.</param>
        /// <param name="_Selected">Whether the entries are selected.</param>
        internal static void SetAllSelected(SerializedProperty _Entries, bool _Selected)
        {
            for (var i = 0; i < _Entries.arraySize; i++)
            {
                _Entries.GetArrayElementAtIndex(i).FindPropertyRelative(SelectableList<object>.Entry.SELECTED).boolValue = _Selected;
            }
        }

        /// <summary>
        /// The height of an entry: its value, at least one line.
        /// </summary>
        /// <param name="_Entry">The serialized <see cref="SelectableList{T}.Entry"/>.</param>
        /// <returns>The height in pixels.</returns>
        internal static float GetEntryHeight(SerializedProperty _Entry)
        {
            return Mathf.Max(EditorGUIUtility.singleLineHeight, EditorGUI.GetPropertyHeight(_Entry.FindPropertyRelative(SelectableList<object>.Entry.VALUE), GUIContent.none, true));
        }

        /// <summary>
        /// Draws an entry as a checkbox followed by its value.
        /// </summary>
        /// <param name="_Position">The <see cref="Rect"/> of the entry, without indent.</param>
        /// <param name="_Entry">The serialized <see cref="SelectableList{T}.Entry"/>.</param>
        /// <param name="_ReadOnly">True to grey out the value.</param>
        internal static void DrawEntry(Rect _Position, SerializedProperty _Entry, bool _ReadOnly)
        {
            var _indentLevel = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;
            EditorGUI.PropertyField(new Rect(_Position.x, _Position.y, TOGGLE_WIDTH, EditorGUIUtility.singleLineHeight), _Entry.FindPropertyRelative(SelectableList<object>.Entry.SELECTED), GUIContent.none);

            using (new EditorGUI.DisabledScope(_ReadOnly))
            {
                EditorGUI.PropertyField(new Rect(_Position.x + TOGGLE_WIDTH, _Position.y, _Position.width - TOGGLE_WIDTH, _Position.height), _Entry.FindPropertyRelative(SelectableList<object>.Entry.VALUE), GUIContent.none, true);
            }

            EditorGUI.indentLevel = _indentLevel;
        }
        #endregion
    }

    /// <summary>
    /// Draws a <see cref="SelectableList{T}.Entry"/> as a checkbox followed by its value, in the list of an editable <see cref="SelectableList{T}"/>.
    /// </summary>
    [CustomPropertyDrawer(typeof(SelectableList<>.Entry))]
    public sealed class SelectableListEntryDrawer : PropertyDrawer
    {
        #region Methods
        /// <inheritdoc/>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            return SelectableListDrawer.GetEntryHeight(_Property);
        }

        /// <inheritdoc/>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            using (new EditorGUI.PropertyScope(_Position, _Label, _Property))
            {
                SelectableListDrawer.DrawEntry(_Position, _Property, false);
            }
        }
        #endregion
    }
}
