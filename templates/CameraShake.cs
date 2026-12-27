using UnityEngine;

/// <summary>
/// Shakes and kicks a camera without Cinemachine. Put it on the camera, and the camera below the object that follows the player:
/// this component owns the local pose of the camera, so following, aiming and rays that use the parent never see the shake.<br/>
/// One value from 0 to 1 (<see cref="Add"/>) drives the shake; it adds up, never passes 1 and falls back by itself.
/// </summary>
public sealed class CameraShake : MonoBehaviour
{
    [SerializeField, Tooltip("Largest pitch, yaw and roll in degrees. With a crosshair keep pitch and yaw under 0.5. 2D: only roll.")]
    Vector3 maxAngles = new Vector3(1f, 1f, 1.5f);

    [SerializeField, Tooltip("Largest shift in meters. In 3D it can push the camera into walls: keep it small or 0. 2D: about 2 % of the view height.")]
    Vector2 maxShift = new Vector2(0.05f, 0.05f);

    [SerializeField, Min(0.1f), Tooltip("Swings per second. Low feels heavy (8), high feels sharp (20).")]
    float frequency = 14f;

    [SerializeField, Min(0.1f), Tooltip("How much of the 0 to 1 value is lost per second.")]
    float recovery = 1.6f;

    [SerializeField, Min(0.01f), Tooltip("Seconds until a kick has mostly returned.")]
    float kickReturn = 0.18f;

    [SerializeField, Range(0f, 1f), Tooltip("Player option: 0 switches shake and kicks off.")]
    float strength = 1f;

    /// <summary>Pose of the camera without any effect.</summary>
    Vector3 _restPosition;

    /// <inheritdoc cref="_restPosition"/>
    Quaternion _restRotation;

    /// <summary>Current shake, 0 to 1. The visible shake is its square, so small hits stay small.</summary>
    float _shake;

    /// <summary>Current kick in degrees and its speed in degrees per second.</summary>
    Vector3 _kick, _kickSpeed;

    /// <summary>Moves through the noise.</summary>
    float _time;

    /// <summary>True while the camera is away from its rest pose.</summary>
    bool _moved;

    /// <summary>Player option from 0 (off) to 1.</summary>
    public float Strength { get => strength; set => strength = Mathf.Clamp01(value); }

    /// <summary>Adds shake. Repeated small events stop at their own ceiling instead of growing into a large one.</summary>
    /// <param name="amount">0.2 light, 0.4 heavy, 0.7 explosion close by. Scale it with distance before the call.</param>
    /// <param name="ceiling">This kind of event never lifts the shake above this value.</param>
    public void Add(float amount, float ceiling = 1f) =>
        _shake = Mathf.Max(_shake, Mathf.Min(_shake + Mathf.Max(0f, amount), Mathf.Clamp01(ceiling)));

    /// <summary>Pushes the view in one direction and lets it return without swinging over: recoil, landing, a hit from one side.</summary>
    /// <param name="degrees">Pitch, yaw and roll that the kick adds. Up is a negative pitch.</param>
    /// <param name="limit">Kicks never add up to more than this many degrees.</param>
    public void Kick(Vector3 degrees, float limit = 4f) => _kick = Vector3.ClampMagnitude(_kick + degrees, limit);

    /// <summary>Ends all effects at once: teleport, cut, death, new scene.</summary>
    public void Clear()
    {
        _shake = 0f;
        _kick = _kickSpeed = Vector3.zero;
        Rest();
    }

    /// <summary>Remembers the rest pose.</summary>
    void OnEnable()
    {
        _restPosition = transform.localPosition;
        _restRotation = transform.localRotation;
    }

    /// <summary>Gives the rest pose back.</summary>
    void OnDisable() => Clear();

    /// <summary>Moves the camera after the gameplay of this frame. A paused game (<see cref="Time.timeScale"/> 0) freezes the effect.</summary>
    void LateUpdate()
    {
        if (_shake <= 0f && _kick == Vector3.zero && _kickSpeed == Vector3.zero)
        {
            if (_moved) Rest();
            return;
        }

        float dt = Time.deltaTime;
        _time += dt * frequency;
        _shake = Mathf.Max(0f, _shake - recovery * dt);
        ReturnKick(dt);

        float power = _shake * _shake * strength;
        Vector3 angles = _kick * strength + new Vector3(
            maxAngles.x * Noise(0) * power, maxAngles.y * Noise(1) * power, maxAngles.z * Noise(2) * power);
        var shift = new Vector3(maxShift.x * Noise(3) * power, maxShift.y * Noise(4) * power, 0f);
        transform.SetLocalPositionAndRotation(_restPosition + _restRotation * shift, _restRotation * Quaternion.Euler(angles));
        _moved = true;
    }

    /// <summary>Smooth noise from -1 to 1. It does not touch <see cref="Random"/>, so gameplay draws stay the same.</summary>
    /// <param name="row">Another row gives an independent value.</param>
    /// <returns>The noise at the current time.</returns>
    float Noise(int row) => Mathf.Clamp(Mathf.PerlinNoise(_time, row * 17.3f + 0.5f) * 2f - 1f, -1f, 1f);

    /// <summary>Critically damped return, solved exactly, so it looks the same at every frame rate.</summary>
    /// <param name="dt">Seconds since the last frame.</param>
    void ReturnKick(float dt)
    {
        float w = 4f / kickReturn, fade = Mathf.Exp(-w * dt);
        Vector3 push = _kickSpeed + _kick * w;
        _kick = (_kick + push * dt) * fade;
        _kickSpeed = (_kickSpeed - push * (w * dt)) * fade;
        if (_kick.sqrMagnitude < 1e-6f && _kickSpeed.sqrMagnitude < 1e-4f) _kick = _kickSpeed = Vector3.zero;
    }

    /// <summary>Puts the camera back into its rest pose.</summary>
    void Rest()
    {
        transform.SetLocalPositionAndRotation(_restPosition, _restRotation);
        _moved = false;
    }
}
