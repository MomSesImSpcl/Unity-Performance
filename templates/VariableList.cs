// uGUI list for a ScrollRect whose rows differ in height: chat, feed, log, lines of a grid, horizontal card rows, endless wheels.
// Only the visible rows have a cell. Nothing is allocated while it scrolls, and no layout is rebuilt.
//
//   public sealed class LogList : VariableList<TMP_Text>        // sits on the object with the ScrollRect
//   {
//       private readonly List<string> _lines = new List<string>();
//
//       public void Add(string line)
//       {
//           _lines.Add(line);
//           Insert(Count, 40f);                                 // a guess; Bind corrects it when the row becomes visible
//       }
//
//       protected override float Bind(TMP_Text cell, int row)   // fills the cell and returns the height it needs, in whole units
//       {
//           cell.text = _lines[row];
//           return Mathf.Ceil(cell.GetPreferredValues(_lines[row], ((RectTransform)cell.transform).rect.width, float.PositiveInfinity).y);
//       }
//   }
//
// Set up: a ScrollRect with only one direction on, the same as on the list, a viewport with a RectMask2D, and an empty content object.
// No layout group and no ContentSizeFitter on content or cell: the list sets anchors, pivot and size of both.
// A row is removed: there is no call for one row. Clear() and insert the rest again.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>List with rows of different height. Sits on the object with the <see cref="ScrollRect"/>; only the visible rows have a cell. <br/>
/// Positions run from the start edge: the top, or the bottom with From End. Horizontal: left or right, and every height is a width. <br/>
/// It keeps one array with the start of every row, and a binary search finds the first visible one. Row <c>i</c> always uses cell <c>i % cells</c>, so there is no list of free cells and no search for one.</summary>
/// <typeparam name="TCell">The component on the cell that <see cref="Bind"/> fills.</typeparam>
[RequireComponent(typeof(ScrollRect))]
public abstract class VariableList<TCell> : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IScrollHandler where TCell : Component
{
    /// <summary>In <see cref="_rows"/>: this cell shows nothing.</summary>
    private const int NoRow = int.MinValue;

    /// <summary>The cell that is copied.</summary>
    [Tooltip("The cell that is copied for each visible row, without a layout group or a ContentSizeFitter.")]
    [SerializeField] private TCell _prefab;

    /// <summary>Whether the rows are columns.</summary>
    [Tooltip("Rows are columns from left to right. Switch on the same direction on the ScrollRect, and the other one off.")]
    [SerializeField] private bool _horizontal;

    /// <summary>Whether row 0 lies at the other edge.</summary>
    [Tooltip("Row 0 is at the lower edge, for a chat whose row 0 is the newest message. Horizontal: at the right edge.")]
    [SerializeField] private bool _fromEnd;

    /// <summary>Whether the list never ends.</summary>
    [Tooltip("Endless: after the last row comes the first one again. The heights passed to Insert must be right from the start.")]
    [SerializeField] private bool _loop;

    /// <summary>Whether the list comes to rest on a row.</summary>
    [Tooltip("After a drag the list comes to rest on a row.")]
    [SerializeField] private bool _snap;

    /// <summary>Where the row lies on which the list comes to rest.</summary>
    [Tooltip("Where a row rests with Snap: 0 at the start edge, 0.5 in the middle, 1 at the end edge.")]
    [SerializeField, Range(0f, 1f)] private float _snapAlign = 0.5f;

    /// <summary>The component that the player drags.</summary>
    private ScrollRect _scroll;

    /// <summary>The visible part.</summary>
    private RectTransform _view;

    /// <summary>The parent of the cells, as long as all rows together.</summary>
    private RectTransform _content;

    /// <summary>All cells.</summary>
    private TCell[] _cells = Array.Empty<TCell>();

    /// <summary>The row that each cell shows.</summary>
    private int[] _rows = Array.Empty<int>();

