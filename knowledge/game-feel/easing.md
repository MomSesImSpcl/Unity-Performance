# Easing and smoothing: curves, durations, overshoot, springs, `SmoothDamp`, `Lerp` per frame

Open when a value moves over time: position, scale, color, camera, bar, volume. This page chooses the motion; loops, tween library and allocation: [tweens in code](../coding/tweens.md). Unity 6.7.

## Curve, smoothing, spring or straight line

| Case | Use |
| --- | --- |
| start and end are known, runs once | tween: duration and curve |
| the target moves or changes again and again (camera, aim, hover) | smoothing: `1 - exp(-k * dt)` or `SmoothDamp` |
| may be pushed again at any time and should swing (pop, recoil, wobble) | spring |
| follows a finger, mouse or stick | nothing in between: set the value directly |
| has a steady speed of its own: conveyor, projectile, patrol, fan, countdown, real loading progress | linear, `MoveTowards` |

Linear is right in the last case, because a curve there would show a speed that is not true. For everything that starts or stops in view, linear looks mechanical. Smoothing on direct input is felt as delay.

## Which curve for which moment

| Moment | Curve |
| --- | --- |
| answer to input, something appears or arrives | fast start, slow end (ease out) |
| something leaves for good | slow start, fast end (ease in) |
| moves from A to B and stays in view | slow at both ends (smoothstep) |
| stamp, blow, closing lid | ease in to a hard stop, then a small rebound |
| pulse that returns to rest | one arch, not two tweens |

- **Never ease in on an answer to input.** Of a 0.2 s move at 60 fps the first frame shows 23 % of the way with a cubic ease out, 1 % with a quadratic ease in; after three frames it is 58 % against 6 % (calculated).
- The power sets how hard the fast end is: top speed is 2, 3 and 5 times the average for power 2, 3 and 5 (calculated). Begin with 3 [start].
- "Ease in" means slow at the start in CSS and tween libraries, but slow into the pose for some animators. Say where it is slow.
- Shape `t`, not the value: one function serves position, scale and color, and parts with different curves arrive together.

```csharp
// t from 0 to 1, clamped by the caller; write the exact end value when t reaches 1
static float EaseOut(float t) { t = 1f - t; return 1f - t * t * t; }
static float EaseIn(float t) => t * t * t;
static float EaseInOut(float t) => t * t * (3f - 2f * t);
static float Arch(float t) => 4f * t * (1f - t);                                                // 0, 1, 0
static float EaseOutBack(float t, float s) { t -= 1f; return 1f + t * t * ((s + 1f) * t + s); } // s 1.17: 5 % too far, 1.7: 10 %, 2.6: 20 %
```

- **`Lerp` hides overshoot**: `Mathf.Lerp`, `Vector3.Lerp` and `Quaternion.Slerp` clamp `t` to 0..1 [engine]. With a back curve or a spring use `LerpUnclamped` and `SlerpUnclamped`.
- An `AnimationCurve` field instead of a formula when a designer tunes the shape. Curves of particles: [curves and gradients](../particle-authoring/curves-gradients.md).

## How long: size, distance, frequency

| Motion | Duration [start] |
| --- | --- |
| pressed, hover, selection | 0 to 0.1 s |
| small element, short way | 0.1 to 0.2 s |
| panel, card, door of a menu | 0.2 to 0.3 s |
| full screen | 0.3 to 0.4 s |
| rare reward, staged | 0.5 s and more, can be skipped |

- An application guideline gives 0.3 s as standard on phones, 0.225 s to enter, 0.195 s to leave, 0.375 s for full screen, 0.15 to 0.2 s on desktop, and calls more than 0.4 s slow. In a fight take less.
- **Leaving is shorter than arriving**: the player has already decided.
- **Often means short.** What runs a hundred times in a session gets half the time or no motion.
- A longer way gets a little more time, not in proportion. Things that fly over any distance get a cap: raise the speed so that the way never takes longer (one shipped game: 1.5 s for a returning weapon).
- The state changes at once and input stays open; the motion only shows it.
- Several items: 0.03 to 0.06 s apart, all within 0.3 s [start]. A small random delay per object keeps falling blocks from moving as one.

## Overshoot: where, and where not

- Fits arrivals and pops of small, playful things: 5 to 10 %, rarely 20 % [start].
- **Not for color, opacity, volume, or for health, money, progress and timers**: the value runs past the truth and comes back. One guideline lets position swing slightly (damping 0.9) and color and opacity never (damping 1).
- Not for text to read, for a value under the finger, against a visible edge, for the zoom of a camera, in serious or realistic styles, or for something that repeats many times a minute.
- Elastic and bounce curves draw attention to the motion itself. Keep them for rare, playful moments [taste].

## Smoothing that does not depend on the frame rate: `1 - exp(-k * dt)` instead of `Lerp(a, b, 0.1f)`

