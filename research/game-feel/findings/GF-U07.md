# GF-U07: Cinemachine: impulse, noise, composer, deoccluder, blends, 2026

- Source: https://docs.unity3d.com/Packages/com.unity.cinemachine@6.7/manual/index.html (com.unity.cinemachine 6.7.0, the version bundled with 6000.7; docs and source)
- Read: impulse, noise, Position Composer, Deoccluder, Brain, blend pages; impulse source code
- Kind: official docs
- Checked against the original: yes, docs compared with package source

## Findings
### GF-U07-F01: For event shake use an ImpulseSource and an ImpulseListener extension
- Evidence: engine
- Says: CinemachineImpulseSource.GenerateImpulse from code; the camera needs the listener (or ExternalImpulseListener for other objects). Listener Gain (default 1) multiplies only the impulse. The reaction noise uses the impulse before Gain, times its own Amplitude Gain (read in CinemachineImpulseListener.cs, 6.7.0), so a player's shake setting has to scale both.
- When: hits, explosions, landings
- Where: CinemachineImpulse, ImpulseListener docs
- For: camera, combat, accessibility

### GF-U07-F02: A newly added source is Uniform, Bump, 0.2 s; other shapes are Recoil, Explosion, Rumble
- Evidence: engine
- Says: Custom curve also possible. Types: Uniform (everywhere at once), Dissipating (fades within Dissipation Distance, default 100), Propagating (default 343 m/s). Default Velocity gives direction.
- When: set distance to world scale
- Where: CinemachineImpulseSource Reset() and docs
- For: camera

### GF-U07-F03: Simultaneous impulses add unless the listener takes only the largest
- Evidence: engine
- Says: Signal Combination Mode: Additive (default) or Use Largest. Repeated hits can stack into large shake; use Largest or lower force.
- When: crowd combat, rapid fire
- Where: CinemachineImpulseListener docs; CinemachineImpulseManager.GetImpulseAt
- For: camera, combat

### GF-U07-F04: Channels select who shakes; Use Camera Space and Use 2D Distance fix direction and range
- Evidence: engine
- Says: Up to 31 channels. Camera space makes the Y signal move the view up; 2D distance ignores z.
- When: split screen, 2D, per-event-type settings
- Where: filtering and listener docs
- For: camera

### GF-U07-F05: Listener Reaction Settings add a noise on top of the signal
- Evidence: engine
- Says: Noise profile with amplitude and frequency gain and a Duration fade that grows with stronger impulses (approximate). Code defaults 1, 1, 1 s.
- When: handheld or rumbling feel after a hit
- Where: CinemachineImpulseListener
- For: camera

### GF-U07-F06: Continuous shake is Basic Multi Channel Perlin
- Evidence: engine
- Says: Noise profile with Amplitude Gain (0 mutes, animate it) and Frequency Gain; Pivot Offset adds positional motion to rotational noise.
- When: idle handheld, running, engines; expose the gain to players
- Where: CinemachineBasicMultiChannelPerlin docs
- For: camera, accessibility

### GF-U07-F07: Position Composer: Dead Zone, Hard Limits, Damping, Lookahead
- Evidence: engine
- Says: Screen Position 0 is center, -0.5 and 0.5 the edges; Dead Zone and Hard Limits sizes are fractions of screen (1 = full). Damping is per axis, larger is slower. Lookahead Time (seconds) predicts target motion and amplifies noisy animation into jitter; Lookahead Smoothing adds lag. It does not rotate the camera. The page has no setting called soft zone.
- When: follow cameras, 2D
- Where: CinemachinePositionComposer docs
- For: camera, movement

### GF-U07-F08: Deoccluder: keep sight with separate in and out damping
- Evidence: engine
- Says: Strategies pull forward, keep height or keep distance. Damping When Occluded (move in), Damping (return), Minimum Occlusion Time and Smoothing Time suppress flicker from brief obstacles; Camera Radius small; ignore the target tag.
- When: third-person cameras; raycasts cost CPU
- Where: CinemachineDeoccluder docs
- For: camera, environment

### GF-U07-F09: Blends: Default Blend plus Custom Blends by camera name, time in seconds
- Evidence: engine
- Says: Styles include Cut, Ease In Out, Linear, Custom. Matching is by name, most specific wins. Brain Update Method Smart Update is recommended.
- When: camera changes
- Where: CinemachineBrain, CinemachineBlending docs
- For: camera

## Conflicts
- The listener docs describe Apply After as an obstacle tag, apparently copied from another row (unsure).

## Follow up
- CinemachineCollisionImpulseSource docs.
