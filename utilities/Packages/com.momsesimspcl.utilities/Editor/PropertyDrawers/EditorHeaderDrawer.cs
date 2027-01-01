using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws <see cref="EditorHeaderAttribute"/> like Unity draws <see cref="HeaderAttribute"/>. <br/>
    /// <i>Unity's own drawer ignores classes that derive from its attribute.</i>
    /// </summary>
    [CustomPropertyDrawer(typeof(EditorHeaderAttribute))]
    public sealed class EditorHeaderDrawer : DecoratorDrawer
    {
        #region Properties
        /// <summary>
        /// The text of the header.
        /// </summary>
        private string Header => ((EditorHeaderAttribute)base.attribute).header;
        #endregion

        #region Methods
        /// <summary>
        /// Draws the header in an IMGUI Inspector.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        public override void OnGUI(Rect _Position)
        {
            _Position.yMin += EditorGUIUtility.singleLineHeight * .5f;
            GUI.Label(EditorGUI.IndentedRect(_Position), this.Header, EditorStyles.boldLabel);
        }

        /// <summary>
        /// Returns half a line of space and the lines of the text.
        /// </summary>
        /// <returns>The height in pixels.</returns>
        public override float GetHeight()
        {
            var _lines = this.Header.Split('\n').Length;
            var _textHeight = EditorStyles.boldLabel.CalcHeight(new GUIContent(this.Header), 1f);

            return EditorGUIUtility.singleLineHeight * 1.5f + _textHeight / _lines * (_lines - 1);
        }

        /// <summary>
        /// Creates the header for a UI Toolkit Inspector.
        /// </summary>
        /// <returns>A label with the style class of Unity's header.</returns>
        public override VisualElement CreatePropertyGUI()
        {
            var _label = new Label(this.Header);
            _label.AddToClassList("unity-header-drawer__label");
            return _label;
        }
        #endregion
    }
}
