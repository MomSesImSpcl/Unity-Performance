# ARC2: architecture decisions in Unity C#

- URL: several, named per finding. Main ones: Unity Manual and Scripting Reference (offline, 6000.6.11f1), Unity's how-to pages and the "Design patterns" course on Unity Learn, Unity's sample projects, Microsoft Learn, gameprogrammingpatterns.com, git-amend video transcripts
- Retrieved: 2026-12-24 and 2026-12-25; version/revision: Manual 6000.6.11f1; Addressables manual 4.2; Unity Learn course "Design patterns" (last updated 2026-08-04, labelled Unity 6.0); C# language specification (page of 2026-12-15); R3 readme (main branch); videos: auto-generated captions
- License: not stated for most; described in own words only
- Status: done (nothing was run in Unity; what is unverified is listed at the end)

How to read it: every finding has a **Sentence** (ready to paste) and a **Where** (page and heading in `knowledge/coding/` unless another folder is named). "Video" marks an opinion from a video. A video claim is kept only where Unity's documentation, a second source or plain reasoning from how the engine works supports it, and the finding says which.

## The ten decisions at a glance

What the pages already say is linked, not repeated.

| Decision | What decides | What it costs later | Already in the pages | Gap |
| --- | --- | --- | --- | --- |
| 1. Where logic and data live | needs callbacks or a Transform; differs per instance; must be testable | logic in an asset is shared by all users; a base component hides its own event methods | new-class "One job per class", scriptableobjects "ScriptableObject or component field", "Runtime changes ...", systems "ScriptableObject, component or singleton" | F01, F02, F03 |
| 2. How systems talk | who knows whom; is it a fact or a value; is an answer or an order needed | each step away from the direct call makes "who reacts?" harder to answer | systems "Direct call, event or mediator", timers-events "Which mechanism", scriptableobjects "Event channel" | F04 to F10 |
| 3. Variants | only values, parts, or behaviour differ; how many places ask for the type | subclasses inherit what they do not need; a class per value | systems "Many variants ...", scriptableobjects "Type object ...", spawning "Factory, builder or flyweight" | F11, F12, F13 |
| 4. Behaviour | number of states and transitions; independent dimensions; must it return to where it came from | transitions grow faster than states | state-machines "State machine", ai-behavior (other branch) | F14 to F18 |
| 5. Scenes and start-up | does something outlive a level; do several people edit | objects land in the wrong scene; references across scenes cannot be saved | scenes (whole page), startup-scene-transitions | F19, F20, F21 |
| 6. Loading content | fixed or updated content; local or remote; size of what one reference pulls in | changing the content system touches every loading call and the build | spawning "Pool, instantiate or load", asset-bundles-content, assets-memory | F22, F23, F24 |
| 7. GameObjects or Entities | number of similar objects, work per object, prediction in netcode | rewrite | ecs "When Entities is the better choice, and when not" (complete) | only F25 |
| 8. UI | size and lifetime of the screen; is there logic worth a test | more classes per screen; data binding costs setup and per-frame checks | design-patterns "Plain component or MVC, MVP, MVVM for UI", ui, ui-toolkit-binding | F04, F26 |
| 9. Undo, modifiers, abilities, visitor, chain | is the state small; does order change at runtime; is the set of types closed | every write must go through the command; layers cannot be taken out of the middle | state-machines "Command, undo and redo", design-patterns "Buffs and equipment" | F12, F27, F28, F29 |
| 10. Hard to undo | is the choice stored in assets, saves or public signatures | see F30 | draft of architecture.md "Decide yourself or ask first" | F30 |

## Findings

### Decision 1: where logic and data live

### ARC2-F01: Unity calls only the most derived `Awake`, `OnEnable`, `Start` ...; a base class loses its own without a warning
- Topics: unity-compat
- Claim: when base and derived component both declare `private void Awake()`, only the derived one runs. The compiler says nothing, because two private methods with the same name do not conflict.
- Mechanism: Unity looks the event method up by name on the object's type and finds the most derived one. A private base method cannot even be called from the derived class.
- Conditions: every abstract or shared `MonoBehaviour` or `ScriptableObject` base that uses an event method. A `sealed` class needs none of it.
- Applies to: all backends.
- Unity 6.6: available as is. Unity's own bases follow the pattern: the page for custom Adaptive Performance scalers and `Tilemaps.TileBase.OnEnable` show `override` plus the `base.` call (offline docs 6000.6.11f1). The general rule is not written on the `Awake` page.
- Evidence: E1 for the pattern; the skipped base method is reported by users since 2009 (discussions.unity.com/t/7183 and /t/25421) and by a public C# guide for Unity (kybernetik.com.au/cs-unity/docs/introduction/methods/messages). Not run here.
- Overlaps: none found (searched `base.Awake`, hidden, `protected virtual`).
- Where: systems "Abstract base class or interface", new bullet.
- Sentence: "**Event methods in a base component**: declare `Awake`, `OnEnable`, `OnDisable` and `OnDestroy` as `protected virtual` and call `base.` first in every override. A `private` one in the base is skipped without a warning as soon as a subclass has a method of the same name, so its registrations never happen."

### ARC2-F02: One shared ScriptableObject can exist twice in a build, and then a channel or runtime set silently stops connecting
- Topics: unity-compat, memory-layout
- Claim: a Player build and a content build (AssetBundles, Addressables, content directory) each contain their own copy of everything they reference directly. Two copies are two objects. A channel, runtime set or shared runtime value referenced from a Player scene and from an addressable prefab is then two assets: raising one does not reach the listeners of the other. It works in the Editor and fails only in the build.
- Mechanism: Manual "Avoiding asset duplication" (6000.6.11f1, `assets-avoid-duplication.html`): assets are not shared between builds, and duplicated dependencies are separate instances. The same page advises one start scene in the Player build and everything else in the content build.
- Conditions: only projects that load content from a content build. Read-only data only costs memory; state and events break.
- Applies to: all backends.
- Unity 6.6: E1 from the Manual. A user report shows the symptom, channels that fire in the Editor but not in the build, without an exception (discussions.unity.com/t/1547615; no reply by Unity).
- Evidence: E1 (duplication and separate instances); the failed event is reasoning plus the user report.
- Overlaps: asset-bundles-content.md (duplicates as a size problem only); ARC1-F24 (same duplication, also for prefabs used by a scene in the build). New here: what it does to state and events.
- Where: scriptableobjects "Event channel", new bullet; link from "Runtime set".
- Sentence: "**With Addressables, AssetBundles or content directories**: the Player build and each content build hold their own copy of an asset that both reference. A channel or runtime set is then two objects, and events stop arriving in the build although they work in the Editor. Keep only the boot scene in the Player build and put every channel into the content build, in a group of its own."

