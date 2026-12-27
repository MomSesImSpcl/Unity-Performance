# Sources of the game protection research

Read on 2026-12-25, in the format of [the main source inventory](../sources.md). Status: `done`, `partial` (the note says what was read), `failed` or `skipped` (the note says why). Only findings files cite these IDs. A row without a citation was read and gave nothing that a finding needed.

## A: Coding agents

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| A02 | Claude Code permissions | https://code.claude.com/docs/en/permissions.md | done | |
| A03 | Claude Code sandboxing | https://code.claude.com/docs/en/sandboxing.md | done | |
| A04 | Claude Code data usage | https://code.claude.com/docs/en/data-usage.md | done | retention, transcripts |
| A09 | MCP security best practices | https://modelcontextprotocol.io/specification/2025-06-18/basic/security_best_practices | partial | 2025-06-18 |
| A10 | OWASP LLM01 prompt injection | https://genai.owasp.org/llmrisk/llm01-prompt-injection/ | done | |
| A11 | OpenAI enterprise privacy | https://openai.com/enterprise-privacy/ | partial | |
| A12 | Copilot content exclusion | https://docs.github.com/en/copilot/how-tos/configure-content-exclusion/exclude-content-from-copilot | done | |
| A13 | Cursor security | https://cursor.com/security | partial | |
| A14 | Claude Code hooks | https://code.claude.com/docs/en/hooks.md | partial | |
| A51 | Your AI, My Shell (arXiv 2509.22040) | https://arxiv.org/abs/2509.22040 | partial | abstract |
| A52 | Malicious agent skills (arXiv 2602.06547) | https://arxiv.org/abs/2602.06547 | partial | abstract |
| A53 | MCP tool poisoning (arXiv 2611.03555) | https://arxiv.org/abs/2611.03555 | partial | abstract |
| A55 | Ignore file (Cursor URL, served by docs.grok.com) | https://cursor.com/docs/reference/ignore-file | done | |
| A56 | Ollama FAQ | https://docs.ollama.com/faq | done | |
| A57 | Claude Code zero data retention | https://code.claude.com/docs/en/zero-data-retention.md | done | |
| A58 | Cursor data use | https://cursor.com/data-use | done | |
| A59 | Codex advanced configuration | https://learn.chatgpt.com/docs/config-file/config-advanced | done | history |
| A60 | Gemini Code Assist .aiexclude | https://docs.cloud.google.com/gemini/docs/codeassist/create-aiexclude-file | partial | |
| A61 | Gemini data governance | https://docs.cloud.google.com/gemini/docs/discover/data-governance | done | |

## B: Obfuscar

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| B04 | Obfuscar configuration | https://docs.lextudio.com/obfuscar/getting-started/configuration | partial | |

