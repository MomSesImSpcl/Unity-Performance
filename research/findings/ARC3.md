# ARC3: One owner per rule: comparison with Unity-Project-Architecture

- Retrieved: 2026-12-26
- Sources: https://github.com/MomSesImSpcl/Unity-Project-Architecture (0.1.0 and 0.2.0); https://sandimetz.com/blog/2016/1/20/the-wrong-abstraction; https://martinfowler.com/articles/201701-event-driven.html
- Status: complete. Not tested: whether agents write better code with the changed rules

## Findings

### ARC3-F01: One feature may call another directly, in one direction
- Claim: the rule "peers may not hold references to each other" was stricter than the architecture page, which already names the direct call for a caller that knows the other and needs it to act. Calls in both directions stay forbidden.
- Evidence: decision of the project owner, 2026-12-26

### ARC3-F02: Clean up only what the task touches
- Claim: "clean up every day" could be read as leave to fix unrelated code. The project structure page already forbids moving or splitting existing code unasked.
- Evidence: contradiction between the two repositories; the owner agreed to the change, 2026-12-26

### ARC3-F03: "The server owns gameplay state" has exceptions
- Claim: the hard rule stood without the cases that the page on who decides and the core rules already allow: co-op among friends, lockstep and rollback, offline games.
- Evidence: own pages compared, 2026-12-26

### ARC3-F04: Similar code can stand for different rules
- Claim: a shared abstraction that needs a new parameter and branch for each caller is the wrong one; putting the duplication back is the way out.
- Evidence: Sandi Metz, "The Wrong Abstraction", 2016 (expert opinion, no measurement)

### ARC3-F05: Events can hide a dependency
- Claim: a sequence that runs over several event notifications is not visible in the code, so it is easy to lose sight of it. A bus between two features that need each other therefore hides the circle.
- Evidence: Martin Fowler, "What do you mean by Event-Driven?", 2017 (expert opinion); the second sentence is our conclusion