### ARC2-F03: An asset holds the definition; whatever has a target, a timer or a counter is created per use
- Topics: unity-compat
- Claim: an ability asset or a `[SerializeReference]` effect list that stores its target or its remaining time is shared by everyone who uses it. The second cast overwrites the first.
- Mechanism: a reference to an asset, or to an object inside it, is one object for all users.
- Conditions: effects over time, abilities with a wind-up, cooldowns. Not for instant effects that take everything as parameters.
- Unity 6.6: available as is.
- Evidence: two independent sources. Unity's Boss Room sample creates an instance of the action asset per use, keeps the instances in a pool per action id and resets them on return (`Action/ActionFactory.cs`, main branch, read 2026-12-25). Video "Using C# Generic Interfaces for Flexible, Long Running Effects" (youtu.be/L0cXb-ettK4) stores the target in the shared effect; the later video on targeting (youtu.be/aZanRrhBg-8) replaces that by one creation per target.
- Overlaps: scriptableobjects "Type object, strategy asset or subclass" says that `Use` keeps per-user state on the caller. That covers a cooldown, not an effect that runs on several targets.
- Where: scriptableobjects "Type object, strategy asset or subclass", new bullet.
- Sentence: "**Effects and abilities that last**: the asset is only the definition (values, duration, icon). Each use creates its own running object with target, source and end time: a struct in a list, or a pooled instance. A target or timer stored in the asset is shared, so the second cast overwrites the first."

### Decision 2: how systems talk

### ARC2-F04: An event has no memory: who listens later never learns the current value
- Topics: csharp-general
- Claim: a health bar or HUD that is created, enabled or loaded after the last change shows nothing until the next change. Raising the start value in `Start` only works while every listener subscribed in `Awake` or `OnEnable` of the same scene.
- Mechanism: a delegate calls the subscribers it has now and keeps nothing.
- Conditions: listeners with a shorter life than the sender: screens, additively loaded UI scenes, pooled objects. Not for one-time facts ("enemy died").
- Unity 6.6: available as is. R3's `ReactiveProperty` solves it by sending the stored value on subscribe and skipping equal values (R3 readme).
- Evidence: reasoning from the language, plus the workaround seen in the video on event channels (youtu.be/h8ZAOWY_5LA) and the R3 readme as second source.
- Overlaps: ui.md has "refresh them once when they are enabled again" for views only.
- Where: systems "Direct call, event or mediator", new bullet under "Event discipline"; one line with link in scriptableobjects "Event channel".
- Sentence: "**A value is not an event.** An event is for something that happens once. A value that others show or check (health, score, selected item) lives in one model with a getter and a changed event, and a listener reads the getter once right after it subscribes. Otherwise a screen that opens later stays empty until the next change."

### ARC2-F05: Listeners of one event must not depend on each other
- Topics: csharp-general
- Claim: if listener A changes the score and listener B of the same event shows the score, B may run first. The video waits one frame to hide this.
- Mechanism: C# events call in subscription order, which follows the order of `OnEnable`, and that is not fixed between scripts. An SO channel that walks its list backwards even reverses it.
- Conditions: two or more listeners, one of which writes what another reads.
- Unity 6.6: Manual `script-execution-order.html`: scripts with the same order value have no defined order, and it can differ between builds and machines.
- Evidence: E1 for the order; the case is from the video on event channels.
- Overlaps: systems "Event discipline" (fact, not order) does not mention it.
- Where: systems "Direct call, event or mediator", new bullet.
- Sentence: "**No listener reads what another listener of the same event changes**, because their order is not defined. The owner changes its state first and then raises its own event with the new value (`EnemyDied` → score model → `ScoreChanged` → UI). Waiting one frame only hides the problem. Need a fixed order: one method that calls the steps in order."

### ARC2-F06: What each mechanism costs when you look for a bug
- Topics: csharp-general, unity-compat
- Claim: each step away from the direct call removes one way to find out who reacts.
  - Direct call: call stack, "find references", works in every debugger.
  - C# event: "find references" on the event shows all subscribers in code; a breakpoint at the raise steps into them.
  - `UnityEvent`: the listener is stored in a scene or prefab. A code search says the method is unused, so it gets renamed or deleted.
  - SO channel: code shows only the channel type, not which asset. Who raises and who listens stands in scenes and prefabs, so you search for references to the asset. Needs the Raise button and a listener list in the Inspector.
  - Bus by type: search the event type; nothing in the Inspector shows a connection.
- Conditions: matters most for people who did not write the code, and for agents: an agent that searches only `.cs` files misses the asset wiring.
- Evidence: Unity's how-to page on event channels recommends the Inspector listener list and the raise button and warns that a channel can connect anything with anything (unity.com/how-to/scriptableobjects-event-channels-game-code, no date). A community package and forum users name the lost traceability as the main drawback (discussions.unity.com/t/1535249, users, not Unity staff). Unity's older page asks for a debugging plan before a feature counts as done (unity.com/how-to/architect-game-code-scriptable-objects, January 2020).
- Overlaps: scriptableobjects "Event channel" has the Raise button and the log.
- Where: scriptableobjects "Event channel", new bullet; review.md if a rule about deleting unused code exists there.
- Sentence: "**Before you rename or delete a method, or say that nothing uses an event**, search the scenes, prefabs and assets too: `UnityEvent` targets are stored by method name, channel links by asset GUID. A search in the `.cs` files finds neither."

