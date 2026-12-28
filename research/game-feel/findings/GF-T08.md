# GF-T08: Animation Bootcamp: An Indie Approach to Procedural Animation, David Rosen (Wolfire Games), 2014

- Source: https://gdcvault.com/play/1020049/Animation-Bootcamp-An-Indie-Approach
- Read: whole (automatic transcript, including questions)
- Kind: first-party developer
- Checked against the original: GDC Vault listing (title, speaker, studio, GDC 2014). Speaker and Overgrowth also named in the talk itself. Slides and video not compared; visual results cannot be judged from text.

## Findings
### GF-T08-F01: Movement physics first; animation must not change the response
- Evidence: practice
- Says: Input maps to acceleration of simple spheres (one body, one for stepping over small obstacles) and all animation is layered on top without delaying or overriding it. The result is predictable, so failures feel like the player's own.
- When: Responsive action games. Full transition animation that ignores input looks smoother but adds latency.
- Where: movement section
- For: movement, input, animation

### GF-T08-F02: Derive the pose from actual motion
- Evidence: practice
- Says: Face the velocity, not the stick (so the character slides along walls); lean into acceleration.
- When: Running characters.
- Where: movement section
- For: animation, movement

### GF-T08-F03: Advance the gait by distance travelled
- Evidence: practice
- Says: A virtual wheel turns with ground distance and picks the pose between two keys (passing and reaching), so feet do not slide at any speed. Walk and run use different stride sizes and are blended in phase, stride included. Bounce flattens with speed, since shorter steps leave less time to fall (half the time, a quarter of the drop).
- When: Procedural or blended locomotion.
- Where: locomotion section
- For: animation, movement

### GF-T08-F04: Interpolate smoothly: cubic between keys, spring-damper between states
- Evidence: practice
- Says: Linear blending looks mechanical. Cubic interpolation keeps velocity continuous between keys. For stand, crouch or reload transitions drive the blend with a spring (stiffness, damping), which eases and follows through, stays interruptible and works for any pair of poses. A landing is an impulse on the crouch spring, with no landing clip.
- When: Transitions that input may interrupt at any time.
- Where: interpolation and receiver sections
- For: animation

### GF-T08-F05: Shape rotations so momentum looks plausible
- Evidence: practice
- Says: A linear flip looks wrong. Accelerate at the start, spin fast while tucked, slow while opening into the jump pose; roll around the centre of mass with the tuck chosen by direction.
- When: Flips, rolls, air spins.
- Where: air section
- For: animation

### GF-T08-F06: Reuse springs for impacts and variation
- Evidence: practice
- Says: A rotational spring kicked on gun fire, footsteps and magazine insertion accents each. Splitting a reload into small interruptible steps makes random variations cheap.
- When: First-person weapon handling and similar.
- Where: receiver section
- For: animation, combat

### GF-T08-F07: IK and secondary motion where poses cannot cover the case
- Evidence: practice
- Says: Two-bone IK is simple trigonometry; one ledge-grab key plus IK covers shimmying at any angle. Look-at on eyes, head and torso makes characters seem aware. Per-bone softness smooths every change. For held objects of varying size, blending authored extremes usually looks better than IK.
- When: Contacts and look targets.
- Where: IK section and questions
- For: animation

### GF-T08-F08: Ragdolls need not be instant or limp
- Evidence: experimental
- Says: Instant ragdoll suits extreme hits; delaying it lets a hurt enemy react (clutch a leg) and can stay a threat. Active ragdolls drive joints toward poses: flail, curl near surfaces, reach forward.
- When: Deaths and knockdowns. A knocked-down but alive character must not look dead.
- Where: ragdoll section
- For: animation, combat

### GF-T08-F09: Fix what looks worst first
- Evidence: practice
- Says: Treat polish like profiling: find the silliest-looking case (sliding along a wall on the face) and replace it (a wall run).
- When: Polish phase.
- Where: refinement section
- For: animation, evaluation

## Conflicts
- "Do not harm gameplay" contrasts with GF-T02, where several feel steps change gameplay on purpose.

## Follow up
- No further reading named. Games shown as examples: Receiver, Rain World, Gang Beasts, Shadow of the Colossus.