## C: Code, backends, products

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| C01 | GuardingPear Obfuscator description | https://docs.guardingpearsoftware.com/manual/Obfuscator/Description.html | done | features |
| C03 | DexGuard | https://www.guardsquare.com/dexguard | done | vendor |
| C04 | iXGuard | https://www.guardsquare.com/ixguard | done | vendor |
| C05 | Denuvo Anti-Tamper | https://irdeto.com/denuvo/anti-tamper | partial | vendor |
| C07 | Asset Store 48919 | https://assetstore.unity.com/packages/tools/utilities/obfuscator-48919 | done | deprecated |
| C09 | Eazfuscator.NET | https://www.gapotchenko.com/eazfuscator.net | partial | vendor |
| C11 | .NET Reactor | https://www.eziriz.com/dotnet_reactor.htm | done | vendor |
| C12 | Dotfuscator | https://www.preemptive.com/products/dotfuscator/ | done | vendor |
| C13 | Obfuscar | https://github.com/obfuscar/obfuscar | done | MIT |
| C14 | Babel | https://www.babelfor.net/ | partial | vendor |
| C15 | Appdome | https://www.appdome.com/ | partial | front page |
| C19 | Babel Obfuscator | https://www.babelfor.net/products/babel-obfuscator/ | done | vendor |
| C20 | Obfuz | https://github.com/focus-creative-games/obfuz | done | repository |
| C21 | HybridCLR | https://github.com/focus-creative-games/hybridclr | done | repository |
| C41 | Play Console: deobfuscate or symbolicate crashes | https://support.google.com/googleplay/android-developer/answer/9848633?hl=en | done | mapping and symbol files, 800 MB |
| C42 | Android: include native symbols | https://developer.android.com/build/include-native-symbols | partial | release stripping |
| C43 | Unity: upload symbol files from CI | https://docs.unity.com/en-us/cloud/developer-data/upload-symbol-files-ci.md | done | service account, usymtool |
| C44 | Unity: about debugging symbols | https://docs.unity.com/en-us/cloud-diagnostics/debugging-symbols/about-debugging-symbols | partial | nothing used |
| C45 | Sentry: IL2CPP line numbers | https://docs.sentry.io/platforms/unity/configuration/il2cpp/ | done | line mapping |
| C46 | Sentry: debug files | https://docs.sentry.io/platforms/unity/data-management/debug-files/ | done | retention, source bundles |
| C50 | Unity 6000.7 Manual: scripting-backends-intro | https://docs.unity3d.com/6000.7/Documentation/Manual/scripting-backends-intro.html | done | read offline, 6000.7.1f1 docs |
| C51 | Unity 6000.7 Manual: scripting-backends-coreclr | https://docs.unity3d.com/6000.7/Documentation/Manual/scripting-backends-coreclr.html | done | read offline, 6000.7.1f1 docs |
| C52 | Unity 6000.7 Manual: il2cpp-introduction | https://docs.unity3d.com/6000.7/Documentation/Manual/il2cpp-introduction.html | done | read offline, 6000.7.1f1 docs |
| C53 | Unity 6000.7 Manual: WindowsPlayerIL2CPPScriptingBackend | https://docs.unity3d.com/6000.7/Documentation/Manual/WindowsPlayerIL2CPPScriptingBackend.html | done | read offline, 6000.7.1f1 docs |
| C54 | Unity 6000.7 Manual: build-for-linux | https://docs.unity3d.com/6000.7/Documentation/Manual/build-for-linux.html | done | read offline, 6000.7.1f1 docs |
| C55 | Unity 6000.7 Manual: managed-code-stripping-configure | https://docs.unity3d.com/6000.7/Documentation/Manual/managed-code-stripping-configure.html | done | read offline, 6000.7.1f1 docs |
| C56 | Unity 6000.7 ScriptReference: ManagedStrippingLevel | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/ManagedStrippingLevel.html | done | read offline, 6000.7.1f1 docs |
| C57 | Unity 6000.7 Manual: managed-code-stripping-marking-rules | https://docs.unity3d.com/6000.7/Documentation/Manual/managed-code-stripping-marking-rules.html | done | read offline, 6000.7.1f1 docs |
| C58 | Unity 6000.7 Manual: managed-code-stripping-preserving | https://docs.unity3d.com/6000.7/Documentation/Manual/managed-code-stripping-preserving.html | done | read offline, 6000.7.1f1 docs |
| C59 | Unity 6000.7 Manual: il2cpp-managed-stack-traces | https://docs.unity3d.com/6000.7/Documentation/Manual/il2cpp-managed-stack-traces.html | done | read offline, 6000.7.1f1 docs |
| C60 | Unity 6000.7 ScriptReference: Il2CppStacktraceInformation | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Il2CppStacktraceInformation.html | done | read offline, 6000.7.1f1 docs |
| C61 | Unity 6000.7 Manual: build-profiles-reference | https://docs.unity3d.com/6000.7/Documentation/Manual/build-profiles-reference.html | done | read offline, 6000.7.1f1 docs |
| C62 | Unity 6000.7 ScriptReference: BuildOptions.AllowDebugging | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/BuildOptions.AllowDebugging.html | done | read offline, 6000.7.1f1 docs |
| C63 | Unity 6000.7 Manual: scripting-symbol-reference | https://docs.unity3d.com/6000.7/Documentation/Manual/scripting-symbol-reference.html | done | read offline, 6000.7.1f1 docs |
| C64 | Unity 6000.7 Manual: WindowsStandaloneBinaries | https://docs.unity3d.com/6000.7/Documentation/Manual/WindowsStandaloneBinaries.html | done | read offline, 6000.7.1f1 docs |
| C65 | Unity 6000.7 Manual: class-Debug | https://docs.unity3d.com/6000.7/Documentation/Manual/class-Debug.html | done | read offline, 6000.7.1f1 docs |
| C66 | Unity 6000.7 Manual: stack-trace | https://docs.unity3d.com/6000.7/Documentation/Manual/stack-trace.html | done | read offline, 6000.7.1f1 docs |
| C67 | Unity 6000.7 Manual: custom-scripting-symbols | https://docs.unity3d.com/6000.7/Documentation/Manual/custom-scripting-symbols.html | done | read offline, 6000.7.1f1 docs |
| C68 | Unity 6000.7 Manual: assembly-definition-includes | https://docs.unity3d.com/6000.7/Documentation/Manual/assembly-definition-includes.html | done | read offline, 6000.7.1f1 docs |
| C69 | Unity 6000.7 Manual: webgl-building | https://docs.unity3d.com/6000.7/Documentation/Manual/webgl-building.html | done | read offline, 6000.7.1f1 docs |
| C70 | Unity 6000.7 Manual: webgl-deploying | https://docs.unity3d.com/6000.7/Documentation/Manual/webgl-deploying.html | done | read offline, 6000.7.1f1 docs |
| C71 | Unity 6000.7 Manual: android-symbols | https://docs.unity3d.com/6000.7/Documentation/Manual/android-symbols.html | done | read offline, 6000.7.1f1 docs |
| C72 | Unity 6000.7 ScriptReference: Unity.Android.Types.DebugSymbolFormat.IncludeInBundle | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Unity.Android.Types.DebugSymbolFormat.IncludeInBundle.html | done | read offline, 6000.7.1f1 docs |