### ARC2-F07: An event bus makes things worse in four cases
- Topics: csharp-general
- Claim: do not use a bus, or a channel, when (a) there is one sender and one receiver that already know each other or share an owner; (b) the sender needs an answer or a fixed order; (c) the event concerns one object, such as one enemy's health bar, because every listener then filters every message; (d) it carries requests ("play this", "open that").
- Mechanism: a bus is a global variable with subscribers. It hides who depends on whom, and a handler that raises further events can build a loop. In a queue such a loop does not even overflow the stack, it just runs on.
- Conditions: it pays off for facts that several unrelated systems need (achievements, analytics, audio) and where no owner stands above the parts.
- Evidence: gameprogrammingpatterns.com/event-queue.html (queue as global state, feedback loops, use it only to separate sender and receiver in time, otherwise an observer is enough); the guide of a channel package says no channels for per-instance state, for requests that need an answer and for events every frame (tang3cko.github.io/ReactiveSO-docs/en/guides/event-channels, read 2026-12-25). The video on the event bus names none of these limits.
- Overlaps: systems "Direct call ..." (fact, not order), timers-events (one bus per purpose).
- Where: systems "Direct call, event or mediator", new bullet.
- Sentence: "**No bus and no channel** for one sender with one receiver, for something that needs an answer or an order, or for the events of a single object (one enemy's health): use a call, or a C# event on that component. A bus is for facts that several unrelated systems want. A handler never raises further events on the same bus without a look at possible loops."

### ARC2-F08: A channel asset is one channel for all instances of a prefab
- Topics: unity-compat
- Claim: 50 enemies that reference the same `HealthChanged` asset all raise the same channel. Every health bar reacts to every enemy.
- Mechanism: the prefab stores a reference to one asset; instances share it.
- Conditions: any channel on something that exists more than once, also two local players.
- Evidence: reasoning from serialization; Unity's observer tutorial passes an instance id as the way out (Unity Learn, course "Design patterns", 2026-08-04).
- Overlaps: none. The draft of architecture.md says "both live in different scenes or prefabs: channel" without this limit.
- Where: scriptableobjects "Event channel", new bullet; also in the row "How two systems talk" of architecture.md: add "and there is only one sender of its kind".
- Sentence: "**One asset is one channel for every instance** of a prefab. Events of a single object are a C# event on its component; the health bar gets that component from whoever creates it. Use a channel only for something that exists once, or pass the sender as payload when listeners want all of them (a kill counter)."

### ARC2-F09: One listener that throws stops all listeners after it
- Topics: csharp-general
- Claim: when a subscriber throws, the later ones are not called, and the code after the raise does not run either.
- Mechanism: C# language specification, section 21.6: methods further down the invocation list are not invoked.
- Conditions: matters for events with listeners from different systems (save, achievements, UI). Inside one feature an exception is a bug to fix, not to isolate.
- Unity 6.6: available as is; `GetInvocationList()` allocates an array, so not on frequent events.
- Evidence: E1 (specification, learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/delegates, page of 2026-12-15); also Q01-F04.
- Overlaps: Q01-F04 was never moved into a knowledge page.
- Where: timers-events "Which mechanism", new bullet.
- Sentence: "**A listener that throws stops every listener after it**, and the rest of the method that raised the event. So change your own state completely before you raise. For a bus shared by unrelated systems, keep the listeners in a list and call each inside `try`/`catch` with `Debug.LogException`; not for events that run per frame."

### ARC2-F10: A mediator is for rules between parts, and it grows
- Topics: csharp-general
- Claim: a mediator pays when several equal parts follow common rules (a menu whose tabs, buttons and preview depend on each other). If it only forwards calls, the parts can call each other's owner directly. Every new rule lands in it, so it tends to become the class that knows everything.
- Conditions: split it when it serves two groups of parts that never talk to each other.
- Evidence: video "Mediator Pattern" (youtu.be/rRsfikzuobQ) for the growth, supported by the existing rule for facades in design-patterns. Weak.
- Overlaps: systems table row "Peer modules collaborating"; design-patterns "One entry to a complex subsystem: facade".
- Where: no new sentence needed. If one is wanted, in systems "Direct call, event or mediator": "A mediator holds the rules between its parts; one that only forwards calls is removed, one that serves two unrelated groups is split."

### Decision 3: variants

### ARC2-F11: One `switch` is fine, the same `switch` in a second place is the signal
- Topics: csharp-general
- Claim: a `switch` over a small closed set in one place, or inside a factory, is simpler than classes. The cost comes when the same set is asked in several files: each new variant must be added in all of them.
- Mechanism: the compiler warns about a missing case only in a `switch` expression without a discard arm (CS8509), not in a `switch` statement. When all named values of an `enum` are handled it still warns about unnamed ones (CS8524), so that second warning has to be switched off for the pattern to be usable.
- Conditions: closed set and one place: `switch`. Second place, or designers add variants: move values into the type object and behaviour into a strategy.
- Evidence: video "Don't Let These 4 Code Smells ..." (youtu.be/fPZB8oLLcRU) names both exceptions; Microsoft's pattern-matching article confirms the missing-case warning for switch expressions (learn.microsoft.com, 2026-09-25; the two warning numbers: search excerpt of its page "pattern matching warnings" and a Roslyn issue); Unity's factory tutorial says few product types do not justify the extra classes (Unity Learn, 2026-08-04).
- Overlaps: systems "Many variants of one thing" gives the order table, strategy, state, but not the trigger for leaving the `switch`.
- Where: systems "Many variants of one thing", before item 1.
- Sentence: "**Leave a `switch` alone** while it is the only place that asks for the type, or while it sits in the one factory. When a second file needs the same cases, move the values into the asset or table and the behaviour into a strategy, instead of writing the second `switch`. For a closed `enum` that returns a value, a `switch` expression without `_` makes the compiler name a value nobody handles (CS8509); disable only CS8524, which complains about unnamed values."

