# Character animation in play: wind-up, blending, interruption, root motion, hit poses, idle

Open when an `Animator`, a clip or a pose from code belongs to somebody the player controls, fights or watches. States, layers and clips in the Editor: [Animator setup](../authoring/animation-animator-setup.md). CPU cost: [Animator cost](../animation/animator-cost.md). Unity 6.7.

## The player's character answers first, the animation follows

- **The rule starts at the input, not at a frame of the clip.** Movement, jump and the moment of the strike run on code timers; the clip shows them. In a platform game the least responsive character lowered performance and the feeling of control, and players did not notice better motion quality while playing; people who only watched did [study, abstracts]. Judge animation with the controller in your hand, not from a video. Slow, easy games can afford heavier animation: added delay hurt mostly when the task was hard [study, abstract].
- **Wind-up of the player**: a move in the opposite direction of 0.04 to 0.12 s [start], visible in the frame of the input. That is enough for a snap. One shipped action game cut the pull before a weapon returns to 0.1 s because players found the longer one slow. Longer only where waiting is the price, as in heavy and charged attacks: [lengths](combat.md).
- **Weight comes after the action, not before it**: lean, planted foot, deep landing, slow recovery that can be left, low posture while carrying. A slow start makes the character heavy and the game sluggish.
- **Enemies work the other way round**: a long pull in the opposite direction, slower than the strike, then a fast strike. The player reads the pull: [telegraphs](combat.md).
- Large creatures move slowly for their size. A giant at normal speed looks like a small creature scaled up, whatever dust and shake you add.

## Contact, hit poses and held poses

- **Cut to the pose of a hit, block or catch, with no blend**: it looks sharper and heavier. Blend only on the way out.
- **Hold that pose for 0.04 to 0.08 s** [start], in seconds and not in frames: one frame at 144 fps lasts 7 ms, too short to see. Stopping both characters for longer is [hit stop](hit-stop-time.md).
- **Build the reaction of the target before effects**, chosen by the direction of the hit: at least front and back, better four.
- A target that must go on acting gets the flinch on an additive layer with a mask, so that walking or attacking continues. Additive clips need the same animated properties as the layers below [engine].
- **A pose that must be read** (victory, reward, boss threat) stays 0.3 to 0.7 s [start] and drifts slowly to a slightly stronger version; a frozen pose looks dead. Never lock the input for it.
- Check key poses as a black shape on white: weapon and hands beside the body, not in front of it.

## Interrupting: `CrossFadeInFixedTime`, Has Exit Time, Interruption Source

- Decide for every clip of the player until when it can be left, and by which input. Keep that in code or data next to the attack, not hidden in transition arrows. No study was found on lengths of cancel windows; tune them.
- Input transitions: Has Exit Time off, or the answer waits for that point of the clip [engine].
- **While a transition runs, other transitions are ignored by default**: Interruption Source None lets only transitions from Any State in [engine]. For blends that input may leave, choose Next State or Current State then Next State.
- **From code**: `CrossFadeInFixedTime` takes seconds; `CrossFade` takes normalized time, so the same number blends long clips slowly [engine]. Call it in `Update` or earlier: in Update Mode Normal the Animator updates after `Update` and before `LateUpdate`, so a call in `LateUpdate` shows one frame later [engine].
- Blend times [start]: 0 at contact; 0.03 to 0.08 s into an action of the player; 0.1 to 0.2 s back to walking; 0.2 to 0.3 s between calm poses.

```csharp
private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");
private static readonly int HitState = Animator.StringToHash("Base Layer.Hit");

[SerializeField, Range(0f, 0.2f), EditorTooltip("Blend into the attack, in seconds.")] private float _attackBlend = 0.05f;
[SerializeField, Range(0f, 0.5f), EditorTooltip("From input to strike, in seconds.")] private float _strikeDelay = 0.1f;

private void StartAttack()
{
    _strikeAt = Time.time + _strikeDelay;                             // Update strikes when it is reached; a cancel sets it to infinity
    _animator.CrossFadeInFixedTime(AttackState, _attackBlend, 0, 0f);
}

private void ShowHit() => _animator.Play(HitState, 0, 0f);            // no blend; 0f restarts the pose at a second hit
```

