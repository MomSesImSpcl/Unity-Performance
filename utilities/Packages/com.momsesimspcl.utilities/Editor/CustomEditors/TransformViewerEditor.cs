using UnityEditor;
using UnityEngine;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws the live, read-only values of a <see cref="TransformViewer"/>'s <see cref="Transform"/>.
    /// </summary>
    [CustomEditor(typeof(TransformViewer)), CanEditMultipleObjects]
    internal sealed class TransformViewerEditor : UnityEditor.Editor
    {
        #region Methods
        /// <summary>
        /// Repaints every editor frame while the Inspector shows it, so the values follow the <see cref="Transform"/>.
        /// </summary>
        /// <returns>Always true.</returns>
        public override bool RequiresConstantRepaint() => true;

        /// <summary>
        /// Draws the values of the first selected <see cref="Transform"/>.
        /// </summary>
        public override void OnInspectorGUI()
        {
            var _transform = ((Component)base.target).transform;

            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.LabelField("World", EditorStyles.boldLabel);
                EditorGUILayout.Vector3Field("Position", _transform.position);
                EditorGUILayout.Vector3Field("Euler Angles", _transform.eulerAngles);
                EditorGUILayout.Vector3Field("Signed Euler Angles", _transform.SignedEulerAngles());
                EditorGUILayout.Vector4Field("Rotation", _transform.rotation.ToVector4());

                EditorGUILayout.LabelField("Local", EditorStyles.boldLabel);
                EditorGUILayout.Vector3Field("Position", _transform.localPosition);
                EditorGUILayout.Vector3Field("Euler Angles", _transform.localEulerAngles);
                EditorGUILayout.Vector3Field("Signed Euler Angles", _transform.SignedLocalEulerAngles());
                EditorGUILayout.Vector4Field("Rotation", _transform.localRotation.ToVector4());

                if (_transform is RectTransform _rectTransform)
                {
                    var _rect = _rectTransform.rect;

                    EditorGUILayout.LabelField("Rect Transform", EditorStyles.boldLabel);
                    EditorGUILayout.Vector3Field("World Min Corner", _rectTransform.WorldCorner(TextAnchor.LowerLeft));
                    EditorGUILayout.Vector3Field("World Max Corner", _rectTransform.WorldCorner(TextAnchor.UpperRight));
                    EditorGUILayout.Vector3Field("Parent Min Corner", ToParent(_rectTransform, _rect.min));
                    EditorGUILayout.Vector3Field("Parent Max Corner", ToParent(_rectTransform, _rect.max));
                }
            }
        }

        /// <summary>
        /// Converts a point of the rect into the space of the parent.
        /// </summary>
        /// <param name="_RectTransform">The <see cref="RectTransform"/>.</param>
        /// <param name="_Point">The point, relative to the pivot.</param>
        /// <returns>The point in the space of the parent.</returns>
        private static Vector3 ToParent(RectTransform _RectTransform, Vector2 _Point)
        {
            return _RectTransform.localPosition + _RectTransform.localRotation * Vector3.Scale(_Point, _RectTransform.localScale);
        }
        #endregion
    }
}
