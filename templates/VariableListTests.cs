using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UI;
using Is = UnityEngine.TestTools.Constraints.Is;
using Object = UnityEngine.Object;

/// <summary>Play Mode tests of <see cref="VariableList{TCell}"/>. They compare where the cells really lie in the view with plain sums of the heights.</summary>
public sealed class VariableListTests
{
    /// <summary>A list whose rows have numbers as data. The height follows from the number.</summary>
    private sealed class TestList : VariableList<RectTransform>
    {
        /// <summary>The data of each row.</summary>
        public readonly List<int> Data = new List<int>();

        /// <summary>The data that each cell got last.</summary>
        public readonly Dictionary<RectTransform, int> Shown = new Dictionary<RectTransform, int>();

        /// <summary>How often <see cref="Bind"/> was called.</summary>
        public int Binds;

        /// <summary>Added to every height, to change the data of all rows.</summary>
        public float Extra;

        /// <summary>Real height of a row: 20 to 89, twice as much in a narrow list, like text that wraps.</summary>
        /// <param name="data">Its data.</param>
        /// <param name="isNarrow">Whether the cell is narrower than 250.</param>
        /// <returns>The height.</returns>
        public float HeightOf(int data, bool isNarrow = false) => (20f + data * 37 % 70 + Extra) * (isNarrow ? 2f : 1f);

        /// <summary>Adds a row.</summary>
        /// <param name="row">Where.</param>
        /// <param name="data">Its data.</param>
        /// <param name="guess">The height to pass on, or 0 for the real one.</param>
        public void Add(int row, int data, float guess = 0f)
        {
            Data.Insert(row, data);
            Insert(row, guess > 0f ? guess : HeightOf(data));
        }

        /// <inheritdoc/>
        protected override float Bind(RectTransform cell, int row)
        {
            Binds++;
            Shown[cell] = Data[row];
            return HeightOf(Data[row], cell.rect.width < 250f && cell.rect.height < 5000f && IsVertical);
        }

        /// <summary>Whether the width of a cell is given by the view.</summary>
        public bool IsVertical = true;
    }

    /// <summary>Length of the view in the direction of the list.</summary>
    private const float View = 200f;

    /// <summary>The canvas with everything below it.</summary>
    private GameObject _root;

    /// <summary>The list under test.</summary>
    private TestList _list;

    /// <summary>Its scroll rect.</summary>
    private ScrollRect _scroll;

    /// <summary>The direction of the list.</summary>
    private bool _horizontal;

    /// <summary>Whether row 0 is at the lower or right edge.</summary>
    private bool _fromEnd;

    /// <summary>Whether the list is endless.</summary>
    private bool _loop;

    /// <summary>Builds the list. It stays inactive, so <c>Awake</c> has not run.</summary>
    /// <param name="horizontal">Columns instead of rows.</param>
    /// <param name="fromEnd">Row 0 at the other edge.</param>
    /// <param name="loop">Endless.</param>
    /// <param name="snap">Comes to rest on a row.</param>
    /// <param name="snapAlign">Where.</param>
    private void Build(bool horizontal = false, bool fromEnd = false, bool loop = false, bool snap = false, float snapAlign = 0.5f)
    {
        _horizontal = horizontal;
        _fromEnd = fromEnd;
        _loop = loop;
        _root = new GameObject("Canvas", typeof(Canvas));
        _root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        RectTransform panel = Rect("List", _root.transform), view = Rect("View", panel), content = Rect("Content", view), prefab = Rect("Cell", _root.transform);
        view.gameObject.AddComponent<RectMask2D>();
        panel.gameObject.SetActive(false);
        _scroll = panel.gameObject.AddComponent<ScrollRect>();
        _scroll.viewport = view;
        _scroll.content = content;
        _scroll.horizontal = horizontal;
        _scroll.vertical = !horizontal;
        _list = panel.gameObject.AddComponent<TestList>();
        _list.IsVertical = !horizontal;
        Set("_prefab", prefab);
        Set("_horizontal", horizontal);
        Set("_fromEnd", fromEnd);
        Set("_loop", loop);
        Set("_snap", snap);
        Set("_snapAlign", snapAlign);
    }