### ARC2-F12: Parts that must match belong in one asset; most factory classes are not needed
- Topics: csharp-general, unity-compat
- Claim: if a skeleton weapon, sound and model are chosen in three separate fields, someone will mix them up. One definition asset per family keeps them together. A factory class per product adds nothing when the prefab or the definition can be referenced directly. A builder that calls `new GameObject` and `AddComponent` rebuilds in code what a prefab stores.
- Mechanism: `AddComponent` runs `Awake` (and `OnEnable`) at once, before the builder has set any value.
- Conditions: factory only if creation has real steps (pool, dependencies, loading). Builder for plain C# objects with several optional values, and for test data.
- Evidence: Unity's factory tutorial (few product types: not worth it); videos on factories and builders (youtu.be/s1Pa48sxjck, youtu.be/Z1CDJASi4SQ, youtu.be/Wud_ooJKdzU), of which the second shows a factory per product as a negative example; `AddComponent` order from Unity's lifecycle.
- Overlaps: spawning "Factory, builder or flyweight".
- Where: spawning "Factory, builder or flyweight", two lines below the table.
- Sentence: "**Things that must match** (model, sounds, stats of one enemy family) are fields of one definition asset, not separate choices. **No builder for GameObjects**: use a prefab or prefab variant. `AddComponent` runs `Awake` immediately, before the builder has set anything; if code must add a component, pass the values through an `Init` method and do nothing in `Awake` that needs them."

### ARC2-F13: Optional parts are components, not null fields and not empty overrides
- Topics: csharp-general
- Claim: fields that are null on most prefabs, and overrides that do nothing or throw, show that two things live in one class.
- Conditions: from the first field group that only some instances use.
- Evidence: video on code smells (temporary field, refused bequest), supported by the existing Liskov rule.
- Overlaps: systems "Abstract base class or interface" (Liskov) covers the override half. The field half is missing.
- Where: design-patterns "Components or an inheritance tree", new bullet.
- Sentence: "**A group of fields that is empty on most prefabs** is a component of its own: put it only on the prefabs that need it and let the owner ask once with `TryGetComponent`."

### Decision 4: behaviour

### ARC2-F14: A transition requested during a transition breaks a simple state machine
- Topics: csharp-general
- Claim: if `Enter`, `Exit` or a listener of the state-changed event calls `TransitionTo`, the second change runs inside the first. The outer call then continues with old values: listeners get the events in the wrong order, or `Enter` of a state runs that is no longer current.
- Mechanism: plain nested calls.
- Conditions: every machine built as in state-machines "State machine", because that shape raises an event for UI, audio and animation.
- Evidence: reasoning from the shape on our page; the video on hierarchical machines (youtu.be/c-XoTg6Fba4) keeps a pending request for the same reason.
- Overlaps: state-machines "State machine" does not mention it.
- Where: state-machines "State machine", in the first bullet or right after it.
- Sentence: "**`TransitionTo` only stores the request** (`_next`); the machine applies it after the current `Tick`, and in a loop while a new request came in during `Enter`. A direct call from `Enter`, `Exit` or a state-changed listener would start a second change in the middle of the first. Limit the loop (for example 8 changes per frame) and log an error, so two states that send each other back do not hang the game."

### ARC2-F15: Two independent questions need two machines
- Topics: csharp-general
- Claim: "how does it move" and "what does it hold" in one machine gives a state for every combination (3 × 4 = 12 states). Two machines give 3 + 4.
- Conditions: the dimensions are really independent. If they block each other in one or two cases, one machine asks the other. If they block each other in most cases, it is one machine.
- Evidence: gameprogrammingpatterns.com/state.html, "Concurrent State Machines" (n × m against n + m, and simple checks between the machines).
- Overlaps: none found.
- Where: state-machines "State machine", new bullet.
- Sentence: "**Independent dimensions get one machine each** (movement and weapon, body and upper body). State names that join two things (`RunningReloading`) are the sign. Where one blocks the other, it asks the other machine for its state."

### ARC2-F16: A stack of states only for "go back to whatever was before"
- Topics: csharp-general
- Claim: a stack (push, pop) fits pause menu, dialog, stun: states that cannot know who was active. For a fixed sequence it is a detour. The covered state is not left: its timers, input and subscriptions go on.
- Conditions: any state can be interrupted and must continue. With one possible return state, a normal transition is enough.
- Evidence: gameprogrammingpatterns.com/state.html, "Pushdown Automata" (needs history); the running timers are visible in the video (youtu.be/lbuThXtRCOk), where a timer has to check whether its state is still on top.
- Overlaps: none found.
- Where: state-machines "State machine", new bullet.
- Sentence: "**Stack of states**: only when a state interrupts any other and must return to it (pause, dialog, stun). Then each state needs `Pause` and `Resume` besides `Enter` and `Exit`, which stop and restart its input, timers and subscriptions, because a covered state was not left."

### ARC2-F17: Something that takes time is a state, not a waiting transition
- Topics: csharp-general
- Claim: an asynchronous transition (get into a car, change weapon) that the machine waits for stops all updates in that time. Death or a hit arrives too late or gets lost.
- Conditions: every change that lasts longer than a frame and can be interrupted.
- Evidence: the video on hierarchical machines does exactly this and keeps only the last request; the conclusion is reasoning.
- Overlaps: none found.
- Where: state-machines "State machine", new bullet.
- Sentence: "**A change that takes time is its own state** (`EnteringVehicle`) with its own exits for success, cancel and death. Do not `await` inside a transition: until it ends, no state runs and nothing can interrupt it."

### ARC2-F18: Order decides between transitions, and many "from any state" rules mean another structure
- Topics: csharp-general
- Claim: when a hierarchical machine or a central transition list has two true conditions, the first checked wins. This must be a written order: parent before child, death before stun before attack. Many rules "from any state" that need exceptions show that priorities decide, not states.
- Mechanism: a `HashSet` of transitions has no guaranteed order.
- Evidence: videos "Build a Better Finite State Machine" (youtu.be/NnH6ZK5jt7o; keeps transitions in a `HashSet` and warns about overlapping rules) and on hierarchical machines; ai-behavior (other branch) names the same limit for state machines.
- Overlaps: state-machines "Hierarchical FSM".
- Where: state-machines "State machine", in the bullet "Hierarchical FSM".
- Sentence: "Check the parent's exits first and stop after the first change; keep transitions in a list, first match wins. If most states need an exception from the 'from any state' rules, priorities decide and not states: [AI behavior](ai-behavior.md)."

### Decision 5: scenes and start-up

