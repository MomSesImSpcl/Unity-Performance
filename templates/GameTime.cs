// The only class that writes Time.timeScale. Hit stops, slow motion and the pause menu ask here, so none of them can undo another.
// Put it on one object that lives as long as the game runs.
//
//   time.HitStop(0.08f);                 // freeze for a moment; several hits at once freeze once
//   time.SlowMotion(0.3f, 1.5f);         // bullet time in real seconds; of several the slowest counts
//   time.IsPaused = true;                // pause menu: wins over both, and both go on afterwards
//   time.HitStopStrength = option;       // player option from 0 to 1. For decorative slow motion: SlowMotion(Mathf.Lerp(1f, scale, option), seconds)
//
// Time.timeScale works from the next frame on. At 0 Time.deltaTime is 0 (guard divisions by it), and FixedUpdate and WaitForSeconds do not run.
// Not for multiplayer or several players on one screen: there freeze only the picture of the two figures.
using System.Collections.Generic;
using UnityEngine;

/// <summary>Owns <see cref="Time.timeScale"/> and <see cref="Time.fixedDeltaTime"/>. Nothing else may write them while it is enabled; the fixed time step that it finds in <see cref="Awake"/> counts as the normal one.</summary>
public sealed class GameTime : MonoBehaviour
{
    /// <summary>A slow motion that runs.</summary>
    private struct Slow
    {
        /// <summary>Its time scale.</summary>
        public float Scale;

        /// <summary>Real seconds that are left.</summary>
        public float Left;
    }

    /// <summary>A longer frame counts as this many seconds, or a hitch in the frame of the hit would eat the whole freeze.</summary>
    private const float LongestFrame = 1f / 30f;

    /// <summary>Seconds of play after a hit stop in which only a longer one gets through.</summary>
    private const float Gap = 0.15f;

    /// <summary>All slow motions that run.</summary>
    private readonly List<Slow> _slows = new List<Slow>(8);

    /// <summary>Real seconds that are left of the hit stop.</summary>
    private float _freezeLeft;

    /// <summary>Real seconds that are left of the <see cref="Gap"/>.</summary>
    private float _gapLeft;

    /// <summary>Length of the hit stop that runs or ran last.</summary>
    private float _lastStop;

    /// <summary>The fixed time step at normal speed.</summary>
    private float _fixedStep;

    /// <summary>See <see cref="IsPaused"/>.</summary>
    private bool _isPaused;

    /// <summary>Whether the game is paused. A pause stops hit stops and slow motions too; they go on afterwards.</summary>
    public bool IsPaused
    {
        get => _isPaused;
        set
        {
            _isPaused = value;
            Apply();
        }
    }

    /// <summary>Player option from 0 to 1: 0 switches hit stops off.</summary>
    public float HitStopStrength { get; set; } = 1f;

    /// <summary>Freezes the game for a moment. Several hits at once freeze once: the longer rest counts, never the sum. Shortly after a stop only a longer one counts.</summary>
    /// <param name="seconds">Real seconds, before <see cref="HitStopStrength"/>.</param>
    public void HitStop(float seconds)
    {
        seconds *= HitStopStrength;
        if (_gapLeft > 0f && seconds <= _lastStop) return;
        _lastStop = _freezeLeft > 0f ? Mathf.Max(_lastStop, seconds) : seconds;
        _freezeLeft = Mathf.Max(_freezeLeft, seconds);
        _gapLeft = 0f;
        Apply();
    }

    /// <summary>Slows the game down. Of several slow motions the slowest counts, and each ends by itself.</summary>
    /// <param name="scale">0 to 1. At 0 the game stands still.</param>
    /// <param name="seconds">Real seconds. Hit stops and pauses do not count.</param>
    public void SlowMotion(float scale, float seconds)
    {
        _slows.Add(new Slow { Scale = scale, Left = seconds });
        Apply();
    }

    /// <summary>Keeps the normal fixed time step.</summary>
    private void Awake() => _fixedStep = Time.fixedDeltaTime;

    /// <summary>Lets the time of the hit stop run, otherwise that of the gap and of the slow motions.</summary>
    private void Update()
    {
        if (_isPaused) return;
        float seconds = Mathf.Min(Time.unscaledDeltaTime, LongestFrame); // a hitch must not eat the freeze
        if (_freezeLeft > 0f)
        {
            if (Time.deltaTime == 0f) _freezeLeft -= seconds; // not in the frame of the request: that one still moved
            if (_freezeLeft <= 0f) _gapLeft = Gap;
        }
        else
        {
            _gapLeft -= seconds;
            for (int i = _slows.Count - 1; i >= 0; i--)
            {
                Slow slow = _slows[i];
                slow.Left -= seconds;
                if (slow.Left > 0f) _slows[i] = slow;
                else _slows.RemoveAt(i);
            }
        }
        Apply();
    }

    /// <summary>Writes the time scale and the fixed time step if they have changed.</summary>
    private void Apply()
    {
        float scale = 1f;
        foreach (Slow slow in _slows) scale = Mathf.Min(scale, slow.Scale);
        float step = scale > 0f ? _fixedStep * scale : Time.fixedDeltaTime; // as many physics steps per real second in slow motion; a step of 0 is not valid
        if (_isPaused || _freezeLeft > 0f) scale = 0f;
        if (Time.timeScale != scale) Time.timeScale = scale;
        if (!Mathf.Approximately(Time.fixedDeltaTime, step)) Time.fixedDeltaTime = step;
    }

    /// <summary>Goes back to normal speed, because the time scale outlives scenes.</summary>
    private void OnDisable()
    {
        _slows.Clear();
        _freezeLeft = _gapLeft = 0f;
        _isPaused = false;
        Apply();
    }
}