- Animation Events may play sound and dust, never deal damage: [why](combat.md). Follow-through after the strike belongs on a layer or spring that new input may cut.

## Root motion or movement by code

- **Code moves the player** (in-place clips, Apply Root Motion off): speed, acceleration, jump and dash stay tunable and equal in every blend.
- **Root motion fits** where foot contact matters more than the answer: large enemies with committed attacks, finishing moves, climbing on fixed geometry, cutscenes.
- Mixed: `OnAnimatorMove` hands the movement to your script (`deltaPosition`, `deltaRotation`), which can scale and steer it. Then `applyRootMotion` has no effect. Switching `applyRootMotion` at run time initializes the Animator again [engine], so do not toggle it per attack. Import settings and Rigidbody: [Animator binding](../animation/animator-binding.md#root-motion-and-rigidbody-characters).

## Feet that do not slide: gait by distance

- Advance the step cycle by the distance on the ground, not by time: `phase += speed * deltaTime / strideLength`. Walk and run have different stride lengths; blend the length together with the pose, in the same phase.
- Reference from film animation: about 2 steps per second for a walk, 4 for a run, up to 6 for a very fast run [start]. Far away from that, change the stride or the speed.
- At the top of a run the body rises by half a head at most [start], and less the faster the steps are.
- Turn toward the real velocity, not toward the stick: along a wall the character then slides instead of running into it. Lean into the acceleration.
- Footstep sound and dust use the same phase: [environment](environment.md#footsteps-as-a-system).

## Parts that follow, arcs, idle life

- Body parts stop one after another: hips, then chest, head, arms, weapon, hair, cloth, each a few frames later. Springs do this well and can be interrupted at any time: [springs](easing.md#springs).
- Limbs move on arcs: interpolate rotations, not the positions of hands. A straight path means power, so keep it for thrusts and short shots.
- A detail (blink, glance, sheath) goes before or after the big motion. Inside it nobody sees it.
- **Idle**: slow breathing; eyes, then head, then chest turn to things that matter; a rare second idle after a random 8 to 20 s [start]. It keeps the feet in the start pose of walking, and any input ends it in the same frame. In calm games this is worth more than large gestures.

## Squash and stretch on characters

- Cartoon and 2D styles only: scale a visual child with its pivot at the feet, never the collider. Keep the volume: in 2D `x = 1 / y`, in 3D `x = z = 1 / Mathf.Sqrt(y)`.
- 5 to 10 % for routine moves, 20 to 30 % for a high jump or fall [start], landing in proportion to the fall speed: [values](../game-feel-recipes/jump-landing.md).
- Realistic people bend knees and spine instead. Metal, stone and coins stay rigid; timing and rebound show their force. Too much squash makes everything look like rubber.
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

Sources: abstracts of Jörg, Normoyle, Safonova, 2012, https://doi.org/10.1145/2338676.2338683, and Normoyle, Jörg, 2014, https://doi.org/10.1145/2668064.2668087, and 2016, https://doi.org/10.1002/cav.1731; Rosen, An Indie Approach to Procedural Animation, GDC 2014, https://gdcvault.com/play/1020049/Animation-Bootcamp-An-Indie-Approach; Napoli, Recalling the Leviathan Axe, https://gamedeveloper.com/design/recalling-the-leviathan-axe; Williams, The Animator's Survival Kit, chapters on timing, walks and anticipation; Thomas, Johnston, The Illusion of Life, chapter 3; Unity Manual, https://docs.unity3d.com/6000.7/Documentation/Manual/class-Transition.html, https://docs.unity3d.com/6000.7/Documentation/Manual/execution-order.html.