### ARC2-F19: After an additive load, new objects still land in the old scene
- Topics: unity-compat
- Claim: the first scene stays the active one. `Instantiate` without a parent and `new GameObject` put objects there. With a persistent scene, bullets and effects survive the level, and the lighting settings (skybox, ambient light, fog) come from the persistent scene.
- Mechanism: Scripting Reference `SceneManager.SetActiveScene`: the active scene receives objects created by scripts and gives the lighting settings; an additive load does not change it. The call returns false while the scene is not loaded yet.
- Conditions: every project with a persistent scene plus additive content, which is exactly the default on our page.
- Unity 6.6: available as is (offline docs 6000.6.11f1).
- Evidence: E1. The video on additive loading (youtu.be/JFP-cCFID7o) marks one scene of each group as active; Unity's "Chop Chop" sample has an event for "loaded and set active".
- Overlaps: none found in scenes.md or startup-scene-transitions.md. **Most useful single addition**: the page recommends the set-up and leaves out the step it needs.
- Where: scenes "Persistent scene instead of DontDestroyOnLoad", new bullet after the first.
- Sentence: "**Make the content scene the active one**: after `LoadSceneAsync(..., Additive)` has finished, call `SceneManager.SetActiveScene` with it. Otherwise everything created by scripts without a parent lands in the persistent scene and survives the level, and skybox, ambient light and fog come from the persistent scene."

### ARC2-F20: Objects in two scenes cannot reference each other in the Inspector
- Topics: unity-compat
- Claim: a reference from one scene to another cannot be saved; the Editor prevents it by default. Splitting a level into scenes means every link between them is made at runtime.
- Mechanism: Scripting Reference `EditorSceneManager.preventCrossSceneReferences`.
- Conditions: any split into more than one scene, also HUD against gameplay. Before you split: list which objects must know each other. Many links mean the cut is in the wrong place.
- Evidence: E1. The video ends with this open question for its own set-up and falls back to a bus.
- Overlaps: ARC1-F18 names the same limit; scenes.md says the boot scene wires references, but not why the Inspector cannot do it, nor what to do for a scene loaded later.
- Where: scenes "Persistent scene instead of DontDestroyOnLoad", new bullet.
- Sentence: "**References between scenes cannot be saved.** Put objects that need each other into the same scene. What must cross the border: the loader calls `Init` on the root object of the loaded scene and passes the long-lived systems, or scene objects register in `OnEnable` with a system they were given or with a [runtime set](scriptableobjects.md#runtime-set)."

### ARC2-F21: Script execution order is no start order for systems
- Topics: unity-compat
- Claim: `[DefaultExecutionOrder]` and the project setting order scripts only within one scene load, not across additive scenes. Scripts with the same value have no defined order, and it may differ between machines and builds. Neither affects `OnDisable`, `OnDestroy` or `RuntimeInitializeOnLoadMethod`, and the project setting beats the attribute.
- Mechanism: Manual `script-execution-order.html`.
- Conditions: fine for one script that must run before or after all others (camera after movement). Not for "save system before inventory before UI".
- Evidence: E1 (offline docs 6000.6.11f1).
- Overlaps: the other branch has a page section "Start-up order" in its service-locator page; link it, do not write it twice. No page of this branch names the limit of the attribute.
- Where: scenes "Persistent scene instead of DontDestroyOnLoad", at the end of the bullet "Boot scene as composition root".
- Sentence: "The boot code calls the systems' `Init` methods in the order they need. Script execution order does not replace that: it does not apply across additively loaded scenes, and equal values have no defined order."

### Decision 6: loading content

### ARC2-F22: The choice of a content system has five options, and what decides is updates and location, not size alone
- Topics: unity-compat
- Claim: Unity's own order.
  - Direct references: small app, fixed content.
  - `Resources`: prototype or a few assets needed all the time. Everything in the folder ships, and single assets are not managed.
  - Content directories: new project, all content local, too big to keep loaded, or optional local packs.
  - Addressables: content changes after release or comes from a server; since 6.6 it can build AssetBundles or content directories (local only).
  - AssetBundles by hand: existing project, or a pipeline of its own.
- Mechanism: Manual `assets-managing-introduction.html` (6000.6.11f1) and Addressables 4.2 manual `content-build-systems.html`. A build with two systems builds shared dependencies twice.
- Conditions: for fixed content in the first download, the Manual calls direct references or `Resources` the better alternative.
- Evidence: E1.
- Overlaps: ARC1-F23 (same sources; use one of the two); asset-bundles-content.md has content directories; assets-memory.md and spawning.md push Addressables without the condition (see "Contradictions").
- Where: row "Loading content" of architecture.md; details stay in rendering-engine/asset-bundles-content.md.
- Sentence: "all content ships with the game and fits in memory: direct references. Ships with the game but must be loaded and unloaded in parts: content directories (6.6 and later), with or without Addressables on top. Changes after release or comes from a server: Addressables with AssetBundles. `Resources` only for a prototype or a few small assets. One system per project: two of them ship shared assets twice."

### ARC2-F23: A catalogue with direct references loads the whole game
- Topics: allocation-gc, unity-compat
- Claim: an item database asset that references every item, which references its prefab, textures and sounds, pulls all of that into memory as soon as any loaded object references the database.
- Mechanism: Manual `assets-direct-reference.html`: all directly referenced assets are loaded with the scene. The same holds for a root asset of a content directory; only `Loadable<T>` waits for its load call.
- Conditions: harmless while all of it is needed anyway or small. It hurts when the catalogue covers more than one level or character.
- Evidence: E1 for the loading; the split "small data direct, heavy content by loadable reference" is also what the video on a DLC loader does (youtu.be/qr09VXuWv9I).
- Overlaps: ARC1-F22 (same source; use one of the two); localization.md has the same point for one case.
- Where: scriptableobjects "ScriptableObject or component field", new bullet; one line with link in data tables if a page covers them.
- Sentence: "**A list of all items, levels or characters** keeps small data (id, name, price, icon) directly and heavy content (prefab, music, large textures) as `AssetReference` or `Loadable<T>`. Direct references load everything they reach together with the first object that holds the list."

