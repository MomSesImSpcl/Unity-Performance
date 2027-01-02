using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MomSesImSpcl.Utilities.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace MomSesImSpcl.Utilities.Tests
{
    /// <summary>
    /// EditMode tests for the data types in <c>Runtime/Data</c> (group D).
    /// </summary>
    internal sealed class DataTests
    {
        #region Methods
        /// <summary>
        /// <see cref="ArrayBackedList{T}"/> checks indices against <see cref="ArrayBackedList{T}.Count"/>; v4 checked only the capacity and lost or exposed items.
        /// </summary>
        [Test]
        public void ArrayBackedList_ChecksCount()
        {
            var _list = new ArrayBackedList<int>(8) { 1, 2, 3 };

            Assert.Throws<ArgumentOutOfRangeException>(() => _ = _list[3]);
            Assert.Throws<ArgumentOutOfRangeException>(() => _list[3] = 0);
            Assert.Throws<ArgumentOutOfRangeException>(() => _list.RemoveAt(5));
            Assert.Throws<ArgumentOutOfRangeException>(() => _list.Insert(4, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ArrayBackedList<int>(-1));
            Assert.AreEqual(3, _list.Count);

            _list.Insert(3, 4);
            _list.Insert(0, 0);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, _list.AsSpan().ToArray());

            _list.RemoveAt(1);
            _list.RemoveAtUnordered(0);
            CollectionAssert.AreEqual(new[] { 4, 2, 3 }, _list.AsSpan().ToArray());
            Assert.IsTrue(_list.Remove(2));
            Assert.AreEqual(1, _list.IndexOf(3));
        }

        /// <summary>
        /// <see cref="ArrayBackedList{T}.Clear"/> keeps the buffer; the enumerator detects changes.
        /// </summary>
        [Test]
        public void ArrayBackedList_ClearKeepsBufferAndEnumeratorChecksVersion()
        {
            var _list = new ArrayBackedList<int>(new List<int> { 1, 2, 3, 4, 5 });
            var _capacity = _list.Capacity;

            _list.Clear();
            Assert.AreEqual(0, _list.Count);
            Assert.AreEqual(_capacity, _list.Capacity);
            _list.TrimExcess();
            Assert.AreEqual(0, _list.Capacity);

            _list.AddRange(Yield());
            var _sum = 0;

            foreach (var _item in _list)
            {
                _sum += _item;
            }

            Assert.AreEqual(6, _sum);
            Assert.Throws<InvalidOperationException>(() =>
            {
                foreach (var _ in _list)
                {
                    _list.Add(0);
                }
            });

            static IEnumerable<int> Yield()
            {
                yield return 1;
                yield return 2;
                yield return 3;
            }
        }

        /// <summary>
        /// <see cref="ArrayBackedList{T}"/> keeps its count through Unity serialization; v4 lost it.
        /// </summary>
        [Test]
        public void ArrayBackedList_SerializesCount()
        {
            var _holder = ScriptableObject.CreateInstance<ListHolder>();

            try
            {
                _holder.list = new ArrayBackedList<int>(8) { 7, 8 };
                var _json = JsonUtility.ToJson(_holder);
                var _copy = ScriptableObject.CreateInstance<ListHolder>();
                JsonUtility.FromJsonOverwrite(_json, _copy);

                Assert.AreEqual(2, _copy.list.Count);
                Assert.AreEqual(8, _copy.list.Capacity);
                Assert.AreEqual(8, _copy.list.MinSize);
                Assert.AreEqual(8, _copy.list[1]);
                Object.DestroyImmediate(_copy);
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// A row added in the Inspector is an item of the <see cref="ArrayBackedList{T}"/>; up to 5.1.1 the game ignored it. Spare slots never show up as rows.
        /// </summary>
        [Test]
        public void ArrayBackedList_TakesRowsFromInspector()
        {
            var _holder = ScriptableObject.CreateInstance<ListHolder>();

            try
            {
                _holder.list = new ArrayBackedList<int>(8) { 7 };

                using (var _object = new SerializedObject(_holder))
                {
                    var _rows = _object.FindProperty("list.elements");
                    Assert.AreEqual(1, _rows.arraySize, "Only the items are rows.");
                    _rows.arraySize = 2;
                    _rows.GetArrayElementAtIndex(1).intValue = 9;
                    _object.ApplyModifiedPropertiesWithoutUndo();
                }

                CollectionAssert.AreEqual(new[] { 7, 9 }, _holder.list);
                Assert.AreEqual(8, _holder.list.Capacity, "The minimum capacity stays.");
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// Data saved by 5.1.1 or older holds spare slots after the items; they stay spare slots.
        /// </summary>
        [Test]
        public void ArrayBackedList_ReadsOldData()
        {
            var _holder = ScriptableObject.CreateInstance<ListHolder>();

            try
            {
                JsonUtility.FromJsonOverwrite("{\"list\":{\"elements\":[7,8,0,0],\"count\":2,\"minSize\":4}}", _holder);
                CollectionAssert.AreEqual(new[] { 7, 8 }, _holder.list);
                _holder.list.Add(9);
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(_holder), _holder);
                CollectionAssert.AreEqual(new[] { 7, 8, 9 }, _holder.list);
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// <see cref="PooledArray{T}"/> bounds access to its length; <c>default</c> disposes safely.
        /// </summary>
        [Test]
        public void PooledArray_Bounded()
        {
            using (var _array = PooledArray<int>.Rent(3))
            {
                Assert.AreEqual(3, _array.AsSpan().Length);
                _array[2] = 5;
                Assert.AreEqual(5, _array.Array[2]);
                Assert.Throws<IndexOutOfRangeException>(() => _ = _array[3]);
            }

            using (var _empty = PooledArray<int>.Rent(0))
            {
                Assert.IsTrue(_empty.IsEmpty);
            }

            Assert.DoesNotThrow(() => default(PooledArray<int>).Dispose());
            Assert.Throws<ArgumentOutOfRangeException>(() => PooledArray<int>.Rent(-1));
        }

        /// <summary>
        /// <see cref="ObservableDictionary{TKey,TValue}"/>: <see cref="ObservableDictionary{TKey,TValue}.Clear"/> works (v4 always threw), removing a pair checks the value (v4 ignored it), updates fire only on change.
        /// </summary>
        [Test]
        public void ObservableDictionary_Events()
        {
            var _dictionary = new ObservableDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var _log = new List<string>();
            _dictionary.ItemAdded += (_Key, _Value) => _log.Add($"+{_Key}={_Value}");
            _dictionary.ItemUpdated += (_Key, _Value) => _log.Add($"~{_Key}={_Value}");
            _dictionary.ItemRemoved += (_Key, _Value) => _log.Add($"-{_Key}={_Value}");
            _dictionary.Cleared += () => _log.Add("clear");

            _dictionary["a"] = 1;
            _dictionary["A"] = 1;
            _dictionary["A"] = 2;
            _dictionary.Add("b", 3);
            Assert.IsFalse(_dictionary.Remove(new KeyValuePair<string, int>("b", 4)));
            Assert.IsTrue(_dictionary.Remove(new KeyValuePair<string, int>("b", 3)));
            Assert.IsTrue(_dictionary.Remove("a"));
            _dictionary.Add("c", 5);
            _dictionary.Clear();
            _dictionary.Clear();

            CollectionAssert.AreEqual(new[] { "+a=1", "~A=2", "+b=3", "-b=3", "-a=2", "+c=5", "clear" }, _log);
            Assert.AreEqual(0, _dictionary.Count);
        }

        /// <summary>
        /// <see cref="InterfaceReference{T}"/> is false for a destroyed target (v4 returned true and handed out the destroyed object); the drawer resolves components on a <see cref="GameObject"/>.
        /// </summary>
        [Test]
        public void InterfaceReference_DestroyedIsFalse()
        {
            var _holder = ScriptableObject.CreateInstance<ListHolder>();
            var _reference = new InterfaceReference<ISerializationCallbackReceiver>(_holder);

            Assert.IsTrue(_reference);
            Assert.AreSame(_holder, _reference.Interface);


            Object.DestroyImmediate(_holder);
            Assert.IsFalse(_reference);
            Assert.IsNull(_reference.Interface);
            Assert.IsFalse((InterfaceReference<ISerializationCallbackReceiver>)null);

            var _gameObject = new GameObject("Test", typeof(RectTransform));

            try
            {
                Assert.AreSame(_gameObject.transform, InterfaceReferenceDrawer.Resolve(_gameObject, typeof(System.Collections.IEnumerable)));
                Assert.IsNull(InterfaceReferenceDrawer.Resolve(_gameObject, typeof(IDisposable)));
                Assert.AreSame(_gameObject, InterfaceReferenceDrawer.Resolve(_gameObject, typeof(Object)));
            }
            finally
            {
                Object.DestroyImmediate(_gameObject);
            }
        }

        /// <summary>
        /// An asset saved with the v4 field name <c>interfaceReference</c> still loads its target.
        /// </summary>
        [Test]
        public void InterfaceReference_LoadsV4FieldName()
        {
            const string PATH = "Assets/InterfaceReferenceTest.asset";
            var _holder = ScriptableObject.CreateInstance<InterfaceReferenceHolder>();
            _holder.reference = new InterfaceReference<ScriptableObject>(_holder);

            try
            {
                AssetDatabase.CreateAsset(_holder, PATH);
                AssetDatabase.SaveAssets();

                var _fullPath = Path.GetFullPath(PATH);
                var _yaml = File.ReadAllText(_fullPath);
                StringAssert.Contains("\n    target: ", _yaml);
                File.WriteAllText(_fullPath, _yaml.Replace("\n    target: ", "\n    interfaceReference: "));

                _holder.reference = null;
                AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);

                var _loaded = AssetDatabase.LoadAssetAtPath<InterfaceReferenceHolder>(PATH);
                Assert.AreSame(_loaded, _loaded.reference.Interface);
            }
            finally
            {
                AssetDatabase.DeleteAsset(PATH);
            }
        }

        /// <summary>
        /// Unity 6.6 serializes a native <see cref="Dictionary{TKey,TValue}"/> as a list of <c>key</c>/<c>value</c> rows, in assets and in <see cref="JsonUtility"/>. <br/>
        /// <i>Replaces v4's <c>SerializedDictionary</c>.</i>
        /// </summary>
        [Test]
        public void NativeDictionary_Serializes()
        {
            const string PATH = "Assets/NativeDictionaryTest.asset";
            var _holder = ScriptableObject.CreateInstance<NativeDictionaryHolder>();
            _holder.prices["sword"] = 5;
            _holder.prices["shield"] = 3;

            try
            {
                AssetDatabase.CreateAsset(_holder, PATH);
                AssetDatabase.SaveAssets();
                StringAssert.Contains("  prices:\n  - key: sword\n    value: 5\n  - key: shield\n    value: 3\n", File.ReadAllText(Path.GetFullPath(PATH)));

                var _copy = ScriptableObject.CreateInstance<NativeDictionaryHolder>();
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(_holder), _copy);
                Assert.AreEqual(3, _copy.prices["shield"]);
                Object.DestroyImmediate(_copy);
            }
            finally
            {
                AssetDatabase.DeleteAsset(PATH);
            }
        }

        /// <summary>
        /// v4's <c>SerializedDictionary</c> data (<c>field: list: [key, value]</c>) doesn't load into a native <see cref="Dictionary{TKey,TValue}"/> of the same name, but a legacy field with <see cref="UnityEngine.Serialization.FormerlySerializedAs"/> reads it, so it can be copied over. <br/>
        /// <i>The process <c>MIGRATION.md</c> documents.</i>
        /// </summary>
        [Test]
        public void NativeDictionary_MigratesV4Data()
        {
            const string PATH = "Assets/NativeDictionaryMigrationTest.asset";
            var _holder = ScriptableObject.CreateInstance<NativeDictionaryHolder>();

            try
            {
                AssetDatabase.CreateAsset(_holder, PATH);
                AssetDatabase.SaveAssets();
                var _fullPath = Path.GetFullPath(PATH);
                var _yaml = File.ReadAllText(_fullPath);
                File.WriteAllText(_fullPath, _yaml.Substring(0, _yaml.IndexOf("  prices:", StringComparison.Ordinal)) + "  prices:\n    list:\n    - key: sword\n      value: 7\n    - key: shield\n      value: 2\n");
                AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);
                _holder = AssetDatabase.LoadAssetAtPath<NativeDictionaryHolder>(PATH);

                Assert.AreEqual(0, _holder.prices.Count, "The native dictionary doesn't read v4's layout.");
                Assert.AreEqual(2, _holder.oldPrices.list.Count, "The legacy field reads it.");

                foreach (var _pair in _holder.oldPrices.list)
                {
                    _holder.prices.TryAdd(_pair.key, _pair.value);
                }

                _holder.oldPrices.list.Clear();
                EditorUtility.SetDirty(_holder);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);
                _holder = AssetDatabase.LoadAssetAtPath<NativeDictionaryHolder>(PATH);

                Assert.AreEqual(7, _holder.prices["sword"]);
                Assert.AreEqual(2, _holder.prices["shield"]);
                StringAssert.Contains("  prices:\n  - key: sword\n    value: 7\n", File.ReadAllText(_fullPath));
            }
            finally
            {
                AssetDatabase.DeleteAsset(PATH);
            }
        }

        /// <summary>
        /// <see cref="SerializedTuple{T1,T2}"/> keeps v4's <c>item1</c>/<c>item2</c> data, handles <c>null</c> items, and <see cref="TupleLabelsDrawer"/> finds its items.
        /// </summary>
        [Test]
        public void SerializedTuple_Works()
        {
            var _holder = ScriptableObject.CreateInstance<TupleHolder>();

            try
            {
                JsonUtility.FromJsonOverwrite("{\"size\":{\"item1\":21,\"item2\":9}}", _holder);
                Assert.AreEqual(((byte)21, (byte)9), ((byte, byte))_holder.size);

                SerializedTuple<string, int> _tuple = (null!, 1);
                Assert.AreEqual("(, 1)", _tuple.ToString());
                Assert.AreEqual(new SerializedTuple<string, int>(null!, 1).GetHashCode(), _tuple.GetHashCode());
                Assert.IsTrue(_tuple == new SerializedTuple<string, int>(null!, 1));
                Assert.IsTrue(_tuple != ("a", 1));

                using (var _serializedObject = new SerializedObject(_holder))
                {
                    var (_item1, _item2) = TupleLabelsDrawer.GetItems(_serializedObject.FindProperty("size"));
                    Assert.AreEqual(21, _item1!.intValue);
                    Assert.AreEqual(9, _item2!.intValue);
                    Assert.IsNull(TupleLabelsDrawer.GetItems(_serializedObject.FindProperty("m_Name")).Item1);
                }
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// <see cref="Optional{T}"/>: unset by default, two unset ones are equal, and an <c>Optional&lt;Vector4&gt;</c> loads v4's <c>Float4Parameter</c> asset data.
        /// </summary>
        [Test]
        public void Optional_Works()
        {
            Optional<int> _none = default;
            Optional<int> _five = 5;

            Assert.IsFalse(_none.HasValue);
            Assert.Throws<InvalidOperationException>(() => _ = _none.Value);
            Assert.AreEqual(7, _none.GetValueOrDefault(7));
            Assert.IsFalse(_none.TryGetValue(out _));
            Assert.IsTrue(_five.TryGetValue(out var _value) && _value == 5);
            Assert.AreEqual("None", _none.ToString());
            Assert.AreEqual("5", _five.ToString());
            Assert.IsTrue(_none == new Optional<int>());
            Assert.IsTrue(_five != _none);
            Assert.IsTrue(new Optional<string>(null!).HasValue);

            const string PATH = "Assets/OptionalTest.asset";

            try
            {
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<OptionalHolder>(), PATH);
                AssetDatabase.SaveAssets();
                var _fullPath = Path.GetFullPath(PATH);
                var _yaml = File.ReadAllText(_fullPath);
                File.WriteAllText(_fullPath, _yaml.Substring(0, _yaml.IndexOf("  offset:", StringComparison.Ordinal)) + "  offset:\n    vector4: {x: 1, y: 2, z: 3, w: 4}\n    hasValue: 1\n");
                AssetDatabase.ImportAsset(PATH, ImportAssetOptions.ForceUpdate);

                Assert.AreEqual(new Vector4(1, 2, 3, 4), AssetDatabase.LoadAssetAtPath<OptionalHolder>(PATH).offset.Value);
            }
            finally
            {
                AssetDatabase.DeleteAsset(PATH);
            }
        }

        /// <summary>
        /// <see cref="SelectableList{T}"/>: <see cref="SelectableList{T}.Populate"/> keeps the selection, the entries serialize, and <see cref="SelectableListDrawer"/>'s buttons select all or none.
        /// </summary>
        [Test]
        public void SelectableList_Works()
        {
            var _holder = ScriptableObject.CreateInstance<SelectableHolder>();

            try
            {
                var _list = _holder.scenes;
                _list.Add("a", false);
                _list.Add("b");
                _list.Populate(new[] { "c", "b", "a" });
                var _selected = new List<string>();
                _list.GetSelected(_selected);
                CollectionAssert.AreEqual(new[] { "b" }, _selected);
                Assert.AreEqual("[ ] c", _list[0].ToString());

                _list.Select(new[] { "a", "c" });
                _selected.Clear();
                _list.GetSelected(_selected);
                CollectionAssert.AreEqual(new[] { "c", "a" }, _selected);

                var _copy = ScriptableObject.CreateInstance<SelectableHolder>();
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(_holder), _copy);
                Assert.IsTrue(_copy.scenes.ReadOnly);
                Assert.AreEqual(3, _copy.scenes.Count);
                Assert.IsTrue(_copy.scenes[2].Selected);
                Object.DestroyImmediate(_copy);

                using (var _serializedObject = new SerializedObject(_holder))
                {
                    SelectableListDrawer.SetAllSelected(_serializedObject.FindProperty("scenes." + SelectableList<object>.ENTRIES), true);
                    _serializedObject.ApplyModifiedPropertiesWithoutUndo();
                }

                Assert.IsTrue(_list[0].Selected && _list[1].Selected && _list[2].Selected);
                _list.SetAllSelected(false);
                Assert.IsFalse(_list[0].Selected || _list[1].Selected || _list[2].Selected);
            }
            finally
            {
                Object.DestroyImmediate(_holder);
            }
        }

        /// <summary>
        /// <see cref="ShuffleBag{T}"/> rejects <see cref="float.NaN"/>, keeps small chances, and draws exactly the chance per full cycle; v4 rounded 0.004 to 0 and 0.125 to 12%.
        /// </summary>
        [Test]
        public void ShuffleBag_KeepsChance()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => ShuffleBag.BinaryDraw(float.NaN));
            Assert.Throws<ArgumentOutOfRangeException>(() => ShuffleBag.BinaryDraw(1.5f));
            Assert.Throws<ArgumentOutOfRangeException>(() => ShuffleBag.BinaryDraw(0.5f, 1));
            Assert.AreEqual(1, ShuffleBag<bool>.GetSuccessCount(0.0001f, 1000));
            Assert.AreEqual(999, ShuffleBag<bool>.GetSuccessCount(0.9999f, 1000));
            Assert.AreEqual(700, ShuffleBag<bool>.GetSuccessCount(0.7f, 1000));
            Assert.AreEqual(1, ShuffleBag<bool>.GetSuccessCount(0.005f, 100), "Half rounds away from zero.");

            foreach (var (_chance, _draws, _successes) in new[] { (0.004f, 1000, 4), (0.125f, 1000, 125), (0.5f, 10, 5), (0f, 50, 0), (1f, 50, 50) })
            {
                var _bag = ShuffleBag.BinaryDraw(_chance);
                var _count = 0;

                for (var i = 0; i < _draws; i++)
                {
                    _count += _bag.Draw() ? 1 : 0;
                }

                Assert.AreEqual(_successes, _count, $"Chance {_chance}");
            }
        }

        /// <summary>
        /// <see cref="WeightedShuffleBag{T}"/> doesn't serialize its draw state, rebuilds it from the loaded outcomes, skips weights of 0 or less with a warning, and repeats a sequence with the same seed.
        /// </summary>
        [Test]
        public void WeightedShuffleBag_Works()
        {
            var _bag = new WeightedShuffleBag<string>(new[] { ("a", 2), ("b", 4) });
            Assert.AreEqual(3, _bag.Remaining, "Weights reduced by their GCD.");
            Assert.IsTrue(_bag.Remove("a"));
            Assert.IsFalse(_bag.Remove("x"));

            Assert.AreEqual("{\"bag\":{\"outcomes\":[{\"key\":\"b\",\"value\":4}]}}", JsonUtility.ToJson(new BagHolder { bag = _bag }), "Only the outcomes are serialized.");

            var _holder = new BagHolder { bag = _bag };
            JsonUtility.FromJsonOverwrite("{\"bag\":{\"outcomes\":[{\"key\":\"c\",\"value\":3},{\"key\":\"d\",\"value\":0}]}}", _holder);
            Assert.AreEqual(2, _holder.bag.Outcomes, "The weight-0 row is kept.");
            Assert.IsTrue(_holder.bag.IsEmpty, "Loading empties the bag.");
            LogAssert.Expect(LogType.Warning, "WeightedShuffleBag: the outcome in row 1 has weight 0 and is never drawn.");
            Assert.AreEqual("c", _holder.bag.Draw());
            Assert.AreEqual(0, _holder.bag.Remaining);
            Assert.AreEqual("c", _holder.bag.Draw(), "The next draw refills.");
            LogAssert.NoUnexpectedReceived();

            _holder.bag.Clear();
            Assert.Throws<InvalidOperationException>(() => _holder.bag.Draw());

            var _first = new WeightedShuffleBag<int>(Enumerable.Range(1, 8).Select(static _Value => (_Value, 1)));
            var _second = new WeightedShuffleBag<int>(Enumerable.Range(1, 8).Select(static _Value => (_Value, 1)));

            var _randomA = Unity.Mathematics.Random.CreateFromIndex(7);
            var _randomB = Unity.Mathematics.Random.CreateFromIndex(7);

            for (var i = 0; i < 16; i++)
            {
                Assert.AreEqual(_first.Draw(ref _randomA), _second.Draw(ref _randomB), "The first cycle counts too.");
            }

            _first.Draw(ref _randomA);
            _second.Draw(ref _randomB);
            _first.Reset();
            _second.Add(9, 1);
            _second.Remove(9, true);
            CollectionAssert.AreEqual(Enumerable.Range(0, 8).Select(_ => _first.Draw(ref _randomA)).ToArray(), Enumerable.Range(0, 8).Select(_ => _second.Draw(ref _randomB)).ToArray(), "A cycle started by hand is shuffled by the next draw.");
        }
        #endregion

        #region Types
        /// <summary>
        /// Holds a <see cref="WeightedShuffleBag{T}"/> to serialize.
        /// </summary>
        [Serializable]
        private sealed class BagHolder
        {
            /// <summary>
            /// The bag to serialize.
            /// </summary>
            public WeightedShuffleBag<string> bag = null!;
        }

        /// <summary>
        /// Holds a <see cref="SelectableList{T}"/> to serialize.
        /// </summary>
        private sealed class SelectableHolder : ScriptableObject
        {
            /// <summary>
            /// The list to serialize.
            /// </summary>
            public SelectableList<string> scenes = new(true);
        }

        /// <summary>
        /// Holds a <see cref="SerializedTuple{T1,T2}"/> to serialize.
        /// </summary>
        private sealed class TupleHolder : ScriptableObject
        {
            /// <summary>
            /// The tuple to serialize.
            /// </summary>
            [TupleLabels("Width", "Height")] public SerializedTuple<byte, byte> size;
        }

        /// <summary>
        /// Holds serialized fields for the tests.
        /// </summary>
        private sealed class ListHolder : ScriptableObject, ISerializationCallbackReceiver
        {
            /// <summary>
            /// The list to serialize.
            /// </summary>
            public ArrayBackedList<int> list;

            /// <inheritdoc/>
            public void OnBeforeSerialize() { }

            /// <inheritdoc/>
            public void OnAfterDeserialize() { }
        }
        #endregion
    }
}
