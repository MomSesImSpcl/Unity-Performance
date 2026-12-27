# Dash, roll, sprint, sudden stop, direction reversal

Fast changes of speed on the ground or in the air. Acceleration and code: [movement](../game-feel/movement.md). Dodging an attack with success or failure: [defend and damage](defend-damage.md).

## Dash (air dash, burst, blink with travel)

**Perception**: "I was there at once, in the direction I pointed." **Fits / not**: action and platform games. Not for slow or heavy characters, who need a step or a roll.
**Trigger**: the accepted press. The direction is taken from the stick at that moment, without input from facing. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **way**, full speed in the first step | 0 | 2 m in 0.2 s | 4 m in 0.18 s | 6 m in 0.18 s |
| **pose**, stretched along the way | 0 | lean | 10 % stretch | 25 % stretch |
| **sound**: sharp start, air | 0 | soft air | clear | with low layer |
| speed after the dash | end | walking speed | running speed | running speed × 1.2, fading in 0.2 s |
| trail or afterimages | 0 | none | trail 0.15 s | 3 to 4 images, gone in 0.25 s |
| freeze before it starts | 0 | none | none | 0.05 s (Celeste) |
| field of view wider | 0 | none | 3 degrees | 6 degrees, back in 0.3 s |
| vibration | 0 | none | 0.3 for 0.08 s | 0.6 for 0.12 s |
| ready again | when it is | none | tick and glint on the character | the same |

**Build**: speed = way / time, so that a change of the time keeps the way; the last step covers only what is left of it. Test the way with a shape cast and stop at the wall, sliding along it at flat angles. Gravity off until the end. No pose possible: a color from the first frame that fades in the last 0.1 s; a color switched off hard looks like a status effect [trial]. Trail and lines: [slash and dash trails](../particle-recipes/sword-slash.md). Invulnerability is a rule of the game: write down its first and last moment, and show it if it exists.
**Repeat, cancel**: a press during the dash is buffered for the end or for the end of the cooldown. Jump cancels it and keeps the speed only if that is planned. Teleport and hits clear the trail.
**Mistakes**: ramp at the start, so that it feels like fast running; freeze while the game already runs in slow motion; cooldown without a sign; the camera is left behind and jumps after.
**Check**: same way at 30 and 144 frames per second, in slow motion, against a wall and over a ledge.

## Roll (dodge roll, tumble)

**Perception**: "I got out of the way with my whole body." **Fits / not**: characters with weight, stamina games. Not for short corrections, where a side step is enough.
**Trigger**: the accepted press; at the latest at the first frame of a recovery that allows it. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **body moves**, fastest in the first third | 0 | 2.5 m in 0.7 s | 4 m in 0.6 s | 5 m in 0.55 s |
| **tuck**, turning quickest while small | 0.05 s | 0.35 s | 0.3 s | 0.25 s |
| **sound**: cloth, then ground contact | 0 and 0.15 s | cloth | cloth and gear | with breath |
| attack or jump possible | before the end | 0.2 s | 0.2 s | 0.25 s |
| running possible | before the end | 0.1 s | 0.15 s | 0.2 s |
| dust at contact and at the end | 0.15 s | none | 3 and 3 | 6 and 6 |

**Build**: the code owns way and direction, the animation is fitted to it ([root motion](../game-feel/animation-motion.md)). The character faces the way of the roll, or stays turned to the target with side and back rolls when a target is locked. Protected time is a rule of the game; one example, not a standard: 0.43 s from the first frame, measured by an outsider in a medium roll of Dark Souls 3.
**Repeat, cancel**: the second press waits in the buffer until the exit. What may interrupt it is a rule too, usually being thrown and dying. Without stamina: a refused answer or a short stumble, always the same one.
**Mistakes**: roll in the direction of facing instead of the stick; protected frames that end while the body is still small and fast, so that hits look unfair; camera bobs with the head.
**Check**: roll through an attack at the first and last protected moment and look at the picture: does it look like a miss?

## Sprint (running faster, start and end)