## D: Development security

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| D01 | GitHub Actions secure use reference | https://docs.github.com/en/actions/reference/security/secure-use | done | secrets, privileged triggers |
| D02 | Push protection | https://docs.github.com/en/code-security/secret-scanning/introduction/about-push-protection | done | defaults, bypass |
| D03 | Artifact attestations | https://docs.github.com/en/actions/concepts/security/artifact-attestations | done | SLSA L2 |
| D04 | OIDC in cloud providers | https://docs.github.com/en/actions/how-tos/secure-your-work/security-harden-deployments/oidc-in-cloud-providers | done | |
| D06 | NIST SSDF project page | https://csrc.nist.gov/Projects/ssdf | done | version 1.1 final |
| D07 | Deployments and environments | https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments | done | plan limits |
| D08 | About rulesets | https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets | done | plan limits |
| D09 | Repository roles | https://docs.github.com/en/organizations/managing-user-access-to-your-organizations-repositories/managing-repository-roles/repository-roles-for-an-organization | done | |
| D10 | Outside collaborators | https://docs.github.com/en/organizations/managing-user-access-to-your-organizations-repositories/managing-outside-collaborators/adding-outside-collaborators-to-repositories-in-your-organization | done | |
| D12 | Actions retention | https://docs.github.com/en/organizations/managing-organization-settings/configuring-the-retention-period-for-github-actions-artifacts-and-logs-in-your-organization | done | change of 2026-10-01 |
| D13 | GitLab roles and permissions | https://docs.gitlab.com/user/permissions/ | partial | |
| D14 | GitLab protected environments | https://docs.gitlab.com/ci/environments/protected_environments/ | done | Premium, Ultimate |
| D15 | Unity Version Control security guide | https://docs.unity.com/en-us/unity-version-control/security | done | |
| D16 | P4 protections implementation | https://help.perforce.com/helix-core/server-apps/p4sag/current/Content/P4SAG/protections-implementation.html | done | |
| D17 | OpenSSF Scorecard | https://scorecard.dev/ | done | |
| D18 | Sigstore overview | https://docs.sigstore.dev/about/overview/ | done | |
| D20 | OWASP supply chain cheat sheet | https://cheatsheetseries.owasp.org/cheatsheets/Software_Supply_Chain_Security_Cheat_Sheet.html | done | |
| D21 | Organization audit log | https://docs.github.com/en/organizations/keeping-your-organization-secure/managing-security-settings-for-your-organization/reviewing-the-audit-log-for-your-organization | done | 180 days |
| D22 | Personal access tokens | https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens | done | |
| D24 | Forks and visibility | https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/working-with-forks/what-happens-to-forks-when-a-repository-is-deleted-or-changes-visibility | done | |
| D32 | Commit signature verification | https://docs.github.com/en/authentication/managing-commit-signature-verification/about-commit-signature-verification | done | |
| D34 | Self-hosted runners reference | https://docs.github.com/en/actions/reference/runners/self-hosted-runners | done | |
| D36 | Require 2FA | https://docs.github.com/en/organizations/keeping-your-organization-secure/managing-two-factor-authentication-for-your-organization/requiring-two-factor-authentication-in-your-organization | done | |
| D37 | SLSA levels | https://slsa.dev/spec/v1.1/levels | done | v1.1 |
| D39 | Codex approvals and security | https://learn.chatgpt.com/docs/agent-approvals-security | done | |
| D41 | Anthropic commercial terms | https://www.anthropic.com/legal/commercial-terms | partial | |
| D42 | Anthropic privacy centre, model training | https://privacy.claude.com/en/articles/10023580-is-my-data-used-for-model-training | done | consumer |
| D43 | Cursor ignore files | https://cursor.com/docs/context/ignore-files | done | same text as A55 |
| D51 | Git partial clone | https://git-scm.com/docs/partial-clone | done | |
| D52 | gitsubmodules | https://git-scm.com/docs/gitsubmodules | done | |
| D53 | Secret scanning | https://docs.github.com/en/code-security/concepts/secret-security/secret-scanning | done | plan limits |
| D55 | NIST SP 800-207 | https://nvlpubs.nist.gov/nistpubs/SpecialPublications/NIST.SP.800-207.pdf | done | |
| D56 | NIST SP 800-218 | https://nvlpubs.nist.gov/nistpubs/SpecialPublications/NIST.SP.800-218.pdf | done | v1.1 |
| D57 | GitLab project members | https://docs.gitlab.com/user/project/members/ | done | expiry dates |
| D61 | GITHUB_TOKEN | https://docs.github.com/en/actions/concepts/security/github_token | done | |
| D63 | Forking policy | https://docs.github.com/en/organizations/managing-organization-settings/managing-the-forking-policy-for-your-organization | done | |
| D64 | CA/B Forum code signing BR | https://cabforum.org/uploads/Baseline-Requirements-for-the-Issuance-and-Management-of-Code-Signing.v3.6.pdf | partial | v3.6, not the current 3.12 |
| D65 | Artifact Signing FAQ | https://learn.microsoft.com/en-us/azure/artifact-signing/faq | partial | |
| D66 | Set protections with p4 protect | https://help.perforce.com/helix-core/server-apps/p4sag/current/Content/P4SAG/protections.set.html | done | 2026-12-18 |
| D67 | GitHub pricing | https://github.com/pricing | done | list prices on 2026-12-25 |
| D68 | CA/B Forum code signing documents | https://cabforum.org/working-groups/code-signing/documents/ | done | current 3.12 |
| D70 | Artifact Signing overview | https://learn.microsoft.com/en-us/azure/artifact-signing/overview | done | |
| D72 | Artifact Signing quickstart | https://learn.microsoft.com/en-us/azure/artifact-signing/quickstart | done | eligibility |
| D73 | Unity 6000.7 Manual and Scripting Reference (offline) | https://docs.unity3d.com/6000.7/Documentation/Manual/ | done | pages named in findings |

