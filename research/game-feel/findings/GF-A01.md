# GF-A01: Designing Game Feel: A Survey, Martin Pichlmair and Mads Johansen, 2020

- Source: https://arxiv.org/abs/2011.09201 (later printed in IEEE Transactions on Games)
- Read: whole main text (sections I to V)
- Kind: survey (more than 200 academic and practitioner sources, sorted by what a technique is for)
- Checked against the original: the numbers below were read in the paper. Most of them are cited there from talks and articles, not measured by the authors.

## Findings

### GF-A01-F01: Game feel design has three separate jobs, each with its own method and its own amount of visibility
- Evidence: practice (classification built from the literature, no player test)
- Says: Physicality (made by tuning) makes movement and objects cohere and stay predictable. Amplification (made by juicing) makes the player feel powerful and tells how important an event is. Support (made by streamlining) acts on what the player meant to do and removes rough edges. A technique can serve more than one job.
- When: Use it to ask which job an effect has before adding it. An effect that serves none of the three has no reason to exist.
- Where: section II, summary in section V
- For: orchestration, movement, input, evaluation

### GF-A01-F02: Tuning needs parameters that agree with each other, not realism
- Evidence: practice
- Says: Movement values, gravity and collision shapes form one set, and players learn it as a whole. Physical behavior may be faked: easing curves and tweens are often easier to read than a correct simulation. Cited gravity values, converted to metres by assuming a character height: 9.807 m/s² on Earth, 41 m/s² in Super Meat Boy (for a 1 m character), 91.28 m/s² in Super Mario Bros.
- When: Platform and action characters. The converted values depend on the assumed character size, so they show the direction (much stronger gravity than Earth), not a value to copy.
- Where: section III-A
- For: movement, animation

### GF-A01-F03: Amplification stands or falls with exact timing, and too much of it hides what matters
- Evidence: practice
- Says: Particles, camera, sound and time effects of one event must start together with it. If everything is amplified, players can no longer tell which parts of the screen matter for the rules. The effect strength should follow the importance of the event.
- When: Every event with more than one effect channel.
- Where: section II-B, section III-B
- For: orchestration, particles, camera, audio

### GF-A01-F04: Support should mostly stay unnoticed
- Evidence: practice
- Says: Coyote time, jump buffering, corner correction and invincibility frames correct small timing and position errors in favor of what the player meant. Cited buffer lengths: 1 to 2 frames in an old Mario game, 0.23 s in Braid. In Disc Room, dangerous hit areas become active only after up to 50 ms.
- When: Actions with narrow timing. The spread of cited values (about 30 ms to 230 ms) shows that no single right value is known.
- Where: section III-A, section IV-C
- For: input, movement, combat

### GF-A01-F05: Hit stop and freeze frame are different tools
- Evidence: practice
- Says: Hit stop pauses only the objects that take part in the hit. A freeze frame halts the whole game. A near stop for a few frames is a milder variant (Holedown), and the length can follow the strength of the event (landing height in Samurai Gunn). Slow motion for longer passages is usually eased in and out.
- When: Choose the local form when other actors, other players or a running timer must go on.
- Where: sections III-B and III-C
- For: combat, orchestration, multiplayer

### GF-A01-F06: Screen shake with a direction and a curve says more than random shake
- Evidence: practice
- Says: A movement in the direction of the force, with a chosen decay, carries information about the event. Random displacement only says that something happened.
- When: Shake caused by an event with a direction (recoil, hit, landing). No study is cited for it.
- Where: section III-B
- For: camera, accessibility

### GF-A01-F07: Haptics are normally emphasis, not the only carrier of information
- Evidence: practice
- Says: Vibration usually strengthens something that is also seen or heard. Games that rely on it as a critical channel are exceptions.
- When: Any platform where vibration may be missing or switched off.
- Where: section III-B
- For: haptics, accessibility

### GF-A01-F08: Frame rate and physics step decide how reactive the controls can feel
- Evidence: practice
- Says: The authors name both as strong influences on responsiveness but do not go into values.
- When: Before tuning feel values: a value tuned at one physics step or frame rate may feel different at another.
- Where: section III-C
- For: input, movement

### GF-A01-F09: What the field does not know
- Evidence: experimental (list of open questions)
- Says: Most sources are developers who describe their own games. There are hardly any effect sizes. Speeding time up and instant replays are not researched, the part of sound is little reflected, and tools to design feedback are missing. Feedback that contradicts the rules of the game is expected to frustrate, but this is not measured.
- When: Label rules from this survey as practice, not as proven.
- Where: sections IV and V
- For: evaluation, audio

## Conflicts
- The survey treats juice as empowering. The controlled studies find a limit (GF-A03) and a loss of felt competence when effects do not depend on success (GF-A04).

## Follow up
- Swink, Game Feel (book), the main theoretical source of the survey
- Fasterholdt, Pichlmair, Holmgård, You Say Jump, I Say How High? Operationalising the Game Feel of Jumping, 2016 (DiGRA and FDG), measured jump parameters of platform games