**Perception**: "I am giving everything." **Fits / not**: ways between events, chases. If players would always hold it, make the normal speed higher instead.
**Trigger**: button held or toggled (offer both) with the stick beyond 0.7. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **speed** against running | 0 | 1.3 times in 0.3 s | 1.5 times in 0.25 s | 1.7 times in 0.2 s |
| **body**: leans forward, longer steps | 0 | 5 degrees | 10 degrees | 15 degrees |
| **steps and breath** louder, faster | with the feet | steps | and cloth | and breath after 3 s |
| turning slower: a rule, only if the design wants it | 0 | none | 0.7 times | 0.5 times |
| field of view wider ([camera](../game-feel/camera.md)) | 0 to 0.3 s | none | 5 degrees | 8 degrees |
| camera lower or closer | 0 to 0.4 s | none | none | 5 % |
| dust behind the feet | with the feet | none | each second step | each step |
| lines at the edge of the screen | after 0.5 s | none | none | faint |

**Build**: advance the walk cycle by distance, so that feet do not slide at the higher speed. One value from 0 to 1 drives lean, sound, field of view and dust. Near posts, grass and walls [show speed](../game-feel/movement.md#speed-and-space) better than any effect.
**Repeat, cancel**: attack, aiming and a stop end it in 0.1 s. The field of view goes back in 0.3 s, also when the sprint ends by a hit or a cutscene.
**Mistakes**: only the number is higher and nothing else changes; field of view flickers when the button is tapped; head bob with no switch; running out of stamina without warning.
**Check**: a video without the character in it: can you see when the sprint begins?

## Sudden stop (braking from a run, skid)

**Perception**: "I stopped where I wanted, and I felt how fast I was." **Fits / not**: from running speed on. From walking nothing but a settling step.
**Trigger**: stick released or pulled back at more than 70 % of top speed. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **braking time** | 0 | 0.1 s | 0.12 s | 0.25 s with a slide |
| **foot planted**, body leans back | 0 | settle 0.15 s | 0.2 s | 0.35 s |
| **sound**: sole on ground | 0 | last step | short scrape | scrape by surface |
| hair, cloth, gear swing on | 0.05 s | 0.2 s | 0.3 s | 0.4 s |
| dust in front of the foot | 0 | none | 3 | 6 and a short mark |

**Build**: the velocity decides the stop; pose and loose parts continue after the character stands. All of it can be left by any input. In a precise platformer keep the time at 0.05 to 0.1 s and put the whole effect into the pose.
**Repeat, cancel**: new input starts from the current speed. Tapping the stick plays no skid: only above the speed threshold, and at most once in 0.4 s.
**Mistakes**: the skid clip holds the character for its full length; slide longer than the player expects near ledges; dust behind instead of in front.
**Check**: stop in front of a ledge ten times. Falls come from the player, not from a slide nobody could foresee.

## Direction reversal (turning around at full speed, skid turn)

**Perception**: "I threw my weight around." **Fits / not**: characters with momentum. In fast shooters and precise platformers turn at once and show only the lean.
**Trigger**: stick more than about 90 degrees away from the motion at more than 70 % of top speed. `0` = that frame.

| Part | Start | Calm | Standard | Strong |
| --- | --- | --- | --- | --- |
| **brake to 0** | 0 | 0.06 s | 0.1 s | 0.15 s |
| **plant foot, body turns** | 0 | 0.1 s | 0.15 s | 0.2 s |
| **push off** the other way | after the brake | 0.1 s | 0.1 s | 0.12 s with some speed at once |
| **sound** | 0 and push | step | scrape, step | scrape, hard step |
| dust at the planted foot | 0 | none | 4 | 8 |

**Build**: change the facing in the first frame (2D: flip the sprite), even while the body still slides: that is the visible answer. Let the camera wait until the character has gone about its own width the new way, or it swings back and forth ([camera](../game-feel/camera.md)).
**Repeat, cancel**: jump or dash during the brake start at once; a jump from here may be its own move. Wiggling the stick: below the speed threshold there is no skid.
**Mistakes**: character runs backward for some frames with the wrong facing; a blended turn that draws a wide curve off a ledge; steering by a fixed share per frame, which depends on the frame rate.
**Check**: change direction every 0.2 s: the character stays controllable and near its place.
