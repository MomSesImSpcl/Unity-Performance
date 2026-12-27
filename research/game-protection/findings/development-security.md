# Development security
Read 2026-12-25. Source IDs: see ../sources.md.

## Findings
### D-F01: Git gives the whole repository to anyone who can read it
- Claim: A clone carries the history of what the reader may read. Partial clone only delays downloads: missing objects can be fetched later on demand. It is a performance feature.
- Conditions: Git in general.
- Source: D51 (description)
- Evidence: E1
- Use: Do not treat partial clone or sparse checkout as an access boundary. Content a person must not see goes into a repository they cannot read.

### D-F02: A submodule is a separate repository
- Claim: A submodule is a repository embedded in another, with its own history. Git's docs name finer grained access as one reason to use it.
- Conditions: The access limit comes from the hosting service's rights on the submodule repository, not from the submodule mechanism.
- Source: D52 (description)
- Evidence: E1
- Use: Split unreleased or sensitive content into its own repository if some contributors must not read it.

### D-F03: GitHub outside collaborators get access per repository
- Claim: An outside collaborator is not an organization member, gets a chosen level on chosen repositories and cannot join teams.
- Conditions: On paid plans, adding one to a private repository uses a paid licence. Forks the person should use need separate access.
- Source: D10
- Evidence: E1
- Use: Add contractors as outside collaborators on the one repository they need, with the lowest role. Plan the seat cost.

### D-F04: GitHub has five repository roles and an organization base permission
- Claim: Roles are Read, Triage, Write, Maintain, Admin. Owners can set a base permission that applies to all members on all repositories.
- Conditions: Organization repositories.
- Source: D09
- Evidence: E1
- Use: Set the base permission low and grant per repository.

### D-F05: A deploy key keeps working after its holder leaves
- Claim: Anyone holding a deploy key's private key can read (or write, if set) the repository, even after removal from the organization.
- Source: D09
- Evidence: E1
- Use: Rotate deploy keys when someone with access to them leaves.

### D-F06: Removing GitHub access deletes forks, not local clones
- Claim: Removing a person's access to a private repository deletes their forks of it. Local clones stay. GitHub says you are responsible for making sure they delete confidential material.
- Conditions: Private repositories. Admins and organization owners can disallow forking of private repositories; new organizations disallow it by default. A private repository cannot be forked to a free organization.
- Source: D24, D63
- Evidence: E1
- Use: Offboarding cannot take back a clone. Cover it by contract and give access late and narrowly. Keep private forking off.

### D-F07: Rulesets and push rulesets depend on the plan
- Claim: Rulesets work in public repositories on Free, and in private repositories only on Pro, Team and Enterprise Cloud. Push rulesets (block by path, extension, size) need Team for private and internal repositories.
- Conditions: Bypass can be granted to roles, teams or apps. A ruleset can require signed commits and block force pushes.
- Source: D08
- Evidence: E1
- Use: A studio on Free with a private repository has no rulesets. Budget for Pro or Team (Team listed at 4 USD per user per month on the pricing page read, D67).

### D-F08: Environment approval gates are mostly Enterprise-only for private repositories
- Claim: An environment can require approval by up to six users or teams (one approval is enough) and can block self-review. On Free, Pro and Team, required reviewers, wait timers, custom protection rules and the admin-bypass setting are only for public repositories. Deployment branches and tags work for private repositories on Pro and Team.
- Conditions: By default administrators can bypass protection rules.
- Source: D07
- Evidence: E1
- Use: A small studio cannot count on a release approval step in a private Free or Team repository. Gate releases by branch restriction and by who holds the signing access.

### D-F09: Every writer can read repository secrets
- Claim: Any user with write access to a repository has read access to all secrets configured in it.
- Source: D01
- Evidence: E1
- Use: Do not put store, signing or publishing credentials in a repository that contractors can write to. Give each credential the fewest rights.

### D-F10: Privileged workflow triggers expose the repository to fork pull requests
- Claim: `pull_request_target` and `workflow_run`, combined with a checkout of an untrusted pull request, can compromise the repository.
- Source: D01
- Evidence: E1
- Use: Do not run untrusted pull request code in a privileged workflow.

