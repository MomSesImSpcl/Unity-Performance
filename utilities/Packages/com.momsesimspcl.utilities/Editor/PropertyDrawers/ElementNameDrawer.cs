using System;
using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws the elements of a collection field marked with <see cref="ElementNameAttribute"/> or <see cref="ElementNamesAttribute"/> with a custom label. <br/>
    /// <i>Falls back to the default label for a field that isn't a collection element, or an index past the end of <see cref="ElementNamesAttribute.ElementNames"/>.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(ElementNameAttribute))]
    [CustomPropertyDrawer(typeof(ElementNamesAttribute))]
    public sealed class ElementNameDrawer : PropertyDrawer
    {
        #region Methods
        /// <summary>
        /// Draws the element with its custom label.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The element.</param>
        /// <param name="_Label">The default label.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _index = GetElementIndex(_Property.propertyPath);

            if (GetLabel(base.attribute, _index) is { } _text)
            {
                _Label.text = _text;
            }

            EditorGUI.PropertyField(_Position, _Property, _Label, true);
        }

        /// <summary>
        /// Returns the height of the element, including its children when expanded.
        /// </summary>
        /// <param name="_Property">The element.</param>
        /// <param name="_Label">The label.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            return EditorGUI.GetPropertyHeight(_Property, _Label, true);
        }

        /// <summary>
        /// Returns the custom label of the element at <c>_Index</c>.
        /// </summary>
        /// <param name="_Attribute">The <see cref="ElementNameAttribute"/> or <see cref="ElementNamesAttribute"/>.</param>
        /// <param name="_Index">The index of the element; <c>-1</c> if the field isn't a collection element.</param>
        /// <returns>The label, or <c>null</c> for the default label.</returns>
        internal static string GetLabel(PropertyAttribute _Attribute, int _Index)
        {
            if (_Index < 0)
            {
                return null;
            }

            var (_name, _displayIndex) = _Attribute switch
            {
                ElementNameAttribute _attribute => (_attribute.ElementName, _attribute.DisplayIndex),
                ElementNamesAttribute _attribute when _Index < _attribute.ElementNames.Length => (_attribute.ElementNames[_Index], _attribute.DisplayIndex),
                _ => (null, false)
            };

            return _name is null ? null : _displayIndex ? $"{_name} {_Index}" : _name;
        }

        /// <summary>
        /// Gets the index of the collection element at <c>_PropertyPath</c>, e.g. <c>3</c> for <c>a.Array.data[2].b.Array.data[3]</c>.
        /// </summary>
        /// <param name="_PropertyPath">The <see cref="SerializedProperty.propertyPath"/>.</param>
        /// <returns>The index, or <c>-1</c> if the path doesn't end in a collection element.</returns>
        internal static int GetElementIndex(string _PropertyPath)
        {
            if (!_PropertyPath.EndsWith(']'))
            {
                return -1;
            }

            var _start = _PropertyPath.LastIndexOf('[') + 1;
            return int.TryParse(_PropertyPath.AsSpan(_start, _PropertyPath.Length - 1 - _start), out var _index) ? _index : -1;
        }
        #endregion
    }
}
