# GF-U05: Physics feedback: interpolation, CharacterController, bounce, contact impulses, 2026

- Source: https://docs.unity3d.com/6000.7/Documentation/Manual/rigidbody-interpolation.html and ScriptReference pages
- Read: listed pages
- Kind: official docs
- Checked against the original: yes, against the 6000.7 offline docs

## Findings
### GF-U05-F01: Interpolate the player and camera targets; leave the rest off
- Evidence: engine
- Says: Default None. Interpolate draws the pose one physics step late; Extrapolate predicts and can overshoot into colliders. Unity advises it for the main character only. Rigidbody2D has the same modes.
- When: jitter when the frame rate exceeds the physics rate
- Where: Rigidbody.interpolation; rigidbody-interpolation
- For: movement, camera

### GF-U05-F02: Do not move an interpolated body by Transform without Physics.SyncTransforms
- Evidence: engine
- Says: With interpolation on, physics owns the transform and ignores other writes.
- When: teleports, snapping
- Where: Rigidbody.interpolation
- For: movement

### GF-U05-F03: CharacterController: skin about 10 % of radius, Min Move Distance 0
- Evidence: engine
- Says: Too little skin gets stuck, more reduces jitter. stepOffset in meters is auto-climb height and must not exceed the height. Move applies no gravity and it does not push rigidbodies. Docs say nothing about interpolation: moved in Update it follows the frame.
- When: kinematic player controllers
- Where: class-CharacterController, CharacterController API
- For: movement

### GF-U05-F04: Collisions slower than Physics.bounceThreshold do not bounce
- Evidence: engine
- Says: Default 2 m/s along the contact normal. Lower (e.g. 0.1) for slow bouncy objects, with bounciness 0 on floors to avoid resting jitter.
- When: bounce feel
- Where: Physics.bounceThreshold
- For: movement, environment

### GF-U05-F05: Scale impact feedback from Collision.impulse
- Evidence: engine
- Says: Total impulse over the pair; divide by fixedDeltaTime for force. relativeVelocity is the other common measure; thresholds are game-specific.
- When: impact sound, particles, rumble, camera shake strength
- Where: ScriptReference Collision.impulse
- For: combat, audio, particles, haptics, camera

## Conflicts
- None found.

## Follow up
- PhysicsMaterial combine modes.