### D-F11: Persistent self-hosted runners keep state between jobs
- Claim: GitHub recommends ephemeral runners (one job each) for autoscaling and does not recommend autoscaling persistent ones. A clean environment per job limits exposure of data from earlier jobs and the risk that a compromised runner gets new work.
- Conditions: Ephemeral runners are registered with `--ephemeral`. Forward their logs to external storage.
- Source: D34 (ephemeral runners), D01 (self-hosted runners)
- Evidence: E1
- Use: A Unity build machine holding a licence and signing keys should not run jobs from untrusted pull requests. Use it only for private, trusted branches, or rebuild it per job.

### D-F12: The job token is short-lived and limited to one repository
- Claim: `GITHUB_TOKEN` is limited to the workflow's repository and expires when the job ends or at its maximum lifetime (up to 24 hours on self-hosted runners).
- Source: D61
- Evidence: E1
- Use: Prefer it over personal tokens in workflows and set minimal `permissions`.

### D-F13: OIDC removes long-lived cloud keys from CI
- Claim: With OpenID Connect a workflow gets access at a cloud provider without storing long-lived credentials as GitHub secrets.
- Conditions: The cloud provider must support it and the trust must be configured there.
- Source: D04
- Evidence: E1
- Use: Use OIDC for CDN, storage and signing uploads where the provider allows it.

### D-F14: Artifact attestations prove where a build came from
- Claim: An attestation links an artifact to its repository, workflow and commit. On its own it gives SLSA v1.0 Build Level 2; vetted reusable workflows can raise that.
- Conditions: Plan limits for private repositories were not read (the how-to page was not downloaded). A consumer must verify the attestation or it protects nothing (E0, from D-F14 and D-F28).
- Source: D03
- Evidence: E1
- Use: Useful to check that a shipped build came from your pipeline. It does not stop copying.

### D-F15: Push protection blocks secrets but can be bypassed
- Claim: Push protection for users is on by default and covers pushes to public repositories. Repository push protection is off by default. By default anyone with write access can bypass it by giving a reason.
- Conditions: Delegated bypass restricts who may bypass.
- Source: D02
- Evidence: E1
- Use: Turn it on, review bypasses, and still rotate any secret that was pushed.

### D-F16: Secret scanning on private repositories is a paid product
- Claim: Secret scanning runs free on public repositories. For organization-owned private and internal repositories it needs GitHub Secret Protection on Team or Enterprise Cloud.
- Conditions: User-owned private repositories are covered only under Enterprise Managed Users or Enterprise Server.
- Source: D53
- Evidence: E1
- Use: A free private game repository gets no scanning. Keep secrets out by design, or use a local scanner, or pay.

### D-F17: The organization audit log covers 180 days
- Claim: The log lists events of the last 180 days, only owners can read it, and the default view shows three months.
- Source: D21
- Evidence: E1
- Use: Export it regularly if you may need it as evidence later.

### D-F18: Actions artifacts and logs are kept 90 days by default
- Claim: Checks, runs, commit statuses, artifacts and logs are deleted after 90 days by default, and the period can be set. From 2026-10-01 the setting also covers checks, runs and statuses, which were kept 400+ days before.
- Source: D12
- Evidence: E1
- Use: Shorten retention for unreleased builds. Archive what you need as dated evidence somewhere else.

### D-F19: Fine-grained tokens can be scoped, expired and approved
- Claim: GitHub recommends fine-grained personal access tokens over classic ones. Organizations can require approval and set a maximum lifetime; a user may otherwise choose no expiry. Unused tokens are removed after a year. A token dies when its user loses access.
- Conditions: Some tasks still need classic tokens.
- Source: D22
- Evidence: E1
- Use: Require approval and an expiry for tokens that reach your organization.

### D-F20: Required 2FA removes outside collaborators who do not have it
- Claim: Owners can require 2FA. Outside collaborators without it are removed and lose access; members without it keep membership and seats but cannot access resources. Bot accounts that are outside collaborators need it too.
- Conditions: Free, Team, Enterprise Cloud and Server.
- Source: D36
- Evidence: E1
- Use: Turn it on. It is available on the free plan.

### D-F21: Signed commits show origin, not safety
- Claim: GPG, SSH or S/MIME signed commits show as Verified, and the verification record stays after keys are rotated or revoked. Vigilant mode (off by default) also marks unsigned commits.
- Source: D32
- Evidence: E1
- Use: Signed commits help show who committed what and when. Requiring them needs a ruleset (see D-F07).

