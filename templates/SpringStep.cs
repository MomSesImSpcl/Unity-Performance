// A damped spring for values that swing: recoil, a button that pops, squash and stretch, jelly, camera lean, a landing dip.
// The step is the exact solution of the spring for one frame, so the move is the same at every frame rate and never runs away.
//
//   private float _scale = 1f, _scaleSpeed;
//
//   public void Pop() => _scaleSpeed += SpringStep.KickSpeed(peak: 0.2f, hertz: 4f, damping: 0.4f);   // add, so that hits in a row add up
//
//   private void Update()
//   {
//       var step = new SpringStep(hertz: 4f, damping: 0.4f, Time.deltaTime);    // once per frame and setting, for every value with that setting
//       step.Step(ref _scale, ref _scaleSpeed, target: 1f);
//       transform.localScale = new Vector3(_scale, _scale, 1f);
//   }
//
// Keep value and speed in fields. Never read them back from the Transform.
// It holds four floats and nothing else, so it also works in Burst jobs.
using UnityEngine;

/// <summary>Exact motion of a damped spring over one frame. Build it once per frame and setting, use it for every value with that setting: the constructor holds the expensive functions, <c>Step</c> is four multiplications. <br/>
/// The target counts as fixed during the frame. <i>A value, speed or target that is not a number stays in the spring for good.</i></summary>
public readonly struct SpringStep
{
    /// <summary>How much of the distance to the target is left after the frame.</summary>
    private readonly float _xx;

    /// <summary>Distance that the speed adds during the frame, in seconds.</summary>
    private readonly float _xv;

    /// <summary>Speed that the distance adds during the frame, per second.</summary>
    private readonly float _vx;

    /// <summary>How much of the speed is left after the frame.</summary>
    private readonly float _vv;

    /// <summary>Solves the spring for one frame.</summary>
    /// <param name="hertz">Swings per second without damping. At 0 or less nothing changes.</param>
    /// <param name="damping">0 or more. Below 1 it swings past the target, 1 is the fastest way without a swing, above 1 it creeps.</param>
    /// <param name="deltaTime">Seconds of the frame, of any length. At 0, or if it is not a number, nothing changes.</param>
    public SpringStep(float hertz, float damping, float deltaTime)
    {
        float omega = 2f * Mathf.PI * hertz;
        float x = omega * deltaTime;
        if (!(x > 0f)) // time stands still, or NaN: change nothing
        {
            _xx = _vv = 1f;
            _xv = _vx = 0f;
            return;
        }

        float q = 1f - damping * damping;
        float r = Mathf.Sqrt(Mathf.Abs(q));
        float c;
        float s;
        if (r < 0.01f)
        {
            c = Mathf.Exp(-damping * x);
            s = c * x;
        }
        else if (q > 0f)
        {
            float decay = Mathf.Exp(-damping * x);
            c = decay * Mathf.Cos(r * x);
            s = decay * Mathf.Sin(r * x) / r;
        }
        else // two decays instead of cosh and sinh, which overflow after a long frame
        {
            float slow = Mathf.Exp((r - damping) * x);
            float fast = Mathf.Exp(-(r + damping) * x);
            c = 0.5f * (slow + fast);
            s = 0.5f * (slow - fast) / r;
        }
        _xx = c + damping * s;
        _xv = s / omega;
        _vx = -omega * s;
        _vv = c - damping * s;
    }

    /// <summary>Moves a number by one frame.</summary>
    /// <param name="value">The value.</param>
    /// <param name="speed">Its speed per second. Add to it for a kick.</param>
    /// <param name="target">Where the spring rests.</param>
    public void Step(ref float value, ref float speed, float target)
    {
        float offset = value - target;
        value = target + offset * _xx + speed * _xv;
        speed = offset * _vx + speed * _vv;
    }

    /// <summary>Moves a <see cref="Vector2"/> by one frame, each axis for itself.</summary>
    /// <param name="value">The value.</param>
    /// <param name="speed">Its speed per second. Add to it for a kick.</param>
    /// <param name="target">Where the spring rests.</param>
    public void Step(ref Vector2 value, ref Vector2 speed, Vector2 target)
    {
        Vector2 offset = value - target;
        value = target + offset * _xx + speed * _xv;
        speed = offset * _vx + speed * _vv;
    }

    /// <summary>Moves a <see cref="Vector3"/> by one frame, each axis for itself. For angles only as small offsets around zero, never <c>eulerAngles</c>: -5 reads back as 355.</summary>
    /// <param name="value">The value.</param>
    /// <param name="speed">Its speed per second. Add to it for a kick.</param>
    /// <param name="target">Where the spring rests.</param>
    public void Step(ref Vector3 value, ref Vector3 speed, Vector3 target)
    {
        Vector3 offset = value - target;
        value = target + offset * _xx + speed * _xv;
        speed = offset * _vx + speed * _vv;
    }

    /// <summary>Moves an angle by one frame, the short way round.</summary>
    /// <param name="degrees">The angle. Afterwards it lies near <paramref name="target"/>, so it can be below 0 or above 360.</param>
    /// <param name="speed">Its speed in degrees per second.</param>
    /// <param name="target">The angle where the spring rests, in degrees.</param>
    public void StepAngle(ref float degrees, ref float speed, float target)
    {
        degrees = target + Mathf.DeltaAngle(target, degrees);
        Step(ref degrees, ref speed, target);
    }

    /// <summary>Speed to add to a spring at rest so that it swings out to a peak and comes back.</summary>
    /// <param name="peak">How far it swings out, in the unit of the value.</param>
    /// <param name="hertz">As in the constructor.</param>
    /// <param name="damping">As in the constructor.</param>
    /// <returns>The speed per second.</returns>
    public static float KickSpeed(float peak, float hertz, float damping)
    {
        float q = 1f - damping * damping;
        float r = Mathf.Sqrt(Mathf.Abs(q));
        float time = r < 0.01f ? 1f : (q > 0f ? Mathf.Acos(damping) : Mathf.Log(damping + r)) / r;
        return peak * 2f * Mathf.PI * hertz * Mathf.Exp(damping * time);
    }

    /// <summary>Tells whether the spring is done. Then set the value exactly to the target, the speed to 0, and stop calculating. <br/>
    /// Both count: the speed alone is also 0 at the turning point.</summary>
    /// <param name="distance">Distance from the target. For a vector its <c>magnitude</c>.</param>
    /// <param name="speed">Speed per second. For a vector its <c>magnitude</c>.</param>
    /// <param name="hertz">As in the constructor.</param>
    /// <param name="smallest">The smallest distance that anyone can see.</param>
    /// <returns><see langword="true"/> when neither the distance nor the speed can move the value far again: at most 1.4 times <paramref name="smallest"/>, when both are just below their limit.</returns>
    public static bool IsAtRest(float distance, float speed, float hertz, float smallest) =>
        Mathf.Abs(distance) < smallest && Mathf.Abs(speed) < smallest * 2f * Mathf.PI * hertz;
}
