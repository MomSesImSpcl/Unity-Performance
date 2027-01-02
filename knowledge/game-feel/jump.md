# Jump, fall and landing: jump height, gravity, variable height, coyote time, corner help, double jump

Open when a character jumps, falls or lands, in 2D or 3D. Buffer and coyote time in code: [input response](input-response.md#input-buffer-and-coyote-time-jump-buffer-grace-time). Horizontal motion: [movement](movement.md). Effects and values for one jump: [recipe](../game-feel-recipes/jump-landing.md).

## Set height and time to the top, compute gravity and launch speed

`gravity = 2 × height / time²` and `launch speed = 2 × height / time`, with `time` = seconds from take-off to the top.

| Height, time to the top | Gravity | Launch speed | Feels |
| --- | --- | --- | --- |
| 1.5 m with 9.81 m/s² | 9.81 m/s² | 5.4 m/s | 0.55 s up, 1.1 s in the air: floaty |
| 1.2 m, 0.30 s | 26.7 m/s² (2.7 times) | 8.0 m/s | short, quick |
| 2 m, 0.36 s | 30.9 m/s² (3.1 times) | 11.1 m/s | platformer |
| 2 m, 0.44 s | 20.7 m/s² (2.1 times) | 9.1 m/s | wide, soft |

(Calculated.) A jump that feels wrong in length: change the time and leave the height, because levels are built on the height.

- Give the character its own gravity. `Physics.gravity` would change every other object.
- **The height must not depend on the frame rate.** The usual loop "change speed, then move" loses launch speed × step / 2: a jump of 2 m reaches 1.82 m at 30 and 1.96 m at 144 frames per second. With the mean of old and new speed, as below, it is 2.00 m at both (calculated with this code). A dynamic `Rigidbody` or `Rigidbody2D` has the loss too (2 m became 1.90 m at the default 50 steps per second): add gravity × step / 2 to the launch speed, then both reach 2.00 m at 30, 50 and 100 steps per second [engine]. Linear damping must be 0.

## Jump code: variable height, soft top, fall gravity, terminal speed

```csharp
[Serializable]
public sealed class JumpMotion
{
    [EditorTooltip("Height of a full jump in metres."), Min(0.1f)] [SerializeField] private float _height = 2f;
    [EditorTooltip("Seconds from take-off to the top."), Min(0.05f)] [SerializeField] private float _timeToTop = 0.36f;
    [EditorTooltip("Height still gained after an early release, in metres."), Min(0f)] [SerializeField] private float _cutHeight = 0.3f;
    [EditorTooltip("Gravity while falling, times gravity while rising."), Range(1f, 3f)] [SerializeField] private float _fallGravity = 1.8f;
    [EditorTooltip("Gravity near the top while the button is held. 1 = off."), Range(0.3f, 1f)] [SerializeField] private float _topGravity = 1f;
    [EditorTooltip("Vertical speed that counts as near the top, as a share of launch speed."), Range(0f, 0.4f)] [SerializeField] private float _topRange = 0.15f;
    [EditorTooltip("Highest fall speed in m/s."), Min(1f)] [SerializeField] private float _maxFall = 18f;

    private bool _canCut;

    public float Speed { get; private set; }            // m/s, up is positive

    public void Jump()                                  // also after coyote time and for a double jump
    {
        Speed = 2f * _height / _timeToTop;
        _canCut = true;
    }

    public void Stop() => Speed = 0f;                   // floor or ceiling

    public float Step(float dt, bool held)              // vertical way of this step in metres
    {
        float gravity = 2f * _height / (_timeToTop * _timeToTop);
        if (_canCut && !held)
        {
            Speed = Mathf.Min(Speed, Mathf.Sqrt(2f * gravity * _cutHeight));
            _canCut = false;
        }
        bool nearTop = held && Mathf.Abs(Speed) < _topRange * 2f * _height / _timeToTop;
        float pull = nearTop ? gravity * _topGravity : Speed < 0f ? gravity * _fallGravity : gravity;
        float next = Mathf.Max(Speed - pull * dt, -_maxFall);
        float way = 0.5f * (Speed + next) * dt;
        Speed = next;
        return way;
    }
}
```

- **Early release**: cap the upward speed at one fixed small value, once, only while rising. Set to zero, the jump stops as if it hit a ceiling; without a cap even a tap jumps nearly full height. The shortest hop is the cut height plus what was gained before the release: with these values 0.8 to 1.0 m after 0.05 s, but only 0.3 m for a buffered press that is released before the jump starts (calculated). Choose the cut height so that this hop is of use.
- **Fall gravity** 1.5 to 2 times [start]. Twice the gravity gives 0.71 of the fall time and 1.41 of the landing speed (calculated).
- **Softer top** (`_topGravity` 0.5) for precise platformers: more time to aim the landing, only while the button is held, so that a tap stays short. It adds height: 2 % with a range of 0.15, 14 % with 0.38 (calculated).
- **Terminal speed**: without one long drops feel wrong, with a very low one the character seems to hang on a parachute. Start at 1.5 to 2 times the launch speed [start]. A faster fall on "down" is an action of its own.

## Apply the jump: CharacterController, Rigidbody, Rigidbody2D.Slide

```csharp
// CharacterController, in Update, after the press was read. way: horizontal way of this frame
if (dt <= 0f) return;                                         // pause, hit stop: Move(0) does not press down and can report "in the air"
way.y = _motion.Step(dt, _jumpAction.action.IsPressed());
if (_grounded && _motion.Speed <= 0f) way.y -= _groundPull * dt;     // m/s: top speed × tan(steepest slope)
CollisionFlags hit = _controller.Move(way);
_grounded = (hit & CollisionFlags.Below) != 0;
if (_grounded && _motion.Speed < 0f) _motion.Stop();                 // gravity does not pile up, a fall starts at 0
if ((hit & CollisionFlags.Above) != 0 && _motion.Speed > 0f) _motion.Stop();     // head bump
```

- One `Move` per frame, Min Move Distance 0, or small steps at high frame rates are dropped [engine]. It is not carried by a platform: add the platform's way of this frame.
- **2D, kinematic**: `Rigidbody2D.Slide` in `FixedUpdate` takes a velocity, so pass way / dt. Set `SlideMovement.gravity` to zero (default 0, -9.81) and `surfaceAnchor` to zero while rising (default: 1 unit down, which holds the character on the ground) [engine].
- **3D, kinematic**: `MovePosition` goes through walls and floors [engine]; without own shape casts take the `CharacterController`.
- **Dynamic `Rigidbody`** in `FixedUpdate`, Use Gravity off: launch and early release set the vertical part of `linearVelocity` once, gravity comes in every step from `AddForce(Vector3.down * pull, ForceMode.Acceleration)` with the `pull` of `Step`. Ceiling and floor then stop the body by themselves, and `linearVelocity` is not written in every step ([rule](../coding/physics.md#moving-bodies)).

## Two shipped games to compare with: Celeste, Super Mario Bros.

Values of these games, for their size, levels and difficulty; not right values for another one.

- Celeste (published code, tiles of 8 pixels): launch 13 tiles/s, kept up to 0.2 s while held; gravity 113 tiles/s², half of it near the top while held; fall speed at most 20 tiles/s, 30 when pressing down; coyote time 0.1 s.
- Super Mario Bros. (read from a rebuilt copy): 1.5 tiles for a tap, 5 for about 0.5 s of holding; gravity while falling about 3 times the rising one (Super Mario 64: about 2). Most platforms are 4 tiles up, below the highest jump, so that the character lands on the flat part of the arc.

Fix the jump first, then build levels, and keep one such distance between ledge and highest point everywhere.

## Forgiveness

- Coyote time and jump buffer: 0.1 s each [start], before you touch the arc: "the jump did not come" is a missing buffer.
- **Corner help**: only the corner of the head hits a ceiling: move the character sideways past it, at most half a tile (Celeste: 4 of 8 pixels), if there is room. Feet a little below the edge while moving toward it: lift onto it.
- Keep the challenge: the same help everywhere, and nothing wider where precision is the point of the room.
- 3D: a shadow or marker below the character shows the landing place; wide landing areas (Super Mario 64 rarely asks for less than about five character widths); long special jumps with a fixed length are easier to judge than variable ones.

## Double jump, air control

- **The air jump gets its own pose and its own sound in the frame of the press**, or nobody learns that it is used up: [values](../game-feel-recipes/jump-landing.md#double-jump-air-jump).
- **Replace the vertical speed, do not add to it**: at 10 m/s down an added 11 m/s gives nearly nothing (calculated).
- Coyote time counts as the ground jump. After it, the press uses the air jump.
- Decide what a press shortly before the landing does while an air jump is left: air jump at once, or wait for the ground if it comes within the buffer time.
- Air control: [movement](movement.md#air-dash-roll-slide-climb-swing).

## Landing strength: fall speed and height

- **Strength = fall speed just before `Stop()` / landing speed of a full jump** (launch speed × √fall gravity, 14.9 m/s with the values above), at most 1. Not from a second collision event, and not over the terminal speed: a routine jump would already land at 0.83. Below about 0.4, a fall of a sixth of the jump height [start]: nothing but a step sound, or every curb gets a landing.
- At the terminal speed all falls are equal, here from 2.9 m on (calculated). So tell a **long fall** by the height since the top of the arc, from about 2.5 jump heights [start].
- **A routine landing takes no control away.** Squash, dust and sound play over running. A buffered jump starts in the same step.
- A heavy landing with a lock is a rule (fall damage, stealth): only if the design has it, short, and with a roll as a way out: [recipe](../game-feel-recipes/jump-landing.md).
- The camera does not copy each jump: [follow](camera.md). Dust: [ground contact](../particle-recipes/ground-contact.md). Sound at contact, never earlier: [sound](sound.md).

## Edge cases that break jumps

| Case | Do |
| --- | --- |
| ground check still true in the first steps after take-off | allow a jump only while not rising: [code](input-response.md#input-buffer-and-coyote-time-jump-buffer-grace-time) |
| jump on a slope | set the vertical speed, do not use the normal of the ground |
| moving platform | add its velocity at take-off and keep it about 0.1 s [start] after it stopped; test "rising" relative to the platform |
| respawn, teleport, cutscene, `OnDisable` | `Stop()`, horizontal velocity 0, clear the input window, no landing effect |
| long frame | one frame of 150 ms cost success in hard jumps, 75 ms did not (31 people, one platformer) [study]: load and collect garbage elsewhere |

Check: a full press reaches the same height at 30 and 144 frames per second, a tap differs by one frame of rising at most; jump at the last pixel of a ledge, 0.1 s before landing, uphill, under a low ceiling, on a lift going up and down; open the pause menu while standing: no landing sound afterwards.

Sources: Swink, Game Feel, chapters 13 and 15; Celeste player code, https://github.com/NoelFB/Celeste/blob/master/Source/Player/Player.cs; Thorson, Celeste and Forgiveness, https://www.maddymakesgames.com/articles/celeste_and_forgiveness/; Tokey et al., Frametime Spikes in Platformer Games, 2026, https://web.cs.wpi.edu/~claypool/papers/spikes-fdg-26/paper.pdf; Unity, https://docs.unity3d.com/6000.7/Documentation/Manual/class-CharacterController.html, https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Rigidbody2D.Slide.html.