### D-F22: GitLab protected environments need a paid tier
- Claim: GitLab members can have an access expiry date. Protected environments, with approval rules and an "allowed to deploy" list, are Premium and Ultimate only.
- Conditions: Member management is in Free too. GitLab administrators can use all environments, protected ones included. Guest rights to source code differ by project visibility.
- Source: D57, D14, D13
- Evidence: E1
- Use: Give contractors an expiry date on any tier. A deploy gate needs Premium.

### D-F23: Unity Version Control can deny read access by path
- Claim: Every object has an access control list. Permissions can be set on repositories, branches and items, and read access to paths can be restricted. Renaming a secured path to escape its rules is blocked.
- Conditions: In the desktop application, set read restrictions before the repository is used the first time; otherwise they apply only after users update without local changes. A user with read permission on an item can view all its revisions.
- Source: D15
- Evidence: E1
- Use: Where different people may see different folders in one Unity project, this is a real server-side boundary. Set it up at the start. Files already downloaded are not taken back (E0).

### D-F24: Perforce protections work by user, IP and depot path
- Claim: The server checks the protections table for user or group, IP address, file path and access level. A line starting with `-` excludes a path. Order matters: the last matching line wins.
- Conditions: Rights prefixed with `=` (for example `=read`, `=branch`) grant or deny only that specific right.
- Source: D16, D66
- Evidence: E1
- Use: Deny secret depot paths with exclusion lines placed after the broad grants, then test as that user.

### D-F25: SLSA build levels describe how hard provenance is to forge
- Claim: L1: provenance exists; it mainly prevents mistakes. L2: hosted build platform; forging needs a deliberate attack. L3: hardened builds; forging needs exploiting a vulnerability.
- Source: D37
- Evidence: E1
- Use: A hosted CI with attestations (L2) is a sensible target for a small studio.

### D-F26: Sigstore is a free tool set for signing release artifacts
- Claim: Sigstore is an open source OpenSSF project to sign and verify release files, images, binaries and SBOMs, free for developers.
- Source: D18
- Evidence: E1
- Use: Usable for your own release files and tools. It is not a substitute for platform code signing (E0).

### D-F27: SSDF asks to restrict access to all code and to publish integrity information
- Claim: NIST SP 800-218 version 1.1: store all code and configuration as code with access limited by the nature of the code (PS.1), give acquirers a way to verify release integrity (PS.2), archive releases (PS.3), separate and harden build and development environments (PO.5).
- Source: D56, D06
- Evidence: E1
- Use: A short checklist for a release process.

### D-F28: Zero trust means no access from network location alone
- Claim: NIST SP 800-207 tenets: everything is a resource; all communication is secured wherever it comes from; access is granted per session; policy is dynamic; asset integrity is monitored; authentication and authorization are enforced before access; information is collected to improve posture.
- Source: D55 (2.1)
- Evidence: E1
- Use: For a studio: no trust for "on the VPN" or "in the office"; check identity and device per resource. The document is written for enterprises.

### D-F29: OWASP lists dependencies, accounts, source control and CI as supply chain risks
- Claim: The cheat sheet names dependency confusion, compromised upstream providers, stolen signing certificates and CI exploits, and advises strong access control, logging, lock files and automated dependency monitoring.
- Source: D20
- Evidence: E1
- Use: Apply to Unity packages, Asset Store tools and CI actions.

### D-F30: OpenSSF Scorecard rates open source dependencies with automated checks
- Claim: Scorecard runs automated security checks on open source projects.
- Source: D17
- Evidence: E1
- Use: One input when adopting an open source package. Not a proof of safety.

### D-F31: Scoped registries host private packages with npm authentication
- Claim: Unity projects can use npm-protocol scoped registries. Unity does not provide the hosting tool. The registry can require authentication; the token goes into the user's `.upmconfig.toml`, not into the project.
- Conditions: npm `@scope` namespaces are not supported.
- Source: D73 (Manual: upm-scoped-host, upm-config-scoped)
- Evidence: E1
- Use: Ship shared private code as packages from an authenticated registry. Keep tokens out of version control.

