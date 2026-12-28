# Hand work over, go on after a break, work in parallel

For long tasks, interrupted work, a new session without the earlier conversation, and several people or agents in one project.

## Leave a note

Before you stop, write down, where the project keeps such notes ([template](../../templates/project-docs/handover.md) if it has none): the goal, what is agreed and what is not part of it, affected systems and paths, decisions and what must stay true, what is done, what is left, what was really tested with result, what blocks, repository, branch and commit, changes not committed yet, half-done migrations, and the next concrete step. No secrets, no copy of the conversation.

## Go on

1. Read the project's instructions, then the note. No note: [find your way](find-your-way.md) with the current request. An old note is a lead, not an order to do something the user no longer wants.
2. Check repository, branch, commit, status and diff before you trust it. Do the paths and names in it still exist? If something changed since, correct the note; never put an older file over somebody's newer work to match it.
3. A test result counts for the state it was run on. Run it again if files changed.
4. Go on with the next step if it still makes sense. Do not repeat the whole search, and open old decisions only when they answer a question.

## Work in parallel

- Agree who works on which feature or files, and settle a shared interface before both sides start. A note is not a lock: two agents in one working copy overwrite each other, and separate branches alone do not help. Give each its own worktree or clone, with its own branch.
- One note per task instead of one file that everybody edits.
- After joining branches, join the documents too and run the affected checks on the joined state. A test on each branch alone says nothing about both together.
- Never delete the branch or worktree of another session or reset its changes to solve a conflict.
