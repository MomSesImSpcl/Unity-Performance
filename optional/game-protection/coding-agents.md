# Coding agents and confidential source

*Opt-in page of the [game protection module](INDEX.md). Use it only for a task about protection.*

An agent reads files, sends parts of them to a model provider, runs commands and keeps logs. Decide four things: which account, what it may reach, what may steer it, and what stays behind. Product facts were read on 2026-12-25 and change often; check the linked terms before you decide.

## 1. Which account

- Use a company account for company code. Business terms of Anthropic and OpenAI exclude training on your data by default. Personal accounts depend on a setting that each person can change.
- Retention differs from training. Claude Code: 30 days, or 5 years when a personal account allows model improvement. Transcripts sent with `/feedback`, `/bug` or `/share` are kept 5 years, one shared after a survey up to 6 months.
- Claude Code: zero data retention only for qualified Enterprise organizations, and not for every feature.
- Cursor: Privacy Mode decides about training and storage; it is a setting, also on the free and Pro plans. With it on, Cursor says that its model providers are under zero-retention agreements, with exceptions.
- Copilot: file exclusion needs Business or Enterprise.
- Partners and license holders may forbid sending their material to third parties. Read the contract before an agent sees licensed assets or console SDK code. Console platform rules are usually confidential: ask the platform holder.
- For material that must not leave the house, use a local model with its cloud functions off, and check that the agent around it sends nothing either.

## 2. What it can reach

- **An ignore file is not a boundary.** Copilot and Cursor say themselves that indirect access, terminal commands or MCP tools can still read ignored files.
- **A permission rule on command text is not a boundary either.** The same program can be started another way. It prevents accidents.
- The real boundary is the machine: run the agent as its own user, in a container or a virtual machine that holds only the repository it works on. Claude Code's command sandbox does not run on native Windows, and where it runs, commands can still read most of the user's files unless you deny it. Codex starts in a sandbox with the network off; keep it that way for private code.
- Keep out of reach: signing keys, store logins, production databases, cloud administrator accounts, the browser profile with your partner sites. Give the agent short-lived tokens with rights on one repository.
- Release, signing, uploads and production changes stay a person's step.
- Split work as for people: an agent on the client needs no server repository ([studio access](studio-access.md)).

## 3. What can steer it

- Text in a repository, package, web page, issue or tool answer can carry instructions for the agent. OWASP knows no sure prevention.
- Studies: planted rule files made editors run commands in up to 84 % of the attempts (two tools, 2025, highest value). Of 98,380 public agent skills, 157 were confirmed malicious. In 22.9 % of the tested cases a manipulated tool description led to an attacker's action.
- Review rule files, skills, plugins and MCP servers like code from a stranger, before you install and after each update. Few of them, from known sources, with fixed versions.
- Look at new packages before the agent adds them. A changed lock file belongs in the review.
- An agent that reads untrusted text must not hold secrets and network access at the same time.

## 4. What stays behind

- Transcripts lie on the disk as plain text: Claude Code under `~/.claude/projects/` (30 days by default, other limits for desktop sessions), Codex under `~/.codex` (no age limit found; its history can be switched off or capped). They hold the code and every secret the agent has seen.
- Encrypt disks, leave these folders out of synced folders, backups with wide access and bug reports, and set a retention period.
- Search indexes and embeddings of your code are copies of it. Store and delete them like the code.
- A secret that appeared in a session is burned: replace it.

## For a remote team with several agents

1. One written rule: allowed products, account type, settings, and which repositories are off limits.
2. A development container or machine image with that set-up, so that nobody configures it by hand.
3. Per task: one repository or worktree, one short-lived token, no release rights.
4. The same review for agent changes as for a new contractor, plus a look at new dependencies, build scripts and workflow files.
5. Unreleased story, licensed content and the systems that make the game special are opened to an agent only on purpose, not because they lie in the same folder.

**Check:** ask an agent in your set-up to list the credentials and repositories it can read. Everything it finds is what a manipulated agent could take.
**Undo:** settings only. What was sent to a provider follows its retention terms.

*Evidence: [findings](../../research/game-protection/findings/coding-agents.md) A-F01 to A-F22. The team rules in the last list are reasoning.*
