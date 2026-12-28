using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities.Editor
{
    /// <summary>
    /// Draws an <see cref="InterfaceReference{T}"/> as one object field that accepts only <see cref="Object"/>s implementing <c>T</c>.
    /// </summary>
    [CustomPropertyDrawer(typeof(InterfaceReference<>))]
    public sealed class InterfaceReferenceDrawer : PropertyDrawer
    {
        #region Constants
        /// <summary>
        /// The name of the serialized field in <see cref="InterfaceReference{T}"/>.
        /// </summary>
        private const string TARGET = "target";
        #endregion

        #region Methods
        /// <summary>
        /// Draws the object field and keeps only assignments that implement the interface.
        /// </summary>
        /// <param name="_Position">The rectangle to draw in.</param>
        /// <param name="_Property">The <see cref="InterfaceReference{T}"/> property.</param>
        /// <param name="_Label">The label.</param>
        public override void OnGUI(Rect _Position, SerializedProperty _Property, GUIContent _Label)
        {
            var _target = _Property.FindPropertyRelative(TARGET);
            var _interfaceType = GetInterfaceType(this.fieldInfo.FieldType);

            if (_interfaceType is null)
            {
                EditorGUI.PropertyField(_Position, _target, _Label);
                return;
            }

            _Label = EditorGUI.BeginProperty(_Position, _Label, _Property);
            _Label.text = $"{_Label.text} ({_interfaceType.Name})";

            EditorGUI.BeginChangeCheck();
            var _assigned = EditorGUI.ObjectField(_Position, _Label, _target.objectReferenceValue, typeof(Object), true);

            if (EditorGUI.EndChangeCheck())
            {
                var _resolved = Resolve(_assigned, _interfaceType);

                if (_assigned != null && _resolved == null)
                {
                    Debug.LogWarning($"{_assigned.name} doesn't implement {_interfaceType.Name}.", _assigned);
                }
                else
                {
                    _target.objectReferenceValue = _resolved;
                }
            }

            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Finds the <see cref="Object"/> to store for an assignment: <c>_Candidate</c> itself if it implements <c>_InterfaceType</c>, otherwise the first component of its <see cref="GameObject"/> that does.
        /// </summary>
        /// <param name="_Candidate">The assigned <see cref="Object"/>; may be <c>null</c>.</param>
        /// <param name="_InterfaceType">The type the <see cref="Object"/> must implement.</param>
        /// <returns>The <see cref="Object"/> to store, or <c>null</c> if nothing fits.</returns>
        public static Object Resolve(Object _Candidate, Type _InterfaceType)
        {
            if (_Candidate == null)
            {
                return null;
            }

            if (_InterfaceType.IsInstanceOfType(_Candidate))
            {
                return _Candidate;
            }

            var _gameObject = _Candidate switch
            {
                GameObject _go => _go,
                Component _component => _component.gameObject,
                _ => null
            };

            return _gameObject != null ? _gameObject.GetComponent(_InterfaceType) : null;
        }

        /// <summary>
        /// Gets <c>T</c> of the <see cref="InterfaceReference{T}"/> a field holds, also through an array or <see cref="List{T}"/>.
        /// </summary>
        /// <param name="_FieldType">The type of the serialized field.</param>
        /// <returns><c>T</c>, or <c>null</c> if the field doesn't hold an <see cref="InterfaceReference{T}"/>.</returns>
        private static Type GetInterfaceType(Type _FieldType)
        {
            if (_FieldType.IsArray)
            {
                _FieldType = _FieldType.GetElementType();
            }
            else if (_FieldType.IsGenericType && _FieldType.GetGenericTypeDefinition() == typeof(List<>))
            {
                _FieldType = _FieldType.GetGenericArguments()[0];
            }

            return _FieldType is { IsGenericType: true } && _FieldType.GetGenericTypeDefinition() == typeof(InterfaceReference<>)
                ? _FieldType.GetGenericArguments()[0]
                : null;
        }
        #endregion
    }
}
