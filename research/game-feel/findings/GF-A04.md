# GF-A04: How does Juicy Game Feedback Motivate? Testing Curiosity, Competence, and Effectance, Dominic Kao, Nick Ballou, Kathrin Gerling, Heiko Breitsohl, Sebastian Deterding, 2024

- Source: https://doi.org/10.1145/3613904.3642656 ; open copy https://publikationen.bibliothek.kit.edu/1000171104/152952099
- Read: most of the full text (method, results, discussion, related work); appendix not
- Kind: peer-reviewed study (CHI 2024), pre-registered
- Checked against the original: numbers and title read in the open copy

Setup: n = 1,699, about 339 per version, online, Unity action RPG with sword combat, desktop browser. Two factors: effects only on success or on every swing, and always the same or randomly varied; plus one version with plain feedback. At least 10 minutes, then free play. The frame rate was capped the same way in all versions and players below 30 fps were left out.

## Findings

### GF-A04-F01: Effects that fire only on success raise felt competence, curiosity and effect
- Evidence: study, n = 1,699
- Says: When the amplified effects came only if the sword hit, felt competence rose (+0.45), and so did the feeling of having an effect (+0.26) and curiosity (+0.29), all p < .001, against the same effects on every swing.
- When: Any action that can fail (attack, parry, skill shot). Keep the attempt itself plain and give the amplification to the result.
- Where: results, main model
- For: combat, orchestration, rewards

### GF-A04-F02: Amplified effects on every attempt are worse than plain feedback
- Evidence: study, n = 678 in this comparison
- Says: Amplified effects that ignored success lowered felt competence (-0.43, p < .001) and the feeling of having an effect (-0.19, p < .05) against plain feedback. The authors explain it by covering: the effects of the swing hid the feedback of hit and kill.
- When: Large swing trails, muzzle flash and shake on every shot. Check that the action effect does not cover the hit effect in time, place or loudness.
- Where: results, comparison with the control version; discussion
- For: combat, particles, camera, audio

### GF-A04-F03: Scale the effect with the difficulty of the outcome
- Evidence: study for the principle, practice for the scale (authors' design advice)
- Says: The authors advise kill above hit above swing.
- When: Setting strength levels for a combat system.
- Where: discussion
- For: combat, orchestration

### GF-A04-F04: Random variety of effects did not raise motivation
- Evidence: study, n = 1,699
- Says: Randomly varied effects had no effect on curiosity, competence or the feeling of having an effect. There was one small direct link to enjoyment (0.11, p < .05). The authors do not recommend random variety as a way to hold players.
- When: Do not promise more engagement from random colors or particle sets. Variation against wear of a sound or animation is another question and was not tested.
- Where: results, discussion
- For: particles, orchestration, rewards

### GF-A04-F05: Curiosity predicted enjoyment and play time, and enjoyment did not predict play time
- Evidence: study, n = 1,699
- Says: Curiosity was the strongest predictor of enjoyment (about 0.75) and the only predictor of free play time, about 0.9 minutes per scale point with a mean of 7.9 minutes. Mean free play went from 6.17 minutes (plain) to 10.18 minutes (success only, not varied).
- When: Testing feel: measure voluntary play time besides asking whether it was fun.
- Where: results
- For: evaluation

### GF-A04-F06: Earlier evidence on juiciness is mixed and mostly small
- Evidence: study (literature part of the paper)
- Says: The paper reviews six earlier works. Four have small samples, several find only better looks and no change in performance or competence. In a VR game with 36 people juicy feedback beat the plain version on several measures. In a study with 113 people, players preferred effects made by an expert to none, but only 2 of 6 automatically made versions.
- When: Do not state "juice raises motivation" without its condition.
- Where: related work
- For: evaluation

## Conflicts
- Against common advice that every input should burst with effects. A confirmation of the input is still needed (GF-A02-F03); the study is about amplified effects, not about removing the response.
- One genre, short sessions, graphics below industry level, one group of authors.

## Follow up
- Johansen, Pichlmair, Risi, Squeezer: A Tool for Designing Juicy Effects, 2020, https://doi.org/10.1145/3383668.3419862
