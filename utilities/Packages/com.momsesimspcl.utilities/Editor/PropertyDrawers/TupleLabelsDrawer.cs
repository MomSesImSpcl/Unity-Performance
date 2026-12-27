#nullable enable
using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws a <see cref="SerializedTuple{T1,T2}"/> with <see cref="TupleLabelsAttribute"/> on one line, each item with its label. <br/>
    /// <i>Any other field is drawn as usual.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(TupleLabelsAttribute))]
    public sealed class TupleLabelsDrawer : PropertyDrawer
    {
        #region Constants
        /// <summary>
        /// The space between the two items, in pixels.
        /// </summary>
        private const float SPACING = 4;
        #endregion

        #region Methods
        /// <inheritdoc/>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            var (_item1, _item2) = GetItems(_Property);

            if (_item1 == null || _item2 == null)
            {
                return EditorGUI.GetPropertyHeight(_Property, _Label, true);
            }

            return Mathf.Max(EditorGUI.GetPropertyHeight(_item1, GUIContent.none), EditorGUI.GetPropertyHeight(_item2, GUIContent.none));
        }

        /// <inheritdoc/>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var (_item1, _item2) = GetItems(_Property);

            if (_item1 == null || _item2 == null)
            {
                EditorGUI.PropertyField(_Position, _Property, _Label, true);
                return;
            }

            var _attribute = (TupleLabelsAttribute)this.attribute;

            using (new EditorGUI.PropertyScope(_Position, _Label, _Property))
            {
                var _content = EditorGUI.PrefixLabel(_Position, GUIUtility.GetControlID(FocusType.Passive), _Label);
                var _indentLevel = EditorGUI.indentLevel;
                var _labelWidth = EditorGUIUtility.labelWidth;
                EditorGUI.indentLevel = 0;

                var _width = (_content.width - SPACING) / 2;
                DrawItem(new Rect(_content.x, _content.y, _width, _content.height), _item1, _attribute.Item1Label);
                DrawItem(new Rect(_content.x + _width + SPACING, _content.y, _width, _content.height), _item2, _attribute.Item2Label);

                EditorGUI.indentLevel = _indentLevel;
                EditorGUIUtility.labelWidth = _labelWidth;
            }
        }

        /// <summary>
        /// Finds the two items of a <see cref="SerializedTuple{T1,T2}"/> property.
        /// </summary>
        /// <param name="_Property">The property with <see cref="TupleLabelsAttribute"/>.</param>
        /// <returns>The two items; <c>null</c> when <c>_Property</c> isn't a <see cref="SerializedTuple{T1,T2}"/>.</returns>
        internal static (SerializedProperty? Item1, SerializedProperty? Item2) GetItems(SerializedProperty _Property)
        {
            return (_Property.FindPropertyRelative(SerializedTuple<object, object>.ITEM1), _Property.FindPropertyRelative(SerializedTuple<object, object>.ITEM2));
        }

        /// <summary>
        /// Draws one item with its label, the label as wide as its text.
        /// </summary>
        /// <param name="_Position">The <see cref="Rect"/> of the item and its label.</param>
        /// <param name="_Item">The item.</param>
        /// <param name="_Label">The label.</param>
        private static void DrawItem(Rect _Position, SerializedProperty _Item, string _Label)
        {
            var _content = new GUIContent(_Label);
            EditorGUIUtility.labelWidth = EditorStyles.label.CalcSize(_content).x + SPACING;
            EditorGUI.PropertyField(_Position, _Item, _content);
        }
        #endregion
    }
}
