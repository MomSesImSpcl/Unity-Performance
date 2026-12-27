# GF-D13: Input delay in For Honor (network fairness), Ubisoft, 2018

- Source: https://www.ubisoft.com/en-ca/game/for-honor/news-updates/4qgcoZf3m61lpWD8GlN4JO/input-delay-in-for-honor
- Read: whole (through a summarizing fetch)
- Kind: first-party developer
- Checked against the original: no

## Findings
### GF-D13-F01: Latency eats the defender's reaction window; a fixed small delay on attacks gives it back
- Evidence: practice
- Says: A fixed 33 ms delay on offensive inputs cuts what a defender misses of an attack at 100 ms latency from 100 to 66 ms. An earlier random 0/33/66 ms scheme (100 ms clock tick) was replaced.
- When: Online melee with reaction defense. Cost: attacks respond later.
- Where: whole post
- For: multiplayer, combat, input

## Conflicts
- None found.

## Follow up
- None
