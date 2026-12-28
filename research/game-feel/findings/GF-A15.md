# GF-A15: Weight without force (pseudo-haptics): Samad et al. 2019; Rietzler et al. 2018; Ito, Ban, Warisawa 2024

- Source: S1 Majed Samad et al., Pseudo-Haptic Weight: Changing the Perceived Weight of Virtual Objects By Manipulating Control-Display Ratio, 2019, https://doi.org/10.1145/3290605.3300550 ; S2 Rietzler et al., weight through tracking offsets in VR, 2018, https://doi.org/10.1145/3173574.3173702 ; S3 Ito, Ban, Warisawa, repeated lifting and pseudo-haptic weight, 2024, https://doi.org/10.3389/frvir.2024.1442829
- Read: S1 method, results and discussion; S2 abstract only; S3 through a machine summary of the open page
- Kind: peer-reviewed studies
- Checked against the original: S1 yes; S3 only the summary (`unsure` in detail)

The control/display ratio compares the real movement of the hand with the movement shown. When the shown object moves less than the hand, it feels heavier.

## Findings

### GF-A15-F01: An object that moves less than the hand feels heavier, but only a little
- Evidence: study, VR with tracked hands, ratios tested from 0.7 to 1.3, n = 8 in the first experiment, reference cube of 185 g
- Says: Perceived weight followed the ratio in a systematic way: below 1 heavier, above 1 lighter. The size is small, about ±5 g for 185 g, at a gap of 5 to 10 cm between real and shown hand. Players still felt the virtual hand as their own.
- When: VR with free hands or controllers. Use it for "this one is heavier than that one", not to simulate a boulder. The authors expect the illusion to break when the gap grows too large.
- Where: S1, experiments 1 and 2, general discussion
- For: haptics, movement, input

### GF-A15-F02: Visible lag of a held object reads as weight and is liked
- Evidence: study (n not in the abstract)
- Says: Letting the object trail behind the tracked hand was understood as weight and raised presence, immersion and enjoyment.
- When: Held props in VR. Outside VR the same idea (cursor or camera moves slower while carrying) is practice; no study with a gamepad was found.
- Where: S2, abstract
- For: haptics, animation, movement

### GF-A15-F03: The illusion may wear off with repetition
- Evidence: study, n = 27, VR, ratio 0.8, 10 against 100 lifts (weak)
- Says: The object felt heavier at a ratio of 0.8 (d = 0.63). After 100 lifts the loss was not significant for the whole group (p = .066), only for a subgroup chosen afterwards (n = 17).
- When: Actions repeated many times in a session. Treat it as a hint, not as a fact.
- Where: S3, results
- For: haptics, evaluation

### GF-A15-F04: Slowed control costs aiming performance
- Evidence: practice (inference by the reader from GF-A08 and GF-A12, not measured in these papers)
- Says: Weight by trailing and weight by input delay look alike to the player's hand. The studies here moved the shown object by a ratio at once; they did not add a delay before the first movement.
- When: Let heavy things start to move in the same frame as the input, and make them slow by acceleration or ratio.
- Where: none
- For: movement, input

## Conflicts
- Almost all evidence comes from VR. "Heavy feel" of characters on a screen through acceleration, wind-up and sound is practice.

## Follow up
- Surveys: Ujitoko and Ban 2021, https://doi.org/10.1109/toh.2021.3077619 ; Lécuyer 2009, https://doi.org/10.1162/pres.18.1.39
