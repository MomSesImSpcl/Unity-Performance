# Check game feel: contact sheet of frames, input latency, frame times, stress cases, A/B test, playtest

Open when an effect, a movement or an interface animation is built or changed, before you call it finished, and when somebody says "it feels wrong".

## What you can check, and what only a person can

| You, from frames, times and code | Only a person who plays |
| --- | --- |
| frames from input to first visible change; does all of the contact start in one frame | does it feel direct, heavy, good |
| order, length, peak, return to rest | does the sound fit, is it too loud, does it tire |
| is the next decision still visible, also in gray | vibration |
| repeat, overlap, pause, cancel, 30 and 120 frames per second | dizziness |
| frame times during the effect | was it understood without an explanation, is it fun |

- Code that compiles proves nothing here, and one screenshot shows no timing. Never report "feels good" or "checked by eye" for something you did not see.
- Answer in three lines: **seen in frames**, **checked in code only**, **open for a person** (with the question to ask).
- Judge input with the controller in the hand, not from a video: people who only watched noticed better animation that players did not notice [study, abstract], and a video hides the delay. Speed needs the camera of the game and things to compare it with.

## Capture the event in Play mode: contact sheet with frame numbers

Write down first what you expect ("pose in picture 0, contact in 7, peak in 9, rest by 30"). Then copy [FeelCapture.cs](../../templates/FeelCapture.cs) into a normal folder of the project (not Editor):

```csharp
FeelCapture.Begin(32, "Logs/hit.png"); // in the handler of the input; picture 0 is this frame
FeelCapture.Mark("contact");           // where the hit is reported
FeelCapture.Mark("sound");             // beside AudioSource.Play
```

- Run in Unity 6.7 in batch mode with URP 2D on Direct3D 12: 120 pictures, upright, right colors, 16.7 ms of game time apart. Not yet tried: the Game view with its UI, other pipelines and graphics APIs. Look there first whether the picture is upright and has the colors of the game.
- It writes a sheet about as wide as high, numbered row by row, and `Logs/hit.txt` with game time, real milliseconds and notes per picture. Marked pictures have a yellow number. 32 pictures at 60 per second show about half a second.
- To compare with the state before the event, call `Begin` a few frames earlier and `Mark("input")` in the handler. Needed when something runs on unscaled time (freeze, menu): creating 120 pictures takes about 0.4 s, which game time skips but unscaled time counts, once after picture 0.
- **Trigger it through the real input path** if you count the frames of the answer. A test that calls `Attack()` itself skips input reading and buffer.
- The Game view must be in front. A second Unity cannot open the same project: if a person has it open, ask them to press Play and do the action once, then read the files.
- Batch mode, without `-nographics`: it records `Camera.main`, or the camera you pass; Overlay UI is missing then.
- Release builds drop the calls, but take them out again when you are done.
- Longer than two seconds, or with sound: [Unity Recorder](../authoring/animation-cameras-recorder.md). A particle prefab alone, without Play mode: [effect capture](../particle-authoring/render-check.md). A look: [post-processing check](../post-processing-authoring/validation.md).

**Read the sheet.** First say what is in the pictures, then judge:

| Question | Fault if |
| --- | --- |
| Which picture shows the first change after the input? | pose or sound later than 0. A body moved by physics may follow 1 to 3 pictures later at 60 per second (step 0.02 s, Interpolate): [input response](input-response.md) |
| Are hit pose, flash and burst in the same picture, sound mark not earlier? | spread over several: more than one owner, or an event at the wrong time |
| Where is the peak? | in the middle or later: it reads as late |
| Does the last picture show the rest state (pose, size, color, camera)? | something is left behind |
| At the peak, are target, telegraph and landing place still visible? | hidden: smaller, shorter or behind: [visual feedback](visual-feedback.md) |
| Real milliseconds in the lines after the event? | one long frame at the first use only: something is loaded, compiled or created there: [spawning](../coding/spawning.md). The times include the capture, line 1 also its start: compare with a run without the event |

Fix the worst fault, one or two values, and capture again.

## Cases that break feedback

Run each one and look at the last picture and at the values after it:

1. **Ten times in two seconds**, then ten times with a stronger event in between: still readable, no growing size, offset, volume or particle count?
2. **Cancel** at each stage: damage, death, object disabled or returned to the pool, scene change.
3. **Pause in the middle**, and slow motion 0.3: what should stand stands, menus run, the right speed comes back: [time scale](hit-stop-time.md).
4. **30 and 120 frames per second**: `Begin(..., fps: 30)` and `fps: 120`. Compare at the same game time, not at the same picture: height, distance and end may differ by one frame, no more.
5. **Sound off, vibration off, options at 0, picture in gray** (Saturation -100), one at a time: is the message still there? [Options](comfort-options.md)
6. **Weakest device and quality level**: which part disappears first? It must not be the message.
7. **Online**: with delay and loss, on the second player's screen as well: [network tests](../networking/testing-debugging.md).

