using UnityEngine;

/// <summary>
/// The only place that writes <see cref="Time.timeScale"/>: pause, slow motion and hit stop at the same time.<br/>
/// The scale is worked out from what is active now, never "saved and put back", so overlapping effects cannot leave a wrong value behind.<br/>
/// <b>Single player only.</b> In multiplayer stop the poses of the two fighters on each client instead, never the clock.
/// </summary>
public sealed class TimeControl : MonoBehaviour
{
    [SerializeField, Range(0f, 0.2f), Tooltip("Longest hit stop in seconds. Several hits in one frame do not add up.")]
    float longestStop = 0.12f;

    [SerializeField, Min(0f), Tooltip("Seconds of normal play that must follow a stop before the next one, so that fast hits do not turn into a slide show.")]
    float gap = 0.15f;

    /// <summary>True while a menu has paused the game.</summary>
    bool _paused;

    /// <summary>Speed of the current slow motion, 1 without one.</summary>
    float _slow = 1f;

    /// <summary>Real seconds left of slow motion, of the stop and of the gap after it.</summary>
    float _slowLeft, _stopLeft, _gapLeft;

    /// <summary>Player option from 0 (no hit stop) to 1.</summary>
    public float StopStrength { get; set; } = 1f;

    /// <summary>Pauses or continues. A running stop or slow motion waits and goes on afterwards.</summary>
    /// <param name="paused">True to pause.</param>
    public void SetPaused(bool paused)
    {
        _paused = paused;
        Apply();
    }

    /// <summary>Holds the game for a moment at contact. Ignored during the gap after the last stop; a longer request extends a running one.</summary>
    /// <param name="seconds">Real seconds: 0.03 to 0.05 light, 0.06 to 0.1 heavy.</param>
    public void Stop(float seconds)
    {
        if (_stopLeft <= 0f && _gapLeft > 0f) return;
        _stopLeft = Mathf.Max(_stopLeft, Mathf.Min(seconds, longestStop) * StopStrength);
        Apply();
    }

    /// <summary>Slows the game down. The slowest of several requests wins, the longest time counts.</summary>
    /// <param name="scale">Speed, for example 0.3.</param>
    /// <param name="seconds">Real seconds.</param>
    public void SlowDown(float scale, float seconds)
    {
        _slow = _slowLeft > 0f ? Mathf.Min(_slow, scale) : scale;
        _slowLeft = Mathf.Max(_slowLeft, seconds);
        Apply();
    }

    /// <summary>Counts in real time and only while the game is not paused.</summary>
    void Update()
    {
        if (_paused) return;
        float dt = Time.unscaledDeltaTime;
        if (_stopLeft > 0f)
        {
            _stopLeft -= dt;
            if (_stopLeft <= 0f) _gapLeft = gap;
        }
        else
        {
            if (_gapLeft > 0f) _gapLeft -= dt;
            if (_slowLeft > 0f && (_slowLeft -= dt) <= 0f) _slow = 1f;
        }

        Apply();
    }

    /// <summary>Never leaves a scene with a changed clock.</summary>
    void OnDisable()
    {
        _paused = false;
        _slow = 1f;
        _slowLeft = _stopLeft = _gapLeft = 0f;
        Time.timeScale = 1f;
    }

    /// <summary>Sets the scale that follows from everything that is active.</summary>
    void Apply()
    {
        float scale = _paused || _stopLeft > 0f ? 0f : _slow;
        if (Time.timeScale != scale) Time.timeScale = scale;
    }
}
