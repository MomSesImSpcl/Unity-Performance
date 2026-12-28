# Springs in code: overshoot, recoil, wobble, bounce, squash and stretch, camera lean

Read this before you write a value that swings: weapon recoil, a button or icon that pops, squash and stretch, jelly, camera lean, a landing dip, a card that swings into its place. A damped spring keeps its speed when the target changes or a new hit arrives, so nothing snaps.

Spring, tween or `SmoothDamp`: [which one for which value](../game-feel/easing.md#curve-smoothing-spring-or-straight-line).

## Damped spring that is the same at every frame rate

The step below is the exact solution of the spring for one frame, not an approximation. One step of 0.2 s gives the same result as 2,000 steps of 0.0001 s. It cannot run away, whatever the frame time or the frequency is.

```csharp
using UnityEngine;

/// Exact motion of a damped spring over one frame. Build it once per frame and setting, use it for every value with that setting.
/// Damping below 1 swings past the target, 1 is the fastest way without a swing, above 1 creeps.
public readonly struct SpringStep
{
    private readonly float _xx, _xv, _vx, _vv;

    public SpringStep(float hertz, float damping, float deltaTime)
    {
        float omega = 2f * Mathf.PI * hertz, x = omega * deltaTime;
        if (!(x > 0f)) { _xx = _vv = 1f; _xv = _vx = 0f; return; }   // time stands still, or NaN: change nothing

        float q = 1f - damping * damping, r = Mathf.Sqrt(Mathf.Abs(q)), c, s;
        if (r < 0.01f) { c = Mathf.Exp(-damping * x); s = c * x; }
        else if (q > 0f)
        {
            float decay = Mathf.Exp(-damping * x);
            c = decay * Mathf.Cos(r * x); s = decay * Mathf.Sin(r * x) / r;
        }
        else   // two decays instead of cosh and sinh, which overflow after a long frame
        {
            float slow = Mathf.Exp((r - damping) * x), fast = Mathf.Exp(-(r + damping) * x);
            c = 0.5f * (slow + fast); s = 0.5f * (slow - fast) / r;
        }
        _xx = c + damping * s; _xv = s / omega;
        _vx = -omega * s;      _vv = c - damping * s;
    }

    public void Step(ref float value, ref float speed, float target)
    {
        float offset = value - target;
        value = target + offset * _xx + speed * _xv;
        speed = offset * _vx + speed * _vv;
    }

    public void Step(ref Vector2 value, ref Vector2 speed, Vector2 target)
    {
        Vector2 offset = value - target;
        value = target + offset * _xx + speed * _xv;
        speed = offset * _vx + speed * _vv;
    }

    public void Step(ref Vector3 value, ref Vector3 speed, Vector3 target)
    {
        Vector3 offset = value - target;
        value = target + offset * _xx + speed * _xv;
        speed = offset * _vx + speed * _vv;
    }

    /// Degrees, the short way round.
    public void StepAngle(ref float degrees, ref float speed, float target)
    {
        degrees = target + Mathf.DeltaAngle(target, degrees);
        Step(ref degrees, ref speed, target);
    }

    /// Speed to add to a spring at rest so that it swings out to peak and comes back.
    public static float KickSpeed(float peak, float hertz, float damping)
    {
        float q = 1f - damping * damping, r = Mathf.Sqrt(Mathf.Abs(q));
        float time = r < 0.01f ? 1f : (q > 0f ? Mathf.Acos(damping) : Mathf.Log(damping + r)) / r;
        return peak * 2f * Mathf.PI * hertz * Mathf.Exp(damping * time);
    }

    /// True when neither the distance nor the speed can move the value by more than smallest again.
    public static bool IsAtRest(float distance, float speed, float hertz, float smallest) =>
        Mathf.Abs(distance) < smallest && Mathf.Abs(speed) < smallest * 2f * Mathf.PI * hertz;
}
```

## One step per setting, and why not the short form

- **One `SpringStep` per frame and setting**, then `Step` for every value with that setting. The constructor holds `Exp`, `Sin` and `Cos`; `Step` is four multiplications. 1,000 values: 3.1 / 13 µs with one shared step, 25 / 53 µs with a step built for each value (IL2CPP / CoreCLR).
- **Do not use the short form** `speed += (-w * w * offset - 2 * d * w * speed) * dt; value += speed * dt;` for anything players compare. Its result depends on the frame rate: the same kick (6 Hz, damping 0.4) swings out to 0.23 at 60 fps, 0.33 at 144 fps and 0.36 at 240 fps; exact is 0.40. Smaller steps make it better, never equal.
- The short form also explodes when `w * dt` reaches `2 * (sqrt(d * d + 1) - d)`. More damping lowers that limit: with damping 1 it is 7.9 Hz at 60 fps and 4 Hz at 30 fps, with damping 0.4 it is 12.9 and 6.5 Hz.
- The target counts as fixed during one frame. A target that moves fast is followed one frame late.

## Recoil and other kicks: AddForce for a spring

A kick is a change of speed. Say how far it should swing out and let `KickSpeed` find the speed.

```csharp
using UnityEngine;

/// Weapon recoil on a child whose rest pose is zero: position and angles share one step per frame.
public sealed class RecoilKick : MonoBehaviour
{
    [SerializeField] private float _hertz = 5f, _damping = 0.6f, _backMeters = 0.06f, _upDegrees = 4f;
    private Vector3 _offset, _offsetSpeed, _angles, _anglesSpeed;

    public void Fire()
    {
        _offsetSpeed.z -= SpringStep.KickSpeed(_backMeters, _hertz, _damping);
        _anglesSpeed.x -= SpringStep.KickSpeed(_upDegrees, _hertz, _damping);
        enabled = true;
    }

    private void LateUpdate()
    {
        var step = new SpringStep(_hertz, _damping, Time.deltaTime);
        step.Step(ref _offset, ref _offsetSpeed, Vector3.zero);
        step.Step(ref _angles, ref _anglesSpeed, Vector3.zero);
        if (SpringStep.IsAtRest(_offset.magnitude, _offsetSpeed.magnitude, _hertz, 0.0005f) && SpringStep.IsAtRest(_angles.magnitude, _anglesSpeed.magnitude, _hertz, 0.02f))
        {
            _offset = _offsetSpeed = _angles = _anglesSpeed = Vector3.zero;
            enabled = false;
        }
        transform.SetLocalPositionAndRotation(_offset, Quaternion.Euler(_angles));
    }
}
```

## Rules for recoil, angles, squash and rest

- **Add to the speed**, do not set it: hits in a row then add up. For automatic fire, where the sum gets too large, clamp the offset after the step.
- **At rest means distance and speed.** A test of the speed alone ends the spring at its turning point, or at once when a target was set while the game was frozen. Then set the target exactly and switch the component off.
- **Keep the state in fields and write `rest pose + value`.** Never read the position, scale or angles back from the Transform.
- **Angles**: spring small offsets around zero and write `rest * Quaternion.Euler(angles)`, as above. For one angle with a target of its own use `StepAngle`; it goes the short way over 360. Do not spring `eulerAngles`: -5 reads back as 355.
- **Squash and stretch**: spring one number `s` around 1, keep it at 0.2 or more, and scale the other two axes by `1 / Mathf.Sqrt(s)`, so the volume stays. Multiply with the object's own scale.
- **A target from a division or from outside** must be a finite number. One NaN stays in the spring for good.
- `Time.deltaTime` for objects of the game, `Time.unscaledDeltaTime` for menus. With a frame time of 0 the step changes nothing.

## Start values: frequency and damping

Damping alone sets how far a move swings past its target: 0.2: 53 %, 0.3: 37 %, 0.4: 25 %, 0.5: 16 %, 0.6: 9 %, 0.7: 5 %, 0.8: 2 %. It is at rest (2 %) after about `0.62 / (damping * hertz)` seconds with damping up to 0.8, and `0.93 / hertz` with 1. Above 1 it takes longer again.

Frequency and damping per job: [start values](../game-feel/easing.md#springs). Peak of the kick to begin with: button or icon pop 0.15 to 0.25 (scale), jelly or squash 0.2 to 0.3 (scale), weapon recoil 0.04 to 0.1 m, tilt of weapon or head 2 to 6 degrees, camera lean 1 to 3 degrees, landing dip 0.05 to 0.15 m.

## Many springs at once

Hold value, speed and target in arrays and run one loop per setting. `SpringStep` holds four floats and works in Burst jobs as it is: 1,000 values took 0.48 / 0.58 µs in a Burst job, 3.1 / 13 µs in plain C# (IL2CPP / CoreCLR). Leave springs at rest out of the loop.
