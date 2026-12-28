# How to work on Utilities

These rules apply to people and AI agents. Coding standards live in one place, the [Unity Handbook](../README.md) plugin in this repository. This file holds only what is specific to this package; where both say something, this file wins.

## Coding standards

- **Claude Code:** the plugin is enabled in [`.claude/settings.json`](.claude/settings.json); start Claude Code in the folder `utilities` and accept the plugin prompt. Before writing C#, load the `unity-handbook:code-standards` skill.
- **Other agents:** before writing C#, read the [core rules](../rules/unity-csharp-core.md), the matching page of [the coding table](../knowledge/coding/INDEX.md) and, for hot code, the [optimization ladder](../knowledge/coding/optimization-ladder.md).

## Package-specific rules

- **One namespace per assembly** (opt-out from the plugin's "namespaces mirror folders" rule): runtime types (FMOD and Netcode integrations included) in `MomSesImSpcl.Utilities`, editor types in `MomSesImSpcl.Utilities.Editor`, the Odin drawer in `MomSesImSpcl.Utilities.Odin.Editor`, all tests in `MomSesImSpcl.Utilities.Tests`. Callers need one `using` line, and extension methods are found without extra imports.
- **A helper exists only where Unity or .NET has none.**
- **Every public helper states its performance cost** in its XML doc comment, as a `<remarks>` line that starts with `Performance:`: whether it allocates and when, whether it is meant for hot paths (per frame, inner loops) or should be called sparingly (setup, editor code, once per event), and what decides that (for example a native call, a cost that grows with N, reflection). State only what the code shows or a measurement proves, without guessed figures. A helper with no notable cost says so: `Performance: no allocation; safe on hot paths.` New and changed helpers follow this now; existing helpers get it in a later pass.
- **Project-agnostic:** no code or docs specific to one game or project.
- **One pull request per helper group**, apart from changes to the handbook (for example, numeric extensions or data types), with tests for new logic. List every rename, removal and behaviour change in [MIGRATION.md](Packages/com.momsesimspcl.utilities/MIGRATION.md).
- **Pull request titles follow [Conventional Commits](https://www.conventionalcommits.org/)**: `feat: …` (new API, minor version), `fix: …` (bug fix, patch version), `feat!: …` or `fix!: …` (breaking change, major version), `docs:`, `test:`, `ci:` or `chore:` (no release). Release Please counts only commits that change this folder, also those of the handbook, so keep both apart. The squash-merged title becomes the [CHANGELOG.md](Packages/com.momsesimspcl.utilities/CHANGELOG.md) line, so write it for users. Do not edit the CHANGELOG or the version in `package.json` by hand.
- **Releases:** the workflow *Utilities release* keeps one open release pull request. Merging it bumps the version, updates the CHANGELOG, tags `utilities-vX.Y.Z` (the tags `vX.Y.Z` are the plugin's) and publishes the GitHub release. Its checks start only by hand: `gh workflow run utilities-tests.yml --ref <release PR branch>`, and the same with `validate.yml`.
- **Tests run in CI** on every pull request that changes this folder (EditMode, Unity version from `ProjectSettings/ProjectVersion.txt`). Pull requests from forks get no Unity license, so their check fails; the owner runs the tests locally before merging. The check needs the repository secrets `UNITY_LICENSE` (the `.ulf` file of a Unity Personal license), `UNITY_EMAIL` and `UNITY_PASSWORD` (that Unity account, without social login or two-factor sign-in); a fork that wants its own CI sets its own.
- **`main` changes only through a pull request**, squash merge only. Where a repository ruleset requires the `EditMode tests` check and auto-merge is on, `gh pr merge --auto --squash` merges a pull request as soon as its check passes; without them the owner merges. Agents never change the ruleset, the required checks or these repository settings.
- Branch from a freshly fetched `origin/main`. The owner reviews and merges every pull request.
