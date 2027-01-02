# Movement: acceleration, stopping, turning, weight, knockback, slopes, vehicles, physics objects

Open when a character, vehicle or prop moves under the player's control or is pushed, thrown or carried. Vertical motion: [jump](jump.md). Presses and buffers: [input response](input-response.md). Queries, `Rigidbody` and `CharacterController` calls: [physics](../coding/physics.md#moving-bodies).

## Choose the model first

| Model | Gives | For |
| --- | --- | --- |
| position set directly from input | exact, stiff, stops at once | grids, cursors, menus, exact placing |
| own velocity that moves toward the wanted one | every feel from tight to heavy, still predictable | nearly every player character |
| forces on a dynamic `Rigidbody` | collisions shape the motion, hard to control exactly | vehicles, balls, comedy, puzzles with physics |
| root motion | feet fit exactly, response depends on the clip | finishers, climbing, slow realistic characters |

The own velocity decides, the animation follows and never delays it ([animation](animation-motion.md)).

## Acceleration code: tune in seconds, not in m/s² (`CharacterController`, `Rigidbody`)

```csharp
[EditorTooltip("Top speed in m/s."), Min(0.1f)] [SerializeField] private float _speed = 6f;
[EditorTooltip("Seconds from standing to top speed."), Min(0.01f)] [SerializeField] private float _startTime = 0.1f;
[EditorTooltip("Seconds from top speed to standing after release."), Min(0.01f)] [SerializeField] private float _stopTime = 0.08f;
[EditorTooltip("Seconds from top speed to standing when pushing the other way."), Min(0.01f)] [SerializeField] private float _brakeTime = 0.06f;
[EditorTooltip("Seconds in which a surplus as large as the top speed runs out (after a dash, slope or boost)."), Min(0.01f)] [SerializeField] private float _surplusTime = 0.25f;    // at the start time every boost ends like a wall
[EditorTooltip("Share of this control that is left in the air."), Range(0f, 1f)] [SerializeField] private float _airControl = 0.65f;

// velocity: horizontal. wanted: stick direction in the world, length 0 to _speed
private Vector3 Steer(Vector3 velocity, Vector3 wanted, bool grounded, float dt)
{
    float seconds = wanted == Vector3.zero ? _stopTime
                  : Vector3.Dot(velocity, wanted) < 0f ? _brakeTime
                  : velocity.sqrMagnitude > _speed * _speed ? _surplusTime : _startTime;
    float control = grounded ? 1f : _airControl;
    return Vector3.MoveTowards(velocity, wanted, _speed / seconds * control * dt);
}
```
```csharp
// CharacterController, in Update: the mean of old and new speed keeps the way nearly equal at every frame rate
Vector3 next = Steer(_velocity, wanted, _grounded, dt);
Vector3 way = (_velocity + next) * (0.5f * dt);          // way.y: the jump page. One Move per frame
_velocity = next;

// dynamic Rigidbody, in FixedUpdate, dt = Time.fixedDeltaTime
Vector3 flat = _body.linearVelocity;
flat.y = 0f;
_body.AddForce(Steer(flat, wanted, _grounded, dt) - flat, ForceMode.VelocityChange);
```