### ARC2-F24: Give content an id that never changes, before the first save or download
- Topics: strings-serialization
- Claim: saves, network messages and downloaded packs need to name an item. An index into a list changes when someone inserts an item; an asset name changes when someone renames it.
- Conditions: as soon as anything outside the build refers to content.
- Evidence: Boss Room uses the index in its registry as the action id at runtime, which is safe only because it is rebuilt at start and never stored (documentation 2.2.0; the limit is reasoning). Video on the DLC loader: content id in saves; it also uses −1 as "unlocked by default", a second meaning in one field that our rule forbids.
- Overlaps: scriptableobjects "Extendable enum" (stable serialized id) and save-data (other branch) already say it. **No new sentence**, only a link from the row "Many variants of one thing" of architecture.md.

### Decision 7: GameObjects or Entities

### ARC2-F25: Entities brings its own content loading
- Topics: burst-jobs, unity-compat
- Claim: a project on Entities loads content through weak references and content archives of the Entities package, so the choice of a content system belongs to the same decision. All other conditions (count, prediction, retrofit) are already on the page.
- Evidence: E1 (Manual `assets-managing-introduction.html`); Entities is a core package fixed to the Editor version (`com.unity.entities.html`).
- Overlaps: ecs.md "When Entities is the better choice, and when not" is complete, including the hybrid.
- Where: ecs "When Entities is the better choice, and when not", after "Retrofit cost".
- Sentence: "Loading is part of the decision: Entities has its own content management (weak references, content archives), separate from Addressables."

### Decision 8: UI

### ARC2-F26: MVP is a structure for screens, applied to all screens of its kind or to none
- Topics: csharp-general
- Claim: the split pays for large UI, larger teams and logic that is worth a test. It does not pay for a small script, and it does not fit components that do not divide into data, logic and display (movement, rendering). It needs to be used the same way everywhere, so it is a decision for the project.
- Conditions: first complex screen in a project without a pattern: recommend and ask. Later screens: follow the first.
- Evidence: Unity Learn, "Build a modular codebase with MVC and MVP" (course updated 2026-08-04): not for every part of a project, let tests show where it helps, the whole team agrees. The two videos on MVC and MVP (youtu.be/v2c589RaiwY, youtu.be/Wh27sG0DXzU) add that names and wiring differ between sources, so the name alone tells nothing.
- Overlaps: design-patterns "Plain component or MVC, MVP, MVVM for UI" has "when not to" for small screens. Missing: not for gameplay components, and same shape everywhere.
- Where: design-patterns "Plain component or MVC, MVP, MVVM for UI", in the bullet "When not to".
- Sentence: "Not for gameplay components: movement or rendering does not divide into model, view and presenter. Large screens of one project all use the same split; look at an existing one before you name the classes, because 'controller' and 'presenter' mean different things in different projects."

### Decision 9: undo, modifiers, abilities, chain, visitor

### ARC2-F27: Undo by snapshot or by command depends on the size of the state, and commands only work if nobody goes around them
- Topics: csharp-general
- Claim: small state (a puzzle board, a form): copy it before each step; no undo code per action. Large state with small changes, or replay and network: commands that store what they changed. With commands every write to that state must be a command; one direct write makes each later undo wrong. A snapshot must be a real copy in both directions, otherwise the restored object and the stored one share a list.
- Conditions: replay from commands also needs a simulation that gives the same result again.
- Evidence: gameprogrammingpatterns.com/command.html (store only what changed; full copies waste memory; changes outside commands break undo); video "Memento" (youtu.be/sDNLXnIJP6k) hands its stored list to the live object. Unity's command tutorial adds the cap on the history (already on our page).
- Overlaps: state-machines "Command, undo and redo" has stacks, cap and parameters, but not the choice.
- Where: state-machines "Command, undo and redo", as first bullet.
- Sentence: "**Snapshot or command**: if the state is small (up to a few KB, a board or a form), copy it before each step and restore the copy; no action needs its own undo code. If it is large and each step changes little, or you also need replay or networking, use commands that store the old values. Then every change to that state goes through a command, or the history is cleared. Copy lists when you save the snapshot and again when you restore it."

### ARC2-F28: The result of modifiers must not depend on the order in which they were picked up
- Topics: numerics, csharp-general
- Claim: base 10, a "−10" and two "×2": picked up in one order the result is 30, in the other 0. Players notice that. Fix the order by kind of operation (first all additions, then percentages, then multiplications) and store for each modifier: stat, operation, value, source.
- Mechanism: a chain or a decorator applies modifiers in list order; removing one from the middle of nested decorators is not possible, and applying the inverse does not restore a value that was clamped to 0.
- Conditions: any stat with more than one kind of operation. With additions only, a sum is enough.
- Evidence: the first video on modifiers (youtu.be/gYYfrtq6MrA) shows the dependence; the same author's later video (youtu.be/ZJI6USyLtLo) fixes the order and caches the sorted list until it changes. One author, but the arithmetic proves it.
- Overlaps: design-patterns "Buffs and equipment: list of modifiers or decorator" says list instead of decorator, nothing about the order.
- Where: design-patterns "Buffs and equipment: list of modifiers or decorator", new bullet.
- Sentence: "**Fixed order**: always calculate from the base value, first all additions, then all percentages, then multiplications and limits, whatever the order of pick-up. Each modifier stores stat, operation, value and source, so unequipping removes by source. Recalculate when the list changes and keep the result; never undo a modifier by calculating backwards."

### ARC2-F29: Chain of responsibility, visitor and decorator: a `switch`, a list or an interface is usually enough
- Topics: csharp-general
- Claim: the pattern is worth it only under its own condition.
  - Chain of responsibility: when links are added, removed or reordered at runtime, or several links change one result (armour, shield, resistance). If each link only tests the kind of message, it is a `switch` or a dictionary. Decide what happens when no link reacts; the video's version silently does nothing.
  - Visitor: when the set of types is closed and many operations are added. For one or two operations, use a type `switch`; for behaviour of the object itself, an interface method or `TryGetComponent`. A visitor that needs reflection to find its method is the wrong choice.
  - Decorator: when wrappers are put on once and never taken off from the middle (logging or caching around a service).
