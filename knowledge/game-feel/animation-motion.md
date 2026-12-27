# Character animation in play: wind-up, blending, interruption, root motion, hit poses, idle

Open when an `Animator`, a clip or a pose from code belongs to somebody the player controls, fights or watches. States, layers and clips in the Editor: [Animator setup](../authoring/animation-animator-setup.md). CPU cost: [Animator cost](../animation/animator-cost.md). Unity 6.7.

## The player's character answers first, the animation follows

- **The rule starts at the input, not at a frame of the clip.** Movement, jump and the moment of the strike run on code timers; the clip shows them. Players of a platform game played worse and felt less control with the least responsive character, and did not notice better motion quality while playing; people who only watched did notice it [study, abstracts]. Judge animation with the controller in your hand, not from a video.
- **Wind-up of the player**: a move in the opposite direction of 0.04 to 0.12 s, visible in the first frame. That is enough to give the action a snap. One shipped action game cut the pull before a weapon returns to 0.1 s because players found the longer one slow. Longer only if waiting is the point (charged attack, heavy weapon), and then the charge shows from the first frame.
- **Weight comes after the action, not before it**: lean, planted foot, deep landing, slow recovery that can be left, low posture while carrying. A slow start makes the character heavy and the game sluggish.
- **Enemies work the other way round**: a long pull in the opposite direction, slower than the strike, then the strike in a few frames. The player reads the pull. Lengths and cues: [combat](combat.md).
- Large creatures move slowly for their size. A giant at normal speed looks like a small creature scaled up, whatever dust and shake you add.

## Contact, hit poses and held poses

- **Cut to the pose of a hit, block or catch, with no blend**; blend only on the way out. Zero blend time looks sharper and heavier at the contact.
- **Hold the strongest pose for 0.04 to 0.08 s** [start], in seconds and not in frames: one frame at 144 fps lasts 7 ms and nobody sees it. Stopping both characters for longer is [hit stop](hit-stop-time.md).
- **Build the reaction of the target before effects.** Particles and shake over a body that does not react only add noise.
- A target that must go on acting gets the flinch on an additive layer with a mask, so that walking or attacking continues. Additive clips need the same animated properties as the layers below [engine].
- Direction counts: at least front and back, better four directions, chosen from the hit direction.
- **A pose that must be read** (victory, reward, boss threat) stays 0.3 to 0.7 s and drifts slowly to a slightly stronger version. A frozen pose looks dead. Never lock the input for it.
- Check key poses as a black shape on white: weapon and hands beside the body, not in front of it.

## Interrupting: `CrossFadeInFixedTime`, Has Exit Time, Interruption Source

- Decide for every clip of the player until when it can be left, and by which input. Keep that in code or data next to the attack, not hidden in transition arrows. No study gives lengths for cancel windows; tune them.
- Input transitions: Has Exit Time off, or the answer waits for that point of the clip [engine].
- **While a transition runs, other transitions are ignored by default**: Interruption Source None lets only Any State transitions in [engine]. For blends that input may leave, choose Next State or Current State Then Next State.
- **From code**: `CrossFadeInFixedTime` takes seconds; `CrossFade` takes a share of the clip, so the same number blends long clips slowly [engine]. Call it in `Update` or earlier: the Animator updates after `Update` and before `LateUpdate`, so a call in `LateUpdate` shows one frame later [engine].
- Blend times [start]: 0 at contact; 0.03 to 0.08 s into an action of the player; 0.1 to 0.2 s back to walking; 0.2 to 0.3 s between calm poses.

```csharp
private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");
private static readonly int HitState = Animator.StringToHash("Base Layer.Hit");

[SerializeField, Range(0f, 0.2f), Tooltip("Blend into the attack, in seconds.")] private float _attackBlend = 0.05f;
[SerializeField, Range(0f, 0.5f), Tooltip("From input to strike, in seconds.")] private float _strikeDelay = 0.1f;

private void StartAttack()
{
    _strikeAt = Time.time + _strikeDelay;                             // the rule has its own clock
    _animator.CrossFadeInFixedTime(AttackState, _attackBlend, 0, 0f);
}

private void ShowHit() => _animator.Play(HitState, 0, 0f);            // no blend; 0f restarts the pose at a second hit
```

- An Animation Event may play a sound or dust. Damage does not hang on it: the manual does not say which events arrive during blends and long frames.
- The follow-through after the strike belongs on a layer or spring that new input may cut.

## Root motion or movement by code

