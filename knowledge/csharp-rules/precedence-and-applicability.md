# C# coding standards: precedence

## 0. Precedence and applicability

A project's existing conventions take precedence over this skill's defaults. When you pick up a repository, first look for `.editorconfig` and analyzer configuration, `gofmt` and lint configuration, `.clang-format`, checkstyle, and the project's own documentation (`CLAUDE.md`, README, `.cursor/rules/`, and so on). Standards are often written in non-`.md` extensions like `.mdc`, so read the repository index before asserting "there is no standard." Once found, it governs, and citing its clauses requires the verbatim line number.

Rules come in two tiers: violating one marked [HARD RULE] fails the review; ones marked [DEFAULT] apply when the project has no convention of its own.

Hot paths (frame loop, combat, network send/receive, high QPS) enforce all performance clauses, and any path that every user interaction must traverse falls under the same clauses. The cold-path exemption covers only editor tooling, one-off scripts, and initialization code. As a recommended default, initialization counts as cold only outside play: during play, spawn peaks are hot, and loading work such as pool warm-up can cause load hitches, which this exemption does not address.