- Mechanism: Microsoft's pattern-matching tutorial names the condition for a type `switch`: the types do not share a fitting hierarchy, or the operation is not a core task of the type.
- Evidence: learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/build-algorithms-using-pattern-matching (2026-10-08); videos: chain (youtu.be/5BxHZOKTxt0), visitor (youtu.be/Q2gQs6gIzCM), decorator (youtu.be/o5Iwu5wpINQ), "When Complexity Becomes Your Enemy" (youtu.be/tCVFxkbf9cw: about 100 lines of pattern against about 20 for two menus). The last one is an opinion with an example.
- Overlaps: design-patterns covers the decorator only; systems "Liskov" calls branching on `is` a violation signal. Both hold: callers that branch because a subclass misbehaves are a fault, an operation outside a closed set of types is not.
- Where: design-patterns, new section "## Chain of responsibility or visitor: usually not needed".
- Sentence: "**Chain of responsibility** only if links change at runtime or several of them change one result (shield, armour, resistance): then it is a list that each hit walks through, with a defined result when nobody reacts. If each link only asks 'is this for me?', write a `switch` or a dictionary. **Visitor** only for a closed set of types with many operations; for one or two, a `switch` over the types, and for something the object does itself, an interface method."

### Decision 10: what is hard to undo

### ARC2-F30: A choice is hard to undo when it is stored in assets, saves or many signatures
- Topics: csharp-general
- Claim: one question sorts the decisions: where is the choice written down?
  - Only in a few `.cs` files: easy, the compiler finds every place. Decide yourself (state machine or `switch`, factory, plain component or presenter for one screen, command or snapshot).
  - In scenes, prefabs and assets: the compiler finds nothing; someone has to edit content. Recommend and ask: scene structure, SO channels or `UnityEvent` as the way systems talk, strategy assets and `[SerializeReference]` types (renaming the class breaks the data), ids of content.
  - In files players already have, or on a server: cannot be undone, only migrated. Always ask: save format, content ids, content system with remote catalogue, network messages.
  - In the signature of most classes: container, reactive library, Entities, one base class for all components, async library.
  - In every write to the state: undo, replay and lockstep need all changes to go through commands. Ask before the first feature, adding it later touches everything.
- Conditions: small or throw-away projects: decide, say so in one line.
- Evidence: reasoning; Boss Room is an example of the price: the team split client and server into assemblies, got long callback chains and helper classes, and went back to assemblies by domain (mp-docs.dl.it.unity3d.com, Netcode 2.2.0, "Boss Room architecture").
- Overlaps: draft architecture.md "Decide yourself or ask first", item 3, has container, Addressables, Entities, scenes, networking, saves, assemblies.
- Where: architecture.md "Decide yourself or ask first", item 3.
- Sentence: "**The choice is stored outside a few code files**: in scenes, prefabs and assets, in files players already have, or in the signatures of most classes. Recommend one option with its reason and ask before you build on it. These are: a dependency injection container or another framework, a reactive or async library, Addressables or another content system, Entities, the scene structure, the networking model, the save format and the ids of content, ScriptableObject channels as the way systems talk, undo, replay or lockstep for the whole game, splitting an existing project into assemblies."
- Also for the page on assemblies: "Do not split a feature into a client and a server assembly: Unity's Boss Room sample tried it and went back, because every feature needed bridges between the two." How many assemblies and along which lines: ARC1-F10.

## Contradictions with existing pages

Nothing was changed. Both wordings:

1. **Addressables against direct references.** rendering-engine/assets-memory.md: "Addressables replaces Resources entirely" as "the frontier standard practice", migrate off gradually. spawning "Pool, instantiate or load": "Addressables async + preloading". Manual 6000.6.11f1: for fixed content in the first download, direct references or `Resources` are the better alternative; Addressables is meant for content that is updated over time. Suggest adding the condition to both pages (F22).
2. **Runtime state in assets.** systems "ScriptableObject, component or singleton" and scriptableobjects "ScriptableObject or DontDestroyOnLoad singleton": "Settings, inventory, save slots" as an asset, so it is written at runtime. Draft architecture.md, row "Where data lives": "ScriptableObject, never written at runtime". The [HARD RULE] is about serialized fields only. F02 is one more reason against state in assets. Suggested wording for the draft: "never write its serialized fields at runtime".
3. **Always a state machine.** systems "Many variants", item 3: "Game object behavior ... always uses an explicit state machine" [DEFAULT]. Two sentences later and in state-machines: few states, `enum` and `switch` is enough. ai-behavior (other branch) starts with priority `if`s and goes on to behavior trees. Suggested: "an explicit state (`enum` or machine), never several booleans".
4. **"Never through global lookups"** (scenes, boot scene; systems "ScriptableObject, component or singleton") against one static access point for app-wide systems in shared-access (other branch) and in the draft. Solve it when the branches are merged.
5. **Interfaces.** Several videos say to depend on interfaces from the start, one interface per class. review.md and shared-access say an interface only with a second implementation. Keep ours: no source gave a reason that holds for a class with one implementation.
6. **Unity's own page on ScriptableObjects** (January 2020) proposes `FloatVariable` assets that any script may write. Our "one owner writes" is stricter. Keep ours; the page itself resets a separate runtime value.
7. The draft links to project-structure.md, ai-behavior.md, save-data.md and shared-access.md. None of them exists in this branch yet.

## Videos read, and whether they gave something

"Covered" means: confirms what a page already says.

