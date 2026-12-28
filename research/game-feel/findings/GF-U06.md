# GF-U06: Animator: transitions, layers, events, root motion, hashes, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/Manual/class-Transition.html and linked pages
- Read: transition, layers, root motion, animation event pages and API
- Kind: official docs
- Checked against the original: yes, against the 6000.7 offline docs

## Findings
### GF-U06-F01: Has Exit Time delays a response until that point of the clip
- Evidence: engine
- Says: Exit time is normalized; below 1 on loops it is checked every loop, above 1 once. With conditions, they are only considered after the exit time. Turn it off for input-driven transitions.
- When: attacks, jumps, hit reactions
- Where: class-Transition
- For: animation, input, combat

### GF-U06-F02: A running transition can be interrupted only as Interruption Source allows
- Evidence: engine
- Says: Default None adds no transitions from current or next state; Any State transitions are always queued. Ordered Interruption stops at the current transition; only Any State can interrupt itself.
- When: cancel windows
- Where: class-Transition
- For: animation, combat, input

### GF-U06-F03: Fixed Duration switches transition length between seconds and normalized source time
- Evidence: engine
- Says: CrossFadeInFixedTime takes duration and offset in seconds; pass a cached hash from Animator.StringToHash (CRC32), with the layer in the state name (Base Layer.Run).
- When: code-driven responses
- Where: class-Transition, CrossFadeInFixedTime, StringToHash
- For: animation

### GF-U06-F04: Layers: Override replaces, Additive adds, masks limit body parts
- Evidence: engine
- Says: Additive clips need the same properties as the layers below.
- When: upper-body attacks, flinches, recoil over locomotion
- Where: AnimationLayers
- For: animation, combat

### GF-U06-F05: Do not hang game logic only on Animation Events; docs do not guarantee delivery
- Evidence: engine
- Says: The docs describe one-parameter calls on the GameObject of the Animator, but do not say what fires during blends, interruptions or large frame steps. Make the game state authoritative and let events drive cosmetics, or time logic in code (unsure whether skipped).
- When: hit frames, footsteps
- Where: AnimationEvent pages
- For: animation, combat, audio

### GF-U06-F06: Root motion: applyRootMotion, or OnAnimatorMove which overrides it
- Evidence: engine
- Says: With OnAnimatorMove the Inspector shows Handled by Script and applyRootMotion has no effect. Changing applyRootMotion at run time re-initializes the Animator.
- When: animation-driven movement
- Where: Animator.applyRootMotion, ScriptingRootMotion
- For: animation, movement

### GF-U06-F07: Disabled objects lose Animator state unless keepAnimatorStateOnDisable
- Evidence: engine
- Says: Default false.
- When: pooled effects and UI
- Where: Animator.keepAnimatorStateOnDisable
- For: animation, ui

## Conflicts
- None found.

## Follow up
- State Machine Transition Interruptions article linked from the manual.
