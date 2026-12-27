# GF-A08: Local latency in aiming, shooting and moving: Liu and Claypool 2021 to 2023; Ivkovic et al. 2015; Spjut et al. 2021; Long and Gutwin 2018, 2019; Claypool 2018

- Source: S1 Liu, Claypool et al., Lower is Better? The Effects of Local Latencies on Competitive First-Person Shooter Game Players, 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-lag-21/paper.pdf ; S2 Liu, Claypool et al., Comparing the Effects of Network Latency versus Local Latency on Competitive First Person Shooter Game Players, 2021, https://web.cs.wpi.edu/~claypool/papers/csgo-net-local-21/paper.pdf ; S3 Liu, Claypool, The Impact of Latency on Navigation in a First-Person Perspective Game, 2022, https://doi.org/10.1145/3491102.3517660 ; S4 Liu, Claypool, The Impact of Latency on Target Selection in First-Person Shooter Games, 2023, https://doi.org/10.1145/3587819.3590977 ; S5 Ivkovic et al., local latency in 3D aiming and tracking, 2015, https://doi.org/10.1145/2702123.2702432 ; S6 Spjut, Boudaoud, Kim, A Case Study of First Person Aiming at Low Latency for Esports, 2021, https://arxiv.org/abs/2105.10498 ; S7 Long, Gutwin, latency and game speed, 2018, https://doi.org/10.1145/3242671.3242678 ; S8 Long, Gutwin, latency per input device, 2019, https://doi.org/10.1145/3290605.3300438 ; S9 Claypool, moving targets with a thumbstick, 2018, https://doi.org/10.1145/3187288
- Read: S1 to S4 and S6 most of the full text; S5, S7, S8, S9 abstract only
- Kind: peer-reviewed studies
- Checked against the original: numbers of S1 to S4 and S6 read in the papers, the others in the abstracts

Local latency is the time from the hand to the screen on the player's own machine (device, game loop, rendering, display). All studies used a PC with mouse and keyboard unless noted.

## Findings

### GF-A08-F01: There is no harmless zone below 100 ms: performance falls in a straight line from 25 ms up
- Evidence: study, n = 43 experienced players of Counter-Strike: Global Offensive, 25, 50, 75, 100 and 125 ms
- Says: Score and rated experience fell linearly over the whole range. At 25 ms the score was about 20 % higher than at 125 ms, and rated experience about 4 of 5 against 3 of 5. Precision weapons suffered more.
- When: Aiming with a mouse in a fast game. "Below 100 ms nobody notices" is wrong here. Other genres and devices are less sensitive (F06).
- Where: S1, results
- For: input, combat, evaluation

### GF-A08-F02: The time to hit a target is about 60 % shorter at 25 ms than at 200 ms
- Evidence: study, n = 39, target selection in a first-person view, 25 to 200 ms
- Says: Selection time grew with latency and rated experience fell by about 0.4 points of 5 per 100 ms.
- When: First-person aiming at moving targets.
- Where: S4, results
- For: input, combat

### GF-A08-F03: Moving and navigating suffers too, hiding hardly does
- Evidence: study, n = 30, first-person hide and seek, 25 to 375 ms
- Says: Score at 25 ms was over 25 % better than at 375 ms, rated experience went from about 4 to about 2.2, and players did about 30 % fewer actions. The role that mostly waits was hardly affected.
- When: The more often the player corrects a movement, the more latency costs.
- Where: S3, results
- For: movement, input

### GF-A08-F04: Local latency costs about twice as much as the same network latency when the game compensates the network
- Evidence: study, 68 players (43 local, 25 network), Counter-Strike: Global Offensive against bots, automatic rifle
- Says: Per 100 ms less local latency: 6 percent better accuracy, 3 more points of score per minute, 1.6 of 5 points better rated experience. Per 100 ms less network latency: 2 percent, 2 points and 0.7 points. In S3, a game without compensation, both kinds cost the same.
- When: Decide where to spend effort: input-to-screen delay first, also in online games.
- Where: S2, results; S3, results
- For: input, multiplayer

### GF-A08-F05: Even 41 ms of local latency measurably hurts aiming, and mild aim help wins part of it back
- Evidence: study (n not in the abstract), real gaming setups measured between 23 and 243 ms
- Says: Targeting and tracking were significantly worse from 41 ms on. Aim assistance matched to the latency reduced the loss for targeting and removed it for tracking.
- When: Games on displays or devices with a delay the game cannot lower (television, streaming, touch).
- Where: S5, abstract
- For: input, combat, accessibility

### GF-A08-F06: How much latency hurts depends on game speed and input device
- Evidence: study (n of S7 and S8 not in the abstracts; S9 over 50 people)
- Says: The effect can be predicted from latency and game speed together; limits given by other studies range from 50 to 500 ms. Touch, mouse, controller and drawing tablet differ. With a thumbstick, the time to select a moving target rises exponentially with delay and target speed, much like with a mouse.
- When: Setting a latency budget: take the fastest precise action in the game, not the average.
- Where: S7, S8, S9, abstracts
- For: input, movement, genre

### GF-A08-F07: Below 20 ms only some players still gain
- Evidence: study, n = 8 (small case study), 12 against 20 ms, 400 aiming tasks each
- Says: Three of eight players improved significantly, five did not. The best reported gain was 182 ms in median task time.
- When: Competitive shooters only. For other games effort below about 20 ms has no support here.
- Where: S6, results
- For: input

## Conflicts
- Against the 100 ms limit common in interface guides and in GF-B01-F04. That limit describes when a response stops feeling immediate, not when performance is lost.
- Hit stop, input buffering behind an animation and camera smoothing all add local delay. None of these studies tested such short, deliberate delays; that they feel different is practice, not measured.

## Follow up
- Claypool's publication list, https://web.cs.wpi.edu/~claypool/papers/ , for newer studies on platform games
