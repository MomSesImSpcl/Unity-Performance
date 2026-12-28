using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws a field marked with <see cref="ChildLabelAttribute"/> as a foldout whose child <see cref="ChildLabelAttribute.MemberName"/> gets the label <see cref="ChildLabelAttribute.NewLabel"/>. <br/>
    /// <i>On a collection field Unity calls this drawer per element, so the child of each element is relabeled.</i> <br/>
    /// <i>Odin users get <c>MomSesImSpcl.Utilities.Odin.Editor.ChildLabelDrawer</c> instead.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(ChildLabelAttribute))]
    public sealed class ChildLabelDrawer : PropertyDrawer
    {
        #region Methods
        /// <summary>
        /// Draws the foldout and, when expanded, every visible child.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The field.</param>
        /// <param name="_Label">The label of the field.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            if (!_Property.hasVisibleChildren)
            {
                EditorGUI.PropertyField(_Position, _Property, _Label, true);
                return;
            }

            var _line = new Rect(_Position.x, _Position.y, _Position.width, EditorGUIUtility.singleLineHeight);
            _Property.isExpanded = EditorGUI.Foldout(_line, _Property.isExpanded, _Label, true);

            if (!_Property.isExpanded)
            {
                return;
            }

            var _attribute = (ChildLabelAttribute)base.attribute;
            var _y = _line.yMax + EditorGUIUtility.standardVerticalSpacing;
            var _end = _Property.GetEndProperty();
            var _child = _Property.Copy();

            EditorGUI.indentLevel++;

            for (var _enterChildren = true; _child.NextVisible(_enterChildren) && !SerializedProperty.EqualContents(_child, _end); _enterChildren = false)
            {
                var _height = EditorGUI.GetPropertyHeight(_child, true);
                var _rect = new Rect(_Position.x, _y, _Position.width, _height);

                if (_child.name == _attribute.MemberName)
                {
                    EditorGUI.PropertyField(_rect, _child, new GUIContent(_attribute.NewLabel, _child.tooltip), true);
                }
                else
                {
                    EditorGUI.PropertyField(_rect, _child, true);
                }

                _y += _height + EditorGUIUtility.standardVerticalSpacing;
            }

            EditorGUI.indentLevel--;
        }

        /// <summary>
        /// Returns the height of the foldout plus, when expanded, every visible child.
        /// </summary>
        /// <param name="_Property">The field.</param>
        /// <param name="_Label">The label of the field.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            // Every child line has the same height under either label, so the default height of the field already fits.
            return EditorGUI.GetPropertyHeight(_Property, _Label, true);
        }
        #endregion
    }
}
