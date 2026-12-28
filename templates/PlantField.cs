using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Side view: remembers per 12.5 cm of ground how far the plants there are bent, for 32 m around the camera. O(cells) per frame while something moves, however many plants there are.</summary>
public sealed class PlantField : MonoBehaviour
{
    private const int Cells = 256;                                 // a power of two; the shader knows both values
    private const float CellSize = 0.125f;
    private const float FreeStiffness = 120, FreeDamping = 0.25f;  // about 1.7 swings per second, two or three to be seen
    private const float HeldStiffness = 400, HeldDamping = 1;      // follows without swinging
    private const float LongestStep = 1 / 60f;
    private static readonly int s_fieldId = Shader.PropertyToID("_PlantField");

    private struct Walker { public Transform Transform; public float Radius; }

    [SerializeField] private Transform _camera;

    private readonly List<Walker> _walkers = new();
    private readonly Vector2[] _bend = new Vector2[Cells];         // x: -1 to 1 and a little more, y: height of the ground there
    private readonly float[] _speed = new float[Cells];
    private readonly float[] _target = new float[Cells];
    private readonly sbyte[] _side = new sbyte[Cells];             // 0: nobody is here
    private Texture2D _texture;
    private int _firstCell = int.MinValue;

    /// <summary>True while nothing moves: no steps, no upload.</summary>
    public bool Resting { get; private set; }

    /// <summary>The feet of a character. Radius 0.6 fits a person.</summary>
    public void Add(Transform feet, float radius) => _walkers.Add(new Walker { Transform = feet, Radius = radius });

    public void Remove(Transform feet) => _walkers.RemoveAll(w => w.Transform == feet);

    /// <summary>Bend of the plants at a place, as the shader reads it.</summary>
    public float BendAt(float x) => _bend[Mathf.FloorToInt(x / CellSize) & (Cells - 1)].x;

    private void Awake()
    {
        _texture = new Texture2D(Cells, 1, TextureFormat.RGFloat, false, true) { name = "Plant Field", filterMode = FilterMode.Point };
        Upload();
    }

    private void OnDestroy() => Destroy(_texture);

    // After the characters have moved.
    private void LateUpdate() => Step(_camera.position.x, Time.deltaTime);

    public void Step(float cameraX, float deltaTime)
    {
        if (deltaTime <= 0) return;                                // pause: keep the swing
        bool changed = MoveWindow(Mathf.FloorToInt(cameraX / CellSize) - Cells / 2);
        bool touched = FindTargets();
        if (Resting && !touched && !changed) return;

        Resting = !touched;
        for (float left = Mathf.Min(deltaTime, 0.1f); left > 0; left -= LongestStep) Swing(Mathf.Min(left, LongestStep));
        if (Resting) for (int i = 0; i < Cells; i++) { _bend[i].x = 0; _speed[i] = 0; }
        Upload();
    }

    // A place always has the same cell, so the field never scrolls. What comes in at one end starts at rest.
    private bool MoveWindow(int firstCell)
    {
        if (firstCell == _firstCell) return false;
        long moved = (long)firstCell - _firstCell;
        int fresh = (int)Math.Min(Math.Abs(moved), Cells);
        int from = moved > 0 ? firstCell + Cells - fresh : firstCell;
        for (int cell = from; cell < from + fresh; cell++)
        {
            int i = cell & (Cells - 1);                            // also right for negative places
            _bend[i] = default;
            _speed[i] = 0;
            _side[i] = 0;
        }
        _firstCell = firstCell;
        return true;
    }

    private bool FindTargets()
    {
        Array.Clear(_target, 0, Cells);
        for (int i = _walkers.Count - 1; i >= 0; i--)
        {
            Walker walker = _walkers[i];
            if (walker.Transform == null) { _walkers.RemoveAt(i); continue; }
            if (!walker.Transform.gameObject.activeInHierarchy) continue;           // back in its pool
            Vector3 feet = walker.Transform.position;
            int from = Math.Max(Mathf.FloorToInt((feet.x - walker.Radius) / CellSize), _firstCell);
            int to = Math.Min(Mathf.FloorToInt((feet.x + walker.Radius) / CellSize), _firstCell + Cells - 1);
            for (int cell = from; cell <= to; cell++)
            {
                float distance = (cell + 0.5f) * CellSize - feet.x;
                float push = 1 - Mathf.Abs(distance) / walker.Radius;
                int c = cell & (Cells - 1);
                if (push <= Mathf.Abs(_target[c])) continue;
                if (_side[c] == 0) _side[c] = (sbyte)(distance < 0 ? -1 : 1);   // stays until everybody has left: no flip while somebody walks past
                _target[c] = _side[c] * push;
                _bend[c].y = feet.y;
            }
        }
        bool touched = false;
        for (int i = 0; i < Cells; i++)
        {
            if (_target[i] == 0) _side[i] = 0;
            else touched = true;
        }
        return touched;
    }

    private void Swing(float deltaTime)
    {
        for (int i = 0; i < Cells; i++)
        {
            bool held = _side[i] != 0;
            Spring(ref _bend[i].x, ref _speed[i], _target[i], held ? HeldStiffness : FreeStiffness, held ? HeldDamping : FreeDamping, deltaTime);
            if (Mathf.Abs(_bend[i].x) > 0.002f || Mathf.Abs(_speed[i]) > 0.02f) Resting = false;
        }
    }

    // The damping is solved for the end of the step: a long step cannot turn the speed around and blow up.
    public static void Spring(ref float value, ref float speed, float target, float stiffness, float damping, float deltaTime)
    {
        speed = (speed + (target - value) * stiffness * deltaTime) / (1 + 2 * damping * Mathf.Sqrt(stiffness) * deltaTime);
        value += speed * deltaTime;
    }

    private void Upload()
    {
        _texture.GetPixelData<Vector2>(0).CopyFrom(_bend);         // SetPixelData with an array makes garbage
        _texture.Apply(false);
        Shader.SetGlobalTexture(s_fieldId, _texture);
    }
}