`x = Lerp(x, target, 0.1f)` once per frame covers 79 % of the way in 0.5 s at 30 fps, 96 % at 60 and 99.9 % at 144 (checked). `Lerp(x, target, k * dt)` is nearer but still differs, and jumps to the target in a long frame.

```csharp
x = Mathf.Lerp(x, target, 1f - Mathf.Exp(-_sharpness * Time.deltaTime));   // also Vector3.Lerp, Quaternion.Slerp
if (Mathf.Abs(target - x) < 0.001f) x = target;                           // otherwise it never arrives
```

- `_sharpness` (k) is per second: half of the way takes `0.69 / k`. 5 is soft, 10 to 15 quick, 25 nearly direct [start].
- Convert an old factor `w` that was tuned at 60 fps: `k = -60 * ln(1 - w)`; 0.1 gives 6.3, 0.2 gives 13.4, 0.5 gives 41.6.
- **Behind a steadily moving target it stays back by `speed / k`** (8 m/s and k 5: 1.6 m). `SmoothDamp` stays back by `speed * smoothTime`. If that is too far, shorten the smoothing at high speed.

**`Mathf.SmoothDamp`** also starts softly, so it suits cameras and calm followers more than answers to input.
- `smoothTime` is not the arrival time: after 1, 2 and 3 times `smoothTime`, 59, 91 and 98 % of the way are done (checked in 6000.7.1). For "there in 0.3 s" set 0.1 to 0.15.
- Skip the call while `deltaTime` is 0 (pause by `Time.timeScale = 0`): the manual warns that the velocity then becomes NaN for good. Our check in 6000.7.1f1 did not show it, but the test costs nothing.
- One velocity field per value; set it to zero after a teleport. Angles: `SmoothDampAngle`.

## Springs

A spring keeps its speed when the target changes or a new push comes, so it can be interrupted at any time. Frequency says how fast it is, damping how long it swings: 1 is the fastest return without swing, 0.5 passes the target once clearly, 0.25 wobbles.

| Job | Frequency [start] | Damping [start] | Too far (calculated) | Within 2 % after |
| --- | --- | --- | --- | --- |
| button or icon pop | 5 to 6 Hz | 0.5 to 0.6 | 16 to 9 % | 0.26 to 0.16 s |
| jelly, slime, soft sign | 3 to 4 Hz | 0.25 to 0.3 | 44 to 37 % | 0.75 to 0.45 s |
| recoil, weapon kick | 5 Hz | 0.6 to 0.7 | 9 to 5 % | 0.19 s |
| camera lean | 2 to 3 Hz | 0.6 to 0.8 | 9 to 2 % | 0.47 to 0.2 s |
| following without swing | 1 to 2 Hz | 1 | 0 | 0.93 to 0.46 s |

- A push (hit, shot, click) **adds speed** to the spring; it does not restart it. Limit the speed, or ten hits in a row throw it out of the picture.
- The step must be the exact solution or small fixed substeps. A plain `velocity += force * dt` once per frame changes its swing with the frame rate and explodes in long frames (checked: 5.5 Hz at 15 fps, 3.5 Hz at 10 fps).
- A spring has no fixed end: nothing waits for it. Set the rest value and stop when offset and speed are tiny.

## Interrupted tweens

- **Start from the current value, not from the planned start.** Stop the old tween of the same value first; two writers flicker.
- The end is the stored rest value, never "the scale I found when I started": otherwise every interruption leaves the button a little larger.
- Turning back half way: scale the time by the way that is left, or a short way takes the full time.
- A new tween begins with its own speed, so a break in a fast move shows as a kink. Where that happens all the time (hover in and out, a card let go in flight) take a spring or `SmoothDamp`.
- The same input several times: one motion to the newest target, no queue.
- Object disabled or back in the pool: rest value at once. Menus run on unscaled time.

## Check

- Run it at 30 and at 144 fps, and in a frame of 0.2 s: same path, no jump past the target?
- Trigger it ten times quickly and break it off at half: is the end value exactly the rest value?
- Film the first three frames after the input: can you see the motion?

Sources: Eiserloh, Fast and Funky 1D Nonlinear Transformations, GDC 2015, https://www.gdcvault.com/play/1022142/Math-for-Game-Programmers-Fast; Jonasson, Purho, Juice It or Lose It, 2012, https://www.gdcvault.com/play/1016487/juice-it-or-lose; Google, Material motion, https://m1.material.io/motion/duration-easing.html and https://github.com/material-components/material-components-android/blob/master/docs/theming/Motion.md; Napoli, Recalling the Leviathan Axe, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Williams, The Animator's Survival Kit, chapter on timing and spacing; Thomas, Johnston, The Illusion of Life, chapter 3; Tidwell, Brewer, Valencia, Designing Interfaces, chapter 3; Unity, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Mathf.SmoothDamp.html. "Checked" and "calculated": run with `Mathf` of Unity 6000.7.1f1 outside the Editor.
