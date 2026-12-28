# PCL1: Planner with bit facts, clips played by code, log lines in the game

- URL: own measurements and tests; public pages per finding
- Retrieved: 2026-12-27; Unity 6000.7.1f1
- License: own code
- Status: done

Setup: Windows 10 x64 release players (IL2CPP Master, CoreCLR), i7-5930K, GTX 1080 Ti (driver 32.0.15.7640), D3D12, 32 GB; Unity 6000.7.1f1, URP 17.7. Garbage is counted on CoreCLR: an IL2CPP release player reads only the growth of its heap, which hides small garbage. "Own test": .NET console program with the printed classes. Costs stand on the pages.

## Findings

### PCL1-F01: a table of rules, planned backwards from the goal, gives the cheapest plan for every state
- Claim: the first matching rule names the first action of a cheapest plan, its cost is the lowest possible, and "no rule" means that the goal cannot be reached.
- Conditions: needs and promises are bits, costs are 0 or more, the table is complete.
- Evidence: own test, 600 random worlds of 8 facts at random bit positions and 8 to 19 actions, all 153,600 states compared with the cheapest cost by relaxation until nothing changed: 0 wrong costs, 0 wrong "no plan" (53,656 states without one), 0 failed walks through the plan. The search for one state gave the same answers.

### PCL1-F02: a table cut off by the cap is still right for every state it answers
- Claim: each state whose cheapest plan costs less than the last rule has its rule, with the right cost.
- Conditions: rules are found cheapest first.
- Evidence: own test, 508 tables cut to half of their rules: 0 wrong costs, 0 near states without a rule.

### PCL1-F03: a plan from the table cannot go in a circle
- Claim: each step leads to a state that an earlier rule answers.
- Conditions: the action does what it promises. Cost 0 is allowed.
- Evidence: follows from the build: a rule is made from an earlier one, and after its action the state matches that earlier rule. Own test: longest plan 9 steps in 600 worlds.

### PCL1-F04: the size of the table depends on how the actions combine
- Claim: 42 rules for a designed world of 12 facts and 15 actions. Random worlds, 20 per size: median 4 to 18 rules, largest 22 (12 facts, 15 actions), 68 (16, 20), 816 (24, 30), 199 (32, 40), 776 (48, 60). Random worlds of 48 facts and 60 actions with 1 to 3 needs per action went over 3,000 rules in 5 of 12 cases.
- Conditions: 0 to 3 needs and 1 to 2 promises per action, goal of 1 or 2 facts.
- Evidence: own test; the counts do not depend on the machine.

### PCL1-F05: `(facts & rule.Mask) == rule.Value` tells whether the rest of the plan still works
- Claim: mask and value of a rule hold every fact that the remaining plan needs and does not make true itself.
- Conditions: a cheaper plan can have become possible without breaking this one.
- Evidence: follows from the backward step (needs of the action, plus what the later steps need and the action does not change); the walk test of PCL1-F01 uses it.

### PCL1-F06: `1 << 32` is 1
- Claim: C# uses only the lowest 5 bits of the shift count for an `int`, 6 bits for a `ulong`.
- Evidence: C# language reference, bitwise and shift operators, `https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators`.

