# Review and clean-up of existing code: checklists and anti-patterns

Read this whole page before you review a change, a pull request or a module, or clean up existing code. While you write new code, use the pages for that code instead: [new class](new-class.md), [systems](systems.md), [zero garbage](garbage.md). A full review of a module also follows the [review steps](../workflows/code-review.md); a review for speed follows the [performance review](../workflows/perf-review.md).

## Hot paths

Walk every change to a hot path (code that runs every frame or at high frequency) through these questions. How to write each of them without garbage: [zero garbage](garbage.md).

1. Does a new `new` (object / array / collection) enter a hot path? Which buffer or pool tier does it use? ([buffers](garbage.md#temporary-lists-arrays-and-buffers), [object pools](spawning.md))
2. Does the lambda capture anything? (Require a `static` lambda or explicit state passing.) Is a method group converted to a delegate? (Under C# 9 each conversion allocates a new delegate: cache it in a `static readonly` field.)
3. Are there LINQ calls, `foreach` over an interface type, or `params` calls?
4. Strings: any concatenation, interpolation, or ToString? Does the logging have `[Conditional]`?
5. Boxing: does a value type go through object / an interface / a non-generic API?
6. Are all return paths for pooled objects covered? Does the exception path (try/finally) return too? Are reference fields cleared?
7. New async points: will they most often complete synchronously? Is it UniTask (`Awaitable` only where its idle-cost or allocation edge decides) rather than Task? ([async code](async-threads.md))
8. Event subscription: any runtime `+=` with an anonymous method? Is unsubscription symmetric?
9. Third-party calls: is this SDK function clean in the Profiler (checking once is enough — record it)?
10. Guardrails: where is the allocation assertion or Analyzer coverage for this change? ([allocation checks](allocation-checks.md), [analyzers](allocation-analyzers.md))

## Dependencies and boundaries

The rules behind these questions: [who may reference whom](systems.md#dependencies-who-may-reference-whom).

- This PR implements one requirement — why did it touch N modules? Is the boundary drawn wrong?
- Among the new imports/usings/includes, are any of them reverse or cross-layer dependencies?
- Of the newly public types and methods, which could actually be internal or package-private? (A public surface that only ever grows is where rot begins.)
- Is the event publishing a *fact* or a *command*? ([event or direct call](systems.md#direct-call-event-or-mediator))
- Are there any new `Instance` calls or new globally mutable state?

## Saves, AI and access to systems

Only when the change touches them.

- **Saves** ([rules](save-data.md)): temp file, flush, swap with a backup, checksum and version? Nothing of `UnityEngine.Object` on the worker? Does a failed save reach the player?
- **AI** ([rules](ai-behavior.md)): no node objects per agent, end times instead of countdowns, the first think spread over the agents, exactly one end per started action?
- **Access** ([rules](shared-access.md)): no lookup per frame, no getter that creates something, statics reset, nothing kept that dies earlier?

## Requests from players and data from outside

Only when the change touches network messages, items, rewards, foreign files, mods, accounts or a web API. The rules behind them: [requests](player-requests.md), [items](items-currency.md), [rewards](rewards-time.md), [data from outside](outside-data.md), [accounts](accounts-api.md).

1. Does the sender come from the connection, and does every RPC state who may call it?
2. Is each value checked before it is used (count before allocation, index, enum, NaN)? Did the change remove or move a check?
3. Is there an `await`, an event or a second method between the check and the change?
4. What happens when the same request arrives twice, or at the same time?
5. Does a client get something it may not know (hidden enemies, hands, seeds, others' data)?
6. Is price, reward, damage or time taken from the message?
7. Is a secret, a test account or a debug command in the build?

A refactoring or optimization of such code keeps every check; the tests with damaged and repeated input run before and after it.

## uGUI screens

For a review of screens on a `Canvas`. The rules behind them: [uGUI](ugui.md). For UI Toolkit screens check against the [UI Toolkit](ui-toolkit.md) page; of these points number 5 holds there too, and number 6 without `SetText`.

1. uGUI rebuild (`CanvasUpdate.Layout`, `CanvasUpdate.PostLayout`, `Graphic.OnPopulateMesh`) < 1 ms in the Profiler (mobile)
2. Dynamic elements and the static frame live on different Canvases
3. Project-wide, the number of checked Raycast Targets equals the number of genuinely interactive elements
4. No enabled Layout Group / ContentSizeFitter at runtime (a `LoopScrollRect` is the exception: it needs the layout group on its content, [lists](ugui-lists.md))
5. All long lists are virtualized
6. All text updates go through SetText / a dirty check; GC Alloc in the Profiler's UI section is 0
7. Hidden views are `canvas.enabled = false`, not covered up and still rendering
8. Mask → RectMask2D (unless an irregular mask is genuinely required or [many equal masks](ugui-effects.md#masks) sit side by side)

## Anti-patterns

Name them directly in review.

### Singletons everywhere

- **Symptom** (singleton plague): `XxxManager.Instance` everywhere; untestable, initialization-order hell, hidden dependencies.
- **Fix**: dependency injection ([DI containers](dependency-injection.md)) or uniform assembly at a composition root (the entry point that creates the systems and wires them), [which form fits](shared-access.md#which-form-to-use); the few genuinely global things as [injected interfaces](systems.md#dependencies-who-may-reference-whom), item 5. In existing code step by step: [moves against coupling](refactoring.md#moves-against-coupling), item 3.

### God class

- **Symptom**: a several-thousand-line `GameManager` that handles everything.
- **Fix**: componentize per [moves against coupling](refactoring.md#moves-against-coupling), item 4.

### Data classes without logic, utility classes everywhere

- **Symptom** (anemic model): data classes are bare public fields, and the logic that manipulates them is scattered across Util classes.
- **Fix**: pull that logic [back into the type](new-class.md#one-job-per-class).

### Interfaces with one implementation and layers that only forward

- **Symptom** (over-abstraction): an interface with one implementation, a wrapper layer that only forwards, extension points "we might need someday".
- **Fix**: YAGNI: delete it and abstract on the day the second implementation appears. "How many implementations does this interface have right now?" is a legitimate review question.

### Inheritance only for reuse

- **Symptom**: inheriting to avoid rewriting fields; `protected` fields mutated arbitrarily by subclasses.
- **Fix**: replace with composition; use inheritance only for a true is-a relationship satisfying Liskov substitution (a subclass may not weaken the base's promises, throw new exceptions, or empty-implement base methods).

### Events that issue commands

- **Symptom** (event-driven spaghetti): events used to issue commands; nobody can follow the control flow.
- **Fix**: convert commands to direct calls; keep events for broadcasting facts only ([event or direct call](systems.md#direct-call-event-or-mediator)).

### Config switches that never go away

- **Symptom**: `if(config.useNewLogic)` forks coexisting indefinitely.
- **Check**: does the switch have an expiry date, and is the old branch gone after the rollout? The rule: [switches between old and new logic](systems.md#many-variants-of-one-thing-table-strategy-or-state-machine).

### The same data copied from layer to layer

- **Symptom** (DTO conversion layers): the same data copied field by field three times on its way from the network message (Proto) through the domain object (DO) to the view object (VO).
- **Fix**: pass it through, or convert it once: [data that crosses layers](systems.md#dependencies-who-may-reference-whom).

## Open only if

- you split a class, remove circular references or clean up smells: [refactoring](refactoring.md)
- a system has to become or stay free of garbage, or the GC is to be switched off for a while: [zero-garbage tiers](zero-gc-tiers.md)
- you write a test that fails when code allocates, or read the result of one: [allocation checks](allocation-checks.md)
- allocations should show up in the IDE, the Console or the build: [analyzers](allocation-analyzers.md)