    /// <summary>Creates a rectangle of 300 x 200, or 200 x 300 for horizontal lists.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="parent">Its parent.</param>
    /// <returns>The rectangle.</returns>
    private RectTransform Rect(string name, Transform parent)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.sizeDelta = _horizontal ? new Vector2(View, 300f) : new Vector2(300f, View);
        return rect;
    }

    /// <summary>Sets a field as the Inspector does.</summary>
    /// <param name="name">The field.</param>
    /// <param name="value">Its value.</param>
    private void Set(string name, object value) => typeof(VariableList<RectTransform>).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(_list, value);

    /// <summary>Opens the panel and fills it.</summary>
    /// <param name="count">Number of rows.</param>
    /// <param name="guess">Height to pass on, or 0 for the real ones.</param>
    private IEnumerator Open(int count, float guess = 0f)
    {
        _list.gameObject.SetActive(true);
        for (int i = 0; i < count; i++) _list.Add(i, i, guess);
        yield return null;
    }

    /// <summary>Removes everything.</summary>
    [TearDown]
    public void Remove() => Object.DestroyImmediate(_root);

    /// <summary>Scrolls as a finger or wheel does: by moving the content.</summary>
    /// <param name="units">How far, away from the start edge.</param>
    private void MoveBy(float units) => _scroll.content.anchoredPosition += (_horizontal ? Vector2.right : Vector2.up) * (_horizontal == _fromEnd ? units : -units);

    /// <summary>Measures where a cell lies.</summary>
    /// <param name="cell">The cell.</param>
    /// <returns>Distance from the start edge of the view to the start edge of the cell, and the length of the cell.</returns>
    private (float start, float length) Measure(RectTransform cell)
    {
        Rect view = _scroll.viewport.rect;
        Vector3 low = _scroll.viewport.InverseTransformPoint(cell.TransformPoint(cell.rect.min)), high = _scroll.viewport.InverseTransformPoint(cell.TransformPoint(cell.rect.max));
        int axis = _horizontal ? 0 : 1;
        return (_horizontal == _fromEnd ? view.max[axis] - high[axis] : low[axis] - view.min[axis], high[axis] - low[axis]);
    }

    /// <summary>Collects the cells that the player sees.</summary>
    /// <returns>Their data with start and length, sorted by the start.</returns>
    private List<(int data, float start, float length)> Visible()
    {
        var seen = new List<(int data, float start, float length)>();
        foreach (KeyValuePair<RectTransform, int> cell in _list.Shown)
        {
            (float start, float length) = Measure(cell.Key);
            if (start < View - 0.1f && start + length > 0.1f) seen.Add((cell.Value, start, length));
        }
        return seen.OrderBy(c => c.start).ToList();
    }

    /// <summary>Checks that exactly the right rows lie at the right places. Only for lists whose heights were right from the start.</summary>
    private void AssertRows()
    {
        List<(int data, float start, float length)> seen = Visible();
        float length = _list.Data.Sum(d => _list.HeightOf(d)), start = -_list.Scroll;
        if (_loop) start += Mathf.Floor(_list.Scroll / length) * length;
        int found = 0;
        for (int row = 0; row < _list.Data.Count || _loop && start < View; row++)
        {
            int data = _list.Data[row % _list.Data.Count];
            float height = _list.HeightOf(data);
            if (start < View - 0.1f && start + height > 0.1f)
            {
                Assert.Less(found, seen.Count, $"row {row} is missing at scroll {_list.Scroll}");
                Assert.AreEqual(data, seen[found].data, $"wrong row at scroll {_list.Scroll}");
                Assert.AreEqual(start, seen[found].start, 0.05f, $"place of row {row} at scroll {_list.Scroll}");
                Assert.AreEqual(height, seen[found].length, 0.05f, $"height of row {row}");
                found++;
            }
            start += height;
        }
        Assert.AreEqual(found, seen.Count, "cells that should not be visible");
    }

    /// <summary>Checks that the visible rows have their real heights, follow each other without gap or overlap, and fill the view.</summary>
    /// <param name="isNarrow">Whether the list is narrower than 250.</param>
    private void AssertNoGaps(bool isNarrow = false)
    {
        List<(int data, float start, float length)> seen = Visible();
        Assert.Greater(seen.Count, 0);
        Assert.Less(seen[0].start, 0.1f, "gap at the start");
        for (int i = 0; i < seen.Count; i++)
        {
            Assert.AreEqual(_list.HeightOf(seen[i].data, isNarrow), seen[i].length, 0.05f);
            if (i == 0) continue;
            Assert.AreEqual(_list.Data.IndexOf(seen[i - 1].data) + 1, _list.Data.IndexOf(seen[i].data), "order");
            Assert.AreEqual(seen[i - 1].start + seen[i - 1].length, seen[i].start, 0.05f, "gap or overlap");
        }
        Assert.Greater(seen[seen.Count - 1].start + seen[seen.Count - 1].length, View - 0.1f, "gap at the end");
    }

    /// <summary>Checks that rows which are visible before and after have moved by the same way.</summary>
    /// <param name="before">What was visible.</param>
    /// <param name="way">How far they must have moved away from the start edge.</param>
    private void AssertMoved(List<(int data, float start, float length)> before, float way)
    {
        int both = 0;
        foreach ((int data, float start, float length) cell in Visible())
        {
            int old = before.FindIndex(c => c.data == cell.data);
            if (old < 0) continue;
            both++;
            Assert.AreEqual(before[old].start + way, cell.start, 0.1f, $"row with data {cell.data} jumped");
        }
        Assert.Greater(both, 0, "no row stayed visible");
    }

    /// <summary>Waits until a movement has ended.</summary>
    /// <param name="eachFrame">Called after each frame.</param>
    private IEnumerator Settle(Action eachFrame = null)
    {
        float end = Time.realtimeSinceStartup + 10f;
        for (float still = 0f; still < 0.1f;) // not a number of frames: short ones move the end of a glide by less than a float shows
        {
            float old = _list.Scroll;
            yield return null;
            eachFrame?.Invoke();
            still = _list.Scroll == old ? still + Time.unscaledDeltaTime : 0f;
            Assert.Less(Time.realtimeSinceStartup, end, "does not come to rest");
        }
    }

    /// <summary>Sends a drag event to the list, as the event system does.</summary>
    /// <param name="handler">The kind of event.</param>
    /// <param name="units">How far the finger is from where it began, away from the start edge of the list.</param>
    private void Finger<T>(ExecuteEvents.EventFunction<T> handler, float units = 0f) where T : IEventSystemHandler
    {
        Vector2 way = (_horizontal ? Vector2.right : Vector2.up) * (_horizontal == _fromEnd ? units : -units);
        ExecuteEvents.Execute(_list.gameObject, new PointerEventData(null) { button = PointerEventData.InputButton.Left, position = new Vector2(100f, 100f) + way }, handler);
    }

    /// <summary>All four directions: every visible row lies at the sum of the heights before it, for small steps, jumps and both ways. There are never more cells than fit, and no row is bound twice while it is visible.</summary>
    /// <param name="horizontal">Columns instead of rows.</param>
    /// <param name="fromEnd">Row 0 at the other edge.</param>
    [UnityTest]
    public IEnumerator RowsLieAtTheRightPlace([Values] bool horizontal, [Values] bool fromEnd)
    {
        Build(horizontal, fromEnd);
        yield return Open(200);
        Assert.AreEqual(_list.Data.Sum(d => _list.HeightOf(d)), _list.Length);
        AssertRows();
        foreach (float step in new[] { 7f, 45f, 190f, 1500f, -7f, -45f, -190f, -1000f })
            for (int i = 0; i < 6; i++)
            {
                float old = _list.Scroll;
                MoveBy(step);
                yield return null;
                Assert.AreEqual(old + step, _list.Scroll, 0.01f);
                AssertRows();
            }
        Assert.LessOrEqual(_list.Shown.Count, View / 20f + 3f, "more cells than can be visible");
        int binds = _list.Binds;
        yield return null;
        MoveBy(0.5f);
        yield return null;
        Assert.LessOrEqual(_list.Binds, binds + 1, "visible rows were bound again");
    }

    /// <summary>Guessed heights are corrected without a jump of what the player sees, on the way down and on the way up.</summary>
    /// <param name="fromEnd">Row 0 at the lower edge.</param>
    /// <param name="guess">The guess: too low or too high.</param>
    [UnityTest]
    public IEnumerator CorrectedHeightsKeepTheView([Values] bool fromEnd, [Values(25f, 80f)] float guess)
    {
        Build(fromEnd: fromEnd);
        yield return Open(300, guess);
        AssertNoGaps();
        for (int i = 0; i < 40; i++)
        {
            List<(int data, float start, float length)> before = Visible();
            MoveBy(30f);
            yield return null;
            AssertMoved(before, -30f);
            AssertNoGaps();
        }
        _list.ScrollTo(200, 0f); // the rows above it have never been visible
        for (int i = 0; i < 40; i++)
        {
            List<(int data, float start, float length)> before = Visible();
            MoveBy(-30f);
            yield return null;
            AssertMoved(before, 30f);
            AssertNoGaps();
        }
    }

    /// <summary>New rows at row 0 leave the view alone while the player reads further on, also with a wrong guess. At the start edge they push the others away.</summary>
    /// <param name="fromEnd">Row 0 at the lower edge, as in a chat.</param>
    [UnityTest]
    public IEnumerator InsertAtRowZero([Values] bool fromEnd)
    {
        Build(fromEnd: fromEnd);
        yield return Open(50);
        _list.Add(0, 1000);
        yield return null;
        Assert.AreEqual(1000, Visible()[0].data);
        AssertRows();

        MoveBy(333f);
        yield return null;
        for (int i = 0; i < 5; i++)
        {
            List<(int data, float start, float length)> before = Visible();
            _list.Add(0, 1001 + 2 * i, 40f);
            _list.Add(0, 1002 + 2 * i, 40f);
            yield return null;
            AssertMoved(before, 0f);
            AssertNoGaps();
        }
        for (int i = 0; i < 20; i++) // back to the new rows, two or three at once
        {
            List<(int data, float start, float length)> before = Visible();
            MoveBy(-90f);
            if (_list.Scroll < 0f) break;
            yield return null;
            AssertMoved(before, 90f);
            AssertNoGaps();
        }
        _list.ScrollTo(0, 0f);
        yield return null;
        Assert.AreEqual(1010, Visible()[0].data);
        Assert.AreEqual(0f, Visible()[0].start, 0.05f);
        AssertNoGaps();
    }

    /// <summary>A row that arrives in the middle of a drag moves nothing, and the next move of the finger goes on from there.</summary>
    [UnityTest]
    public IEnumerator InsertDuringADrag()
    {
        Build(fromEnd: true);
        yield return Open(50);
        MoveBy(400f);
        yield return null;
        Finger(ExecuteEvents.beginDragHandler);
        Finger(ExecuteEvents.dragHandler, 30f);
        yield return null;
        List<(int data, float start, float length)> before = Visible();
        _list.Add(0, 1000, 40f);
        Finger(ExecuteEvents.dragHandler, 30f);
        yield return null;
        AssertMoved(before, 0f);
        Finger(ExecuteEvents.dragHandler, 50f);
        yield return null;
        AssertMoved(before, -20f);
        Finger(ExecuteEvents.endDragHandler, 50f);
        AssertNoGaps();
    }

    /// <summary>A panel that was never open takes rows and heights, and shows them when it opens.</summary>
    [UnityTest]
    public IEnumerator FillBeforeTheFirstOpening()
    {
        Build();
        for (int i = 0; i < 150; i++) _list.Add(0, i, 40f);
        for (int i = 0; i < 150; i++) _list.SetHeight(i, _list.HeightOf(_list.Data[i]));
        _list.Rebind();
        _list.gameObject.SetActive(true);
        yield return null;
        Assert.AreEqual(150, _list.Count);
        Assert.AreEqual(149, Visible()[0].data);
        AssertRows();
        MoveBy(700f);
        yield return null;
        AssertRows();
    }

    /// <summary>The jump ends at the row in the same call, although the heights on the way are guesses. Near the ends it stops at the end.</summary>
    /// <param name="align">Where the row shall lie.</param>
    /// <param name="horizontal">Columns instead of rows.</param>
    [UnityTest]
    public IEnumerator ScrollToArrives([Values(0f, 0.5f, 1f)] float align, [Values] bool horizontal)
    {
        Build(horizontal);
        yield return Open(300, 33f);
        foreach (int row in new[] { 150, 20, 290, 151, 10 })
        {
            _list.ScrollTo(row, align);
            AssertLies(row, align);
            AssertNoGaps();
            yield return null;
            AssertLies(row, align);
        }
        _list.ScrollTo(299, 0f);
        AssertLies(299, 1f);
        _list.ScrollTo(0, 1f);
        AssertLies(0, 0f);
        yield return null;
        AssertNoGaps();
    }

    /// <summary>Checks the place of a row in the view.</summary>
    /// <param name="row">The row.</param>
    /// <param name="align">0 start edge, 0.5 middle, 1 end edge.</param>
    private void AssertLies(int row, float align)
    {
        int data = _list.Data[row];
        List<(int data, float start, float length)> seen = Visible();
        int at = seen.FindIndex(c => c.data == data);
        Assert.GreaterOrEqual(at, 0, $"row {row} is not visible");
        Assert.AreEqual(align * (View - _list.HeightOf(data)), seen[at].start, 0.6f, $"place of row {row}");
    }

    /// <summary>The glide ends exactly at the row, over rows that are measured on the way, and never goes back.</summary>
    /// <param name="align">Where the row shall lie.</param>
    [UnityTest]
    public IEnumerator GlideToArrives([Values(0f, 0.5f, 1f)] float align)
    {
        Build();
        yield return Open(300, 33f);
        foreach (int row in new[] { 25, 60, 12 })
        {
            _list.GlideTo(row, align);
            yield return Settle(AssertFilled);
            AssertLies(row, align);
            AssertNoGaps();
        }
        _list.GlideTo(299, 0f);
        yield return Settle(AssertFilled);
        AssertLies(299, 1f);
    }

    /// <summary>Checks a frame in the middle of a movement.</summary>
    private void AssertFilled() => AssertNoGaps();

    /// <summary>Rows that come in between the view and the goal of a glide do not make the list jump, and the glide still arrives.</summary>
    [UnityTest]
    public IEnumerator InsertDuringAGlide()
    {
        Build();
        yield return Open(100);
        _list.GlideTo(20, 0f);
        yield return null;
        int goal = _list.Data[20];
        float old = _list.Scroll;
        float added = -_list.Length;
        for (int i = 0; i < 30; i++) _list.Add(15, 1000 + i);
        added += _list.Length;
        yield return null;
        Assert.Less(_list.Scroll - old, added * (0.5f + 7f * Time.unscaledDeltaTime), "jumped"); // the glide itself covers at most 7 times that way per second
        yield return Settle(AssertFilled);
        AssertLies(_list.Data.IndexOf(goal), 0f);
    }

    /// <summary>A drag and the mouse wheel stop a glide where it is.</summary>
    /// <param name="wheel">The wheel instead of a drag.</param>
    [UnityTest]
    public IEnumerator PlayerTakesOverFromAGlide([Values] bool wheel)
    {
        Build();
        yield return Open(300);
        _list.GlideTo(200, 0f);
        yield return null;
        if (wheel) Finger(ExecuteEvents.scrollHandler);
        else Finger(ExecuteEvents.beginDragHandler);
        float old = _list.Scroll;
        for (int i = 0; i < 5; i++) yield return null;
        Assert.AreEqual(old, _list.Scroll, 1f);
        AssertRows();
    }

    /// <summary>Endless lists, longer and shorter than the view: the right rows over several rounds in both directions.</summary>
    /// <param name="horizontal">Columns instead of rows.</param>
    /// <param name="count">Number of rows.</param>
    [UnityTest]
    public IEnumerator LoopRunsOn([Values] bool horizontal, [Values(1, 2, 9)] int count)
    {
        Build(horizontal, loop: true);
        yield return Open(count);
        float length = _list.Length;
        foreach (float step in new[] { 130f, -170f })
            for (int i = 0; i < 40; i++)
            {
                MoveBy(step);
                yield return null;
                AssertRows();
                List<(int data, float start, float length)> seen = Visible();
                Assert.IsTrue(seen[0].start < 0.1f && seen[seen.Count - 1].start + seen[seen.Count - 1].length > View - 0.1f, "the view is not full");
            }
        Assert.Less(_list.Scroll, -2f * View);

        _list.ScrollTo(count * 3, 0f);
        Assert.AreEqual(3f * length, _list.Scroll, 0.05f);
        AssertRows();
        _list.GlideTo(-count, 0f);
        yield return Settle(AssertRows);
        Assert.AreEqual(-length, _list.Scroll, 0.05f);
    }

    /// <summary>After a flick the list moves on in the same direction and rests on the row nearest to where it would have stopped by itself.</summary>
    /// <param name="horizontal">Columns instead of rows.</param>
    /// <param name="loop">Endless.</param>
    /// <param name="align">Where the row shall rest.</param>
    [UnityTest]
    public IEnumerator SnapAfterADrag([Values] bool horizontal, [Values] bool loop, [Values(0f, 0.5f)] float align)
    {
        Build(horizontal, loop: loop, snap: true, snapAlign: align);
        yield return Open(60);
        MoveBy(500f);
        yield return null;
        foreach (float speed in new[] { 1600f, -900f, 0f })
        {
            Finger(ExecuteEvents.beginDragHandler);
            Finger(ExecuteEvents.dragHandler, 11f);
            yield return null;
            _scroll.velocity = (horizontal ? Vector2.left : Vector2.up) * speed;
            float from = _list.Scroll;
            float point = from + speed * 0.4994f + align * View; // 1 / -ln(0.135)
            float best = float.PositiveInfinity, goal = 0f, top = 0f;
            foreach (float height in _list.Data.Select(d => _list.HeightOf(d)))
            {
                float distance = Mathf.Abs(top + align * height - point);
                if (distance < best)
                {
                    best = distance;
                    goal = top + align * (height - View);
                }
                top += height;
            }
            Finger(ExecuteEvents.endDragHandler, 11f);
            float last = from;
            yield return Settle(() =>
            {
                Assert.GreaterOrEqual((_list.Scroll - last) * Mathf.Sign(goal - from), -0.3f, "went back");
                last = _list.Scroll;
                AssertRows();
            });
            Assert.AreEqual(goal, _list.Scroll, 0.05f);
        }
    }

    /// <summary>New data for the same rows: all visible cells show it, with the new heights.</summary>
    [UnityTest]
    public IEnumerator RebindShowsNewData()
    {
        Build();
        yield return Open(100);
        MoveBy(900f);
        yield return null;
        int first = _list.Data.IndexOf(Visible()[0].data);
        for (int i = 0; i < 100; i++) _list.Data[i] += 500;
        _list.Extra = 11f;
        _list.Rebind();
        yield return null;
        AssertNoGaps();
        Assert.IsTrue(Visible().All(c => c.data >= 500));
        Assert.AreEqual(first, _list.Data.IndexOf(Visible()[0].data), 1f, "still about the same place");
    }

    /// <summary>Turning a phone: all visible rows are measured for the new width, also when something makes the list show its rows before its own LateUpdate.</summary>
    /// <param name="jump">Whether a jump comes in the same frame.</param>
    [UnityTest]
    public IEnumerator NewWidthNewHeights([Values] bool jump)
    {
        Build();
        yield return Open(100);
        MoveBy(900f);
        yield return null;
        _scroll.viewport.sizeDelta = new Vector2(200f, View);
        if (jump) _list.ScrollTo(50, 0f);
        yield return null;
        AssertNoGaps(isNarrow: true);
        _scroll.viewport.sizeDelta = new Vector2(300f, View);
        yield return null;
        AssertNoGaps();
    }

    /// <summary>A cleared list shows nothing and can be filled again from the start.</summary>
    [UnityTest]
    public IEnumerator ClearAndFillAgain()
    {
        Build();
        yield return Open(100);
        _list.ScrollTo(80, 0f);
        _list.Add(0, 1000);
        _list.GlideTo(20, 0f);
        yield return null;
        for (int round = 0; round < 2; round++)
        {
            _list.Clear();
            _list.Data.Clear();
            if (round == 0)
            {
                yield return null;
                Assert.AreEqual(0, Visible().Count);
            }
            Assert.AreEqual(0, _list.Count);
            Assert.AreEqual(0f, _list.Length);
            for (int i = 0; i < 30; i++) _list.Add(i, 200 + i);
            yield return null;
            Assert.AreEqual(0f, _list.Scroll);
            AssertRows();
            MoveBy(300f);
            yield return null;
            AssertRows();
        }
    }

    /// <summary>Nothing can go wrong in a list without rows, and a list shorter than the view lies at its start edge.</summary>
    /// <param name="loop">Endless.</param>
    /// <param name="fromEnd">Row 0 at the lower edge.</param>
    [UnityTest]
    public IEnumerator EmptyAndShortLists([Values] bool loop, [Values] bool fromEnd)
    {
        Build(fromEnd: fromEnd, loop: loop, snap: true);
        yield return Open(0);
        _list.ScrollTo(0, 0.5f);
        _list.GlideTo(0, 0.5f);
        _list.Rebind();
        _list.Clear();
        yield return null;
        Finger(ExecuteEvents.beginDragHandler);
        Finger(ExecuteEvents.dragHandler, 20f);
        yield return null;
        Finger(ExecuteEvents.endDragHandler, 20f);
        yield return null;
        Assert.AreEqual(0, Visible().Count);
        _list.Clear();
        _list.Add(0, 3);
        _list.Add(1, 4);
        yield return null;
        if (!loop) Assert.AreEqual(2, Visible().Count);
        Assert.AreEqual(3, Visible()[0].data);
        Assert.AreEqual(0f, Visible()[0].start, 0.05f);
        AssertRows();
    }

    /// <summary>Scrolling and gliding allocate nothing once the cells exist.</summary>
    /// <param name="loop">Endless.</param>
    [UnityTest]
    public IEnumerator ScrollingMakesNoGarbage([Values] bool loop)
    {
        Build(loop: loop);
        yield return Open(500);
        var lateUpdate = (Action)Delegate.CreateDelegate(typeof(Action), _list, typeof(VariableList<RectTransform>).GetMethod("LateUpdate", BindingFlags.NonPublic | BindingFlags.Instance));
        var move = new Vector2(0f, 45f);
        void Scroll()
        {
            _list.ScrollTo(20, 0f);
            for (int i = 0; i < 100; i++)
            {
                _scroll.content.anchoredPosition += move;
                _scroll.onValueChanged.Invoke(move);
                lateUpdate();
            }
            _list.GlideTo(5, 0f);
            for (int i = 0; i < 20; i++) lateUpdate();
        }

        Scroll(); // creates the cells that are still missing
        int binds = _list.Binds;
        Assert.That(Scroll, Is.Not.AllocatingGCMemory());
        Assert.Greater(_list.Binds, binds + 50, "nothing was scrolled");
    }
}