### PCL1-F07: a graph has to be destroyed by its owner
- Claim: `PlayableGraph.Destroy` destroys all its playables and outputs; without it Unity reports an error.
- Evidence: [Playables-Graph](https://docs.unity3d.com/6000.7/Documentation/Manual/Playables-Graph.html). Probe row "character destroyed, graph not" for a graph whose character is gone.

### PCL1-F08: time of a graph
- Claim: a new graph runs on the audio clock until `SetTimeUpdateMode(DirectorUpdateMode.GameTime)`; time moves between `Update` and `LateUpdate`; `SetTime` sets the time for the next evaluation; `Stop` ends the automatic time; `UnscaledGameTime` for graphs that run while the game is paused; `Manual` with `Evaluate`.
- Evidence: [Playables.PlayableExtensions.SetTime](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Playables.PlayableExtensions.SetTime.html), [Playables.PlayableGraph.Stop](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Playables.PlayableGraph.Stop.html), [Playables.DirectorUpdateMode](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Playables.DirectorUpdateMode.html).

### PCL1-F09: `IsDone` needs a duration
- Claim: the flag becomes true when the time reaches the duration, if a duration is set.
- Evidence: [Playables.PlayableExtensions.IsDone](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Playables.PlayableExtensions.IsDone.html). Probe row "clip of 1 s after 1.3 s".

### PCL1-F10: layers
- Claim: a mask is turned into a layer mask when `SetLayerMaskFromAvatarMask` is called and has to be set again after a change; layers override by default; an additive layer takes the pose at time 0 of the clip as its reference unless the Editor sets another.
- Evidence: [Animations.AnimationLayerMixerPlayable.SetLayerMaskFromAvatarMask](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animations.AnimationLayerMixerPlayable.SetLayerMaskFromAvatarMask.html), [Animations.AnimationLayerMixerPlayable.SetLayerAdditive](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animations.AnimationLayerMixerPlayable.SetLayerAdditive.html), [AnimationUtility.SetAdditiveReferencePose](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/AnimationUtility.SetAdditiveReferencePose.html).

### PCL1-F11: `CrossFade` is normalized, `CrossFadeInFixedTime` in seconds; the hash saves the string work
- Evidence: [Animator.CrossFade](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator.CrossFade.html), [Animator.CrossFadeInFixedTime](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator.CrossFadeInFixedTime.html).

### PCL1-F12: a controller can be an input of a graph
- Evidence: [playables-ex-blend-clip-controller](https://docs.unity3d.com/6000.7/Documentation/Manual/playables-ex-blend-clip-controller.html) (`AnimatorControllerPlayable.Create`). Probe row "controller inside a graph".

### PCL1-F13: cost statements of the manual
- Claim: no cost for an Animator without a controller; a layer of weight 0 is skipped; a single clip without blending can be slower than the legacy system.
- Evidence: [MecanimPeformanceandOptimization](https://docs.unity3d.com/6000.7/Documentation/Manual/MecanimPeformanceandOptimization.html) (vendor statement). Own figures: probe rows "cost 500 characters".

### PCL1-F14: `OnDestroy` is called only for objects that were active before
- Evidence: [MonoBehaviour.OnDestroy](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/MonoBehaviour.OnDestroy.html). Probe row "OnDestroy calls".

### PCL1-F15: a change of `applyRootMotion` at run time initializes the Animator again
- Evidence: [Animator-applyRootMotion](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Animator-applyRootMotion.html).

### PCL1-F16: known only from the probe
- `Animator.speed` and `AnimatorUpdateMode` against a graph, events after one or two `SetTime`, events and cost of clips at weight 0, weights that do not add up to 1, bones without a curve, pose after `Stop`, time out of view, a fade cut half way, a state called again each frame, an output that got its source too early.

### PCL1-F17: `logMessageReceivedThreaded` comes on any thread, also at the same time, and includes the main thread
- Claim: the handler must be thread safe and may use only Unity APIs that other threads may call; `logMessageReceived` comes only on the main thread; both also come with an own `ILogHandler`.
- Evidence: [Application-logMessageReceivedThreaded](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Application-logMessageReceivedThreaded.html), [Application-logMessageReceived](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Application-logMessageReceived.html).

### PCL1-F18: lock, copy, take once per frame loses nothing but the counted lines
- Claim: 4 threads with 10,000 lines each: 40,000 received with room for all; with room for 256 per frame received plus dropped is 40,000; no line twice, order within each thread kept.
- Evidence: own test outside Unity; in the player probe row "log 4 threads".

### PCL1-F19: Unity's console in the player
- Claim: only in development builds, opens at the first error; `Debug.developerConsoleEnabled` turns it off.
- Evidence: [Debug-developerConsoleEnabled](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Debug-developerConsoleEnabled.html), [Debug-developerConsoleVisible](https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Debug-developerConsoleVisible.html).

### PCL1-F20: number text depends on the culture
- Claim: `float.Parse("1.5")` gives 15 with a German culture, because the point separates thousands there.
- Evidence: .NET documentation of `Single.Parse`; own test with `de-DE` and `InvariantCulture`.
