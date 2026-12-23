// Tilts a card toward or away from a pointer and gives the same tilt to its shader (holo foil, moving highlight).
// Replace nothing; call SetPointer from any input: mouse, touch, gamepad stick or gyroscope. Needs a shader with a vector
// property _Tilt: xy is the tangent of the angle between card and viewer, about 0.21 at 12 degrees, the same value that
// the tangent space view direction gives as v.xy / v.z. For a uGUI card leave Renderer empty and call, in LateUpdate:
// uiEffectSize.SetVector(Shader.PropertyToID("_Tilt"), cardTilt.Tilt).
using UnityEngine;

/// <summary>Rotates its object smoothly by a pointer position and passes the tilt on to a material.</summary>
[DisallowMultipleComponent]
public sealed class CardTilt : MonoBehaviour
{
    /// <summary>Id of the vector property that receives <see cref="Tilt"/>.</summary>
    private static readonly int TiltId = Shader.PropertyToID("_Tilt");

    /// <summary>Squared distance to the target below which the movement ends.</summary>
    private const float SettledSquare = 1e-6f;

    [SerializeField]
    [Range(-45f, 45f)]
    [Tooltip("Largest rotation in degrees. Above 0 the side under the pointer moves away from the viewer, below 0 toward it.")]
    private float _maxAngle = 12f;

    [SerializeField]
    [Min(0.1f)]
    [Tooltip("Speed of the movement: after 1 / value seconds 63 percent of the way is done, at any frame rate.")]
    private float _sharpness = 10f;

    [SerializeField]
    [Tooltip("Receives the tilt as _Tilt in its first material. Leave empty if only the rotation is needed.")]
    private Renderer _renderer;

    /// <summary>The own copy of the material of <see cref="_renderer"/>, or <see langword="null"/>.</summary>
    private Material _material;

    /// <summary>Rotation without tilt.</summary>
    private Quaternion _restRotation;

    /// <summary>The pointer position that the movement runs to.</summary>
    private Vector2 _target;

    /// <summary>The smoothed pointer position, each axis from -1 to 1.</summary>
    private Vector2 _current;

    /// <summary>The view slope for the shader: tangent of the angle to the viewer along the width (x) and height (y).</summary>
    public Vector2 Tilt { get; private set; }

    /// <summary>Sets where the pointer is over the card. <br/><i>Call it with zero when the pointer leaves.</i></summary>
    /// <param name="normalized">0 in the middle, -1 and 1 at the edges; values outside are clamped.</param>
    public void SetPointer(Vector2 normalized)
    {
        // A card without a size gives NaN, which the smoothing would never lose again.
        if (float.IsNaN(normalized.x) || float.IsNaN(normalized.y))
        {
            normalized = Vector2.zero;
        }

        _target = new Vector2(Mathf.Clamp(normalized.x, -1f, 1f), Mathf.Clamp(normalized.y, -1f, 1f));
    }

    private void Awake()
    {
        _restRotation = transform.localRotation;
        if (_renderer != null)
        {
            _material = _renderer.material;
        }
    }

    private void Update()
    {
        if (_current == _target)
        {
            return;
        }

        // Unscaled, so that cards still move in a paused game.
        float blend = 1f - Mathf.Exp(-_sharpness * Time.unscaledDeltaTime);
        Vector2 next = Vector2.LerpUnclamped(_current, _target, blend);
        ApplyTilt((_target - next).sqrMagnitude < SettledSquare ? _target : next);
    }

    private void OnDisable()
    {
        _target = Vector2.zero;
        ApplyTilt(Vector2.zero);
    }

    private void OnDestroy()
    {
        // Renderer.material creates a copy that nobody else destroys.
        Destroy(_material);
    }

    /// <summary>Sets rotation, <see cref="Tilt"/> and the material.</summary>
    /// <param name="pointer">The smoothed pointer position, each axis from -1 to 1.</param>
    private void ApplyTilt(Vector2 pointer)
    {
        _current = pointer;
        Vector2 angles = new Vector2(pointer.y, -pointer.x) * _maxAngle;
        transform.localRotation = _restRotation * Quaternion.Euler(angles.x, angles.y, 0f);
        Tilt = new Vector2(Mathf.Tan(angles.y * Mathf.Deg2Rad), -Mathf.Tan(angles.x * Mathf.Deg2Rad));
        if (_material != null)
        {
            _material.SetVector(TiltId, Tilt);
        }
    }
}