## I: Integrity

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| I01 | Play Integrity overview | https://developer.android.com/google/play/integrity/overview | done | |
| I02 | Establishing your app's integrity (App Attest) | https://developer.apple.com/tutorials/data/documentation/devicecheck/establishing-your-app-s-integrity.json | done | |
| I03 | Sign your app | https://developer.android.com/studio/publish/app-signing | partial | |
| I04 | SignTool | https://learn.microsoft.com/en-us/windows/win32/seccrypto/signtool | partial | |
| I05 | Notarizing macOS software | https://developer.apple.com/tutorials/data/documentation/security/notarizing-macos-software-before-distribution.json | done | |
| I07 | Integrity verdicts | https://developer.android.com/google/play/integrity/verdicts | done | |
| I08 | Standard requests | https://developer.android.com/google/play/integrity/standard | partial | |
| I09 | Play automatic protection | https://support.google.com/googleplay/android-developer/answer/10183279 | done | |
| I10 | TUF overview | https://theupdateframework.io/docs/overview/ | done | |
| I11 | Steam hardware and Proton | https://partner.steamgames.com/doc/steamdeck/proton | done | |
| I12 | steam_api reference | https://partner.steamgames.com/doc/api/steam_api | partial | `SteamAPI_RestartAppIfNecessary`, `steam_appid.txt`; read again 2026-12-26 |
| I13 | VAC integration | https://partner.steamgames.com/doc/features/anticheat/vac_integration | partial | |
| I14 | Use Play App Signing | https://support.google.com/googleplay/android-developer/answer/9842756 | done | |
| I17 | Play Integrity setup | https://developer.android.com/google/play/integrity/setup | done | |
| I51 | SmartScreen reputation | https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation | done | |
| I52 | TechPowerUp Denuvo test, page 1 | https://www.techpowerup.com/review/denuvo-performance-loss-test/ | done | DMC5 |
| I56 | PC Gamer FF15 Denuvo test | https://www.pcgamer.com/denuvo-drm-performance-final-fantasy-15/ | done | |
| I57 | TechPowerUp conclusion | https://www.techpowerup.com/review/denuvo-performance-loss-test/3.html | done | |
| I59 | Search summary, EV and SmartScreen | https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/code-signing-options | partial | not read in full |

## L: Law and detection

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| L02 | Copyright registration of games | https://www.copyright.gov/register/tx-games.html | done | |
| L03 | Directive 2009/24/EC | https://eur-lex.europa.eu/legal-content/EN/TXT/HTML/?uri=CELEX:32009L0024 | partial | |
| L05 | Steam DMCA form | https://steamcommunity.com/dmca/create/ | done | |
| L06 | App Store Review Guidelines | https://developer.apple.com/app-store/review/guidelines/ | partial | |
| L07 | Google Play spam policy | https://support.google.com/googleplay/android-developer/answer/9899034 | partial | |
| L08 | Directive (EU) 2016/943 | https://eur-lex.europa.eu/legal-content/EN/TXT/HTML/?uri=CELEX:32016L0943 | partial | |
| L09 | GeschGehG | https://www.gesetze-im-internet.de/geschgehg/BJNR046610019.html | partial | German |
| L10 | UrhG (English) | https://www.gesetze-im-internet.de/englisch_urhg/englisch_urhg.html | partial | |
| L11 | UWG (English) | https://www.gesetze-im-internet.de/englisch_uwg/englisch_uwg.html | done | |
| L14 | US Copyright Office AI page | https://www.copyright.gov/ai/ | done | |
| L19 | GitHub DMCA guide | https://docs.github.com/en/site-policy/content-removal-policies/guide-to-submitting-a-dmca-takedown-notice | partial | |
| L25 | Steam Subscriber Agreement | https://store.steampowered.com/subscriber_agreement/ | partial | |
| L26 | Unity Asset Store terms and EULA | https://unity.com/legal/as-terms | partial | EULA 2024-12-04 |
| L29 | 17 USC 102 | https://www.law.cornell.edu/uscode/text/17/102 | done | |
| L30 | 17 USC 512 | https://www.law.cornell.edu/uscode/text/17/512 | partial | |
| L32 | 18 USC 1839 | https://www.law.cornell.edu/uscode/text/18/1839 | partial | |
| L33 | 18 USC 1833 | https://www.law.cornell.edu/uscode/text/18/1833 | partial | |
| L34 | 17 USC 411 | https://www.law.cornell.edu/uscode/text/17/411 | partial | |
| L35 | 17 USC 412 | https://www.law.cornell.edu/uscode/text/17/412 | done | |
| L38 | Regulation (EU) 2022/2065 | https://eur-lex.europa.eu/legal-content/EN/TXT/HTML/?uri=CELEX:32022R2065 | partial | |
| L41 | CJEU C-406/10 SAS | https://eur-lex.europa.eu/legal-content/EN/TXT/HTML/?uri=CELEX:62010CJ0406 | partial | |
| L51 | Spry Fox v. Lolapps | https://en.wikipedia.org/wiki/Spry_Fox,_LLC_v._Lolapps,_Inc. | partial | encyclopedia |
| L52 | Tetris v. Xio | https://en.wikipedia.org/wiki/Tetris_Holding,_LLC_v._Xio_Interactive,_Inc. | partial | encyclopedia |
| L53 | US Copyright Office AI Part 2 | https://www.copyright.gov/ai/Copyright-and-Artificial-Intelligence-Part-2-Copyrightability-Report.pdf | partial | 2025-01 |
| L54 | Regulation (EU) 910/2014 | https://eur-lex.europa.eu/legal-content/EN/TXT/HTML/?uri=CELEX:32014R0910 | partial | original text, not the amended version |
| L55 | EPC Article 52 | https://www.epo.org/en/legal/epc/2020/a52.html | done | |
| L56 | Search results on the Triple Town settlement | https://mcvuk.com/development-news/triple-town-cloning-suit-settled/ | partial | search summary |

