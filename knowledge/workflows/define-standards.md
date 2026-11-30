# Defining standards

Read [precedence and applicability](../csharp-rules/precedence-and-applicability.md) and the universal hard rules ([1–7](../csharp-rules/universal-hard-rules-1-7.md), [8–11](../csharp-rules/universal-hard-rules-8-11.md)) first. Survey the repository and produce keep / add / correct with toolchain configuration, as below.

## 3. Output when writing code or defining standards

**When writing code**, state the applicable scope before you start (language, hot/cold determination, project conventions being followed). Hot-path deliverables carry a complexity declaration and their allocation profile. New modules carry their responsibility boundary, dependency direction, and interface surface.

**When defining standards**, first survey the repository's current state and produce three columns: keep / add / correct. The deliverable must include toolchain configuration — documentation alone counts as incomplete.
