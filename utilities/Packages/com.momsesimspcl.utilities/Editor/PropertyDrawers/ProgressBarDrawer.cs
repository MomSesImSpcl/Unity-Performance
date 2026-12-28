using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws a <see cref="ProgressBar"/> as one bar with the label, the steps and the remaining time.
    /// </summary>
    [CustomPropertyDrawer(typeof(ProgressBar))]
    public sealed class ProgressBarDrawer : PropertyDrawer
    {
        #region Methods
        /// <summary>
        /// Draws the bar.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The <see cref="ProgressBar"/> property.</param>
        /// <param name="_Label">The label.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _value = _Property.FindPropertyRelative(ProgressBar.VALUE).ulongValue;
            var _max = _Property.FindPropertyRelative(ProgressBar.MAX).ulongValue;
            var _remainingTime = _Property.FindPropertyRelative(ProgressBar.REMAINING_TIME).stringValue;

            EditorGUI.ProgressBar(_Position, _max == 0 ? 0f : (float)((double)_value / _max), GetText(_Label.text, _value, _max, _remainingTime));
        }

        /// <summary>
        /// Returns one line.
        /// </summary>
        /// <param name="_Property">The <see cref="ProgressBar"/> property.</param>
        /// <param name="_Label">The label.</param>
        /// <returns>The height in pixels.</returns>
        public override float GetPropertyHeight(SerializedProperty _Property, GUIContent _Label)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        /// <summary>
        /// Builds the text shown on the bar.
        /// </summary>
        /// <param name="_Label">The label of the field.</param>
        /// <param name="_Value">The number of completed steps.</param>
        /// <param name="_Max">The number of steps.</param>
        /// <param name="_RemainingTime">The formatted remaining time.</param>
        /// <returns>E.g. <c>Import: 3 / 10 (00:42 left)</c>, or <c>Import: 10 / 10</c> once done.</returns>
        internal static string GetText(string _Label, ulong _Value, ulong _Max, string _RemainingTime)
        {
            return _Value < _Max ? $"{_Label}: {_Value} / {_Max} ({_RemainingTime} left)" : $"{_Label}: {_Value} / {_Max}";
        }
        #endregion
    }
}
