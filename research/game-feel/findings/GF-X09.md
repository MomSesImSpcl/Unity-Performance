# GF-X09: Controller vibration and triggers, Microsoft Windows.Gaming.Input docs and PlayStation support, 2023 and n.d.

- Source: https://learn.microsoft.com/en-us/windows/uwp/gaming/gamepad-and-vibration ; https://www.playstation.com/support/hardware/adjust-general-controller-settings/
- Read: whole (PlayStation page served in German)
- Kind: official docs
- Checked against the original: no

## Findings
### GF-X09-F01: The two body motors are not equal: left is strong low frequency, right is gentle high frequency
- Evidence: practice
- Says: Xbox One style pads: values 0 to 1; the same value feels different per side and neither motor can imitate the other. Two trigger motors are identical and felt independently. Xbox 360 pads have no trigger motors.
- When: choosing low and high values for an effect: heavy impacts on the left (low), ticks on the right (high)
- Where: "Using vibration and impulse"
- For: haptics

### GF-X09-F02: PS5 players set vibration and trigger effect intensity at system level
- Evidence: practice
- Says: The console has separate intensity settings for controller vibration and adaptive trigger effect. A game still should offer its own settings (GF-X04-F04), and must not depend on either effect.
- When: PS5
- Where: support page
- For: haptics, accessibility

### GF-X09-F03: Use a radial stick dead zone
- Evidence: practice
- Says: Sticks do not rest at zero; ignore readings by distance from center, example radius 0.1.
- When: reading raw stick values; Unity's Input System already applies one
- Where: "Reading the thumbsticks"
- For: input

## Conflicts
- Unity's default dead zone differs from the 0.1 example (see GF-U01).

## Follow up
- No public Sony design guidance on adaptive triggers was found.
