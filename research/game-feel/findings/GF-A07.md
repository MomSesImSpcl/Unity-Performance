# GF-A07: Hit stop and hit feedback measured with players: Tomizawa and Ishikawa 2024; Ban and Ujitoko 2021; Noguchi et al. 2024; Seki and Ishikawa 2026

- Source: S1 Rena Tomizawa, Tomokazu Ishikawa, An Evaluation Research on Dynamic Hit Stop Using Eye Gaze, 2024, https://www.scitepress.org/Papers/2024/124614/124614.pdf ; S2 Yuki Ban, Yusuke Ujitoko, Hit-Stop in VR, 2021, https://doi.org/10.1109/WHC49131.2021.9517129 ; S3 Noguchi, Matsumoto, Ban, Narumi, hit stop in two-player VR tennis, 2024, https://doi.org/10.18974/tvrsj.29.4_239 ; S4 Seki, Ishikawa, Quantifying Hit Feedback Preferences in 2D Action Games, 2026, https://doi.org/10.1145/3772363.3798911
- Read: S1 whole; S2, S3, S4 abstract only
- Kind: peer-reviewed studies (S4 is a short late-breaking paper)
- Checked against the original: S1 yes; the others only the abstract

## Findings

### GF-A07-F01: Hit stop has an upper limit: a pause that pleases becomes unpleasant when it gets longer
- Evidence: study, n = 16 (sword and bow), n = 15 (switching weapons), young players, one Unity game, 8 lengths from 0 to 0.7 s
- Says: Mean pleasant length 0.37 s and mean unpleasant length 0.56 s for the sword, with the border near 0.54 s; 0.39 s and 0.57 s when weapons were switched. The bow gave no usable value.
- When: Do not copy 0.37 s as a hit stop length. In this study only the vanishing animation of the defeated enemy was slowed to 0.01 of its speed; the player and the rest of the game went on. That is a kill effect, not a freeze of attacker and world.
- Where: S1, method and results
- For: combat, orchestration

### GF-A07-F02: Preferred length depends on weapon and situation
- Evidence: study, n = 16 and 15 (small)
- Says: The values changed with the weapon and with whether weapons were switched. A length that followed the player's gaze gave more impact than a constant 0.39 s; the sample of that part is not stated.
- When: Set hit stop per attack type, not once for the game.
- Where: S1, results
- For: combat

### GF-A07-F03: In VR, long hit stop lowers the feeling of being in control
- Evidence: study (n and lengths not in the abstract)
- Says: Stopping the virtual hand or weapon gives a sense of impact force even without vibration. When it lasts long, the virtual body and the real body drift apart and the sense of agency falls. Adding vibration keeps agency and raises impact.
- When: VR and every case where a body part or cursor is steered directly. Keep it short and pair it with vibration.
- Where: S2, abstract
- For: haptics, combat, input

### GF-A07-F04: In a shared session, show hit stop only to the player who hits
- Evidence: study, two-player VR tennis, 4 conditions (n not in the abstract)
- Says: Seeing the other player's hit stop was uncomfortable. When each player saw only his own and the other one moved normally, discomfort fell and the impact stayed.
- When: Multiplayer. Keep it a local presentation effect; never pause shared simulation for it.
- Where: S3, abstract
- For: multiplayer, combat

### GF-A07-F05: Comfortable hit feedback lies in the low part of the possible range
- Evidence: study, n = 16 set eight visual and time parameters, n = 116 checked the result
- Says: Random settings were judged excessive 45 % of the time. Averaged settings were rated as fitting by more than 80 % of new players. Preferences did not depend on attack distance but on attack type; charged attacks were wanted 1.7 times as strong. Individual wishes differed by a factor of six and fell into three types.
- When: Start low, scale by attack type, cap the sum, and give a strength setting. The parameter values themselves were not seen.
- Where: S4, abstract
- For: combat, orchestration, accessibility, evaluation

### GF-A07-F06: No controlled study of screen shake alone or of a whole-game freeze was found
- Evidence: experimental (missing evidence, two searches)
- Says: Shake appears in studies only inside bundles of effects. Nothing found measures its strength, length or decay with players, or compares freezing everything with freezing the two actors.
- When: Label values for shake and freeze frames as practice or start value.
- Where: own search, December 2026
- For: camera, combat, evaluation

## Conflicts
- Developers usually name hit stop lengths of a few frames, far below the 0.37 s of S1. The difference comes from what was slowed (F01).
- Hit stop raises impact (S2, GF-A06) and at the same time delays the response to input, which costs performance in aiming (GF-A08). Let input be read and buffered during the stop (inference by the reader, not measured).

## Follow up
- Demo of S2: https://visuohapticteam.github.io/hitstop_in_vr_webdemo
- Full text of S4 for the eight parameters
