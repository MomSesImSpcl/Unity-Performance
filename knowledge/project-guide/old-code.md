# Old or contradictory code: change and migrate it in steps

For code without documents, with two ways that do the same, unclear owners, huge managers, or a migration that stopped halfway. First keep what works today; a nicer pattern is no goal in itself. How to split a class or break a cycle: [refactoring](../coding/refactoring.md).

## Legacy code without documentation: change it step by step

1. **Trace what is live.** Tell code that looks old from code that scenes, defines, save readers or other programs still use. Mark documents that contradict the code; trust neither blindly.
2. **Record today's behavior** with small tests or steps anyone can repeat, also for errors and clean-up. Such a test shows what happens, not what is wanted. Settle a contradiction that matters before you change it.
3. **Cut at a narrow place:** an existing interface, the start-up code, a data conversion, a small adapter. Move a responsibility only where it helps the task. Keep serialized identity, public API and error handling.
4. **Migrate in steps.** Keep a list of who still uses the old way and who uses the new one, how you check each step, who is responsible, how far you can go back, and what happens to data. A temporary bridge gets a condition for its removal, not "later".
5. **Remove the old code** only after a check of direct, serialized, run-time, build-dependent and outside users ([what a change can break](change-safely.md#what-a-change-can-break-callers-prefabs-saves-network-platforms)), and after old assets and saves loaded correctly. Then update the map.

## Two systems that do the same thing

Two managers, two save paths or two event systems side by side: find out which one the scenes, prefabs and start-up really use, which one new code uses, and whether a migration stopped halfway. Extend the one the project wants to keep; ask if neither code nor documents say which. Do not add a third one, and do not merge both on the side of another task. Copies that only look double: [wanted copies](owners.md#wanted-copies-and-competing-truths).

## Keep it small

Good: keep the methods of a global manager, record one behavior, move that part behind the existing method. Bad: rewrite the manager, sort folders and replace events during a small fix. If the task itself is the migration, its size and what must stay compatible are agreed first.

A problem outside the task: one line with where you saw it, what it can cause and the next small step. A matter of taste is not a problem to list.

If you cannot continue because a decision or important data is missing, say exactly what blocks and go on with the parts that are not affected. Do not fill the gap with a preference.