- **Code moves the player** (in-place clips, Apply Root Motion off): speed, acceleration, jump and dash stay tunable and equal in every blend.
- **Root motion fits** where foot contact matters more than the answer: large enemies with committed attacks, finishing moves, climbing on fixed geometry, cutscenes.
- Mixed: `OnAnimatorMove` hands the movement to your script (`deltaPosition`, `deltaRotation`), which can scale and steer it. Then `applyRootMotion` has no effect. Switching `applyRootMotion` at run time initializes the Animator again [engine], so do not toggle it per attack. Import settings and Rigidbody: [Animator binding](../animation/animator-binding.md#root-motion-and-rigidbody-characters).

## Feet that do not slide: gait by distance

- Advance the step cycle by the distance on the ground, not by time: `phase += speed * deltaTime / strideLength`. Walk and run have different stride lengths; blend the length together with the pose, in the same phase.
- Reference: about 2 steps per second for a walk, 4 for a run, up to 6 for a very fast run [start]. Far away from that, change the stride or the speed.
- The body rises by a third to half of a head at most at the top of a run [start], and less the faster the steps are.
- Turn toward the real velocity, not toward the stick: along a wall the character then slides instead of running into it. Lean into the acceleration.
- Footstep sound and dust use the same phase: [environment](environment.md#footsteps-as-a-system).

## Parts that follow, arcs, idle life

- Body parts stop one after another: hips, then chest, head, arms, weapon, hair, cloth, each a few hundredths of a second later. Springs do this well and can be interrupted at any time: [springs](easing.md#springs).
- Limbs move on arcs: interpolate rotations, not the positions of hands. A straight path means power, so keep it for thrusts and short shots.
- A detail (blink, glance, sheath) goes before or after the big motion. Inside it nobody sees it.
- **Idle**: slow breathing, and eyes, then head, then chest turn to things that matter. A rare second idle after a random 8 to 20 s [start]. It must not move the feet away from the start pose of walking, and any input ends it in the same frame. In calm games this small life is worth more than large gestures.

## Squash and stretch on characters

- Cartoon and 2D: scale a visual child with its pivot at the feet, never the collider. Keep the volume: in 2D `x = 1 / y`, in 3D `x = z = 1 / Mathf.Sqrt(y)`.
- Start with 5 to 10 % for routine moves, 20 to 30 % for a high jump or fall [start]; landing in proportion to the fall speed. One pixel platformer goes to 0.6 x 1.4 on a jump and up to 1.6 x 0.4 on a landing, and returns at 1.75 per second.
- Realistic people bend knees and spine instead of being scaled. Metal, stone and coins stay rigid; timing and rebound show their force. Too much squash makes everything look like rubber.
- Do it in code: animated scale curves cost more than position and rotation ([curves](../animation/animator-cost.md#curves)).

## Stepped animation as a style

12 poses per second is a valid look. Position, camera and contact with moving ground still update every frame, or the character jitters against the background.

## Check

- Press attack during every blend and at every point of the recovery. Step through the frames: does something visible change in the frame of the input, and does the pose jump where it should not?
- Turn quickly, run along a wall, stop: do the feet slide?
- Look at the hit pose at 30 and at 144 fps.

## Open only if

- you build states, blend trees, masks or events in the Editor: [Animator setup](../authoring/animation-animator-setup.md)
- a character is bound to a ragdoll, or clips are added at run time: [Animator binding](../animation/animator-binding.md)
- many characters animate at once: [Animator cost](../animation/animator-cost.md), [character budget](../animation/skinned-character-budget.md)
- the character is a 2D rig or sprite sheet: [2D animation](../animation/2d-animation.md)

Sources: Normoyle, Jörg, 2014, https://doi.org/10.1145/2668064.2668087 and 2016, https://doi.org/10.1002/cav.1731 (abstracts); Rosen, Animation Bootcamp: An Indie Approach to Procedural Animation, GDC 2014, https://gdcvault.com/play/1020049/Animation-Bootcamp-An-Indie-Approach; Napoli, Recalling the Leviathan Axe, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Mattson, A Second Shot, GDC 2024 (notes), https://media.gdcvault.com/gdc2024/Slides/GDC+slide+presentations/Mattson_Derek_ASecondShot_Notes.pdf; Thorson, Berry, Celeste player code, https://github.com/NoelFB/Celeste; Thomas, Johnston, The Illusion of Life, chapter 3; Williams, The Animator's Survival Kit, chapters on timing, walks and anticipation; Swink, Game Feel, chapter 8; Unity Manual, https://docs.unity3d.com/6000.7/Documentation/Manual/class-Transition.html, https://docs.unity3d.com/6000.7/Documentation/Manual/execution-order.html.