## M: Modding

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| M02 | mod.io Unity plugin | https://docs.mod.io/unity/ | partial | |
| M04 | Lua 5.4 manual | https://www.lua.org/manual/5.4/manual.html | partial | |
| M05 | MoonSharp sandboxing | https://www.moonsharp.org/sandbox.html | done | |
| M06 | Wasmtime security | https://docs.wasmtime.dev/security.html | partial | |
| M07 | CAS APIs obsolete | https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/5.0/code-access-security-apis-obsolete | done | |
| M10 | wasmtime-dotnet | https://github.com/bytecodealliance/wasmtime-dotnet | partial | |
| M51 | Steam Workshop implementation guide | https://partner.steamgames.com/doc/features/workshop/implementation | done | |
| M52 | mod.io moderation | https://docs.mod.io/moderation/ | done | |
| M53 | Wasmtime interrupting execution | https://docs.wasmtime.dev/examples-interrupting-wasm.html | partial | |

## O: Obfuscation products

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| O02 | Eazfuscator purchase | https://www.gapotchenko.com/eazfuscator.net/purchase | done | prices 2026-12-25 |
| O04 | .NET Reactor download | https://www.eziriz.com/reactor_download.htm | done | 7.7.5.0, 17 Dec 2026 |
| O07 | Obfuscar releases | https://github.com/obfuscar/obfuscar/releases | done | 3.0.6 |
| O09 | Obfuz releases | https://github.com/focus-creative-games/obfuz/releases | done | v4.0.0, 2026-09 |
| O10 | Obfuz README | https://raw.githubusercontent.com/focus-creative-games/obfuz/main/README.md | done | features |
| O14 | Obfuz licence | https://github.com/focus-creative-games/obfuz/blob/main/LICENSE | done | MIT |
| O15 | Obfuscator Free listing | https://assetstore.unity.com/packages/tools/utilities/obfuscator-free-89420 | done | Dec 2026 |
| O16 | Obfuscator Pro listing | https://assetstore.unity.com/packages/tools/utilities/obfuscator-pro-plug-and-play-code-protection-v2027-89589 | done | Dec 2026, price |
| O17 | Mfuscator listing | https://assetstore.unity.com/packages/tools/utilities/mfuscator-il2cpp-encryption-256631 | done | Dec 2026, price |
| O18 | Digital.ai | https://digital.ai/products/application-security/application-protection/ | failed | 403 |
| O19 | Denuvo by Irdeto for games | https://irdeto.com/video-games | done | vendor |
| O20 | VMProtect | https://vmpsoft.com/ | partial | exists |
| O21 | Oreans Themida | https://www.oreans.com/Themida.php | done | release dates |
| O22 | Promon | https://promon.io/solutions/mobile-games | failed | 404 |
| O23 | Zimperium MAPS | https://zimperium.com/maps | partial | nothing used |
| O24 | Verimatrix | https://www.verimatrix.com/cybersecurity/application-shielding/ | failed | 404 |
| O25 | GuardingPear rename guide | https://docs.guardingpearsoftware.com/manual/Obfuscator/Guides/1_Rename/Rename.html | done | backends, breakage |
| O31 | When Names Disappear (abstract) | https://arxiv.org/abs/2510.03178 | done | October 2025 |
| O32 | LLM and human comprehension of obfuscated code (abstract) | https://arxiv.org/abs/2606.31725 | done | 2026 |