    /// <summary>Start of each row; one more entry holds the length of the list.</summary>
    private float[] _top = new float[64];

    /// <summary>Where the pivot of the content lies in the list.</summary>
    private float _origin;

    /// <summary>The first row that was visible at the last <see cref="Refresh"/>. Rows before it grow away from it, also when several of them appear in one frame.</summary>
    private int _firstSeen;

    /// <summary>Speed of the glide, in the direction of <see cref="Scroll"/>.</summary>
    private float _glideSpeed;

    /// <summary>Time that the glide takes to close in, as in <see cref="Mathf.SmoothDamp(float, float, ref float, float)"/>.</summary>
    private float _glideTime;

    /// <summary>Where the row of the glide shall lie in the view.</summary>
    private float _glideAlign;

    /// <summary>Distance from the goal of the glide.</summary>
    private float _glideBehind;

    /// <summary>Goal of the glide, measured from <see cref="_origin"/>. So it only changes when rows are inserted or measured, not when the content moves.</summary>
    private float _glideGoal;

    /// <summary>The row that the glide leads to.</summary>
    private int _glideRow;

    /// <summary>Whether a glide runs.</summary>
    private bool _isGliding;

    /// <summary>Whether rows have changed since content and cells were placed.</summary>
    private bool _hasChanged;

    /// <summary>Size of the view for which the visible rows were measured.</summary>
    private Vector2 _viewSize;

    /// <summary>Number of rows.</summary>
    public int Count { get; private set; }

    /// <summary>All heights together, with the guesses for rows that were never visible.</summary>
    public float Length => _top[Count];

    /// <summary>How far the list is scrolled: distance from its start edge to the start edge of the view. With Loop it runs on without limit. Needs the <see cref="Awake"/> of the list.</summary>
    public float Scroll
    {
        get => _origin + Sign * _content.anchoredPosition[Axis];
        private set => _content.anchoredPosition = Along(_content.anchoredPosition, Sign * (value - _origin));
    }

    /// <summary>Index of the direction of the list in a vector.</summary>
    private int Axis => _horizontal ? 0 : 1;

    /// <summary>Whether the start edge is the top or the right one.</summary>
    private bool StartsHigh => _horizontal == _fromEnd;

    /// <summary>Direction in which the content moves when <see cref="Scroll"/> grows.</summary>
    private float Sign => StartsHigh ? 1f : -1f;

    /// <summary>Changes a vector in the direction of the list.</summary>
    /// <param name="vector">The vector.</param>
    /// <param name="value">The new value.</param>
    /// <returns>The same vector with another value in this direction.</returns>
    private Vector2 Along(Vector2 vector, float value)
    {
        vector[Axis] = value;
        return vector;
    }

    /// <summary>Fills the cell. Called when a row becomes visible, and after <see cref="Rebind"/> or a new size of the view for all visible rows.</summary>
    /// <param name="cell">The cell. It may have shown another row, so set everything.</param>
    /// <param name="row">The row, from 0 to <see cref="Count"/> - 1.</param>
    /// <returns>The height it needs, in whole units: the starts are sums, and whole numbers stay exact.</returns>
    protected abstract float Bind(TCell cell, int row);

    /// <summary>Adds a row, also while the panel has never been open. What is visible stays where it is, unless the list stands at its start edge. <br/>
    /// At the end this is one addition; further up it moves the array behind the row.</summary>
    /// <param name="row">The row that it becomes, from 0 to <see cref="Count"/>.</param>
    /// <param name="height">Its height, above 0. It may be a guess, <see cref="Bind"/> corrects it. With Loop it must be right.</param>
    public void Insert(int row, float height)
    {
        if (Count + 2 > _top.Length) Array.Resize(ref _top, _top.Length * 2);
        if (_content && _top[row] <= Scroll && Scroll > 1f) // no content yet: a panel that was never open
        {
            _origin += height;
            _firstSeen++;
        }
        for (int i = Count; i >= row; i--) _top[i + 1] = _top[i] + height;
        if (row < Count || _loop) ForgetCells();
        if (row <= _glideRow) _glideRow++;
        Count++;
        _hasChanged = true;
    }

