using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using NUnit.Framework;
using Unity.Collections.LowLevel.Unsafe;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for <see cref="GenericExtensions"/>, <see cref="ObjectExtensions"/>, <see cref="TypeExtensions"/>, <see cref="ExpressionExtensions"/> and <see cref="EnumInfo{E}"/>.
    /// </summary>
    internal sealed class ReflectionExtensionsTests
    {
        #region Types
        /// <summary>
        /// Struct with private fields and a read-only auto-property.
        /// </summary>
        private struct Point
        {
            private int x;
            private int y;
            public int Z { get; }

            public Point(int _X, int _Y) { x = _X; y = _Y; Z = 0; }
            public readonly int Y => y;
        }

        /// <summary>
        /// Class with a private field, a null field, a read-only auto-property and a static read-only auto-property.
        /// </summary>
        private class Holder
        {
            private long value = 5;
            private string text;
            public string Name { get; } = "a";
            public static int Version { get; } = 1;

            public long Value => value;
            public string Text => text;
        }

        /// <summary>
        /// Derived class, to read a private field of the base class.
        /// </summary>
        private sealed class DerivedHolder : Holder { }

        /// <summary>
        /// Base class with a protected and a private static field.
        /// </summary>
        private class BaseStatics
        {
            protected static int inherited = 3;
            private static int hidden = 4;
        }

        /// <summary>
        /// Derived class, to search the static fields of <see cref="BaseStatics"/>.
        /// </summary>
        private sealed class DerivedStatics : BaseStatics { }

        /// <summary>
        /// Flags-free enum with a duplicate name.
        /// </summary>
        private enum Shade { Light = 1, Dark = 2, Black = 2 }
        #endregion

        #region Methods
        /// <summary>
        /// A <c>null</c> field value is returned as <c>null</c>; v4 threw a <see cref="NullReferenceException"/>.
        /// </summary>
        [Test]
        public void GetFieldValue_Null_ReturnsNull()
        {
            var _holder = new Holder();

            Assert.IsNull(_holder.GetFieldValue<string>("text"));
            Assert.AreEqual(5L, _holder.GetFieldValue<long>("value"));
            Assert.AreEqual(5L, new DerivedHolder().GetFieldValue<long>(typeof(Holder), "value"));
            Assert.Throws<InvalidCastException>(() => _holder.GetFieldValue<int>("value"));
            Assert.Throws<InvalidOperationException>(() => _holder.GetFieldValue<int>("missing"));
        }

        /// <summary>
        /// Setting a field or property of a struct changes the caller's variable; v4 changed a boxed copy and returned true.
        /// </summary>
        [Test]
        public void SetValue_Struct_ChangesCallerVariable()
        {
            var _point = new Point(1, 2);

            Assert.IsTrue(_point.SetFieldValue("y", 7));
            Assert.AreEqual(7, _point.Y);
            Assert.IsTrue(_point.SetPropertyValue(_Point => _Point.Z, 9));
            Assert.AreEqual(9, _point.Z);
            Assert.IsFalse(_point.SetFieldValue("missing", 1));
        }

        /// <summary>
        /// Read-only auto-properties are set through their backing field, on an instance and on a type; v4 threw a <c>TargetException</c> for instances.
        /// </summary>
        [Test]
        public void SetPropertyValue_ReadOnlyAutoProperty()
        {
            var _holder = new Holder();

            Assert.IsTrue(_holder.SetPropertyValue(_Holder => _Holder.Name, "b"));
            Assert.AreEqual("b", _holder.Name);
            Assert.IsFalse(_holder.SetFieldValue(_Holder => _Holder.Value, 8L));
            Assert.IsTrue(_holder.SetFieldValue("value", 8L));
            Assert.AreEqual(8L, _holder.Value);

            Assert.IsTrue(typeof(Holder).SetPropertyValue(nameof(Holder.Version), 2));
            Assert.AreEqual(2, typeof(Holder).GetPropertyValue<int>(nameof(Holder.Version)));
            typeof(Holder).SetPropertyValue(nameof(Holder.Version), 1);
        }

        /// <summary>
        /// <see cref="ExpressionExtensions.GetMemberName{T,V}"/> unwraps conversions.
        /// </summary>
        [Test]
        public void GetMemberName_UnwrapsConvert()
        {
            Expression<Func<Holder, object>> _boxed = _Holder => _Holder.Value;

            Assert.AreEqual("Value", _boxed.GetMemberName());
            Assert.Throws<ArgumentException>(() => ((Expression<Func<Holder, long>>)(_Holder => 1L)).GetMemberName());
        }

        /// <summary>
        /// <see cref="TypeExtensions.ImplementsInterface"/> handles open, closed and argument-matched interfaces and rejects base classes.
        /// </summary>
        [Test]
        public void ImplementsInterface_Cases()
        {
            Assert.IsTrue(typeof(List<int>).ImplementsInterface(typeof(IList<>)));
            Assert.IsTrue(typeof(List<int>).ImplementsInterface(typeof(IList<int>)));
            Assert.IsFalse(typeof(List<int>).ImplementsInterface(typeof(IList<string>)));
            Assert.IsTrue(typeof(List<int>).ImplementsInterface(typeof(IList<>), typeof(int)));
            Assert.IsFalse(typeof(List<int>).ImplementsInterface(typeof(IList<>), typeof(string)));
            Assert.IsTrue(typeof(IList<int>).ImplementsInterface(typeof(IList<>)));
            Assert.Throws<ArgumentException>(() => typeof(DerivedHolder).ImplementsInterface(typeof(Holder)));
            Assert.Throws<ArgumentException>(() => typeof(List<int>).ImplementsInterface(typeof(IList<int>), typeof(int)));
        }

        /// <summary>
        /// <see cref="EnumInfo{E}"/> matches <see cref="Enum.GetValues"/>.
        /// </summary>
        [Test]
        public void EnumInfo_MatchesGetValues()
        {
            Assert.AreEqual(Enum.GetValues(typeof(Shade)).Length, EnumInfo<Shade>.Count);
            CollectionAssert.AreEqual((Shade[])Enum.GetValues(typeof(Shade)), EnumInfo<Shade>.Values.ToArray());
        }

        /// <summary>
        /// <see cref="GenericExtensions.GetPointer{T}(ref T, string)"/> points at the field of a struct; it matches the address C# gives.
        /// </summary>
        [Test]
        public unsafe void GetPointer_Struct_PointsAtField()
        {
            var _point = new Point(3, 4);
            var _field = typeof(Point).GetField("y", BindingFlags.NonPublic | BindingFlags.Instance);

            Assert.AreEqual(4, *(int*)_point.GetPointer("y"));
            Assert.AreEqual(3, *(int*)_point.GetPointer("x"));
            *(int*)_point.GetPointer(_field) = 6;
            Assert.AreEqual(6, _point.Y);
            Assert.Throws<ArgumentException>(() => _point.GetPointer("missing"));
        }

        /// <summary>
        /// <see cref="GenericExtensions.GetPointer{T}(T, string, out ulong)"/> pins the object and points at its field, also one declared in a base class.
        /// </summary>
#pragma warning disable CS0618 // Obsolete, but it has to work until it is removed.
        [Test]
        public unsafe void GetPointer_Class_PointsAtField()
        {
            var _holder = new DerivedHolder();
            var _pointer = (long*)_holder.GetPointer(typeof(Holder).GetField("value", BindingFlags.NonPublic | BindingFlags.Instance), out var _handle);

            try
            {
                Assert.AreEqual(5L, *_pointer);
                *_pointer = 11;
                Assert.AreEqual(11L, _holder.Value);
            }
            finally
            {
                UnsafeUtility.ReleaseGCObject(_handle);
            }

            Assert.Throws<ArgumentException>(() => new Holder().GetPointer(typeof(Point).GetField("y", BindingFlags.NonPublic | BindingFlags.Instance), out _));
        }
#pragma warning restore CS0618

        /// <summary>
        /// <see cref="CombinedBindingFlags.All"/> finds protected static fields of a base class but not private ones, as its documentation says.
        /// </summary>
        [Test]
        public void CombinedBindingFlags_All_FlattensOnlyNonPrivateStatics()
        {
            Assert.AreEqual(3, typeof(DerivedStatics).GetFieldValue<int>("inherited"));
            Assert.Throws<InvalidOperationException>(() => typeof(DerivedStatics).GetFieldValue<int>("hidden"));
            Assert.AreEqual(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy, CombinedBindingFlags.All.AsBindingFlags());
        }

        /// <summary>
        /// <see cref="ObjectExtensions.UnsafeAs{T}"/> returns the same reference.
        /// </summary>
        [Test]
        public void UnsafeAs_SameReference()
        {
            object _holder = new Holder();
            Assert.AreSame(_holder, _holder.UnsafeAs<Holder>());
        }
        #endregion
    }
}
