using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws an <see cref="Optional{T}"/> as a toggle for <see cref="Optional{T}.HasValue"/> next to the value. <br/>
    /// <i>A value that needs more than one line goes below the toggle. Editing the value sets the toggle.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(Optional<>))]
    public sealed class OptionalDrawer : PropertyDrawer
    {
        #region Constants
        /// <summary>
        /// The width of the toggle and the space after it, in pixels.
        /// </summary>
        private const float TOGGLE_WIDTH = 18;
        #endregion

        #region Methods
        /// <inheritdoc/>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            var _value = _Property.FindPropertyRelative(Optional<object>.VALUE);
            var _inlineHeight = EditorGUI.GetPropertyHeight(_value, GUIContent.none, true);

            if (IsInline(_inlineHeight))
            {
                return _inlineHeight;
            }

            return EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing + EditorGUI.GetPropertyHeight(_value, true);
        }

        /// <inheritdoc/>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _value = _Property.FindPropertyRelative(Optional<object>.VALUE);
            var _hasValue = _Property.FindPropertyRelative(Optional<object>.HAS_VALUE);

            using (new EditorGUI.PropertyScope(_Position, _Label, _Property))
            {
                var _line = new Rect(_Position.x, _Position.y, _Position.width, EditorGUIUtility.singleLineHeight);
                var _content = EditorGUI.PrefixLabel(_line, GUIUtility.GetControlID(FocusType.Passive), _Label);
                var _indentLevel = EditorGUI.indentLevel;
                EditorGUI.indentLevel = 0;
                EditorGUI.PropertyField(new Rect(_content.x, _content.y, TOGGLE_WIDTH, _content.height), _hasValue, GUIContent.none);
                EditorGUI.indentLevel = _indentLevel;

                EditorGUI.BeginChangeCheck();

                if (IsInline(EditorGUI.GetPropertyHeight(_value, GUIContent.none, true)))
                {
                    EditorGUI.indentLevel = 0;
                    EditorGUI.PropertyField(new Rect(_content.x + TOGGLE_WIDTH, _Position.y, _content.width - TOGGLE_WIDTH, _Position.height), _value, GUIContent.none, true);
                    EditorGUI.indentLevel = _indentLevel;
                }
                else
                {
                    var _offset = EditorGUIUtility.singleLineHeight + EditorGUIUtility.standardVerticalSpacing;
                    EditorGUI.indentLevel++;
                    EditorGUI.PropertyField(new Rect(_Position.x, _Position.y + _offset, _Position.width, _Position.height - _offset), _value, true);
                    EditorGUI.indentLevel--;
                }

                if (EditorGUI.EndChangeCheck())
                {
                    _hasValue.boolValue = true;
                }
            }
        }

        /// <summary>
        /// Checks if the value fits next to the toggle.
        /// </summary>
        /// <param name="_InlineHeight">The height of the value without a label.</param>
        /// <returns>True if the value needs one line, false otherwise.</returns>
        private static bool IsInline(float _InlineHeight)
        {
            return _InlineHeight <= EditorGUIUtility.singleLineHeight;
        }
        #endregion
    }
}