    /// <summary>Changes the height of a row. The list does this by itself with what <see cref="Bind"/> returns. A row before the visible ones, or one that begins outside the view, grows away from them.</summary>
    /// <param name="row">The row, from 0 to <see cref="Count"/> - 1.</param>
    /// <param name="height">Its new height.</param>
    public void SetHeight(int row, float height)
    {
        float change = height - (_top[row + 1] - _top[row]);
        if (_content && (row < _firstSeen || _top[row] < Scroll)) _origin += change; // what follows stays
        for (int i = row + 1; i <= Count; i++) _top[i] += change;
        _hasChanged = true;
    }

    /// <summary>Binds all visible rows again, because the data has changed. Not enough after a row was removed: the list would still ask for it.</summary>
    public void Rebind()
    {
        ForgetCells();
        _hasChanged = true;
    }

    /// <summary>Removes all rows and goes back to the start edge. Needs the <see cref="Awake"/> of the list.</summary>
    public void Clear()
    {
        Rebind();
        Count = 0;
        _firstSeen = 0;
        _origin = 0f;
        _isGliding = false;
        _scroll.StopMovement();
        Scroll = 0f;
    }

    /// <summary>Jumps to a row at once. Rows around it are measured and the position is corrected in the same call. Needs the <see cref="Awake"/> of the list.</summary>
    /// <param name="row">The row. With Loop also one of another round, such as <see cref="Count"/> for row 0 of the next one.</param>
    /// <param name="align">Where it shall lie: 0 at the start edge, 0.5 in the middle, 1 at the end edge.</param>
    public void ScrollTo(int row, float align)
    {
        _isGliding = false;
        _scroll.StopMovement();
        do
        {
            Scroll = ScrollFor(row, align);
            Refresh(); // may measure rows around the target and so move it
        }
        while (Mathf.Abs(ScrollFor(row, align) - Scroll) > 0.5f);
    }

    /// <summary>Moves to a row in a fraction of a second, on unscaled time. A drag or the mouse wheel ends it. Needs the <see cref="Awake"/> of the list.</summary>
    /// <param name="row">See <see cref="ScrollTo"/>.</param>
    /// <param name="align">See <see cref="ScrollTo"/>.</param>
    public void GlideTo(int row, float align) => Glide(row, align, 0f);

    /// <summary>Takes over the content of the <see cref="ScrollRect"/>. Call it first if you override it.</summary>
    protected virtual void Awake()
    {
        _scroll = GetComponent<ScrollRect>();
        _content = _scroll.content;
        _view = _scroll.viewport ? _scroll.viewport : (RectTransform)_scroll.transform;
        if (_loop) _scroll.movementType = ScrollRect.MovementType.Unrestricted;
        SetToStartEdge(_content);
        _scroll.onValueChanged.AddListener(_ => Refresh()); // comes from ScrollRect.LateUpdate, before the frame is drawn
    }

    /// <summary>Moves the glide and shows what has changed since the last frame.</summary>
    private void LateUpdate()
    {
        if (_isGliding) MoveGlide();
        if (_hasChanged || _viewSize != _view.rect.size) Refresh();
    }

    /// <summary>Gives every visible row a cell and corrects the heights of rows that are bound for the first time.</summary>
    private void Refresh()
    {
        if (_viewSize != _view.rect.size) // another width: other heights. Here, because the ScrollRect may call before LateUpdate does
        {
            _viewSize = _view.rect.size;
            Rebind();
        }
        bool isPlaced = !_hasChanged;
        int first = RowAt(Scroll);
        int last = LastRow();
        for (int row = first; row <= last; row++)
        {
            if (row - first >= _cells.Length)
            {
                AddCells(last - first + 3);
                row = first - 1;
                continue;
            }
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
            row = first - 1; // each row is bound only once, so this ends
        }
        _firstSeen = first;
        if (_hasChanged) FitContent();
        if (!isPlaced) PlaceCells();
    }

