# Defense and damage: parry, shield block, dodge, taking damage, low health

What the player feels when an attack comes in. Telegraphs and fairness: [combat](../game-feel/combat.md); [hit stop](../game-feel/hit-stop-time.md). Form of the recipes: [reading recipes](reading-recipes.md).

## Successful parry (deflect, perfect block, counter window)

**Perception**: "I caught it, now it is my turn." **Fits / not**: a defense with a narrow window that opens the enemy; not for holding a shield.
**Trigger**: the rules accept the parry. `0` = contact of the weapons. The guard pose starts in the frame of the press, before it is known whether it works.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **guard pose** | press | 0.05 s | 0.05 s | 0.05 s |
| **high, ringing sound**, used for nothing else | 0 | short | 0.4 s | with tail, others lowered for 0.3 s |
| **attacker thrown off balance**, clearly open | 0 | 0.6 s | 0.8 s | 1.2 s |
| flash and outward spokes at the contact | 0 | small star | star, 0.1 s | star and ring |
| stop | 0 | none | 0.06 s | 0.1 s |
| vibration | 0 | 0.3 for 0.04 s | 0.6 for 0.06 s | 0.9 for 0.08 s |
| camera | 0 | none | none | slight push in, 0.15 s |

**Build**: length of the window and of the opening are rules: read them, do not set them from the clip. Contact effect: [slash and parry](../particle-recipes/sword-slash.md). Input during the stop counts, because the counterattack is pressed there. Multiplayer: guard pose at once, ring and stagger after the server.
**Repeat, cancel**: two attacks parried in one window: both attackers stagger, one stop. Pressed without an attack: guard pose and cloth sound, no ring.
**Mistakes**: sounds like a block; the flash covers the attacker, so the opening is not seen; the opening ends without a sign.
**Check**: sound only: can a listener tell hit, block and parry apart?

## Shield block (guard, armor holds)

**Perception**: "It held, and it cost me something." **Fits / not**: held defense, shields, energy barriers; the enemy that blocks uses the same signs.
**Trigger**: the rules report a blocked hit. `0` = contact.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **shield jolts** toward the holder and back | 0 | 0.1 s, 3 cm | 0.15 s, 6 cm | 0.2 s, 10 cm |
| **dull sound**, shorter than a hit | 0 | quiet | clear, by material | with low layer |
| **cost is visible**: stamina or shield value drops | 0 | bar | bar with a short lag | bar, shield cracks |
| holder slides back | 0 | none | 0.1 m | 0.3 m |
| sparks at the shield, not at the body | 0 | none | 4 | 8 |
| vibration | 0 | none | 0.3 for 0.06 s | 0.5 for 0.1 s |
| stop | 0 | none | none | 0.04 s, less than the same hit unblocked |

**Guard broken** is an event of its own, a level above: loud crack, arms fly open, clear time without defense.
**Build**: energy shields get a ring at the point of the hit: [shields](../particle-recipes/shields.md). The slide moves the character by its own movement code, so walls stop it.
**Repeat, cancel**: fast hits: the jolt restarts from the current pose, sound and sparks are capped. Letting go during the jolt is allowed.
**Mistakes**: red flash or blood although nothing was lost; the shield warns only when it breaks: make the state readable one hit earlier.
**Check**: block five hits without looking at the bar: did you know when it would break?

## Successful dodge (evade, roll through, perfect dodge)

**Perception**: "It went past me." **Fits / not**: the extra sign only when an attack would have hit; an ordinary dodge has its movement: [dash and roll](dash-roll-sprint.md).
**Trigger**: movement in the frame of the press. The sign for success: the rules found a hit and dropped it because of the protection. `0` = that moment.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **the dodge itself** | press | see dash and roll | same | same |
| **protection is visible as long as it lasts**: trail, light outline | press | none | thin trail | afterimages |
| **sound of the attack passing by the ear** | 0 | soft air | clear whoosh | whoosh, others lowered 0.2 s |
| attacker needs a moment to recover | 0 | by the rules | 0.3 s more | 0.5 s more |
| slow motion | 0 | none | none | 0.3 s at scale 0.4, perfect dodge only |
| vibration | 0 | none | 0.2 for 0.04 s | 0.4 for 0.06 s |

