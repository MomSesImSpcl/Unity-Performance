# uGUI lists with rows of different height, horizontal lists and grids: chat, feed, log, inventory grid, card row, jump to a row, snap, endless loop

For a `ScrollRect` whose rows differ in height, for a chat that loads older messages at the top, for horizontal lists, for grids of slots, and for lists that jump to a row, come to rest on a row (cards, wheels, pages) or never end. A vertical list whose rows have one height, and none of this is needed: the short recycler in [scrolling lists](ugui-lists.md). What belongs into a cell and why lists are recycled stands there too.

## Recycler for rows of different height, without a layout group

The list keeps one array with the start of every row. A binary search finds the first visible row. Row `i` always uses cell `i % cells`, so there is no list of free cells and no search for one. Nothing is allocated while it scrolls, and no layout is rebuilt.

```csharp
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// List with rows of different height. Sits on the object with the ScrollRect; only the visible rows have a cell.
/// Positions run from the start edge: the top, or the bottom with _fromEnd. Horizontal: left or right, and every height is a width.
[RequireComponent(typeof(ScrollRect))]
public abstract class VariableList<TCell> : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IScrollHandler where TCell : Component
{
    private const int NoRow = int.MinValue;

    [SerializeField] private TCell _prefab;
    [SerializeField] private bool _horizontal;
    [SerializeField] private bool _fromEnd;                         // chat: row 0 is the newest message, at the lower edge
    [SerializeField] private bool _loop;                            // endless; the heights must be right from the start
    [SerializeField] private bool _snap;                            // comes to rest on a row
    [SerializeField, Range(0f, 1f)] private float _snapAlign = 0.5f;   // 0 start edge, 0.5 middle, 1 end edge

    private ScrollRect _scroll;
    private RectTransform _view, _content;
    private TCell[] _cells = Array.Empty<TCell>();
    private int[] _rows = Array.Empty<int>();       // the row that each cell shows
    private float[] _top = new float[64];           // start of each row; one more entry holds the length of the list
    private float _origin;                          // where the pivot of the content lies in the list
    private float _glideSpeed, _glideTime, _glideAlign, _glideBehind;
    private int _glideRow;
    private bool _isGliding, _hasChanged;
    private Vector2 _viewSize;

    public int Count { get; private set; }
    public float Length => _top[Count];

    /// How far the list is scrolled: distance from its start edge to the start edge of the view.
    public float Scroll
    {
        get => _origin + Sign * _content.anchoredPosition[Axis];
        private set => _content.anchoredPosition = Along(_content.anchoredPosition, Sign * (value - _origin));
    }

    private int Axis => _horizontal ? 0 : 1;
    private bool StartsHigh => _horizontal == _fromEnd;   // the start edge is the top or the right one
    private float Sign => StartsHigh ? 1f : -1f;

    // The same vector with another value in the direction of the list
    private Vector2 Along(Vector2 vector, float value)
    {
        vector[Axis] = value;
        return vector;
    }

    /// Fills the cell and returns the height it needs, in whole units.
    protected abstract float Bind(TCell cell, int row);

    /// Adds a row. The height may be a guess, Bind corrects it. What is visible stays where it is, unless the list stands at its start edge.
    public void Insert(int row, float height)
    {
        if (Count + 2 > _top.Length) Array.Resize(ref _top, _top.Length * 2);
        if (_content != null && _top[row] <= Scroll && Scroll > 1f) _origin += height;   // null: a panel that was never open
        for (int i = Count; i >= row; i--) _top[i + 1] = _top[i] + height;
        if (row < Count || _loop) ForgetCells();
        if (row <= _glideRow) _glideRow++;
        Count++;
        _hasChanged = true;
    }

    public void SetHeight(int row, float height)
    {
        float change = height - (_top[row + 1] - _top[row]);
        if (_top[row] < Scroll) _origin += change;   // it begins outside the view: what follows stays
        for (int i = row + 1; i <= Count; i++) _top[i] += change;
        _hasChanged = true;
    }

    /// The data has changed: bind all visible rows again.
    public void Rebind()
    {
        ForgetCells();
        _hasChanged = true;
    }

    public void Clear()
    {
        Rebind();
        Count = 0;
        _origin = 0f;
        _isGliding = false;
        _scroll.StopMovement();
        Scroll = 0f;
    }

    public void ScrollTo(int row, float align)
    {
        _isGliding = false;
        _scroll.StopMovement();
        do
        {
            Scroll = ScrollFor(row, align);
            Refresh();   // may measure rows around the target and so move it
        }
        while (Mathf.Abs(ScrollFor(row, align) - Scroll) > 0.5f);
    }

    public void GlideTo(int row, float align) => Glide(row, align, 0f);

    protected virtual void Awake()
    {
        _scroll = GetComponent<ScrollRect>();
        _content = _scroll.content;
        _view = _scroll.viewport != null ? _scroll.viewport : (RectTransform)_scroll.transform;
        if (_loop) _scroll.movementType = ScrollRect.MovementType.Unrestricted;
        SetToStartEdge(_content);
        _scroll.onValueChanged.AddListener(_ => Refresh());   // comes from ScrollRect.LateUpdate, before the frame is drawn
    }

    private void LateUpdate()
    {
        if (_viewSize != _view.rect.size) Rebind();   // another width: other heights
        if (_isGliding) MoveGlide();
        if (_hasChanged) Refresh();
    }

    private void Refresh()
    {
        bool isPlaced = !_hasChanged;
        _viewSize = _view.rect.size;
        int first = RowAt(Scroll), last = LastRow();
        for (int row = first; row <= last; row++)
        {
            if (row - first >= _cells.Length) { AddCells(last - first + 3); row = first - 1; continue; }
            int cell = Mod(row, _cells.Length);
            if (_rows[cell] == row) continue;
            _rows[cell] = row;
            isPlaced = false;
            int item = Mod(row, Count);
            float height = Bind(_cells[cell], item);
            if (height == _top[item + 1] - _top[item]) continue;
            SetHeight(item, height);
            first = RowAt(Scroll);
            last = LastRow();
            row = first - 1;   // each row is bound only once, so this ends
        }
        if (_hasChanged) FitContent();
        if (!isPlaced) PlaceCells();
    }

    // The pivot moves with the origin. So a longer list neither moves the visible rows nor a running drag.
    private void FitContent()
    {
        _hasChanged = false;
        float length = Mathf.Max(Length, 1f);
        if (Length <= _viewSize[Axis]) _origin = 0f;
        _content.sizeDelta = Along(_content.sizeDelta, length);
        _content.pivot = Along(_content.pivot, StartsHigh ? 1f - _origin / length : _origin / length);
    }

    private void PlaceCells()
    {
        for (int i = 0; i < _cells.Length; i++)
        {
            var cell = (RectTransform)_cells[i].transform;
            if (_rows[i] == NoRow) { cell.anchoredPosition = Along(Vector2.zero, Sign * 100000f); continue; }   // unused: out of the view
            int item = Mod(_rows[i], Count);
            cell.anchoredPosition = Along(Vector2.zero, -Sign * TopOf(_rows[i]));
            cell.sizeDelta = Along(Vector2.zero, _top[item + 1] - _top[item]);
        }
    }

    private void AddCells(int count)
    {
        int old = _cells.Length;
        Array.Resize(ref _cells, count);
        Array.Resize(ref _rows, count);
        for (int i = old; i < count; i++)
        {
            _cells[i] = Instantiate(_prefab, _content);
            SetToStartEdge((RectTransform)_cells[i].transform);
        }
        ForgetCells();   // a cell belongs to row % count
    }

    private void ForgetCells() => Array.Fill(_rows, NoRow);

    private void SetToStartEdge(RectTransform rect)
    {
        float edge = StartsHigh ? 1f : 0f;
        rect.anchorMin = Along(Vector2.zero, edge);
        rect.anchorMax = Along(Vector2.one, edge);
        rect.pivot = Along(new Vector2(0.5f, 0.5f), edge);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Along(Vector2.zero, rect.sizeDelta[Axis]);
    }

    // Rows of an endless list count on: row Count is row 0 of the next round, -1 the last row of the round before.
    private int RowAt(float position)
    {
        int round = _loop && Count > 0 ? Mathf.FloorToInt(position / Length) : 0;
        position -= round * Length;
        int low = 0, high = Mathf.Max(Count - 1, 0);
        while (low < high)
        {
            int middle = (low + high + 1) / 2;
            if (_top[middle] <= position) low = middle; else high = middle - 1;
        }
        return low + round * Count;
    }

    private int LastRow() => Count == 0 ? -1 : RowAt(Scroll + _viewSize[Axis]);

    private float TopOf(int row)
    {
        int item = Mod(row, Count);
        return _top[item] + (row - item) / Count * Length;
    }

    private static int Mod(int value, int count) => (value % count + count) % count;

    private float ScrollFor(int row, float align)
    {
        if (Count == 0) return 0f;
        int item = Mod(row, Count);
        float view = _view.rect.size[Axis], wanted = TopOf(row) + align * (_top[item + 1] - _top[item] - view);
        return _loop ? wanted : Mathf.Clamp(wanted, 0f, Mathf.Max(0f, Length - view));
    }

    private void Glide(int row, float align, float speed)
    {
        _glideBehind = Scroll - ScrollFor(row, align);
        _glideTime = speed * _glideBehind < 0f ? Mathf.Clamp(-2f * _glideBehind / speed, 0.1f, 0.3f) : 0.2f;   // goes on at the speed of the finger
        _glideSpeed = speed;
        _glideRow = row;
        _glideAlign = align;
        _isGliding = true;
        _scroll.StopMovement();
    }

    // Moves the distance, not the position: far down a long list the last small steps would round to nothing.
    private void MoveGlide()
    {
        _glideBehind = Mathf.SmoothDamp(_glideBehind, 0f, ref _glideSpeed, _glideTime, float.PositiveInfinity, Time.unscaledDeltaTime);
        if (Mathf.Abs(_glideBehind) < 0.25f && Mathf.Abs(_glideSpeed) < 5f) _glideBehind = 0f;
        float goal = ScrollFor(_glideRow, _glideAlign);
        Scroll = goal + _glideBehind;
        float placed = Scroll - goal;
        Refresh();
        _glideBehind += Scroll - ScrollFor(_glideRow, _glideAlign) - placed;   // a row on the way was measured: the goal has moved
        _isGliding = _glideBehind != 0f;
    }

    public void OnBeginDrag(PointerEventData data) => _isGliding = false;
    public void OnScroll(PointerEventData data) => _isGliding = false;

    public void OnEndDrag(PointerEventData data)
    {
        if (!_snap || Count == 0) return;
        float speed = Sign * _scroll.velocity[Axis];
        float rest = Scroll + speed / -Mathf.Log(_scroll.decelerationRate);   // where it would come to rest by itself
        float point = rest + _snapAlign * _view.rect.size[Axis], best = float.PositiveInfinity;
        int near = RowAt(point), nearest = near;
        for (int row = near - 1; row <= near + 1; row++)
        {
            if (!_loop && (row < 0 || row >= Count)) continue;
            int item = Mod(row, Count);
            float distance = Mathf.Abs(TopOf(row) + _snapAlign * (_top[item + 1] - _top[item]) - point);
            if (distance < best) { best = distance; nearest = row; }
        }
        Glide(nearest, _snapAlign, speed);
    }
}
```

