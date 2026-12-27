# GF-X07: VR comfort and haptics design, Meta, 2025 and 2026

- Source: https://developers.meta.com/horizon/design/locomotion-comfort-usability/ , /horizon/design/locomotion-best-practices/ , /horizon/design/haptics-best-practices/ , /horizon/documentation/unity/unity-haptics-design-guidelines/
- Read: whole pages (as summarized by the fetch tool)
- Kind: official docs
- Checked against the original: no

## Findings
### GF-X07-F01: Artificial locomotion: short rare accelerations, fixed speeds, real-world pace
- Evidence: practice
- Says: Keep accelerations brief and infrequent; switch instantly between fixed velocities; walking about 1.4 m/s, running about 2.8 m/s; restrict movement axes; slow before collisions instead of stopping hard; keep camera height stable.
- When: VR locomotion
- Where: locomotion comfort page
- For: camera, movement, accessibility

### GF-X07-F02: Reduce optic flow and keep turning player-chosen
- Evidence: practice
- Says: Use vignettes and occluding geometry, simpler peripheral textures, stable frame rate. Offer snap turns; smooth turning is opt-in.
- When: VR movement and turning
- Where: locomotion best practices
- For: camera, accessibility, environment

### GF-X07-F03: VR haptics: brief, sparse, synchronized, always with a visual or audio cue, adjustable
- Evidence: practice
- Says: Subtler for frequent actions, stronger for rare critical ones; match strength to the sound; leave pauses; avoid long overlapping effects; never haptics without a related visual or audio cue; offer off and intensity.
- When: controller haptics. Pages give no numeric durations or amplitudes.
- Where: haptics best practices; Unity haptics design guidelines
- For: haptics, orchestration

### GF-X07-F04: Quest controller actuators differ, so frequency cannot be relied on
- Evidence: practice
- Says: Quest 2 controllers have a narrowband actuator (one frequency, amplitude only); Quest Pro, 3 and 3S have wideband actuators with frequency and amplitude, Quest 3 slightly weaker.
- When: authoring VR haptic clips
- Where: Unity haptics design guidelines, hardware table
- For: haptics

## Conflicts
- Meta offers 30, 45 or 90 degree snap turns in places (search result, unsure); gameaccessibilityguidelines suggests 30 degree steps.

## Follow up
- Meta Haptics Studio; Meta locomotion user preferences page.