## Measure real delay from hand to screen

Unity cannot see the whole way (device, queued frames, display). A person films finger and screen together with the slow motion of a phone (240 pictures per second give steps of 4.2 ms, 60 only 16.7 ms), in a build and not the Editor, television in game mode, and counts pictures from the button down to the first change; ten presses, average and worst. Compare with a game that feels right on the same device. A press without any answer is a lost input, not delay: look for that first. Which values matter: [input response](input-response.md).

## Compare two versions without fooling yourself

- One difference only, switched while the game runs, named A and B. Order by chance, every tester plays both.
- **Do not say which one is new or what changed.** Players who were told of a feature that did not exist felt more immersed [study, abstract].
- Ask the same question after each, and offer free play at the end: how long they go on by themselves says more than the rating. In one study with 1,699 players rated enjoyment did not predict this time [study].
- You are not blind either. Write down before you look which picture should differ and how; if the sheets show no difference there, there is none.

## What to ask playtesters

Watch first and say nothing. People who never saw the game notice more than the team, which gets used to shake and speed. Then:

- "What just happened?" "How do you know?" "Why did you lose?" "What would you do next?"
- "Did anything happen that you did not do, or did a press do nothing?"
- "Did your eyes, head or stomach feel uncomfortable?" Make it easy to say yes.

Not "is it juicy, heavy, satisfying?": such words mean something else to everyone. Turn an answer like "weak" or "floaty" into something visible (table below) before you change values.

## Common faults: symptom, cause, page

Look in this order: device and input, code that answers, camera and space, then effects. Effects do not repair the first three.

| Symptom | Usual cause | Page |
| --- | --- | --- |
| feels late, although fast | first frames show no change; peak in the middle; silence at the start of the clip | [input](input-response.md), [plan](feedback-plan.md), [sound](sound.md) |
| presses are lost | read in `FixedUpdate`, or during a lock without a buffer | [input](input-response.md) |
| floaty | slow stop, weak fall, camera that lags | [movement](movement.md), [jump](jump.md) |
| hit is weak | target does not react; sound thin or late. Try a better sound before a new animation | [combat](combat.md), [sound](sound.md) |
| everything is loud, hits are unclear | the swing is as strong as the hit | [plan](feedback-plan.md) |
| looks heavy in one part, light in the next | pose, sound, dust and shake name different weights. List what each one suggests and change the one that contradicts | [plan](feedback-plan.md) |
| giant looks like a small creature | it moves too fast for its size | [animation](animation-motion.md) |
| object grows or wanders after many repeats | the tween starts from the current value and has no rest value | [easing](easing.md) |
| game stays slow or leaves the pause | two scripts save and restore `Time.timeScale` | [hit stop](hit-stop-time.md) |
| different at 30 and 120 frames per second | `Lerp` with a fixed factor per frame | [easing](easing.md) |
| hit plays twice | animation event, collision and damage code all play it; or prediction and server | [plan](feedback-plan.md), [multiplayer](multiplayer.md) |
| warning is overlooked | it does not look like what the player watches for, or it covers itself with others | [plan](feedback-plan.md) |
| fine alone, noise in a fight | no limit per channel | [plan](feedback-plan.md) |
| makes dizzy | shake, automatic camera, zoom, blur | [camera](camera.md), [options](comfort-options.md) |

## If you cannot capture

Say so. Then check what code and assets can show: one owner per event, start in the handling frame, sum of delays (transition, clip offset, wait), where the curve peaks, what every ending resets. Ask the user for one recording at 60 frames per second, or for a yes or no to two or three questions from the first table, with the exact place and action.

Sources: Swink, Game Feel, chapters 1, 2, 5, 8, 9 and 15; Kao et al., How does Juicy Game Feedback Motivate?, 2024, https://doi.org/10.1145/3613904.3642656; Denisova, Cairns, placebo in games, 2015, https://doi.org/10.1145/2793107.2793109 (abstract); Normoyle, Jörg, animation and responsiveness, 2014, https://doi.org/10.1145/2668064.2668087 (abstract); Unity: [WaitForEndOfFrame](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/WaitForEndOfFrame.html), [CaptureScreenshotIntoRenderTexture](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ScreenCapture.CaptureScreenshotIntoRenderTexture.html).
