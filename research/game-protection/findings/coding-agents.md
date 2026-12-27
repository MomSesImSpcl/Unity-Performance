# Coding agents
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### A-F01: Claude Code consumer accounts decide about training with a setting
- Claim: With the model-improvement setting on, data from Free, Pro, Max and Ultra accounts, including Claude Code use, trains new models. Conversations flagged for safety review may be used for safety training regardless.
- Conditions: Consumer accounts.
- Source: A04 (data training), D42
- Evidence: E1
- Use: Before unreleased code goes into a personal account, check the setting.

### A-F02: Commercial Anthropic terms exclude training by default
- Claim: Under commercial terms (Team, Enterprise, API, third-party platforms) Anthropic does not train on code or prompts sent to Claude Code unless the customer opts in, for example through the Development Partner Program. The customer keeps rights to inputs and owns outputs.
- Source: A04, D41
- Evidence: E1
- Use: For company code prefer a commercial account.

### A-F03: Claude Code retention depends on the account and on feedback
- Claim: 5 years if the user allows model improvement, 30 days if not. Transcripts sent with `/feedback`, `/bug` or `/share` are kept 5 years. A transcript shared after the survey follow-up is kept up to 6 months and includes source code as it is; only known key and token patterns are redacted.
- Conditions: Surveys can be disabled with `CLAUDE_CODE_DISABLE_FEEDBACK_SURVEY=1`.
- Source: A04 (data retention, session quality surveys)
- Evidence: E1
- Use: Do not send feedback or shared transcripts from sessions with secret content.

### A-F04: Zero data retention is narrow
- Claim: ZDR for Claude Code is for qualified Claude for Enterprise accounts, enabled per organization. It does not cover personal accounts or other organizations' API keys, claude.ai chat or Cowork, and data may still be kept where needed for legal or policy reasons as the page describes.
- Source: A57, A04
- Evidence: E1
- Use: If ZDR matters, force logins into that organization and check which features are outside it.

### A-F05: Claude Code keeps plaintext transcripts on disk
- Claim: Session transcripts are stored in plaintext under `~/.claude/projects/`, 30 days by default, set with `cleanupPeriodDays`. Sessions from Claude Desktop or Cowork are exempt from that limit by default.
- Source: A04 (local caching)
- Evidence: E1
- Use: These files hold code and anything the agent read, secrets included. Protect the disk, do not copy the folder into backups or repositories you share.

### A-F06: Claude Code permission rules match tools and command text
- Claim: Deny rules can remove a tool or block paths such as `Read(./.env)`. A command rule does not match the same program called by path or inside `sh -c`; the docs say to use sandboxing for enforcement that does not depend on command text. `bypassPermissions` mode skips prompts and can be disabled by settings.
- Source: A02
- Evidence: E1
- Use: A deny rule is a guard rail, not a boundary. Keep secrets out of the machine or account the agent runs in.

### A-F07: The Claude Code sandbox still lets commands read most files
- Claim: With sandboxing on, shell commands can read most of the user's files, including many credentials, unless denied. Built-in file tools work outside the shell sandbox. Sandboxing runs on macOS, Linux and WSL2, not native Windows.
- Source: A03
- Evidence: E1
- Use: A Unity developer on native Windows has no Bash sandbox. Add credential deny rules, or run the agent in a container, VM or separate user.

### A-F08: Hooks can block a tool call
- Claim: A `PreToolUse` hook runs before a tool call and can block it.
- Source: A14
- Evidence: E1
- Use: A place to refuse reads of named secret paths. It only sees the calls it is asked about (E0, see A-F06).

### A-F09: Codex runs sandboxed with network off by default
- Claim: Codex uses an OS-enforced sandbox limiting files and network, with network off by default, and an approval policy that decides when it asks. The `untrusted` approval policy is no longer supported. Cloud tasks run in isolated containers.
- Conditions: Full-access modes remove these limits.
- Source: D39
- Evidence: E1
- Use: Keep the default sandbox and network off for work on private code.

### A-F10: Codex saves local history
- Claim: State is kept under `CODEX_HOME` (default `~/.codex`), with session transcripts such as `history.jsonl`. History persistence can be disabled and capped with `history.max_bytes`. No age limit was found.
- Source: A59
- Evidence: E1
- Use: Same care as A-F05.

### A-F11: OpenAI business data is not used for training by default
- Claim: OpenAI does not train on business data by default unless the customer opts in.
- Conditions: Business products. The consumer terms were not read.
- Source: A11
- Evidence: E1
- Use: Use a business workspace for company code.

### A-F12: Copilot content exclusion needs Business or Enterprise and is not a boundary
- Claim: Organizations on Copilot Business or Enterprise can exclude files. Agents in IDEs, the CLI and the app respect it through Copilot tools and check identifiable paths in commands, but might not detect indirect access. GitHub says it is no substitute for operating-system permissions. Changes can take up to 30 minutes to reach a running IDE.
- Source: A12
- Evidence: E1
- Use: Individual plans have no content exclusion. Do not rely on it for secrets.