    /// <summary>Gives the content the length of the list. Its pivot moves with the origin, so a longer list moves neither the visible rows nor a running drag.</summary>
    private void FitContent()
    {
        _hasChanged = false;
        float length = Mathf.Max(Length, 1f);
        if (Length <= _viewSize[Axis]) _origin = 0f;
        _content.sizeDelta = Along(_content.sizeDelta, length);
        _content.pivot = Along(_content.pivot, StartsHigh ? 1f - _origin / length : _origin / length);
    }

    /// <summary>Puts every cell where its row lies, and those without a row out of the view.</summary>
    private void PlaceCells()
    {
        for (int i = 0; i < _cells.Length; i++)
        {
            var cell = (RectTransform)_cells[i].transform;
            if (_rows[i] == NoRow)
            {
                cell.anchoredPosition = Along(Vector2.zero, Sign * 100000f);
                continue;
            }
            int item = Mod(_rows[i], Count);
            cell.anchoredPosition = Along(Vector2.zero, -Sign * TopOf(_rows[i]));
            cell.sizeDelta = Along(Vector2.zero, _top[item + 1] - _top[item]);
        }
    }

    /// <summary>Creates more cells.</summary>
    /// <param name="count">How many there are afterwards.</param>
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
        ForgetCells(); // a cell belongs to row % count
    }

    /// <summary>Takes the row from every cell, so that the next <see cref="Refresh"/> binds all visible rows.</summary>
    private void ForgetCells() => Array.Fill(_rows, NoRow);

    /// <summary>Anchors a rectangle to the start edge of its parent and stretches it across the list.</summary>
    /// <param name="rect">The content or a cell.</param>
    private void SetToStartEdge(RectTransform rect)
    {
        float edge = StartsHigh ? 1f : 0f;
        rect.anchorMin = Along(Vector2.zero, edge);
        rect.anchorMax = Along(Vector2.one, edge);
        rect.pivot = Along(new Vector2(0.5f, 0.5f), edge);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Along(Vector2.zero, rect.sizeDelta[Axis]);
    }

    /// <summary>Finds the row at a position. Rows of an endless list count on: row <see cref="Count"/> is row 0 of the next round, -1 the last row of the round before.</summary>
    /// <param name="position">Distance from the start edge of the list.</param>
    /// <returns>The row. Before the start the first one, behind the end the last one.</returns>
    private int RowAt(float position)
    {
        int round = _loop && Count > 0 ? Mathf.FloorToInt(position / Length) : 0;
        position -= round * Length;
        int low = 0;
        int high = Mathf.Max(Count - 1, 0);
        while (low < high)
        {
            int middle = (low + high + 1) / 2;
            if (_top[middle] <= position) low = middle;
            else high = middle - 1;
        }
        return low + round * Count;
    }

    /// <summary>Finds the last visible row.</summary>
    /// <returns>The row, or -1 in an empty list.</returns>
    private int LastRow() => Count == 0 ? -1 : RowAt(Scroll + _viewSize[Axis]);

    /// <summary>Finds the start of a row.</summary>
    /// <param name="row">The row, with Loop of any round.</param>
    /// <returns>Distance from the start edge of the list.</returns>
    private float TopOf(int row)
    {
        int item = Mod(row, Count);
        return _top[item] + (row - item) / Count * Length;
    }

    /// <summary>Remainder that is never negative.</summary>
    /// <param name="value">The number.</param>
    /// <param name="count">The divisor, above 0.</param>
    /// <returns>0 to <paramref name="count"/> - 1.</returns>
    private static int Mod(int value, int count) => (value % count + count) % count;

    /// <summary>Calculates how far the list must be scrolled to show a row.</summary>
    /// <param name="row">See <see cref="ScrollTo"/>.</param>
    /// <param name="align">See <see cref="ScrollTo"/>.</param>
    /// <returns>The value for <see cref="Scroll"/>, without Loop never beyond the ends of the list.</returns>
    private float ScrollFor(int row, float align)
    {
        if (Count == 0) return 0f;
        int item = Mod(row, Count);
        float view = _view.rect.size[Axis];
        float wanted = TopOf(row) + align * (_top[item + 1] - _top[item] - view);
        return _loop ? wanted : Mathf.Clamp(wanted, 0f, Mathf.Max(0f, Length - view));
    }

    /// <summary>Starts a movement to a row.</summary>
    /// <param name="row">See <see cref="ScrollTo"/>.</param>
    /// <param name="align">See <see cref="ScrollTo"/>.</param>
    /// <param name="speed">Speed that the list already has, in units per second.</param>
    private void Glide(int row, float align, float speed)
    {
        float goal = ScrollFor(row, align);
        _glideGoal = goal - _origin;
        _glideBehind = Scroll - goal;
        _glideTime = speed * _glideBehind < 0f ? Mathf.Clamp(-2f * _glideBehind / speed, 0.1f, 0.3f) : 0.2f; // goes on at the speed of the finger
        _glideSpeed = speed;
        _glideRow = row;
        _glideAlign = align;
        _isGliding = true;
        _scroll.StopMovement();
    }

    /// <summary>Moves the glide by one frame. It moves the distance, not the position: far down a long list the last small steps would round to nothing.</summary>
    private void MoveGlide()
    {
        FollowGoal(); // rows may have been inserted since the last frame
        _glideBehind = Mathf.SmoothDamp(_glideBehind, 0f, ref _glideSpeed, _glideTime, float.PositiveInfinity, Time.unscaledDeltaTime);
        if (Mathf.Abs(_glideBehind) < 0.25f && Mathf.Abs(_glideSpeed) < 5f) _glideBehind = 0f;
        Scroll = _origin + _glideGoal + _glideBehind;
        Refresh();
        FollowGoal(); // a row on the way may have been measured
        _isGliding = _glideBehind != 0f;
    }

    /// <summary>Corrects the distance of the glide when its goal has moved, so that what is visible does not jump.</summary>
    private void FollowGoal()
    {
        float goal = ScrollFor(_glideRow, _glideAlign) - _origin;
        _glideBehind += _glideGoal - goal;
        _glideGoal = goal;
    }

    /// <summary>The finger takes over from a glide.</summary>
    /// <param name="data">The pointer.</param>
    public void OnBeginDrag(PointerEventData data) => _isGliding = false;

    /// <summary>The mouse wheel takes over from a glide.</summary>
    /// <param name="data">The pointer.</param>
    public void OnScroll(PointerEventData data) => _isGliding = false;

    /// <summary>With Snap: finds the row nearest to the point where the list would come to rest by itself, and moves there with the speed it already has.</summary>
    /// <param name="data">The pointer.</param>
    public void OnEndDrag(PointerEventData data)
    {
        if (!_snap || Count == 0) return;
        float speed = Sign * _scroll.velocity[Axis];
        float rest = Scroll + speed / -Mathf.Log(_scroll.decelerationRate); // where it would come to rest by itself
        float point = rest + _snapAlign * _view.rect.size[Axis];
        float best = float.PositiveInfinity;
        int near = RowAt(point);
        int nearest = near;
        for (int row = near - 1; row <= near + 1; row++)
        {
            if (!_loop && (row < 0 || row >= Count)) continue;
            int item = Mod(row, Count);
            float distance = Mathf.Abs(TopOf(row) + _snapAlign * (_top[item + 1] - _top[item]) - point);
            if (distance >= best) continue;
            best = distance;
            nearest = row;
        }
        Glide(nearest, _snapAlign, speed);
    }
}