## OZ: Obfuz documentation

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| OZ1 | Obfuz documentation: FAQ | https://www.obfuz.com/en/docs/help/faq | done | version 4.x: limits, start-up errors, performance statement |
| OZ2 | Obfuz documentation: Serialization | https://www.obfuz.com/en/docs/manual/serialization | done | what is kept by default |
| OZ3 | Obfuz documentation: Reflection | https://www.obfuz.com/en/docs/manual/reflection | done | lookups by name |
| OZ4 | Obfuz documentation: Symbol Obfuscation | https://www.obfuz.com/en/docs/manual/symbol-obfuscation | done | detection of risky calls, default exclusions |
| OZ6 | Obfuz documentation: Deobfuscate Stack Trace | https://www.obfuz.com/en/docs/manual/deobfuscate-stacktrace | done | mapping file and tool |

## P: Pre-release

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| P01 | Steam Playtest | https://partner.steamgames.com/doc/features/playtest | done | child app |
| P02 | Steam demos | https://partner.steamgames.com/doc/store/application/demos | done | depots |
| P03 | Steam branches | https://partner.steamgames.com/doc/store/application/branches | partial | branch names |
| P05 | Steam keys | https://partner.steamgames.com/doc/features/keys | done | ban, override keys |
| P07 | Steam DRM | https://partner.steamgames.com/doc/features/drm | done | |
| P08 | Steam user authentication and ownership | https://partner.steamgames.com/doc/features/auth | partial | `GetAuthTicketForWebApi` for a backend, `GetAuthSessionTicket` for game servers and other players; read again 2026-12-26 |
| P09 | Steam Workshop | https://partner.steamgames.com/doc/features/workshop | partial | |
| P13 | TestFlight | https://developer.apple.com/testflight/ | done | limits |
| P14 | Test a beta version | https://developer.apple.com/help/app-store-connect/test-a-beta-version/testflight-overview/ | done | 90 days |
| P15 | Play testing tracks | https://support.google.com/googleplay/android-developer/answer/9845334 | done | internal |
| P16 | Play internal app sharing | https://support.google.com/googleplay/android-developer/answer/9844679 | done | limits |
| P19 | PlaytestCloud security | https://www.playtestcloud.com/security | partial | vendor |
| P20 | Antidote footage leaks FAQ | https://antidote.gg/faqconc/how-do-you-prevent-gameplay-footage-leaks-during-playtesting-sessions/ | done | vendor |
| P22 | Parsec for Teams | https://parsec.app/teams | partial | pricing |
| P24 | Unity Render Streaming 3.1 | https://docs.unity3d.com/Packages/com.unity.renderstreaming@3.1/manual/index.html | done | WebRTC |
| P25 | AVD watermarking | https://learn.microsoft.com/en-us/azure/virtual-desktop/watermarking | done | QR |
| P26 | AVD screen capture protection | https://learn.microsoft.com/en-us/azure/virtual-desktop/screen-capture-protection | done | limits |
| P27 | Steam packages | https://partner.steamgames.com/doc/store/application/packages | done | access |
| P43 | GameLift Streams overview | https://docs.aws.amazon.com/gameliftstreams/latest/developerguide/what-is-gameliftstreams.html | failed | no text |

## S: Assets and delivery

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| S04 | Addressables 2.7 transform internal IDs | https://docs.unity3d.com/Packages/com.unity.addressables@2.7/manual/TransformInternalId.html | done | 2.7 |
| S05 | CloudFront signed URLs | https://docs.aws.amazon.com/AmazonCloudFront/latest/DeveloperGuide/private-content-signed-urls.html | done | expiry |
| S08 | Cloudflare token authentication | https://developers.cloudflare.com/waf/custom-rules/use-cases/configure-token-authentication/ | done | HMAC |
| S09 | R2 presigned URLs | https://developers.cloudflare.com/r2/api/s3/presigned-urls/ | done | Nov 2026 |
| S14 | C2PA 2.2 explainer | https://spec.c2pa.org/specifications/specifications/2.2/explainer/Explainer.html | partial | |
| S19 | OWASP Cryptographic Storage | https://cheatsheetseries.owasp.org/cheatsheets/Cryptographic_Storage_Cheat_Sheet.html | done | keys |
| S20 | Android Keystore | https://developer.android.com/privacy-and-security/keystore | done | extraction |
| S21 | Apple Keychain services | https://developer.apple.com/documentation/security/keychain-services | done | keychain |
| S32 | CCD dashboard | https://docs.unity.com/en-us/ccd/dashboard | done | private buckets |
| S37 | FMOD Unreal settings | https://d1s9dnlmdewoh1.cloudfront.net/2.03/unreal/settings.html | done | bank key |
| S38 | Addressables content catalogs | https://docs.unity3d.com/Packages/com.unity.addressables@2.7/manual/build-content-catalogs.html | done | 2.7.6 |
| S39 | .NET ProtectedData | https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.protecteddata | done | DPAPI |
| S51 | Unity 6000.7: LoadingResourcesatRuntime | https://docs.unity3d.com/6000.7/Documentation/Manual/LoadingResourcesatRuntime.html | done | offline docs |
| S52 | Unity 6000.7: StreamingAssets | https://docs.unity3d.com/6000.7/Documentation/Manual/StreamingAssets.html | done | offline docs |
| S53 | Unity 6000.7: assets-analyze-built-assets | https://docs.unity3d.com/6000.7/Documentation/Manual/assets-analyze-built-assets.html | done | offline docs |
| S54 | Unity 6000.7: Build.Reporting.BuildReport-packedAssets | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.Reporting.BuildReport-packedAssets.html | done | offline docs |
| S55 | Unity 6000.7: Build.Reporting.BuildReport.GetFiles | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.Reporting.BuildReport.GetFiles.html | done | offline docs |
| S56 | Unity 6000.7: Build.Reporting.BuildReport.GetRootAssetPaths | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/Build.Reporting.BuildReport.GetRootAssetPaths.html | done | offline docs |
| S57 | Unity 6000.7: build-analyze-builds | https://docs.unity3d.com/6000.7/Documentation/Manual/build-analyze-builds.html | done | offline docs |
| S58 | Unity 6000.7: content-directories-create | https://docs.unity3d.com/6000.7/Documentation/Manual/content-directories-create.html | done | offline docs |
| S59 | Unity 6000.7: PlayerSettings.GetPreloadedAssets | https://docs.unity3d.com/6000.7/Documentation/ScriptReference/PlayerSettings.GetPreloadedAssets.html | done | offline docs |
| S60 | Unity 6000.7: class-GraphicsSettings | https://docs.unity3d.com/6000.7/Documentation/Manual/class-GraphicsSettings.html | done | offline docs |
| S61 | Unity 6000.7: AssetBundles-Integrity | https://docs.unity3d.com/6000.7/Documentation/Manual/AssetBundles-Integrity.html | done | offline docs |