| Video (id) | Gave something? |
| --- | --- |
| 5 Small Architecture Wins (68SJ9m1sq0U) | no; covered, and contradiction 5 |
| 6 Code Smells REFACTORED (2l3vLLmrX7Q) | no; type object, factory, strategy, all covered. Its logging decorator is one of the few good uses (F29) |
| Additive Async Multi-Scene Loading (JFP-cCFID7o) | yes: F19, F20 |
| Build HIERARCHICAL State Machines (c-XoTg6Fba4) | yes: F14, F17, F18 |
| Build a Better Finite State Machine (NnH6ZK5jt7o) | yes: F18 |
| Building a Clean Targeting Framework (aZanRrhBg-8) | yes: F03 |
| Clean Code using the Strategy Pattern (QrxiD2dfdG4) | no; covered |
| Chain of Responsibility (5BxHZOKTxt0) | yes, as a negative example: F29 |
| Code Like a Pro Refactoring (OnlR4TczIPY; read up to about 22,000 of 28,600 characters) | no; type object and factory, covered |
| D in SOLID (JSqE4C7ZZos) | no; contradiction 5 |
| Don't Let These 4 Code Smells (fPZB8oLLcRU) | yes: F11, F13 |
| EASY Stats and Modifiers, Broker Chain (gYYfrtq6MrA) | yes: F28 |
| EASY Enemy AI using a State Machine (eR-AGr5nKEU) | no |
| Generics vs. Inheritance (HqUTF6lIp-E; start and end) | no; its rule (same behaviour for many types: generic; different behaviour: strategy) is general knowledge |
| How I Simplify, Façade (qXs6FHuFQ28; most of it) | no; covered |
| Command Pattern, Skill Combos (GL1w7IZ1OYU) | no; covered |
| Decorator Pattern (o5Iwu5wpINQ) | yes: F28, F29 |
| MVC/MVP Architectural Patterns (v2c589RaiwY) | little: F26 |
| Game Architecture with Scriptable Objects (bO8WOHCxPq8) | no; reset of runtime values covered; shows how shared variables become global state |
| It's EASY to think your code will always be UGLY (QZgjIdOPqQI) | no; extract methods and fluent style in an Editor tool |
| Unit Testing for MVP/MVC (Wh27sG0DXzU; up to about 15,000 of 20,600) | little: test the presenter first, F26 |
| Advanced Event Bus (4_DTAnigmaQ) | little: names no limits; F06, F07 come from other sources |
| Type-Safe, Reusable Game Logic Chains (DbOKwASHGVA; up to 13,000 of 20,500) | no; about ten types for one distance check. Example of a pattern that is not worth it; its speed claim is not shown |
| Loading Scenes On Demand (jDdq8hG0xqk) | no; loading details, covered |
| Mediator (rRsfikzuobQ) | yes, weak: F10 |
| Memento (sDNLXnIJP6k) | yes: F27 |
| Overcoming Analysis Paralysis (nfdRBfd3I64) | no; prototype, compare, throw away. Ends with a factory interface that has one implementation |
| R3 (xaP-EPP7n2Q) | yes: F04, and "library in signatures" in F30 |
| Reactive Collections (JhSj2O7PMA0; about 10,000 of 16,800) | no new rule; a list with change events also needs the case "reset" |
| Optionals and Monads (3xIB6zowVDM) | no |
| SIMPLE Tip For Better Architecture (mAfpfUYhpAs) | no; covered |
| Stack-Based State Machine (lbuThXtRCOk) | yes: F16 |
| Template Method (sHmmK9ufkU4) | no; fixed skeleton with steps is covered. Led to checking F01 |
| The #1 Way To Get Better (ZJI6USyLtLo) | yes: F28 |
| Roombattle's DLC Content Loader (qr09VXuWv9I) | yes: F23, F24 |
| The Unity HACK, player loop (ilvmOQtl57c; first half) | no; not an architecture decision |
| How Professional Developers Clean Up Code (i130EzXs2RU) | no; after extracting methods the code is clear, the strategy classes that follow add three types for two speeds and two targets |
| Assembly Definitions Explained (OqKEaiQrDHY) | not for this part; for the page on assemblies: references are not passed on (A → B → C does not give A access to C), reference by GUID survives renames, introduce them step by step |
| Event Channels (h8ZAOWY_5LA) | yes: F04, F05, F08 |
| Generic Interfaces for Long Running Effects (L0cXb-ettK4) | yes, as a negative example: F03 |
| Using Data to Drive Gameplay (6qd22ulEds4) | no; covered |
| IMPROVED Animation Events (XEDi7fUCQos) | no; a `StateMachineBehaviour` that fires by name. Belongs to animation |
| Visitor (Q2gQs6gIzCM) | yes, as a negative example: F29 |
| When Complexity Becomes Your Enemy (tCVFxkbf9cw) | yes: F29, supports "simplest option" in the draft |
| When to use Factory and Abstract Factory (Z1CDJASi4SQ) | yes, as a negative example: F12 |
| Builder and Fluent Builder (Wud_ooJKdzU) | yes: F12 |
| Your Factory Pattern Might Be Wrong (s1Pa48sxjck) | yes: F12 |

## Discovered sources

- Boss Room architecture (Unity sample): https://mp-docs.dl.it.unity3d.com/netcode/2.2.0/learn/bossroom/bossroom-architecture/ (assemblies by domain, scopes per scene, message channels)
- Chop Chop, game architecture overview (Unity open project): https://github.com/UnityTechnologies/open-project-1/wiki/Game-architecture-overview (persistent scenes, channels, start from any scene; states almost no drawbacks)
- Unity Learn, course "Design patterns": https://learn.unity.com/course/design-patterns (the older course "design-patterns-unity-6", with the lessons on MVVM, strategy and dirty flag, is offline)

## Excluded

- **Not read**: videos on service locator, dependency injection, behavior trees, GOAP, utility AI, behavior graph, environment queries, perception and tactical pathfinding, because the other branch covers them. Kart AI: gameplay.
- **Not opened**: the e-books themselves ("Level up your code with design patterns and SOLID", "Create modular game architecture in Unity with ScriptableObjects", the UI Toolkit and DOTS e-books); they need a form. Used instead: Unity's how-to pages, the course and the UI Toolkit guide in the Manual. The knowledge pages already cite the SOLID and DOTS e-books.
- **Left out**: standard explanations of each pattern; advice to use interfaces everywhere; fluent style, optionals, generic tricks; loading details; anything already on a page.
- **Decision 7**: no new conditions found. ecs.md is complete.

## Unverified

- F01: that the private base method is skipped was not run here; it rests on user reports and on Unity's own `base.` calls. Check: two components with a private `Awake` and a log.
- F02: that a channel splits in a build is concluded from the Manual's statement on duplicated instances. Check: a Player scene and an addressable prefab share one channel, in a player build with the default play mode script switched off.
- F14: "8 changes per frame" is an example value. F27: "a few KB" is a rule of thumb without a measurement.
- F11: that Unity's compiler reports CS8509 and CS8524 separately was not checked.
- Captions of the videos are auto-generated; code details were taken from speech.