## Set up and fill the list

Scrolling 1,000 rows by 45 units per frame cost 0.11 / 0.13 ms per frame on the main thread, against 0.30 / 0.41 ms for pooled cells under a `VerticalLayoutGroup` and 1.9 / 2.8 ms for 1,000 real rows (IL2CPP / CoreCLR). Garbage per frame, counted on CoreCLR: 0, 410 and 0 bytes.

- **Set up**: a `ScrollRect` with only one direction on, the same as on the list, and a viewport that has a [`RectMask2D`](ugui.md#draw-calls-and-render-mode), and an empty content object. The list sets anchors, pivot and size of the content. No layout group and no `ContentSizeFitter` on content or cell.
- **Fill** with `Insert(Count, height)` per row, also while the panel has never been open (a chat that is still closed). `Clear`, `ScrollTo` and `GlideTo` need the `Awake` of the list. Adding at the end is one addition. Inserting at row 0 moves the whole array: 9.9 / 10 µs at 10,000 rows.
- **Heights in whole units** (`Mathf.Ceil`). The starts are sums; whole numbers stay exact.
- **Data of a row changed**: `Rebind()`. The height follows from `Bind`.
- **A row is removed**: there is no call for one row. `Clear()` and insert the rest again. After `Rebind()` alone the list still asks for a row that the data no longer has.

## Horizontal list: cards, carousel, timeline

Switch on **Horizontal** here and on the `ScrollRect`, Vertical off there. The rows are columns then: `Bind` and `Insert` take widths, position 0 is the left edge, with **From End** the right one (languages that read from the right). Everything else is the same.

## Grid: inventory, shop, level select

One row of the list is one line of the grid. The prefab holds its slots next to each other at fixed places, without a `GridLayoutGroup`. So a grid needs no recycler of its own, and lines may differ in height, for example for headings between groups.

```csharp
using System.Collections.Generic;
using UnityEngine;

/// Grid of slots: one row of the list is one line of the grid.
public sealed class SlotGrid : VariableList<SlotLine>
{
    [SerializeField] private int _columns = 5;          // as many slots as the prefab of a line has
    [SerializeField] private float _lineHeight = 96f;
    private List<ItemStack> _items;

    public void Show(List<ItemStack> items)
    {
        _items = items;
        Clear();
        for (int line = 0; line * _columns < items.Count; line++) Insert(line, _lineHeight);
    }

    protected override float Bind(SlotLine line, int row)
    {
        for (int i = 0; i < _columns; i++)
        {
            int item = row * _columns + i;
            bool isUsed = item < _items.Count;          // the last line may be short
            line.Slots[i].gameObject.SetActive(isUsed);
            if (isUsed) line.Slots[i].Show(_items[item]);
        }
        return _lineHeight;
    }
}
```

`SlotLine` is a component on the prefab with the array of its slots. A short list of equal lines works the same way with the recycler in [scrolling lists](ugui-lists.md).

## Row height that is only known after the text is set

Insert the row with a typical height. `Bind` fills the cell and returns the real height. The list corrects its array when a row becomes visible for the first time, and the rows the player already sees stay where they are: a row that begins outside the view grows away from them. The scrollbar gets more exact while the player scrolls. The same happens after the width changes, for example when a phone is turned.

## Chat: newest message at the bottom, older messages loaded at the top

Switch on **From End**. Row 0 is the newest message, and positions count from the lower edge. Loading older messages then only adds rows at the end of the array.

```csharp
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// Chat: row 0 is the newest message. Two lists that only grow at their end hold the text.
public sealed class ChatList : VariableList<TMP_Text>
{
    private const float GuessedHeight = 40f, Gap = 8f;
    private readonly List<string> _older = new List<string>(), _newer = new List<string>();

    public void AddNewest(string message)
    {
        _newer.Add(message);
        Insert(0, GuessedHeight);
    }

    public void AddOlder(string message)
    {
        _older.Add(message);
        Insert(Count, GuessedHeight);
    }

    protected override float Bind(TMP_Text cell, int row)
    {
        string message = row < _newer.Count ? _newer[_newer.Count - 1 - row] : _older[row - _newer.Count];
        cell.text = message;
        float width = ((RectTransform)cell.transform).rect.width;
        return Mathf.Ceil(cell.GetPreferredValues(message, width, float.PositiveInfinity).y + Gap);
    }
}
```

- **New message while the player reads further up**: the text he reads stays still, because the list moves its origin and not the content. Show a mark such as "3 new" that calls `GlideTo(0, 0f)`. At the newest end the new message pushes the others up.
- **It also holds in the middle of a drag.** `ScrollRect` places the content at the point where the drag began plus the way of the finger, so the usual repair, adding the new height to `content.anchoredPosition`, is undone by the next move of the finger, and the jump is taken for speed. Here the pivot of the content moves, and `anchoredPosition` keeps its value.
- **Load the next page** when `Length - Scroll` is less than about three heights of the view, one request at a time.
- `GetPreferredValues` measures the text once per bind. Rich text from other players: [text from outside](outside-data.md).

## Jump to a row, glide to a row

- `ScrollTo(row, align)` at once, `GlideTo(row, align)` as a movement. `align` 0 puts the row at the start edge, 0.5 in the middle, 1 at the end edge.
- With guessed heights the jump measures the rows around its target and corrects itself in the same frame.
- Keyboard and gamepad selection: move only when the row is not fully visible.

## Snap to a row or card without a second start

Switch on **Snap**. When the finger lets go, the list computes where it would come to rest by itself, `Scroll + speed / -ln(decelerationRate)`, takes the row nearest to that point, and moves there with the speed it already has. With the default `decelerationRate` of 0.135 that is half of the speed: 500 units at 1,000 units per second. Waiting until the list is slow and pulling it to a row then looks like two movements.

For cards of which a swipe should turn only one, limit the row to one more or less than at the start of the drag.

## Endless loop: carousel, wheel, picker

Switch on **Loop**. The rows exist once. The scroll value runs on without limit, `floor(Scroll / Length)` is the round, and the rest is looked up in the same array. Works for lists shorter than the view too. No copies of the rows and no jump back that a drag would undo.

- The heights passed to `Insert` must be the real ones.
- Beyond 1,000,000 units in one direction the steps of a `float` get visible (0.06 units). Fill the list again when it is opened.
- The scrollbar has no meaning; leave it out.
