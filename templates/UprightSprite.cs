using UnityEngine;

/// <summary>A flat character in a 3D scene: one quad with the pivot at the feet. All of them share mesh and material; the picture is a value of the renderer.</summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class UprightSprite : MonoBehaviour
{
    [SerializeField, Tooltip("World units. A negative width looks the other way.")] private Vector2 _size = new(1, 1.5f);
    [SerializeField, Min(0)] private float _picturesPerSecond = 8;

    private static Mesh s_quad;

    private MeshRenderer _renderer;
    private int _first, _count = 1, _shown = -1;
    private float _time;

    private void Awake()
    {
        if (s_quad == null) s_quad = NewQuad();
        GetComponent<MeshFilter>().sharedMesh = s_quad;
        _renderer = GetComponent<MeshRenderer>();
        transform.localScale = new Vector3(_size.x, _size.y, Mathf.Abs(_size.x));
        Play(0, 1);
    }

    /// <summary>Loops over pictures of the sheet, counted from the top left, row by row.</summary>
    public void Play(int first, int count)
    {
        _first = first;
        _count = count;
        _time = 0;
        Show(first);
    }

    private void Update()
    {
        _time += Time.deltaTime * _picturesPerSecond;
        if (_time >= _count) _time %= _count;     // keeps the rest: setting it to 0 makes the animation slow
        Show(_first + (int)_time);
    }

    private void Show(int picture)
    {
        if (picture == _shown) return;
        _shown = picture;
        _renderer.SetShaderUserValue((uint)picture);
    }

    private static Mesh NewQuad() => new()
    {
        name = "Upright Quad",
        vertices = new[] { new Vector3(-0.5f, 0, 0), new Vector3(0.5f, 0, 0), new Vector3(-0.5f, 1, 0), new Vector3(0.5f, 1, 0) },
        uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) },
        triangles = new[] { 0, 2, 1, 1, 2, 3 },
        bounds = new Bounds(new Vector3(0, 0.5f, 0), Vector3.one)   // as deep as wide: the shadow pass turns the card
    };
}