**Build**: protected time starts with the movement, not after a wind-up; the picture of the protection ends exactly with it. Longer recovery of the attacker is a rule: ask before you add it.
**Repeat, cancel**: several attacks through one dodge: one sign. Slow motion not again for 1 s.
**Mistakes**: the sign appears for each dodge, so it means nothing; the character looks away from danger but the hit volume stays behind; protection ends while the figure is still transparent.
**Check**: dodge too early, right, too late: three different results without looking at the health bar?

## Taking damage (player is hit, damage overlay, hurt)

**Perception**: "I was hit, from there, and that hard." **Fits / not**: single hits; for poison and fire a state with a quiet tick instead of a hit every second.
**Trigger**: health of the player has gone down. `0` = that frame. Strength = lost share of the health.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **own hurt sound**, no enemy uses it | 0 | short | by strength | with low layer |
| **reaction of the figure**, first person: view tilts away from the blow | 0 | additive, 0.15 s | 0.2 s, 2° | 0.3 s, 4° |
| **health bar** drops at once, the lost part follows | 0; lag 0.4 s | color | bar shakes 4 px | bar shakes 8 px |
| overlay at the edge, on the side of the attacker | 0 | none | up 0.04 s, down 0.45 s | same, stronger |
| vibration | 0 | none | 0.5 for 0.1 s | 0.8 for 0.2 s |
| stop (single player) | 0 | none | none | 0.05 s, large hits only |
| protected time after the hit | 0 | 1 s | 0.8 s | 0.5 s |

**Build**: overlay, curve and direction: [damage on the screen](../post-processing-recipes/gameplay-damage.md); without post-processing: [edge image](../shader-recipes/ui-meters.md). The middle of the screen stays clear, so that the attacker is visible. Protected time: figure at a steady 50 % or at most three blinks per second, ending with the protection. Small hits do not interrupt the player's own attack.
**Repeat, cancel**: the stronger overlay wins, never the sum. Ten hits in a second: one sound for all, slightly louder. Death: overlay goes into the death picture, vibration ends.
**Mistakes**: full red screen; a large saturated red flash (it has a stricter limit for photosensitive players than white); no direction; control taken away by each small hit; damage by a menu or fall with the same sign as an attacker.
**Check**: hit from the left behind: do you turn the right way? In gray and without sound: still noticed?

## Low health (critical state, heartbeat, red edge)

**Perception**: "I am in danger, do something." **Fits / not**: games where the player can act on it (heal, hide). In calm games color and icon of the bar are enough.
**Trigger**: a state of the health value, not an event. On below 35 %, full at 10 %, off above 40 %, so that it does not flicker at the limit.

| Part | Calm | Standard | Strong |
| --- | --- | --- | --- |
| **bar**: color and a second sign (icon, shape, slow pulse) | yes | yes | yes |
| **sound**: heartbeat or breath | none | about 1 per second, quiet | faster toward 10 % |
| edge of the screen | none | dark edge, small pulse | darker, less color in the scene |
| music and surroundings muffled | none | none | slightly |
| vibration with the heartbeat | none | none | 0.1 for 0.05 s |

**Build**: read it from the health value each frame, never from hit events: then healing, loading and rebirth end it by themselves. Values of the edge: [low health](../post-processing-recipes/gameplay-damage.md). One Volume of its own, the stronger of hit and low health wins.
**Repeat, cancel**: after about 10 s without a new hit go down to half strength, a new hit brings it back. The same warning over and over loses attention [study, not in games]; keep its meaning and vary the motion a little. Ends within 0.3 s when healed, at once at death and in the menu.
**Mistakes**: a loud beep that never stops; the edge hides enemies when the player needs to see most; still running after the respawn.
**Check**: play three minutes at 20 %: still readable, not annoying? Heal, die, load, open the menu: is it gone?

Sources: Sakurai, Thinking About Hitstop, 2015 (fan translation), https://sourcegaming.info/2015/11/11/thoughts-on-hitstop-sakurais-famitsu-column-vol-490-1/; SmashWiki, Hitlag, https://www.ssbwiki.com/Hitlag (blocked hits stop shorter); Spider-Man AI, https://www.gamedeveloper.com/programming/designing-ai-to-do-anything-a-spider-can-in-i-marvel-s-spider-man-i-; Halo Infinite season 1 outcomes, https://www.halowaypoint.com/news/season-1-outcomes-report; Xbox Accessibility Guideline 118, https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-118-photosensitivity; Anderson et al., 2016, https://doi.org/10.1080/07421222.2016.1243947 (abstract).
