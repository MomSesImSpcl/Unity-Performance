# GF-A22: Networked play: prediction, rewinding, smoothing, and what players see: Liu, Xu, Claypool 2022; Savery et al. 2014; Liu and Claypool 2023; Halbhuber et al. 2021; Noguchi et al. 2024

- Source: S1 Shengmei Liu, Xiaokun Xu, Mark Claypool, A Survey and Taxonomy of Latency Compensation Techniques for Network Computer Games, 2022, https://doi.org/10.1145/3519023 ; S2 Savery, Graham, Gutwin, Brown, consistency maintenance and player experience, 2014, https://doi.org/10.1145/2531602.2531616 ; S3 Liu, Claypool, see GF-A08 S4, https://doi.org/10.1145/3587819.3590977 ; S4 Halbhuber et al., prediction with a neural network, 2021, https://doi.org/10.1145/3474710 ; S5 Noguchi et al., see GF-A07 S3
- Read: S1 the parts on effect and cost of each technique; S3 most of the text; S2, S4, S5 abstract only
- Kind: S1 survey of more than 80 papers; the others peer-reviewed studies
- Checked against the original: S1 and S3 yes. Numbers in F02 to F05 are given as S1 reports them from other papers; those papers were not read.

## Findings

### GF-A22-F01: Prediction of the own player plus rewinding the shot removes the cost of network latency in aiming; one alone does not
- Evidence: study, n = 39, first-person target selection, up to 200 ms
- Says: With both techniques together, network latency no longer lowered performance or rated experience. With only one of them a loss remained.
- When: Shooters with a server. Predict own movement and shots at once, and let the server judge the hit as the shooter saw it, within a limit (F02).
- Where: S3, results
- For: multiplayer, combat, input

### GF-A22-F02: Rewinding helps the shooter and costs the target
- Evidence: study (reported in S1)
- Says: About 5 % better accuracy at 150 ms latency, but at 250 ms about 8 % of all hits struck players who had already reached cover, and players rated consistency about half a point of 5 lower.
- When: Cap the rewind time. Give the hit player a clear cause and direction for a late hit.
- Where: S1, section on time warp
- For: multiplayer, combat, ui

### GF-A22-F03: Smooth corrections annoy less than jumps
- Evidence: study (reported in S1)
- Says: Correcting a wrong position smoothly instead of at once reduced annoyance by about half in an arcade-style game. Interpolating other players improved shooting accuracy in a shooter by about 2 %.
- When: Remote characters and small errors of the own one. Large errors, death and rulings that matter must not be hidden by slow blending.
- Where: S1, section on interpolation
- For: multiplayer, animation, movement

### GF-A22-F04: The most consistent method is not the one players like best
- Evidence: study (n not in the abstract)
- Says: Players prefer smooth motion and decisions that agree with what they saw on their own screen, even when the shared state is less exact. Whether they notice a correction depends on where they look, how smooth it is and how long it takes.
- When: Correct what the player is not looking at, and never take back a big effect that already fired: give the instant answer in a small form (muzzle flash, hit spark) and the final form (kill, score) after the server confirms. The second half is the reader's inference.
- Where: S2, abstract, and a summary of the first author's thesis
- For: multiplayer, orchestration, combat

### GF-A22-F05: Covering the wait with an immediate animation is common and hardly measured
- Evidence: practice (S1 on latency concealment)
- Says: Playing the action's animation at once while waiting for the server is a known pattern. The survey finds little formal testing of it. Showing players the latency improved their performance by about 25 % at very high latencies up to 800 ms in the few studies there are.
- When: Actions with a wind-up (throw, cast, open).
- Where: S1, sections on concealment and exposure
- For: multiplayer, animation, ui

### GF-A22-F06: Hit stop in a shared game belongs only on the hitter's screen
- Evidence: study, see GF-A07-F04
- Says: Seeing another player's hit stop caused discomfort; showing it only locally kept the impact.
- When: Any networked melee.
- Where: S5, abstract
- For: multiplayer, combat

### GF-A22-F07: Learned prediction can win back part of a loss at 180 ms
- Evidence: study, n = 24 and n = 96, shooter with 180 ms added latency
- Says: Prediction by a neural network raised score, hits and positive feelings compared with no compensation.
- When: Shows that prediction quality is felt. Not a recommendation for this technique in ordinary projects.
- Where: S4, abstract
- For: multiplayer, input

### GF-A22-F08: No player study was found on how rollback feels in fighting games
- Evidence: experimental (missing evidence)
- Says: Limits for frames of rollback and for input delay in that genre come from developers and players.
- When: Label as practice.
- Where: own search, December 2026
- For: multiplayer, genre, combat

## Conflicts
- Prediction makes the game responsive and creates corrections; more consistency makes it slower. S1 describes this as the basic trade-off.

## Follow up
- Savery et al. 2014, full text, for the size of tolerated corrections