## T: Threats and reverse engineering studies

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| T01 | morluto/rea repository page | https://github.com/morluto/rea | done | README via page; read 2026-12-25 |
| T02 | OWASP MASVS-RESILIENCE | https://mas.owasp.org/MASVS/11-MASVS-RESILIENCE/ | done | purpose and limits; 2026 |
| T03 | CODEFUSE-DeBench (abstract) | https://arxiv.org/abs/2605.29490 | done | May 2026 |
| T04 | Diffusion Models Are Real-Time Game Engines | https://arxiv.org/abs/2408.14837 | done | v2 April 2025 |
| T05 | GameGen-X | https://arxiv.org/abs/2411.00769 | done | v3 December 2024 |
| T06 | CWE-656 | https://cwe.mitre.org/data/definitions/656.html | done | definition |
| T07 | CWE-602 | https://cwe.mitre.org/data/definitions/602.html | done | definition |
| T08 | LLM4Decompile (abstract) | https://arxiv.org/abs/2403.05286 | partial | abstract only; v3 October 2024 |
| T09 | LLM assembly deobfuscation (abstract) | https://arxiv.org/abs/2505.19887 | done | v2 June 2025 |
| T10 | JsDeObsBench (abstract) | https://arxiv.org/abs/2506.20170 | partial | abstract only; June 2025 |
| T11 | DecompileBench (abstract) | https://arxiv.org/abs/2505.11340 | done | May 2025 |
| T12 | V-GameGym (abstract) | https://arxiv.org/abs/2509.20136 | done | September 2025 |
| T13 | GameCraft-Bench (abstract) | https://arxiv.org/abs/2606.17861 | done | June 2026 |
| T14 | CODEFUSE-DeBench full text | https://arxiv.org/html/2605.29490v1 | partial | setup and size |
| T16 | Assembly deobfuscation full text | https://arxiv.org/html/2505.19887v2 | partial | method, models, sample |
| T17 | DecompileBench full text | https://arxiv.org/html/2505.11340v1 | partial | dataset, -O3 figure |
| T18 | V-GameGym full text | https://arxiv.org/html/2509.20136v1 | partial | scores, judges |
| T19 | GameCraft-Bench full text | https://arxiv.org/html/2606.17861 | partial | setup |
| T21 | TechCrunch: Krafton sues over Free Fire | https://techcrunch.com/2022/01/13/pubg-mobile-maker-krafton-sues-apple-google-and-rival-game-developer-garena-over-clones/ | done | January 2022 |
| T22 | MacRumors: Ubisoft sues over Area F2 | https://www.macrumors.com/2020/05/16/ubisoft-sues-apple-ripoff-game/ | done | May 2020 |
| T23 | PC Gamer: Bethesda sues Warner | https://www.pcgamer.com/bethesda-sues-warner-for-ripping-off-fallout-shelter-in-its-westworld-game/ | done | 2018 |
| T24 | REA README (raw) | https://raw.githubusercontent.com/morluto/rea/main/README.md | done | capability list |
| T25 | REA DISCLAIMER | https://raw.githubusercontent.com/morluto/rea/main/DISCLAIMER.md | done | responsible use |
| T26 | PC Gamer: Space Marine 2 leak statement | https://pcgamer.com/games/third-person-shooter/space-marine-2-studio-says-the-leaked-build-is-nearly-a-year-old-urges-people-not-to-play-it-its-disheartening-that-many-of-the-surprises-we-worked-to-keep-secret-were-spoiled | done | 2024 |
| T27 | TechPowerUp: Subnautica 2 leak | https://www.techpowerup.com/349027/subnautica-2-dev-responds-to-leaks-of-survival-craft-game-ahead-of-launch | done | 2026 |
| T29 | PC Gamer: demo cloned with AI on stream | https://www.pcgamer.com/software/ai/xqc-streams-himself-cloning-someone-elses-game-with-ai-demonstrating-why-some-indies-no-longer-release-demos/ | done | 22 December 2026 |
| T30 | PC Gamer: Backrooms game copied to consoles | https://www.pcgamer.com/games/horror/a-big-scam-company-just-stole-my-whole-game-a-backrooms-indie-dev-has-been-forced-to-seek-legal-help-after-someone-took-their-game-off-steam-and-uploaded-it-to-the-nintendo-store | done | 27 February 2025 |
| T32 | GameNGen full text | https://arxiv.org/html/2408.14837v2 | partial | limitations |
| T33 | GameGen-X full text | https://arxiv.org/html/2411.00769v3 | partial | nothing used |

