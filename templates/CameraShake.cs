// Camera shake that several sources feed, without Cinemachine. All sources add to one number between 0 and 1 that falls by itself.
//
//   Rig (follows the player)  >  Shake (this component, position and rotation zero)  >  Camera
//
//   shake.Add(0.3f);                                        // clear hit; 0.5 to 0.7 heavy hit, 1 explosion beside the player
//   shake.Add(0.15f, ceiling: 0.4f);                        // automatic fire: a row of small events never climbs to the full shake
//   shake.AddAt(explosion, range: 25f, amount: 1f);         // weaker with the distance
//   shake.Clear();                                          // camera cut, teleport, respawn
//   shake.Strength = settings.Shake;                        // player option from 0 to 1, because shake makes some players sick
//
// It runs on unscaled time, so it goes on during a hit stop. Pause menu: enabled = false when it opens, true when it closes.
// 3D: turn, do not move, because moving pushes the camera into walls. 2D: offset (0.3, 0.3, 0) at orthographic size 5, and only the roll of 2 degrees.
using UnityEngine;

/// <summary>Shakes the camera below it. Sits on an empty child between the camera rig and the camera; its rest pose is zero. <br/>
/// The strength is the square of the number that the sources add to, so small hits stay small and several in a row grow. The whole pose is written each frame and never read back, so nothing can drift.</summary>
public sealed class CameraShake : MonoBehaviour
{
    /// <summary>Largest turn per axis.</summary>
    [Tooltip("Largest turn per axis in degrees: up and down, sideways, roll. With a crosshair only roll (0, 0, 3): it leaves the middle of the picture where it is.")]
    [SerializeField] private Vector3 _maxAngles = new Vector3(2f, 2f, 3f);

    /// <summary>Largest move per axis.</summary>
    [Tooltip("Largest move per axis in units. Keep it at zero in 3D, or the camera goes into walls. 2D: 0.3, 0.3, 0 at orthographic size 5.")]
    [SerializeField] private Vector3 _maxOffset = Vector3.zero;

    /// <summary>How fast the shake ends.</summary>
    [Tooltip("How much of the shake goes away per second; the full shake is 1.")]
    [SerializeField] private float _fallPerSecond = 1.2f;

    /// <summary>How fast the picture trembles.</summary>
    [Tooltip("Roughly the changes per second. Keep it under a third of the frame rate: 18 for 60 fps, 10 for 30 fps.")]
    [SerializeField] private float _noiseSpeed = 18f;

    /// <summary>The number that all sources add to, from 0 to 1.</summary>
    private float _shake;

    /// <summary>Place in the noise. It only moves on while something shakes.</summary>
    private float _clock;

    /// <summary>Player option from 0 to 1: 0 switches the shake off.</summary>
    public float Strength { get; set; } = 1f;

    /// <summary>Adds a shake. It never makes a running one weaker.</summary>
    /// <param name="amount">0.3 clear hit, 0.5 to 0.7 heavy hit, 1 explosion beside the player.</param>
    /// <param name="ceiling">This kind of event alone never shakes more than this. Other events still go above it.</param>
    public void Add(float amount, float ceiling = 1f)
    {
        _shake = Mathf.Max(_shake, Mathf.Min(_shake + amount, Mathf.Min(ceiling, 1f)));
        enabled = true;
    }

    /// <summary>Adds a shake that gets weaker with the square of the closeness to this camera.</summary>
    /// <param name="source">Where it happens, in the world.</param>
    /// <param name="range">From this distance on nothing shakes.</param>
    /// <param name="amount">The shake at distance 0, see <see cref="Add"/>.</param>
    /// <param name="ceiling">See <see cref="Add"/>.</param>
    public void AddAt(Vector3 source, float range, float amount, float ceiling = 1f)
    {
        float near = 1f - Vector3.Distance(source, transform.position) / range;
        if (near > 0f) Add(amount * near * near, ceiling);
    }

    /// <summary>Ends the shake, for a camera cut, teleport or respawn. The next <see cref="LateUpdate"/> writes the rest pose.</summary>
    public void Clear() => _shake = 0f;

    /// <summary>Writes the pose of this frame, and switches the component off once it is at rest.</summary>
    private void LateUpdate()
    {
        float seconds = Mathf.Min(Time.unscaledDeltaTime, 1f / 30f); // goes on during a hit stop
        _shake = Mathf.Max(0f, _shake - _fallPerSecond * seconds);
        _clock += _noiseSpeed * seconds;
        float power = _shake * _shake * Strength;
        transform.SetLocalPositionAndRotation(
            Vector3.Scale(_maxOffset, Noise(10.5f)) * power,
            Quaternion.Euler(Vector3.Scale(_maxAngles, Noise(0.5f)) * power));
        if (_shake == 0f) enabled = false; // the pose just written is exactly the rest pose
    }

    /// <summary>Smooth noise for three axes. Each has a row of its own, or the camera moves along one line.</summary>
    /// <param name="row">The first row. Not a whole number: Perlin noise is constant there.</param>
    /// <returns>About -1 to 1 per axis.</returns>
    private Vector3 Noise(float row) => new Vector3(Mathf.PerlinNoise(_clock, row), Mathf.PerlinNoise(_clock, row + 1f), Mathf.PerlinNoise(_clock, row + 2f)) * 2f - Vector3.one;
}
