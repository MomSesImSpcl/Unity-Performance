using System;
using System.Linq;
using MomSesImSpcl.Utilities.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;
using ProgressBar = MomSesImSpcl.Utilities.Editor.ProgressBar;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// Tests for the property drawers.
    /// </summary>
    internal sealed class DrawerTests
    {
        #region Methods
        /// <summary>
        /// <see cref="ElementNameDrawer"/> uses the last index of a nested path (v4 used the first) and the default label outside a collection or past the names.
        /// </summary>
        [Test]
        public void ElementNameDrawer_Labels()
        {
            Assert.AreEqual(3, ElementNameDrawer.GetElementIndex("a.Array.data[2].b.Array.data[3]"));
            Assert.AreEqual(12, ElementNameDrawer.GetElementIndex("a.Array.data[12]"));
            Assert.AreEqual(-1, ElementNameDrawer.GetElementIndex("a.Array.data[2].b"));

            Assert.AreEqual("Wave 2", ElementNameDrawer.GetLabel(new ElementNameAttribute("Wave"), 2));
            Assert.AreEqual("Wave", ElementNameDrawer.GetLabel(new ElementNameAttribute("Wave", false), 2));
            Assert.IsNull(ElementNameDrawer.GetLabel(new ElementNameAttribute("Wave"), -1));

            var _names = new ElementNamesAttribute("Head", "Body");
            Assert.AreEqual("Body", ElementNameDrawer.GetLabel(_names, 1));
            Assert.IsNull(ElementNameDrawer.GetLabel(_names, 2));
            Assert.AreEqual("Head 0", ElementNameDrawer.GetLabel(new ElementNamesAttribute(true, "Head"), 0));
        }

        /// <summary>
        /// <see cref="AsEnumDrawer"/> reads and writes every integer width, keeps the bits of negative and full-range values, and reports unusable fields.
        /// </summary>
        [Test]
        public void AsEnumDrawer_RoundTrips()
        {
            var _holder = ScriptableObject.CreateInstance<EnumHolder>();

            try
            {
                using var _serializedObject = new SerializedObject(_holder);
                var _byte = _serializedObject.FindProperty(nameof(EnumHolder.byteField));
                var _long = _serializedObject.FindProperty(nameof(EnumHolder.longField));
                var _ulong = _serializedObject.FindProperty(nameof(EnumHolder.ulongField));

                AsEnumDrawer.SetValue(_byte, ByteFlags.A | ByteFlags.C);
                AsEnumDrawer.SetValue(_long, SignedEnum.Negative);
                AsEnumDrawer.SetValue(_ulong, UnsignedEnum.Max);
                _serializedObject.ApplyModifiedPropertiesWithoutUndo();

                Assert.AreEqual(5, _holder.byteField);
                Assert.AreEqual(-3, _holder.longField);
                Assert.AreEqual(ulong.MaxValue, _holder.ulongField);
                Assert.AreEqual(ByteFlags.A | ByteFlags.C, AsEnumDrawer.GetValue(_byte, typeof(ByteFlags)));
                Assert.AreEqual(SignedEnum.Negative, AsEnumDrawer.GetValue(_long, typeof(SignedEnum)));
                Assert.AreEqual(UnsignedEnum.Max, AsEnumDrawer.GetValue(_ulong, typeof(UnsignedEnum)));

                Assert.IsNull(AsEnumDrawer.GetError(_byte, typeof(ByteFlags)));
                Assert.IsNull(AsEnumDrawer.GetError(_long, typeof(SignedEnum)), "A long enum without [Flags] is a popup.");
                Assert.IsNotNull(AsEnumDrawer.GetError(_long, typeof(LongFlags)), "Unity's flags field throws for 64-bit enums.");
                Assert.IsNotNull(AsEnumDrawer.GetError(_byte, typeof(int)));
                Assert.IsNotNull(AsEnumDrawer.GetError(_serializedObject.FindProperty(nameof(EnumHolder.floatField)), typeof(ByteFlags)));
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// <see cref="AsEnumDrawer"/> draws a struct that converts to and from an integer through its operators, and rejects a struct without them.
        /// </summary>
        [Test]
        public void AsEnumDrawer_ConvertsStructs()
        {
            var _holder = ScriptableObject.CreateInstance<EnumHolder>();

            try
            {
                using var _serializedObject = new SerializedObject(_holder);
                var _encoded = _serializedObject.FindProperty(nameof(EnumHolder.encodedField));

                Assert.IsNull(AsEnumDrawer.GetError(_encoded, typeof(SignedEnum)));
                Assert.IsNotNull(AsEnumDrawer.GetError(_serializedObject.FindProperty(nameof(EnumHolder.plainField)), typeof(SignedEnum)));

                AsEnumDrawer.SetValue(_encoded, SignedEnum.Negative);
                _serializedObject.ApplyModifiedPropertiesWithoutUndo();

                Assert.AreEqual(-3, (int)_holder.encodedField);
                Assert.AreNotEqual(-3, _holder.encodedField.hidden, "The struct stores the value encoded, so the drawer must go through the operators.");
                _serializedObject.Update();
                Assert.AreEqual(SignedEnum.Negative, AsEnumDrawer.GetValue(_encoded, typeof(SignedEnum)));
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// <see cref="ProgressBar"/> clamps to its maximum and shows the remaining time until the last step (v4 never showed it).
        /// </summary>
        [Test]
        public void ProgressBar_ShowsRemainingTime()
        {
            var _bar = new ProgressBar();
            _bar.Start(4);
            Assert.IsTrue(_bar.InProgress);
            Assert.AreEqual("Import: 0 / 4 (--:-- left)", ProgressBarDrawer.GetText("Import", _bar.Value, _bar.Max, ProgressBar.FormatRemaining(null)));

            _bar.Add(9);
            Assert.AreEqual(4UL, _bar.Value);
            Assert.IsFalse(_bar.InProgress);
            Assert.AreEqual("Import: 4 / 4", ProgressBarDrawer.GetText("Import", _bar.Value, _bar.Max, "00:00"));

            Assert.AreEqual("01:05", ProgressBar.FormatRemaining(TimeSpan.FromSeconds(65)));
            Assert.AreEqual("2:00:05", ProgressBar.FormatRemaining(TimeSpan.FromSeconds(7205)));
        }

        /// <summary>
        /// <see cref="EditorTooltipAttribute"/> and <see cref="EditorHeaderAttribute"/> show the same as Unity's own in a UI Toolkit Inspector, which skips a header of a derived class without its own drawer.
        /// </summary>
        [Test]
        public void EditorOnlyAttributes_LookLikeUnitys()
        {
            var _holder = ScriptableObject.CreateInstance<HeaderHolder>();
            var _window = ScriptableObject.CreateInstance<EditorWindow>(); // A property field stays empty until it is in a window.

            try
            {
                _window.Show();
                using var _serializedObject = new SerializedObject(_holder);

                foreach (var (_unity, _own) in new[] { (nameof(HeaderHolder.unityLine), nameof(HeaderHolder.ownLine)), (nameof(HeaderHolder.unityLines), nameof(HeaderHolder.ownLines)), (nameof(HeaderHolder.unityArray), nameof(HeaderHolder.ownArray)) })
                {
                    var _expected = _serializedObject.FindProperty(_unity);
                    var _actual = _serializedObject.FindProperty(_own);

                    Assert.AreEqual("The tooltip", _actual.tooltip, _own);
                    Assert.AreEqual(_expected.tooltip, _actual.tooltip, _own);
                    Assert.AreEqual(GetHeader(_window, _expected), GetHeader(_window, _actual), _own);
                    Assert.IsNotNull(GetHeader(_window, _actual), _own);
                }
            }
            finally
            {
                _window.Close();
                Object.DestroyImmediate(_holder);
            }

            return;

            static string GetHeader(EditorWindow _Window, SerializedProperty _Property)
            {
                var _field = new PropertyField();
                _Window.rootVisualElement.Add(_field);
                _field.BindProperty(_Property);
                return _field.Query<Label>(className: "unity-header-drawer__label").ToList().Select(_Label => _Label.text).SingleOrDefault();
            }
        }
        #endregion

        #region Types
        /// <summary>
        /// The same headers and tooltips from Unity and from this package.
        /// </summary>
        private sealed class HeaderHolder : ScriptableObject
        {
            /// <summary>
            /// Unity's attributes on one line.
            /// </summary>
            [Header("One line"), Tooltip("The tooltip")] public int unityLine;
            /// <summary>
            /// The package's attributes on one line, next to another attribute with a drawer.
            /// </summary>
            [EditorHeader("One line"), EditorTooltip("The tooltip"), UnityEngine.Range(0, 10)] public int ownLine;
            /// <summary>
            /// Unity's header with a line break.
            /// </summary>
            [Header("Two\nlines"), Tooltip("The tooltip")] public int unityLines;
            /// <summary>
            /// The package's header with a line break.
            /// </summary>
            [EditorHeader("Two\nlines"), EditorTooltip("The tooltip")] public int ownLines;
            /// <summary>
            /// Unity's header above an array.
            /// </summary>
            [Header("Array"), Tooltip("The tooltip")] public int[] unityArray = { 1, 2 };
            /// <summary>
            /// The package's header above an array.
            /// </summary>
            [EditorHeader("Array"), EditorTooltip("The tooltip")] public int[] ownArray = { 1, 2 };
        }

        /// <summary>
        /// A flags enum.
        /// </summary>
        [Flags]
        private enum ByteFlags : byte { A = 1, B = 2, C = 4 }

        /// <summary>
        /// A flags enum backed by <see cref="long"/>.
        /// </summary>
        [Flags]
        private enum LongFlags : long { A = 1, High = 1L << 40 }

        /// <summary>
        /// An enum with a negative value.
        /// </summary>
        private enum SignedEnum : long { Negative = -3, Zero = 0 }

        /// <summary>
        /// An enum with the full <see cref="ulong"/> range.
        /// </summary>
        private enum UnsignedEnum : ulong { Zero = 0, Max = ulong.MaxValue }

        /// <summary>
        /// Holds fields of several integer widths.
        /// </summary>
        private sealed class EnumHolder : ScriptableObject
        {
            /// <summary>
            /// A <see cref="byte"/> field.
            /// </summary>
            public byte byteField;
            /// <summary>
            /// A <see cref="long"/> field.
            /// </summary>
            public long longField;
            /// <summary>
            /// A <see cref="ulong"/> field.
            /// </summary>
            public ulong ulongField;
            /// <summary>
            /// A field that can't be drawn as an enum.
            /// </summary>
            public float floatField;
            /// <summary>
            /// A struct that stores its value encoded and converts to and from <see cref="int"/>.
            /// </summary>
            public EncodedInt encodedField;
            /// <summary>
            /// A struct without integer operators.
            /// </summary>
            public PlainStruct plainField;
        }

        /// <summary>
        /// A struct whose serialized fields differ from its value, with implicit operators to and from <see cref="int"/>.
        /// </summary>
        [Serializable]
        internal struct EncodedInt
        {
            /// <summary>
            /// The encoded value.
            /// </summary>
            public int hidden;
            /// <summary>
            /// The key the value is encoded with.
            /// </summary>
            public int key;

            /// <summary>
            /// Decodes the value.
            /// </summary>
            public static implicit operator int(EncodedInt _Value) => _Value.hidden ^ _Value.key;
            /// <summary>
            /// Encodes the value.
            /// </summary>
            public static implicit operator EncodedInt(int _Value) => new() { key = 0x5A5A, hidden = _Value ^ 0x5A5A };
        }

        /// <summary>
        /// A struct without integer operators.
        /// </summary>
        [Serializable]
        internal struct PlainStruct
        {
            /// <summary>
            /// A value.
            /// </summary>
            public int value;
        }
        #endregion
    }
}