## V: Servers

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| V01 | Cloud Code server authority | https://docs.unity.com/ugs/en-us/manual/cloud-code/manual/server-authority | done | |
| V02 | Cloud Code server access control | https://docs.unity.com/en-us/cloud-code/3.2/server-access-control | done | |
| V03 | OWASP API Security Top 10 2023 | https://owasp.org/API-Security/editions/2023/en/0x11-t10/ | done | |
| V04 | OWASP authorization cheat sheet | https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html | partial | |
| V05 | OWASP secrets management cheat sheet | https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html | partial | |
| V11 | GameLift Servers intro | https://docs.aws.amazon.com/gameliftservers/latest/developerguide/gamelift-intro.html | partial | |
| V12 | Agones overview | https://agones.dev/site/docs/overview/ | partial | |
| V13 | PlayFab CloudScript with Azure Functions | https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/service-gateway/automation/cloudscript-af/ | partial | |
| V21 | Nakama server framework | https://heroiclabs.com/docs/nakama/server-framework/introduction/ | partial | |
| V24 | Netcode for GameObjects object visibility | https://docs.unity3d.com/Packages/com.unity.netcode.gameobjects@2.7/manual/basics/object-visibility.html | done | 2.7.0 |
| V25 | Dedicated Server package | https://docs.unity3d.com/Packages/com.unity.dedicated-server@2.0/manual/index.html | done | |
| V26 | ISteamUserAuth | https://partner.steamgames.com/doc/webapi/ISteamUserAuth | partial | |
| V27 | ISteamUser | https://partner.steamgames.com/doc/webapi/ISteamUser | done | publisher key rule |
| V55 | Commission replies to Stop Destroying Videogames | https://citizens-initiative.europa.eu/news/european-commission-replies-stop-destroying-videogames-initiative-2026-06-16_en | partial | 2026-06-16 |
| V57 | Cloud Code limits | https://docs.unity.com/en-us/cloud-code/3.2/scripts/reference/limits | done | 3.2 |
| V60 | Engadget: EU will not pursue a preservation law | https://www.engadget.com/2195679/the-eu-wont-pursue-a-mandatory-game-preservation-law/ | done | press |
| V67 | Netcode for Entities ghosts and snapshots | https://docs.unity3d.com/Packages/com.unity.netcode@1.9/manual/ghost-snapshots.html | done | 1.9.3 |
| V68 | Search results on AB 1921 (legiscan, press) | https://legiscan.com/CA/bill/AB1921/ | partial | search summary only |

## W: Watermarking

| ID | Title | URL | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| W02 | PDQ README | https://github.com/facebook/ThreatExchange/blob/main/pdq/README.md | done | thresholds |
| W05 | Invisible watermarks removable | https://arxiv.org/abs/2306.01953 | partial | abstract |
| W07 | Chromaprint | https://acoustid.org/chromaprint | done | |
| W11 | TrustMark | https://arxiv.org/abs/2311.18297 | partial | abstract |
| W12 | Copy and removal attacks | https://arxiv.org/abs/2409.18211 | partial | abstract |
| W13 | GDPR Art. 6 | https://gdpr-info.eu/art-6-gdpr/ | done | |
| W14 | GDPR Art. 5 | https://gdpr-info.eu/art-5-gdpr/ | done | |
| W15 | GDPR Art. 4 | https://gdpr-info.eu/art-4-gdpr/ | done | |
| W21 | Evading watermark detection | https://arxiv.org/abs/2305.03807 | partial | abstract |
| W23 | C2PA 2.2 security considerations | https://spec.c2pa.org/specifications/specifications/2.2/security/Security_Considerations.html | done | |
| W24 | Meta hashing paper (PDQ, TMK) | https://raw.githubusercontent.com/facebook/ThreatExchange/main/hashing/hashing.pdf | partial | |
| W25 | TMK README | https://github.com/meta/ThreatExchange/blob/main/tmk/README.md | partial | |
| W51 | WAVES benchmark | https://arxiv.org/abs/2401.08573 | partial | abstract |
| W53 | Deep 3D mesh watermarking | https://arxiv.org/abs/2109.07202 | partial | abstract |
| W55 | GDPR recital 26 | https://gdpr-info.eu/recitals/no-26/ | done | |
| W60 | Search summary, A/B forensic watermarking | https://docs.aws.amazon.com/medialive/latest/ug/feature-ab-watermark.html | partial | not read in full |
