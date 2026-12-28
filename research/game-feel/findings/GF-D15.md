# GF-D15: Making the gun come to life, Adrian Chmielarz (The Astronauts), 2019

- Source: https://www.theastronauts.com/2019/03/making-gun-come-to-life/
- Read: whole (through a summarizing fetch)
- Kind: first-party developer (Witchfire, pre-release)
- Checked against the original: no

## Findings
### GF-D15-F01: A shot is separate layers: hands, weapon, camera kick, recoil, flash, smoke, impact
- Evidence: practice
- Says: Camera shake per shot adds punch; recoil moves aim upward and is something the player counters; horizontal recoil resets faster than vertical so sustained fire settles into a vertical climb.
- When: First-person shooting.
- Where: list of techniques
- For: camera, combat, animation

### GF-D15-F02: Make muzzle effects and impact effects look different
- Evidence: practice
- Says: Muzzle smoke is short; impact smoke lingers a bit longer and denser so the two are not confused. Decals differ for enemies and special rounds.
- When: Where the hit must be confirmed visually.
- Where: list
- For: particles

### GF-D15-F03: Aim-down-sights focus effects should be switchable
- Evidence: practice
- Says: Depth of field, peripheral blur and vignette raise central focus and can be disabled.
- When: Always offer the option.
- Where: list
- For: camera, accessibility

## Conflicts
- None found.

## Follow up
- Nick Weihs, Techniques for Building Aim Assist in Console Shooters, https://gdcvault.com/play/1017942/Techniques-for-Building-Aim-Assist : abstract only (magnetism, centering, friction, camera acceleration, dead zones); no values seen
