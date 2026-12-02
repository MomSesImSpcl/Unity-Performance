## Git for a Unity project: daily workflow

Use when: the user asks how the team should work with Git in a Unity project, or to write those rules down. Repository setup first: [Git setup](unity-git.md).

Check whether the project already documents these habits (README, contributing guide, decision records). Propose the missing ones; the branch model, review rules and scene structure are the project owner's decisions.

### Steps

1. **Asset and `.meta` travel together.** Commit each `.meta` in the same commit as its asset. A lost `.meta` makes Unity generate a new GUID on the next machine and every reference to the asset breaks. Look for commits that add assets without their `.meta`.
2. **Move and rename inside the Unity Editor** (Project window), never in Explorer or Finder: Unity moves the `.meta` with the file, so the GUID and references survive. If a file was moved outside Unity, move its `.meta` to the same place before committing.
3. **Commit only what you meant to change.** Unity marks scenes, prefabs and sprite atlases as modified when you merely opened or touched them (Unity VCS e-book p54). Review `git status` and `git diff` before staging, stage files by name, avoid `git commit -a` and `git add .`. Reverting unintended changes discards them: confirm first.
4. **Small scenes and prefabs reduce conflicts.** Two people editing one scene is the most common unmergeable conflict. Split levels into several scenes loaded additively (`SceneManager.LoadSceneAsync(name, LoadSceneMode.Additive)`) and build content as prefabs, so changes land in the prefab, not the shared scene (p22). Restructuring scenes is a design change: propose, don't do it unasked. Loading cost: [startup and scene transitions](../rendering-engine/startup-scene-transitions.md).
5. **Commit small and often.** One task per commit, a message that says what changed and why, the ticket number when there is a tracker (p53-54).
6. **Pull often.** Working in isolation for long raises the chance of conflicts (p55).
7. **Branch per feature or task, merge through pull requests** reviewed by someone other than the author (p58-60). Short task branches merge with fewer conflicts than long-lived feature branches; Git Flow adds release and hotfix branches for projects with several release cycles. The owner picks the model and who may merge.
8. **Write it down.** Add the agreed rules to the project's contributing doc, including the one-time Smart Merge setup from [Git setup](unity-git.md) step 5.
