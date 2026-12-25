# Studio access: repositories, build machines, contractors, keys

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

Original source, layered art and signing keys leak from accounts and partners, not from the game. For a small team these steps do more than any obfuscator. Features and plans were read on 2026-12-25; check the plan before you promise a feature.

## Where the boundary really is

- **A repository is all or nothing in Git.** Whoever can read it gets every file and the whole history. Partial clone and sparse checkout only delay the download.
- To keep something from a person, put it where they have no read access: a second repository (a submodule is one with its own rights), a private package registry, or a system with rights per path.
- Unity Version Control can deny reading per path, Perforce per depot path. In Unity Version Control set read limits before the repository is used for the first time. In Perforce the last matching line wins, so put exclusions after the broad grants and test as that user.
- **Nothing takes back a clone.** Removing someone on GitHub deletes their private forks, not their local copies. So give access late, narrowly and with an end date, and cover the rest by contract.

## How to split a Unity project

Split only where different people need different things. Each split costs work with branches and versions.

| Part | Keep apart when | How |
| :--- | :--- | :--- |
| Server code, economy data, tools | Always, once people work on the client who do not need them | Own repository |
| Proprietary systems (generator, simulation, AI) | Contractors work on the rest of the game | Own package in an authenticated registry, delivered to them compiled or behind an interface with a stand-in |
| Layered art, music projects, raw recordings | Always possible: Unity needs only the exported files | Own storage; the project holds exports |
| Unreleased chapters, story, license partners' material | The team is larger than the group that may know | Own repository or path with its own rights |

A contractor who gets a compiled assembly can still read much of it ([code in a build](code-exposure.md)). It keeps the source, comments and history away, not the idea.

## Contractors and people who leave

- Give one repository, the lowest role that works, and an end date. GitHub: outside collaborator per repository (uses a paid seat on paid plans). GitLab: memberships can expire, also on the free tier.
- Set the organization's base permission to none or read, and grant per repository.
- Require two-factor login for the organization; it works on GitHub's free plan. Prefer hardware keys or passkeys for owners, release managers and store accounts.
- Switch off forking of private repositories. It is off by default in new GitHub organizations.
- When someone leaves: repository, Unity organization and cloud project, store partner accounts, chat, file storage, build system, personal tokens. **Replace deploy keys and shared passwords**: a deploy key works on after its holder is removed.
- Have a written agreement on confidentiality, ownership of the work, and deletion at the end before the first access. A lawyer writes it once; you reuse it.

## Secrets and signing keys

- Everybody with write access to a GitHub repository can read all secrets configured in it. So a repository that contractors write to holds no store, signing or server credentials. Put release jobs in a separate repository.
- No key, password or service account file in the project: not in `ScriptableObject`s, `ProjectSettings`, `Resources`, `StreamingAssets`, editor scripts or build scripts. Assets end up in builds, editor scripts in clones.
- Android: keep the keystore outside the repository, and set `PlayerSettings.Android.keystorePass` and the alias password from the build machine's environment.
- Windows: private keys of public code signing certificates must be created and stay in certified hardware since June 2023. In CI this means a cloud signing service or a hardware module. Microsoft's service gives public trust only in listed countries, and to single developers only in the US and Canada.
- Replace long-lived cloud keys in CI by OpenID Connect where the provider supports it.
- A secret that was committed once is burned: revoke it, then clean the history.
- Push protection blocks known key formats, but by default writers can bypass it with a reason. On private GitHub repositories, secret scanning is a paid product. Without it, run a local scanner before each push.

## Build machines

- A persistent runner keeps files and logins between jobs. Never let it run code from strangers' pull requests. Best: one fresh machine or container per job. Where the Unity license or a console SDK ties you to one machine, let it build only protected branches.
- Do not combine `pull_request_target` or `workflow_run` with a checkout of the pull request's code.
- Pin third-party CI actions to a commit, commit `Packages/packages-lock.json`, and review its changes like code.
- Set the Package Manager's signature level on purpose (Unity 6.3 and later). A valid signature shows who published a package, not that it is harmless.
- Delete build artifacts early: GitHub keeps them 90 days by default. An old private build is as good as a leak.
- Archive for each release, privately: the shipped files, symbols, the commit, the build log. You need them for crash reports and as evidence ([clones and law](clones-and-law.md)).

## Release step

- Only a few named people can upload to a store, with their own accounts.
- GitHub: required reviewers for a deployment work in private repositories only on Enterprise. GitLab: protected environments need Premium. With GitHub Pro or Team, put the store login into an environment that only the protected release branch may deploy to. With GitHub Free, a private repository has neither: keep the release job and its secrets in a separate repository that only release managers can write to.
- Artifact attestations or a signature on your build files prove that a file came from your pipeline, if someone checks them. They do not stop copying.

## Small team: do these first

1. Two-factor login everywhere, no shared accounts.
2. Server code, keys and raw art out of the game repository.
3. Contractors: one repository, end date, contract.
4. A leaving checklist with key replacement.
5. Short retention for test builds, a private archive for releases.
6. An export of the audit log if you may need it: GitHub organizations see 180 days.

**Check:** log in as a contractor account and list what it can read. Search the history for key patterns. Ask who could upload a build today.
**Undo:** all of it is configuration. Splitting repositories is the only step that is costly to reverse.

*Evidence: [findings](../../research/game-protection/findings/development-security.md) D-F01 to D-F38. The split table and the order for small teams are reasoning.*