- On a dynamic body add only the missing part, as above. `linearVelocity` set in every step deletes what collisions and explosions did ([rule](../coding/physics.md#moving-bodies)). Read `wanted` in `Update` and keep it in a field.
- On a moving platform a dynamic body steers against it and slides off: subtract the platform's velocity from `flat`.
- `_velocity` of a `CharacterController` does not know walls: at a hit take out the part that points into the wall (`OnControllerColliderHit`, `Vector3.ProjectOnPlane(_velocity, hit.normal)`), or a character with a long stop time sticks to it.

| Character | Start | Stop | Air control |
| --- | --- | --- | --- |
| precise platformer | 0.05 to 0.1 s | 0.05 to 0.1 s | 0.6 to 1 |
| third-person action | 0.1 to 0.2 s | 0.1 to 0.2 s | 0.3 to 0.5 |
| heavy character, mech | 0.3 to 0.5 s | 0.25 to 0.4 s | 0.1 to 0.2 |
| ice, hover, space craft | 0.5 to 3 s | 1 to 4 s | same as on the ground |

All [start]. One example, not a target: Celeste reaches its top speed (11 tiles per second) in 0.09 s, keeps 0.65 of that control in the air and brakes surplus speed at 0.4 of the normal rate. The way until standing is top speed × stop time / 2.

- `velocity *= 0.9f` per frame and `Lerp(v, target, 0.1f)` depend on the frame rate: [easing](easing.md).
- **Look for speeds nobody planned**: diagonal input (clamp the length to 1), switching left and right quickly, dash cancelled by a jump, tapping that is faster than holding.

## What words like floaty, heavy, tight mean

| The player says | Usual cause | Change |
| --- | --- | --- |
| floaty | long start and stop, long time in the air | shorter start; more gravity, above all in the fall ([jump](jump.md)) |
| slow to react | the first frames change too little | visible first step: some speed at once, lean, sound |
| slippery | stop much longer than start | shorter stop; if sliding is wanted, show it: skid pose, dust, sound |
| twitchy | full speed at once, straight stick curve | start of 0.05 s, [response curve](aim-selection.md) |
| stiff, robotic | no start, no stop | 0.05 to 0.1 s, lean, settle after the stop |
| weightless | the body does not react to turns, stops, landings | plant a foot, lean, settle by [animation](animation-motion.md); then sound |

- **Heavy is not late.** The first frame after the input already moves; the slowness lies in the ramp, the turn and the body. Where the game needs quick control, keep the velocity crisp and put the weight into pose, sound and dust.
- None of these is wrong in itself. Keep a heavy or stiff character if the game wants it; do not make everything tight unasked.

## Turning around and reversal

- From standing the character faces the new direction at once. While running, turning costs something: with the code above a turn of 90 degrees passes through 71 % of the speed (calculated). To keep the speed in curves use `Vector3.RotateTowards`, which limits direction and length separately.
- Characters with momentum, more than about 90 degrees at running speed: plant, short slide, push off as a state of its own, 0.1 to 0.15 s [start]; jump and dash cut it at once. In precise platformers and shooters turn at once: [reversal](../game-feel-recipes/dash-roll-sprint.md).

## Air, dash, roll, slide, climb, swing

- In the air keep the take-off speed and lower only the ability to change it. Less air control never means a slower jump.
- Dash: fix distance and time, compute the speed; the last step covers only the way that is left, or the length changes with the frame rate. Gravity off until a planned speed at the end [start]. Values: [dash, roll, sprint](../game-feel-recipes/dash-roll-sprint.md).
- Wall jump and ledges count from a small distance (in Celeste 2 to 3 pixels at tiles of 8). A dash that clips an edge is lifted onto it.
- Climbing, swinging, grabbing may be fixed animations. They feel right with slow turning points, a clear exit, and a direction that is held before the exit frame and counts at it.

## Slopes, walls, corners

- **Slide along walls almost without friction**, or brushing one ends the run. Dynamic body: a `PhysicsMaterial` with friction 0 and Friction Combine Minimum on its collider, braking by the code above. `CharacterController` slides by itself [engine].
- Move along the slope (`Vector3.ProjectOnPlane(velocity, normal)`, then the old length). If only the horizontal speed is kept, the character is 1.41 times as fast on 45 degrees (calculated).
- Downhill the character hops unless it is pressed down: at least speed × tan(slope), 3.5 m/s at 6 m/s and 30 degrees (calculated). Only while grounded and not jumping: [code](jump.md#apply-the-jump-charactercontroller-rigidbody-rigidbody2dslide).
- Too steep: slow down first, then slide back. This also makes a softer border than an invisible wall.

## Knockback and other pushes

- **Knockback is a rule, not polish**: it changes reach, ledges and safety. Do not add it unasked; a flinch, a flash and a sound show the hit as well.
- Keep it as a second velocity that is added and runs out, 0.1 to 0.3 s [start]: `Steer` brakes away what is written into the movement velocity within the stop time. On a dynamic body: one impulse, and less control for that time.
- Direction: away from the source, flattened; with a small upward part if the ground would stop it. Several hits: the strongest, not the sum [start]. Leave the player a part of the control (0.3 [start]), and all of it for light hits.

## Vehicles

- Steering by stick: outer range much stronger than the inner one ([response curve](aim-selection.md)).
- Arcade car: a ray per wheel as suspension with damping (without it the car rocks itself into the air), more grip sideways than forward, and an engine speed apart from the road speed, so that wheels spin and grip can break. Extra gravity for the car; a shifted center of mass makes it stable on the road and odd when it tumbles in the air.
- Space and hover craft: exact rotation with loose thrust. If both are loose, control is gone.

## Props that physics moves: push, carry, throw

- Heavy is shown by slow starting, little bounce, low sound, dust and the pose of the one who pushes, not by falling faster. Contacts below 2 m/s do not bounce at all: `Physics.bounceThreshold` [engine].
- **Carried object**: it trails the hand instead of sticking to it. In VR visible lag was understood as weight and liked [study, abstract]; on a screen it is practice. It starts to move in the same frame.

```csharp
// FixedUpdate, gravity of the held body off. _follow 20 = light, 8 = heavy; _maxChange 5 m/s per step [start]
Vector3 wanted = (hand - held.position) * _follow;
held.AddForce(Vector3.ClampMagnitude(wanted - held.linearVelocity, _maxChange), ForceMode.VelocityChange);
```

  At 2 m/s the object stays 0.06 m (20) or 0.21 m (8) behind the hand (calculated, step of 0.02 s). Aim and turning may slow down a little while carrying, never with a delay.
- `Interpolate` for the player's body and what the camera looks at closely; off for the rest [engine]. Strength of sound and dust from `Collision.impulse`.

## Speed and space

- **Speed is seen only against near things.** Before raising the value: ground detail, posts, grass, a camera that is lower and closer, a wider field of view that players can switch off ([camera](camera.md)). The ratio of running to walking counts, not the value. Motion blur did not raise felt speed in the one racing game tested (68 people, 30 frames per second) [study].
- Faster movement needs wider spaces. After each change of speed, turn rate or size play the levels again.

## Tune and check

1. Measure in character heights or tiles and in seconds: start, stop, turn, jump height, jump length. Compare with a reference game in the same units.
2. One test level with every slope, step, gap and wall that the level artists may build, and the real camera, come before the first judgement of a speed; effects come last.
3. At 30 and 144 frames per second and in slow motion the same distance. Recording: [check](check-feel.md).

Sources: Swink, Game Feel, chapters 7, 8, 12, 13, 15, 16 and 19; Celeste player code, https://github.com/NoelFB/Celeste/blob/master/Source/Player/Player.cs; Rosen, An Indie Approach to Procedural Animation, GDC 2014, https://gdcvault.com/play/1020049/Animation-Bootcamp-An-Indie-Approach; Sharan et al., Simulated motion blur does not improve player experience in racing game, 2013, https://people.csail.mit.edu/lavanya/PDF/sharanetal13_MIG.pdf; Rietzler et al., 2018, https://doi.org/10.1145/3173574.3173702 (abstract); Unity Manual, https://docs.unity3d.com/6000.7/Documentation/Manual/class-CharacterController.html.