### D-F32: The package lock file belongs in version control
- Claim: Package Manager stores resolved versions in a lock file for determinism. The Manual says to put it under source control. It can be turned off with `enableLockFile`, which makes Git packages resolve again.
- Source: D73 (Manual: upm-conflicts-auto)
- Evidence: E1
- Use: Commit `Packages/packages-lock.json` and review its changes.

### D-F33: Unity checks package signatures and can block unsigned ones
- Claim: Since Unity 6.3 signatures are checked on tarball packages, since 6.6 also on locally exported and imported asset packages. Package security settings set a project threshold by signature status, signing organization and source; at "accept all signed", unsigned or invalid packages are blocked and other organizations' packages give a warning.
- Conditions: Closed-network setups with a floating licence entitlement can replace the signature details with a note.
- Source: D73 (Manual: upm-signature, upm-pkg-sec-settings)
- Evidence: E1
- Use: Set the threshold deliberately and sign your own packages. A signature proves origin and integrity, not that the code is safe (E0).

### D-F34: Unity keystore fields are passwords the project must supply
- Claim: A custom Android keystore is chosen in Publishing Settings with keystore and key passwords; the keystore file can be saved in the project folder or in a dedicated location outside it. `PlayerSettings.Android.keystorePass` sets the password from script.
- Conditions: The pages read do not say whether passwords are saved to disk.
- Source: D73 (Manual: android-keystore-create, android-keystore-manager; Scripting: PlayerSettings.Android.keystorePass)
- Evidence: E1
- Use: Keep the keystore in the dedicated location outside the repository and pass passwords from CI secrets. Never hard-code them in editor scripts.

### D-F35: Build Automation signs with stored credentials referenced by ID
- Claim: A build profile refers to Build Automation credentials by ID; Build Automation signs Android, iOS and UWP builds with them.
- Source: D73 (Scripting: BuildAutomationSettings.credentialsId)
- Evidence: E1
- Use: The signing key then sits with Unity's service. Limit who can manage credentials in the Unity organization (E0).

### D-F36: A Unity project links to cloud services by organization and project ID
- Claim: Services settings show the organization, the project ID and who can view the project in the Dashboard.
- Source: D73 (Manual: Services project settings)
- Evidence: E1
- Use: Remove departed people from the Unity organization and project, not only from the repository. Unlink the cloud project before handing source to outsiders (E0).

### D-F37: Code signing keys from public CAs must live in hardware
- Claim: From 2023-06-01 the CA must ensure the subscriber's code signing private key is generated, stored and used in a suitable hardware crypto module (FIPS 140-2 Level 2, Common Criteria EAL 4+ or equivalent), using one of the listed methods.
- Conditions: CA/Browser Forum code signing baseline requirements, version 3.6 read; version 3.12 is listed as current and was not read.
- Source: D64 (6.2.7.4), D68
- Evidence: E1
- Use: A Windows signing certificate cannot be a plain key file in CI. Use a token, HSM or cloud signing service.

### D-F38: Azure Artifact Signing is limited by country for public trust
- Claim: Microsoft's managed signing keeps certificates in FIPS 140-3 level 3 HSMs. Public Trust certificates are for organizations in the US, Canada, EU, UK, Australia, New Zealand, Japan, South Korea, Singapore, Switzerland, Norway and Israel; individual developers must be in the US or Canada.
- Conditions: Identity validation is required and must be renewed. Private Trust has no geographic limit. Price was not read.
- Source: D72 (prerequisites), D70, D65
- Evidence: E1
- Use: A solo developer outside the US and Canada needs a conventional CA certificate with a hardware key.

## Open
- Perforce streams and per-stream access: help.perforce.com protections and streams pages read; no per-stream rule found. A search summary says stream access follows depot path protections and `streamspec` permissions; not verified.
- Which plans include artifact attestations for private repositories: the how-to page was not read.
- Unity Version Control, Build Automation and Build Server prices or tiers: not read.
- Whether Unity saves keystore passwords anywhere: searched the offline 6000.7 Manual; not stated.
- Which ProjectSettings files hold identifiers or secrets, and ScriptableObjects holding secrets: no doc statement found. Related: library folder need not be versioned (Manual, importing assets).
- GitLab Free tier push rules and secret detection: not read.
