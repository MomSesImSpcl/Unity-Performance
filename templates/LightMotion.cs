using UnityEngine;

/// <summary>
/// Moves one lamp: flicker (fire, broken tube), a brightness curve (flash, pulse, alarm) and rotation (beacon). The parts multiply.
/// The <see cref="Light.intensity"/> set in the Inspector stays the average and comes back when the component is disabled.
/// </summary>
[RequireComponent(typeof(Light))]
public sealed class LightMotion : MonoBehaviour
{
    [SerializeField, Range(0f, 1f), Tooltip("Share of the brightness that flickers. Torch 0.15, candle 0.08, broken tube 0.6.")]
    float flicker = 0.15f;

    [SerializeField, Min(0f), Tooltip("Slow flickers per second; a faster one is added on top. Fire 2 to 4, broken tube 8.")]
    float speed = 3f;

    [SerializeField, Min(0f), Tooltip("Meters the flame wanders, which makes its shadows move. Torch 0.02. 0 when the shadows shake too much.")]
    float sway = 0f;

    [SerializeField, Tooltip("Brightness over one pass, 1 = the intensity of the light. Both axes run from 0 to 1.")]
    AnimationCurve curve = AnimationCurve.Constant(0f, 1f, 1f);

    [SerializeField, Min(0.01f), Tooltip("Length of one pass of the curve.")]
    float seconds = 1f;

    [SerializeField, Tooltip("Off: the light is dark until Play is called, then runs the curve once.")]
    bool loop = true;

    [SerializeField, Tooltip("Degrees per second around the world's up axis. Beacon 180.")]
    float turn = 0f;

    /// <summary>The lamp that is moved.</summary>
    Light lamp;

    /// <summary>Brightness from the Inspector.</summary>
    float intensity;

    /// <summary>Resting place of the flame.</summary>
    Vector3 place;

    /// <summary>Shifts the noise, so that neighboring lamps do not flicker together.</summary>
    float seed;

    /// <summary>Time since the start of the curve, in seconds.</summary>
    float time;

    /// <summary>Starts the curve again, for example for the next lightning strike.</summary>
    public void Play() => time = 0f;

    /// <summary>Remembers the values from the Inspector.</summary>
    void OnEnable()
    {
        lamp = GetComponent<Light>();
        intensity = lamp.intensity;
        place = transform.localPosition;
        seed = Random.value * 100f;
        time = loop ? 0f : seconds;
    }

    /// <summary>Gives the values from the Inspector back.</summary>
    void OnDisable()
    {
        lamp.intensity = intensity;
        transform.localPosition = place;
    }

    /// <summary>Sets brightness, place and direction of this frame.</summary>
    void Update()
    {
        time += Time.deltaTime;
        float pass = loop ? Mathf.Repeat(time / seconds, 1f) : time / seconds;
        float level = pass < 1f ? curve.Evaluate(pass) : 0f;
        float t = Time.time * speed;
        float noise = 0.7f * Mathf.PerlinNoise1D(seed + t) + 0.3f * Mathf.PerlinNoise1D(seed + 50f + t * 2.7f);
        lamp.intensity = Mathf.Max(0f, intensity * level * (1f + flicker * (noise * 2f - 1f)));
        if (sway > 0f) transform.localPosition = place + new Vector3(Mathf.PerlinNoise1D(seed + 20f + t) - 0.5f, 0f, Mathf.PerlinNoise1D(seed + 30f + t) - 0.5f) * (2f * sway);
        if (turn != 0f) transform.Rotate(0f, turn * Time.deltaTime, 0f, Space.World);
    }
}