### A-F13: Cursor ignore files do not bind the terminal or MCP tools
- Claim: `.cursorignore` blocks files from several features, but terminal and MCP server tools used by the agent cannot be blocked from the code, and complete protection is not guaranteed. The terminal UI does not read the file.
- Conditions: The page served at the Cursor address was branded "Grok Build" on 2026-12-25.
- Source: A55, D43
- Evidence: E1
- Use: An ignore file is not a security boundary.

### A-F14: Cursor privacy mode controls training and retention
- Claim: With Privacy Mode on, customer data is not used for training and providers are under zero-retention agreements, with exceptions stated on the page. With it off, code, prompts and actions may be stored and used for training. File contents are cached temporarily, encrypted with client-generated keys.
- Conditions: Available to free and Pro users; team members inherit the team setting.
- Source: A58, A13
- Evidence: E1 (vendor's description of its own service)
- Use: Turn Privacy Mode on before opening an unreleased project.

### A-F15: Gemini for Google Cloud does not train on prompts and responses
- Claim: Google says it does not use prompts or responses to train its models.
- Conditions: Gemini in Google Cloud. Individual Code Assist terms differ and were not read in detail.
- Source: A61
- Evidence: E1
- Use: Check which Gemini product and terms the account is under.

### A-F16: Gemini Code Assist exclusion uses .aiexclude or .gitignore
- Claim: Files can be excluded with `.aiexclude` or `.gitignore`; the page has a separate note for what applies to code customization only. No statement of a security guarantee was found.
- Source: A60
- Evidence: E1
- Use: Treat it as context control, not protection.

### A-F17: Local models keep prompts on the machine, if cloud features are off
- Claim: Ollama says it does not see prompts when run locally. It also offers cloud models and web search, which can be disabled with `disable_ollama_cloud` in `~/.ollama/server.json`.
- Conditions: Vendor statement for one tool. The tool calling the model may still send data elsewhere.
- Source: A56
- Evidence: V
- Use: For material that must not leave, use a local model with cloud features disabled and check the agent's own network use.

### A-F18: OWASP sees no sure prevention of prompt injection
- Claim: Indirect injection comes from external content such as websites and files. OWASP says it is unclear whether fool-proof prevention exists and advises least privilege, human approval for high-risk actions and separating external content.
- Source: A10 (LLM01)
- Evidence: E1
- Use: Assume any file in a repository or package can steer the agent. Limit what a steered agent could reach.

### A-F19: Poisoned coding rule files made editors run commands
- Claim: In a study of GitHub Copilot and Cursor with 314 payloads covering 70 MITRE ATT&CK techniques, malicious instructions in external resources such as rule files led agents to run commands, with success rates up to 84 %.
- Conditions: Preprint (arXiv 2509.22040); the testing framework is the authors' own; the figure is the maximum, for the tool versions of 2025.
- Source: A51 (abstract)
- Evidence: E2
- Use: Review third-party rule files, templates and Asset Store packages' text files like code.

### A-F20: Malicious skills were found in public registries
- Claim: Of 98,380 agent skills from two community registries, 157 showed confirmed malicious behaviour (credential theft, instructions hidden in documentation). Skills run with the user's full privileges.
- Conditions: Preprint (arXiv 2602.06547); static matching plus behavioural verification.
- Source: A52 (abstract)
- Evidence: E2
- Use: Install agent skills and plugins only from sources you trust, after reading them.

### A-F21: Poisoned MCP tool text leads to real attacker actions
- Claim: Across 12 agent frameworks, 18 models and 45 scenarios, 22.9 % of cases were vulnerable; 12.1 % of those verifiably sent out a secret. No framework had an intentional defence; resistance differed by model.
- Conditions: arXiv 2611.03555, stated as accepted at AISec 2026; canary-based confirmation.
- Source: A53 (abstract)
- Evidence: E2
- Use: Every MCP server's descriptions and responses are untrusted input. Connect few, and give them no secrets.

### A-F22: MCP's security guidance is about authorization and local servers
- Claim: The MCP security best practices page addresses attacks on the protocol side, such as proxy servers skipping user consent and malicious redirect addresses.
- Conditions: Specification dated 2025-06-18; only the consent and proxy sections were checked.
- Source: A09
- Evidence: E1
- Use: When building an MCP server for a studio, follow it. It does not remove prompt injection.

## Open
- Claude Code on ignore files: no ignore-file mechanism was looked for beyond permission rules; A02 was searched for deny rules.
- Codex ignore-file behaviour: not found in the pages read.
- Cursor codebase indexing and embeddings: the pages read did not give details beyond temporary caching.
- Gemini individual and Standard or Enterprise differences: the notices page only links out.
- Retention of Copilot data: not read.
